"""FastSync integrated local preparation worker, V78.
No platform audio extraction, model downloads, or approval of new lyric timings.
Official YouTube discovery returns metadata only; local authorized media resolves IDs.
"""
import argparse,copy,hashlib,json,math,os,pathlib,re,subprocess,sys,time,unicodedata,sqlite3,datetime,urllib.parse,urllib.request,importlib.util,importlib.metadata,tempfile
from concurrent.futures import ThreadPoolExecutor
import numpy as np
import imageio_ffmpeg
from v72_fastsync import FastSync,RATE,digest
from v73_fastsync_stream import stream
from v75_musical_evidence import structure,pitch,compare_pitch
from v61_short_recovery import ShortBackingMatcher,prepare
from v78_complement import separate,recover,percussion
from v79_media_resolution import select_catalogue,resolve_candidates
from v82_phonetic_runtime import resolve as resolve_phonetic_runtime
ROOT=pathlib.Path(__file__).resolve().parents[3]
def words(s):
    return re.findall(r"[^\W_]+",unicodedata.normalize("NFC",str(s)).casefold(),re.UNICODE)
def file_bytes(root,rel):
    p=(root/rel).resolve(strict=True)
    if not p.is_relative_to(root) or not p.is_file() or not 0<p.stat().st_size<=60_000_000:raise ValueError("local input")
    return p,p.read_bytes()
def decode(root,e):
    if e.get("authorized") is not True:raise ValueError("authorized media required")
    p,b=file_bytes(root,e["path"])
    h=hashlib.sha256(b).hexdigest()
    if h!=e["sha256"]:raise ValueError("media hash mismatch")
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-ac","1","-ar",str(RATE),"-t","331","-f","f32le","-"],timeout=45)
    x=np.frombuffer(raw,dtype="<f4").copy()
    if not 54*RATE<=len(x)<=330*RATE or not np.isfinite(x).all() or hashlib.sha256(p.read_bytes()).hexdigest()!=h:raise ValueError("PCM or changed media")
    return p,x
def metadata(e):
    return " ".join(str(e.get(k,"")) for k in ("title","artist","composer","description","version","channel"))
def discover(entries,target):
    # All bounded authorized candidates compete; metadata orders, never excludes covers.
    hint=set(words(metadata(target)))
    return sorted(entries,key=lambda e:(-len(hint&set(words(metadata(e)))),abs(float(e.get("duration",0))-float(target.get("duration",0))),e["id"]))
def online_metadata(target,root):
    """Explicit opt-in, official metadata API only; no audio extraction or paid fallback."""
    key=os.environ.get("LYRAVOXEN_YOUTUBE_API_KEY","").strip()
    if not key:return [],"api_key_unavailable"
    track=str(target.get("title","")).strip()
    if not track or len(track)>200:return [],"title_unavailable"
    # Per-catalogue persistent budget. Separate from the application's existing quota.
    db=sqlite3.connect(root/"fastsync-metadata-quota.sqlite3",timeout=5,isolation_level=None)
    try:
        db.execute("CREATE TABLE IF NOT EXISTS quota(day TEXT PRIMARY KEY,used INTEGER NOT NULL)")
        db.execute("BEGIN IMMEDIATE")
        day=datetime.datetime.now(datetime.timezone.utc).date().isoformat()
        row=db.execute("SELECT used FROM quota WHERE day=?",(day,)).fetchone()
        used=row[0] if row else 0
        if used>=3:db.rollback();return [],"local_daily_limit"
        db.execute("INSERT INTO quota VALUES(?,?) ON CONFLICT(day) DO UPDATE SET used=excluded.used",(day,used+1))
        db.commit()
    finally:db.close()
    q=" ".join([track,str(target.get("artist","")),str(target.get("composer",""))])[:400]
    params=urllib.parse.urlencode(dict(part="snippet",type="video",maxResults=10,q=q,relevanceLanguage="pt",regionCode="BR",key=key))
    try:
        with urllib.request.urlopen("https://www.googleapis.com/youtube/v3/search?"+params,timeout=12) as resp:
            raw=resp.read(2_000_001)
        if len(raw)>2_000_000:return [],"response_limit"
        doc=json.loads(raw)
        result=[]
        for item in doc.get("items",[]):
            k=item.get("id",{}).get("videoId","");s=item.get("snippet",{})
            if re.fullmatch(r"[A-Za-z0-9_-]{11}",k):
                result.append(dict(video_id=k,title=str(s.get("title","")),description=str(s.get("description","")),channel=str(s.get("channelTitle",""))))
        return result,"metadata_only"
    except (OSError,ValueError):return [],"metadata_unavailable"

