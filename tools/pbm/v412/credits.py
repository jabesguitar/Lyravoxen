"""Read only public metadata. Discard catalogue text before logging."""
import json,urllib.request,urllib.parse,os
from v238_gospel_discovery import clean
pairs=[('Não Me Deixe Esquecer','Valesca Mayssa'),('Chuva de Verão','Cícero Nogueira'),('Chuvas de Verão','Cícero Nogueira'),('Face a Face','Harpa Cristã'),('Guarda o Que Tens','Lauriete')]
for title,artist in pairs:
    for params in [dict(track_name=title,artist_name=artist),dict(track_name=title)]:
        try:
            url='https://lrclib.net/api/search?'+urllib.parse.urlencode(params)
            with urllib.request.urlopen(urllib.request.Request(url,headers={'User-Agent':'Lyravoxen-Discovery/1.0'}),timeout=9) as r:
                rows=json.loads(r.read(2_000_000))
            found=[(x.get('id'),x.get('trackName'),x.get('artistName')) for x in rows if x.get('plainLyrics') and not x.get('instrumental')]
            print('CREDIT',title,len(rows),len(found),list(dict.fromkeys(x[2] for x in found))[:15],[(i,n,a) for i,n,a in found if clean(artist) in clean(a)][:5])
        except Exception as ex:print(type(ex).__name__)
key=os.getenv('YT_KEY')
if key:
    ids='VCYKcIphGb4,xkQCzSNRGCs,safY_Kko1tY,uI9k8WQ98TY'
    u='https://www.googleapis.com/youtube/v3/videos?part=snippet&id='+ids+'&fields=items(id,snippet(title,channelTitle,description))'
    with urllib.request.urlopen(urllib.request.Request(u,headers={'X-Goog-Api-Key':key}),timeout=10) as r:
        for item in json.loads(r.read())['items']:
            s=item['snippet'];lines=s['description'].splitlines()
            print('CLIP',item['id'],s['title'],s['channelTitle'],len(lines),[(i,x[:28]) for i,x in enumerate(lines) if 'letra' in clean(x)][:3])
else:print('no API key')
