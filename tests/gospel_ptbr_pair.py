"""Fetch published contributor files at pinned revision, verify Git blob identity. No media committed."""
import hashlib,json,subprocess,sys
from pathlib import Path
import imageio_ffmpeg
root=Path(sys.argv[1]);root.mkdir(parents=True,exist_ok=True)
base="https://raw.githubusercontent.com/ChurchApps/WorshipCommonsContent/40a93ab6bfc8c6f2e7d5a2a3930804454cad0539/songs/pt/a-balada-da-cruz-baUQ3_e3fjr/sources/"
items=[("vocal.mp3","demoAudio.mp3",6762194,"30b9328efcef03d445fd54541c420fa7441229c8"),("instrumental.mp3","extra/accompaniment.mp3",6674497,"51b947453b42a50c91b4bce70a8720674bd4d1e6"),("timing.json","timing.json",10504,"920ab0d3940cae5afeeee1a79bc500a538d1cd61")]
evidence=[]
for name,src,size,sha in items:
    out=root/name
    subprocess.run(["curl","--fail","--location","--max-time","60","--max-filesize","12000000","--output",str(out),base+src],check=True)
    raw=out.read_bytes()
    if len(raw)!=size or hashlib.sha1(f"blob {size}\0".encode()+raw).hexdigest()!=sha:
        raise ValueError("upstream git blob mismatch: "+name)
    evidence.append({"name":name,"source":base+src,"sha256":hashlib.sha256(raw).hexdigest()})
    if name.endswith(".mp3"):
        subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(out),"-ac","1","-ar","22050","-c:a","pcm_s16le",str(out.with_suffix(".wav"))],check=True)
(root/"provenance.json").write_text(json.dumps({"source":"ChurchApps/WorshipCommonsContent","title":"A Balada Da Cruz","year":2001,"reference_timing":"publisher-generated faster-whisper, not independent human annotation","files":evidence},indent=2))