def align_known_text(path,entry,phonetic,lines):
    text=" ".join(c["text"] for c in lines)
    script=ROOT/"tools/whisperx-aligner/align.py"
    python,model_dir,env=phonetic
    request=dict(protocolVersion=1,audioPath=str(path),modelDirectory=str(model_dir),lyricsText=text,languageCode="pt")
    p=subprocess.run([str(python),str(script)],input=json.dumps(request),text=True,encoding="utf-8",env=env,capture_output=True,timeout=240,check=False)
    if p.returncode!=0:raise ValueError("phonetic alignment failed")
    d=json.loads(p.stdout)
    if d.get("status")!="ok" or d.get("engine")!="whisperx":raise ValueError("alignment response")
    # Conservative all-word correspondence. Do not fill absent syllables or repeated lyrics by guess.
    expected=[w for c in lines for w in words(c["text"])]
    actual=d["words"]
    if not expected or len(expected)!=len(actual) or any(words(q["word"])!=[w] for q,w in zip(actual,expected)):raise ValueError("incomplete lexical alignment")
    prev=0.
    for q in actual:
        a,b,score=float(q["start"]),float(q["end"]),float(q.get("score",0))
        if not math.isfinite(a+b+score) or not prev<=a<b<=float(d["duration_seconds"]) or not .55<=score<=1:raise ValueError("weak phonetic evidence")
        prev=b
    out=[];i=0
    for c in lines:
        n=len(words(c["text"]))
        if not n:raise ValueError("empty occurrence")
        out.append(dict(id=c["id"],start=actual[i]["start"],end=actual[i+n-1]["end"]))
        i+=n
    return out
def card_text_sha(text):
    canonical=unicodedata.normalize("NFC",text.replace("\r\n","\n").replace("\r","\n")).strip()
    return hashlib.sha256(canonical.encode("utf-8")).hexdigest()
def validate_lines(lines):
    if not 1<=len(lines)<=256 or len({c["id"] for c in lines})!=len(lines):raise ValueError("canonical occurrences")
    if any(not isinstance(c["id"],str) or not c["id"] or not isinstance(c["text"],str) or not words(c["text"]) for c in lines):raise ValueError("canonical text")
def canonical_json(value):
    return json.dumps(value,sort_keys=True,separators=(",",":"),ensure_ascii=False,allow_nan=False).encode("utf-8")
def hash_value(value):
    return hashlib.sha256(canonical_json(value)).hexdigest()
def review_cache_key(root,m,target,entries,unavailable):
    # Cache only complete candidate audits of local, annotation-bound references.
    # Do not reuse when network discovery, missing rivals, or model inference may change the outcome.
    if m.get("enable_review_cache") is False or m.get("online_metadata") is True or m.get("allow_direct_media") is True or unavailable:
        return None
    if any(not e.get("reference_annotations") for e in entries):return None
    try:
        for e in entries:
            _,ab=file_bytes(root,e["reference_annotations"])
            if hashlib.sha256(ab).hexdigest()!=e["annotations_sha256"]:return None
            if e.get("isolated_melody"):return None
        if target.get("isolated_melody"):return None
        names=("v78_fastsync_integrated.py","v78_complement.py","v79_media_resolution.py","v72_fastsync.py","v73_fastsync_stream.py","v75_musical_evidence.py","v61_short_recovery.py","v62_percussion_recovery.py","v59_occurrence_core.py","shared_backing_matcher.py","long_card_match.py","harmony_affine_fallback.py","hybrid_arrangement_engine.py","cover_alignment_engine.py","recording_pair_router.py")
        code={name:hashlib.sha256((pathlib.Path(__file__).parent/name).read_bytes()).hexdigest() for name in names}
        versions={}
        for name in ("numpy","scipy","imageio-ffmpeg","librosa","essentia","synctoolbox"):
            try:versions[name]=importlib.metadata.version(name)
            except importlib.metadata.PackageNotFoundError:versions[name]=None
        return hash_value(dict(schema=1,target=target,references=entries,code=code,versions=versions,python=sys.version))
    except (OSError,KeyError,TypeError,ValueError):return None
