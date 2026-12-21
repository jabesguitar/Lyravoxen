"""Small public synthetic semantic qualification, no private corpus."""
import json,sys,time,tempfile
from brain_v9 import Brain, manifest, digest, EXTRA
from test_memory_engine import fixture
from neural_v9 import Encoder
s=fixture()
for k in EXTRA:s["facts"].append(dict(s["facts"][0],id=k,title=k,source="test:"+k))
s["documents"]=[
 dict(id="harm",title="Campo harmônico e harmonia funcional",text="As funções tonais, cadências, dominantes secundárias e inversões permitem comparar acordes de uma referência musical."),
 dict(id="ocr",title="Supervisão visual OCR",text="Reconhecimento óptico de caracteres em quadros de vídeo; processamento de letras visíveis na tela."),
 dict(id="tempo",title="Transferência temporal",text="Mapear o instante correspondente em duas gravações e alinhar ocorrências de versos, refrões e estrofes."),
 dict(id="queue",title="Fila transacional",text="Reiniciar após falha do serviço, recuperar checkpoint e evitar ingestão duplicada."),
 dict(id="backup",title="Cópia de segurança",text="Restaurar arquivos de um backup e conferir integridade pelo hash SHA-256."),
 dict(id="pitch",title="Melodia instrumental",text="Extrair alturas de notas e contornos melódicos sem voz humana.")
]
cases=[("qual função dos acordes que preparam a tônica?","harm"),("ler palavras que aparecem em imagens","ocr"),("ajustar os momentos de entrada das frases entre duas versões","tempo"),("processo caiu e preciso retomar sem duplicar itens","queue"),("recuperar dados após perda do disco","backup"),("reconhecer a sequência de notas sem canto","pitch"),("secondary dominants and harmonic functions","harm"),("restore archived files","backup")]
b=Brain(":memory:");m=manifest(s,{"fixture":True});h=digest(m);b.import_manifest(m,h)
start=time.perf_counter();e=Encoder(sys.argv[1]);load=time.perf_counter()-start
rows=[]
for q,target in cases:
    start=time.perf_counter();rank=e.rank(b,h,q);elapsed=time.perf_counter()-start
    lex=b.boot(h,q)["related"];hybrid=b.boot(h,q,rank)
    assert hybrid["obligations"]==b.boot(h,q)["obligations"] and hybrid["execution_permit"] is False
    rows.append(dict(target=target,neural_top5=target in rank[:5],neural_top1=target==rank[0],baseline_top5=target in lex[:5],hybrid_top5=target in hybrid["related"][:5],seconds=elapsed))
n=b.db.execute("select count(*) from embedding").fetchone()[0]
e.rank(b,h,cases[0][0]);assert n>0 and b.db.execute("select count(*) from embedding").fetchone()[0]==n
report=dict(model_revision=e.revision,model_load_seconds=load,cases=len(rows),baseline_top5=sum(r["baseline_top5"] for r in rows),neural_top5=sum(r["neural_top5"] for r in rows),neural_top1=sum(r["neural_top1"] for r in rows),hybrid_top5=sum(r["hybrid_top5"] for r in rows),cached_chunks=n,rows=rows,scope="public synthetic multilingual smoke only",promoted=False)
print("JABESMEMORY_V9_NEURAL "+json.dumps(report))
b.db.close()
