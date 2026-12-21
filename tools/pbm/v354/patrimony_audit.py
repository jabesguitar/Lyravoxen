"""Eleven capability families: inventory only, no inference certification."""
import hashlib,json,pathlib,sys
original,app,worker,out=map(pathlib.Path,sys.argv[1:])
def sha(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
groups={
 'partial_sync':['blind_phrase_draft.py','v264_cooperative_review.py'],
 'visual_ocr':['video_caption_evidence.py','v248_visual_supervisor.py','v249_fast_visual.py','v250_visual_worker.py'],
 'contextual_identity':['v238_gospel_discovery.py','v239_hymnal_discovery.py','v244_youtube_context.py','source_guided_text.py','source_index.json'],
 'sung_reference':['v245_vocal_reference.py','v246_adaptive_search.py'],
 'instrumental':['v242_evidence_router.py','shared_backing_matcher.py','v98_verified_backing.py'],
 'phonetic_backing':[],
 'harmony_bass_rhythm_structure':['v243_harmony_identification.py','v338_bass_rhythm_review.py','v236_structural_evidence_builder.py'],
 'vocal_separation':[],
 'continuous_transfer':['v279_dense_clock.py','v283_dense_worker.py','v203_tonal_clock_alignment.py'],
 'evidence_fusion':['v247_unified_discovery.py','v264_cooperative_review.py'],
 'uncertain_regions':['v338_bass_rhythm_review.py','v264_cooperative_review.py']}
result={}
for name,files in groups.items():
    result[name]={'files':{f:sha(worker/f) for f in files if (worker/f).is_file()},'missing':[f for f in files if not (worker/f).is_file()],'scope':'presence_only' if files else 'requires_runtime_model_audit'}
assert not any(r['missing'] for r in result.values()),result
old=original/'ai'/'acoustic-worker'; new=app/'ai'/'acoustic-worker'
assert (old/'runtime'/'python.exe').is_file()
files=[p for p in old.rglob('*') if p.is_file() and p.suffix!='.pyc']
missing=[];changed=[]
for p in files:
    q=new/p.relative_to(old)
    if not q.is_file():missing.append(str(p.relative_to(old)))
    elif p.stat().st_size!=q.stat().st_size or sha(p)!=sha(q):changed.append(str(p.relative_to(old)))
assets=[p.relative_to(app).as_posix() for p in app.rglob('*') if p.is_file() and any(k in p.name.lower() for k in ('whisper','demucs','uvr','phonetic','wav2vec','ctc','vocal','separat'))]
r={'groups':result,'inherited_files':len(files),'inherited_missing':missing,'inherited_changed':changed,'candidate_asset_names':assets[:250],'asset_list_truncated':len(assets)>250,'model_inference_verified':False,'projection_authority':False}
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(r,indent=2),encoding='utf8')
print('V354_PATRIMONY '+json.dumps({'groups':len(groups),'checked_nonempty_groups':sum(bool(f) for f in groups.values()),'inherited_files':len(files),'missing':missing,'changed':changed,'model_inference_verified':False}),flush=True)
assert not missing and not changed,r