def cached_result(root,key,target,entries):
    if not key:return None
    p=root/"review-cache"/(key+".json")
    try:
        if not p.is_file() or p.stat().st_size>2_000_000:return None
        d=json.loads(p.read_bytes());v=d["result"]
        if d["key"]!=key or d["receipt_sha256"]!=hash_value(v):return None
        if v["bindingVersion"]!=1 or v["requiresReview"] is not True or v["independentLyrics"] is not False or v["proposed"]!=v["total"] or v["processed"]!=v["total"] or v["contiguousReviewPrefix"]!=v["total"]:return None
        entry=next(e for e in entries if e["id"]==v["referenceId"])
        if v["referenceSha256"]!=entry["sha256"]:return None
        lines=entry["lyrics"];rows=v["rows"];validate_lines(lines)
        if not 1<=len(rows)==len(lines)==v["total"]<=256:return None
        prev=0.;ref_end=0.
        for row,line in zip(rows,lines):
            a,b,u,w=(float(row[k]) for k in ("reference_start","reference_end","start","end"))
            if row["line_id"]!=line["id"] or row["text_sha256"]!=card_text_sha(line["text"]) or row["needs_review"] is not True or not math.isfinite(a+b+u+w) or not ref_end<=a<b<=v["referenceDuration"] or not 0<=u<w<=v["targetDuration"] or u<prev-.001:return None
            prev=w;ref_end=b
        # Reverify bytes on the cache-hit path. No decoded clock is inferred from metadata.
        for e in [target]+entries:
            _,raw=file_bytes(root,e["path"])
            if hashlib.sha256(raw).hexdigest()!=e["sha256"]:return None
        return v
    except (OSError,KeyError,StopIteration,TypeError,ValueError):return None
def save_review_cache(root,key,result):
    if not key or result["proposed"]!=result["total"]:return
    try:
        directory=root/"review-cache";directory.mkdir(exist_ok=True)
        if not directory.resolve().is_relative_to(root):return
        with tempfile.NamedTemporaryFile(dir=directory,prefix="receipt-",suffix=".tmp",delete=False) as f:
            name=pathlib.Path(f.name);f.write(canonical_json(dict(key=key,receipt_sha256=hash_value(result),result=result)))
        try:os.replace(name,directory/(key+".json"))
        finally:name.unlink(missing_ok=True)
        # Bounded disk use, leave existing candidate receipts outside this cache untouched.
        files=sorted(directory.glob("*.json"),key=lambda p:p.stat().st_mtime,reverse=True)
        for p in files[128:]:p.unlink(missing_ok=True)
    except (OSError,ValueError,TypeError):pass

def prepare_search(root,m,target,entries,catalogue_count,hosts):
    # A complete locally verified catalogue needs neither remote metadata nor media.
    # Missing rivals and truncated catalogues must retain the conservative fallback.
    local_order=discover(entries,target)
    try:
        local_target,local_refs,missing=resolve_candidates(root,target,local_order,hosts,False)
    except (ValueError,OSError,TimeoutError):
        local_target,local_refs,missing=None,[],[e["id"] for e in local_order]
    if local_target is not None and not missing and len(local_refs)==catalogue_count:
        return local_target,local_refs,[],("deferred_local_complete" if m.get("online_metadata") is True else "disabled"),{},True
    online,status=online_metadata(target,root) if m.get("online_metadata") is True else ([],"disabled")
    remote={e["video_id"]:e for e in online}
    enriched=[]
    for e in entries:
        item=dict(e)
        remote_item=remote.get(e.get("video_id"))
        if remote_item:
            for field in ("title","description","channel"):
                if not item.get(field):item[field]=remote_item[field]
        enriched.append(item)
    ordered=discover(enriched,target)
    target,ordered,unavailable=resolve_candidates(root,target,ordered,hosts,m.get("allow_direct_media") is True)
    return target,ordered,unavailable,status,remote,False

