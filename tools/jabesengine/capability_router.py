"""Deterministic capability selection for the JABESENGINE request dispatcher.
Selection only: does not launch scripts, external services or modify products.
"""
import re,unicodedata
def normalize(text):
    return unicodedata.normalize("NFKD",text).encode("ascii","ignore").decode().lower()
def route(request,project="",functional_accepted=False):
    s=normalize(request);p=normalize(project)
    # Explicit exclusions override lexical matches.
    excluded=bool(re.search(r"\b(?:sem (?:alterar|mudar|mexer n[oa]) (?:o |a )?(?:layout|design|interface)|nao (?:alter\w*|mud\w*|redesenh\w*) (?:o |a )?(?:layout|design|interface)|nao (?:ativar|usar) (?:o |as )?design)\b",s))
    design=bool(re.search(r"\b(design|redesign|redesenh\w*|layout|tipografia|paleta|identidade visual|interface visual|aparencia|visual|site|landing page|frontend|front-end|cartaz|banner|logo|ux|ui)\b",s))
    action=bool(re.search(r"\b(cri\w*|faz\w*|fac\w*|desenvolv\w*|melhor\w*|corrig\w*|correc\w*|mud\w*|alter\w*|redesenh\w*|redesign|audit\w*|refin\w*|ajust\w*|design|projet\w*)\b",s))
    sync=bool(re.search(r"\b(sincron\w*|playback\w*|instrumental\w*|melodia|harmonia|letras|acustic\w*)\b",s))
    capabilities=[]
    if sync:capabilities.append("audio-engine")
    if re.search(r"\b(bug|erro|falha|test\w*|compil\w*|program\w*|codigo|depur\w*)\b",s):capabilities.append("superpowers")
    if re.search(r"\b(agente\w*|harness|subagente\w*)\b",s):capabilities.extend(["deepseek-harness","gemlatch"])
    if re.search(r"\b(transcri\w*|reconhecimento de voz|ditado|fonetica)\b",s):capabilities.extend(["handy","whisper-cpp"])
    if re.search(r"\b(narracao|sintese de voz|text.to.speech|tts)\b",s):capabilities.append("chatterbox")
    if re.search(r"\b(download|baix\w*|extrair audio|importar audio)\b",s):capabilities.append("yt-dlp")
    if re.search(r"\b(navegador|browser|web scraping|automacao web)\b",s):capabilities.append("obscura")
    if re.search(r"\b(servidor|hospedagem|infraestrutura|oracle cloud)\b",s):capabilities.append("oracle-cloud")
    if re.search(r"\b(automacao|noturn\w*|fila|agend\w*)\b",s):capabilities.append("orchestration")
    is_design=design and action and not excluded
    blocked=is_design and "lyravoxen" in p and not functional_accepted
    if is_design and not blocked:capabilities.extend(["hallmark","impeccable","frontend-design"])
    return {"capabilities":list(dict.fromkeys(capabilities)),"execution_policy":"local_or_verified_free_only","paid_fallback":False,"automatic_registration":False,"auto_schedule":False,"design_deferred":blocked,"execution_requires_runtime":True,"paid_services":False}
if __name__=="__main__":
    cases=[
      ("Crie um site para minha igreja","novo",False,True),
      ("Faça uma correção de design","novo",False,True),
      ("Melhore o layout do aplicativo","novo",False,True),
      ("Redesenhe a interface visual","Lyravoxen",False,False),
      ("Redesign do Lyravoxen","Lyravoxen",True,True),
      ("Avance no sincronismo dos playbacks sem alterar o layout","Lyravoxen",False,False),
      ("Corrija as letras e não altere o design","Lyravoxen",True,False),
      ("Automação noturna do motor","Lyravoxen",False,False),
      ("Crie um banner","novo",False,True),
      ("Audite a tipografia","novo",False,True),
    ]
    for prompt,project,accepted,expected in cases:
        r=route(prompt,project,accepted)
        assert ("hallmark" in r["capabilities"])==expected,(prompt,r)
        assert not r["paid_services"]
    extra=[
       ("Corrija a falha do programa","superpowers"),("Use agentes de automação","deepseek-harness"),
       ("Transcrição de voz","whisper-cpp"),("Crie uma narração","chatterbox"),
       ("Importar áudio autorizado","yt-dlp"),("Automação web no navegador","obscura"),
       ("Crie um servidor","oracle-cloud")]
    for prompt,expected in extra:
        r=route(prompt,"novo",False)
        assert expected in r["capabilities"],(prompt,r)
        assert not r["paid_fallback"] and not r["automatic_registration"] and not r["auto_schedule"]
    print("JABESENGINE_INTENT_ROUTER 17/17 PASS")
