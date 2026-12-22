"""Bounded WebView preview batch. No network or audio, no saved images."""
import base64, hashlib, json, math, sys
from v248_visual_supervisor import Binding, coordinate
from v248_visual_supervisor import Evidence, normalized
from v249_fast_visual import recognize_batch

def analyze(request):
    binding = Binding(**request['binding'])
    frames = request['frames']
    if not 2 <= len(frames) <= 6:
        raise ValueError('batch')
    images = {}
    last = -1
    for f in frames:
        t = f['seconds']
        if not math.isfinite(t) or t < 0 or t <= last or (last >= 0 and t-last > 1.6):
            raise ValueError('clock discontinuity')
        last = t
        png = base64.b64decode(f.pop('png'), validate=True)
        if not png.startswith(b'\x89PNG\r\n\x1a\n') or len(png)>4000000:
            raise ValueError('surface')
        key = hashlib.sha256(png).hexdigest()
        f['key'] = key
        images[key] = png
    found = dict(zip(images,recognize_batch(list(images.values())),strict=True))
    cards = []
    prev = None
    for f in frames:
        text, conf = found[f['key']]
        key = normalized(text)
        t = f['seconds']
        if len(key)<8 or len(text)>1000 or conf<70 or not math.isfinite(conf):
            prev = None
            continue
        if prev and key == prev[0]:
            if cards and cards[-1]['end']==prev[1] and normalized(cards[-1]['text'])==key:
                cards[-1]['end']=t
            else:
                cards.append(dict(start=prev[1],end=t,text=text,timing_kind='visible_card_not_vocal_onset'))
        prev=(key,t)
    dynamic=len({normalized(c['text']) for c in cards})>=2
    obs=[Evidence(binding,'visual','dynamic','surface:'+frames[0]['key'],True,False,0.)] if dynamic else []
    return coordinate(binding,obs,dict(cards=cards,projection_authority=False,lyrics_verified=False))

if __name__=='__main__':
    print(json.dumps(analyze(json.load(sys.stdin.buffer)),ensure_ascii=True,allow_nan=False))