def run(manifest,emit):
    root=manifest.parent.resolve();m=json.loads(manifest.read_text())
    if m.get("authorized_local_inputs") is not True:raise ValueError("manifest authorization")
    generation=m["generation"]
    if not isinstance(generation,str) or not 1<=len(generation)<=128:raise ValueError("generation")
    target,entries,catalogue_count,hosts=select_catalogue(root,m,discover)
    if not 2<=len(entries)<=12 or len({e["id"] for e in entries})!=len(entries) or target["id"] in {e["id"] for e in entries}:raise ValueError("catalogue")
    if any(k in target for k in ("annotations","words","timings","lines")):raise ValueError("target truth not allowed")
    start=time.perf_counter();seq=0
    def send(stage,**d):
        nonlocal seq
        seq+=1;emit(dict(schema="fastsync-integrated-v78",generation=generation,targetId=target["id"],targetSha256=target["sha256"],sequence=seq,stage=stage,elapsedSeconds=time.perf_counter()-start,automaticProjection=False,**d))
    target,ordered,unavailable,status,remote,local_complete=prepare_search(root,m,target,entries,catalogue_count,hosts)
    send("search_completed",candidateIds=[e["id"] for e in ordered],source="authorized_catalogue",onlineStatus=status,onlineCandidateIds=list(remote),onlineResolvable=sum(e.get("video_id") in remote for e in ordered),catalogueCandidates=catalogue_count,shortlistTruncated=catalogue_count>len(entries),localComplete=local_complete)
    send("media_resolution",resolved=len(ordered),unavailable=unavailable)
    if len(ordered)<2:send("needs_review",reason="insufficient_authorized_audio");return
    cache_manifest=dict(m,online_metadata=False,allow_direct_media=False) if local_complete else m
    key=review_cache_key(root,cache_manifest,target,ordered,unavailable) if catalogue_count==len(ordered) else None
    hit=cached_result(root,key,target,ordered)
    if hit is not None:
        send("cache_hit",referenceId=hit["referenceId"],proposed=hit["proposed"],total=hit["total"],reviewOnly=True)
        send("audit_finished",**hit)
        return
    with ThreadPoolExecutor(max_workers=2) as pool:
        data=list(pool.map(lambda e:decode(root,e),[target]+ordered))
    _,y=data[0];refs={e["id"]:z for e,(_,z) in zip(ordered,data[1:])};paths={e["id"]:p for e,(p,_) in zip(ordered,data[1:])}
    engine=FastSync(refs,{e["id"]:metadata(e) for e in ordered})
    s=engine.select(y,metadata(target))
    if not s.get("candidate"):
        if status=="deferred_local_complete":
            hints,hint_status=online_metadata(target,root)
            send("needs_review",reason=s["route"],onlineStatus=hint_status,onlineCandidateIds=[q["video_id"] for q in hints]);return
        send("needs_review",reason=s["route"]);return
    k=s["winner"];entry=next(e for e in ordered if e["id"]==k)
    send("identity_candidate",referenceId=k,route=s["route"],probeCounts=s.get("probeCounts",{}))
    lines=entry["lyrics"];validate_lines(lines)
    weights=m.get("local_neural_checkpoints",{})
    separated={}
    # Existing approved reference timestamps are preferred; otherwise invoke existing phonetic worker.
    if entry.get("reference_annotations"):
        ap,ab=file_bytes(root,entry["reference_annotations"])
        if hashlib.sha256(ab).hexdigest()!=entry["annotations_sha256"]:raise ValueError("reference annotation identity")
        a=json.loads(ab)
        if a["reference_sha256"]!=entry["sha256"] or a["lyrics_sha256"]!=hashlib.sha256(json.dumps(lines,sort_keys=True,separators=(",",":"),ensure_ascii=False).encode()).hexdigest():raise ValueError("reference annotation binding")
        cards=a["rows"];source="bound_reference_annotations"
    else:
        try:
            phonetic=resolve_phonetic_runtime(m.get("phonetic_runtime"),ROOT/"tools/whisperx-aligner/align.py")
        except (ValueError,OSError,KeyError,TypeError):
            send("needs_review",reason="verified_local_phonetic_runtime_unavailable");return
        try:
            cards=align_known_text(paths[k],entry,phonetic,lines);source="whisperx_candidate"
        except (ValueError,OSError,subprocess.SubprocessError):
            cards=None
            # Try isolated vocal on the same sample clock, not an accelerated audio waveform.
            from scipy.io import wavfile
            for method in ("demucs_plus","demucs_musdb"):
                if method not in weights:continue
                send("phonetic_recovery_running",method=method)
                try:
                    accompaniment,vocal=separate(root,weights[method],refs[k])
                    separated[method]=accompaniment
                    with tempfile.TemporaryDirectory(prefix="fastsync-vocal-") as tmp:
                        path=pathlib.Path(tmp)/"vocal.wav"
                        wavfile.write(path,RATE,np.clip(vocal,-1,1).astype(np.float32))
                        cards=align_known_text(path,entry,phonetic,lines)
                    source="whisperx_"+method+"_candidate"
                    break
                except (ValueError,RuntimeError,ImportError,OSError,subprocess.SubprocessError):
                    send("phonetic_recovery_unavailable",method=method)
            if cards is None:
                send("needs_review",reason="incomplete_reference_phonetic_alignment");return
    if [q["id"] for q in cards]!=[q["id"] for q in lines]:raise ValueError("occurrence mismatch")
    text_hashes={c["id"]:card_text_sha(c["text"]) for c in lines}
    annotation_hash=hashlib.sha256(json.dumps(cards,sort_keys=True,separators=(",",":"),allow_nan=False).encode()).hexdigest()
    send("reference_timing_candidate",referenceId=k,source=source,count=len(cards),referenceAnnotationSha256=annotation_hash)

    # The consumer can inspect a complete, identity-bound inventory during the audit.
    # Unprocessed rows have no times; the snapshot remains review-only.
    snapshots=[dict(line_id=c["id"],text_sha256=text_hashes[c["id"]],reference_start=float(c["start"]),reference_end=float(c["end"]),status="unprocessed",needs_review=True) for c in cards]
    binding=dict(bindingVersion=1,referenceId=k,referenceSha256=entry["sha256"],referenceAnnotationSha256=annotation_hash,referenceDuration=len(refs[k])/RATE,targetDuration=len(y)/RATE,total=len(cards),independentLyrics=False,requiresReview=True)
    def preview(rows,processed):
        prefix=0
        for q in rows:
            if "start" not in q:break
            prefix+=1
        send("audit_progress",**binding,processed=processed,proposed=sum("start" in q for q in rows),contiguousReviewPrefix=prefix,rows=copy.deepcopy(rows))
    # The existing selection is cached in FastSync; stream evaluates each occurrence.
    final=None
    for e in stream(engine,y,generation,{k:cards},metadata(target)):
        e={key:v for key,v in e.items() if key not in ("schema","generation","sequence","stage","elapsedSeconds","targetSha256","automaticProjection")}
        if "rows" in e:final=e
        else:
            if "row" in e:
                q=e["row"];q["text_sha256"]=text_hashes[q["line_id"]]
                processed=e["processed"]
                if not 1<=processed<=len(snapshots) or snapshots[processed-1]["line_id"]!=q["line_id"]:raise ValueError("progress inventory")
                snapshots[processed-1]=copy.deepcopy(q)
                send("transfer_progress",**e)
                if "start" in q:preview(snapshots,processed)
            else:send("transfer_progress",**e)
    if final is None:send("needs_review",reason="transfer_missing");return
    rows=final["rows"]
    # Early proposals already emitted. Auxiliary musical analysis cannot delay their delivery.
    send("structural_evidence",referenceId=k,referenceBoundaries=structure(refs[k]),targetBoundaries=structure(y))
    contours={}
    for role,item in (("reference",entry),("target",target)):
        if item.get("isolated_melody"):
            try:
                _,mel=decode(root,item["isolated_melody"])
                if abs(len(mel)-len(refs[k] if role=="reference" else y))>RATE*.02:raise ValueError("melody clock mismatch")
                contours[role]=pitch(mel)
                send("melodic_evidence",referenceId=k,role=role,frames=len(contours[role]),voiced=sum(v is not None for v in contours[role]),diagnosticOnly=True)
            except (ValueError,OSError,subprocess.SubprocessError):send("melodic_unavailable",role=role)
    if len(contours)==2:
        comparisons=[]
        # Compare only equal-duration acoustic proposals, not extrapolated sections.
        for q in rows:
            if "start" not in q or abs((q["end"]-q["start"])-(q["reference_end"]-q["reference_start"]))>.02:continue
            a,b=round(q["reference_start"]/.02),round(q["start"]/.02)
            n=round((q["reference_end"]-q["reference_start"])/.02)-5
            if n<10:continue
            u=contours["reference"][a:a+n];v=contours["target"][b:b+n]
            if len(u)==len(v)==n:comparisons.append(dict(line_id=q["line_id"],**compare_pitch(u,v)))
        send("melodic_comparison",referenceId=k,comparisons=comparisons,diagnosticOnly=True)
    # Fast first; only pay the CPU cost of complementary stages if gaps remain.
    if any("start" not in q for q in rows):
        send("complement_running",method="hpss")
        rows=recover(rows,percussion(refs[k]),percussion(y),"hpss_review")
    for method in ("demucs_plus","demucs_musdb"):
        if not any("start" not in q for q in rows):break
        if method not in weights:
            send("complement_unavailable",method=method,reason="verified_local_checkpoint_required");continue
        send("complement_running",method=method)
        try:
            if method in separated:
                accompaniment=separated[method]
                send("complement_reused",method=method)
            else:
                accompaniment,vocal=separate(root,weights[method],refs[k])
                contour=pitch(vocal)
                send("separated_vocal_evidence",method=method,frames=len(contour),voiced=sum(v is not None for v in contour),diagnosticOnly=True)
            rows=recover(rows,accompaniment,y,method+"_review")
        except (ValueError,RuntimeError,ImportError,OSError,subprocess.SubprocessError):
            send("complement_unavailable",method=method,reason="local_runtime_or_checkpoint_failed")
    prefix=0
    for q in rows:
        if "start" not in q:break
        prefix+=1
    for q in rows:q["text_sha256"]=text_hashes[q["line_id"]]
    result=dict(bindingVersion=1,referenceId=k,referenceSha256=entry["sha256"],referenceAnnotationSha256=annotation_hash,referenceDuration=len(refs[k])/RATE,targetDuration=len(y)/RATE,total=len(rows),processed=len(rows),proposed=sum("start" in q for q in rows),contiguousReviewPrefix=prefix,rows=rows,independentLyrics=False,requiresReview=True)
    # Complete base-path receipts remain reusable even if optional neural engines are installed.
    # Do not cache model-derived results until model runtime/weight identity is part of the key.
    if source=="bound_reference_annotations" and not any(str(q.get("status","")).startswith("demucs_") for q in rows):
        save_review_cache(root,key,result)
    send("audit_finished",**result)
    # No change to playback or approved profile. Consumer must validate the candidates.
