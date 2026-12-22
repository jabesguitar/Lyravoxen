import base64,json,os,sys
from PIL import Image,ImageDraw,ImageFont
from io import BytesIO
from live_visual import analyze
def frame(s):
    img=Image.new('RGB',(920,170),'black')
    ImageDraw.Draw(img).text((60,50),s,fill='white',font=ImageFont.truetype(sys.argv[1],48))
    out=BytesIO()
    img.save(out,'PNG')
    return base64.b64encode(out.getvalue()).decode()
lines=['Uma nova mensagem','Outra palavra cantada']
a,b=map(frame,lines)
def run(imgs,times):
    return analyze(dict(binding=dict(recording='ir6ZZQAphPE',session='fixture',revision='unit'),
        frames=[dict(seconds=t,png=x) for x,t in zip(imgs,times)]))
r=run([a,a,b,b,a,a],[1,1.5,2,2.5,3,3.5])
cards=r['visual_candidate']['cards']
print(cards)
assert [c['text'] for c in cards]==[lines[0],lines[1],lines[0]]
assert r['plan'] is None and not r['projection_authority'] and r['signals']['visual']=='dynamic'
assert not run([a,b],[0,0.5])['visual_candidate']['cards']
for ts in [[2,1],[1,4],[1,float('nan')],[1,1]]:
    try: run([a,a],ts)
    except ValueError: continue
    raise AssertionError(ts)
print('V389 live visual OCR passed (fixture only)')
if len(sys.argv)>2:
    with open(sys.argv[2],'w') as file:
        json.dump(dict(binding=dict(recording='ir6ZZQAphPE',session='fixture',revision='unit'),
             frames=[dict(seconds=t,png=x) for t,x in zip([1,1.5,2,2.5],[a,a,b,b])]),file)
