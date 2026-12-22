"""Run bundled discovery and exact metadata checks without network player or text logging."""
import json, tempfile
from pathlib import Path
from v247_unified_discovery import Cache,FieldNetwork,run
from v238_gospel_discovery import query,norm,clean,row_candidate
cases=[
 ('VtyFk53KwKU','Não Me Deixe Esquecer','Valesca Mayssa'),
 ('M0phH2a8iFw','Chuva de Verão','Cícero Nogueira'),
 ('Ef401t63KpU','Autor da Vida','Aline Barros'),
 ('9v38mP5qBoQ','Fidelidade','Danielle Cristina'),
 ('4zIwbXuygkY','Face a Face','Harpa Cristã'),
 ('yJ_KVNusxzQ','Guarda o Que Tens','')]
def probe(db,id,title,artist):
    net=FieldNetwork(db,8)
    state=run(id,net,Cache(db))
    meta=state.get('metadata') or {}
    usable=[c for c in state['lyrics_candidates'] if c['has_plain'] and not c['instrumental']]
    result=dict(id=id,title=title,channel=meta.get("author_name","")[:80],metadata=meta.get('title','')[:128],
        candidates=len(usable),requests=net.calls,issues=state.get("failure_codes",[]),
        matching=[c['id'] for c in usable if clean(c['title'])==clean(title) and clean(c['artist'])==clean(artist)],
        authority=False)
    print("CAT414",json.dumps(result,ensure_ascii=True),flush=True)
    return result
with tempfile.TemporaryDirectory() as td:
    results=[probe(Path(td)/'test.sqlite',*case) for case in cases]
Path('catalog414.json').write_text(json.dumps(results))