def main():
    ap=argparse.ArgumentParser();ap.add_argument("manifest",nargs="?");ap.add_argument("--preflight",action="store_true");args=ap.parse_args()
    if args.preflight:
        modules={}
        for name in ("numpy","scipy","imageio_ffmpeg","librosa","essentia","synctoolbox","torch","torchaudio","whisperx"):
            try:
                installed=importlib.util.find_spec(name) is not None
                modules[name]={"present":installed,"version":importlib.metadata.version(name) if installed else None}
            except (ImportError,ValueError,importlib.metadata.PackageNotFoundError):modules[name]={"present":False,"version":None}
        print(json.dumps(dict(schema="fastsync-preflight-v1",modules=modules,baseReady=all(modules[k]["present"] for k in ("numpy","scipy","imageio_ffmpeg")),coverDependenciesPresent=all(modules[k]["present"] for k in ("librosa","essentia","synctoolbox")),neuralDependenciesPresent=all(modules[k]["present"] for k in ("torch","torchaudio")),phoneticDependencyPresent=modules["whisperx"]["present"],modelsVerified=False,automaticProjection=False)))
        return
    if not args.manifest:ap.error("manifest required")
    p=pathlib.Path(args.manifest).resolve(strict=True)
    if p.stat().st_size>2_000_000:raise ValueError("manifest size")
    run(p,lambda e:print(json.dumps(e,allow_nan=False,ensure_ascii=False),flush=True))
if __name__=="__main__":main()
