from pathlib import Path
import sqlite3,datetime,sys,json
root=Path('budget434')
root.mkdir(exist_ok=True)
with sqlite3.connect(root/'discovery.sqlite') as c:
    if sys.argv[1]=='prepare':
        c.execute("create table usage(day text,provider text,n integer,primary key(day,provider))")
        for delta in range(2):
            day=datetime.datetime.now(datetime.timezone.utc).date()+datetime.timedelta(days=delta)
            c.execute('insert into usage values(?,?,20)',(day.isoformat(),'youtube_oembed'))
    else:
        row=c.execute('select payload from discovery_v351 where mode like ? and id=?',('%:432:%','M0phH2a8iFw')).fetchone()
        assert row
        obj=json.loads(row[0])
        assert obj['metadata']['title']=='Chuva de Verão - Cícero Nogueira (Playback)'
        assert not any(s.startswith('youtube_oembed:') for s in obj['failure_codes'])
        assert c.execute("select min(n),max(n) from usage where provider='youtube_oembed'").fetchone()==(20,20)
        print('BUDGET434 C# to worker, saturated 20/20 unchanged, same-ID metadata reused')
