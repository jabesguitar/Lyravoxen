"""Verifica a preservação do V120 e rejeição de dados trocados."""
import json,sys
from pathlib import Path
from edge121 import run
def verify(old,new,root):
    changed=[]
    nodes=[root/n for n in ('1','36','3')]
    rejected=0
    for i,d in enumerate(nodes):
        a,b=[json.loads((p/str(i)/'prediction.json').read_bytes()) for p in (old,new)]
        assert len(a['rows'])==len(b['rows'])
        for u,v in zip(a['rows'],b['rows']):
            if u['start'] is not None: assert u==v
            elif v['start'] is not None: changed.append([d.name,v['line_id']])
        for other in nodes:
            if d==other:continue
            try:run(None,other,old/str(i),None,None)
            except ValueError as ex:
                if str(ex)!='identity':raise
                rejected+=1
            else:raise ValueError('troca de mídia aceita')
    assert changed==[['1','1.4'],['36','1.1']] and rejected==6
    print(json.dumps(dict(unchanged=16,changed=changed,rejectedWrongReceipt=rejected)))
if __name__=='__main__':verify(*map(Path,sys.argv[1:]))
