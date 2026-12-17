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
    if re.search(r"\b(automacao|noturn\w*|fila|agend\w*)\b",s):capabilities.append("orchestration")
    is_design=design and action and not excluded
    blocked=is_design and "lyravoxen" in p and not functional_accepted
    if is_design and not blocked:capabilities.extend(["hallmark","impeccable","frontend-design"])
    return {"capabilities":capabilities,"design_deferred":blocked,"execution_requires_runtime":True,"paid_services":False}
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
    print("JABESENGINE_INTENT_ROUTER 10/10 PASS")
