"""Readable, source-scoped continuation receipt using the existing PBM guard.
No audio processing, scheduling, private data export or product mutation.
"""
import argparse, datetime, json, pathlib
import retomada_guard as guard

# Historical technical inventory; review against newest private checkpoint and code
# before changing integration status. A successful experiment is not a shipped feature.
INVENTORY=[
 ("Perfil correto e reparo parcial","integracao_controlada_V324","50701458653","Preservar perfil correto e tempos manuais; reparos em revisao."),
 ("Supervisao visual/OCR","integracao_controlada_V324","50701458653","V249/V302: benchmarks de fixture visual, nao motor inteiro."),
 ("Harmonia/tonalidade e estrutura","candidato_V336_V337","50716231437","16/16 desenvolvimento; 13/16 outros trechos do mesmo par; sem autoridade de projecao."),
 ("Baixo, ritmo e repeticao acustica","candidato_V336_V337","50715568717","Especialistas seletivos; nao afirmar integracao WPF."),
 ("Melodia instrumental","qualificacao_real_pendente","2667412431742","R3: referencia e alinhamento ainda exigem qualificacao."),
 ("Fonetica/backing vocal","qualificacao_real_pendente","50670566137","V301 CTC 6/20; nao equiparar coral MEC a backing gospel."),
 ("Relogio e transferencia temporal","evidencia_parcial_MEC","50670566137","44/48 propostas; nao precisao humana."),
 ("Descoberta contextual e associacao","integracao_parcial","2667412431742","V244-V247 existentes; resolver referencia/intervalos autorizados."),
 ("Preparacao e revisao WPF","integracao_controlada_V324","50701458653","250 controles; novas propostas estruturais nao integradas nesta base."),
 ("Player/projecao","preservar","50715283379","Resultado remoto nao prova falha de campo; nao repetir E150.")
]
def source_url(id):
    return ("https://github.com/"+guard.REPO+"/actions/runs/" if len(id)==11 else "https://app.box.com/file/")+id
def split_runs(rows):
    rows=[r for r in rows if str(r.get("headBranch","")).startswith(("candidate/","lab/"))]
    active=[r for r in rows if r.get("status") in ("queued","in_progress","waiting","pending","requested")]
    terminal=[r for r in rows if r.get("status")=="completed"]
    unknown=[r for r in rows if r not in active and r not in terminal]
    return active,terminal,unknown
def self_test():
    rows=[{"headBranch":"candidate/a","status":"completed","conclusion":"success"},
          {"headBranch":"candidate/b","status":"in_progress","conclusion":""},
          {"headBranch":"candidate/c","status":"completed","conclusion":"failure"},
          {"headBranch":"continuity/pbm-startup","status":"in_progress"},
          {"headBranch":"lab/x","status":"unrecognized"}]
    a,t,u=split_runs(rows)
    assert len(a)==1 and len(t)==2 and len(u)==1
    assert t[1]["conclusion"]=="failure" and all(x["status"]!="completed" for x in a)
    assert len({x[0] for x in INVENTORY})==len(INVENTORY)==10
    assert source_url("50701458653").endswith("/runs/50701458653")
    assert source_url("2667412431742").endswith("/file/2667412431742")
    print("PBM_REPORT_SELF_TEST OK")
def build():
    records=guard.live()
    metrics=guard.check_evidence(records)
    rows=json.loads(guard.gh("run","list","--limit","40","--json","databaseId,headBranch,headSha,name,status,conclusion,updatedAt,url"))
    a,t,u=split_runs(rows)
    return {
      "audit_utc":datetime.datetime.now(datetime.timezone.utc).isoformat(),
      "scope":"live pinned CI evidence + 40 most recent repo runs; not exhaustive; private-source freshness must be verified separately",
      "historical_baselines":metrics,
      "v324":{"run":50701458653,"commit":"5c23aa2158cf82695ad667007249325987136404","dll_sha256":"E256AD25EDBA2AD9892798AB6F8E58490E3736C2A064F936FB3FAAC11422B443","scope":"223 + 27 controls; not production release"},
      "inventory":[{"component":n,"checkpoint_status":s,"evidence":source_url(id),"limit":l} for n,s,id,l in INVENTORY],
      "observed_active_candidate_runs":a,
      "observed_terminal_candidate_runs":t[:8],
      "unclassified_candidate_runs":u,
      "priorities":["Verificar checkpoint privado e estado de integracao atual antes de agir","Preservar R1/R2, player e controles V324","Integrar especialistas V336/V337 em revisao com binding de referencia, medir latencia e negativos","Fechar associacao autorizada R5/T1 e qualificar R3/R4 em repertorio real","Certificacao 6/9 separada: corpus independente e adjudicacao"],
      "do_not_repeat":["E150 remoto sem nova causa","OCR generico ja qualificado","ASR em playback puro sem sinal vocal","Repeticao sem hipotese nova"],
      "private_sources_verified_by_this_script":False,
      "execution_permit":False
    }
def markdown(r):
    m=r["historical_baselines"]
    lines=["# LYRAVOXEN | Recibo de retomada","",r["audit_utc"],r["scope"],"",
           "## Conquistas verificadas","",
           f"- V324: {m['windows_controls']}/250 controles; run 50701458653.",
           f"- OCR visual 18s: {m['visual_18s_record_x']:.5f}x e {m['visual_18s_repeat_x']:.5f}x.",
           f"- MEC: {m['mec_proposals'][0]}/{m['mec_proposals'][1]} propostas, nao precisao global.",
           f"- V336: {m['structure_development'][0]}/16; V337: {m['structure_same_pair_holdout'][0]}/16, mesmo par reservado.",
           "- Certificacao independente nao estabelecida por esses logs.","","## Inventario por especialidade",""]
    for x in r["inventory"]:lines.append(f"- {x['component']}: {x['checkpoint_status']}. {x['limit']} [{x['evidence']}]({x['evidence']})")
    for key,title in (("observed_active_candidate_runs","Execucoes ativas observadas"),("observed_terminal_candidate_runs","Execucoes terminais recentes"),("unclassified_candidate_runs","Estados nao classificados")):
        lines.extend(["",f"## {title}",""])
        if not r[key]:lines.append("Nenhuma nesta janela consultada; nao afirma ausencia global.")
        for x in r[key]:lines.append(f"- {x['databaseId']} | {x['name']} | {x['status']} | {x.get('conclusion') or 'sem conclusao'} | {x['url']}")
    lines.extend(["","## Proximas prioridades",""]+["- "+x for x in r["priorities"]]+["","## Evitar retrabalho",""]+["- "+x for x in r["do_not_repeat"]]+["","Sem permissao de execucao. Consultar fontes privadas e validar plano antes de alterar codigo."])
    return "\n".join(lines)+"\n"
if __name__=="__main__":
    a=argparse.ArgumentParser()
    a.add_argument("--self-test",action="store_true")
    a.add_argument("--output",type=pathlib.Path)
    o=a.parse_args()
    if o.self_test:self_test()
    if o.output:
        r=build();o.output.mkdir(parents=True,exist_ok=True)
        (o.output/"retomada.json").write_text(json.dumps(r,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
        (o.output/"retomada.md").write_text(markdown(r),encoding="utf-8")
        print("PBM_REPORT "+json.dumps({"active":len(r["observed_active_candidate_runs"]),"terminal":len(r["observed_terminal_candidate_runs"]),"inventory":len(r["inventory"]),"metrics":r["historical_baselines"],"execution_permit":False}))
