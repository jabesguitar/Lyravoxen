## LYRAVOXEN_CONTINUITY_V9_YOUTUBE_ONLY — ponte de retomada (16/12/2026)
Fonte de verdade: https://github.com/jabesguitar/Lyravoxen/blob/feature/ai-sync-original-left/docs/CONTINUIDADE_INTEGRADA_V9.md
Recuperação Go recebida: https://github.com/jabesguitar/Lyravoxen/blob/feature/ai-sync-original-left/docs/RECUPERACAO_HISTORICO_GO_2026-12-16.md
#4171 7/7, 5/9 funcional. #4172 SHA e638e354: sync-engine Windows/Ubuntu verdes; cloud-worker falhou no continuity_guard porque os cabeçalhos históricos deslocaram o marcador V9 para além dos 4000 caracteres (já ocorria no HEAD documental anterior). Correção: manter ponte V9 no topo dos quatro arquivos; preservar histórico e guardas, não contar CI como prova acústica. Candidato de preenchimento simples implementado, não persistido. Novo CI deve validar candidato e guardas; sem reexecutar o player bloqueado como nova prova funcional. Não pedir novamente arquivos Go/captura 07/12; sem custos e sem mudanças em main/Equipe/Android.
## Retomada 16/12/2026 — incidente noturno e delta de cobertura
[Incidente confirmado às 09h56](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7771402938): automação durou 16,7s, último CI #4173 7/7 às 01h43, sem novos runs após 01h40, sem prova de agentes externos. Não repetir disparo único + fila finita como autonomia contínua. Exigir executor persistente comprovado, sem custo. Delta: persistir proposta de frases faltantes do perfil exato em diário coverage-v1 content-addressed, revalidar ficha/perfil e bytes antes de construir rascunho, sem gravar cadastro nem alterar player; testes de idempotência, composição alterada e adulteração. Próximo: integrar revisão e salvamento existente com metadados de ocorrência; prova acústica real. 5/9 até evidência. #4173 SHA 5d31a683, laboratório 49719887645 4/4. CI novo pendente.
## Delta aprovado em laboratório — cobertura no Cadastro de Letras (16/12/2026)
#4174 run 49802416441 7/7, SHA d2e8f03; Basic Pitch #13 success. Candidato 209afed: timeline verde, WPF BG1002 splash ausente no workflow isolado. Corrigido ambiente em a8e8a2c, run 49804149193 success (WPF e timeline); não transplantar workflow candidato. Integrar apenas código, Ajuda e teste. Menu existente Revisar correções de tempo reabre proposta íntegra, apresenta sequência completa, revalida antes/depois do diálogo, prepara rascunho sem mudar Ao Vivo; novos tempos continuam NeedsReview. Salvar permanece no fluxo transacional existente, sem declarar validação. Teste de edição isolada passou. Próximo: identidade explícita de refrões/ocorrências e cobertura de cartões estruturados; CI integral deste novo delta ainda pendente, sem prova acústica independente; 5/9. Incidente noturno issue #168 preservado. 
## Integração de três candidatos aprovados — 16/12/2026
#4175 run 49804502436 7/7, Basic Pitch #14 success. Refrões: 126b2ec run 49805400030 WPF+timeline success, seis regressões de ocorrência/cartão, preservação manual, rejeição de identidade conflitante; erro CS0136 anterior corrigido. Laboratório e424316 run 49805272912 success em Windows 2022, PowerShell 5.1 e 7: manifesto SHA-256 e comparação real publicado/ZIP #4174; novo kit verifica host/guest, kit antigo diagnóstico não verificado; AppVeyor preparado, não conectado. Snapshot 7143446 run 49805707540 success, duas regressões de clone profundo, revisão e metadados Pedidos/Próxima. Integrar arquivos funcionais, testes combinados e receita de laboratório; não transplantar workflows one-shot. CI integral do novo SHA pendente. #4174 FlaUI abriu WPF, quatro IDs erro 150, zero amostras acústicas; 5/9. Preservar fluxo, player/layout, Ajuda e Controle Remoto, custo zero, registros anti-erro noturno. Próximo: revisão de sincronismo antecipado com estrutura, verificação acústica real, host externo legítimo.
## Retomada de engenharia — guarda R5 e dois candidatos aprovados (16/12/2026)
Integração e316063 (#4176 run 49807154406) falhou no guard R5 porque a clonagem passou ao método de snapshot; Windows/Linux motor e Playwright verdes, Basic Pitch #15 verde. Correção 5c9aee2 reutiliza copiador canônico de cues e verifica delegação, estrutura e flags; #4177 run 49807591785 cloud guard/Windows/Linux/Playwright/build aprovados na última consulta, FlaUI/checkpoint a confirmar. Basic Pitch #16 49807591782 success. Candidato identidade 4fc71c9 run 49807742210 success (WPF, guard, timeline): revisão incorpora seções, ordem, ajustes e identidade; evita aplicar resposta obsoleta e calcula cobertura preliminar sem fingir duração real. Candidato inicial 32d0301 run 49808045252 success (WPF, guard, cinco regressões): fonte exata completa já Validated recupera linhas/cartões canônicos quando zero cues, preserva a rota legada e não substitui tempos existentes. Blocos reconciliados, validar conjuntamente após CI Principal terminal. Diagnóstico pós-publicação 81bba05 run 49808539502 pendente: observa antecedência real no relógio do player sem captura de mídia, não prova onset acústico. 5/9; sem main/Equipe/Android, sem gasto, player/layout preservados. Protocolo noturno antigo permanece, executor persistente externo não confirmado.





<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "d2b32bef8948f1f7412a17d67a4b35feba64f001",
  "run": {
    "id": 49717128932,
    "number": 4171,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "d2b32bef8948f1f7412a17d67a4b35feba64f001",
    "run_id": 49717128932,
    "number": 4171
  },
  "objective": "Recuperar continuidade Go e verificar candidato de preenchimento sem mutação; restaurar ponte V9",
  "cause": "#4172 job 153158535118 falhou no continuity_guard por marcador fora de 4000 caracteres; #4171 diagnosticava cobertura sem criar candidato",
  "existing_assets": [
    "#4171 run 49717128932",
    "portable 16961248718",
    "Native-Lab-Kit 16962347815",
    "SavedTimelineSelectiveRepair",
    "continuity_guard.py",
    "RECUPERACAO_HISTORICO_GO_2026-12-16.md"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/Services/SavedTimelineSelectiveRepair.cs",
    "src/Lyravoxen.Desktop/MainWindow.SavedTimelineAudit.cs",
    "tests/Lyravoxen.TimelineTests/Program.cs",
    "tests/continuity_guard.py",
    "AGENTS.md",
    "MEMORIA_CONTINUA.md",
    "RETOMADA_ATUAL.md",
    "docs/LYRAVOXEN_CURRENT_STATE.md",
    "docs/CONTINUIDADE_INTEGRADA_V9.md",
    "docs/RECUPERACAO_HISTORICO_GO_2026-12-16.md",
    "docs/CATALOGO_ENGENHARIA_JABESGUITAR.md"
  ],
  "tests": [
    {
      "name": "V9 and Go continuity pointers",
      "action": "targeted",
      "reason": "Restore existing guard and verify the newly recovered summary is permanently linked",
      "evidence": "#4172 job 153158535118 failure"
    },
    {
      "name": "Exact missing timing candidate",
      "action": "ci-integration",
      "reason": "Verify missing line, preservation, ambiguity, conflicting timing, wrong recording and duration",
      "evidence": "New timeline tests after #4171"
    },
    {
      "name": "Windows integration",
      "action": "ci-integration",
      "reason": "Previous build could not run because cloud-worker failed",
      "evidence": "#4171 last green; #4172 source change pending full compile"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## Handoff final #4171 — 16/12/2026
Incidente anti-erro/proatividade: o assistente sugeriu receber exportação Go de ~500 MB nesta conversa extensa antes de planejar sua transferência; operador identificou risco de interrupção e retrabalho. Prevenir: antes de solicitar arquivos volumosos, avaliar escopo/contexto, separar fontes essenciais e anexos sob demanda, preparar checkpoint e nova conversa. Não afirmar conhecimento da capacidade restante exata de tokens. Operador já extraiu exportação. Arquivos relatados: conversations 000/001/002 e demais partes, conversation summaries, export manifest, asset file names, numerosos file_000..., index/library/shared conversations, user/settings, sites/ads/notices. Priorizar partes de conversas, resumos e manifesto; anexos apenas quando relevantes e solicitados, não exigir dados pessoais/settings nem centenas de arquivos. Nomes/extensões exatos a verificar nos anexos efetivamente recebidos. Ainda não recebidos. Não publicar exportação integral nem dados pessoais/segredos. Recuperar cronologia, requisitos, tecnologias, plataforma virtual antiga, protocolos, agentes e decisões; distinguir ideia de implementação/prova; deduplicar e preservar registros anteriores; continuar engenharia sem reiniciar. 
#4171 run 49717128932 concluído 7/7; job 153152671537 confirma duas regressões de cobertura parcial e refrão ambíguo. Job 153154715317 confirma erro 150 nos quatro IDs, incluindo controle; nenhuma prova acústica nova. Basic Pitch #10 aprovado. Código compilado d2b32bef8948f1f7412a17d67a4b35feba64f001. Artefatos: Continuity-4171 16962657018, portable 16961248718, installer 16962824021, Native-Lab-Kit 16962347815, Native-YouTube-Lab 16962419062. Pacote de continuidade corresponde ao SHA compilado, não contém commits documentais posteriores; ler HEAD da branch para atualização. Marco 5/9; não promover por CI. Próxima conversa: operador enviará compilação #4171, comando e arquivos Go selecionados. Não gerar build só por atualização documental. Preservar os quatro cenários, fluxo Pedidos/Próxima/Ao Vivo, áudio/player/layout funcional, antecipação 1s, salvamento validado, custos zero, auditoria final e variante Equipe somente após aceite e pedido. Não pedir novamente captura de 07/12.

## Retomada obrigatória — recuperação do histórico Go (16/12/2026)
O operador escolheu enviar em NOVA conversa a exportação do ChatGPT Go (~500 MB) para recuperar a ideia original e as decisões que se perderam. Arquivo ainda NÃO recebido. Não pedir o envio nesta conversa. Ler primeiro docs/CONTINUIDADE_INTEGRADA_V9.md, docs/PROTOCOLO_PRESERVACAO_CONHECIMENTO_V10.md, docs/PROTOCOLO_ANTI_REDUNDANCIA_V11.md e docs/REQUISITO_MOTOR_QUATRO_SITUACOES.md. Preservar histórico abaixo. 
Incidente anti-erro: ideia original foi diluída/dissipada durante continuidade; operador reafirma que o aplicativo (player, projeção interna e externa) já funcionava antes do projeto. Objetivo é motor único Pedidos/Próxima/Ao Vivo: (1) conferir e preservar letra/tempos corretos; (2) reparar/completar/reconstruir tempos da letra correta; (3) detectar composição errada, localizar a correta e sincronizar; (4) buscar letra inexistente e sincronizar. Salvar automaticamente resultados validados; antecipar ~1 segundo; preservar funções aprovadas. Não reduzir ao caso Chuva de Verão nem a CI. Não repetir a captura de 07/12 já fornecida. Testes no aplicativo aberto em Windows/VM, sem custo adicional, evidência por ambiente. 
Próxima tarefa: ao receber arquivos, inventariar partes, recuperar conversas relevantes ao Lyravoxen com datas/fontes, comparar requisitos/ideias/tecnologias/agentes/skills/protocolos/comandos com código e catálogo, deduplicar, registrar somente conteúdo necessário ao projeto no GitHub, sem publicar exportação integral, dados privados, chaves ou letras. Marcar o que foi realmente recuperado, conflitos e lacunas; não alegar importação automática de memória ou completude antes da leitura. Recuperar nome da plataforma virtual sugerida anteriormente. Não atrasar engenharia por revisão de conversas irrelevantes. Entrega final após aceite do Principal: documentação/auditoria completa e variante Equipe apenas mudança de lado das abas sob solicitação. 
Checkpoint: #4170 run 49716335065 7/7 aprovado; Basic Pitch #9 e #10 aprovados; #4171 run 49717128932 quatro jobs aprovados, build em execução na consulta. Último código d2b32bef8948f1f7412a17d67a4b35feba64f001. Marco 5/9. Diagnóstico de frases faltantes implementado; geração e persistência real ainda pendentes. Verificar estado atual antes de retomar. Não disparar build por registro documental.

## LYRAVOXEN_CONTINUITY_V9_YOUTUBE_ONLY — fonte de verdade obrigatória (15/12/2026 BRT)
Leia primeiro [registro integrado V9](https://github.com/jabesguitar/Lyravoxen/blob/feature/ai-sync-original-left/docs/CONTINUIDADE_INTEGRADA_V9.md), depois este histórico e os documentos ali indexados. O registro V9 prevalece sobre orientações históricas conflitantes de fontes de teste. Não reiniciar, não reapresentar implementação existente como inédita, não repetir experimento sem hipótese nova. Repertório de teste musical novo exclusivamente YouTube, variado, playback sem voz principal prioritário, com/sem backing, Harpa, contemporâneas e antigas; preservar todos os resultados antigos. Último Windows verificado #4163, 7/7, SHA a727c49461f5fd503f946e4ec9fb3e8dee2c3908, run 49705215488. Marco 5/9. A próxima compilação deve incluir pacote de continuidade vinculado ao SHA. Não confundir CI, metadados e acurácia acústica.

## 15/12/2026 23h — #4155 e mudança de rota: contexto global
- Reafirmação do operador: 90% YouTube P0, 10% MP3/WMA e outros links de áudio/vídeo. Uso em projeção na igreja/eventos, sem gravação ou reivindicação de autoria. Não inventar bloqueios de finalidade ou mudar prioridade unilateralmente; se dúvida material de autorização impedir uma ação, esclarecer antes de mudar rota e continuar tarefas independentes permitidas. Não repetir perguntas respondidas. Sem custos adicionais.
- #4155 (171b812) 7/7 confirmada; Gospel real audio #2 run 49697836023, 2/2 jobs verdes, porém relatório PT-BR 0/39 linhas (1153,57 ms), real stems 0/30 (1074,62 ms), inclusive controle guitarra. Não é aprovação acústica. 5/9 permanece. Artefatos 16951949728 e 16952064715.
- Hipótese seguinte implementada em modo sombra: relógio global de deslocamento constante, doze tonalidades, cobertura ampla, margem entre hipóteses, confirmação local por trecho; comparar com baseline sem mudar limiares, sem extrapolação, sem promoção automática. Testes de atraso conhecido, ambiguidade, faixa diferente e extrapolação. Não resolve mudanças de tempo/cortes. Timing do publicador não é anotação independente. CI novo ainda não verificado.
- Agentes: GitHub conectado e executável. Não declarar Copilot/Codex/Freebuff/Kilo/Mistral/Cline/Antigravity ou terminal local ativos sem prova de execução nesta sessão. Preservar main, Equipe, Android, interface, Ajuda, Controle Remoto e cues aprovados.

## 15/12/2026 — reclamação e rota de prova concreta
Operador relata exaustão e perda de tempo; exige que engenharia apresente resultado verificável dentro da janela de duas horas proposta por ele. Não prometer capacidade contínua ou prazo não comprovado. Objetivo exclusivo declarado: reprodução de músicas e projeção de letras em igreja/eventos, sem reivindicação de autoria, sem estúdio de gravação ou apropriação. Não voltar a exigir comprovação individual do operador para pesquisar referências públicas; YouTube P0, material auxiliar para medir. Não armazenar mídias ou letras no Git. Falha anterior: estratégia priorizou CI e preparação em vez de entregar demonstração. Experimento 49697323363: download de 6.577.754 bytes de voz concluído e verificado; falhou antes do motor por ausência de executável ffmpeg no runner, não por acesso ou direitos. Corrigido com imageio-ffmpeg 0.6.0, sem instalação do operador. Nova frente paralela: A Balada Da Cruz (2001, português), arquivos cantado, acompanhamento e timing de palavras publicados em ChurchApps/WorshipCommonsContent, commit 40a93ab6bfc8c6f2e7d5a2a3930804454cad0539. Script valida identidade Git de cada arquivo, motor atual tenta transferir intervalos de linhas com antecedência de 1s, não publica texto, não inventa tempos nem aceita retrocessos. Timing fornecido pelo publicador foi gerado por faster-whisper, não ground truth independente; resultado é demonstração candidata, não aceite 6/9. YouTube continua caso de uso principal. #4153 7/7 confirmada; #4154 em execução na última consulta. Sem alterações de layout, main/Equipe, nem despesas adicionais autorizadas.

## Prioridade permanente de produto — fontes de reprodução (15/12/2026)
- Decisão reafirmada pelo operador: aproximadamente 90% do uso real será por link do YouTube, na igreja e em eventos. YouTube é P0 de integração, reprodução, identidade da versão, relógio e validação funcional do sincronismo. Não substituir a prioridade do produto por uma fonte mais conveniente de benchmark.
- Arquivos locais (pendrive/computador, MP3, WMA e demais formatos suportados) são alternativa; links Spotify, Deezer, Tidal e outras plataformas são secundários, condicionados à integração e aos meios de acesso suportados. Operador mencionou também plataforma semelhante a YouTube, nome ainda não confirmado; não presumir qual.
- Preservar na aba Próxima música os três links existentes/solicitados: YouTube, Google e letras de música; preservar fluxo Pedidos → Próxima música → Ao Vivo, interface e funções aprovadas. Não alterar layout nesta rodada.
- Fontes externas, datasets e gravações abertas são válidos para medir, experimentar e testar algoritmos sem substituir a validação do caso de uso YouTube. Prioridade gospel/cristã, Harpa, atuais e antigas, instrumental/playback sem voz principal (~99,99% segundo operador), backing eventual, covers, regravações, tonalidades e arranjos alternativos. Motor de sincronismo independente do Estúdio IA.
- Teste YouTube no CI 49693229367 retornou erro 150 em todos os seis vídeos inclusive controle oficial; não comprova indisponibilidade no Windows do operador nem sincronismo acústico. Comunicar bloqueio, evitar repetir sonda idêntica, não contornar restrições. Não confundir metadados, relógio, comparação acústica e aceitação física. #4151 7/7 confirmada; #4152 em validação na rodada anterior. Marco funcional permanece 5/9 até evidência.

## Checkpoint de execução real PT-BR — 15/12/2026
- Principal #4146 SUCCESS 7/7 (run 49686363198, código 2f319b386040aabb40903316577fbf2d64c2983c). Preflight #4145 também 7/7.
- Candidato acústico #7 SUCCESS (run 49687104889): 23 regressões/3,320s + extração cromática de 3 exemplos humanos PT-BR CC0 DataverseNO, artefato 16949267404. Sem pares instrumentais/ground truth de letra; não comprova sincronismo de produção. Novo candidato 9ad575c9d28283db4c48a91f9d81ef632be814c1 mede P50/P95/máximo e fração até 100 ms em cópias com atrasos controlados; CI a conferir.
- Priorizar resultados acústicos mensuráveis, não builds artificiais. Catálogo e gestão de franquias V8.3 em docs/CATALOGO_ENGENHARIA_JABESGUITAR.md. Linear conectado (P-LYR-1, LYR-2–5); Lovable painel auxiliar entregue pelo agente, importação de arquivo não validada. Nenhuma despesa nova, nenhum agendamento novo. 5/9; sem promoção artificial, preservar trust/cues. Próxima ação: conferir diagnóstico temporal e buscar pares independentes autorizados; integrar seletivamente ferramentas após revisão de escopo.

## PRIORIDADE DE RETOMADA — incidente Desktop e recuperação — 15/12/2026 20:41 BRT
- Operador relata aproximadamente 4h08 de intervalo sem progresso percebido; GitHub confirma nenhum avanço de código/CI posterior a #4140. Suspender dependência do Desktop/Codex local não comprovado. Priorizar execução via GitHub e frentes independentes disponíveis.
- Protocolos anti-erro, aceleração, proatividade, anti-estagnação, coordenação, autonomia V6 e continuidade: aplicar regras e fila de recuperação em [incidente operacional](INCIDENTE_DESKTOP_RECUPERACAO_V7.md). Marco 5/9; preservar escopo, custo zero, sem CI redundante.

## Checkpoint #4139 e endurecimento de evidência neural — 15/12/2026
- Windows #4139 SUCCESS 7/7, SHA 721c94ff8a1a36cef2fc4fe1d3f2518c9e6d036b, run 49615098548. Artefatos ativos: portátil 16916395825, checkpoint 16915988621, instalador 16915697375, x64 16914669373. Popup integrado, interação física ainda pendente.
- Basic Pitch diagnóstico #2 SUCCESS run 49615098538/job 152794745415: 17 testes Python OK e PASS C# -> Python -> ONNX CPU fixado -> CSV -> chroma. Nova regressão rejeita resposta cujo CSV só possui notas de velocidade zero, preserva resposta com evidência ativa; CI pendente. Não habilita runtime no produto.
- Freebuff DTW candidato dc70cdd33965d3ceadcce45fc5f9e2b6a67a742f, run 49615452512/job 152796027329 SUCCESS, 12/12 testes, regressões de prefixo e entrada vazia aprovadas. Não integrar integralmente: ainda revisar orçamento WAV/matching, dependências e sobreposição com Mistral.
- Autonomia V6: operador instalando Docker/Ollama/OpenHands; conexão local ainda não confirmada. CodeLazr suspenso, sem evidência útil. Sem novo agendamento, sem cobrança, sem main/Equipe/Android/APK/DeX, trust/cues inalterados. P0 corpus humano PT-BR autorizado e dupla anotação/holdout; marco 5/9. Próxima ação: conferir CI de integração e diagnóstico; avançar auditoria de recursos Freebuff.

## Checkpoint #4138 e integração de candidatos — 15/12/2026
- Windows #4138 SUCCESS 7/7, SHA a80e4051078b31a7177f23586b5a5658e10a68b4, run 49611692450. Artefatos ativos: instalador 16915545380, portátil 16915315219, x64 16913969568, checkpoint 16914239597. Cliente Mistral integrado anteriormente, opt-in e sem chamada de produto.
- Prova neural cbccd5524c612f79b7830f46cb8c9037393bb810, run 49611955607/job 152783397446 SUCCESS; log PASS C# -> Python -> ONNX CPU fixado -> CSV -> cromagrama, fixture sintética 1s, hash independente, caminho com espaços. Incorpora harness e prova no workflow diagnóstico existente, sem workflow candidato. CI de integração ainda pendente.
- Popup c8632fd010eea99a83ed402d4dada6b1c466ef93, run 49610955654 SUCCESS. Quatro arquivos existentes conferidos por blob com base comum bfd6be0, sem conflito com #4138. Integra popup, transação de persistência, contratos e Ajuda, preserva remoto e fluxo existente. Não comprova drag/drop físico, offline-only completo permanece pendente.
- Autonomia V6: CodeLazr respondeu sem relatório, branch visível principal; não autorizar escrita, suspender se nova auditoria curta falhar. OpenCode + Ollama local como alternativa sem cota de API, OpenHands Agent Canvas self-host para futuras missões; instalação/credenciais/execução não confirmadas, nenhum agente externo acionado nesta sessão. Gratuidade ilimitada na nuvem não verificada. Freebuff contribuição ainda exige auditoria independente, não mesclar integralmente. Kilo/Mistral contribuições reaproveitadas. Prioridade sincronismo/Estúdio IA; corpus PT-BR autorizado, dupla anotação/holdout/trust legítimo permanece P0. Sem main/Equipe/Android/APK/DeX, sem alteração trust/cues, sem despesa, sem novo agendamento. Marco 5/9. Próximo: verificar os dois runs de integração e registrar resultados; auditar Freebuff e buscar corpus autorizado.

## Checkpoint #4137 e autonomia V6 — 15/12/2026
- Windows #4137 SUCCESS 7/7, SHA bfd6be035f6c85e4e93223bfc3c0e7f75f27f8ea, run 49609069730. Artefatos ativos: checkpoint 16914690509, x64 16913627260, instalador 16913106969, portátil 16912887370. Playwright responsivo verde.
- Candidato painel 6c55899764293512840c14c7635cd336d9a92a74 run 49610168696 falhou BG1002 por splash gerado ausente. Correção candidata c8632fd010eea99a83ed402d4dada6b1c466ef93 reutiliza New-AppIcon.ps1 e New-Splash.ps1; nova execução pendente de verificação. Não integrar antes de aprovação; teste físico drag/drop e offline-only pendentes.
- Cliente Mistral candidato f9f15904fdd4f3c4b2e2959d24605892b36dd354, run 49609442741 SUCCESS; integrar somente quatro arquivos C# e harness, sem workflow candidato. Cliente local opt-in não chamado no produto, valida digest/tamanho do áudio antes/depois, identidade ONNX, JSON/CSV e limites de saída/cancelamento. Contratos C# verdes; teste real de subprocesso integrado pendente. Worker Python 17/17 verde. Dados humanos retidos até direitos/validação. Não promover gate.
- Ordem permanente do operador: nuvem grátis autônoma primeiro, local instalável se necessário; agente deve receber missão e avançar sem comandos humanos repetitivos quando infraestrutura permite. Pesquisa ampla em cada retomada, fontes abertas legítimas, sem evasão de quotas. Guia docs/ROTA_AUTONOMIA_AGENTES_V6.md: OpenHands Canvas/Automation Server, Goose Portable e receitas, OpenCode+Ollama, catálogo complementar. Nenhuma nuvem ilimitada verificada; hardware/energia/contexto limitam. Sem nova automação ativa. Preservar layout aprovado V5. Prioridade sincronismo/Estúdio IA, fila complementar. Sem main/Equipe/Android/APK/DeX, trust/cues, despesa. Marco 5/9; P0 corpus PT-BR autorizado, dupla anotação, holdout/trust legítimo. Retomar HEAD e evidências, sem repetir lotes.

## Checkpoint #4136 — correção responsiva e protocolo de design/continuidade V5 — 15/12/2026
- #4136 FAILURE, SHA 49d4f12835ee1d3cf86cfee1c03811061dbe1110, run 49608086992. Job Playwright 152769520865 falhou em #queuelist botão ✖: 1º interceptava cliques. Sync engine Windows/Ubuntu, cloud-worker (inclui contratos fila) e checkpoint success; build e UI smoke skipped. Último verde #4135 SHA 1dbd841bdae80e38ade53c6866303782d72afd3a run 49606086104. Runtime neural Mistral 17/17 aprovado. Não repetir CI sem correção.
- Correção: fila remota com grade de ações de quatro colunas, texto quebra em largura estreita, botões acessíveis; layout a partir de 480 px usa duas colunas. Preserva comandos por ID. Atualiza mock Playwright para qmove/qremove/qrecover/qfirst, verifica largura 320px, reordenação/retirada/recuperação e recuperação disponível com fila vazia. Pendente CI.
- Aprovação explícita do operador: mock da fila inteligente com botão principal Tocar próxima + seta/contador de músicas; popup compacto numerado, destaque da primeira, título e estado por linha, alça de arrastar, setas subir/descer, rodapé Recuperar última música retirada. Registrar como referência visual permanente, não anunciar equivalência até teste visual Windows. Cores e espaçamentos devem acompanhar tema atual, sem sacrificar área útil. O primeiro candidato ainda usa menu hierárquico, portanto próxima tarefa visual: popup equivalente ao mock e drag/drop estável por ID, com acessibilidade, UI smoke e paridade remota. Preservar fluxo existente. 
- Protocolo permanente de design/proatividade V5: elegância, coesão, coerência, eficiência de espaço, agrupamento de funções, acessibilidade e recuperação; toda função nova deve respeitar padrões visuais aprovados, Ajuda/Remoto e teste de uso. Converter relato físico em hipótese, medir causa, preservar funções; procurar projetos e tecnologias abertas legítimas, estudar interfaces e padrões permitidos; não burlar franquias, licenças, credenciais ou acesso. Melhorar procedimentos do projeto, não afirmar alteração do próprio modelo. Registrar decisões, hipóteses, agentes, SHA, CI, provas, bloqueios e próximo passo em cada compilação. Prioridade permanece sincronismo musical + Estúdio IA; fila complementar. Não gerar builds vazios.
- Prospecção custo zero/continuidade: repositório público confirmado; standard runners públicos gratuitos segundo https://docs.github.com/en/actions/concepts/billing-and-usage, com limites de execução/uso, não computação 24/7 irrestrita. Não encontrei garantia de nuvem gratuita ilimitada. Rota principal: reaproveitar OpenCode com modelo local Ollama (https://opencode.ai/docs/providers/ ; https://opencode.ai/docs/cli ; https://ollama.com/download/windows), teste primeiro com hardware existente; execução local sem cota de provedor, limitada por RAM/VRAM, contexto e energia. Goose (https://block.github.io/goose/) Windows/local; OpenHands Agent Canvas (https://github.com/OpenHands/OpenHands) coordenação self-hosted com Automation Server, investigar instalação e recursos sem cobrança. Não ativados, sem agendamento ou gasto. Não reativar BenchmarkRunner. CodeLazr parou segundo operador; docs https://www.codelazr.com/limits indicam modelos gratuitos podem falhar; OpenRouter https://openrouter.ai/pricing limita gratuito a 50 req/dia, portanto não resolve ilimitado. Testar nova sessão curta em modo leitura e modelo :free somente se útil, caso não funcione suspender. Não alterar main, não comprar créditos nem criar chaves múltiplas para contornar cota.
- Próximo lote acústico: cliente Mistral opt-in com JSON camelCase, hash do áudio real, limites stdout/stderr, validação CSV pelo adaptador, testes de contrato e falhas; Freebuff auditoria pendente. P0 corpus PT-BR autorizado + anotação/holdout/trust. Marco 5/9. Sem main/Equipe/Android/APK/DeX, sem despesas.

## Checkpoint #4135 — fila inteligente complementar e prioridade IA — 15/12/2026
- Windows #4135 SUCCESS 7/7, SHA 1dbd841bdae80e38ade53c6866303782d72afd3a, run 49606086104. Artefatos ativos: portátil 16911442920, x64 16909999185, instalador 16911868923, checkpoint 16911643453. Runtime Mistral run 49606086185/job 152762290720 SUCCESS; 17 testes Python, OK, perfil ONNX CPU obrigatório. Não equivale a validação humana; cliente C# e fixtures humanas Mistral continuam isolados.
- Novo relato físico do operador: preparar Pedido para próxima e depois Carregar pode fazer perder a seleção; desejar sequência numerada de 1 a 10, recuperação, alteração individual de ordem, botão Tocar próxima com seta, entradas Pedidos/Próxima música/Ao vivo (link YouTube). Prioridade permanente: sincronismo musical e Estúdio IA, fila é melhoria complementar.
- Auditoria: MainWindow.RemoteQueue.cs já tem _queue online até 20 adicionais, sem persistência; PrepareNext_Click sobrescrevia diretamente a cabeça; PrepareRequestAsNext removia pedido após preparação e substituição; confirmação online/local já usa ConsumeConfirmedNext. Não criar motor paralelo. Candidato 8bc5b44c5ec5e0d0b9242bb3c5938ae6d9e94d8d (candidate/next-queue-recovery) mantém cabeçote existente e fila compartilhada, adiciona snapshot em preferences.json (cabeça, path offline, rótulo, fila e histórico limitado), recuperação de faixa online, ordenação por ID, proteção contra substituição durante abertura/offline, envio à fila pelo botão da aba Próxima e menu do link Ao vivo; não remover pedido online se gravação falhar; pedido offline adicional preservado, link elegível pode entrar online. Carregar YouTube direto não consome a fila por si só; consumo somente via confirmação existente. Ajuda e controle remoto atualizados com mover/subir/descer/recuperar; remoção remota usa ID, mantém legado de índice curto. Capacidade de 20 adicionais mantida para compatibilidade. Sem mudanças no motor de sync/Estúdio IA.
- Pendente validação CI e teste físico de sequência de 10, link inválido, carregar direto, confirmação de player, falha/retry, reinício, remoção/recuperação, troca de ordem, concorrência remota. Contratos Python adicionados, ainda não executados nesta integração. Arrastar/soltar visual, seleção direta de item e suporte completo de fila/recuperação offline-only ficam no próximo lote; não anunciar como concluídos. Não substituir a UI principal aprovada ou duplicar player.
- Proatividade: transformar relato de falha em hipótese reproduzível, auditar o caminho já existente, aproveitar estruturas e antecipar prevenção/recuperação; manter prioridade acústica/Estúdio IA e tratar melhorias secundárias em lotes independentes. Registrar origem, objetivo, decisão, escopo, testes, bloqueios e continuidade a cada publicação. Próxima frente de sincronismo: cliente Basic Pitch Mistral com verificação de hash efetivo, limites de saída, contrato CSV; Freebuff cc30261073cdedaa1173ab97fab96127c73f270d aguarda auditoria; corpus PT-BR autorizado, dupla anotação, adjudicação e holdout/trust legítimo. Sem cobrança, main/Equipe/Android/APK/DeX. Marco 5/9.

## Checkpoint #4134 e recuperação Mistral — 15/12/2026
- Windows #4134 SUCCESS 7/7, SHA d4a8daf3590abd2056a602d3895961ff8eba5f75, run 49603492756. Artefatos ativos: portátil 16910806947, x64 16910746845, instalador 16910598402, checkpoint 16911826932.
- Operador enviou patch Mistral 201343 bytes e guia 3179 bytes; patch SHA-256 427fd62867ee4b1ce2c37048b53f00d0525af93015976bf81bd4bc17eaf59b22, 24 arquivos/2766 inserções, base d94f05156a9864200de0b73846f9176bcfb9d1ec, commit local relatado e9e2cc60999d94c67b2621db8ff38627e5161e56. Recuperação parcial de 13 arquivos novos com hashes de blobs conferidos em candidate/mistral-basic-pitch-runtime, SHA ccb00fe24d6974c4a3139c82be445b2918b3963a. Não é o commit integral nem integração de produto.
- Auditoria local original: 15 testes Python passaram, 2 pulados por falta do modelo, py_compile passou; quatro CSVs humanos correspondem a hashes e contagens do manifesto. ccMixter 71349 CC BY 4.0 confirmado na fonte; licença 71537 não confirmada. Reter fixtures humanas, manifesto e harness humano até revisão. Cliente C# não compara o hash real do áudio, usa saída sem limite; harness humano descarta cabeçalho exigido e usa duração aproximada. Não ligar esses componentes agora.
- Integração parcial corrigida: worker, verificador, testes de contrato e smoke sintético CPU obrigatório, documentação e perfil de dependências já usado no CI JaCRC. Corrige seleção explícita do ONNX verificado, exige CPUExecutionProvider, limita leitura stdin, rejeita protocolo booleano/duração de nota não finita ou fracionária, verifica se áudio mudou e isola stdout. Testes originais dependentes de fixtures humanas retidos na candidata; regressões adicionais para entrada inválida. Novo workflow de diagnóstico sem segredos e sem serviços pagos. Código corrigido ainda não executado no CI; não alegar sucesso antecipado.
- Freebuff candidato cc30261073cdedaa1173ab97fab96127c73f270d recuperado, quota esgotada; auditar sem duplicar worker. Kilo contribuição auditada e variante integrada na #4134. Cline quota esgotada; CodeLazr somente leitura. Marco 5/9, custo zero adicional, P0 corpus PT-BR autorizado e duplas anotações/adjudicação/trust legítimo. Não alterar main/Equipe/Android/APK/DeX, UI/Ajuda/Remoto, trust/cues ou BenchmarkRunner pausado.

## Checkpoint #4133 e auditoria Kilo — 15/12/2026
- Windows #4133 SUCCESS 7/7, SHA 536aef44f3d3f91a12e880cb9cce52708c907164, run 49601334186. Artefatos ativos: portátil 16910646204, x64 16908738636, instalador 16911235245, checkpoint 16910616896.
- Diagnóstico #4 SUCCESS run 49601334145, job 152745176686, artefato 16911015349. Segundo par JaCRC lseh-Niang_zi_bu-Sou_gu_jiu03-nacta: quatro janelas abstiveram nos dois métodos. FFT autocontrole exato (0 ms); neural autocontrole abstém por 8/16 quadros sem notas. Não comprova sincronismo nem justifica nova repetição de JaCRC. Prioridade permanece corpus PT-BR autorizado.
- Kilo: commit remoto d02dc9b1f08fdb4f3871b87c01757c60d64a6a7f auditado; só altera TempoWarpedChromaSubsequenceMatcher.cs. AlignAllShifts mantém 12 produtos escalares de 12 termos por célula, computa inclusive colunas fora da janela e predecessores inacessíveis; matriz byte[12,n+1,m+1] multiplica memória de predecessores simultânea por 12 (até 24 MB versus 2 MB pelo teto de células, sem contar outros objetos). Sem benchmark remoto ou run push no SHA encontrado; ~400 testes relatados pelo agente não são prova independente. Não integrar patch integral, preservar branch.
- Aproveitar intenção de otimização com variante conservadora: CosineDistance divide laço no ponto de wrap, elimina operador módulo interno, conserva ordem de soma e DP por tom, poda, memória, cancelamento, scores e limiares. Oráculo JS independente: 12.288 comparações exatas; regressão C# de 3.072 comparações bit a bit adicionada ao harness, pendente execução no CI. Nenhuma aceleração medida ainda. Não alterar cues, trust ou promoção.
- Mistral commit local e9e2cc60 e patch relatado, C# pendente; pedir arquivo .patch com base e verificar direitos/fixtures antes de integrar. ClineFree quota diária esgotada (429); CodeLazr não consegue mudar main, somente auditoria sem escrita, nenhuma entrega; Freebuff atividade relatada. Kilo sessão pode ser fechada sem excluir branch. Custo zero. Marco 5/9. Sem main/Equipe/Android/APK/DeX, UI/Ajuda/Remoto ou reativação BenchmarkRunner.

## Checkpoint #4132 e segundo par humano — 15/12/2026
- Windows #4132 SUCCESS 7/7, SHA 77402da906b9f9479ffe96b8adb628868e92d411, run 49599150107. Artefatos ativos: checkpoint 16909256172, x64 16907509284, instalador 16907404662, portátil 16907314547.
- Diagnóstico #3 SUCCESS run 49599150215, job 152737311032, artefato 16907848447. Autocontroles vocais FFT e neural, busca livre e início conhecido: score 1, desvio início/fim 0 ms, transposição 0, revisão ainda necessária. FFT intervalo real 14–17.842879818594103 s; neural 14–18 s. Não prova transferência entre gravações. O par original continua abstendo.
- Integrar candidato da1d1857dc0056431000b7d8e86faa87c1d6e1ce: excluir par já medido lsxp-Guo_liao_yi-Wen_zhao_guan-upf, escolher outro por menor tamanho combinado e ID, nunca pelo score. Mantém licença CC BY 4.0 e limites de transferência/membros. Registra exclusão/política no JSON. Testes de ordenação, exclusão e recusa de candidato inelegível acrescentados; execução CI pendente. Não pressupor obra diferente nem generalização. Sem mexer no matcher, cues, trust ou produto.
- Kilo Auto Free relata commit local d02dc9b1 na candidate/kilo-acoustic-validation, AlignAllShifts e ~400 testes; branch remota não localizada, ganho de desempenho não comprovado. Solicitar Push da candidata e auditar equivalência/custo antes da integração. Mistral relata testes estáticos verdes, C# pendente e push bloqueado; recuperar patch local sem segredos se necessário. ClineFree: erro 429 INFERENCE_CAP_ERROR, reset em 11h24 conforme captura de 14h18; não comprar créditos. Freebuff ativo segundo operador, sem entrega remota verificada. Não confundir status relatado com teste remoto.
- Protocolo V4: após autocontrole positivo, variar par independente do score; se persistir abstenção, parar repetição de JaCRC sem nova hipótese e concentrar esforço em corpus PT-BR autorizado, dupla anotação, adjudicação, holdout e trust legítimo. Marco 5/9. Sem main/Equipe/Android/APK/DeX, UI/Ajuda/Remoto, novas despesas ou reativação do BenchmarkRunner pausado.

## Checkpoint #4131 e controle real — 15/12/2026
- Windows #4131 SUCCESS 7/7, SHA d94f05156a9864200de0b73846f9176bcfb9d1ec, run 49597159306. Artefatos: Lyravoxen-Principal-CI-Checkpoint 16908692070 ativo; Lyravoxen-Principal-Windows-x64-portable 16908141936 ativo; Lyravoxen-Principal-Windows-x64 16907083030 ativo; Lyravoxen-Principal-Installer-Windows-x64 16906453985 ativo.
- Diagnóstico #2 run 49597159041 SUCCESS, job 152730156426, artefato 16908501499. Quatro janelas abstiveram em ambos métodos: neural 35/40 (8–18 s), 6/16 (0–4), 16/16 (14–18), 3/16 (28–32); alvo 116/129. Mesmo janela central sem lacunas rejeitou por similaridade (FFT e neural). Não repetir janelas/baixar limiares.
- Integrar controle da branch candidate/real-audio-self-control-4131 SHA 54618ef3921839ac041f7c12b6a80f754acfac46, com ajuste textual nas asserções de tuplas nullable. Gravação vocal real como alvo de si mesma, janela central pré-fixada, pesquisa livre e início conhecido; mantém confiança, relógio e matcher. Mede desvio de início/fim e transposição, informa abstenção sem inventar erros. Não é validação vocal→instrumental. Regressões C# adicionadas, CI pendente novo push. Não toca código de produto.
- Freebuff Cloud: usuário confirma atividade, entrega remota ainda não verificada. Cline Cloud: https://docs.cline.bot/usage/cloud-agents documenta até 10 sessões simultâneas e 50 novas por dia, ClineFree com franquia de modelos limitada; não ativar ClinePass ou usage billing. CodeLazr: operador chegou à tela Select repository, conexão pendente; restringir a Lyravoxen/modelo gratuito. Gemini Code Assist consumer encerrado em 17/07/2026 https://developers.google.com/gemini-code-assist/docs/deprecations/consumer-code-review ; enterprise requer faturamento válido, excluir pelo custo zero. Firebase Studio descartado para novas sessões conforme issue #162. Nenhuma nova sessão externa ativada por ChatGPT.
- Marco 5/9, P0 corpus PT-BR autorizado com dupla anotação e trust legítimo. Sem main/Equipe/Android/APK/DeX, trust/cues, UI/Ajuda/Remoto ou despesa. Não reativar BenchmarkRunner.

## Checkpoint #4130 e protocolo de coordenação V4 — 15/12/2026
- #4130 SUCCESS 7/7, SHA 9c6a13776913f83336181bea5ef94a7cc83b952d, run 49593023959; artefatos ativos x64 16904609430, portátil 16905368468, instalador 16904334674, checkpoint 16906311216.
- Prova B executada no run 49593024037, job 152715350278, artefato 16904289502. HTTP Range, seleção CC BY 4.0, ONNX CPU e ambos matchers concluídos. Par JaCRC lsxp-Guo_liao_yi-Wen_zhao_guan-upf, trecho 8–18 s. FFT: abstenção subsequence_score_below_threshold, margem 0.035421774657927396; 245.1324 ms incluindo extração. Basic Pitch: abstenção reference_low_energy_frame, 24.2007 ms do adaptador (não inclui inferência). Sem ground truth, sem alinhamento aceito, sem promoção 6/9.
- Experimento dirigido: manter resultado original e adicionar até três janelas fixas de 4 s (início, meio, fim), sem seleção por score; cobertura de quadros com/sem notas, maior sequência ativa, motivo/tempo por janela, cobertura do alvo. Sem mudar relógio, limiares, produção, cues ou trust; sem escolher vencedor ou declarar acurácia. Teste de planejamento incluído no harness C#; execução pendente CI.
- V4 coordenação verificável: estados separados (executando confirmado por run/sessão observável; entrega remota verificada por SHA/diff; relato local; bloqueado; reserva; candidato não ativado). Registrar executor, missão exclusiva, branch, base, último SHA/run, testes e próximo passo; nunca contar perfil .agents como processo vivo. Não repetir build verde ou tarefa de agente sem nova hipótese. Ao falhar rede, preservar diff e reiniciar contexto na mesma branch somente após conferir git status; nunca reset/force push. Sem cobrança ou bypass de quota.
- Agentes: ChatGPT integrado com escrita GitHub confirmada; Actions executor #4130 e prova B concluídos. CodeRabbit revisão histórica PR #171 confirmada. OpenCode HEAD 8fda0bd76a1a0063845aab3b8de65d410eac866e confirmado, quota até 14h30 conforme captura anterior, missão prospecção corpus/reconhecimento estrutural. Mistral Vibe relata commits locais/testes 17/17, sem branch remota encontrada; missão publicar candidato runtime após comparar base. Kilo Auto Free: captura atual mostra candidate/kilo-acoustic-validation local, diff +123/-79, Network connection failed, contexto 92%; preservar alterações e retomar testes, sem branch remota encontrada. Carbon Free: nome informado pelo operador, identidade/sessão/branch não confirmadas; não confundir com Freebuff. Freebuff: sessão anteriormente relatada, sem branch remota; missão benchmark/comparação. Codex e Copilot refs históricos; Antigravity/Cline reserva, Hoplite bloqueado, Jules somente leitura, Railway/OpenHands suspensos. Perfis .agents/agents (audio-benchmark-auditor, continuity-auditor, test-regression-auditor, trust-security-auditor) são definições, não execução comprovada.
- Proatividade: Freebuff oficial https://github.com/CodebuffAI/freebuff declara modo gratuito com anúncios e navegador; priorizar sessão existente em vez de duplicar. Gemini Code Assist GitHub https://docs.cloud.google.com/gemini/docs/code-review/use-code-assist-github anuncia revisão sem cobrança durante Preview; confirmar elegibilidade antes de autorizar acesso. Firebase Studio https://firebase.google.com/docs/studio permite importação Git e navegador; não substitui teste WPF Windows; confirmar disponibilidade/custo. Gemini CLI individual migrou para Antigravity em junho de 2026 conforme https://github.com/google-gemini/gemini-cli; não presumir quota gratuita antiga. Qwen Code local exige modelo/credencial elegível; não contratar. Nenhum novo agente externo ativado.
- P0 próximo: corpus próprio/autorizado de três músicas PT-BR distintas com par vocal/playback e letra, dupla anotação independente/adjudicação, holdout e signer/trust legítimo. Prova B é diagnóstico chinês, não aceite. Marco 5/9. Sem main/Equipe/Android/APK/DeX, UI/Ajuda/Remoto, trust/cues ou nova despesa. Não reativar BenchmarkRunner pausado. Continuidade deve acompanhar próxima compilação.

## Checkpoint #4129 e caminho crítico B — 15/12/2026
- #4129 SUCCESS 7/7, SHA b02a2a71f11c1675ddec0398e34147a4392729fc, run 49589925549. Artefatos ativos: x64 16903354700, portátil 16903632997, instalador 16905178153, checkpoint 16903428394.
- Prova A concluída: Basic Pitch human vocal diagnostic #2 run 49589925343, job 152704192732 SUCCESS. Log confirma regressão de newline, predict vocadito_10 e vocadito_14 e PASS de duas gravações humanas → CSV neural → adaptador C# existente. Artefato 16903173889 ativo; métricas internas não extraídas. Não comprova precisão de letra ou par instrumental.
- Próximo experimento B: novo workflow Basic Pitch public vocal instrumental diagnostic reutiliza indexador JaCRC (somente novas gravações CC BY 4.0), HTTP Range com orçamento 64 MiB e seleção determinística de um par por tamanho, recusa download integral/arquivos sem licença verificada. Reutiliza modelo ONNX validado e matcher FFT/Basic Pitch existente; compara mesmo trecho, registra abstenção, score e tempo, não presume relógio comum. CI pendente; suporte HTTP Range e acesso aos WAVs não confirmados. Chinês e jinghu, não PT-BR nem playback integral; sem ground truth, não promove 6/9.
- Protocolo V3: priorizar prova B em vez de novo polimento do matcher. Marco 5/9 até corpus PT-BR, anotação/adjudicação e trust legítimo. Sem custo adicional, sem reativar BenchmarkRunner nem alterar UI/Ajuda/Remoto, trust/cues, main/Equipe/Android/APK/DeX.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "721c94ff8a1a36cef2fc4fe1d3f2518c9e6d036b",
  "run": {
    "id": 49615098548,
    "number": 4139,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "721c94ff8a1a36cef2fc4fe1d3f2518c9e6d036b",
    "run_id": 49615098548,
    "number": 4139
  },
  "objective": "Rejeitar respostas neurais estruturalmente válidas porém sem evidência musical ativa",
  "cause": "ParseResponse verificava número de linhas e formato mas ignorava frames de energia zero; a prova real exige cromagrama ativo",
  "existing_assets": [
    "16916395825 portable",
    "16915988621 checkpoint",
    "16915697375 installer",
    "16914669373 x64",
    "49615098538 17 Python tests + real smoke PASS",
    "49615452512 Freebuff 12 tests PASS"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/Services/BasicPitchNoteRuntimeClient.cs",
    "tests/Lyravoxen.TimelineTests/BasicPitchNoteRuntimeClientTests.cs",
    "AGENTS.md",
    "MEMORIA_CONTINUA.md",
    "RETOMADA_ATUAL.md",
    "docs/LYRAVOXEN_CURRENT_STATE.md"
  ],
  "tests": [
    {
      "name": "Basic Pitch response contracts",
      "action": "ci-integration",
      "reason": "Rejeitar CSV totalmente silencioso, preservar CSV misto ativo",
      "evidence": "new regression in BasicPitchNoteRuntimeClientTests"
    },
    {
      "name": "Neural real CPU smoke",
      "action": "ci-integration",
      "reason": "Verify active response on pinned model",
      "evidence": "49615098538 baseline PASS"
    },
    {
      "name": "Windows integration",
      "action": "ci-integration",
      "reason": "C# client source change",
      "evidence": "49615098548 7/7"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## PROTOCOLO ANTI-ESTAGNAÇÃO V3 — caminho crítico e entrega funcional (15/12/2026)

Determinação do operador: atraso de mais de uma semana no marco 5/9; migração Go→Plus e multiplicação de agentes não produziram aceite 6/9. Corrigir a condução, não maquiar progresso. Este upgrade complementa os protocolos existentes e não reduz critérios de segurança/aceite.
- P0: fechar o próximo gate, não maximizar quantidade de builds, agentes, commits ou horas. Cada rodada começa com o bloqueio concreto, prova disponível, menor experimento que o resolve, responsável e critério de saída. Se não fechar, registrar causa e nova hipótese, nunca repetir uma abordagem fracassada sem alteração verificável.
- Antiestagnação: após duas tentativas sem eliminar o mesmo bloqueio, auditar a premissa e mudar de método, executor ou dados legítimos; quando dependência externa for indispensável, explicitar o insumo exato e oferecer caminho mínimo de obtenção. Não adiar corpus/aceite por polimento de matcher, UI ou relatórios.
- Agentes: uma missão independente por branch, critério de entrega e preflight. Auditar SHA e teste real; sessão aberta ou relatório não conta como entrega. Reaproveitar resultados válidos, não reimplementar trabalho existente; não contornar quotas ou permissões.
- Antierro/aceleração: reproduzir falha com menor teste possível antes do CI; corrigir causa, testar controle negativo e executar novamente o cenário que falhou. Preferir testes direcionados, sem repetir build verde sem mudança. Não forçar refs nem interromper CI válido.
- Escada de evidência do 6/9: (A) inferência humana CPU com CSV íntegro no adaptador; (B) pelo menos um par humano vocal/instrumental autorizado, medido no motor existente, diagnóstico; (C) três pares PT-BR autorizados, letras e duas anotações independentes com adjudicação/holdout e avaliação; (D) trust/signer legítimo e validação exigida pelo gate. Não declarar 6/9 enquanto os critérios vigentes estiverem abertos. Não criar percentual intermediário arbitrário.
- Prioridade imediata: corrigir CSV Windows e obter prova A. Em paralelo, buscar pares realmente licenciados para a finalidade pretendida e organizar captura própria com consentimento e anotadores independentes. Não confundir voz isolada, stems derivados por IA, dados sintéticos ou licença não comercial com corpus elegível. Não publicar áudio/letras privadas.
- Custo adicional zero, escopo autorizado, sem prometer execução autônoma permanente, sem aprovação fictícia, sem alterar main/Equipe/Android/APK/DeX, trust, cues, projeção, UI/Ajuda/Remoto fora do escopo.

## Checkpoint #4128 e correção dirigida — 15/12/2026
- #4128 SUCCESS 7/7, SHA 163266154224a6302c34232ac63bdcabf2158bc1, run 49587733320, artefatos ativos: x64 16901824803, portátil 16901849738, instalador 16902618361, checkpoint 16903542586.
- Diagnóstico neural #1 (49587733539): ONNX CPU carregado e predict retornou na primeira gravação; falha subsequente em linha CSV vazia. Integrar candidato 986a5ac7a9e2d80456c35859cfbf3b0c744e9e2f, que mantém bytes originais e ignora somente registros vazios. Verificação isolada Python da lógica equivalente em três formatos de newline passou; o script completo, segunda gravação e C# aguardam novo CI.
- OpenCode HEAD 8fda0bd em revisão; Mistral/Kilo/Freebuff sem entrega remota confirmada. Marco 5/9, sem nova compra.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "163266154224a6302c34232ac63bdcabf2158bc1",
  "run": {
    "id": 49587733320,
    "number": 4128,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "163266154224a6302c34232ac63bdcabf2158bc1",
    "run_id": 49587733320,
    "number": 4128
  },
  "objective": "Fechar falha de CSV Windows do diagnóstico neural humano e mudar prioridade ao gate 6",
  "cause": "Run 49587733539 falhou após predict por registro vazio; upstream CSV sem newline explícito",
  "existing_assets": [
    "BasicPitchNoteEvidenceAdapter",
    "Basic Pitch human vocal diagnostic",
    "candidato 986a5ac",
    "TimelineTests"
  ],
  "planned_paths": [
    "tests/basic_pitch_human_smoke.py",
    ".github/workflows/basic-pitch-human-smoke.yml",
    "AGENTS.md",
    "MEMORIA_CONTINUA.md",
    "RETOMADA_ATUAL.md",
    "docs/LYRAVOXEN_CURRENT_STATE.md"
  ],
  "tests": [
    {
      "name": "CSV newline regression",
      "action": "targeted",
      "reason": "Reproduzir registros vazios Windows",
      "evidence": "Teste isolado Python com LF CRLF CRCRLF aprovado; script completo pendente"
    },
    {
      "name": "Human vocal diagnostic",
      "action": "targeted",
      "reason": "Confirmar inferência e ingestão C# nas duas gravações",
      "evidence": "Run 49587733539 falhou; novo push dispara cenário corrigido"
    },
    {
      "name": "Windows build",
      "action": "ci-integration",
      "reason": "Workflow existente dispara por alteração de teste",
      "evidence": "#4128 7/7"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## Diagnóstico neural #1 e correção CSV Windows — 15/12/2026
- Run 49587733539 falhou na leitura CSV, linha 101, ValueError not enough values to unpack (expected 2, got 0). Log confirma instalação das dependências, verificação/carregamento ONNX CPU e retorno de predict da primeira gravação vocadito_10; não confirma as duas gravações nem o adaptador C#.
- Basic Pitch 0.4.0 escreve CSV com open(...,"w") sem newline=""; no Windows pode produzir CRCRLF. Corrigir leitor para ignorar somente registros vazios, manter bytes e tempos originais, rejeitar linhas incompletas e limitar contagem. Adicionar autoteste LF/CRLF/CRCRLF e negativos antes da inferência.
- #4128 ainda não terminal na consulta. Candidato isolado candidate/basic-pitch-windows-csv-4128, não integrar antes de confirmar HEAD e estado terminal. OpenCode pausado por franquia até 14:30 segundo captura; Kilo Auto Free aguardando permissão para git branch -a. Sem compra nem escopo protegido. Marco 5/9.

## Checkpoint #4127 e prova neural humana direcionada — 15/12/2026
- #4127 SUCCESS 7/7, SHA 1cb41e2c2c70f17be639b6127097247c085d3736, run 49584950893; artefatos ativos x64 16902034117, portátil 16902721560, instalador 16902198861, checkpoint 16901354187.
- Prioridade do operador: reduzir trabalho lateral e obter evidência real de áudio, sem percentual fictício. Novo workflow direcionado Basic Pitch human vocal diagnostic: Windows CPU, versão Basic Pitch 0.4.0 e ONNX 1.20.1, valida modelo por blob upstream c30e5f9; duas gravações humanas vocadito_10 e vocadito_14 (CC BY 4.0 conforme NOTICE oficial), commit Spotify 9991303bba609a3b93089d13ec80d1d495083596. Download limitado, hashes e tempos de inferência, CSV real validado no adaptador C# existente. Sem áudio em artefatos ou instalador; sem métricas inventadas, sem ground truth, sem par instrumental, sem gate 6. Execução CI pendente.
- O workflow não reativa BenchmarkRunner pausado, não instala dependências no produto, não cria agenda, não toca em main/Equipe/Android/APK/DeX, trust, cues, UI/Ajuda/Remoto. Standard Windows runner de repositório público; nenhuma compra. OpenCode 7626c16 candidato em revisão, demais agentes sem entregas verificadas. Marco 5/9 até corpus PT-BR autorizado, pares independentes, anotações/adjudicação e comprovação real.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "1cb41e2c2c70f17be639b6127097247c085d3736",
  "run": {
    "id": 49584950893,
    "number": 4127,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "1cb41e2c2c70f17be639b6127097247c085d3736",
    "run_id": 49584950893,
    "number": 4127
  },
  "objective": "Executar inferência neural em canto humano e passar notas ao adaptador existente",
  "cause": "#4127 valida contratos, não inferência; ambiente local sem ONNX e rede",
  "existing_assets": [
    "BasicPitchNoteEvidenceAdapter",
    "TimelineTests",
    "Windows build",
    "Spotify Basic Pitch fixtures CC BY 4.0"
  ],
  "planned_paths": [
    "tests/basic_pitch_human_smoke.py",
    "tests/Lyravoxen.TimelineTests/BasicPitchHumanSmoke.cs",
    "tests/Lyravoxen.TimelineTests/Program.cs",
    ".github/workflows/basic-pitch-human-smoke.yml",
    "AGENTS.md",
    "MEMORIA_CONTINUA.md",
    "RETOMADA_ATUAL.md",
    "docs/LYRAVOXEN_CURRENT_STATE.md"
  ],
  "tests": [
    {
      "name": "Human vocal neural inference and C# parse",
      "action": "targeted",
      "reason": "Primeira prova neural humana; sem usar corpus privado",
      "evidence": "Novo workflow direcionado, relatório com hashes e duração; pendente"
    },
    {
      "name": "Windows build",
      "action": "ci-integration",
      "reason": "Alteração no harness C# existente",
      "evidence": "#4127 7/7; novo CI acionado pelo push"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## Checkpoint #4126 e integração comparativa — 15/12/2026
- #4126 SUCCESS 7/7, SHA b6ede90e6f46c112eba867edf6dcb09840c5e92e, run 49583272094. Artefatos ativos: x64 16902012494, instalador 16900852998, portátil 16899903142, checkpoint 16900172933.
- Integrar candidato 13f182a6144205c5e3a5b9dcd0ab5da7e45ab909: comparação por ocorrência e intervalo de referência comum; cinco regressões C# aguardam novo CI. Diagnóstico de divergência, sem inferência neural nem aceite acústico.
- Kilo: cadastro GitHub apresentou "The check did not finish"; orientar nova tentativa ou método alternativo oficial, sem contornar verificação ou contratar créditos. Mistral mostra missão na aba, mas nenhum novo ref confirmado. Marco 5/9, sem alteração de áreas protegidas.

## Candidato de comparação de mapas durante #4126 — 15/12/2026
- Base b6ede90e6f46c112eba867edf6dcb09840c5e92e, #4126 run 49583272094 em execução; candidato isolado candidate/basic-pitch-map-agreement-4126.
- CompareDiagnosticMaps reutiliza mapas do motor atual para quantificar divergência entre cromagrama FFT e evidência de notas: compara somente ocorrências com identidade igual e intervalo comum, não compara frames por índice, não extrapola ou cria cues. Registra cobertura parcial e diferença assinada/max em ms. Exige dois anchors por ocorrência; não certifica identidade do áudio, precisão ou aceitação. Cinco regressões sintéticas adicionadas, C# pendente.
- Sem reativar BenchmarkRunner, sem novo motor ou mudança de UI, Ajuda, Remoto, trust/projeção, limiares, main/Equipe/Android/APK/DeX. Sem serviço pago. Marco 5/9; corpus autorizado e inferência neural real pendentes.

## Checkpoint #4125 e integração da grade temporal — 15/12/2026
- #4125 SUCCESS 7/7, SHA cb4b05120d66f01ab7a7fcf2f6aba8bcb76e9e4a, run 49578801881. Artefatos ativos: x64 16898429556, portátil 16898299533, instalador 16898489620, checkpoint 16899707773.
- Integrar lote de precisão temporal 28a214b e revisão CodeRabbit c2697c8: código e três regressões C# aguardam novo CI. Preserva relógio absoluto, orçamento e limites de confiança. Não declara ganho acústico.
- Kilo Desktop exibiu Auto Free, sem workspace e sem login, janela não respondendo. Sem execução confirmada; manter local e gratuito, sem ativar cloud cobrada. Marco 5/9; inferência real, corpus autorizado e testes físicos pendentes.

## Revisão CodeRabbit recebida — 15/12/2026
- PR #171: https://github.com/jabesguitar/Lyravoxen/pull/171#pullrequestreview-6354523338. Revisão publicada; risco de merge mínimo com cobertura parcial, uma observação documental (chamada para AGENTS.md). Verificada no HEAD candidato e corrigida em docs/14C_VOCAL_TO_INSTRUMENTAL_TRANSFER.md. Não equivale a aceite acústico, nem autoriza merge do PR antigo.
- Candidato de relógio permanece isolado enquanto #4125 executa. Nenhuma função paga ativada ou autofix contratado.

## Candidato de precisão do relógio Basic Pitch durante #4125 — 15/12/2026
- Base cb4b05120d66f01ab7a7fcf2f6aba8bcb76e9e4a; #4125 run 49578801881 em execução na consulta. Branch isolada candidate/basic-pitch-clock-grid-4125; não integrar até confirmar CI/HEAD.
- Corrige arredondamento na quantidade de frames e índices de sobreposição usando limites multiplicados reais, preservando intervalos positivos, orçamento e cancelamento. Oráculo independente JS: 49.500 verificações (4.500 contagens, 45.000 intervalos), 97 divergências na contagem antiga, nenhuma divergência na variante corrigida. Não é execução C# nem benchmark acústico. Três regressões C# adicionadas.
- Sem alterar limiares, projeção, UI/Ajuda/Remoto, trust ou escopo protegido; sem dependências pagas. 5/9 mantido. Inferência neural e corpus autorizado pendentes.

## Checkpoint #4124 e diagnóstico por trecho — 15/12/2026
- #4124 terminal SUCCESS 7/7, SHA fa8c1b6199ea8195968d30d5015b7d0c83a9f578, run 49573622715. Artefatos ativos: x64 16897610861, portátil 16896687447, instalador 16897082344, checkpoint 16898040700.
- Portagem seletiva do candidato 3ad30101e2238a6318738f3a23102c52f6eec566: AlignExcerpt permite localizar trechos depois do limite de 512 frames da referência completa, sem reduzir busca do playback, remover silêncio ou alterar índices absolutos. Valida duração finita e mantém apenas frames completos do intervalo. Cinco regressões sintéticas, execução C# pendente CI.
- CodeRabbit acionado no PR #171, nenhuma revisão ainda observada; OpenCode 256a4c2 em auditoria, Mistral/Hoplite sem branch nova confirmada. Não repetir tarefa delegada de inferência nem reativar BenchmarkRunner pausado. Sem despesas adicionais, sem alteração de trust, cues, UI/Ajuda/Remoto ou áreas protegidas. Marco 5/9: corpus humano autorizado e inferência real pendentes.

## Checkpoint #4123 e alinhamento de notas por seções — 15/12/2026
- #4123 terminal SUCCESS 7/7; SHA 8774a7dbccfdec40dabbab2d1701ce7831ccf690; run 49568125790. Artefatos ativos: x64 16895411272, portátil 16895880893, instalador 16895950810, checkpoint 16895881254.
- BasicPitchNoteEvidenceAdapter ganhou AlignSections: referência completa até 24.000 quadros, playback até 4.096, seção individual até 512 via serviço existente; preserva tempos absolutos e identidades de ocorrência. Rejeita intervalos fora da duração e quantidade inválida de seções antes de parsing. Sem duplicar motor, sem alteração de limiares/trust/cues/projeção. Regressões sintéticas novas pendentes de CI; não é inferência neural nem benchmark acústico.
- Marco funcional 5/9. Próxima frente: inferência local Basic Pitch com versão/modelo fixados, direitos comprovados e benchmark por seção contra o produtor cromático existente. Corpus PT-BR autorizado, anotações independentes, adjudicação/holdout e testes físicos pendentes. Sem novo serviço pago, sem alteração de UI/Ajuda/Remoto ou main, Equipe, Android/APK/DeX.

## Frente complementar de notas musicais — 15/12/2026
- #4121 SUCCESS 7/7, SHA 93a26bcccad3bf184d983bea5ed81b26b4796e11, run 49562567576; artefatos ativos 16892976377 (x64), 16892176794 (portátil), 16891042997 (instalador), 16891008195 (checkpoint). Candidato de poda DTW b06f443 integrado com lease; #4122 run 49566174382 em execução.
- Pesquisa motivada pelo Songscription: Basic Pitch (Apache-2.0) e Sync Toolbox (MIT) verificados na documentação upstream; não contratar serviço. Nova fonte candidata BasicPitchNoteEvidenceAdapter converte CSV numérico real do upstream em chroma temporal e chama matcher existente. Preserva silêncio, polifonia, tempo e transposição; bounds e cancelamento. Testes integrados TimelineTests, execução C# pendente.
- Candidato isolado candidate/basic-pitch-note-evidence-4122. Não confundir adaptação CSV com inferência neural executada, não declarar ganho acústico ou 6/9. Próximo: benchmark local com modelo/licenças fixados, pares reais autorizados, comparação com motor atual; não alterar limiar ou projeção sem prova. Sem custo adicional, sem alteração de áreas protegidas.

## Candidato de poda exata DTW durante #4121 — 15/12/2026
- Base 93a26bcccad3bf184d983bea5ed81b26b4796e11; #4121 run 49562567576 em execução na última consulta. Candidato independente sem disparar CI Principal concorrente.
- Poda exata de prefixo/sufixo inalcançáveis e cálculo de cosine só em predecessores válidos. Oráculo JS 9537 casos, custos/caminhos idênticos, score calls modeladas 2543207 -> 917511; não é medição real de latência. Regressão C# com padding e índices absolutos, execução pendente.
- Sem alterar limiares, janela do operador, UI/Ajuda/Remoto, trust, cues ou áreas protegidas. Não usar heurística que esconda refrões. Marco 5/9 até evidência humana.
- Candidato candidate/chatgpt-dtw-exact-4121. Revalidar CI/HEAD antes de integração, sem forçar nem mesclar drafts.

## Retomada pós-operação noturna e ferramentas de corpus — 15/12/2026
- #4120 SUCCESS 7/7, SHA 01b29b8fb0774c8bebf063ba7660a64a2104af98, run 49480970298, artefatos ativos portátil 16851162992, x64 16851412765, instalador 16851348884, checkpoint 16850859428. Sem aceite acústico.
- Auditoria da automação: 9 disparos, zero commits novos atribuíveis, ~124 segundos acumulados; meta 18 ciclos não demonstrada; janela encerrada. Não repetir agendamento improdutivo como substituto de engenharia.
- Portagem seletiva de candidate/opencode-night 3229a727489c15ec7c28774d50ea6c67ec2b750b: ferramentas locais Python para manifesto C#, preflight, exemplo, checklist, rascunho de consentimento e regressões. Corrigida divergência de identidade dos anotadores (C# OrdinalIgnoreCase), flags booleanas, CSV finito/estrito, fixtures duplicadas e saída exclusiva. Teste conectado ao harness existente. Revisão estática; testes novos pendentes CI.
- Não portar cache cromático ainda (propriedade Chroma inexistente e mutabilidade/identidade não validadas) nem janela heurística (pode mascarar repetição fora da janela e alterar margem). Revisar em candidato independente. Marco 5/9; corpus humano real permanece pendente. Sem custos novos, merge de draft, UI/Remoto ou escopo protegido.

## Candidato independente durante #4119 — 15/12/2026
- Base c43816539920f869d51312204a0757479919e546, #4119 in_progress na consulta, quatro jobs verdes, build em curso. Não sobrepor CI Principal.
- Dois ciclos de código: pré-voo de janela DTW sem início acústico válido (preserva reason code) e seleção linear dos dois picos globais relevantes (preserva ranking e margem). Oráculo algorítmico em JS: 12.000 casos determinísticos equivalentes ao redutor guloso; não executa código C#. Três regressões C# incluídas; .NET não disponível localmente, CI pendente.
- Candidato isolado candidate/chatgpt-night-dtw-4119, sem merge automático. Workflow de push Principal não inclui branches candidate. Revalidar HEAD e CI antes de eventual integração. Marco 5/9, sem novos custos, alteração de UI/Ajuda/Remoto ou áreas protegidas.
- Disparos automáticos 02:07 e 03:10 improdutivos; próxima execução registrada 04:10. Não confundir agendamento com execução contínua.

## Checkpoint #4118 e cancelamento do matcher acústico — 15/12/2026
- #4118 terminal SUCCESS 7/7, SHA 725900b605aefc707c6b3dfbfbf1d8c4de8385c2, run 49476065119; artefatos ativos checkpoint 16849693400, instalador 16849017453, x64 16848882704, portátil 16848712906.
- Rodada automática 03:10 consultou estado mas declarou zero novos commits/testes/recibo. Falha operacional registrada; retomada manual com duas mudanças no matcher DTW: cancelamento cooperativo antes e durante normalização e a cada 64 colunas DP; recusa de relógios negativos no caminho direto em paridade com MatchTemporal. Três regressões direcionadas no harness TimelineTests. Revisão estática, execução pendente CI; sem mudança de critérios, UI, Ajuda, Remoto, trust ou cues.
- PR #171 revisado: melhorias 14M.4–14M.6 já presentes na Principal; não duplicar nem mesclar draft. Marco 5/9; corpus autorizado e evidência real pendentes. Sem despesa ou áreas protegidas. Meta noturna é de ciclos comprovados, não relatórios ou builds vazios.

## Checkpoint #4117 e limites do avaliador lexical — 15/12/2026
- #4117 terminal SUCCESS 7/7, SHA 23c3a705b1eae8daff3ad885ec5464fbd9dee22b, run 49468210322. Artefatos ativos: portátil 16846605401; x64 16846420489; checkpoint 16845586929; instalador 16845571989. Sem prova acústica humana.
- Candidato: avaliador JSON legado aplica rejeição de membros duplicados, limite LCS de 2 milhões de células também fora do modo direto e criação exclusiva de relatório. Regressão CLI cobre entrada válida, duplicata, matriz excessiva e colisões. Revisão estática; execução pendente CI. Sem mudança de métricas, trust, UI, Ajuda ou Remoto.
- Operação noturna: primeiro disparo antecipado às 02:07 encerrou sem trabalho; não repetir. Cline atingiu quota gratuita, Freebuff e OpenCode sem candidatos novos observados na primeira página de branches; não contar propostas como código validado. Marco 5/9, corpus autorizado pendente. Sem despesas ou alterações protegidas.

## Checkpoint #4116 e integridade ELAN — 15/12/2026
- #4116 terminal SUCCESS 7/7, SHA b9002622917483e7b3f9143d6adafa02dc0ee9e2, run 49466791413. Artefatos ativos: portátil 16845675192; instalador 16845117671; x64 16844433646; checkpoint 16843989953. Sem prova acústica humana.
- Candidato: conversor EAF rejeita TIER_ID duplicado e valores de anotação ausentes/múltiplos; mantém valores explicitamente vazios ignorados. Teste de regressão com fixture válida e três casos negativos. Revisão estática; execução pendente de CI. Sem alteração de critérios de aceitação, trust, UI, Ajuda ou Remoto.
- PRs #170/#171 permanecem draft sem novos SHAs observados. Marco 5/9, corpus humano autorizado e avaliação real pendentes. Sem custos, merge automático ou alterações protegidas. Operação noturna: preservar cadência suportada, trabalhar em candidatos independentes durante CI, não promover progresso sem prova.

## Checkpoint #4115 e proteção da exportação lexical — 15/12/2026
- #4115 terminal SUCCESS 7/7, SHA ca347721539380b2bac81da6c58dae1a46b577cc, run 49465437631, concluído 01:51 BRT. Artefatos ativos: instalador 16845445605; portátil 16844837573; x64 16844737776; checkpoint 16843389456. Onze builds consecutivos verdes após #4104. Integridade de entrada de revisão validada pelo CI geral; logs individuais dos novos testes não identificados nesta consulta. Sem prova acústica humana.
- Próximo candidato: conversor lexical usa CSV estrito, captura csv.Error no CLI e exige destino novo para JSON via criação exclusiva, preservando entradas e relatórios anteriores. Dois testes e documentação incluídos. Revisão estática; execução dos novos testes pendente. Sem alteração de trust, critérios, projeção, UI, Ajuda ou Controle Remoto.
- Copilot #170 f33c1bc e #171 bff13570 continuam draft; nenhuma publicação nova observada. OpenCode auditoria encerrada no último registro, Freebuff em execução na última captura e Cline conectado sem execução confirmada. Não inferir atividade atual de agentes externos; Codex/Antigravity/Railway sem telemetria atual. Custo adicional zero, permissões e isolamento mantidos.
- Marco 5/9; corpus humano PT-BR autorizado, anotações independentes, adjudicação e avaliação real continuam pendentes. Sem despesas, agendamento, merge automático ou alterações em main, Equipe e Android/APK/DeX.

## Checkpoint #4114 e integridade de entrada da revisão acústica — 15/12/2026
- #4114 terminal SUCCESS 7/7, SHA 7d6c3128ff1383b5d9a8c1dc32076633d4be2f27, run 49463635549. Artefatos: Lyravoxen-Principal-Windows-x64 16844066578; Lyravoxen-Principal-Windows-x64-portable 16843931645; Lyravoxen-Principal-Installer-Windows-x64 16843438843; Lyravoxen-Principal-CI-Checkpoint 16842554655. Seleção linear 14M.6 validada pelo CI; sem prova acústica humana.
- Candidato 901fbb560457addaeed3900fe5c322de1430721b: conversor rejeita colunas CSV duplicadas, linhas com quantidade incorreta de valores e membros JSON duplicados no resumo de revisão, usando o helper do intake. Preserva campos opcionais vazios e resumo válido. Testes novos pendentes de CI; sem alteração de trust, projeção, UI, Ajuda ou Controle Remoto.
- Protocolo obrigatório de custo adicional zero (issue #168 comentário 7723603175): somente recursos efetivamente gratuitos ou já incluídos, sem compra, assinatura, créditos adicionais, hospedagem paga, trial com cobrança ou pagamento por uso. Verificar custo total de modelo, compute, armazenamento e excedentes antes de ativar. Se não comprovadamente gratuito, não executar.
- Protocolo universal multiagente (comentário 7723716305): pré-voo de permissões, execução direta do escopo autorizado sem confirmações redundantes, respeitar aprovações obrigatórias, não repetir operação negada; diante de bloqueio trabalhar em alternativa independente permitida. Cline Cloud conectado na captura, ClineFree selecionado, execução não confirmada; Freebuff em auditoria na última captura, OpenCode local aguardando nova tarefa. Copilot em reserva. Não expor dados privados nem alterar áreas protegidas. Marco 5/9, corpus humano PT-BR autorizado, anotações e avaliação real pendentes. Sem despesas, agendas ou merge automático.

## Checkpoint #4113 e 14M.6 linear — 15/12/2026
- #4113 terminal SUCCESS 7/7, SHA c9667a1b4bacc5d1da87306ff20a0b989f2b18a8, run 49461999254. Artefatos: Lyravoxen-Principal-CI-Checkpoint 16843731565; Lyravoxen-Principal-Windows-x64-portable 16843366103; Lyravoxen-Principal-Installer-Windows-x64 16842518547; Lyravoxen-Principal-Windows-x64 16841929385. JSON estrito do corpus validado pelo CI, sem prova acústica humana.
- Candidato 21baa70ccff83c453d5a37202ae6fa11d463f1dc: portagem seletiva do Copilot bff13570, seleção linear do segundo pico usando sobreposição temporal real, sem buckets. Testes de refrões repetidos, duração irregular e sobreposição prolongada; comparação com oráculo guloso. Revisão estática; testes locais relatados pelo Copilot; CI integrado pendente. Sem alteração de critérios, projeção, Ajuda ou Remoto. Não implica medição de latência real.
- Expansão multiagente solicitada pelo operador: Freebuff Cloud e Cline Cloud oferecem execução em navegador e modelos gratuitos conforme documentação oficial; Kilo Cloud pode cobrar compute; OpenHands Cloud gratuidade de execução não confirmada. Nenhuma sessão externa iniciada, conta criada, conexão concedida ou despesa realizada. GitHub conectado; Copilot em reserva, OpenCode local em auditoria. Preservar dados privados, usar branches isoladas, escopo explícito, quotas e pré-voo de permissões. Marco 5/9; corpus humano autorizado e avaliação real pendentes.

## Checkpoint #4112 e consistência JSON do corpus — 15/12/2026
- #4112 terminal SUCCESS 7/7, SHA d98bb487bdbfe167ac7746e627a709ea982429b9, run 49460941490. Logs dos jobs Ubuntu 152257543032 e Windows 152257543271 confirmaram as três regressões 14M.5. Artefatos: checkpoint 16843520266; x64 16843176343; installer 16842661574; portátil 16842189660. Sem prova acústica humana.
- Candidato 8b827b383545a0b0d9344be6bdeec1457d695a36: os codecs C# de manifesto e ground truth reutilizam rejeição recursiva de membros JSON duplicados antes da desserialização. Testes de round-trip, raiz, nomes escapados e duplicatas aninhadas. Revisão estática; teste .NET do candidato pendente no CI. Não altera trust, direitos, limiares, projeção, Ajuda ou Controle Remoto. Quatro paths de implementação/teste/docs e quatro de continuidade.
- Copilot #171 16075dae segue isolado; revisão 7723151326 propôs seleção linear exata dos dois picos, evitando buckets por índice em tempos irregulares. Operador informou aviso de 79% dos créditos utilizados; nenhuma contratação. OpenCode recebeu missão de propostas textuais e matriz de evidências; execução atual não confirmada. Protocolo de permissões mantido. Marco 5/9; corpus PT-BR autorizado, anotações e avaliação real pendentes. Sem agendamento, escopo protegido ou teste físico solicitado.

## Checkpoint #4111 e portagem seletiva Copilot 14M.5 — 15/12/2026
- #4111 terminal SUCCESS 7/7, SHA ae9b4c6d6459e80e1116f78fe8bcb13840fcbe83, run 49459450214. Artefatos: checkpoint 16842023397; x64 16840984012; installer 16840718749; portátil 16840689544. Sem prova acústica humana.
- Copilot PR #171 500269f8ecac2852bb51386a8fa3ba39d13c8de9: dois arquivos de código/teste idênticos na Principal e no candidato anterior 7f4dd2a; portagem seletiva mantém documentação/PCM/JSON e pré-voo. 14M.5 conta inícios dentro da janela, limita 40.000 candidatos e 100 milhões de operações estimadas, pré-normaliza cromas e adiciona três regressões. Testes locais relatados pelo agente, CI integrado pendente. Não foi medida aceleração real nem equivalência numérica para todos os valores; sem alteração de projeção ou critérios do gate. Matcher legado, não novo motor de canto.
- Pré-voo de permissões segue vigente. PRs #170/#171 não mesclados automaticamente; OpenCode em missão de propostas textuais. Marco 5/9; corpus autorizado, anotações e avaliação humana ainda bloqueiam 6/9. Nenhum custo, agenda ou escopo protegido; Ajuda/Remoto sem alteração funcional neste lote diagnóstico.

## Checkpoint #4110 e integração seletiva do Copilot 14M.4 — 15/12/2026
- #4110 terminal SUCCESS 7/7, SHA 23073cab2385cbdc8f3bcb53a384bf687afbedd3, run 49458016327. Artefatos: Lyravoxen-Principal-CI-Checkpoint 16842196305; Lyravoxen-Principal-Installer-Windows-x64 16841916014; Lyravoxen-Principal-Windows-x64 16841915896; Lyravoxen-Principal-Windows-x64-portable 16841716370. PCM/JSON integrados, sem prova acústica humana.
- Copilot PR #171 7f4dd2a99a44158489452c6afd5f1859423ef401 divergiu 1 ahead/3 behind da base; os dois arquivos de código/testes foram comparados integralmente com ancestral comum e estavam intactos na base atual. Portagem seletiva preserva PCM/JSON e documentação nova. Limites 512/4096 frames e cancelamento do matcher legado; três regressões; testes locais relatados pelo Copilot, CI integrado pendente. Não altera timeline, critérios de aceitação, Ajuda ou Remoto. PR #170 permanece separado.
- OpenCode concluiu auditoria e propôs gerador de manifesto, ponte JaCRC e documentação; orientado a entregar diffs como texto, sem alterações locais/privadas. Não confirmar atividade instantânea. Marco 5/9; três pares autorizados, anotações humanas, adjudicação e validação real continuam pendentes. Sem custos/agendas/áreas protegidas.

### Protocolo anti-erro — pré-voo de permissões (ordem do operador, 15/12/2026)
Antes de emitir comandos a agentes, conferir escopo, branch, efeitos e permissões reais. Usar operações mínimas e separadas por nível de autorização; não usar --prune, force ou limpeza ampla desnecessários. Não repetir operação negada, não declarar aprovação inexistente nem contornar proteções. Operações já permitidas seguem sem confirmação redundante; se houver aprovação técnica obrigatória, identificar a pendência e executar outra tarefa independente permitida. Agrupar somente aprovações compatíveis quando a plataforma permitir. Preservar dados privados, worktrees, áreas protegidas e limites gratuitos. Instruções de tarefa não equivalem a aprovação técnica. Referência: issue #168, comentário 7722778754.

## Checkpoint #4109 e lote acústico PCM/JSON — 15/12/2026
- #4109 terminal SUCCESS 7/7, SHA 1b8ebcf727693a937690a07a73b731dca0804630, run 49457041573. Logs Ubuntu 152244547953 e Windows 152244548089 confirmaram invariância pt-BR/en-US com tempos fracionários. Artefatos: Lyravoxen-Principal-Windows-x64-portable 16841865178; Lyravoxen-Principal-Installer-Windows-x64 16841576410; Lyravoxen-Principal-Windows-x64 16841460647; Lyravoxen-Principal-CI-Checkpoint 16841136534. Sem prova acústica humana.
- Lote combinado 0187b44ae5e30ac03061372d44b078ce3eedcf40: valida GUID PCM extensível e tamanho da extensão/bits; rejeita membros JSON duplicados nos dois consumidores de evidência. Seis paths de implementação/teste/documentação e quatro de continuidade; fixtures novas ainda pendentes no CI, sem alteração de cues, limiares, UI, Ajuda ou Remoto. Não reescreve evidências históricas.
- Copilot #170 f33c1bc permanece em revisão; sessão nova tentou fetch --prune novamente após negação; preservar aprovações e usar fetch específico sem prune. Não repetir operação negada. OpenCode não confirmado em execução atual. Marco 5/9, corpus humano autorizado e avaliação real pendentes. Sem custos, agendamentos ou alterações protegidas.

## Checkpoint #4108 e identidade acústica invariante — 15/12/2026
- #4108 terminal SUCCESS 7/7, SHA dcc9e2c86c7c00caf92fce99eeb60290279a31a7, run 49455715085. Artefatos: Lyravoxen-Principal-CI-Checkpoint 16841495162; Lyravoxen-Principal-Installer-Windows-x64 16840253083; Lyravoxen-Principal-Windows-x64-portable 16839969430; Lyravoxen-Principal-Windows-x64 16839719716. Sem prova acústica humana.
- Candidato a45292f53bc0598049ebc7c5c408c260b9870253: corrige formatação de tempos fracionários na identidade dos eventos acústicos por FormattableString.Invariant. Teste pt-BR/en-US exige mesmos IDs, JSON e hash com tempos fracionários. Sem alteração de critérios, cues, layout, Ajuda ou Remoto; artefatos antigos não reescritos. Revisão estática efetuada; .NET ausente no executor ChatGPT, teste novo pendente CI.
- Copilot #170 publicou f33c1bc, revisão 7722552915 solicita impedir exclusão de arquivo substituído após reinício e proteger referências equivalentes por caminho. Manter draft, sem duplicação. OpenCode local identificado no clone Antigravity; não confirmar atividade atual nem expor dados privados. Marco 5/9; pares humanos autorizados e anotações/avaliação real continuam bloqueios. Sem gastos, agendamentos ou áreas protegidas.

## Checkpoint #4107 e integridade do manifesto WhisperX — 15/12/2026
- #4107 terminal SUCCESS 7/7, SHA 8a19a18ae9e188763464d5cee36bd00e4b410e29, run 49454206979. Artefatos: Lyravoxen-Principal-Windows-x64-portable 16840270908; Lyravoxen-Principal-Windows-x64 16840066357; Lyravoxen-Principal-Installer-Windows-x64 16840036747; Lyravoxen-Principal-CI-Checkpoint 16838498883. Proteção do intake aprovada no CI, não comprova canto humano.
- Candidato 3d7ed0eaa1dfc0e56849b3278fd0bce32fa2608d: rejeita destino de manifesto dentro do cache WhisperX antes de carregar modelo ou criar diretórios; preserva atualização de manifesto externo exigida pelo PowerShell/app. Dois testes direcionados incluídos e documentação. Diff revisado; testes novos ainda NÃO executados localmente, CI pendente. A proteção é de contenção por caminho resolvido, não garantia contra hardlinks ou mutações concorrentes. Nenhuma mudança de UI, Ajuda, Remoto ou contrato do app neste lote de diagnóstico.
- OpenCode instalado, captura mostrou 4 chamadas Shell e execução ativa; diretório exibido jabes/modo Build não confirma isolamento. Repositório público, orientar pesquisa isolada sem dados locais privados; agente não confirmado ativo neste instante. Copilot PR #170 segue draft, último SHA 3c2e78d, sem integrar. Marco 5/9; corpus autorizado, anotações humanas e avaliação real permanecem bloqueios. Sem custos, agendas ou escopos protegidos.

## Checkpoint #4106 e candidato de integridade do corpus — 15/12/2026
- #4106 terminal SUCCESS 7/7, SHA 8d6c082b0ab8859226c9925eb2c8ec53b17cbc02, run 49451499408. FlaUI 152228593706: Whisper NoAVX/PT, PCM sintético 4 âncoras, max_error_ms=0, sem promoção de timeline, WPF PASS. Artefatos ativos: instalador 16838451381, portátil 16838208201, x64 16839105605, checkpoint 16838745913.
- Candidato bb3c550d37581febc5e013a6c28b18ccab185d61: CLI de intake cria relatório exclusivamente com open('x'), sem substituir entradas privadas ou relatórios anteriores. Dois testes novos, documentação e pré-voo. Teste local isolado da primitiva aprovou criação e cinco colisões/aliases (arquivo, hardlink, symlink, symlink pendente, relatório); suíte completa ainda pendente no CI. Sem alteração de critérios acústicos, interface, Ajuda ou contrato remoto neste lote exclusivamente CLI.
- Copilot #170 permanece isolado; operador rejeitou staging que poderia incluir alterações não autorizadas da Bíblia. Não duplicar nem integrar. Proatividade: OpenCode Desktop em instalação pelo operador, não confirmar agente ativo sem evidência; demais ferramentas em avaliação. Marco 5/9, corpus humano autorizado e avaliação real pendentes. Sem custos, novos agendamentos, main/Equipe/Android/APK/DeX.

## Checkpoint #4105 e proteção contra sonda obsoleta — 14/12/2026
- #4105 terminal SUCCESS, SHA 56970593e8a477a6f5cc97e516310f02990e7b72, run 49450513219; todos os sete jobs aprovados, incluindo continuity_guard, build e FlaUI. Artefatos ativos: instalador 16838111655, portátil 16838256311, x64 16838246329, checkpoint 16837679700. Corrigida falha de pré-voo #4104; não prova canto humano.
- Integração candidata c979de5066909bf82c3a9e3d12a36e63da22a768: captura identidade e sessão antes de sondas assíncronas e revalida antes de efetivar troca offline; após pauseVideo descarta transição antiga se faixa/sessão mudou. Ajuda e verificações estruturais incluídas. Diff revisado; testes desta alteração ainda pendentes CI; interleaving WPF físico não comprovado. Remoto preservado.
- Copilot #170 continua draft, SHA 7e596d052cc41af534aaf44414e7c4724a7240c4; operador mostrou execução de TimelineTests e alterações ainda locais do agente. Aguardar publicação para revisão, não duplicar. Codex sem candidato confirmado; Antigravity cota esgotada. Marco 5/9. Sem custos adicionais ou escopos protegidos. Próxima ação: validar CI novo, revisar PR #170 quando SHA mudar, atacar bloqueio de corpus acústico real autorizado.

## Checkpoint #4104 e correção de pré-voo — 14/12/2026
- #4104 terminal FAILURE SHA 784ba12f0ca1c80009b835ce822a4f12666a62f2, run 49449852075. Jobs Windows/Ubuntu sync e remoto PASS; cloud-worker-tests 152220315418 falhou na etapa Check project continuity protocol com "preflight: missing, invalid or protected planned paths". Build/FlaUI skipped. Último verde #4103 SHA 3316125db8325b369082f94a3eaf12e9ba836344, instalador 16834253138. Não promover #4104.
- Causa confirmada por leitura de tests/continuity_guard.py e record: regex de proteção rejeitou docs/REGISTRO_EQUIPE_ENGENHARIA_2026-12-14.md pelo segmento EQUIPE no nome. Documento de colaboração, não a área protegida, já publicado no SHA falho. Não editar esse arquivo nem relaxar regex. Record novo descreve apenas o diff corretivo sobre #4104; histórico de identidade de gravação preservado. Guard agora informa caminhos rejeitados com repr e limite, adiciona casos negativos de colisão e tipo inválido. Revisão estática realizada; suíte completa Python no checkout e CI ainda não executadas para novo SHA. Antes de publicar, conferir nomes com mesma regra; não voltar a criar nomes com segmentos protegidos. 
- Copilot PR #170 continua draft; revisão solicitada, aguardar novo SHA e verificar. Antigravity cota esgotada, Codex sem entrega confirmada. Marco 5/9 sem falsa promoção. Sem despesas ou mudanças em escopos protegidos.

## Checkpoint #4103 e equipe colaborativa — 14/12/2026
- #4103 terminal SUCCESS, SHA 3316125db8325b369082f94a3eaf12e9ba836344, run 49444038632; instalador 16834253138, portátil 16834223748, x64 16834604416, checkpoint 16834659784, todos ativos. Jobs de testes Windows/Ubuntu, build, FlaUI, remoto e checkpoint aprovados; não prova canto humano.
- Candidato 924279e9859f4b44051fa5208333eb8e08ba17d4: impede associação automática e gravação cruzada quando IDs explícitos de YouTube divergem, preserva fallback único sem ID; quatro regressões e Ajuda, Remoto usa lógica compartilhada. Diff revisado, testes C# do candidato ainda pendentes do CI. Integração somente fast-forward com lease da base verde.
- Memória permanente dos colaboradores, limites e divisão de trabalho: docs/REGISTRO_EQUIPE_ENGENHARIA_2026-12-14.md. Copilot PR #170 draft, commit 7e596d052cc41af534aaf44414e7c4724a7240c4, candidato de persistência de Pedidos recebido e revisado; comentário de revisão 7721546004, pendências de tratamento de falhas nos call sites e regressões. Não mergear automaticamente. Antigravity instalado e repo local clonado, Starter Quota esgotada até 21/12/2026 23h30:32 conforme tela do operador. Codex Cloud recebeu instrução preparada; execução/entrega ainda não confirmada. Não afirmar onze agentes ativos sem evidência. ChatGPT integrador único, GitHub fonte de verdade, Actions validação. Nenhuma compra, credencial publicada, tarefa Railway paga ou alteração main/Equipe/Android/APK/DeX. Marco 5/9 permanece.

## Checkpoint #4102 e persistência transacional — 14/12/2026
- #4102 terminal SUCCESS, SHA ec6c42ea0d3cf4e5d02c68cae8608a2808a31425, run 49442754955, todos os jobs aprovados. Solution Scout 19 testes reais passaram em job 152196086071, incluindo falso verde e FinalizeArtifact. Artefatos: instalador 16835265907, portátil 16834557059, x64 16834852506, checkpoint 16834387577. Sem prova de canto real.
- Próximo lote: corrige falsa confirmação de salvamento do ponto de reprodução. Antes, posição de objeto compartilhado era alterada antes de SaveLibrary e erro ainda avançava throttle; agora transação restaura posições antigas em falha/exceção, só atualiza snapshot separado após sucesso, novo throttle isolado por referência, reinício em zero preservado. Mantém critérios de associação existentes. Ajuda atualizada; Remoto mantém mesmos controles e usa método corrigido. Não muda cues, motor, player ou layout. Oito casos C# de regressão e verificações de integração adicionados; NÃO EXECUTADOS localmente (sem .NET/checkout), CI pendente. Proatividade: continuar tarefas independentes durante CI, não disparar builds vazios. Marco 5/9, corpus humano e aceite físico pendentes.

## Checkpoint #4101 e anti-erro aplicado ao solucionador — 14/12/2026
- #4101 terminal SUCCESS, SHA 34a4385af2e776d32450896f2b6b4efb39361193, run 49440695941, todos os jobs aprovados. FlaUI 152191367922: Whisper NoAVX/PT, PCM sintético publicado 4 âncoras erro 0 ms, WPF PASS. Artefatos ativos: instalador 16834010535, portátil 16833750842, x64 16834270045, checkpoint 16833890822. Não prova canto humano.
- Anti-erro aplicado ao código real do Solution Scout: upstream completed com skipped/neutral/conclusão ausente não pode ser verde; action_required/startup_failure/stale são falha; classificação distinta para falha FinalizeArtifact/CreateArtifact observada na #4056; erro de compilação concreto mantém prioridade. Regressões adicionadas ao CI existente, sem alterar workflow. Diagnóstico independente em Python isolado: reproduz falso verde anterior e verifica 12 cenários de estados; download do checkout falhou DNS raw.githubusercontent.com, não foi executada suíte completa local. CI pendente para a nova integração; não afirmar aceite.
- Proatividade: recuperar auditoria Railway fdc98134-6453-409e-8fc1-5a2d065cfba7 sem despertar VM e sem custo. Corrigir lacuna ainda presente no código atual, não repetir correções antigas. Manter máximo de ações úteis por rodada, recibos na issue #168, nenhuma contagem artificial. Agendamento existente continua limitado a uma vez por hora; 23h30 fechamento. Marco funcional 5/9, dependências corpus humano, trust e testes físicos preservadas. Sem mudanças de produto/UI/Remoto, gastos, novos agentes pagos, main/Equipe/Android/APK/DeX ou workflow.

## Checkpoint #4100 e incidente de produtividade da automação — 14/12/2026
- #4100 SUCCESS terminal, produto 391d06300ef9412d1342e383f63633d142af480e, run 49414434859; instalador 16819906652, portátil 16817734982, x64 16817854729, checkpoint 16819458063, não expirados. Detecção estática CS1597 passou no fluxo; não é prova de canto real.
- Auditoria ChatGPT às 22h41: rodadas 20h30, 21h30, 22h30 registradas como completed, durações aproximadas 18, 13 e 19 segundos. Último resultado admitiu nenhum commit, novo teste ou registro na issue #168. HEAD sem avanço desde antes das 20h30. Causa interna do agendador desconhecida; falha observada de produtividade, não ausência de disparo. V4 salvo no agendador, próximo horário 23h30 só fechamento; exige recibos início/fim e classificação explícita de entrega, bloqueio ou improdutividade. Não garante execução. 
- Ação de recuperação real: proteger retomada online contra corrida durante awaits da inicialização WebView e escrita do HTML. Identidade da gravação e sessão rechecadas, arquivo temporário exclusivo e troca apenas após validação, callback de timeout antigo não interfere com sessão nova. Ajuda atualizada; Remoto sem alteração de protocolo ou controles (status existente continua válido). Regressões estáticas adicionadas, execução C#/WPF ainda pendente no CI. Sem alteração de limiares ou promoção de cue.
- Prioridade 6/9: corpus autorizado PT-BR, anotações, trust e execução real. Sem despesas, main/Equipe/Android/APK/DeX ou novos workflows. Não inventar progresso.

## Checkpoint #4099 e protocolo de urgência V3 — 14/12/2026
- #4099 terminal SUCCESS: produto 14aaeb298bbf9c2a9e627d65df45a6b145588b32, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49412552733; FlaUI 152094966205: NoAVX português, PCM sintético publicado 4 âncoras / 0 ms e WPF PASS. Artefatos ativos: instalador 16818148651, portátil 16817863775, x64 16818777816, checkpoint 16818788414. Não é prova de canto real.
- Operador autorizou engenharia noturna ChatGPT das 20h30 às 23h30 America/Maceio, 14/12/2026, uma rodada por hora, fechamento às 23h30. Tarefa confirmada habilitada; não é workflow GitHub. Sem novas agendas, despesas ou agentes pagos. Retomar da fonte GitHub mesmo em nova conversa.
- Auditoria de falhas reais e protocolo anti-erro V3 permanente: docs/PROTOCOLO_ANTI_ERRO_NOTURNO_2026-12-14.md. Prioridade urgência: progresso funcional 5/9→6/9→7/9→8/9→9/9, não quantidade de builds. Verificar logs exatos, testes locais possíveis, diff/lease, preservação da Ajuda/Remoto, sem ciclos redundantes. 
- Novo detector estático de CS1597 em tests/csharp_lint.py, reproduz declaração exata da falha #4090 e oito fixtures. Sonda local Python de expressão regular passou 8/8; lint completo e compilação .NET não executados localmente, dependem de CI. Não altera produto nem workflows. Marco 5/9 permanece; corpus PT-BR, anotações, trust e testes reais ainda faltam.

## Checkpoint terminal #4098 e recuperação de agente — 14/12/2026
- #4098 SUCCESS, run 49409904459, produto 4d7255643a193be126db1f6e5e67026b686ced40, todos os jobs verdes; FlaUI 152085271739 confirma NoAVX português, PCM sintético 4 âncoras max_error_ms=0.0 e WPF. Artefatos ativos: instalador 16816559495, portátil 16817194315, x64 16817029287, checkpoint 16816784265. Sem prova física/acústica de canto; runner pausado ainda não compilado.
- Recuperado diff real de task Railway 1098fda9-89bf-4d8c-a35e-d093be595074 (13/12) em resultado arquivado, sem acordar VM. Quatro blobs de base idênticos; patch aplicado com contexto e revisado. Candidato 9820dd96d6b7f3f59b8267f6ad161a93f6c4d8fe, dois commits sem divergência: Qwen3 forced alignment opcional, oito arquivos exatos e versão upstream Apache-2.0 verificada, validação estrita de tempos e manifestos, sem instalação de modelo. API C# não chama timestamps e nenhum cue/projeção alterado; Ajuda e Remoto do produto preservados, sem anunciar função indisponível.
- Verificação independente no executor: blobs correspondem ao GitHub; após restaurar fixture bootstrap ausente, 18 testes com mocks OK, schema JSON válido, py_compile exit 0. Nenhuma inferência real, alinhador upstream speech-only; não prova canto PT-BR. CI será nova execução de integração, não build vazio. Evidência docs/QWEN3_ALIGNER_AGENTE_RECUPERADO_4098.md.
- Railway trial conectado, quota US$5 atingida; automações desativadas, sem novos agentes/cobrança. Rotas alternativas gratuitas em docs/ROTA_AGENTES_SEM_CUSTO_2026-12-14.md. Reutilizar resultados reais de agentes já concluídos antes de iniciar novos. Não pedir token ao operador. Gmail rascunho não enviado. 
- Marco funcional 5/9. Prioridade 6/9 corpus PT-BR autorizado, anotações, adjudicação, runtime e execução reais. Sem main/Equipe/Android/APK/DeX, custos ou agenda.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "7d6c3128ff1383b5d9a8c1dc32076633d4be2f27",
  "run": {
    "id": 49463635549,
    "number": 4114,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "7d6c3128ff1383b5d9a8c1dc32076633d4be2f27",
    "run_id": 49463635549,
    "number": 4114
  },
  "objective": "Rejeitar entradas CSV e JSON ambíguas na conversão e revisão de anotações acústicas",
  "cause": "DictReader sobrescrevia colunas duplicadas e aceitava linhas desalinhadas; resumo JSON de revisão aceitava membros repetidos",
  "existing_assets": [
    "annotations_to_json.py",
    "validate_corpus_intake.unique_json_object",
    "corpus_intake_tests.py",
    "CI #4114"
  ],
  "planned_paths": [
    "docs/14E_PTBR_AUTHORIZED_CORPUS.md",
    "tests/corpus_intake_tests.py",
    "tools/whisperx-aligner/annotations_to_json.py",
    "AGENTS.md",
    "MEMORIA_CONTINUA.md",
    "RETOMADA_ATUAL.md",
    "docs/LYRAVOXEN_CURRENT_STATE.md"
  ],
  "tests": [
    {
      "name": "Rejeição de CSV ambíguo e resumo JSON duplicado",
      "action": "ci-integration",
      "reason": "Preservar integridade das anotações, inclusive campos opcionais vazios e resumo válido",
      "evidence": "Novos testes de regressão; revisão estática; CI pendente"
    },
    {
      "name": "Regressões e continuidade",
      "action": "ci-integration",
      "reason": "Preservar motor, corpus e funcionalidades aprovadas",
      "evidence": "Workflow existente; pendente"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## Checkpoint terminal #4097 — 14/12/2026
- SUCCESS confirmado no run 49407407342 / produto 2493b3e19bd427b47e21caa365514e24e10e2472, todos os jobs concluídos. FlaUI 152077298140: PASS Whisper NoAVX e português nativo; PASS published PCM sintético → extrator Windows real → DTW → 4 âncoras não assinadas, max_error_ms=0.0, sem promoção de timeline; WPF iniciou. Artefatos não expirados: instalador 16817096973, portátil 16816097134, x64 16815244589, checkpoint 16815654765. Não é prova de canto humano ou teste físico.
- Candidato 22d779c1db5a6e80a5ba647acc94773b6ad8b351, dois commits sobre base verde sem divergência, integra bloqueio do relógio online durante retomada, status no remoto e Ajuda, e classificação diagnóstica do runner (exit 5 para medição insuficiente). Revisão textual feita; CI e compilação do runner ainda pendentes. Nenhuma autorização para alterar workflow pausado do runner.
- Operador autorizou Railway, exclusivamente alternativas sem custo. Conector Railway funcional, projeto Lyravoxen Night Engineering encontrado. Limite de agentes US$ 5 atingido, uso de agentes US$ 5,01, conta trial; Railway confirma que não há faturamento em plano pago nesta conta. Duas automações existentes desativadas. Execuções anteriores falharam com HTTP 402 e falta de escrita GitHub. Não aumentar limites, ativar automações ou iniciar novas tarefas pagas. Não divulgar credenciais. Agente externo não despachado nesta sessão.
- GitHub público e runners padrão gratuitos conforme documentação oficial. Antigravity Individual gratuito com cota semanal é alternativa a verificar na conta/app; Aider + modelo local sem chamada paga é alternativa dependente de hardware. Não confundir instalação com execução real. Detalhes e três tarefas independentes em docs/ROTA_AGENTES_SEM_CUSTO_2026-12-14.md.
- Gmail conectado: rascunho acadêmico para fonUFAL criado, não enviado; sem contratação. A dependência de corpus/consentimento/anotação permanece.
- Marco funcional 5/9; preparar 6/9 sem inventar evidência. Sem main/Equipe/Android/APK/DeX, despesas ou agendamentos.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "2493b3e19bd427b47e21caa365514e24e10e2472",
  "run": {
    "id": 49407407342,
    "number": 4097,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "2493b3e19bd427b47e21caa365514e24e10e2472",
    "run_id": 49407407342,
    "number": 4097
  },
  "objective": "Preservar relógio local enquanto retorno online não confirmado, corrigir classificação diagnóstica do runner e atualizar continuidade sem custo",
  "cause": "Mensagens do iframe confirmado podiam alterar relógio/projeção antes do handoff; runner retornava 0 mesmo quando medição não comparável; Railway quota atingida",
  "existing_assets": [
    "MainWindow.MediaFailover",
    "YouTube player bridge",
    "Ajuda e controle remoto",
    "BenchmarkRunner",
    "GitHub Actions público",
    "Agentes Railway existentes (desativados)"
  ],
  "planned_paths": [
    ".agents/agents/audio-benchmark-auditor.md",
    ".agents/agents/continuity-auditor.md",
    "AGENTS.md",
    "MEMORIA_CONTINUA.md",
    "RETOMADA_ATUAL.md",
    "docs/LYRAVOXEN_CURRENT_STATE.md",
    "docs/RETOMADA_ONLINE_RELOGIO_CANDIDATO_4097.md",
    "src/Lyravoxen.Desktop/MainWindow.Help.cs",
    "src/Lyravoxen.Desktop/MainWindow.Remote.cs",
    "src/Lyravoxen.Desktop/MainWindow.xaml.cs",
    "tests/ai_layout_parity.py",
    "tools/Lyravoxen.BenchmarkRunner/Program.cs",
    "tools/Lyravoxen.BenchmarkRunner/README.md",
    "docs/ROTA_AGENTES_SEM_CUSTO_2026-12-14.md"
  ],
  "tests": [
    {
      "name": "Online resume clock and interface parity",
      "action": "ci-integration",
      "reason": "Validar separação relógio e status durante probe",
      "evidence": "tests/ai_layout_parity.py; Windows CI existente; teste físico futuro"
    },
    {
      "name": "Runner diagnostic classification",
      "action": "targeted",
      "reason": "Auto-teste negativo acrescentado; workflow de publicação pausado",
      "evidence": "tools/Lyravoxen.BenchmarkRunner/Program.cs --self-test; não executado ainda"
    },
    {
      "name": "Reuse Windows published PCM evidence",
      "action": "reuse",
      "reason": "Sem alteração do extrator nesta rodada",
      "evidence": "run 49407407342 / job 152077298140 PASS synthetic WAV, 4 anchors; não prova gate"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## Protocolo de aceleração orientado à entrega — 14/12/2026
- Comunicação ao operador: somente marcos funcionais 5/9 → 6/9 → 7/9 → 8/9 → 9/9 como progresso; CI/commits ficam no registro técnico. Não exigir prova de urgência nem repetir perguntas já respondidas.
- Caminho crítico: 6/9 três pares humanos PT-BR autorizados, anotações independentes/adjudicação e execução acústica real; 7/9 calibração e holdout mensurado, sem vazamento; 8/9 benchmark físico i5/Xeon; 9/9 aceite Principal/Holyrics, incluindo Pedidos→Próxima→Ao Vivo, seek/restart/trocas e projeção com antecipação de 1 s. Manter critérios históricos.
- Durante CI, trabalhar no bloqueio funcional prioritário. Agrupar correções relacionadas; não emitir build vazio, nem cancelar execução saudável. Um escritor na Principal com lease; candidatos isolados, integração somente após base verde e revisão. Para cada dependência externa registrar responsável, ação, evidência exigida e estado. Ao falhar duas vezes pelo mesmo motivo, investigar causa e mudar abordagem, nunca baixar limiar.
- Agentes: consultar capacidade e conexão real antes de delegar; cada tarefa independente recebe SHA de base, objetivo, escopo, critérios de saída, teste reproduzível e diff recuperável. Exigir identificador real de execução e resultado; auditor não escreve. Não simular agentes nem iniciar cobranças/agendamentos. Railway existe em registro histórico, mas plugin não conectado nesta sessão; recuperar acesso para verificar tarefas existentes, sem criar duplicatas.
- Corpus: priorizar aquisição em paralelo com engenharia; pesquisar fontes novas por licença e idioma, preservar YouTube como plataforma principal, mas separar reprodução online de prova acústica. MUSDB18/MedleyDB não confirmam três pares PT-BR com todos os direitos; OnAir CC BY-SA 4.0 merece triagem de idioma/letra/consentimento, ainda não elegível (https://github.com/sevagh/OnAir-Music-Dataset). Não baixar/reutilizar sem verificar autorização aplicável. Gmail não conectado; contato acadêmico/produção já rascunhado em docs/PACOTE_CONTATO_CORPUS_PTBR_MARCO_6_DE_9_2026-12-13.md; envio depende de conexão/autorização, não foi realizado.
- Correção independente no BenchmarkRunner: código 5 para medição não comparável, preserva relatórios; lote holdout não contabiliza como concluída. Self-test negativo acrescentado, C# não executado. Publicação do runner segue pausada; não alterar workflow sem autorização. Candidato inclui proteção do relógio de retomada online 633aa73c, ainda sem CI; base Principal 2493b3e (#4097 em andamento na última leitura). Sem alteração de main/Equipe/Android/DeX, gastos ou agendamentos. Marco permanece 5/9.

## Continuidade 14/12/2026 — #4096 falhou no teste acústico publicado; correção de fronteira PCM
- #4096 (49404801232), produto ecb17d20c5e473cc6a7d92825afd4948c9775edd, terminal FAILURE: 6/7 jobs aprovados; build/empacotamento, Sync Windows/Linux, Cloud Worker, Playwright e checkpoint verdes. FlaUI 152067419660: Whisper NoAVX passou; PublishedAcousticSmoke falhou antes de abrir WPF, reason=segment_alignment_abstained. Artefatos deste build existem, mas não são recomendados: installer 16814054714, portátil 16815747139, x64 16814069490, checkpoint 16814799979. Último verde #4095.
- Causa provável reproduzida numericamente: início da janela calculado por end - 4096/24000 retorna 1.9999999999999998 em vez de 2.0. A seleção por sobreposição inclui indevidamente a primeira janela do segundo segmento no primeiro, comprometendo a janela/ordem de playback. Corrigir início pelo índice inteiro de amostras antes da divisão, sem afrouxar score, margem, janela, rejeição de silêncio ou exigência de quatro âncoras. Smoke agora verifica fronteiras exatas e exibe diagnósticos individuais. CI Windows ainda necessário para confirmar causa e resultado; Python confirmou aritmética e similaridade aproximada, não execução C#.
- Não promover 5/9 nem afirmar prova humana. Preservar repertório, identidade YouTube, Ajuda/Remoto (sem alteração de interface ou contrato externo neste lote), sem main/Equipe/Android/DeX, gastos, workflows ou agendamentos. Próximo: conferir novo CI e, se verde, avançar para corpus humano autorizado.

## Continuidade 14/12/2026 — #4095 aprovado / próximo lote
- #4095 (49403287834), commit ac440431dd231409c0cc95ee11075b743b40ea88, terminou success. Artefatos: instalador 16815551197, portátil 16815706221, Windows x64 16814991581, checkpoint 16814417164.
- Controle remoto Playwright: 170 aprovados; bridge JS com API simulada aprovado. Coorte externa: 8/8 erro 150, inclusive controle oficial M7lc1UVf-VE; zero reprodução comprovada. Não atribuir isso automaticamente a indisponibilidade no PC do operador, nem repetir sondagem como se fosse evidência acústica.
- Novo lote: smoke do DLL publicado com WAV sintético +3 semitons e silêncio inicial; exige âncoras independentes e não promove timeline. Validação Python auxiliar não equivale a execução C#. Relógio/estado do iframe agora exige identidade efetiva via getVideoUrl; bloqueia divergência e protege retomadas assíncronas. CI pendente.
- Repertório: 23 vídeos e 2 playlists originais, mais 7 candidatos musicais independentes e 1 controle; 5/9 permanece até prova acústica humana autorizada. YouTube continua prioridade; não alterar main/Equipe/Android/DeX, não contratar serviços ou inventar agentes.

## 14/12/2026 — #4094 verde; YouTube como plataforma prioritária e correção de sessões
#4094 terminal SUCCESS, produto 6ad7c4749b7bced267864167ccca753525ee0fcb, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49400552892; installer 16813451575, portable 16814330371, x64 16814350368, checkpoint 16813596302. Windows/Linux validaram correções C# de janela e silêncio. Diagnóstico externo job 152048879777: 23 links, zero reprodução comprovada, 10 erro 150 e 13 playback não confirmado (ver log), zero verificação visual/acústica. Operador prevê ~90% de uso YouTube; manter integração oficial como prioridade. Preservar os 23 links + duas playlists no manifesto original. Novo manifesto de avaliação independente: sete vídeos musicais em cinco grupos de composição (Há Uma Saída, Imagine, Harpa 526, Deus dos Deuses, O Escudo) e controle de infraestrutura M7lc1UVf-VE da documentação oficial. Não chamar isso holdout acústico: direitos/visual e gravação não confirmados; não usar para ajustar limiares. Sonda externa agora usa coorte nova por padrão no CI para evitar repetir 23 bloqueios; manifesto anterior testável pela CLI. Código 101/150 e autoplay são distintos, nenhum contorno de restrições. Candidato 3d7abdc87ec0cdde9346eb6064b22abd0d301104: ponte JS terminaliza sessão após erro, impede eventos tardios e reporta autoplay bloqueado; desktop invalida sessão, fecha documento online na transição local (inclusive retorno online falho), não sobrescreve falha ao voltar do await de histórico, mantém próxima offline indisponível e remoto reconhece seleção offline. Ajuda atualizada. JS real extraído e executado com API fake no executor: 6 verificações passaram, sem prova de mídia. Novo teste Node integrado ao job existente; C# pendente. Mantidos critérios, main/Equipe/Android, gastos, workflows e agendamentos intactos. 5/9 até prova humana autorizada.

## 14/12/2026 — #4093 verde; stress gospel e duas correções acústicas
#4093 SUCCESS, produto c451db66ece5f39c23f36e959dd84be88d5f70e7, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49399109797; installer 16811849703, portable 16812204188, x64 16812378090, checkpoint 16812068757. Playwright 170 ok; todos 12 players oficiais retornaram erro 150 (incorporação não permitida), zero reprodução e prova visual/acústica. Não confundir CI verde com canto real. Operador forneceu mais 11 vídeos únicos, dois repetidos deduplicados e 2 playlists: 23 vídeos + 2 playlists, com metadados declarados de transposição (-1/-2/-3/-4), covers violino/piano e gravações antigas; direitos e letras na tela não verificados. Integrado candidato 3e74ebe3e05456bed17d35163f8523e24a61af8f: restringe início da DP à janela ANTES de otimizar, evita descartar ocorrência válida; silêncio isolado fora da ocorrência não rejeita a faixa inteira, mas não permite caminho atravessar lacuna; referência e alvo totalmente silenciosos rejeitados. Mantém proteção de projeção. Regressões C# -4..+4 semitons, janela, silêncio, ainda pendentes CI. Modelo reduzido Python executado (9/9 shifts, silêncio introdutório score 1, silêncio interno .875, janela restrita .875). Experimento separado PCM sintético original, timbre/vibrato e andamento diferentes: 9/9 transposições, P95 15,3–16,5 ms em 11 fronteiras, negativo custo .4834 vs .0064–.0097; resolução 32 ms, não são letras ou voz humana; script tools/whisperx-aligner/gospel_stress_pcm.py. Ver docs/STRESS_GOSPEL_TRANSPOSE_COVERS_2026-12-14.md. Sem agente externo despachável neste ambiente, usar CI e execução independente sem simular; Copilot cloud exige plano elegível e não contratar. Sem main/Equipe/Android, novos workflows ou agendamentos. Marco 5/9 até áudio humano PT-BR autorizado e validação. Próxima ação confirmar CI e medir motor completo em arquivos autorizados, não repetir probes vazios como prova acústica.

## 14/12/2026 — #4092 verde; repertório gospel do operador no laboratório virtual
#4092 terminal SUCCESS, produto d450b8a9fe254b0af506f50fe4d54d7627351dd7, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49396493740. Installer 16813060197, portable 16812845520, x64 16812007006, checkpoint 16810139105. Operador forneceu 12 links (3 pares voz/playback, álbum Poemas, Faraó ou Deus, Harpa 570/3/305/304) e pede verificar letras na tela antes da prova acústica. Manifesto tests/js/gospel_repertoire.json, sonda oficial IFrame com relógio e identidade em Chromium no job Playwright existente; rede/player externo bloqueado não vira sucesso nem falha do produto, cada caso registra estado. Nenhum download, OCR, captura de áudio ou promoção. Capturas opcionais para revisão visual local, não anexadas automaticamente. Hino 304 associado a karaokê pelo autor da página https://www.joanir.com/2019/10/harpa-crista-304.html; não verificado por frames. Todos os casos mantêm visual e direitos unverified. TimelineTests usa os três pares reais de IDs com cues sintéticos para provar que não se copiam tempos aprovados entre gravações. Álbum precisa de identidade por segmento antes de mapear letras, não validar por VideoId sozinho. Executor local sem DNS YouTube nem Chromium; novo CI necessário. Nenhum resultado de reprodução ou sincronismo real alegado. 5/9 permanece; sem main/Equipe/Android, alteração de workflow, despesas ou agendamentos.

## 14/12/2026 — proatividade aplicada: laboratório gospel e transição confirmada
Base verde #4091 (72135504090f2c32c380e574541523222a41dec1, checkpoint documental; produto 81f147b8f2f193cfb74130af3bdfe2c03077e98f). Operador reforça autonomia para localizar repertório, testar em VM, corrigir todos os bloqueios e coordenar tecnologias sem depender de pesquisa manual dele. Integrados sete arquivos do candidato b5b002c0b0d4680b4e4a333ec50b2d1258db747b, revisados sem sobreposição com checkpoint: preservar seleção nova, rollback da confirmação, invalidar prévias antigas, consumir próxima somente quando player está Playing ou áudio local MediaOpened, inclusive fallback; Ajuda/Remoto e lint atualizados. CI integral pendente. Laboratório ceee6a1265777da65e715742243490fdfb8e8100 integrado como ferramenta de diagnóstico separada, sem modificar motor de produção ou workflow: teste Linux executado e aprovado (1 unittest, caminho positivo e 5 rejeições); dois WAV sintéticos, +3 semitons, 5 fronteiras, mediana 24 ms e P95 29,6 ms em ambos métodos, sem ganho de ataques neste cenário; resolução 64 ms. Não prova canto humano. Repertório Harpa 39/545, Raridade e A Casa É Sua; WorshipCommons dois pares em português identificados com permissão não lucrativa, direitos de desenvolvimento e PT-BR ainda não confirmados. Detalhes docs/LABORATORIO_PARES_GOSPEL_2026-12-14.md. DNS externo indisponível no executor local; não houve download de música nem prova acústica humana. Sem ferramenta de acesso Tor ou executor de subagentes independente, não simular. Usar pesquisa pública, CI Windows/Linux, FlaUI e Playwright; não contornar acesso/licença, não alterar main/Equipe/Android/workflows nem criar agendamentos ou gastos. Marco 5/9; prioridade uma música real autorizada e depois três pares PT-BR, anotação independente, holdout e validação. Próximo: confirmar CI deste lote e avaliar arquivos autorizados com benchmark, sem promover automaticamente.

## 14/12/2026 — #4091 verde; prioridade acústica 6/9 e evidência experimental
#4091 terminal SUCCESS, produto 81f147b8f2f193cfb74130af3bdfe2c03077e98f, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49393242768. Artefatos disponíveis: installer 16808094655, portable 16811040564, x64 16810616614, checkpoint 16809799416. Operador exige destravar o motor real, não acumular compilações. Auditoria: consenso é diagnóstico, produtor acústico não assina, mapper exige evidência e não promove; faltam execução vertical real, corpus PT-BR autorizado, calibração e teste físico. Candidato acústico 6ed4f9a272f837ea134730bfb93c4f2a1e0ee3af, branch candidate/acoustic-baseline-gate6-4091, experimento local com áudio sintético e DTW: chroma P95 53 ms, chroma+ataques 7 ms, 11 fronteiras, +3 semitons e andamento variável; controle negativo custo maior, sem confiança calibrada. Não é canto nem prova de produção. Pesquisa Sync Toolbox, LyricsAlignment-Multilingual, MPB Corpus e CoversBR (dados NC). Ver docs/DESTRAVAR_GATE6_BASELINE_ACUSTICO_2026-12-14.md no candidato. DNS de áudio externo e .NET local indisponíveis. Próximo: comparar baseline/nativo em uma música real autorizada, depois três pares com anotação/holdout; manter integração Pedidos/Próxima/Ao Vivo, Ajuda/Remoto e critérios. Candidato de transição b5b002c0b0d4680b4e4a333ec50b2d1258db747b permanece isolado, revisar antes de integrar; não desviar prioridade para builds vazios. Marco 5/9, sem nova prova física. Sem main/Equipe/Android/gastos/agendamentos.

## 14/12/2026 — #4090: contrato offline aprovado; corrigir sintaxe de PendingLyricsArchive
#4090 terminal FAILURE, produto b88c4b5e5c5f5bdd22d5246638a2ea7cc41867d7, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49392251301. Cloud Worker (incluindo ai_layout_parity), Sync Windows/Ubuntu, Playwright e checkpoint SUCCESS; build falhou na etapa Build, CS1597 LibraryFolder.cs L48, ponto e vírgula excedente após propriedade automática PendingLyricsArchive. FlaUI skipped. Remover somente o ponto e vírgula; preservar tipo nullable, intenção durável e serialização. Novo CI integral necessário; última verde #4087 installer 16807762422. Durante CI, candidato de transição rebaseado a743960dd2860811f19997d1a711f121f10b0590 e aprofundado ddade86afd9069c5c7d1fc4cc70047da0963e645 (candidate/next-track-transition-4090): preservar seleção nova, rollback de confirmação, invalidar prévia antiga, consumir próxima somente após Playing ou MediaOpened inclusive fallback, Ajuda/remoto e guardas estáticas. Candidato não compilado, não promover até base verde e rebase conferido. 5/9 permanece sem prova acústica autorizada ou teste físico novo. Protocolos ativos; sem main/Equipe/Android, gastos/agendamentos.

## 14/12/2026 — #4089: contrato offline deve seguir MediaOpened
#4089 terminal FAILURE, produto 616815048635970d7129502347dd399fd9c38886, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49390531563. Sync Windows/Ubuntu, Playwright e checkpoint SUCCESS; Cloud Worker falhou em ai_layout_parity.py (L103: chamada antiga PrepareLocalAudioProfileAsync(video); em MainWindow.xaml.cs). Build/FlaUI skipped. A chamada foi movida para MainWindow.MediaFailover.cs por 7a5f1fd, após MediaOpened, seek, play e duração real, com guarda de gravação offline e retenção de letra. Atualizar contrato estático com sequência ordenada e proibição de chamada prematura no arquivo antigo; não alterar comportamento, Ajuda/remoto ou reduzir gate. Verificação localizada dos oito pontos e ausência de chamada antecipada aprovada; CI integral obrigatório. Último produto verde #4087, installer 16807762422. Candidato becc0cca8d040e5442742b8fb8c604b264412883 (Pedidos→Próxima→Ao Vivo) ainda isolado; revisar sobre base atual e integrar somente após CI verde. Protocolo anti-erro/aceleração, continuidade, proatividade, Ajuda e Controle Remoto vigentes. Marco funcional 5/9; corpus acústico autorizado/teste físico ainda não comprovados. Sem main/Equipe/Android, gastos ou agendamentos.

## 14/12/2026 — #4088: corrigir mensagem de preservação, sem alterar gate
#4088 terminal FAILURE, produto 00e8bc86b7cbbd6286f362325431ce84d4ec7574, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49389993661. Sync Windows/Ubuntu e Playwright aprovados; Cloud Worker passou Ajuda, lint e contrato Gemini, falhou ai_layout_parity.py exclusivamente no literal "tempos de frase existentes foram preservados". Build Windows/FlaUI não executados. Restaurar mensagem explícita no código, não enfraquecer teste. Último produto verde #4087 instalador 16807762422. Candidato de transição Pedidos→Próxima→Ao Vivo becc0cca8d040e5442742b8fb8c604b264412883, branch candidate/next-track-transition-4088: guarda de confirmação tardia, preview desatualizada, rollback da próxima e Ajuda/remoto. Não promovido; após CI da correção terminal verde, conferir rebase e integrar. Marco real 5/9; sem prova acústica autorizada ou teste físico novo. Continuar trabalho útil durante CI, sem compilações vazias, main/Equipe/Android, custos ou agendamentos.

## 14/12/2026 — Protocolo anti-erro e aceleração: continuidade útil até o limite da sessão
Determinação do operador: executar sucessivamente o máximo de ações úteis possíveis durante a conversa, sem parar para pedir decisões técnicas já autorizadas. GitHub deve refletir trabalho real: enquanto CI executa, preparar e revisar lote independente; ao terminar, registrar evidências e artefatos, corrigir falha ou integrar candidato revisado, sempre um escritor Principal e lease sobre HEAD. Não criar builds vazios, duplicados, loops artificiais, nem interpretar atividade CI como progresso funcional. Não afirmar trabalho assíncrono inexistente, não contornar limites, não alterar cron/workflows para manter indicador ativo. Parar somente por bloqueio real, risco fora do escopo ou limite da sessão; deixar próximo comando/commit documentado. Protocolo anti-erro: conferir contratos e dependências, testes de regressão, rollback, identidade e efeitos no player, Ajuda e Controle Remoto a cada lote; não enfraquecer gates. Sem autorização nova para gastos, main/Equipe/Android ou agendamentos.
#4087 terminal SUCCESS, produto 1217665578ee6e48f124fb7bcf5adc4d3d8ba9aa, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49388148192; instalador 16807762422, portable 16807278666, x64 16806099508, checkpoint 16806434791. Integração candidata 7a5f1fd412612830bededd30c8a9ad6d8987eb44 revisada (16 arquivos): intenção durável de arquivo para VideoId exato, recuperação com CAS sem sobrescrever revisão divergente; perfis exatos gravam antes de novos cues/realce; preparação offline após MediaOpened e duração real, compositor correto; Ajuda/remoto e regressões. Publicar após verificação de base e CI novo. Não é transação multiprocesso; replay automático não cobre áudio local legado. Sem prova acústica nova, 5/9 mantido. Próximo: reforçar caminho Pedidos→Próxima→Ao Vivo e tratar bloqueios reais da prova acústica autorizada.

## 14/12/2026 — #4086 aprovada; integração funcional do sincronismo
#4086 terminal SUCCESS, produto 5eee6a73e839306614eba5fa4b35ff5a23da4c32, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49386583332; instalador 16806734083, x64 16806971706, portable 16808000254, checkpoint 16806538318. Todos os gates automatizados aprovados. Ainda sem teste físico/acústico novo; 5/9 funcional preservado. Candidato integrado 3ffe6c56fd0290ca154e8a29a4d0069b4b7329a7: aprovação de perfil revalida gravação, texto, revisão, duração e cache do áudio depois de awaits; preserva cues se SaveLibrary falhar; geração Holyrics impede sequência antiga de assumir depois de revisão; limpa realce antigo após gravação efetiva; Ajuda/remoto e regressões estáticas. Comparação confirmada de nove arquivos, sem alterações de player base, workflows ou branches protegidas. Publicar com lease sobre HEAD verificado e CI novo. Priorizar continuidade sem espera ociosa, transação biblioteca/arquivo e prova de áudio autorizada, sem promover candidatos sem evidência. Não alterar main/Equipe/Android; sem gastos, novo agendamento ou agentes simulados.

## 14/12/2026 — #4085 reprovada por contrato estático anterior ao rollback
#4085 run https://github.com/jabesguitar/Lyravoxen/actions/runs/49385994467, produto cb48766c7d6654859b0538626242a0e7b0c8b748, terminal FAILURE. Ajuda e csharp_lint passaram; contrato Gemini falhou em literal antigo (if (libraryPersisted) ArchiveCurrentLyrics(); / return libraryPersisted;). Código novo retorna false após rollback e true só após SaveLibrary; atualizar teste para exigir ordenação real da gravação, rollback, saída false, histórico, arquivo e true, sem relaxar a proteção. Último produto aprovado #4083. Candidato funcional separado 7d23826f59cb6ca5a01cdf16bc9f0b2c565c8a78 (candidate/word-projection-revision-4085) protege geração/entrega Holyrics e invalida realce antigo após revisão, Ajuda/remoto e teste estático. Não integrar antes de CI da correção terminal verde e rebase conferido. Sem prova acústica nova, 5/9 permanece. Prioridade funcional, não números de compilação. Sem main/Equipe/Android/custos/agendamentos.

## 14/12/2026 — sequência funcional sem espera ociosa: salvar sem comprometer o Ao Vivo
#4084 terminal FAILURE, produto ba958f80c38a4a4666cfa276f9cbd23840da63f7, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49385200408. Cloud Worker falhou exclusivamente em cobertura de Ajuda: rótulo Preparar rascunho ausente; demais gates posteriores não executados. Corrigida a Ajuda sem relaxar teste. Último instalador aprovado 16805388856 (#4083). Candidato funcional 0643f3b4f8d73d77ca28d638fc665cd8000a000e: snapshot reversível de ficha/duplicatas/pastas e cues para falha de SaveLibrary, restauração das mesmas referências, rascunho mantido, histórico só após sucesso, Ajuda e remoto atualizados e regressão. Não é transação biblioteca+arquivo permanente; falha do arquivo após biblioteca bem-sucedida permanece próxima frente. Sem teste físico novo, 5/9 permanece. Operador pede avançar sucessivamente sem espera ociosa; priorizar implementação útil e aproveitamento de CI sem builds redundantes. Registrar todo terminal. Sem main/Equipe/Android, custos ou novos agendamentos. Próximo: CI deste lote, persistência do arquivo e proteção do perfil palavra a palavra após revisão, prova acústica autorizada.

## 14/12/2026 — prioridade funcional exclusiva do operador e revisão seletiva utilizável
#4083 terminal SUCCESS, produto 9ac53ea7805356ee74f6080d3fb722f2a822e308, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49383097091; installer 16805388856, x64 16804837970, portable 16804412899, checkpoint 16804898029, todos disponíveis. Registro técnico apenas: operador exige comunicação focada no progresso funcional 5/9→6/9→7/9→8/9→9/9, não em quantidade de jobs ou compilações. Priorizar implementação do caminho real Pedidos→Próxima→Ao Vivo, corrigir gargalos de utilização antes de novas melhorias periféricas, não pedir detalhes técnicos ao operador. Proatividade máxima dentro do escopo e ferramentas reais, sem afirmar execução assíncrona ou contorno de limites. Preservar main/Equipe/Android, custos e agendamentos.
Lote integrado 5ef2e8d1acb2236444364477bb8fdb50d74046ce (corpus JSON estrito, confiança bíblica, recuperação de artefatos), acrescido de ação funcional 66c331b85ac3182708fb4b71159604cf64640023: menu IA Revisar correções de tempo, diferenças frase/segundos, seleção explícita, revalidação do diário antes/depois, rascunho isolado no Cadastro de Letras, preservação de cues ao vivo e flags NeedsReview. Bloqueios de troca de mídia, nova proposta, reprodução, suspensão e edição pendente; Ajuda local/remota. Não é aprovação automática, transação biblioteca+arquivo nem teste físico. Regressão estática adicionada. Novo CI obrigatório; marco 5/9 permanece até evidência acústica real com corpus autorizado, dupla anotação, adjudicação e holdout. Não repetir testes físicos já provados, mas o último conhecido foi reprovado. Não há executor externo de agentes observado. Próximo: verificar novo CI terminal, testar fluxo real numa música autorizada, resolver persistência de correção e completar evidência gate 6. Documento docs/REVISAO_SELETIVA_OPERADOR_2026-12-14.md.

## 14/12/2026 — #4082 FAILURE, correção cirúrgica e caminho crítico 6/9
#4082 terminal 5 SUCCESS, 1 FAILURE, 1 SKIPPED, produto b6b97ef2b0591ab5b868dc480959e07233c769b5, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49381181729. Cloud Worker, Playwright, Sync Windows, Sync Ubuntu e checkpoint SUCCESS. Build job 151980877458, etapa Test cue timeline: CS0136 Program.cs L62, variável local catalog colide com variável top-level L876; renomear somente a variável local para installedBibleCatalog e suas duas referências; manter assertions, fixtures e código de produto intactos. FlaUI skipped. Último verde #4081 7/7, instalador 16803386876. Novo CI obrigatório; nenhum novo teste físico/acústico comprovado.
Operador reforçou aceleração: priorizar P0/6/9; frentes independentes (sincronismo, Bíblia, Estúdio IA), revisão de colisões de integração, Ajuda/Controle Remoto para alterações de produto e registro de todo terminal. Mudança exclusiva no teste não requer alteração de UI/controle remoto. Sem reduzir gates, gastos, agendamento ou alterações main/Equipe/Android. 5/9 permanece: três pares vocais/instrumentais PT-BR autorizados, letras autorizadas, dupla anotação independente, adjudicação, holdout e avaliação real ainda necessários. Não simular agentes. Reaproveitar kit de intake e documentação existentes; não repetir compilações sem correção.

## 14/12/2026 — #4081 aprovada e protocolo Ajuda/Controle Remoto obrigatório
#4081 terminal SUCCESS 7/7, SHA 5a840028f6b0f96c75fc2b0f50c061b6aa131667, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49378145818; instalador 16803386876, x64 16802229448, portable 16802324256, checkpoint 16801669489. #4080 falhou no contrato literal da Ajuda; corrigido sem relaxar teste. Teste físico/acústico não realizado, 5/9 permanece. Nova ordem do operador: toda função/alteração/correção em qualquer aba/frente exige Ajuda contextual, geral e pesquisável atualizada; revisão e implementação dos comandos/estados necessários do Controle Remoto, mesma lógica/motor desktop; documentar pré-requisitos, erros, proteção, atalhos, recuperação, offline, restrições e limites. Operações sensíveis permanecem locais quando não há contrato remoto seguro; justificar nas duas ajudas. Gate obrigatório: help_coverage, csharp_lint, Playwright e testes pertinentes, sem promover se regressão. Protocolo versionado docs/PROTOCOLO_AJUDA_CONTROLE_REMOTO.md. Lote candidato: Bíblia autorizada com store assinado, catálogo/importação, ARC prioritária quando autorizada, leitura exata e créditos; controle remoto mostra edição selecionada e saída própria real separadamente, seleção explícita sem projetar, não oferece falso retorno Holyrics; Estúdio IA reconcilia envios por identidade única sem reenviar, remoto mostra apenas contagens; sincronismo diário verificado e compare-and-swap do arquivo permanente, sem aplicar automaticamente. Candidatos 4976969ed55a2f161fb81378b3bc62e5fd86a45a, 0a665619ef67aea7dcf2f899353264e0116f0186, 80fa278b5b9190ff2531134845c8c051a24dd8b2. Integração mescla somente sobreposições Ajuda e TimelineTests, preserva #4081. Novo CI obrigatório; nenhuma tradução moderna/licença real, aplicação transacional biblioteca+arquivo, inferência ou teste de culto confirmados. Sem main/Equipe/Android, despesas, agendamento ou agentes inexistentes.

## 14/12/2026 — #4080 FAILURE, causa localizada e correção focalizada
Produto 71bf583f43e7fefb3cc75bd9d4ce114fcea125a1, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49377492078. Sync Windows e Ubuntu SUCCESS; Playwright SUCCESS; checkpoint de triagem SUCCESS. Cloud-worker-tests falhou em C# static checks: "Ajuda: documentar projeção imediata com um clique"; job 151966765522. Causa: texto da Ajuda deixou de conter literalmente "Um único clique" e "Não é necessário duplo clique". Não afrouxar teste: restaurar explicação sem alterar UI ou outras funções. Build e FlaUI skipped; #4079 permanece última 7/7, installer 16801282210. Novo CI necessário. Candidato independente de instalação de edição bíblica 384710304539c793b078e44b835164bf50ca9d7b publicado em candidate/bible-authorized-store-4080, não promover antes do reparo e CI verde. Sem licença real, sem teste físico, 5/9 preservado.

## 14/12/2026 — #4079 aprovada e aceleração em três frentes
#4079 terminal SUCCESS 7/7, produto ca6b02a7fe69baca5e20efaf8ab3d6cf30aaa91f, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49373960791. Artefatos: installer 16801282210, x64 16801951077, portable 16800133769, checkpoint 16800998038. Teste físico/acústico ainda pendente. Operador ordena continuar sem novas confirmações ordinárias, até os limites reais de cada sessão; registrar todos resultados terminais, aproveitar CI para tarefas independentes, manter um único escritor Principal. Não afirmar execução contínua após a sessão nem agentes inexistentes; sem custos ou novos agendamentos. #4079 não eleva 5/9.
- Estúdio IA candidato ced0842a7fea50abf31dba8aa4866328f99f11b0: reserva persistente antes de chamar ComfyUI, ID vinculado, envios incertos protegidos, retenção de tarefas ativas e logs/artefatos. Testes OfflineTests; sem execução real do motor.
- Bíblia candidato 9675075d53442ba1d7c845b78672db9b52a21d21: layout lateral e miniatura VisualBrush da saída própria, velocidade local sem atraso fixo, seleção não contígua/ausente bloqueada e limpeza local não fecha janela musical. Ajuda atualizada. Compatibilidade Holyrics preservada; não é espelho externo. Traduções modernas/licenças e importador ainda pendentes, teste físico de layout/latência necessário.
- Sincronismo candidato 759b3707c3fbc323c7d8b109324be2c2e31a299d: diário imutável v2, ficha original completa e evidência para revisão/rollback, identidade exata de vídeo/áudio e duração real; nenhum tempo aplicado automaticamente. Regressões sintéticas.
Revisão de escopo: somente colisão na Ajuda, dois blocos mesclados. Não alterar main, Equipe, Android, player musical ou workflow. Novo CI requerido. Próximos lotes: pacote bíblico instalado com aprovação verificada e integração; sincronismo transação revisada e corpus real; Estúdio IA recuperação de estado incerto e arquivos. Nenhuma licença, benchmark, uso em culto ou geração real confirmada.

Integração candidata bf2cd6f1206c4fdd1f363fc16e12555de74a327d, ramo candidate/parallel-integration-4079. CI novo pendente. Próxima ação: verificar execução terminal, registrar 7 jobs/artefatos se aprovados ou corrigir erro real antes de promover. 

## 14/12/2026 — #4078 terminal verde e integração paralela
#4078 SUCCESS 7/7, produto 014e88bc54db3184eec3ead8f31e25cc2c5c78c3, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49372379076; artefatos Lyravoxen-Principal-Windows-x64-portable 16800277198, Lyravoxen-Principal-Installer-Windows-x64 16800077283, Lyravoxen-Principal-CI-Checkpoint 16800073499, Lyravoxen-Principal-Windows-x64 16799203871. Teste físico/acústico não realizado. Integrar candidato 880ac729da72b4c8219f308cb424726233c1b843 com três históricos preservados, regressões de Bíblia/Estúdio IA/sincronismo verificadas por presença estática no harness mesclado; CI do novo SHA pendente. 5/9 mantido. Protocolo de aceleração em docs/ACELERACAO_FRENTES_PARALELAS_2026-12-14.md. Sem agentes externos ativos, sem mudanças main/Equipe/Android.

## 14/12/2026 — ordem permanente: aceleração em frentes paralelas
Operador determina que Bíblia, sincronismo e Estúdio IA são frentes distintas: bloqueio externo de uma não paralisa as demais. Desenvolver em branches candidatas isoladas, cada frente com arquivos, critério, regressão e evidência próprios; integrar lotes coerentes numa única escrita Principal após revisão/CI anterior terminal. Não modificar main, Equipe ou Android. Usar Codex/agentes se executor real autorizado estiver disponível; nesta sessão nenhum executor de subagentes foi encontrado, somente GitHub MCP e Actions, não simular execução. Não iniciar novas automações, gastos ou builds concorrentes. 5/9 acústico permanece até evidência real.
Base #4078 014e88bc54db3184eec3ead8f31e25cc2c5c78c3, run 49372379076: na última observação, Cloud Worker, Sync Windows/Ubuntu, Playwright e build SUCCESS; FlaUI em progresso. Última terminal verde #4077. Candidatos publicados, ainda não compilados/integrados na Principal: Estúdio IA 3163753715167c15ec0f4a154ecc997832710c0c (prefixo de stream fragmentado sem perda de bytes/hash, regressão OfflineTests); Sincronismo b1830d686a3873067025482bdffcf9a55c2db3ce (coalescência da última revisão em voo e eliminação de reaproveitamento de tarefa terminal, testes); Bíblia 455d61bf5a4d5c7c456e0a588561a504b5ca70e9 (leitura por números explícitos e intervalo completo, regressões). Branches candidate/studio-attachment-stream-4078, candidate/sync-audit-revision-4078, candidate/bible-native-chapter-4078. Próximo: confirmar CI #4078, revisar candidato integrado e compilar uma vez, depois teste físico. Próximas entregas por frente: sincronismo persistência transacional e corpus autorizado; Estúdio IA preservar jobs ativos/persistência pré-submissão e runtime real; Bíblia importador autorizado, miniatura e saída nativa. Licenças de traduções modernas ainda indisponíveis; não bloquear engenharia das outras frentes. Não declarar teste real nem disponibilidade plena. Ajuda/remoto/layout permanecem protegidos; candidatos não mudam interação visível.

Candidato integrado 8a3862e4596670de50f610a3eb093e298bb78582; ramo candidate/parallel-integration-4078. A revisão de escopo encontrou apenas sobreposição no Program.cs do TimelineTests, mesclada preservando ambos os blocos. Não publicar antes de confirmar CI terminal, conferir HEAD e realizar gate de integração.

## 14/12/2026 — ordem vigente: Bíblia independente, ARC prioritária e fidelidade editorial (#169)
Operador aprovou as dez propostas: monitor universal, barras laterais adequadas a cada aba, navegação ampliada, inteligência preventiva, autodiagnóstico, modo culto seguro, recuperação de sessão, desempenho adaptativo, manutenção permanente e modernização visual após estabilidade. Recuperar espaço acima/abaixo e não uniformizar botões à força. Independência autorizada SOMENTE na Bíblia; preservar música, playback, IA, main, Equipe e Android.
**Catálogo nativo desejado:** ARC 2009 (padrão quando autorizada e verificada), ACF 2011, ARA 1993, ARA com Strong, NVI, NVT, KJA e BKJ/KJF 1611 em português; NAA complementar proposta, não substituir a ARA. Identificar revisão exata de cada edição. Retirar versões históricas, Bíblia Livre, Bíblia Portuguesa Mundial e outras abertas não solicitadas do futuro catálogo nativo; não apagar cache nem inutilizar a operação existente antes da migração validada. Nunca confundir a ARC histórica com a edição SBB 2009. Strong: indexação e léxico em painel de estudo; não inserir números no telão por padrão nem inventar associação entre palavras e originais.
**Gate de fidelidade:** fonte autorizada da edição, licença de armazenamento/projeção/distribuição conforme uso, manifesto de origem, hash esperado obtido de fonte independente, UTF-8 estrito, identidade de livro/capítulo/versículo explícita, preservar texto, pontuação e numeração; validar ausência de substituição, lacunas e casos de versificação; comparar amostras com edição oficial e executar teste físico. Não usar IA para reescrever Escrituras, baixar cópias sem licença, contornar DRM ou falsificar certificados. Buscar autorização institucional gratuita, sem despesas ou aceite contratual em nome do operador não autorizado. Não confundir cadastro, API, cache ou hash com licença ou fidelidade comprovada.
**Projeção:** janela nativa externa em modo Estender, reutilizar frame sem atraso fixo de 110ms para capítulos carregados, miniatura 16:9 real da saída nativa e controles laterais compactos; teste p95 clique→frame alvo <100 ms (não garantia), foco/DPI/1366×768/1920×1080, limpeza sem afetar música, troca Bíblia/música, controle remoto e Ajuda. Holyrics musical intacto; opção bíblica antiga apenas durante migração. Independência total requer corpus autorizado offline e teste real.
Base #4077 terminal SUCCESS, SHA 7ed2d60576bcaf4f10922a95309ea89e14873e32, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49368037785. Não alterar contador acústico 5/9. Não disparar builds redundantes, não simular agentes; preservar escopo e checkpoints.

## 14/12/2026 — #4076 aprovada; aceleração e auditoria antecipada
#4076 SUCCESS 7/7, produto ec4daf9efe8a523114aee8a3ebb51577a827996e, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49364989785. Artefatos disponíveis: installer 16797216749, x64 16797711067, portable 16797261330, checkpoint 16798621703. Todos os jobs terminais verdes; HEAD conferido. Teste físico/acústico ainda não realizado, 5/9 mantido.
Lote seguinte: auditoria antecipada não anuncia Ready quando só dispõe de duração armazenada; usa NeedsReview informativo sem tocar cues ou critérios de projeção. Cache de auditoria limitado a 200 entradas recentes com substituição das menos recentes em vez de recusar toda faixa nova; revisão alterada é elegível e erro não bloqueia nova tentativa. Ajuda e regressões escritas; CI do novo SHA pendente. Ainda não é aplicação transacional de reparo aprovado: investigar persistência/rollback, coalescência de revisões em voo e evidência acústica real. Próxima ação: conferir CI terminal e regressões; desbloquear corpus real autorizado e duas anotações independentes, não criar builds periféricas. Protocolo de aceleração/proatividade ampliado no AGENTS e referência universal. Sem executor externo de agentes observado, sem custos/agendamento, sem main/Equipe/Android.

## 14/12/2026 — #4075 aprovada; proteção do arquivo e nuvem
#4075 SUCCESS 7/7, produto ef7b27c15ad0ca86c4739b57fc3561755cb019b4, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49363583345. Installer 16797775148, x64 16797685623, portable 16798135241, checkpoint 16797695282; validade 14/03/2027 18:43 UTC. Compilação, timeline, remoto e FlaUI aprovados. Sem teste acústico/físico.
Próximo lote integra 3fc29a044b85739a4dc44188a28e53a871dd9ac4: arquivo permanente usa identidade Ordinal, reindexação conservadora de legado, não sobrescreve arquivo corrompido, só publica memória após persistência; conflitos de revisão na nuvem são preservados localmente antes de avançar cursor, bloqueando revisão provisória contra ficha com trechos válidos e divergência de identidade/hold. Não altera opt-in da nuvem. Testes de regressão escritos; CI pendente. Próximo passo: conferir CI e integrar aprovação/persistência seletiva com rollback e evidência acústica qualificada. Não promover candidatos sem evidência. Escopo Principal; main/Equipe/Android intactos.

## 14/12/2026 — #4074 aprovada, próxima integração: revisão antecipada e proteção por frase
#4074 SUCCESS 7/7, produto 42a684322faeb645021c2c5d4d3a9250f3f7b2f2, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49361937289. Logs job 151912148816: 7 regressões seletivas OK e 9 testes de suspensão OK. Installer 16795168438, x64 16795473783, portable 16794709363, checkpoint 16795903820; validade 14/03/2027 18:35 UTC. Teste físico/acústico não realizado.
Lote seguinte encadeia 239ea15 (auditoria preliminar de fichas em Pedidos/Próxima usando fila existente, chave de dedup por conteúdo/modo, sem chamada externa; duração real ainda deve ser confirmada) + 2eb9aacf4c618b6a55948cdb144d77056b4d4541 (cópia de candidata de outra gravação marca NeedsReview e remove falsa origem manual, preserva trust por frase no mesmo ID; projeção automática mantém segmentos elegíveis e não inclui vizinhos provisórios, bloqueia palavra Holyrics nos trechos pendentes; revisão manual continua disponível). Ajustes de integração: proposta local deduplicada por hashes de ficha e referência, duração offline real, status da próxima não anuncia prontidão para candidatos. Testes escritos e CI pendente. A proteção não diagnostica todos os legados incorretos que não têm flag; referência acústica qualificada ainda necessária. Não aplicar propostas automaticamente sem evidência qualificada e persistência/rollback; não modificar main/Equipe/Android. Próxima tarefa: consultar novo CI; integrar aplicação transacional de reparos aprovados, proteger histórico/cópias e sincronização de nuvem, buscar corpus real autorizado, testar áudio real. Protocolo de continuidade autônoma e correção seletiva gravado nos documentos e AGENTS. Sem executor real de subagentes disponível; usar ferramentas e CI reais.

## 14/12/2026 — ordem permanente: continuidade autônoma e correção seletiva
Operador autoriza avançar sem pedir confirmação para etapas ordinárias de engenharia, testes, builds, correções e registros dentro do escopo Principal. Não interromper por mera fila/CI: usar o intervalo para tarefas independentes, testar, corrigir e retomar após resultado terminal; não disparar builds redundantes nem retroceder sem causa. Somente decisões de extrema relevância, destrutivas, gastos, dados privados ou mudança de escopo protegido exigem ordem expressa. Usar agentes reais quando disponíveis, sem simular. A sessão não é execução infinita; continuidade versionada obrigatória, sem promessa de trabalho fora dela.
Sincronismo existente NÃO é presumido correto por estar salvo. Correto e validado: preservar sem nova busca desnecessária; antigo sem prova: conferir gravação/composição/revisão; divergências comprovadas: reparar somente as partes erradas, preservar integralmente texto, tempos, metadados e ocorrências corretas; erro generalizado: nova versão separada; letra de outra composição: não projetar, procurar identidade correta; incerteza: abster e buscar evidência independente. Não confundir antecipação de 1s da projeção com timestamps da música. Usar motor único, Pedidos → Próxima → Ao Vivo excepcionalmente. Não apagar fichas nem sobrescrever trecho bom; persistir versão, evidência, revisão e rollback. Sem áudio autorizado, não afirmar prova acústica nem promoção automática.

## 14/12/2026 — #4073 aprovada, integração de proteção indireta e auditoria seletiva
#4073 SUCCESS 7/7; produto f3af9b9d9bc71fdc4fe7d3053ba52dc7f9bda223; run https://github.com/jabesguitar/Lyravoxen/actions/runs/49359523326; instalador 16796025612, x64 16795331559, portable 16795191713, checkpoint 16794462632; validade 14/03/2027 18:23 UTC. Integração do candidato 03a6e5b5dce84ca1a512069c0ca1de7910659a8f, sem reescrever histórico nem alterar main/Equipe/Android. Novo lote: SavedTimelineSelectiveRepair compara sequência integral de tokens/ocorrências aos WordCue de perfil Validated exato e preserva frases dentro de 0,35s; divergências >=0,75s geram proposta não aplicada, intervalo intermediário incerto. Limiares diagnósticos conservadores, não calibrados; sequência divergente/incompleta, dados inválidos ou cruzamento de tempos preservados impedem proposta. Ao Vivo consulta perfil quando duração conhecida mesmo com cues; offline audita antes de enriquecer projeção por palavra. Candidato local privado com hash original, perfil, revisão e mudanças, sem alterar a biblioteca, sem enviar dados. Ajuda e regressões sintéticas adicionadas. Próxima etapa: execução CI, triagem, revisão de persistência/rollback e aplicar seletivamente apenas com evidência qualificada, integrar preparação antecipada e remoto; nenhum caso real avaliado ainda. Não atribuir novo marco 6/9. Sem executor de subagentes nesta sessão; revisão e testes via ferramentas reais.

## 14/12/2026 — checkpoint de retomada #4073 e proteção de gravações indiretas
Build mais recente #4073, produto f3af9b9d9bc71fdc4fe7d3053ba52dc7f9bda223, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49359523326. Consulta atual: testes sync Ubuntu/Windows, Cloud Worker (incluindo C# static checks corrigido) e Playwright SUCCESS; job build 151903378016 IN_PROGRESS (Build native adblock engine); FlaUI/checkpoint ainda não observados. Última build completamente aprovada #4071 (68bdc68..., run 49356685607, 7/7); #4072 falhou no verificador estático e foi corrigida em #4073. Não anunciar aprovação ou distribuir #4073 antes de status terminal e artefatos. 
Candidato seguinte 03a6e5b5dce84ca1a512069c0ca1de7910659a8f (base f3af9b9d9bc71fdc4fe7d3053ba52dc7f9bda223) criado no GitHub, NÃO publicado na branch Principal nem compilado. Fecha gravações indiretas em Pedidos (texto, candidata e conclusão manual) e Próxima, inclusive após diálogos que podem processar eventos: para gravações com histórico de suspensão, alterações devem passar pelo Cadastro e revisão explícita, mesmo após liberar conteúdo específico. Rejeita candidata de origem com histórico de suspensão, verifica identidade e instância da prévia antes de salvar. Teste estático novo verifica todos os caminhos. Delta de 3 arquivos preservado em docs/PATCH_CANDIDATO_GRAVACOES_INDIRETAS_4073.md. Após #4073 terminal, confirmar HEAD atual; integrar candidato por merge/reaplicação do delta sem perder os checkpoints e só então disparar build seguinte; se #4073 falhar, corrigir sua causa primeiro. Atualizar preflight V2 com resultado terminal antes de publicar código. 
Risco seguinte encontrado por revisão, ainda não corrigido: timeline de outra gravação confirmada como candidata pode ser gravada com cues que aparentam aprovados; e cues salvos NeedsReview não manuais podem passar pelo carregamento automático. Auditar gates de identidade, flags e prontidão no Ao Vivo, offline, Pedidos, Próxima e remoto; não bloquear gravações manuais conferidas nem apagar fichas. Separar cópia de texto/candidata de autorização de projeção. Prova acústica PT-BR permanece pendente por ausência de áudio autorizado no ambiente; NoAVX validado no CI, não no computador físico. Sem alteração main/Equipe/Android, sem despesas ou mudanças de workflow. Protocolo universal em docs/JABESGUITAR_ENGINEERING_PROTOCOL.md.

## 14/12/2026 — triagem #4072 e correção do verificador
#4072 FAILURE, produto 3ace141ab7b01222d8639b22a5aa4a5992f263a5, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49358914667. Playwright, sync engine Ubuntu/Windows e checkpoint aprovados; cloud-worker-tests falhou em C# static checks (job 151900261916), build e FlaUI pulados. Log: "Letra suspensa: remoto não deve anunciar prontidão". Causa confirmada: allsrc é agregado com literais removidos por strip, portanto a busca de recording_lyrics_suspended sempre falharia. Fonte real contém needs_review/CanProject=false. Corrigido teste para ler MainWindow.Remote.cs bruto e exigir snapshot de bloqueio completo + condição CurrentRecordingLyricsHeld. Nenhuma alteração de comportamento nem relaxamento do gate; CI de novo SHA necessário. #4071 continua último instalador aprovado. Não declarar recuperação P0 validada antes da nova compilação e do teste físico. Pesquisa de corpus: fontes públicas consultadas, DNS binário local indisponível; sem novos áudios autorizados. Próxima ação: conferir novo run, logs e artefatos.

## 14/12/2026 — #4071 aprovada e recuperação seletiva de letra contaminada
Build #4071 SUCCESS, 7/7, produto 68bdc68ebea5d5bb0ac81aed1dbd248128df287b, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49356685607. Instalador 16793680678, portable 16793470772, x64 16793715580, checkpoint 16792278880; artefatos até 14/03/2027 18:09 UTC. Inclui testes de atualização consentida e NoAVX nativo pt na distribuição Windows; CPU física ainda não testada. Lote novo: suspensão por ID exato no menu circular, snapshot local original, áudio preservado, bloqueio local/Holyrics/perfis, online/offline, Pedidos/Próxima/remoto, cache antigo inelegível mesmo após liberação, liberação por hash de texto/cues conferidos (cópia antiga com mesmo ID continua bloqueada), erro de arquivo de decisão não libera silenciosamente. Próxima confirmação preserva metadados e verifica SaveLibrary. Testes escritos e contratos atualizados; CI ainda pendente. O mecanismo depende de marcação explícita de ficha errada: não confirma automaticamente composição nem corrige o caso físico sem seu ID/áudio. Procedimento físico e limitações em docs/RECUPERACAO_LETRA_SUSPENSA_2026-12-14.md. Próxima ação: consultar novo CI, corrigir causa específica de falhas, testar faixa real e continuidade offline/remoto, depois ativação transacional de upgrades e prova acústica. Sem mudanças main/Equipe/Android, workflow, despesa ou dados privados. Protocolo universal permanece em docs/JABESGUITAR_ENGINEERING_PROTOCOL.md.

## 14/12/2026 — checkpoint CI #4071
Produto Principal: 68bdc68ebea5d5bb0ac81aed1dbd248128df287b; run #4071 https://github.com/jabesguitar/Lyravoxen/actions/runs/49356685607; estado consultado: in_progress. Inclui protocolo universal, monitor de atualização consentida e prova NoAVX. Comparação de escopo: 18 arquivos; histórico de ambos os candidatos preservado. Última build integralmente aprovada #4070 (e9fbe6f, run 49353775788); artefatos válidos até 14/03/2027. Não distribuir #4071 antes dos resultados terminais e conferir artefatos. Próxima ação: consultar #4071, corrigir falhas específicas, validar atualização/revisão e NoAVX no Windows; ativação transacional/rollback, inventário externo completo, identidade contaminada e prova acústica continuam pendentes. Protocolo geral registrado em docs/JABESGUITAR_ENGINEERING_PROTOCOL.md; repositório central de conta não acessível/criável pelo conector atual. Não declarar memória interna gravada.
 
## 14/12/2026 — lote integrado: atualização consentida + runtime NoAVX
Build anterior #4070 SUCCESS 7/7, SHA e9fbe6fc046ef869ec08590f3dfedcd223e131b6, run 49353775788. Artefatos: portable 16791283356, instalador 16792605586, x64 16791753098, checkpoint 16791248886; expiram 14/03/2027. Novo lote combina candidato de atualizações d1a6eada580bee424b90c0c1306e1d52abdb2db1 e NoAVX 5ae1acb706ca8a1594b1e5c7699e41949b9d6b4d preservando protocolo universal e memórias. Catálogo automático de metadados com intervalo, modo Offline/reprodução protegidos, inventário de oito dependências diretas no manifesto publicado, decisões por revisão/digest, aceitação para preparação e adiamento, staging SHA-256 sem ativação. Ajuda e atalho no menu IA existentes. Testes Timeline e FlaUI reforçados, NoAVX prova API nativa de idiomas sem modelo. Não afirmar instalação/rollback de terceiros, cobertura de todo inventário externo, confirmação física ou alinhamento acústico; ainda pendentes. P0 ficha contaminada exige correção seletiva sem perda de dados. Próxima ação: verificar run novo e logs, corrigir falhas concretas; avaliar ativação segura por motor, manifesto assinado, health check, rollback e reprodução real. Sem workflows novos, mudanças em main/Equipe/Android, despesas ou agentes fictícios. Protocolo universal: docs/JABESGUITAR_ENGINEERING_PROTOCOL.md, origem central futura jabesguitar/jabesguitar ainda indisponível.
 
## 14/12/2026 — protocolo universal Jabesguitar e atualização consentida
Operador determina ação concreta, protocolo anti-erro e proatividade reutilizáveis em todos os projetos; consulta automática de atualizações ao conectar à internet, decisão aceitar/adiar, sem desatualização silenciosa. Referência portátil: docs/JABESGUITAR_ENGINEERING_PROTOCOL.md. Destino central pretendido jabesguitar/jabesguitar ainda não existe no acesso atual; conector não oferece criação de repositório. Não confundir cópia neste projeto com política de conta ou memória interna gravada. Build #4070 (49353775788, produto e9fbe6fc046ef869ec08590f3dfedcd223e131b6): 7/7 jobs concluídos com sucesso, incluindo FlaUI e Playwright; teste físico e acústico ainda não realizado. Candidato NoAVX 5ae1acb706ca8a1594b1e5c7699e41949b9d6b4d ainda isolado. Catálogo atual possui pesquisa manual de 14 fontes GitHub e 5 modelos HF, staging SHA-256 sem ativação. Ampliar com descoberta automática leve, persistência, revisão de versão e consentimento, preservando motor ativo e modo offline. Sem instalar ou atualizar motores sem teste/compatibilidade/rollback. Não usar contagem 9/9 como substituto de entrega real.

## 14/12/2026 — execução efetiva, build #4070 e próximo candidato NoAVX

Operador pediu retomada proativa e execução de ferramentas úteis, preservando tudo no GitHub. Commit integrado e9fbe6fc046ef869ec08590f3dfedcd223e131b6 reuniu as linhas f874720 (5 commits de documentação) e 43b61c1 (6 commits de recuperação) e reforçou FlaUI/Playwright. Push confirmado no Principal; run #4070 https://github.com/jabesguitar/Lyravoxen/actions/runs/49353775788. Estado observado neste checkpoint:
- Remote Control and public form (Playwright): completed / success
- Sync engine tests (windows-latest): completed / success
- cloud-worker-tests: completed / success
- Sync engine tests (ubuntu-24.04): completed / success
- build: in_progress / Build

Candidato isolado 5ae1acb706ca8a1594b1e5c7699e41949b9d6b4d (4 arquivos) preparado para testar as DLLs NoAVX reais da distribuição e o idioma pt por GetSupportedLanguages, capturar o carregador via LogProvider.AddLogger e inventariar GGML. Fonte exata 1.8.1: https://github.com/sandrohanea/whisper.net/tree/1.8.1 ; documentação do candidato docs/WHISPER_NOAVX_PROVA_RUNTIME_2026-12-14.md. Não foi integrado/executado: primeiro verificar resultado terminal da #4070, reaproveitar testes aprovados, corrigir falhas específicas se houver e integrar candidato sem sobrescrever este checkpoint (comparar mudanças e manter ambos os históricos). Não iniciar builds concorrentes. CI Windows com CPU moderna não certifica CPU antiga nem alinhamento real.

P0 confirmado por inspeção: LoadVideoAsync consulta biblioteca/arquivo por VideoId e pode copiar Cues previamente contaminados antes da resolução independente da identidade. Mesma identidade do vídeo não demonstra a origem correta da letra. Próxima ação funcional: solução não destrutiva e seletiva, identificar ficha/revisão afetada, impedir reaplicação por biblioteca/cache/arquivo quando há evidência de conflito, manter cadastros manuais aprovados, testar homônimos, covers e offline. Não criar regra genérica baseada apenas no título/canal nem apagar dados. Não afirmar 6/9 sem teste acústico autorizado. Mantidos layout e funções protegidas, remoto, Ajuda, branch Principal exclusiva, sem agendamento novo, despesa ou agentes fictícios.

## 14/12/2026 — retomada ativa e integração de recuperação (#168)

Operador determinou avançar de forma proativa e manter continuidade no GitHub, sem começar do zero. Retomada de uma compilação integrada pelo pedido de execução, sem novos agendamentos, sem alterar workflows, main, Equipe ou Android/APK/DeX. #4069 7/7 e quatro artefatos conferidos; HEAD documental f874720b9f55c0e13341cbbda621fe01c876b03a, candidato 43b61c159006989f3ef5d003d2657ca1f0a88d60. Seis commits de código/16 arquivos e cinco documentais/seis arquivos sem interseção. Integração preserva ambos os históricos; teste FlaUI usa TextBlocks acessíveis, verifica geometria do botão IA e saída; Playwright verifica que preparação disponível não libera projeção. Sem .NET ou DNS Git local; CI pendente, nenhuma aprovação física nova. 5/9 permanece; não promover 6/9 sem prova acústica. P0 cadastro contaminado para mesmo VideoId e runtime Whisper sem AVX2/FMA continuam pendentes; preservar biblioteca. Próxima ação: consultar CI do novo SHA, corrigir causas específicas de falhas e validar uma faixa real. Fotos privadas não publicadas; diagnósticos preservados. Sem agentes ou execução assíncrona fictícios.

## 14/12/2026 — checkpoint de correções compactas, Ajuda e remoto (#168)

Candidato completo encadeado `43b61c159006989f3ef5d003d2657ca1f0a88d60`, contém b973767 e anteriores (não reaplicar em duplicidade). 1d746c2911fd6442393f8604d374a19133f2a1a3 concentra os três controles IA em botão circular de 38 DIP, sem barra/texto horizontal, menu preserva acesso Assistente IA, sincronismo manual e configuração/teste Gemini, anel dentro do botão anima somente durante processamento (não fila/terminal). Ajuda contextual de Próxima música corrigida por identidade da aba, busca de assunto dentro das seções expansíveis, passos/estados, explicações de Pedidos, remoto e proteção de letra. 43b61c159006989f3ef5d003d2657ca1f0a88d60 acrescenta ao JSON remoto um resumo informativo separado do estado de validação, para Ao Vivo e Próxima música, diretamente da mesma fila; página móvel mostra ambos e Ajuda móvel atualizada. Campo opcional mantém contrato legado; não altera CanProject, não libera candidatos, não inicia motor separado. Testes de cobertura Ajuda e contrato remoto escritos, ainda não executados. 1 botão e 1 spinner conferidos por contagem estática, não prova WPF. Candidato não integrado nem compilado. Verificar teclado, foco, menu, geometria, estados ativos/inativos, ajuda de todas as abas, fluxo remoto e PIN antes de aceitar. Preservar ícones e funções restantes nesta etapa; redesign global posterior. Ainda faltam P0 cadastro errado para mesmo ID, runtime Whisper e prova acústica real. Base #4069 permanece; 5/9, teste físico reprovado. Nenhuma automação, nenhum executor de subagentes disponível, nenhuma despesa; pausa de novas builds respeitada. Ao retomar, comparar HEAD e candidato, revisão e preflight V2 antes de integração autorizada; não começar do zero. Todos os arquivos de produto alterados permanecem no candidato isolado, não na versão instalada.

## 14/12/2026 — ordem permanente: interface compacta, remoto e Ajuda viva (#168)

Ordem expressa do operador: preservar os controles e funcionalidades aprovados, eliminar redundância VISUAL dos controles Gemini/chave/teste e sincronizar playback (não remover capacidades necessárias), esconder detalhes de provedor em configuração/diagnóstico, reutilizar a ação compacta de IA existente quando possível. Indicador circular do tamanho do botão redondo original, animação apenas enquanto a IA estiver realmente trabalhando, sem barra horizontal longa, sem deslocar outros controles. Ícones discretos, coerentes e legíveis, sem emojis decorativos excessivos; recuperar o espaço útil antigo e manter layout Principal lateral esquerdo. Modernização visual completa é etapa posterior, não autorização para redesenhar agora.

Controle remoto é parte integrante e protegida do produto: manter fluxo de pedidos, preparação, reprodução, projeção e controle já aprovado; qualquer alteração permanente deve ter paridade funcional onde aplicável, status fiel ao motor único, sem duplicar motores, sem permitir que candidato não validado projete. Ajuda integrada deve acompanhar TODA alteração permanente: instruções curtas por tarefa, passos claros, exemplos, seções expansíveis, explicação dos estados/erros e como recuperar; evitar texto longo repetitivo, incluir controle remoto e as três entradas (Pedidos → Próxima música → Ao Vivo). Testar ajuda e remoto junto com o produto, preservar acesso atual.

Proatividade autorizada para pesquisar e utilizar ferramentas públicas legítimas gratuitas e tecnologias úteis, sem custos extras, sem agendamento sem pedido expresso, sem alegar agentes inexistentes. Solicitar cadastro gratuito apenas se indispensável e explicar finalidade. Não insistir em tecnologias sem evidência de benefício. Continuidade obrigatória: manter checkpoint com base verde #4069 (6d62c8b), teste físico reprovado, 5/9, candidato encadeado b9737676664e5aaa36d109ff01b8712a3ae1fd4e, candidato corpus efc376e isolado, próximos passos P0 identidade/cadastro contaminado, runtime, interface/remote/help, prova acústica real. Não iniciar do zero nem confundir verificações estáticas com teste funcional. Pausa anterior de novas builds mantida até decisão explícita; não modificar workflows/Equipe. 

## 14/12/2026 — proatividade aplicada à recuperação do produto (#168)

Usuário determinou recuperar layout e funções anteriores, modernização futura separada mantendo espaço útil, iniciativa técnica sem exigir que ele invente soluções. Registro de recuperação: docs/RECUPERACAO_PRODUTO_E_PROVA_ACUSTICA_2026-12-14.md. Causa concreta Pedidos: fingerprints ignoravam status de IA/letra, impedindo refresh visível. Candidato encadeado b9737676664e5aaa36d109ff01b8712a3ae1fd4e inclui layout 28cef85, identidade/ACK ee5ab3a, status por pedido/Próxima a87e09f e proteção contra iniciar consultas no fingerprint. Revisão estática 11/11 predicados, não compilado/testado no Windows, não integrado. DTW/transposição/chroma já existentes: comparar com Librosa/Sync Toolbox (MIT código) em vez de duplicar motor. Ambiente sem dotnet, sem áudio autorizado, DNS download indisponível; sem nova compra, sem cadastro obrigatório, sem agentes fictícios. Pausa de builds e automação mantida, marco 5/9, teste físico reprovado. Próximos: corrigir cadastro contaminado e runtime, prova de uma música real, recuperação coesa e teste físico. Não modernizar/recriar layout antes de recuperar estabilidade. Preservar dados e checkpoints.

## 14/12/2026 — DIRETRIZ DO OPERADOR: fluxo real e recuperação sem reinício

Prevalece sobre prioridades de entrada anteriores: **Pedidos → Próxima música → Ao Vivo (entrada excepcional)**. Preparar imediatamente ao receber link permitido e identificável. Recomendação técnica separada: respeitar prazo da música já tocando sem deixar fila pesada bloquear palco; mesma fila/motor, não duplicar. Objetivo: letra correta com antecedência de 1 s em reprodução vocal/instrumental, versões/tom/arranjo quando validados. Não garantir todo link, toda gravação ou tempo de processamento sem medida. Preservar funções e área útil já aprovadas; prioridade P0 de identidade e regressões. Plano, fontes técnicas e checkpoint integral: docs/DIRETRIZ_OPERACIONAL_SYNC_2026-12-14.md. #4069 verde mas teste físico reprovado; 5/9. Candidatos ee5ab3a (inclui 28cef85) e efc376e isolados. Sem novas builds ou automações; próxima ação de engenharia: recuperar P0/P1 e provar uma execução musical real, sem reinício nem mais commits periféricos. Nenhuma mudança funcional nesta atualização.

## 14/12/2026 — REPROVAÇÃO de teste físico e regressões P0/P1 (#168)

Evidências privadas fornecidas pelo operador: capturas atuais versus antigas, diagnóstico e relatório local. Não publicar imagens, letras, credenciais, caminhos pessoais ou IDs de pedidos. Teste de produto reprovado; 5/9 não promove. Base #4069 verde (6d62c8b), relatório indica compilação 14/12/2026 16:25, correspondência exata com SHA instalado ainda não confirmada. Windows 10 x64, AVX sim/AVX2 e FMA não, dois monitores.

- P0: vídeo gospel Chuva de Verão e projeção de composição homônima diferente; relatório 34 cues carregados, uso de sincronização salva visível, Gemini HTTP 503, portanto não atribuir erroneamente à saída Gemini. Origem exata do cadastro incorreto ainda desconhecida. Código encontrado: TryLoadAutomaticLyricsAsync reutiliza cues locais por título e permite artista divergente em certos casos; consulta catálogo penaliza, mas não recusa artista incompatível. Candidato restringe busca, impede transferência direta entre VideoIds, mantém texto em rascunho, protege contra troca de sessão durante buscas. Cadastro já contaminado para o mesmo ID ainda precisa revisão/quarentena não destrutiva; preservar demais cadastros. Teste obrigatório: homônimo de artista distinto, versões/covers, troca de música e retorno à biblioteca; não projetar conteúdo incerto.
- P1 layout: WorkspaceTabs reserva Margin inferior 52 para todas as abas e SidebarBrandingBand ocupa largura total. Barra Ao Vivo é WrapPanel, controle Sair da projeção migra de linha quando indicador e textos aparecem. Candidato limita faixa ao menu esquerdo, conteúdo ocupa altura disponível, fixa saída à direita, compacta ações e troca barra horizontal por indicador circular de espaço reservado. Alterações propostas não validadas no WPF. Manter layout Principal à esquerda, não misturar branch Equipe à direita; fotos antigas usadas como referência de área útil. Exigir teste de geometria com todas as abas, 1366×768 e janela reduzida, indicador ativo/inativo e abertura/fechamento da projeção.
- P1 integração: Holyrics responde status ok e parser exige success. Candidato reconhece ok somente em confirmações de comandos; não presume dados de leitura, permissões ou apresentação existente. Logs também mostram histórico de falha de leitura DPAPI (0x01) e No presentation available; investigar separadamente, sem apagar token/configuração. 
- P1 preparação: Gemini retorna HTTP 503 e falha antecipada em Ao Vivo/Próxima/Pedidos; Whisper nativo falha ao carregar apesar de DLL noavx presente. CPU sem AVX2/FMA; causa exata do carregamento ainda não verificada. WhisperX local não preparado na captura. Não prometer fallback funcional sem execução, não insistir em chamadas 503.
- P1 UX: Próxima música e Pedidos têm chamadas de PrepareAiLyricsAsync/QueueGeminiPreparation no código, porém resultado/status não é visível/útil ao operador; tornar estado e ação clara por música, falha explícita e revisão sem promover cues incertos. Prioridade Ao Vivo > Próxima > Pedidos, usar mesma fila, não duplicar motor.
- Candidatos isolados: 28cef85b42bda91c8e77b4dd6dcbba8d41170b82 (layout) → ee5ab3ac1fbc26c248a90128f67c9d149a694b82 (identidade no fluxo manual e ACK Holyrics). Não integrados, sem compilação ou testes executados. Pausa de novas builds mantida conforme ordem anterior, não alterar workflow/branch Equipe. Próxima ação: revisão adversarial + testes de regressão específicos, resolver P0 de cadastro salvo contaminado e falha runtime, integrar lote coeso após autorização de nova build, repetir teste físico antes de gate 6/9. Candidato corpus efc376e permanece isolado, não priorizar enquanto P0 aberto.

## 14/12/2026 — prioridade de testes reais, pausa de novas compilações (#168)

Ordem do usuário: parar sequência de compilações e concentrar esforços na validação acústica real 6/9, seguida de 7/9. #4069 terminal SUCCESS 7/7, código verde 6d62c8b8c4a2ca8785b732c0b730cb83f3227d29, run 49333778573; quatro artefatos não expirados: checkpoint 16782166475, installer 16782070840, portable 16780136693, x64 16779562465. Nenhum novo push de produto nem disparo manual enquanto vigente a pausa; CI normal existente não foi alterada, inclusive cron preexistente. Candidato efc376e06ce34c2c2040d2872135e85f0c43ad59 permanece isolado e não testado. Kit de entrada privada entregue nesta conversa (31 arquivos, 18 CSVs vazios, templates intake schema 2 e manifesto Principal schema 2, guia e checklist de direitos). Não contém música, autorizações, anotações ou resultados reais; não publicar preenchimentos no GitHub. Usar conversor da #4069 para pares de eventos explicitamente anotados e preencher manifesto manualmente, sem depender do candidato pendente. Bloqueio: três pares autorizados PT-BR, letras, consentimento, dois anotadores independentes, adjudicação, partição e execução real. Primeiro par pode iniciar diagnóstico, mas não conclui 6/9. Após 6/9 calibrar treino/dev e medir holdout congelado. Sem automação, sem compra, sem agentes fictícios. Marco 5/9.

## 14/12/2026 — preparação privada do manifesto Principal (#168)

#4068 terminal verde; conversor de pares humanos integrado no código `6d62c8b8c4a2ca8785b732c0b730cb83f3227d29` e #4069 / run 49333778573 iniciado. Enquanto CI ativa, candidato isolado `efc376e06ce34c2c2040d2872135e85f0c43ad59` preparado: usa intake schema 2 validado, exige os três JSONs de pares explicitamente produzidos por humanos e seus hashes, confere papéis/identidade/áudio, converte dev→calibration e monta manifesto privado existente do Principal sem sobrescrever. Não substitui loader C#, autorização legal ou execução real. Teste de preparação e recusa de hash alterado escrito, ainda não executado; candidato não integrado. Revisar especialmente compatibilidade de paths e hash/identidade antes de publicar; só integrar após #4069 terminal verde e pré-voo V2, com lease. Sem agendamento, sem agente fictício. Marco 5/9, dependência real de corpus autorizado e anotado permanece.

## 14/12/2026 — conversor de pares acústicos humanos integrado (#168)

Candidato `ad306f4ed133b4c303cd57c6e7c1ad4de25b4589` integrado após #4068 verde e pré-voo `a74a2b1fe035c2ded403426a4c891a598960540b`. Modo pair-events do conversor existente, com tempos de ambas as faixas marcados explicitamente, IDs, ordem, cobertura, WAV/hash e proteção contra sobrescrita. Guia de anotação e regressão (nove entradas inválidas mais caso válido e não sobrescrita). Testes Python ainda aguardam CI do novo SHA. Não há corpus PT-BR autorizado/adjudicado recebido nem execução acústica real; 5/9. Próximo: reconciliar CI, executar intake com material real quando disponível, avaliar saída em modo diagnóstico. Não fabricar dados, não criar agendamento nem repetir builds verdes.

## 14/12/2026 — #4068 reconciliada e pré-voo da ponte de anotações (#168)

#4068 SUCCESS 7/7, `7a47837783d42dc470b1e92b6cbae7b4e81cbe90`, artefatos Lyravoxen-Principal-Windows-x64 16779880746; Lyravoxen-Principal-Windows-x64-portable 16779641031; Lyravoxen-Principal-Installer-Windows-x64 16779305248; Lyravoxen-Principal-CI-Checkpoint 16777847160 não expirados. Candidato `ad306f4ed133b4c303cd57c6e7c1ad4de25b4589` comparado com base de código e HEAD documental, sem conflito em três paths. Revisão estática do contrato C# (3–5000 pares, 2 por ocorrência, ordem mínima 1 ms), CLI Python e regressões concluída; testes ainda pendentes. Não é alinhamento real. Integrar com lease, sem agendamento, sem publicação concorrente. Prioridade 6/9: corpus real e execução.

## 14/12/2026 — ponte operacional de anotações para o 6/9 (#168)

Durante #4068, não repetir pesquisa/CI. A auditoria identificou que o CSV de palavras usado no batch vocal não representa os pares acústicos humanos requeridos pelo VocalInstrumentalGroundTruthLoader. Candidato isolado `ad306f4ed133b4c303cd57c6e7c1ad4de25b4589`, parent `7a47837783d42dc470b1e92b6cbae7b4e81cbe90`, preservado na [issue #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7705783555): acrescenta modo pair-events ao conversor existente, sem motor novo, com tempos de origem/destino fornecidos explicitamente, validação de WAV/hash, ordem global, identidades/ocorrências, tamanho e não sobrescrita; testes escritos ainda não executados. Guia atualizado no candidato. Próximo: confirmar CI #4068 terminal verde, revisar diff e pré-voo, integrar com lease, conferir CI do candidato. Sem agendamento, sem agentes externos disponíveis. Continua faltando corpus real de três pares PT-BR autorizados, anotações independentes/adjudicação e execução; nenhum marco artificial. Comunicação final não inicia novo turno; preservar checkpoint para retomar pelo link de build.

## 14/12/2026 — entrada de corpus real: autorização compartilhada (#168)

Integrado diff isolado `9c52ede2db9e615971b418f68b9fbaf688112bb3` sobre pré-voo `ad4fa67435daa2997354e138a639f527a392145a`, após CI #4067 terminal verde. C# valida documento de permissão compartilhado por vários pares ou papéis, sem permitir que evidência jurídica seja áudio/letra/anotação, recusa arquivo vazio, revalida cada vínculo SHA-256. Quatro regressões incluídas; revisão de escopo concluída, execução C# pendente de CI. Não é prova de direitos legais ou acústica real. Marco 5/9. Próximo: reconciliar CI e realizar o intake/execução do corpus real autorizado; evitar mais mudanças periféricas sem caso reproduzível. Sem agendamento ou agente fictício.

## 14/12/2026 — #4067 aprovada e pré-voo de documentos compartilhados (#168)

[CI #4067](https://github.com/jabesguitar/Lyravoxen/actions/runs/49330099253) SUCCESS 7/7, SHA `eeb636bc9a5f0b1768ab7d78c8726dbf938ce11a`. Artefatos conferidos: Lyravoxen-Principal-Windows-x64-portable 16777427059; Lyravoxen-Principal-Windows-x64 16777297260; Lyravoxen-Principal-CI-Checkpoint 16777033265; Lyravoxen-Principal-Installer-Windows-x64 16776088993. Candidato isolado `9c52ede2db9e615971b418f68b9fbaf688112bb3`: dois paths C# comparados com base verde, sem divergência no HEAD documental. Corrige rejeição de um mesmo documento jurídico válido para várias músicas e recusa arquivo vazio, preserva isolamento dos ativos musicais e confere cada hash. Quatro regressões adicionadas; ainda não compiladas nesta sessão. Não confundir verificação estrutural com autorização legal ou aceite 6/9. Sem automação. Próxima ação: integrar candidato com lease e CI normal; buscar somente lacuna real do corpus, sem repetir pesquisa descartada.

## 14/12/2026 — prevenção proativa de pausas e retrabalho (#168)

Ordem do usuário: continuar executando nos turnos, não encerrar após mero status, prevenir padrões de falha recorrentes em qualquer modelo. Novo protocolo AGENTS.md com dez riscos/ações e gate de encerramento interativo. Nenhuma automação ativa na releitura; sem novo agendamento. Último código verde #4066 (dfd5c2b); #4067 (eeb636b) ainda em andamento na consulta; candidato isolado 9c52ede revisado, restrito ao validador C# e Program.cs, sem conflito com a mudança documental. Só integrar após CI terminal verde e pré-voo atualizado. Marco 5/9: prioridade corpus PT-BR real, não repetir pesquisa/CI sem novo ganho. Limite do turno não equivale a limite total da conversa; checkpoint recuperável obrigatório.

## 14/12/2026 — revogação de agendamento e execução interativa (#168)

Usuário determina trabalhar nos turnos, sem monitoramento programado a menos que solicite expressamente. A tarefa Avançar Lyravoxen 6/9 foi desativada e relida pausada, sem execução registrada; nenhuma outra tarefa habilitada na consulta. Registro histórico da janela noturna corrigido para 01h50–11h segundo usuário. Base de código `eeb636bc9a5f0b1768ab7d78c8726dbf938ce11a`, #4067 em validação na consulta; candidato `9c52ede2db9e615971b418f68b9fbaf688112bb3` isolado, não promover antes de CI terminal verde e lease. Prioridade 6/9 real, não jobs/CI; manter 5/9 até prova musical. Retomar por link da build + HEAD/issue/memória. Sem custo adicional, sem Codex, sem alegar agentes indisponíveis. Sem novos agendamentos.

## 14/12/2026 — entrada estrita para o corpus real (6/9, #168)

Implementado no validador Python e no batch existentes o schema 2 com idioma declarado pt-BR, identidade de música/arranjo obrigatória, referência de consentimento e vínculos SHA-256 de documentos privados não vazios de direitos e consentimento. `--require-gate6-evidence` impede downgrade para schema 1 ou batch legado e valida todos os casos antes de chamar worker. Schema 1 segue disponível para diagnóstico. A evidência é estrutural: não certifica validade legal, idioma ouvido, independência humana nem alinhamento musical. Cinco testes de regressão adicionados; execução real da suíte pendente de CI (clone local indisponível por DNS). Sem corpus real recebido, marco 5/9. Próximo: reconciliar CI, obter seis WAVs autorizados, letras e anotações reais; processar pelo Estúdio Principal, não inventar aceite.

## 14/12/2026 — continuidade autônoma e #4066 reconciliada (#168)

- Código verde `dfd5c2ba703a530841cf5b9d6cef83cdea86aca8`, [Windows build #4066](https://github.com/jabesguitar/Lyravoxen/actions/runs/49326039144) SUCCESS terminal 7/7. Artefatos não expirados x64 16773449913, portable 16774504243, installer 16775416246, checkpoint 16774674444. Correção da ordem temporal entre ocorrências validada em CI. Não repetir.
- Usuário exige avanço sem pausas voluntárias, prioridade 6/9 hoje e retomada em nova conversa pelo link da build; protocolo atualizado no AGENTS.md. Tarefa horária finita criada e relida ativa, hoje 14h–23h BRT; primeiro disparo previsto 14h, sem execução comprovada ainda. Nenhuma outra automação habilitada encontrada. Codex indisponível segundo relato do usuário; nenhum executor de subagentes exposto nesta sessão; não contratar. CI e GitHub MCP disponíveis. Ambiente local: ffmpeg presente, .NET ausente e git clone público falhou por DNS.
- Bloqueio real: ainda não há três pares PT-BR autorizados com dupla anotação e adjudicação nem execução acústica real verificada. Pesquisa adicional: MoisesDB possui stems, licença CC BY-NC-SA 4.0 (https://github.com/moises-ai/moises-db); MUSDB18/MedleyDB têm restrições de uso e não demonstram pares PT-BR anotados elegíveis (https://sigsep.github.io/datasets/musdb.html; https://steinhardt.nyu.edu/marl/research/resources/medleydb). Não usar como prova. Rota de gravações próprias autorizadas permanece preferencial. 5/9.
- Próximo lote: alinhar validador Python de entrada privada e batch vocal ao requisito de idioma pt-BR e vinculação de evidências de direitos/consentimento que o manifesto C# versão 2 já possui. Preservar schema legado diagnóstico, oferecer modo estrito para preparação de 6/9, impedir execução do worker antes da validação. Não confundir verificação de hashes com autorização legal ou aceite acústico.

## 14/12/2026 — correção de ordem global e aceleração prioritária (#168)

Atraso/limite Codex registrado na [issue #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7704691274). Base pré-voo `fead57e9db6ef04d4ceb72770ced886a277ba55e`, último código verde #4065. O avaliador diagnóstico exige ordem estritamente crescente de ambos os tempos em toda a sequência de âncoras, não apenas em cada ocorrência. Mantém tolerância mínima existente (1 ms), aceita entrada fora de ordem quando a sequência temporal é válida, conserva o código de recusa e não modifica camadas, UI, reprodução, cues, projeção ou confiança. Regressões C# cobrem inversão global, artefato válido cruzado, empates em ambas as linhas de tempo, inversão local e ordem de entrada. Modelo JavaScript: 576 combinações de permutações, 24 válidas, 552 recusadas; 120 falsos positivos do predicado antigo. Isso não substitui execução C#: SDK indisponível nesta sessão, CI do novo SHA pendente. Sem agentes externos executáveis comprovados; GitHub Actions paraleliza os gates existentes. Não comprar créditos nem repetir #4065. Marco 5/9 sem aceite real.

## 14/12/2026 — prioridade crítica e pré-voo do lote de ordem global (#168)

Atraso e fim da cota Codex relatados pelo usuário; [registro de urgência](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7704691274). Base documental `93faca2870345a58ef1e2875041b367191c62076`, código verde #4065. Revisão de contrato: candidato acústico não possui Layer; a referência adjudicada e o mapper exigem monotonicidade global. Modelo do predicado antigo aceita cruzamento entre ocorrências; novo predicado o rejeita. C# ainda não executado por ausência de SDK local. Preservar backing vocal, cues, projeção e UI; sem custo extra, sem alegar subagentes ativos. GitHub Actions padrão será a validação real. Marco 5/9.

## 14/12/2026 — Incidente de continuidade e reconciliação #4065 (#168)

- Último código aprovado: `22764f73da2972296403793b67e15306392e5d52`, [Windows build #4065](https://github.com/jabesguitar/Lyravoxen/actions/runs/49275207465), terminal SUCCESS 7/7, 08h24m55s–08h31m27s BRT. Artefatos não expirados: x64 16744163383, portable 16745071051, installer 16743668717, checkpoint 16744303498. Sem CI ativa na consulta.
- Ausência de novos commits após #4061 (03h37) até 08h05 e após #4065 até o fim da janela 11h. Automação de 54 ciclos configurados a cada 10 min, 02h02–10h52 BRT, consta finalizada/desabilitada, último horário 10h52, mas consulta de histórico retornou zero recibos e nenhum resultado final; cobertura admite omissões. Não inferir execução ou falha de quota. Não reagendar sem ordem explícita.
- Ação desta retomada: reforço documental no AGENTS.md para recibos por ciclo, alerta após dois intervalos sem evidência, checkpoint recuperável e reconciliação; sem alteração de produto, workflow ou custo adicional. Documentação somente, sem nova CI necessária. Marco 5/9; nenhuma nova prova acústica.
- Próxima ação técnica: auditar a ordem temporal global na passagem entre ocorrências em `VocalInstrumentalTransferEvaluator` e os testes existentes, reproduzir caso cruzado antes de alterar, manter diagnóstico review-only e preservar motor/projeção/layout. Priorizar utilidade para o fluxo real de letra/playback; não abrir fases extras nem repetir gates verdes. Corpus PT-BR autorizado/adjudicado, confiança legítima e aceite real permanecem bloqueios externos conforme ordens vigentes.

## 14/12/2026 · Diagnóstico por ocorrência no Estúdio (#168)

[Windows build #4064](https://github.com/jabesguitar/Lyravoxen/actions/runs/49274088763) em `2b1078a04ede09df79100d8a0dcc2f706f3388f9` passou 7/7. [Registro do lote](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7696994620). As revisões independentes indicaram como distinguir uma sessão sem candidatos de uma referência indisponível e como testar duas derivas locais em sentidos opostos.

O diagnóstico existente exibe cobertura, candidatos com par, erro P95 e deriva por ocorrência quando a avaliação é comparável. Valores não medidos aparecem como n/d. O Estúdio reconhece a referência carregada quando faltam candidatos. A reprodução, as cues, o layout e a exigência de revisão humana permanecem inalterados.

Passaram 639 verificações de OfflineTests na cópia Linux, a análise estática C#, a paridade estrutural e as 12 verificações da fronteira da interface. Uma matriz da formatação conferiu 720 linhas em 192 cenários com três culturas. Conferir o novo CI, inclusive WPF. Próxima avaliação sugerida é verificar a ordem temporal na passagem entre ocorrências. Falta material PT-BR autorizado com adjudicação para medir sincronismo musical. Marco 5/9.

## 14/12/2026 · 08h12 BRT · Tempos obrigatórios na anotação vocal e instrumental (#168)

[Windows build #4063](https://github.com/jabesguitar/Lyravoxen/actions/runs/49272849303) em `bfc077f7b5a29ba4a0f6290d8f542a979dcf6681` passou 7/7. [Registro anterior](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7696589084). As duas revisões identificaram a mesma omissão no JSON. A auditoria do corpus reproduziu 3/4 pares sem o primeiro tempo vocal e 120 ms de erro espúrio sem o tempo instrumental, com tolerância de 50 ms e candidatos sintéticos exatos.

A leitura do JSON agora exige sourceTimeSeconds e targetTimeSeconds em cada par. O zero declarado continua permitido no início da gravação. A regressão no loader usa os WAVs PCM da suíte e recalcula o SHA-256 dos bytes de cada variante. Falhou antes da correção e passou depois com 635 verificações em Linux .NET 8.0.428. Uma matriz independente rejeitou 72 variantes e preservou as três serializações completas.

Conferir o novo CI e separar no diagnóstico do Estúdio a referência ausente da sessão sem candidatos. A árvore pública oferece manifesto sintético. Permanecem pendentes os pares PT-BR autorizados, evidências de direitos e consentimento, duas anotações independentes e adjudicação. Marco 5/9.

## 14/12/2026 · Cobertura por ocorrência e por evento em 14B.3 (#168)

[Windows build #4062](https://github.com/jabesguitar/Lyravoxen/actions/runs/49271868975) em `8d980d4316dbd4acb2808ff8358f1e77416dd8e1` passou 7/7. O [registro do lote](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7696589084) inclui a revisão do limite de tempo e o diagnóstico seguinte. O agente corpus0802 conferiu o uso das métricas na interface e regressao0802 revisou os cenários.

No relatório inteiro e em cada ocorrência, `ReferenceCoveragePercent` mede pares por evento adjudicado e `CandidateMatchPercent` mede pares por candidato. Denominador ausente produz null. Zero indica que havia eventos desse lado e nenhum par. O agregado usa contagens totais. O campo anterior `CoveragePercent` permanece compatível. As duas propriedades adicionais aparecem no JSON. Nenhuma alteração de reprodução ou aprovação automática.

A nova verificação de JSON falhou antes da alteração e a suíte Linux em .NET 8.0.428 registrou 632 PASS depois. Uma matriz com 64 subconjuntos de quatro candidatos correspondentes e dois extras, em ordem direta e inversa, conferiu 128 avaliações e 352 ocorrências serializadas. Conferir o novo CI. A entrada pública é sintética. O próximo teste real exige pares autorizados, hashes conferidos e referências humanas independentes. Marco 5/9.

## 14/12/2026 · 08h04 BRT · Limite inclusivo de tempo no avaliador 14B.3 (#168)

[Windows build #4061](https://github.com/jabesguitar/Lyravoxen/actions/runs/49227480375) em `c7c852be37bac49f92a1b3ea6e1aebb58f9cd03f` passou 7/7 com x64, portátil, instalador e checkpoint. [Registro anterior](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7689734031). Retomado o diff das 03h42 após conferir a cópia de teste byte a byte. O histórico detalhado do agendador veio vazio, sem comprovação dos ciclos intermediários.

A subtração de tempos podia excluir eventos exatamente a 100 ms da referência. O avaliador agora tolera um passo de representação com teto de 1 ns para decidir a inclusão. O custo usa o delta original. A revisão de regressao0342 motivou o teto e corpus0342 identificou ocorrências sem referência a distinguir no diagnóstico.

No Linux, OfflineTests em .NET 8.0.428 falhou a −100 ms antes da correção. Depois dela o log chega à última asserção, com 626 PASS, incluindo os seis casos dentro, no limite e fora dele nas duas direções. Conferir o novo CI e distinguir cobertura da referência e proporção de candidatos com par em cada ocorrência. Manter 5/9 até medir com gravações autorizadas.

## 14/12/2026 · Separação do corpus por música e arranjo (#168)

[Windows build #4060](https://github.com/jabesguitar/Lyravoxen/actions/runs/49226562822) em `4a584bbf04c769b7576580b2b78ca39de1e04fdb` passou 7/7, com x64, portátil, instalador e checkpoint. [Fila do lote](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7689734031). Na base anterior a050781 o agente regressao0322 confirmou a compatibilidade dos resumos. O agente audit0322 reproduziu em leitura a mistura de versões da mesma música usando seis WAVs sintéticos e verificou o contrato de AuthorizedSingingCorpusManifestValidator.

O validador Python e o lote aceitam `--require-song-identities`. Todas as versões declaradas da mesma música devem permanecer na mesma partição. Os relatórios acrescentam apenas contagens de músicas por partição. A identificação depende dos metadados fornecidos. Procedimento em `docs/14E1_CORPUS_VALIDATOR_CLI.md`.

Na cópia isolada passaram 53 testes de corpus e a suíte do avaliador. Em 256 distribuições sintéticas houve 48 aprovações e 208 rejeições esperadas. Oito subprocessos com worker simulado e oito avaliações por CLI preservaram a medição de 20 ms. Conferir o CI do novo SHA e examinar a inclusão do limite de tolerância no avaliador vocal para instrumental. Marco 5/9 até validar o fluxo real com gravações autorizadas.

## 14/12/2026 · 03h22 BRT · Consistência entre rodadas e máximos de erro (#168)

[Windows build #4059](https://github.com/jabesguitar/Lyravoxen/actions/runs/49225490135) em `a0507813e87a559cc78e1e7d5ba5bbf1c05f6316` passou 7/7 e gerou x64, portátil, instalador e checkpoint. [Fila do candidato](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7689534924). A auditoria de leitura audit0312 demonstrou divergência entre partições e atraso ausente das métricas. O integrador reproduziu ambos os casos em cópia isolada.

Agora o resumo completo é conferido antes de selecionar uma rodada. Predições podem variar entre repetições. Cada caso mantém a mesma partição, gravação, letra e referência. As métricas incluem os máximos de início, fim e ponto médio. Passaram 49 testes de corpus e a suíte do avaliador. Quatro controles com duas a cinco rodadas passaram e 584 remoções isoladas de campos foram rejeitadas. Um desvio de 1.000 ms entre 21 medições aparece mesmo com mediana e P95 de zero.

Conferir o CI do novo SHA na issue #168. Próxima análise é a separação por música e arranjo na entrada privada. Letras iguais podem ocorrer em gravações diferentes. O resumo exige armazenamento confiável. Sem ensaio real autorizado e teste vocal para instrumental, manter 5/9.

## 14/12/2026 · 03h12 BRT · Repetições vocais entre rodadas (#168)

[Windows build #4058](https://github.com/jabesguitar/Lyravoxen/actions/runs/49224519776) em `0b01978d44aabba27aaeb9d67d9d2fa8de14b030` passou 7/7, com x64, portátil, instalador e checkpoint. A fila da [issue #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7689392647) forneceu a impressão SHA-256 do candidato. A cópia isolada coincidiu byte a byte com o patch já testado. Preservados os resultados da suíte do avaliador e dos 46 testes de corpus.

A comparação sinaliza repetições com contagens divergentes e evita a matriz quando as sequências normalizadas coincidem. Preservou os pares em 116.281 comparações sintéticas. Em 1.000 palavras iguais, o pico medido pelo tracemalloc caiu de 12.722.968 para 191.268 bytes. A revisão de leitura regressao0312 exerceu quatro casos e oito respostas simuladas. Ordem diferente pode gerar sequência instável mesmo sem repetição ambígua. Conferir os dois indicadores e os tempos originais.

A auditoria de leitura audit0312 identificou registros inconsistentes de partição entre rodadas aceitos pelo avaliador. Próximo passo após conferir o CI deste lote é validar a tabela completa da rodada e os máximos dos erros de tempo. Marco 5/9 até ensaio com gravações autorizadas, anotação independente e avaliação instrumental.

## 14/12/2026 · 03h02 BRT · Avaliação direta da revisão vocal (#168)

[Windows build #4057](https://github.com/jabesguitar/Lyravoxen/actions/runs/49221291366) em `ab614dcf31ccdc8989aaea3ce6444f5c19d938a3` passou 7/7, com x64, portátil, instalador e checkpoint. [Fila recuperada](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7688592199) após interrupção das 02h52 sem envio. Auditorias locais de leitura corpus0302 e tests0302 em cópia isolada dessa base reproduziram a alteração de mediana de 20 para 0 ms no JSON intermediário com origem inalterada e a presença de palavras e rótulos no diagnóstico.

O avaliador agora mede os CSVs conferidos na própria rodada e oferece apenas agregados nesse modo. Procedimento em `docs/14E1_CORPUS_VALIDATOR_CLI.md`. O controle sintético no limite de 20 ms passou de 1/2 para 2/2 palavras, com 0/2 a 19,9999 ms. Passaram 46 testes de corpus e a suíte do avaliador em Python. Conferir o novo SHA e artefatos na issue #168. Sem corpus real autorizado, manter 5/9. Próximo passo é validar a consistência entre repetições e a cobertura por partição antes do ensaio vocal real.

## 14/12/2026 · 02h32 BRT · Medição de concordância e integridade do lote vocal (#168)

[Windows build #4056](https://github.com/jabesguitar/Lyravoxen/actions/runs/49219213159) em `c52db591a30e2fea3cfb3c9000851a5b14486a4b` terminou em falha no [job Windows](https://github.com/jabesguitar/Lyravoxen/actions/runs/49219213159/job/151417162015). ZIP transferido, FinalizeArtifact recebeu HTML em vez de JSON após cinco tentativas. Quatro testes e checkpoint aprovados, FlaUI pulado, apenas checkpoint 16721011297 disponível. Último verde #4055. Nenhuma mudança de workflow ou repetição de SHA. Conferir a [fila do lote](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7688592199) antes de publicar.

A entrada privada permite comparar os dois anotadores com `--agreement-tolerance-ms`. O executor valida os hashes declarados e oferece `--require-runtime-hashes` para exigir modelo e worker. Procedimento em `docs/14E1_CORPUS_VALIDATOR_CLI.md`. O conversor agora permite ligar a revisão de identidades à referência adjudicada e ao CSV da rodada por hash. Usar --batch-summary, --case-id e --run conforme docs/14E1_CORPUS_VALIDATOR_CLI.md. Conferir CI do lote antes de prosseguir. Marco 5/9 até prova real autorizada.

## 14/12/2026 · 02h22 BRT · Correspondência de palavras cantadas (#168)

[Windows build #4055](https://github.com/jabesguitar/Lyravoxen/actions/runs/49218289172) em `09ca137df309a4acf5ec6a5d4be442e56d84a827` terminou com sete etapas aprovadas e quatro artefatos. Os registros de execução do GitHub confirmam os 27 testes de corpus e o avaliador. O ciclo automático retomou o patch lexical da [fila anterior](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7688355449).

O avaliador e a comparação entre repetições agora exigem uma chave lexical não vazia. Pontuação isolada permanece sem correspondência e não desloca palavras. Marco 5/9. Conferir o novo CI por SHA na issue #168. Preparar a medição da concordância entre anotadores antes de avaliar gravações PT-BR autorizadas.

## 14/12/2026 · 02h12 BRT · Integração do corpus ao lote vocal (#168)

[Windows build #4054](https://github.com/jabesguitar/Lyravoxen/actions/runs/49217216811) em `5a56d1f9de32005fb6f55749019285315de210f5` passou nas sete etapas. O GitHub publicou x64, portátil, instalador e checkpoint. O [primeiro ciclo automático comprovado](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7688355449) recuperou esse SHA da execução direta.

O lote atual liga o manifesto privado ao WhisperX com `--intake-manifest`, mantém a separação de treino, desenvolvimento e avaliação e trata espaços nos identificadores como o conversor de anotações. Testes sintéticos locais aprovados. Conferir o CI do novo SHA na issue #168 antes do próximo envio. Marco **5/9**. Próxima ação para 6/9: obter o corpus PT-BR autorizado e o ambiente offline verificado, seguir `docs/14E1_CORPUS_VALIDATOR_CLI.md` e avaliar as predições com revisão humana.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "ec4daf9efe8a523114aee8a3ebb51577a827996e",
  "run": {
    "id": 49364989785,
    "number": 4076,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "ec4daf9efe8a523114aee8a3ebb51577a827996e",
    "run_id": 49364989785,
    "number": 4076
  },
  "objective": "Evitar prontidão prematura na auditoria antecipada e exclusão permanente de novas faixas após limite de memória.",
  "cause": "AiPreparationCoordinator publicava Ready antes da duração real; MainWindow.SavedTimelineAudit bloqueava novas chaves após 200 entradas.",
  "existing_assets": [
    "SavedTimelineSelectiveRepair",
    "AiPreparationCoordinator",
    "MainWindow.SavedTimelineAudit",
    "AiPreparationStatusFeed",
    "Ajuda contextual",
    "TimelineTests"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/MainWindow.SavedTimelineAudit.cs",
    "src/Lyravoxen.Desktop/Services/SavedTimelineSelectiveRepair.cs",
    "src/Lyravoxen.Desktop/Services/AiPreparationCoordinator.cs",
    "src/Lyravoxen.Desktop/MainWindow.Help.cs",
    "tests/Lyravoxen.TimelineTests/Program.cs",
    "tests/csharp_lint.py",
    "docs/JABESGUITAR_ENGINEERING_PROTOCOL.md",
    "AGENTS.md",
    "MEMORIA_CONTINUA.md",
    "RETOMADA_ATUAL.md",
    "docs/LYRAVOXEN_CURRENT_STATE.md"
  ],
  "tests": [
    {
      "name": "Saved audit dedup and status regression",
      "action": "ci-integration",
      "reason": "Novas gravações, revisão alterada, falha antiga e nova, prontidão preliminar",
      "evidence": "tests/Lyravoxen.TimelineTests/Program.cs; tests/csharp_lint.py"
    },
    {
      "name": "Windows, remote and FlaUI",
      "action": "ci-integration",
      "reason": "Verificar status informativo, compatibilidade e interface",
      "evidence": ".github/workflows/windows-build.yml"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## 14/12/2026 — Separação do corpus de avaliação (#168)

[Build #4053](https://github.com/jabesguitar/Lyravoxen/actions/runs/49216389232) passou 7/7, quatro artefatos. Revisão independente de 36 casos PCM aprovada. Auditoria reproduziu duplicação entre treino e holdout por variação de metadados WAV. Novo lote conserva SHA do arquivo e compara formato e hash dos frames. Inclui regressão multibloco. Testes locais 20/20 após falha reproduzida. Próximo passo conferir CI e seguir com áudio autorizado, marco 5/9.

## 14/12/2026 — Integridade do corpus PCM (#168)

[Build #4052](https://github.com/jabesguitar/Lyravoxen/actions/runs/49211398857) aprovado 7/7 com quatro artefatos. Sincronismo 5/9. Conferir novo CI e retomar corpus PT-BR autorizado para teste real.

## 14/12/2026 — Auditoria independente Copilot e correção causal #4051

- #4051 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49208049343) terminal FAILURE, SHA 0677ce2b3ff1ab345b956d7695b7c76f99dfbe54. Windows e Ubuntu falharam no teste 14F.1; Playwright, cloud-worker-tests e checkpoint aprovados; build e FlaUI skipped. Último green #4050, 7/7. Não repetir o SHA falho.
- Usuário instalou e autenticou GitHub Copilot desktop. Relatório da primeira sessão "Sincronismo musical 6/9", enviado pelo usuário às 01h17 BRT: auditoria independente leu branch remota e logs e identificou a mesma causa (fixtures .wav com texto, source_audio_wav_invalid). Sem alterações/commit/push segundo relatório; branch local gerenciada distinta, .NET SDK ausente conforme relatório. Não confundir com prova de execução musical ou agente cloud.
- Candidato 0fc1da27e475fa7c64e45f1534d1ee854405d89d preparado anteriormente, diff limitado aos dois arquivos de testes; reaplicar blobs finais com SHA lease, preservando documentação, assertivas, validação PCM e gate. Não houve teste local C#; CI obrigatório.
- Próxima tarefa Copilot: auditar a rota de corpus autorizado e preparar procedimento de teste real, sem repetir correção das fixtures; trabalhar em leitura, sem push. Não conceder permissão irrestrita, não comprar créditos, não alterar main. Marco 5/9. Agendamento noturno ainda desativado.



## 14/12/2026 — #4050 integralmente verde; lote de integridade acústica

- #4050 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49206846045) SUCCESS 7/7, SHA 8374f39a7f32333f5a9a5c68c3e6dd8761a7cb44, artefatos não expirados: x64 16713929933, portable 16714388541, installer 16715605635, checkpoint 16715600920. Não repetir. Lote identidade/persistência completo aprovado.
- Ordem do usuário: seguir sem esperar nova autorização; priorizar 6/9 e lotes completos. Causa concreta: SourceBinding permite mesmo SHA físico com IDs/proveniências diferentes; produtor de frames e de arquivos permite par idêntico; orquestrador usa frames e não verifica PCM estrutural antes de chamar extrator; UI aceita cópias de bytes idênticos e pode apresentar diagnóstico de letra alterada durante awaits. Reutilizar validação estrutural existente, rejeitar mesma identidade antes de extrair, revisar a letra antes de exibir. Testes de regressão associados; manter confiança fail-closed e nenhuma mudança de timeline, layout ou outras branches. Sem compilador local disponível; CI obrigatório.
- Pesquisa pública adicional: https://dic.ccmixter.org/files/Coruscate/69760 indica "Music Unites Us (Pells & stems)" CC BY 4.0 e ZIP com vocal em português, mas página não abriu na consulta de detalhe; idioma PT-BR, instrumental correspondente, direitos da composição/letra e anotações não confirmados. Não baixar/incorporar nem declarar elegível. MUSDB/MedleyDB possuem restrições de pesquisa/não comercial. Nenhum par autorizado novo entregue. Benchmark/certificação não iniciados; 5/9 permanece. Sem cobrança adicional, agendamento noturno ainda desativado.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "8374f39a7f32333f5a9a5c68c3e6dd8761a7cb44",
  "run": {
    "id": 49206846045,
    "number": 4050,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "8374f39a7f32333f5a9a5c68c3e6dd8761a7cb44",
    "run_id": 49206846045,
    "number": 4050
  },
  "objective": "Lote completo de integridade das entradas acústicas reais, antes da extração e publicação diagnóstica.",
  "cause": "Contrato valida IDs e provenance diferentes, não SHA físico distinto; produtor de frames aceita hash igual; orquestrador usa ProduceFromFrames e não reaproveita validação PCM; UI apenas compara caminhos e não revalida revisão de letra ao final.",
  "existing_assets": [
    "ValidateBoundSession",
    "AcousticAnchorCandidateProducer.ValidateWavPcm",
    "VocalPlaybackIncrementalSessionOrchestrator",
    "LocalAudioFingerprintService",
    "tests de Timeline e Offline"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/Services/AiSyncIncrementalSessionContract.cs",
    "src/Lyravoxen.Desktop/Services/AcousticAnchorCandidateProducer.cs",
    "src/Lyravoxen.Desktop/Services/VocalPlaybackIncrementalSessionOrchestrator.cs",
    "src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs",
    "tests/Lyravoxen.TimelineTests/AiSyncIncrementalSessionContractTests.cs",
    "tests/Lyravoxen.TimelineTests/VocalPlaybackIncrementalSessionOrchestratorTests.cs",
    "tests/Lyravoxen.OfflineTests/Program.cs",
    "tests/ai_sync_ui_trust_boundary.py"
  ],
  "tests": [
    {
      "name": "CI #4050",
      "action": "reuse",
      "reason": "7/7 e quatro artefatos confirmados",
      "evidence": "49206846045"
    },
    {
      "name": "Entradas acústicas independentes e PCM",
      "action": "targeted",
      "reason": "Casos negativos com hash igual e WAV inválido, verificação antes da extração, revisão da letra na UI",
      "evidence": "TimelineTests, OfflineTests, ai_sync_ui_trust_boundary.py"
    },
    {
      "name": "CI existente",
      "action": "ci-integration",
      "reason": "Novo SHA, gates inalterados",
      "evidence": "Windows build"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## 14/12/2026 — Lote de engenharia completo: perfis validados e preparação antecipada

- #4049 terminal SUCCESS 7/7, [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49205575209), SHA f6306d7ee72eb271a80239e53712b1c35d956ce0; artefatos não expirados x64 16715045918, portable 16715075826, installer 16714359184, checkpoint 16714732116. Binding físico integrado; diagnóstico unsigned não é aceite musical.
- Ordem explícita do usuário: lotes completos, não sublotes; integrar candidatos encadeados e5f9e505992b9bc3b8646f01983874c515a89d57 + f4ab6721d16a376c26629f9455422fefa0f1ed26 em um único lote de código, substituindo o plano de dois builds. Diff total 3 paths, bases idênticas ao HEAD 39ebfd1947062ec26c84498f255ed9c54cefba87; reaplicar blobs finais, preservar documentos e gates. Sem layout/sidebar, main/Equipe/Android/APK/DeX. Revisão estática, compilação local não disponível (dotnet ausente; git público sem DNS no container). CI necessário.
- Marco ORIGINAL 5/9; 6/9 é primeiro alinhamento acústico real PT-BR autorizado, 7/9 holdout, 8/9 hardware físico i5/Xeon, 9/9 Principal/Holyrics. Não confundir número de jobs com progresso musical. Usuário quer iniciar testes reais. Retomar corpus e harness existentes, não criar novas fases ou substituir áudio real por fixtures.
- Skills Superpowers dispatching-parallel-agents, executing-plans e verification-before-completion lidas; não há ferramenta de despacho de subagentes nesta sessão. GitHub Actions confirmado como executor real. Busca plugins Codex/VM: GitHub e Superpowers instalados; não há executor Windows remoto gratuito confirmado. Railway anteriormente bloqueado por quota, Replit/Deepnote não substituem WPF e hardware. Sem cobrança extra. Janela noturna não ativada.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "f6306d7ee72eb271a80239e53712b1c35d956ce0",
  "run": {
    "id": 49205575209,
    "number": 4049,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "f6306d7ee72eb271a80239e53712b1c35d956ce0",
    "run_id": 49205575209,
    "number": 4049
  },
  "objective": "Lote completo: identidade de gravação dos perfis validados e persistência de preparação antecipada.",
  "cause": "Após await de Holyrics, perfil local pode escrever cues de outra faixa; perfil online não revalida objeto; persistência ignorada; prefetch perde resultados fora da sessão.",
  "existing_assets": [
    "TryPersistCurrentCues",
    "PersistGeminiCandidate",
    "TryApplyValidatedYouTubeProfileAsync",
    "PrepareLocalAudioProfileAsync",
    "RunGeminiPrefetchAsync"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs",
    "src/Lyravoxen.Desktop/MainWindow.xaml.cs",
    "tests/gemini_auto_sync_toggle_contract_tests.py"
  ],
  "tests": [
    {
      "name": "CI #4049",
      "action": "reuse",
      "reason": "7/7 e artefatos conferidos",
      "evidence": "49205575209"
    },
    {
      "name": "Regressões de identidade e persistência",
      "action": "targeted",
      "reason": "Testes de contrato existentes ampliados para revalidação após await, histórico sem duplicatas, falha de gravação e isolamento da timeline",
      "evidence": "tests/gemini_auto_sync_toggle_contract_tests.py"
    },
    {
      "name": "CI existente",
      "action": "ci-integration",
      "reason": "Lote coeso com novo SHA, manter todos gates",
      "evidence": "Windows build"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## 14/12/2026 — Segundo candidato pré-registrado: histórico durável da preparação antecipada

- Candidato f4ab6721d16a376c26629f9455422fefa0f1ed26, parent e5f9e505992b9bc3b8646f01983874c515a89d57, árvore 8e1466754ea10f99a5170df88a074d079ca1f413. Três paths: src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs, src/Lyravoxen.Desktop/MainWindow.xaml.cs, tests/gemini_auto_sync_toggle_contract_tests.py. RunGeminiPrefetchAsync antes só guardava resultado no cache de sessão. Agora verifica relevância/opt-in e gravação exata depois do await, publica Saving, arquiva via PersistGeminiCandidate já existente e informa NeedsReview ou Failed conforme retorno real. Nenhuma alteração de timeline, biblioteca, projeção ou confiança; nunca Ready no background. Histórico compartilhado deduplica candidato reutilizado pela identidade de geração (PlaybackVideoId no dicionário, CreatedUtc, SungVideoId, Model, State). Teste textual atualizado preservando isolamento e exigindo guardas de identidade, estado de gravação e dedup. Diff revisado; NÃO publicado ou compilado; ainda não é cache persistente reutilizável nem sincronismo de conta.
- Ordem estrita: #4049 terminal SUCCESS 7/7 e artefatos -> candidato e5f9e50 (perfil exato local/YouTube) com preflight e CI próprio -> se verde e paths intactos, reaplicar apenas os três blobs deste candidato preservando docs, novo preflight e lease. Não pular gate, não reaplicar sobre divergência, corrigir falha real primeiro. Próximo lote além destes ainda não autorizado para promoção automática. 5/9.
- #4049 observado in_progress: quatro jobs de testes verdes e build na etapa Build. Sem CI repetida, sem agente externo em execução comprovada, sem agendamento noturno, sem custo adicional.

## 14/12/2026 — #4049 publicado, fila de perfis exatos preparada

- #4048 SUCCESS terminal 7/7 e quatro artefatos, ver registro imediatamente abaixo. Candidato acústico anterior f306c82 integrado por reaplicação exata dos dois blobs em f6306d7ee72eb271a80239e53712b1c35d956ce0, [#4049](https://github.com/jabesguitar/Lyravoxen/actions/runs/49205575209), observado in_progress/pendente; jobs Remote Control and public form (Playwright)=success; Sync engine tests (windows-latest)=success; Sync engine tests (ubuntu-24.04)=success; cloud-worker-tests=success; build=in_progress. Corrige session_source_binding_incomplete sem liberar projeção de diagnóstico unsigned. Não repetir #4048. 
- Próximo candidato e5f9e505992b9bc3b8646f01983874c515a89d57, parent f6306d7ee72eb271a80239e53712b1c35d956ce0, diff 2 paths: src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs e tests/gemini_auto_sync_toggle_contract_tests.py. Causa comprovada no código: PrepareLocalAudioProfileAsync verifica referência ativa antes de await EnsureHolyricsWordSlidesAsync, mas pode inserir exactCues na faixa diferente depois da espera; caminho YouTube verifica VideoId/token, mas não objeto após consulta ou espera; ambos ignoram retorno de persistência. Revalidação de referência/token, uso de TryPersistCurrentCues com mensagem de falha verdadeira; teste textual de regressão. Não mexe no motor Holyrics, timeline, layout, contratos de confiança. Revisão estática; não compilado localmente. Git objeto criado, NÃO promovido. Só aplicar após #4049 terminal SUCCESS, 7/7 e quatro artefatos, sem CI ativa, diff/lease e pré-voo. Se falhar, corrigir causa real primeiro. Não elevar 5/9.
- Bot GitHub existente: job problem-solver-checkpoint (Actions) escreve diagnóstico, artefato e issue; não é agente de implementação. Histórico de fila #168 documenta HTTP 403 do GITHUB_TOKEN ao tentar atualizar branch mesmo com gates verdes; job removido. Workflow windows-build.yml já tem workflow_dispatch na branch main e Principal; não alterar main, não restaurar auto-push que falhou. Docs oficiais https://docs.github.com/en/actions/concepts/security/github_token confirmam exceção de dispatch a eventos suprimidos, mas não resolvem 403 de escrita. Consulta assignees pelo conector recusada (endpoint indisponível); não inventar Copilot conectado. https://docs.github.com/en/copilot/concepts/agent-capabilities/agent-powered-workflows-and-operations/about-automations e https://docs.github.com/en/copilot/concepts/agent-capabilities/about-agents/about-third-party-coding-agents confirmam consumo AI Credits + Actions; sem verificação de cota/zero cobrança, não iniciar. Nenhuma nova cobrança ou credencial. Automação ChatGPT anterior pausada; janela 01h40–10h40 ainda não programada.
- Ordem: maximizar ações concretas e qualidade, continuar preparando lotes independentes durante CI, não declarar 24 execuções efetivas sem recibos de agente. Exclusivamente Principal, um escritor, memória registrada; 5/9 musical.
 
## 14/12/2026 — #4048 verde; integração acústica autorizada

- #4048 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49204494151) terminal SUCCESS 7/7, SHA d04b7731a72ba1f9bbd62971222a63f9d7c55cd8, quatro artefatos não expirados: x64 16713907888, portable 16713623305, installer 16714580851, checkpoint 16713769091. Correção CS0136 passou. Não repetir esse build.
- Candidato f306c82b9437e0820727f98e767c64d1287a07f8 revisado por diff e blobs: os dois arquivos base são idênticos no HEAD b1d22788c00cc979384bda28c9e547b84e516321. Reaplicar somente esses dois blobs, sem apagar memória ou alterar confiança. O contrato continua unsigned/review-only; nenhuma promoção à timeline. CI necessário; compilação local indisponível. 5/9.
- Usuário exige execução máxima com qualidade, não metas vazias; investigar GitHub bot existente, somente custo zero e escopo autorizado. Janela noturna não ativada nesta etapa.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "d04b7731a72ba1f9bbd62971222a63f9d7c55cd8",
  "run": {
    "id": 49204494151,
    "number": 4048,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "d04b7731a72ba1f9bbd62971222a63f9d7c55cd8",
    "run_id": 49204494151,
    "number": 4048
  },
  "objective": "Desbloquear sessão acústica diagnóstica com identidade física dos dois arquivos.",
  "cause": "ValidateBoundSession exige VocalAudioSha256 e PlaybackAudioSha256; a UI já mede e verifica ambos, mas não os inclui em SourceBinding.",
  "existing_assets": [
    "LocalAudioFingerprintService",
    "AiSyncIncrementalSessionContract.SourceBinding",
    "VocalPlaybackIncrementalSessionOrchestrator",
    "ai_sync_ui_trust_boundary.py"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs",
    "tests/ai_sync_ui_trust_boundary.py"
  ],
  "tests": [
    {
      "name": "CI #4048",
      "action": "reuse",
      "reason": "7/7 e artefatos confirmados",
      "evidence": "49204494151"
    },
    {
      "name": "Identidade física da sessão",
      "action": "targeted",
      "reason": "Teste textual verifica binding dos hashes medidos antes e depois da extração",
      "evidence": "tests/ai_sync_ui_trust_boundary.py"
    },
    {
      "name": "CI existente",
      "action": "ci-integration",
      "reason": "Compilar e testar novo SHA sem alterar trust",
      "evidence": "Windows build"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## 14/12/2026 — Meta noturna de 24 execuções, sem ativação antecipada

- Ordem do usuário: ampliar a meta de 10 para 24 execuções úteis entre 01h40 e 10h40 BRT, custo adicional zero. Não ativar agora; monitor anterior verificado pausado. Distinguir meta e capacidade real: automação ChatGPT oferece no máximo uma execução por hora (10 horários inclusivos); não criar tarefas sobrepostas para contornar limite nem confundir operações/jobs com 24 disparos de agentes. O executor de código independente ainda não está confirmado.
- GitHub Actions já executa jobs e reporter de diagnóstico por build. O reporter existente não corrige código nem promove candidatos. Docs oficiais: https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onschedule (cron mínimo 5 minutos, workflow agendado roda no branch padrão) e https://docs.github.com/en/actions/how-tos/troubleshoot-workflows (atrasos e possíveis descartes). Branch padrão main está protegida pela ordem do usuário; não alterá-la nem habilitar PAT/segredos/billing para criar agendamento. Uma rota de eventos/runner externo só pode ser anunciada operacional após autorização de escopo e execução real verificada. Não prometer 24 execuções nem atividade contínua antes disso.
- #4048 run 49204494151: in_progress; quatro jobs de testes SUCCESS, build na etapa Build Windows installer (dotnet publish já ultrapassado), FlaUI/triagem terminal e artefatos ainda pendentes. Não publicar código concorrente. Candidato acústico f306c82b9437e0820727f98e767c64d1287a07f8 revisado novamente: os blobs base de MainWindow.AiStudioWorkspace.cs (466aedf05f43755c24b6c46385bc64d085140332) e tests/ai_sync_ui_trust_boundary.py (032be71cca939ededca038e69b5b18262b5a58af) coincidem exatamente com HEAD b7fb469122443ba5bfd2a5047e7b0d4e26f7c8c0. Candidato ainda não publicado; promover após #4048 SUCCESS 7/7, artefatos e novo preflight/lease.
- Auditoria independente: HolyricsWordSlideBuilder gera páginas por palavra com até 6 palavras, sem antecedência de 1 s no relógio de destaque, enquanto CueTimeline usa blocos 1–10 e lead 1 s. Próximo lote deve reconciliar texto da página com tempos validados sem estimar linhas internas ou comprometer destaque, seek e identidade. BackupService aceita entradas arbitrárias dentro da raiz na restauração; candidata a correção por allowlist e proteção de caminhos/reparse points, ainda sem implementação publicada. Não confundir auditoria estática com aceite musical. 5/9.
 
## 14/12/2026 — Correção #4048 publicada; monitor antigo pausado

- Protocolo anti-erro de monitoramento verificável publicado em 61b2a4bbd72933c61766d3ff695773f898264395; correção CS0136 e guard publicado em d04b7731a72ba1f9bbd62971222a63f9d7c55cd8. [Windows build #4048](https://github.com/jabesguitar/Lyravoxen/actions/runs/49204494151): in_progress, conclusão pendente; jobs observados: cloud-worker-tests=in_progress; Sync engine tests (windows-latest)=in_progress; Remote Control and public form (Playwright)=in_progress; Sync engine tests (ubuntu-24.04)=in_progress. Não declarar sucesso antes de verificação terminal. #4047 falhou; não rerun. 
- Monitor anterior Fila CI Lyravoxen pausado para impedir que seu escopo obsoleto escreva durante a engenharia interativa; estado relido: is_enabled=false. Janela noturna 01h40–10h40 não agendada, conforme usuário. O protocolo anti-erro permanece obrigatório, independente da automação. Cadência horária e ausência de evento confirmado não garantem reação imediata ao CI. 
- Próximo: confirmar #4048 terminal, logs e artefatos; candidato acústico f306c82b9437e0820727f98e767c64d1287a07f8 permanece não promovido até sucesso e revisão de lease/diff sobre novo HEAD. 5/9. Sem billing, outras branches intocadas.

## 14/12/2026 — Incidente #4047: anti-erro reativado, correção causal

- Última execução efetiva da automação: 13/12 23:36:07–23:36:23 BRT (02:36Z); configuração atual confirmada habilitada, RRULE horário COUNT=4, próxima prevista 14/12 01:06:52 BRT. Atualização do prompt anterior não disparou nova execução. Build #4047 terminou em 14/12 00:12:21 BRT (03:12:21Z). A ausência de ação imediata é compatível com cadência horária; não há evidência de falha de disparo no horário seguinte. Monitor não contínuo. Consulta de fontes de evento retornou 404; não alegar webhook disponível. Janela 01h40–10h40 não agendada por ordem do usuário.
- #4047 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49203173908) terminal failure; 5 jobs SUCCESS, build FAILURE, FlaUI SKIPPED. Log do job [151365647417](https://github.com/jabesguitar/Lyravoxen/actions/runs/49203173908/job/151365647417), step Build, erro único de compilação observado: MainWindow.xaml.cs(4435,26) CS0136, foreach(var saved in savedItems) conflita com var saved = SaveLibrary() introduzido na última alteração. Responsabilidade da integração anterior. Correção mínima: libraryPersisted; teste de regressão mantém o retorno de persistência e rejeita colisão conhecida. Guard exige o novo protocolo de monitoramento. Nenhum rerun de #4047; novo SHA necessita CI. Compilador .NET/C# indisponível no ambiente local consultado; revisão estática somente. Preservar restante do lote, sem alterar regras de trust, layout ou branches protegidas.
- Candidato acústico f306c82b9437e0820727f98e767c64d1287a07f8 NÃO promover enquanto a correção de #4047 não estiver verde. Seu parent é SHA que falhou; revalidar/aplicar apenas blobs dos dois paths se não houver divergência nesses paths depois da correção, com novo pré-voo, e somente com autorização já vigente. Não avançar contagem 5/9.
- Protocolo de monitoramento verificável registrado em AGENTS.md e guard; nenhum agendamento noturno iniciado. 

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "2188b9b2e4350609b99fce0cb41fa3234aec8aae",
  "run": {
    "id": 49203173908,
    "number": 4047,
    "status": "completed",
    "conclusion": "failure"
  },
  "last_green": {
    "sha": "b443c3cb171e5f7e1ad7dfa926bca52b79cea20d",
    "run_id": 49200505653,
    "number": 4046
  },
  "objective": "Corrigir CS0136 de #4047 e tornar obrigatória a verificação de monitoramento.",
  "cause": "Log job 151365647417 step Build: MainWindow.xaml.cs(4435,26) CS0136, variável saved do foreach e nova variável saved externa no método TryPersistCurrentCues. Monitor horário não executou após término #4047, último run real 23h36, próximo programado 01h06.",
  "existing_assets": [
    "TryPersistCurrentCues",
    "SaveLibrary",
    "gemini_auto_sync_toggle_contract_tests.py",
    "continuity_guard.py",
    "Fila CI Lyravoxen"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/MainWindow.xaml.cs",
    "tests/gemini_auto_sync_toggle_contract_tests.py",
    "tests/continuity_guard.py"
  ],
  "tests": [
    {
      "name": "CI #4046",
      "action": "reuse",
      "reason": "Última versão integral verde; não rerun",
      "evidence": "49200505653"
    },
    {
      "name": "CS0136 e persistência",
      "action": "targeted",
      "reason": "Renomear resultado para libraryPersisted, manter retorno/arquivo e conferir variável de iteração existente; teste textual complementar",
      "evidence": "tests/gemini_auto_sync_toggle_contract_tests.py"
    },
    {
      "name": "Protocolo anti-erro",
      "action": "targeted",
      "reason": "Guard exige marcador de verificação efetiva do monitor",
      "evidence": "tests/continuity_guard.py"
    },
    {
      "name": "CI existente",
      "action": "ci-integration",
      "reason": "Compilar novo SHA; não rerun do SHA com erro determinístico",
      "evidence": ".github/workflows/windows-build.yml"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## 14/12/2026 — Lote de persistência publicado / próximo candidato acústico pré-registrado

- Código publicado 2188b9b2e4350609b99fce0cb41fa3234aec8aae, [Windows build #4047](https://github.com/jabesguitar/Lyravoxen/actions/runs/49203173908): in_progress, conclusão pendente; jobs observados: Remote Control and public form (Playwright)=success; cloud-worker-tests=success; Sync engine tests (windows-latest)=success; Sync engine tests (ubuntu-24.04)=success; build=in_progress. Não afirmar conclusão ou distribuir antes de terminal + gates + artefatos. Plano/preflight publicado em 31017af91970c36054171ae0048c67b2528c4490. Quatro paths de código/teste: MainWindow.xaml.cs, MainWindow.AiPreparationIntegration.cs, AiPreparationCoordinator.cs, gemini_auto_sync_toggle_contract_tests.py. Status Saving/Failed agora usa retorno de histórico e biblioteca; reutiliza TryPersistCurrentCues para criar ficha faltante e marcar revisão; prévia automática usa objeto da biblioteca e rollback em falha; candidato não validado não projeta automaticamente (opção manual preservada); descoberta sem cues não é Ready. Revisão estática feita, CI necessário. Nada disso é validação acústica real; 5/9.
- Auditoria durante CI: MainWindow.AiStudioWorkspace.cs já computa SHA-256 de ambos os WAV antes/depois da extração e proveniência cromática; na criação de AiSyncIncrementalSessionContract.SourceBinding não preenchia VocalAudioSha256 e PlaybackAudioSha256, que ValidateBoundSession exige. VocalPlaybackIncrementalSessionOrchestrator.AlignAsync abortava com session_source_binding_incomplete antes de extrair/mapear. Candidato f306c82b9437e0820727f98e767c64d1287a07f8, parent 2188b9b2e4350609b99fce0cb41fa3234aec8aae, diff exato de 2 paths: src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs e tests/ai_sync_ui_trust_boundary.py. Usa hashes já medidos, mantém verificações do arquivo e contrato fail-closed; teste estático novo vincula hashes corretos; não cria trust nem promove diagnóstico UNSIGNED à timeline. Objeto Git criado, NÃO promovido; nenhum build deste candidato até #4047 terminal SUCCESS, 7/7 e artefatos. Promover exclusivamente após verificar diff e lease; se HEAD tiver somente Markdown posterior ao parent, reaplicar os dois blobs sem perder docs; registrar preflight V2 com #4047 terminal antes de código. Em falha, parar e diagnosticar; não empilhar builds. 
- Próxima análise read-only: CueTimeline.FindActiveIndex + ProjectionLeadSeconds=1.0 e BuildProjectionBlock já são usados para YouTube e áudio local; agrupamento 1–10, ocorrência/estrofe. Não implementar segunda timeline. Falta ligação de prefixo com blocos efetivamente validados e persistência: AiSyncIncrementalSessionContract mede progresso e aceita candidatos vinculados, mas não concede projeção; VocalPlaybackIncrementalSessionOrchestrator trabalha lote completo e sempre CanPromoteToTimeline=false. A composição de confiança e entrada de áudio autorizada continuam necessárias. Cues multiline não possuem necessariamente tempo interno por linha; não inventar tempo para sub-bloco. Revisar também relógio/seek e emissão Holyrics por página, sem duplicar serviços. Background prefetch atual guarda candidato em sessão e marca NeedsReview, não persiste todos os resultados; próxima melhoria de cache deve preservar identidade/revisão e não mutar timeline ativa. 
- GitHub Actions executando de fato; não confundir perfis/skills com agentes em execução. Monitor anterior Fila CI Lyravoxen verificado ativo, escopo antigo; reconfigurar para #4047 e candidato acima, somente neste escopo finito, custo adicional zero. Nenhuma VM externa, túnel ou modelo novo foi iniciado. 

## 14/12/2026 — Aceleração por lotes funcionais e evidências (ordem do usuário)

Separar entrega funcional de certificação 5/9; não inflar contagem nem criar fases artificiais. Usuário autoriza lotes maiores coerentes, uso gratuito de agentes/skills/repositórios/VM e memória integral de decisões, evidências e links. Prioridade A: preparação, projeção incremental, persistência; B: áudio autorizado, reaproveitar motores existentes e trust; C: biblioteca portátil/conta; D: Estúdio IA independente. Fazer auditoria de próximos lotes enquanto CI executa, sem escritores concorrentes; um build por lote, não empilhar nem repetir. Certificação 6–9 depende de autorização/corpus/trust/hardware; benchmark/holdout pausados pela ordem anterior; não simular aceite. 
- GitHub público confirmado, runners padrão de Actions gratuitos para repos públicos segundo https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax ; confirmar limites/sem custos antes de qualquer alternativa, não ativar billing. Usar os jobs Windows/Ubuntu/Playwright/FlaUI existentes. Não usar Actions para VM interativa permanente/fora de CI; hardware físico continua distinto.
- Windows Sandbox (https://learn.microsoft.com/pt-br/windows/security/application-security/application-isolation/windows-sandbox/windows-sandbox-configure-using-wsb-file): candidato local, edição e virtualização compatíveis; mapear somente pasta de artefato read-only, rede desativada inicialmente; não é benchmark físico. Aider (https://github.com/Aider-AI/aider) + Ollama local (https://github.com/Aider-AI/aider/blob/main/aider/website/docs/llms/ollama.md): candidato sem API paga, dependente de hardware e instalação; não executado. Cloudflare Quick Tunnel (https://developers.cloudflare.com/tunnel/get-started/quick-tunnels/): somente teste temporário de endpoint autorizado sem segredos, não produção/VM/desktop remoto, não aberto nesta sessão. Codex https://chatgpt.com/codex somente uso incluído; não executor confirmado. Superpowers instalado (catálogo), Context7 disponível para docs; perfis de auditoria já existem em .agents/agents, não são processos ativos. CodeRabbit instalado conforme memória anterior; revisão desta alteração não confirmada. GitHub MCP e Actions são os únicos executores externos confirmados para este lote. Não contratar serviços, não instalar novos agentes sem necessidade concreta, não reativar Railway/OpenHands. Links exatos enviados ao Go para VM/túnel não recuperados; não atribuir candidatos novos ao usuário.
- Automação Fila CI Lyravoxen existente ativa, verificada com último run concluído; prompt anterior limita-se ao candidato antigo #4042/#4043; atualizar escopo de monitoramento para novo lote somente após promoção, sem gerar escritor concorrente ou prometer atividade contínua ilimitada.
- Lote preparado: corrigir falso Ready por falha de histórico/biblioteca, registrar revisão, incluir gravação ausente no caminho de persistência existente; rollback de prévia em falha, respeitar validação para projeção automática, preservar opção manual. Não implementar círculo, prefixo incremental, conta ou acústica nova neste lote; não mudar layout, workflow, main, Equipe, Android/APK/DeX. Revisão estática; execução .NET local indisponível pelo conector, CI necessário. 
- Pré-voo: #4046 SUCCESS 7/7, quatro artefatos; HEAD antes do lote dce407bb1bfe3f407ee523524101067172f25e36; CI da branch sem execução ativa observada. Após CI terminal conferir gates e artefatos e corrigir causa real; próximo lote mapear prefixo incremental/relógio e providers com confiança; depois portabilidade segura.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "b443c3cb171e5f7e1ad7dfa926bca52b79cea20d",
  "run": {
    "id": 49200505653,
    "number": 4046,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "b443c3cb171e5f7e1ad7dfa926bca52b79cea20d",
    "run_id": 49200505653,
    "number": 4046
  },
  "objective": "Lote coeso: persistência verdadeira da letra/sincronia e revisão automática sem falso Pronta.",
  "cause": "GeminiLiveSync_Click ignora resultado de SaveLibrary e histórico; gravação ao vivo pode ser objeto fora da biblioteca; SaveAutomaticLyricsPreview também ignora falha e pode usar objeto destacado; discovery fresco Synced/Library com zero cues fica Ready; candidato provisório pode ser automaticamente projetado.",
  "existing_assets": [
    "SaveLibrary (retorna bool)",
    "PersistCurrentCues",
    "MarkLyricsRevision",
    "PersistGeminiCandidate",
    "SaveAutomaticLyricsPreview",
    "AiPreparationCoordinator",
    "GeminiCandidateProjectionPolicy"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/MainWindow.xaml.cs",
    "src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs",
    "src/Lyravoxen.Desktop/Services/AiPreparationCoordinator.cs",
    "tests/gemini_auto_sync_toggle_contract_tests.py"
  ],
  "tests": [
    {
      "name": "CI #4046",
      "action": "reuse",
      "reason": "7/7 e artefatos já verificados, sem rerun",
      "evidence": "49200505653"
    },
    {
      "name": "Contrato de persistência e revisão",
      "action": "targeted",
      "reason": "Verificar guardas de falha, biblioteca real, rollback, status e projeção automática sem revisão",
      "evidence": "tests/gemini_auto_sync_toggle_contract_tests.py"
    },
    {
      "name": "CI existente",
      "action": "ci-integration",
      "reason": "Novo SHA exige gates existentes; sem workflow duplicado",
      "evidence": ".github/workflows/windows-build.yml"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## 13/12/2026 — Ordem de produto: projeção progressiva, salvamento automático e conta multi-dispositivo

**Estado verificado:** Windows build [#4046](https://github.com/jabesguitar/Lyravoxen/actions/runs/49200505653), código b443c3cb171e5f7e1ad7dfa926bca52b79cea20d, completed/success, 7/7 jobs. Artefatos observados não expirados: x64 16712885739, portable 16712193121, installer 16711704764, checkpoint 16712169787. HEAD documental anterior e52a43cfb50bd37b7785039f723ce79f4d864beb. Não repetir #4046. Não confundir CI com validação musical real; marco 5/9 inalterado. Não reabrir benchmark/holdout/certificação pausados sem nova ordem.

### Requisitos explícitos do usuário
- Preparar automaticamente desde a chegada do link no Ao Vivo, Próxima Música ou Pedidos; começar antes do play sempre que possível, sem exigir marcação manual, sem atrasar playback por preparação integral. Prioridade Ao Vivo > Próxima Música > Pedidos; Gemini é opcional, motor híbrido transparente; manter demais ideias anteriores de sincronismo e Estúdio IA.
- Projetar cada bloco de 1–10 linhas (três é só exemplo) exatamente 1,0 s antes do início cantado da primeira palavra do bloco, segundo o relógio real da gravação; limitar início a zero quando necessário. Recalcular ao alterar tamanho dos blocos, seek/restart, troca de faixa e versão; preservar ocorrências e repetições legítimas, pausas e introduções. Não confundir linha individual com bloco.
- Consumir prefixo incremental suficientemente validado, não esperar conclusão integral; publicar snapshots monotônicos por gravação/revisão, sem trocar tempos já aprovados arbitrariamente. Validar identidade e evidência independente para cada bloco promovido; sem evidência, manter revisão/abstenção, não projetar conjectura. Nenhum contorno de trust, nenhuma simulação de áudio. Não interromper reprodução nem exibir letra errada quando o buffer de blocos válidos terminar; preservar controles de emergência.
- Botão IA circular existente representa progresso real da música relevante, independentemente do provedor; indeterminado quando não houver denominador real. Estados distintos para preparação, prefixo utilizável, processamento restante, validação final, persistência, conclusão, revisão/erro/cancelamento. Círculo cheio somente após todos os blocos validados e persistência local confirmada; upload separado, com pendência/erro próprios. Não apresentar 100% em falha de disco ou resultado parcial.
- Salvar automaticamente biblioteca, letra, cues, blocos, ocorrências, identidade composição/gravação/versão, fontes, confiança, versão de motor e revisões; reaproveitar somente correspondência validada, preservar revisão anterior e retomar trabalho interrompido sem promover resultado incompleto. Preservar também arquivos/projetos do Estúdio IA, repertórios/pastas, histórico, fundos e preferências portáveis, mídias autorizadas; separar preferências de hardware e segredos locais.
- Conta Lyravoxen autenticada por e-mail (ex.: Google ou fluxo de verificação equivalente); mesmo usuário em PC de casa e igreja deve receber biblioteca e arquivos privados sem refazer sincronismo. Login verificado, não mera string de e-mail; funcionamento offline, fila persistente, sincronização após reconexão e status independente. DeX/celular futuro com mesmo contrato, sem editar Android/APK/DeX agora.
- Exportação/importação de pacote portátil versionado, incluindo dados e mídias autorizadas; planilha/CSV opcional para inventário, não fonte de verdade. GitHub apenas código/memória de engenharia, nunca dados pessoais, letras/áudio sem licença ou chaves.

### Auditoria e decisão técnica (proposta, não implementação)
- Reutilizar AiPreparationCoordinator, AiPreparationStatusFeed, PreparationResultCache, CueTimeline e políticas de consenso/mapper existentes. #4046 trouxe status tipado, não comprova buffer incremental de produto nem círculo completo persistido. Auditar relógio e agrupamento antes de alterar XAML ou scheduler; manter controles e layout aprovados.
- Reutilizar LyricsCloudSyncService e MainWindow.LyricsCloudSync.cs: já transferem letra, cues, seções, ordem de ocorrências, ajustes e revisões; timer 40 s, pull/push por HTTPS/token compartilhado de Pedidos, cursor local, por VideoId não offline. Não é autenticação por conta nem sincronização de todos os arquivos. Isolar identidades de conta/workspace, cursores e filas por conta; não distribuir ADMIN_TOKEN como credencial de usuário. Reutilizar contrato de revisões com controle de concorrência, preservação de conflitos e upload idempotente, sem sobrescrever versão ativa durante culto.
- BackupService já cria ZIP local a partir de library.json, histórico, preferências, pedidos, fontes, Media e ProjectionBackgrounds; opção de pasta OneDrive. Ainda não cobre todos os perfis/cache/projetos. Auditar allowlist tanto na exportação quanto na restauração (hoje restauração verifica caminho sob root mas não limita tipos de arquivo permitidos), tamanho/hash/schema, staging e rollback; não transportar DPAPI, chaves, tokens, cookies, dados pessoais de pedidos sem opção/consentimento, executáveis ou modelos licenciados sem autorização. Nunca publicar backup no GitHub.
- Proposta local-first: manter armazenamento/backup atual e adaptar, não criar segundo motor nem escolher fornecedor obrigatório agora. Avaliar pasta privada de nuvem escolhida pelo usuário como opção de transporte; para login automático real, autenticação e armazenamento por usuário com isolamento servidor, quotas, revogação, exportação/remoção, TLS, consentimento e proteção de conflitos. Sem cobrança adicional, billing ou contratação. Se não houver infraestrutura gratuita adequada, entregar portabilidade local primeiro; não prometer nuvem ilimitada.
- Preparar por etapas: (1) mapear caminhos existentes para bloco, relógio, cache e persistência; (2) corrigir primeira lacuna comprovada com testes de prefixo e conclusão após save; (3) ampliar exportação segura e importação interoperável; (4) autenticação e sincronização privada reaproveitando infraestrutura existente, depois de verificação de custo/licença/segurança; (5) teste real de dois PCs e retomada offline. Não expandir fila artificialmente; manter Estúdio IA independente e prioridade de projeção.
- Aceite: blocos de 1, 3 e 10 linhas, início zero, pausas/repetições, seek, troca de vídeo, atraso de motor, cancelamento, erro de disco e recuperação; prefixo validado só, versão final durável e indicador verídico. Latência primeira projeção/total medidas em hardware real, sem promessa universal em segundos. Portabilidade: dois PCs com mesma conta, contas diferentes isoladas, concorrência/rede offline/reconexão/revogação, pacote corrompido, exclusão de segredos. CI sintético não substitui aceite real.
- Escopo: exclusivamente feature/ai-sync-original-left; main, Equipe, Android/APK/DeX intocados. Registro documental, sem mudança funcional, sem nova build por Markdown. Próximo código somente após pré-voo e lease do HEAD, um escritor e revisão de gates existentes.


## RETOMADA — #4046 / motor híbrido

- Último código publicado b443c3cb171e5f7e1ad7dfa926bca52b79cea20d, [#4046](https://github.com/jabesguitar/Lyravoxen/actions/runs/49200505653) in_progress, conclusão pendente. Último verde confirmado #4045 (49199200283, e7751ac4fd305312c1b4271d721192bf99d7cd5f) 7/7 e artefatos conferidos. #4046 espelho IA tipado; nenhuma alteração XAML. Não alegar que a rota acústica já está ativa em links.
- Auditoria adicional do código: MainWindow.AiStudioWorkspace.cs linhas 801–851 usa VocalPlaybackIncrementalSessionOrchestrator e gera evidência UNSIGNED; LocalAudioFingerprintService.ExtractTemporalChromaFrames já existe; AcousticAnchorCandidateProducer.ProduceFromAudioFilesWithCancellation já existe; VocalToInstrumentalAnchorMapper retorna MappedForReview/Blocked, CanApplyAutomatically=false, exige trust provider. Portanto, preservar contratos; próximo passo não é inventar outro motor: mapear entradas autorizadas de áudio e ativação de evidência independente, estabelecer confiança legítima e medir contra corpus autorizado. Cache/links sem áudio não provam versão ou tempos. Revisar logs #4046 antes de avançar; se verde, trabalhar nessa conexão e no benchmark, não repetir #4045. Se falhar, corrigir somente causa comprovada. Estúdio IA tem chat/anexos, ComfyUI e fila existentes; recursos criativos não são parte da cadeia de prova de sincronismo. Reutilizar antes de ampliar. PC fraco/forte e futuro DeX, sem alteração de DeX agora, sem billing.

## CHECKPOINT — #4045 verde; motor híbrido e espelho IA

- #4045 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49199200283) SUCCESS 7/7, código e7751ac4fd305312c1b4271d721192bf99d7cd5f, artefatos não expirados: x64 16711514786, portable 16712041926, installer 16711368400, checkpoint 16712086726. A fila antecipada Gemini foi integrada e passou em CI; não prova latência/acústica real. HEAD documental 1c6b37ca7d74ceb2d193650a2b6852ad704fd5cc. Candidato e80499590101b39e5f7179a2c658f82d4e53e8d0, sete paths revisados estaticamente, testes C# novos ainda não executados localmente; CI necessário. Espelho IA usa estados tipados da preparação, prioridades Ao Vivo > Próxima Música > Pedidos, separação descoberta/alinhamento e terminal/cancelamento. Mantém XAML, logo, botões e layout; barra indeterminada, sem percentual fictício.
- Ordem explícita do usuário: Gemini é especialista opcional, não motor principal; reconhecer composição e versão a partir de link, título, intérprete, compositor, melodia, harmonia, ritmo e referência fonética/vocal; instrumental sem voz, versões/covers, 12 tons, cortes, repetição, andamentos distintos; automatizar três entradas, sem exigir marcação manual, mostrar estado real no botão IA existente; antecipação de 1s, grupos 1–10 linhas. Projeção abstém em evidência ambígua, não inventa letra ou tempos. Preservar suporte a PC fraco/forte, preparar arquitetura portável para DeX futuro sem editar DeX agora. Plus para desenvolvimento, não licença API OpenAI embutida. Sem cobrança adicional ou downloads de IA offline não autorizados.
- Arquitetura escolhida: reutilizar AiPreparationCoordinator, AutonomousAlignmentOrchestrator, TechnologyEngineRegistry, HardwareCapabilityService, ChromaSubsequenceAligner, TempoWarpedChromaSubsequenceMatcher, PlaybackReferenceAlignmentService, VocalToInstrumentalAnchorMapper e política de consenso/trust. Hoje rota de links ainda dependente de Gemini para alinhamento antecipado; rota acústica existente diagnóstica/shadow, falta entrada de áudio autorizada, composição confiável de providers e evidência independente real. Não duplicar mapper nem contornar trust. Próxima tarefa: inventariar caminho autorizado para áudio local/referência, integrar evidência comparativa e cache por composição/gravação/revisão sob contrato existente; medir latência primeira letra e tempo total, cobertura, precisão de identidade, P50/P95, drift e falsos positivos. Meta de resposta em segundos é alvo a medir, não garantia.
- Pesquisa atual: Chromaprint https://github.com/acoustid/chromaprint (quase idênticos, não cover); MusicBrainz https://musicbrainz.org/doc/MusicBrainz_API (identidade obra/gravação/compositor, respeitar cota e licença); Essentia https://essentia.upf.edu/tutorial_similarity_cover.html (referência OTI/HPCP/local alignment; verificar licença antes de integração); Turbo-Lyrics https://github.com/LoggeL/turbo-lyrics e mVocalToolkit https://github.com/Megageorgio/mVocalToolkit (voz cantada, validar PT-BR/independência); ONNX Runtime https://onnxruntime.ai/docs/tutorials/mobile/ e XNNPACK https://onnxruntime.ai/docs/execution-providers/Xnnpack-ExecutionProvider.html (candidatos portáveis, quantização/benchmarks). Somente candidatos, sem novas dependências/downloads.
- Estúdio IA separado da projeção: reusar LocalChatRuntimeService e anexos/histórico, ComfyUiLocalService/JobStore; chat/arquivos primeiro, imagem/edição depois, vídeo e música criativa, agentes com sandbox e consentimento. llama.cpp https://github.com/ggml-org/llama.cpp (CPU/ARM Android); ComfyUI https://github.com/Comfy-Org/ComfyUI (workflows); ACE-Step https://github.com/ACE-Music/ACE-Step (música original; licença dos pesos à parte). Perfis de hardware, não incluir modelos pesados obrigatórios, priorizar projeção; CPU sem AVX2 usa apenas runtimes compatíveis comprovados; GPU forte habilita opcionalmente tarefas pesadas. Perfis ARM/DeX projetados, não portados. Sem gerar voz ou melodia como suposta evidência da música real. ChatGPT Plus não cobre API automaticamente (https://help.openai.com/en/articles/9039756-managing-billing-for-chatgpt-and-the-api-platform). Superpowers consultado; sem executor de subagentes confirmado. Não prometer processamento em background fora de CI.
- Marco 5/9 permanece. Exclusivamente Principal; main/Equipe/Android/APK/DeX intocados. Não reexecutar builds verdes nem cancelar CI. Registrar próximo run e retomar pelos gates.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "e7751ac4fd305312c1b4271d721192bf99d7cd5f",
  "run": {
    "id": 49199200283,
    "number": 4045,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "e7751ac4fd305312c1b4271d721192bf99d7cd5f",
    "run_id": 49199200283,
    "number": 4045
  },
  "objective": "Espelhar a preparação musical real no indicador IA existente sem depender do nome Gemini.",
  "cause": "PublishAiPreparationMessage ocultava/mostrava progresso por message.Contains(Gemini); estágios do alinhamento e descoberta sobrescreviam o status.",
  "existing_assets": [
    "AiPreparationStatusFeed",
    "AiPreparationCoordinator",
    "GeminiProgressText",
    "GeminiProgressBar",
    "GeminiLiveSyncButton",
    "TimelineTests"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs",
    "src/Lyravoxen.Desktop/MainWindow.xaml.cs",
    "src/Lyravoxen.Desktop/Services/AiPreparationCoordinator.cs",
    "src/Lyravoxen.Desktop/Services/AiPreparationStatusFeed.cs",
    "tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj",
    "tests/Lyravoxen.TimelineTests/Program.cs",
    "tests/gemini_auto_sync_toggle_contract_tests.py"
  ],
  "tests": [
    {
      "name": "CI #4045",
      "action": "reuse",
      "reason": "7/7 e artefatos confirmados, sem rerun.",
      "evidence": "49199200283"
    },
    {
      "name": "Seleção de progresso",
      "action": "targeted",
      "reason": "Prioridade e relevância, fases terminais, nova descoberta, isolamento entre gravações e resultado de fundo.",
      "evidence": "tests/Lyravoxen.TimelineTests/Program.cs"
    },
    {
      "name": "Contrato do indicador",
      "action": "targeted",
      "reason": "Status tipado, cancelamento e independência de provedor.",
      "evidence": "tests/gemini_auto_sync_toggle_contract_tests.py"
    },
    {
      "name": "CI existente",
      "action": "ci-integration",
      "reason": "Novo SHA exige gates existentes.",
      "evidence": "49199200283"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## RETOMADA IMEDIATA — #4045 em execução

- Último código publicado: e7751ac4fd305312c1b4271d721192bf99d7cd5f, branch exclusiva `feature/ai-sync-original-left`. [Run #4045](https://github.com/jabesguitar/Lyravoxen/actions/runs/49199200283), observado in_progress; resultado e artefatos ainda não confirmados. Último verde confirmado #4044, SHA b8fb4f1270403e6c51e562cf51930265143ca21f, 7/7. #4042 e #4043 também verdes 7/7.
- #4045 incorpora o candidato de alinhamento antecipado 99d7b2820797c83e239a21aeea26ba1686908c59 com nove paths de código/testes exatos sobre memória prévia 940fc1b84b6465c7eac99a09b93be9b7335a3ce2. Uma fila serial, três entradas; testes de dedup, prioridade e identidade, sem layout novo. Não declarar testes novos aprovados antes do run terminal.
- Ordem de retomada: consultar #4045 e todos os jobs, conferir artefatos e SHA; se falhar investigar log e corrigir causa específica; se verde verificar gaps reais de antecipação 1s, grupos 1–10 e repetição/ocorrências, planejar validação com gravações autorizadas; não repetir #4042–44. O teste de áudio real continua pendente (5/9). Não depender de automação indisponível nem prometer agentes não executados. Não ativar billing. Preservar todas as outras branches e interfaces.

## CHECKPOINT — #4044 verde / fila R5 de alinhamento compartilhado

- #4043 SUCCESS 7/7 (49197106688); #4044 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49197897615) SUCCESS terminal 7/7, código b8fb4f1270403e6c51e562cf51930265143ca21f; artefatos observados x64 16711730389, portable 16710763319, installer 16711452834, checkpoint 16710879300. Cache schema 3 preserva origem e flags/revisão; regressões passaram. Não declarar aceite acústico por CI.
- Próximo candidato revisado 99d7b2820797c83e239a21aeea26ba1686908c59, parent b8fb4f1270403e6c51e562cf51930265143ca21f, [pré-registro #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7685636266): prepara Gemini nas três entradas, estágio serial único, prioridade Ao Vivo > próxima > pedidos, chave exata por gravação/letra/evidência, dedup/cache em sessão, preempção, cancelamento com ownership, limite 20 prefetch por sessão, bloqueio offline/opt-in, pausa automática em 403/429. Background não altera timeline/biblioteca. Filtro de referência vocal rejeita playback e próprio ID. Mudança de label e ajuda, sem XAML/layout. Testes escritos e revisão estática; execução .NET local indisponível, CI necessário. API usa chave existente; gratuidade do projeto não garantida; não ativar billing/contratar serviço.
- Promover somente após conferir lease e diff de 9 paths. Após CI do lote, verificar resultados e artefatos antes de qualquer novo push; se falhar, corrigir apenas causa evidenciada. Se verde, priorizar aceite real e avaliar lacunas de latência/antecipação 1s, agrupamento 1–10, preservação de repetições. Marco 5/9 permanece por falta de áudio autorizado/medição real. Main/Equipe/Android/APK/DeX intocados. Sem executor de subagentes disponível; GitHub Actions executa jobs reais, não simular agentes. Automação consultada retornou 404; não depender dela.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "b8fb4f1270403e6c51e562cf51930265143ca21f",
  "run": {
    "id": 49197897615,
    "number": 4044,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "b8fb4f1270403e6c51e562cf51930265143ca21f",
    "run_id": 49197897615,
    "number": 4044
  },
  "objective": "Preparar alinhamento antecipado de próxima música e pedidos, reutilizando trabalho no Ao Vivo.",
  "cause": "As três entradas compartilhavam descoberta de letras, mas alinhamento Gemini começava somente ao entrar no Ao Vivo; referência vocal podia confundir playback e vídeo idêntico.",
  "existing_assets": [
    "AiPreparationCoordinator",
    "GeminiLyricsService",
    "YouTubeSungReferencePolicy",
    "GeminiCandidateProjectionPolicy",
    "OfflineTests",
    "gemini_auto_sync_toggle_contract_tests.py"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs",
    "src/Lyravoxen.Desktop/MainWindow.Help.cs",
    "src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs",
    "src/Lyravoxen.Desktop/MainWindow.xaml.cs",
    "src/Lyravoxen.Desktop/Services/AiPreparationCoordinator.cs",
    "src/Lyravoxen.Desktop/Services/GeminiPlaybackPreparationQueue.cs",
    "tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj",
    "tests/Lyravoxen.OfflineTests/Program.cs",
    "tests/gemini_auto_sync_toggle_contract_tests.py"
  ],
  "tests": [
    {
      "name": "CI #4044",
      "action": "reuse",
      "reason": "SUCCESS 7/7, sem rerun.",
      "evidence": "49197897615"
    },
    {
      "name": "Fila Gemini",
      "action": "targeted",
      "reason": "Dedup, cache, força manual, prioridade, cancelamento, identidade/revisão e descarte de gravação incorreta.",
      "evidence": "tests/Lyravoxen.OfflineTests/Program.cs"
    },
    {
      "name": "Contrato três entradas",
      "action": "targeted",
      "reason": "Guardas offline, opt-in, faixa e não mutação background.",
      "evidence": "tests/gemini_auto_sync_toggle_contract_tests.py"
    },
    {
      "name": "CI existente",
      "action": "ci-integration",
      "reason": "Novo SHA necessita gates existentes, sem execução duplicada.",
      "evidence": "49197897615"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## CHECKPOINT — #4043 e fila de identidade/revisão

- #4042 código 08e2b5d99b0833245fac10cb27d07129ab27e248 SUCCESS 7/7; artefatos x64 16710845278, portable 16710346742, instalador 16711005091. #4043 código 36aa8d65b845220ca42dd0e1b1bf803877889dd9, [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49197106688): completed, conclusão success, jobs cloud-worker-tests: success; Remote Control and public form (Playwright): success; Sync engine tests (ubuntu-24.04): success; Sync engine tests (windows-latest): success; build: success; Desktop UI smoke test (Principal / FlaUI): success; Problem-solver checkpoint and failure triage (Principal): success. Artefatos observados: Lyravoxen-Principal-Installer-Windows-x64 16711515696; Lyravoxen-Principal-Windows-x64 16711196302; Lyravoxen-Principal-CI-Checkpoint 16711082909; Lyravoxen-Principal-Windows-x64-portable 16710319352.
- #4043 integra candidato de isolamento de faixa previamente registrado (26f2a2b): try/catch abrange descoberta, guardas de operação/faixa/token, descarte de obsoletos antes da persistência, rechecagem do dispatch e limpeza. Mudanças exclusivamente MainWindow.xaml.cs e gemini_auto_sync_toggle_contract_tests.py. Não declarar aceite físico por CI.
- Candidato seguinte be408d1ab78c9fdceb95e91f56557562926c6f3b, parent 36aa8d65b845220ca42dd0e1b1bf803877889dd9, [issue #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7685431680): preserva SourceVideoId e todos os campos do LyricCue no coordenador/cache; schema 3 explícito invalida caches antigos, sem apagar biblioteca; não promove NeedsReview; testes roundtrip e fronteira. Diff 7 arquivos revisado estaticamente; sem .NET local. Gate anterior confirmado, lote apto à publicação após lease e revisão de paths.
- Auditoria da automação: consulta 404, não afirmar execução; usuário não quer depender de automação noturna. Superpowers skills de verificação, revisão e colaboração consultadas; Context7 acessível, busca System.Text.Json não retornou docs Microsoft exatas. Nenhum executor de subagentes foi encontrado nesta sessão. Não simular agentes. Trabalhar com conector e CI reais, sem custos extras.
- Próxima prioridade de produto, após este lote: alinhar antecipadamente em Próxima Música/Pedidos usando GeminiLyricsService existente e um único estágio de preparação compartilhada. Hoje ambos usam descoberta de letras e disparam alinhamento Gemini ao entrar no Ao Vivo. Não confundir descoberta com alinhamento. Reusar chave/opt-in existentes somente dentro de condições gratuitas verificáveis; respeitar modo offline, não disparar repetidamente por refresh, preservar faixa atual e tempos aprovados. Candidatos de referência vocal local devem passar pelo filtro YouTubeSungReferencePolicy e não reutilizar playback/mesmo VideoId. Validar caso de referência errada, mudança de faixa, chave/cota indisponível, deduplicação e revisão. Não duplicar engine. Implementação maior ainda não validada.
- Marco 5/9 inalterado; CI não comprova áudio real. Preservar Principal, main/Equipe/Android/APK/DeX intocados. Não contratar serviço pago nem cancelar builds. Próximo lote deve ser publicado somente com CI anterior verde e parent validado.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "36aa8d65b845220ca42dd0e1b1bf803877889dd9",
  "run": {
    "id": 49197106688,
    "number": 4043,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "36aa8d65b845220ca42dd0e1b1bf803877889dd9",
    "run_id": 49197106688,
    "number": 4043
  },
  "objective": "Preservar identidade e revisão na preparação compartilhada, cache e cópia de cues.",
  "cause": "SnapshotLibrary e FindLocalLibraryLyrics copiavam Seconds/Text sem metadata; cache schema 2 omitira SourceVideoId e flags. Comparação case-insensitive de VideoId permitia associação indevida.",
  "existing_assets": [
    "AiPreparationCoordinator",
    "LyricsPreviewService.FromSavedVideo",
    "PreparationResultCache",
    "TimelineTests",
    "ai_sync_ui_trust_boundary.py"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs",
    "src/Lyravoxen.Desktop/Services/AiPreparationCoordinator.cs",
    "src/Lyravoxen.Desktop/Services/LyricsPreviewService.cs",
    "src/Lyravoxen.Desktop/Services/PreparationResultCache.cs",
    "tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj",
    "tests/Lyravoxen.TimelineTests/Program.cs",
    "tests/ai_sync_ui_trust_boundary.py"
  ],
  "tests": [
    {
      "name": "R5 isolamento #4043",
      "action": "reuse",
      "reason": "Sete jobs verdes, não repetir manualmente.",
      "evidence": "49197106688"
    },
    {
      "name": "Cache roundtrip e schema",
      "action": "targeted",
      "reason": "Teste real em TimelineTests de origem, confiança, ocorrência, review, manual, isolamento por ID/modo e rejeição schema antigo/ausente.",
      "evidence": "tests/Lyravoxen.TimelineTests/Program.cs"
    },
    {
      "name": "CI Windows existente",
      "action": "ci-integration",
      "reason": "Novo SHA de código precisa dos gates já existentes.",
      "evidence": "49197106688"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## CHECKPOINT — #4042 aprovada / promoção do lote R5 de isolamento

- Branch exclusiva feature/ai-sync-original-left. SHA de código 08e2b5d99b0833245fac10cb27d07129ab27e248; [#4042](https://github.com/jabesguitar/Lyravoxen/actions/runs/49195704245) SUCCESS terminal 7/7: Playwright, Cloud Worker, Sync Ubuntu/Windows, Build, FlaUI, checkpoint. Artefatos conferidos e não expirados: x64 16710845278, Portable 16710346742, instalador 16711005091, checkpoint 16711110306. Consenso por ocorrência confirmado nos testes existentes; não equivale a sincronismo físico.
- HEAD documental observado 16105bc0c435bfd9e6b108a26dd9e453f475e860; comparação com o SHA verde confirma somente quatro arquivos Markdown modificados. Candidato pré-registrado 26f2a2b16128e2592cf0ff4f0eb05c78ed1adb69, parent 08e2b5d99b0833245fac10cb27d07129ab27e248, diff exclusivamente MainWindow.xaml.cs e gemini_auto_sync_toggle_contract_tests.py. Reaplicar os blobs exatos sobre HEAD atual, com lease, preservando memória. Nenhuma promoção feita neste registro prévio.
- Usuário reafirma não depender de automação noturna, continuar sem comandos repetidos e preparar o próximo lote durante CI. Tentativa de consultar automação retornou erro 404; não presumir que esteja executando. Não criar outra automação concorrente. Executor de subagentes ainda não confirmado. Um escritor, sem serviços pagos, sem cancelar runs, sem main/Equipe/Android/APK/DeX.
- Próxima auditoria: caminho de Próxima Música/Pedidos e reutilização real de preparação de playback sem projetar faixa errada. Preservar 5/9 até evidência acústica autorizada. Registrar cada SHA, run e bloqueio para retomada.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "08e2b5d99b0833245fac10cb27d07129ab27e248",
  "run": {
    "id": 49195704245,
    "number": 4042,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "08e2b5d99b0833245fac10cb27d07129ab27e248",
    "run_id": 49195704245,
    "number": 4042
  },
  "objective": "R5: isolar a operação Gemini do Ao Vivo contra mudança de faixa e falhas nas etapas anteriores ao alinhamento.",
  "cause": "No async void GeminiLiveSync_Click, awaits de metadados, letras e referência vocal estavam fora do try; status e persistência podiam pertencer a operação obsoleta. Dispatcher automático não revalidava a faixa/toggle.",
  "existing_assets": [
    "GeminiLiveSync_Click",
    "GeminiLyricsService",
    "AiPreparationCoordinator",
    "tests/gemini_auto_sync_toggle_contract_tests.py",
    "Issue #168, comentário 7685169435"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/MainWindow.xaml.cs",
    "tests/gemini_auto_sync_toggle_contract_tests.py"
  ],
  "tests": [
    {
      "name": "R5 consenso #4042",
      "action": "reuse",
      "reason": "Sete jobs verdes e artefatos publicados; sem rerun manual.",
      "evidence": "49195704245"
    },
    {
      "name": "Contrato Gemini auto-sync",
      "action": "targeted",
      "reason": "Cobertura de guardas, try/catch, descarte, limpeza e revalidação do disparo automático.",
      "evidence": "tests/gemini_auto_sync_toggle_contract_tests.py"
    },
    {
      "name": "CI Windows e gates existentes",
      "action": "ci-integration",
      "reason": "Novo SHA modifica o handler de produção; executar workflow padrão uma única vez.",
      "evidence": "49195704245"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## CHECKPOINT — #4042 e próximo lote pré-registrado — 13/12/2026 BRT

- #4041 / código `1ec764ef70303beb691e03c25b6ccee6b4c7bec1`: SUCCESS 7/7; artefatos x64 16710415065, portable 16709777050, installer 16710181724. R4 gate automatizado fechado; não repetir o mesmo teste manualmente.
- #4042 / código `08e2b5d99b0833245fac10cb27d07129ab27e248` / [run 49195704245](https://github.com/jabesguitar/Lyravoxen/actions/runs/49195704245): in_progress, conclusão pendente. Jobs observados: Remote Control and public form (Playwright): success; cloud-worker-tests: success; Sync engine tests (ubuntu-24.04): success; Sync engine tests (windows-latest): success; build: in_progress. R5 corrige consenso de linhas Gemini: referência ordenada 1:1, sem reutilização de ocorrência, cobertura integral das linhas esperadas para Pronta, tolerância máxima de 1,5s, validação finita e regressões no OfflineTests existente. T2 Revisar e preservação de cues aprovados inalterados. Não declarar aceite real por CI.
- Próximo lote já preparado: `26f2a2b16128e2592cf0ff4f0eb05c78ed1adb69` (parent `08e2b5d99b0833245fac10cb27d07129ab27e248`), [registro na issue #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7685169435). Corrige falhas/cancelamento antes do try no evento Gemini Ao Vivo e resultados obsoletos após awaits; revalida disparo automático, mantém modo manual e UI. Diff conferido: exclusivamente MainWindow.xaml.cs e gemini_auto_sync_toggle_contract_tests.py. Candidato não promovido nem compilado.
- Promoção: após #4042 terminal SUCCESS 7/7 e artefatos verificados, conferir HEAD atual, ausência de CI ativa e diff exclusivamente documental desde `08e2b5d99b0833245fac10cb27d07129ab27e248`; registrar pré-voo V2 com evidência real em docs antes do código. Reaplicar somente os dois blobs do candidato sobre HEAD atual com lease, sem sobrescrever documentos, e disparar um único workflow. Se falhar #4042 ou divergir código, parar a promoção e diagnosticar; não cancelar runs, não retestar sem justificativa.
- Usuário reafirma continuidade sem novos comandos, preparar fila enquanto CI roda e registrar todos os resultados para nova conversa. Sem automação de promoção por evento confirmada; GITHUB_TOKEN anteriormente retornou 403. Não afirmar execução futura instantânea. Manter um escritor, sem custo adicional, sem main/Equipe/Android/APK/DeX. Marco histórico 5/9 preservado; próxima evidência real precisa de referência vocal e instrumental autorizadas.

## CHECKPOINT OPERACIONAL — #4041 aprovado / fila contínua R5–R6

- [Windows build #4041](https://github.com/jabesguitar/Lyravoxen/actions/runs/49194636495), SHA `1ec764ef70303beb691e03c25b6ccee6b4c7bec1`: terminal SUCCESS, 7/7 jobs (Sync Windows/Ubuntu, Playwright, Worker, Build, FlaUI, checkpoint). R4 automatizado aprovado; aceite físico ainda pendente. Artefatos conferidos: x64 16710415065, portable 16709777050, instalador 16710181724, checkpoint 16710157069 (não expirados na consulta).
- Ordem expressa do usuário: preparar/pré-registrar próximo lote enquanto CI atual roda, sem cancelar builds nem pedir novo comando; preservar todos os SHAs/runs/resultados na memória para retomada. Reutilizar issue #168, fila existente, um escritor, lease e avanço condicional ao CI verde. Não reativar avanço via GITHUB_TOKEN que falhou 403, nem criar infraestrutura paga. Sem executor contínuo confirmado nesta conversa; fila preparada não equivale a avanço automático sem agente/ação executora.
- R5 primeiro: corrigir concordância Gemini por ocorrência ordenada 1:1; não aprovar candidato incompleto, inválido ou com desvio acima de 1,5 s. Manter política provisória Revisar T2 e não substituir tempos aprovados. Reutilizar política existente, testes OfflineTests, sem novo motor.
- R5 sequência: auditar cancelamento/obsolescência do Ao Vivo e integração real Próxima Música/Pedidos; preparar somente alterações comprovadas em lote separado, condicionado ao resultado R5. R6: gate integrado e Portable; teste real autorizado não é CI. Não inventar lote nem aumentar 5/9.
- Nenhuma alteração em main, Equipe, Android/APK/DeX; sem custo adicional. Pré-voo abaixo é registro anterior à implementação. Histórico preservado.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "1ec764ef70303beb691e03c25b6ccee6b4c7bec1",
  "run": {
    "id": 49194636495,
    "number": 4041,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "1ec764ef70303beb691e03c25b6ccee6b4c7bec1",
    "run_id": 49194636495,
    "number": 4041
  },
  "objective": "R5: corrigir concordância de linhas Gemini que reutiliza a mesma ocorrência de refrão como duas evidências.",
  "cause": "ValidateIndependent em GeminiLyricsService busca texto e tempo mais próximos sem consumir referência, e aceita 80% de matches para aprovar todos os cues, inclusive linhas sem confirmação. Caso analítico A@10, A@10.2, B@20 versus A@10, B@20.",
  "existing_assets": [
    "GeminiLyricsService.ValidateIndependent",
    "GeminiCandidateProjectionPolicy (já linked-source OfflineTests)",
    "AlignmentEngineConsensusService (WordCue diagnóstico; conceito 1:1 ordenado, sem converter palavras/linhas artificialmente)",
    "LyricCue.SourceLineIndex",
    "TestGeminiCandidateProjectionPolicy"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/Services/GeminiCandidateProjectionPolicy.cs",
    "src/Lyravoxen.Desktop/Services/GeminiLyricsService.cs",
    "tests/Lyravoxen.OfflineTests/Program.cs"
  ],
  "tests": [
    {
      "name": "R4 #4041",
      "action": "reuse",
      "reason": "7/7 já aprovados; nenhum rerun manual.",
      "evidence": "49194636495"
    },
    {
      "name": "Gemini independent agreement",
      "action": "targeted",
      "reason": "Adicionar casos positivos e negativos ao teste existente; repetição distinta, reutilização de referência, linha ausente, ordem, confiança e tolerância.",
      "evidence": "tests/Lyravoxen.OfflineTests/Program.cs: TestGeminiCandidateProjectionPolicy"
    },
    {
      "name": "Windows build gate",
      "action": "ci-integration",
      "reason": "Novo SHA muda política de produto; executar workflow existente uma vez.",
      "evidence": "49194636495"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## CHECKPOINT #4041 — R4 / auditoria do sincronismo

- SHA de código: `1ec764ef70303beb691e03c25b6ccee6b4c7bec1`. [#4041](https://github.com/jabesguitar/Lyravoxen/actions/runs/49194636495): in_progress, conclusão pendente; jobs observados: Remote Control and public form (Playwright): success; cloud-worker-tests: success; Sync engine tests (ubuntu-24.04): success; Sync engine tests (windows-latest): success; build: in_progress. Último verde integral anterior #4033. Não afirmar sucesso terminal ou liberar pacote sem verificar a execução completa.
- #4040: Build passou; FlaUI superou a asserção AiStudioReady e falhou procurando faixa da marca. Border não implementa AutomationPeer em WPF. #4041 troca apenas a busca por SidebarBrandLogo (ImageAutomationPeer), preserva a asserção geométrica e acrescenta diagnóstico individual. Nenhuma modificação visual, nenhum rerun manual do SHA defeituoso.
- Auditoria read-only do fluxo musical: MainWindow.xaml.cs chama GeminiLyricsService.AlignPlaybackAsync no Ao Vivo. MainWindow.NextLyrics.cs chama PrepareAiLyricsAsync com prioridade NextTrack e Request. AiPreparationCoordinator tem deduplicação e até dois workers; seu WorkerLoopAsync faz descoberta/cache/perfis de letra, não chama Gemini.AlignPlaybackAsync diretamente. Ainda é preciso confirmar todos os call sites restantes antes de concluir se o alinhamento acústico é disparado nas outras duas entradas. Busca ampla dos arquivos parciais atingiu limite da ferramenta; não presumir ausência.
- Achado reproduzível de código: GeminiLyricsService.ValidateIndependent busca a linha de referência mais próxima pelo texto sem consumir a ocorrência. Exemplo mínimo analítico: candidato A=10, A=10,2 e B=20; referência A=10 e B=20. A mesma ocorrência A pode ser contada duas vezes e o método pode declarar concordância. Isto é uma falha potencial de validação, não medição acústica executada. Já há AlignmentEngineConsensusService (LCS ordenado 1:1 para WordCue, diagnóstico sem promoção) e LyricOccurrenceIndexer (identidade textual); avaliar reuso antes de duplicar. Não alterar política T2 explicitamente registrada: provisório Revisar permitido em alta confiança, Pronta exige evidência independente, preservar cues aprovados. Caso de regressão necessário: mesma referência não deve validar duas ocorrências distintas; incluir sequência fora de ordem e repetição legítima, manter tolerância 1,5 s e proteção de tempos aprovados. Verificar projetos de teste/linked-source antes de editar. Não lançar lote concorrente enquanto #4041 estiver ativo.
- Marco funcional 5/9 inalterado: falta primeira execução real com áudio autorizado; nenhuma evidência criada artificialmente. Próxima ação após CI terminal: fechar R4 ou corrigir causa real; então confirmar lacuna de integração e validar primeiro playback com referência autorizada. Não abrir fase extra nem reexecutar testes aprovados sem alteração relevante.
- Sem custos, sem agentes externos iniciados e sem alterações nas branches protegidas. O usuário solicita continuidade até o limite da sessão: aproveitar a janela real, não simular atividade em segundo plano nem gastar chamadas/builds em espera artificial.

## CHECKPOINT R4 — #4040 terminal / correção focal do teste FlaUI

- HEAD documental observado: `2aad7db0619c37ce3f9dadc4a8e0818957094633`; SHA de código #4040: `6bf505b78e52b8a4df26de1e6d4673a3d2283d93`. [#4040](https://github.com/jabesguitar/Lyravoxen/actions/runs/49193294415) FAILURE terminal: 6 jobs passaram (incluindo Build e reporter); FlaUI falhou na busca por navegação/faixa da marca. A asserção AiStudioReady anterior foi superada. Não declarar aceite visual nem redistribuir como versão final.
- Causa provável confirmada pela documentação de WPF: Border não implementa AutomationPeer; o teste procura SidebarBrandingBand. Image e TabControl possuem peers; usar logo existente (topo coincide com topo da faixa: 38+14=52 DIP). Preservar verificação de geometria, adicionar diagnóstico individual e de retângulos. Não mudar layout nem app. Fonte: https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/ui-automation-of-a-wpf-custom-control .
- Último verde integral #4033. Nenhum rerun do SHA falho; próximo lote limitado ao teste FlaUI existente. Não criar novo marco; 5/9 permanece. Usuário pede avançar continuamente dentro da janela real de execução, sem gastar recursos em atividade artificial. Nenhuma tarefa externa alegada.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "6bf505b78e52b8a4df26de1e6d4673a3d2283d93",
  "run": {
    "id": 49193294415,
    "number": 4040,
    "status": "completed",
    "conclusion": "failure"
  },
  "last_green": {
    "sha": "74581540ef3feb4aee6cd2f01108c18641563e6a",
    "run_id": 49160517335,
    "number": 4033
  },
  "objective": "Fechar R4 corrigindo exclusivamente a referência UI Automation do teste de geometria da identidade visual.",
  "cause": "FlaUI job 151335326624 encontrou AiStudioReady, mas falhou ao localizar navegação ou SidebarBrandingBand. Microsoft documenta que Border não possui AutomationPeer; Image e TabControl possuem. Verificar ambos por ID individual.",
  "existing_assets": [
    "tests/Lyravoxen.DesktopUiSmokeTests/Program.cs",
    "src/Lyravoxen.Desktop/MainWindow.xaml: WorkspaceTabs, SidebarBrandLogo e ThemeToggleButton",
    "tests/continuity_guard.py",
    "https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/ui-automation-of-a-wpf-custom-control"
  ],
  "planned_paths": [
    "tests/Lyravoxen.DesktopUiSmokeTests/Program.cs"
  ],
  "tests": [
    {
      "name": "UIA R4 #4040",
      "action": "reuse",
      "reason": "A asserção AiStudioReady passou antes da falha de geometria; não repetir manualmente os cinco jobs verdes.",
      "evidence": "49193294415 / 151335326624"
    },
    {
      "name": "FlaUI geometria real",
      "action": "ci-integration",
      "reason": "Novo SHA deve validar navegação e logo acessível por ImageAutomationPeer, sem retirar a asserção de sobreposição. CI padrão roda demais gates automaticamente.",
      "evidence": "151335326624"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## CHECKPOINT — colaboração e Estúdio IA / #4040 — 13/12/2026

- Ordem do usuário: acelerar sincronismo, custo adicional zero, agentes/skills, memória permanente; prioridade Estúdio IA: chat com arquivos, imagem/edição, vídeo, música, agentes/programação. Não reconstruir a aba nem o aplicativo.
- HEAD de código observado: `6bf505b78e52b8a4df26de1e6d4673a3d2283d93`; [Windows #4040](https://github.com/jabesguitar/Lyravoxen/actions/runs/49193294415), status in_progress, conclusão pendente; jobs: Remote Control and public form (Playwright): success; Sync engine tests (windows-latest): success; cloud-worker-tests: success; Sync engine tests (ubuntu-24.04): success; build: in_progress. Não alegar conclusão além do observado; sem novo push de código nesta rodada. Último verde anterior confirmado: #4033, `74581540ef3feb4aee6cd2f01108c18641563e6a`, 7/7. #4039 falhou MC3072; correção e Continuity Guard V2 publicados em #4040.
- Superpowers e Context7 conectados pelo usuário; referências públicas consultadas. Chamadas específicas/executor de subagentes ainda não expostos nesta sessão. Codex/Aider e quatro perfis existentes são caminhos de delegação, não sessões em execução. Tarefa Codex read-only preparada em AGENTS.md. Nenhum custo adicional contratado.
- Inventário confirmado: MainWindow.AiStudioWorkspace, LocalChatRuntimeService (llama.cpp + Qwen3 0.6B GGUF), AiStudioAttachmentStore, AiStudioTextAttachmentReader, ComfyUiLocalService, AiStudioJobStore, AiEngineUpdateCatalogService, AiPreparationCoordinator, TurboLyricsLocalService, PlaybackReferenceAlignmentService, VocalPlaybackIncrementalSessionOrchestrator e mapper. Reutilizar e validar; não duplicar.
- Marco funcional histórico 5/9: 6 exige pares PT-BR vocal/instrumental autorizados, anotação independente/adjudicação e execução real; faltam evidências e runtime/trust legítimo quando exigido. 7–9 exigem calibração/holdout, hardware físico, aceite. Não inventar avanço. Ordem anterior de pausar certificação/benchmark preservada; pedido atual é acelerar entrega real, não reabrir testes sintéticos. Próximo passo: concluir R4, testar Portable no hardware real e preparar primeira faixa autorizada com vocal e playback correspondentes, aproveitando intake e harness existentes. Um piloto não equivale ao gate de três músicas.
- Documentação apenas, sem novo CI pela regra paths-ignore de Markdown. Atualizar checkpoint terminal e artefatos quando observados; registro de pré-voo V2 anterior preservado.

> Antes de continuar, leia `AGENTS.md` (protocolo anti-erro V2). Este checkpoint substitui somente os estados operacionais antigos; histórico preservado.

## CHECKPOINT OPERACIONAL — R4 / PROTOCOLO ANTI-ERRO V2 — 13/12/2026

- Branch exclusiva: `feature/ai-sync-original-left`. HEAD de código observado antes desta atualização: `744ac43f7a59968cfc8686626385cb44174a8a33`.
- Última validação verde: [#4033](https://github.com/jabesguitar/Lyravoxen/actions/runs/49160517335), SHA `74581540ef3feb4aee6cd2f01108c18641563e6a`, SUCCESS 7/7. Artefatos portable 16696011501, installer 16696510073, x64 16695782236.
- Último run: [#4039](https://github.com/jabesguitar/Lyravoxen/actions/runs/49192318329), terminal FAILURE; quatro jobs de produto verdes, Build falhou MC3072 no `MainWindow.xaml` linha 952 (`Selected` não reconhecido); FlaUI pulado; reporter passou. Log job 151330596932. Não reexecutar o SHA defeituoso.
- O lote R4 preparado foi publicado; corrigir somente o wiring do Estúdio IA usando o `WorkspaceTabs_SelectionChanged` existente, sem modificar a lógica da Bíblia nem estilos/posições. Preservar o novo FlaUI de R4. Fortalecer o guard já existente com registro de pré-voo, verificação estrutural e regressões negativas. Alterações planejadas, **ainda não implementadas** neste registro.
- Protocolo V2: inventário/reuso, evidência de testes, análise de causa-raiz, lease/CI, um escritor, critérios de aceite, pesquisa proativa e proteção de escopo. Sem agentes externos alegados, serviços pagos ou novos marcos. Contagem histórica 5/9, benchmark/holdout/certificação pausados por ordem de produto mais recente; foco no fluxo automático e recuperação R4. Não alterar main/Equipe/Android/APK/DeX. Próxima ação: correção pontual + guard, CI novo SHA e aceite do Portable somente após gates pertinentes.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "744ac43f7a59968cfc8686626385cb44174a8a33",
  "run": {
    "id": 49192318329,
    "number": 4039,
    "status": "completed",
    "conclusion": "failure"
  },
  "last_green": {
    "sha": "74581540ef3feb4aee6cd2f01108c18641563e6a",
    "run_id": 49160517335,
    "number": 4033
  },
  "objective": "Corrigir a causa raiz do R4 e fortalecer o protocolo anti-retrabalho existente, sem abrir novo marco funcional.",
  "cause": "MC3072 no MainWindow.xaml, evento Selected não reconhecido. Job Build 151330596932; FlaUI não executado.",
  "existing_assets": [
    "AGENTS.md",
    "tests/continuity_guard.py",
    ".github/workflows/windows-build.yml",
    "tools/solution-scout/record_ci_checkpoint.py",
    "MainWindow.QuickBible.cs: WorkspaceTabs_SelectionChanged",
    "MainWindow.AiStudioWorkspace.cs: OpenAiStudioWorkspace",
    "FlaUI: AiStudioReady"
  ],
  "planned_paths": [
    "tests/continuity_guard.py",
    "src/Lyravoxen.Desktop/MainWindow.xaml",
    "src/Lyravoxen.Desktop/MainWindow.QuickBible.cs",
    "src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs"
  ],
  "tests": [
    {
      "name": "Quatro jobs de produto do #4039",
      "action": "reuse",
      "reason": "Sync Windows/Ubuntu, Playwright e Cloud Worker já passaram no SHA anterior; não disparar reruns manuais.",
      "evidence": "49192318329"
    },
    {
      "name": "Continuity Guard",
      "action": "targeted",
      "reason": "Regressão do verificador e validação de registro estrutural.",
      "evidence": "tests/continuity_guard.py"
    },
    {
      "name": "Build Windows e FlaUI",
      "action": "ci-integration",
      "reason": "Novo SHA corrige MC3072; FlaUI foi pulado no #4039. Workflow consolidado existente é o gate; demais jobs automáticos podem repetir por dependência do novo SHA.",
      "evidence": "49192318329"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## CHECKPOINT OPERACIONAL — 13/12/2026 — Windows build #3942

- Branch Principal: `feature/ai-sync-original-left`; último SHA de código validado `14945643af0171c5b921b1efda26a312fc30ada0`.
- Windows build #3942 / run `49049043293`: COMPLETED / SUCCESS, **6/6 jobs** (Cloud Worker, Playwright, Sync Windows, Sync Ubuntu, Build Windows Principal e FlaUI Principal). [Actions #3942](https://github.com/jabesguitar/Lyravoxen/actions/runs/49049043293).
- #3942 completa o cancelamento 14D.1.3: além de rejeitar cancelamento antes da amostragem e depois do delegate, agora verifica o token imediatamente antes de retornar a telemetria. Um terceiro teste cancela o token durante a coleta do PID/telemetria e confirma que o resultado é descartado. Os três cenários passaram no OfflineTests Linux e Windows.
- Artefatos #3942 verificados: Windows x64 `16648014287`; portable ZIP `16648563373`; instalador `16648826248`.
- #3941 (`1cfc7ee3b5802888f6bb14c65898ddffc0e4f105`) SUCCESS 6/6; #3940 (`b51532dfc53c882523c1405a11fda5b0b9905c41`) SUCCESS 6/6. As correções de benchmark/telemetria estão cobertas por regressões, mas não equivalem a medições físicas.
- Contagem funcional continua **5/9 (55,56%)**, score acústico **92/100**. Execução 6 requer corpus PT-BR real autorizado; 7 calibração/holdout real; 8 benchmark físico Intel i5/Xeon; 9 aceite Principal/Holyrics.
- Trust fail-closed, mapper review-only e shadow-only preservados. Nenhuma alteração em `main`, Equipe, Android/APK/DeX ou layouts.

---

## CHECKPOINT OPERACIONAL — 13/12/2026 — builds #3940 e #3941

- Branch autorizada: `feature/ai-sync-original-left` (Principal). HEAD de código validado: `1cfc7ee3b5802888f6bb14c65898ddffc0e4f105`.
- Windows build #3941 / run `49048353648`: COMPLETED / SUCCESS, **6/6 jobs**. Jobs: Cloud Worker/OfflineTests, Playwright, Sync Windows, Sync Ubuntu, Build Windows Principal e Desktop UI smoke/FlaUI. Artefatos: Windows x64 `16648481193`; portable ZIP `16647439498`; instalador `16648477341`. [Actions #3941](https://github.com/jabesguitar/Lyravoxen/actions/runs/49048353648).
- Lote #3941: `1cfc7ee3b5802888f6bb14c65898ddffc0e4f105` — `HardwareBenchmarkExecutionService.MeasureAsync` agora respeita cancelamento antes da amostragem e depois do delegate, antes de publicar telemetria. Dois testes regressivos passaram no OfflineTests Linux e Windows: cancelamento prévio impede a execução; cancelamento após o delegate descarta o resultado.
- Lote #3940: `b51532dfc53c882523c1405a11fda5b0b9905c41` — identidade de anotador e adjudicador no benchmark comparada sem distinção de maiúsculas/minúsculas. Dois testes regressivos passaram; Windows build #3940 / run `49047703202`, SUCCESS 6/6. Artefatos: Windows x64 `16648241995`; portable `16648251950`; instalador `16648680200`. [Actions #3940](https://github.com/jabesguitar/Lyravoxen/actions/runs/49047703202).
- **Contagem funcional permanece 5/9 (55,56%)**, score acústico **92/100**. #3940 e #3941 são correções de suporte/robustez; não são prova acústica nem fecham os marcos 6–9.
- 6/9 ainda depende de três pares reais PT-BR vocal/instrumental autorizados, letras, evidência de direitos/consentimento, duas anotações independentes, adjudicação e holdout. 7/9 depende de medições reais e holdout congelado. 8/9 depende de benchmark físico nos Intel i5 e Xeon. 9/9 depende de aceite real Principal/Holyrics.
- Nenhuma alteração em `main`, Equipe, Android/APK/DeX, layouts ou projeção. Trust fail-closed, mapper review-only e shadow-only preservados.
- Próxima ação operacional: usar o build #3941 para teste físico no i5/Xeon e aceite Principal/Holyrics quando o usuário executar; importar corpus autorizado pelo intake privado antes de declarar 6/9 ou 7/9.

---

# Lyravoxen — estado autoritativo de retomada
Atualizado em 13/12/2026 após verificação direta do GitHub Actions.

## CHECKPOINT OPERACIONAL — 13/12/2026 (HEAD 999ee5da75de90d1c87e9faee82f09cbe9ffd37f)

- Windows build #3939 / run `49045647190`: **COMPLETED / SUCCESS, 6/6 jobs**, SHA `999ee5da75de90d1c87e9faee82f09cbe9ffd37f`. Jobs: Cloud Worker/OfflineTests, Playwright, Sync Engine Windows, Sync Engine Ubuntu, Build Windows Principal e Desktop UI smoke/FlaUI.
- Artefatos Principal: Windows x64 `16646573385`; portable ZIP `16647430919`; instalador `16646768584`. Os três foram publicados e a etapa `Verify three published release artifacts` passou.
- O intake PT-BR foi endurecido: exige data de autorização ISO válida e não expirada, recording_id único, múltiplos casos por split, hashes distintos de vocal/instrumental, três anotadores/conteúdos distintos por gravação e CSV estrito (cabeçalho exato/sem duplicatas, número exato de colunas por linha, aspas válidas). Regressões positivas/negativas passaram no #3939.
- Histórico corretivo: #3936 detectou indevida comparação de hashes de anotação entre gravações; a regra foi restringida ao caso individual. #3938 detectou fixtures de CSV com escapes de newline duplos; os fixtures foram corrigidos em `999ee5da75de90d1c87e9faee82f09cbe9ffd37f`. #3939 validou o resultado final em todos os gates e build.
- Execução de engenharia desta rodada não altera o contador funcional: **5/9 (55,56%)**. Execução 6 ainda requer três pares reais PT-BR vocal/instrumental com autorização e anotações independentes/adjudicação/holdout. Execução 7 depende de dados reais; 8 exige benchmark físico Intel i5/Xeon; 9 exige aceite real Principal/Holyrics.
- Score acústico permanece **92/100**. CI, fixtures e intake não são prova de sincronismo acústico real. Trust fail-closed, mapper review-only e shadow-only preservados. Não alterar `main`, Equipe, Android/APK/DeX ou layouts.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/49045647190

---


Atualizado em 12/12/2026 após verificação direta do GitHub Actions.

## ESTADO REAL ATUAL — 12/12/2026 (prevalece sobre os registros históricos abaixo)

- Branch Principal: `feature/ai-sync-original-left`; último código funcional validado `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`; Windows build #3932 / run `49041425508`, SUCCESS 6/6.
- Baseline 1–5/9 concluído: #3925 `49037683517` SHA `b41affb0e985b99732a593497a3d56677ed76aab`; #3929 `49039392877` SHA `04bf97111eb2fe51d1058f98234cac79be954bf4`; #3930 `49040118408` SHA `291dae0d7ca7fc1a49cbbfbb416d91a991e128dc`; #3931 `49040755164` SHA `7076df637aa8e551bfb659d4ca96c690859d41f3`; #3932 `49041425508` SHA `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`. Todos SUCCESS terminal, 6/6.
- 6/9: primeiro alinhamento real com corpus PT-BR autorizado. Busca na Library desta conta não encontrou arquivos WAV/MP3/FLAC/M4A/OGG. CoVox não tem instrumental pareado e é CC BY-NC-SA não comercial; MSingers tem stems corais, mas licença e correspondência instrumental não confirmadas; Team BRAPA Public Corpus está listado com Custom ToS e precisa de contato/termos. Não baixar nem assumir licença.
- 7/9: calibração/holdout; 8/9: testes físicos Intel i5 e Xeon; 9/9: aceite Principal/Holyrics. Dependem de 6/9 e/ou hardware físico.
- Diagnóstico UI já chama `VocalPlaybackIncrementalSessionOrchestrator` e produz candidatos unsigned. Mapper assinado e composição mVocalToolkit permanecem fail-closed até manifesto/signer e trust anchor legítimos provisionados.
- Score 92/100 inalterado. Nenhuma fixture/CI conta como prova acústica. Não alterar o total nove nem declarar 6/9 sem gravações, permissões e anotações reais.
- Issue #162 contém o registro da busca e dos candidatos. Próxima ação útil: solicitar/obter três pares vocal+instrumental autorizados e preparar o intake privado; sem esse material, a execução 6 não pode ser concluída honestamente.


## Fonte de verdade e limites
- Repositório: `jabesguitar/Lyravoxen`.
- Branch exclusiva autorizada: `feature/ai-sync-original-left` (Principal).
- Não alterar `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX, layouts, player, timeline/cues ativos ou projeção nesta frente.
- GitHub é a fonte de verdade. Este arquivo é o resumo operacional compacto; `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e a fila preservam o histórico cronológico.
- CI e fixtures não demonstram sincronismo musical real. Score oficial continua 92/100; não alterar sem corpus autorizado, anotações independentes, adjudicação e holdout.

## Último estado verificado
- Último commit funcional validado: `0d0369e6b3c8f833b82019e496b6d2fe2304fb15` — diagnósticos por ocorrência.
- Windows build #3932, run `49041425508`: COMPLETED / SUCCESS, seis jobs SUCCESS. Execuções baseline 1–5/9 concluídas; execução 6 depende de corpus PT-BR vocal/instrumental autorizado. Execuções 7–9 aguardam primeiro alinhamento real, calibração/holdout, hardware Intel i5/Xeon e aceite Principal/Holyrics.
- HEAD documental de referência antes desta atualização: `789418339f04ab5b63c20ddc7a55303cd54332b6`.
- Jobs confirmados: Cloud Worker/OfflineTests, Sync Engine Windows, Sync Engine Ubuntu, Playwright, Windows build (offline tests, Qwen3 local, Rust, empacotamento e três artefatos) e Desktop UI smoke/FlaUI Principal.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/49034048325

## Diagnóstico de atraso e retrabalho — fatos observados
1. O lote 14B.1a substituiu inadvertidamente `TestAuthorizedSingingCorpusManifest(root)` ao registrar o novo teste. #3919 falhou no Cloud Worker/OfflineTests porque o fixture `authorized-corpus/manifest.json` não foi criado; Build Windows e FlaUI foram pulados por dependência do gate.
2. A correção mínima restaurou a chamada antiga junto às novas chamadas; commit `82c90f7...`; #3920 passou 6/6. Esse retrabalho era evitável por revisão de diff e preservação explícita dos testes legados.
3. A primeira pré-auditoria 14B.2 declarou que não havia extrator PCM→features. A inspeção posterior localizou `LocalAudioFingerprintService.ExtractTemporalChromaFrames`, que já faz extração temporal de chroma em blocos, timestamps derivados de sampleFrame/sampleRate, cancelamento e limite de 24.000 frames. A conclusão inicial estava incorreta e foi corrigida; não criar extrator duplicado.
4. A documentação operacional estava desatualizada: arquivos de retomada/memória têm histórico muito extenso e repetitivo; a fila e a issue #162 ainda continham estados antigos de #3916/#3919. Isso dificultava distinguir plano histórico de estado corrente.
5. A fila mistura vários gates independentes: integração do motor, ground truth, trust anchor, corpus autorizado, hardware físico i5/Xeon, ComfyUI local e aceite Holyrics. Parte depende de recursos externos e não pode ser concluída só por CI. O escopo efetivo cresceu além de um lote de um dia; isso deveria ter sido explicitado com marcos e bloqueios, em vez de parecer uma tarefa única quase concluída.

## 14B.1a — situação
- Contrato isolado schema v1 + codec/validador: `0226a40dd9f9320a64e6ad3d45b16f0814e115d0`.
- Inclusão no OfflineTests: `8bad9185851cdf4c1af0bf70975855d6d0835810`.
- Casos positivos/negativos: `b1a9b1c926c1054607d106a51b4b8c8147803f4b`.
- Fixture legado restaurado: `82c90f7c1f20afb1befdeb5d499d04fb25aa3286`.
- Estado: contrato e testes validados pelo #3920; permanece isolado, sem integração opt-in ao manifesto e sem uso pelo mapper.

## 14B.2 — próximo trabalho técnico
- Reutilizar `LocalAudioFingerprintService.ExtractTemporalChromaFrames`; não duplicar extração cromática.
- Orquestrador já limita playback a `TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames` (4096), mas não verifica limite explícito equivalente para frames vocais antes de `ComputeSequenceProvenance` alocar o array canônico.
- Próxima mudança segura: rejeitar sequência vocal acima de 24.000 frames antes de calcular proveniência; adicionar teste de regressão com coleção contadora preguiçosa para provar rejeição antes de enumerar/copiar conteúdo. Preservar playback 4096, candidate-only/NeedsReview e cancelamento.
- Antes de editar, localizar o harness de testes correto e verificar todos os call sites; publicar um SHA e aguardar CI terminal antes do próximo push.
- Depois: 14B.1b (integração opt-in/hash físico de anotação) somente após confirmar ordem segura; 14B.3 métricas; 14B.4 corpus autorizado. Não misturar com trust/host/UI.

## Bloqueios externos que não devem ser mascarados
- 14A: trust anchor/signer de produção legítimo provisionado pelo host.
- 14E: gravações PT-BR autorizadas, letra correspondente, duas anotações independentes, adjudicação e holdout.
- 14D: benchmark físico Intel i5 e Xeon.
- 14F: aceite real playback/seek/restart/projeção/Holyrics.
- FIO-3: runtime e modelos ComfyUI reais acessíveis localmente.
Sem esses recursos, registrar bloqueio objetivo; não simular aceite.

## Regra de continuidade
Em cada checkpoint, atualizar este resumo compacto e a issue #162 com SHA, run, jobs, resultado, falhas/correções e próxima ação. Arquivos históricos não devem ser tratados como estado corrente. Não empilhar pushes na mesma branch enquanto o workflow serializado estiver ativo; usar auditoria read-only em paralelo e só avançar o SHA após terminal.


## Atualização de execução — 14B.2 (12/12/2026)
- Código publicado em três commits sequenciais (não validados ainda): `878db2b0b7267c713eb5cfeb3d9ff6b4fb2f4e92` (limite público compartilhado de 24.000 frames), `f494f2945b2757b6c1d0ed255ed3fcb3b45f4c4b` (rejeição vocal antes da proveniência), `68437bad0af7528e61a412f7819a248e28a6cf0d` (teste CountOnlyReadOnlyList que não permite enumeração/indexação).
- CI #3921 / run `49035001762` / SHA `878db2b...`: IN_PROGRESS; Sync Windows e Playwright/Cloud Worker em andamento, Sync Ubuntu SUCCESS.
- CI #3922 / run `49035005805` / SHA `f494f29...`: CANCELLED quando novo push substituiu a execução pendente.
- CI #3923 / run `49035009266` / SHA `68437ba...`: PENDING, ainda sem jobs. Não afirmar validação do lote até o run terminal.
- A sequência de três pushes deveria ter sido agrupada em um commit. Isso gerou cancelamento evitável e foi registrado na issue #162; não publicar mais código até #3921 e #3923 ficarem terminais.
- Auditoria read-only adicional de 14B.1a: `ValidatePairs` ordena por SourceTimeSeconds antes de verificar monotonicidade, podendo mascarar anotação recebida fora de ordem. Corrigir com teste negativo. O contrato compara hash informado pelo chamador, não calcula bytes; loader 14B.1b deve primeiro executar o manifesto validador (que já calcula SHA-256 físico), ler o JSON, vincular hash exato e derivar duração com `WaveAudioMetadataReader`.
- Próxima ação: concluir #3921/#3923, corrigir falhas se houver; depois corrigir ordem de entrada do ground truth e implementar loader opt-in 14B.1b reutilizando validador/metadata reader existentes.
- Issue #162 comentários de auditoria/execução: `7661211239`, `7661221303`, `7661225162`, `7661229889`.


## Regra permanente anti-retrabalho (AGENTS.md)
- Antes de cada retomada, consultar este resumo, branch HEAD, último SHA verde, runs/jobs/logs, fila, retomada/memória e issue #162.
- Não repetir teste/lote/build já aprovado sem mudança relevante ou justificativa registrada.
- Verificar projetos consumidores e inclusões explícitas de arquivos antes de referenciar tipos compartilhados; preservar fixtures e chamadas legadas.
- Agrupar alterações dependentes em um único commit; aguardar CI terminal antes de novo push na mesma branch.
- Revisar diff completo, logs e chamadas de testes; atualizar este arquivo, fila e issue em cada checkpoint.
- Se uma ordem puder atrasar ou invalidar o trabalho, alertar em destaque e propor caminho seguro sem transferir decisão técnica rotineira ao usuário.

## Falha #3923 e correção publicada
- #3923 / run `49035009266` / SHA `68437bad0af7528e61a412f7819a248e28a6cf0d`: FAILURE no job Windows build, etapa `Test cue timeline`. Erro exato: `CS0103 LocalAudioFingerprintService does not exist` no orquestrador e no teste TimelineTests; o projeto TimelineTests não inclui/compila esse serviço. Sync Windows, Sync Ubuntu, Cloud Worker e Playwright passaram.
- #3921 / run `49035001762` / SHA `878db2b0b7267c713eb5cfeb3d9ff6b4fb2f4e92`: SUCCESS para a alteração do orçamento compartilhado.
- Correção raiz: mover `MaxTemporalFeatureFrames = 24000` para `TempoWarpedChromaSubsequenceMatcher`, já compilado pelos projetos relevantes; `LocalAudioFingerprintService`, orquestrador e teste passam a referenciar a constante nessa classe. Não adicionar dependência do serviço de fingerprint ao projeto TimelineTests.
- Correção agrupada publicada em `29f5bdb39e157038d03595998e779cafc84fba79`; CI #3924 / `49036195904` valida esse SHA e estava QUEUED na última consulta. #3923 não deve ser repetido; aguardar #3924 terminal.

## 12/12/2026 — regra anti-retrabalho obrigatória e checkpoint #3924
- Regra permanente completa em `AGENTS.md`: antes de toda retomada/compilação, conferir branch HEAD, último SHA efetivamente verde, Actions recentes, jobs/logs, estado compacto, fila, retomada/memória e issue #162. Não repetir testes/lotes/builds aprovados sem mudança relevante e justificativa. Conferir call sites, projetos consumidores, `Compile Include`, fixtures e diff. Não substituir chamadas legadas. Agrupar mudanças dependentes em um commit. Aguardar CI terminal. Atualizar todos os registros. Alertar em destaque se alguma ordem puder atrasar/invalidar o trabalho.
- Erros explicitamente proibidos: regressão de teste legado; afirmar sucesso antes de terminal/jobs; push fragmentado que cancela runs; declarar componente ausente sem pesquisar; referenciar tipo fora do projeto consumidor; repetir teste verde sem motivo; perder SHA/run de retomada.
- #3923 / run `49035009266` falhou na etapa Windows `Test cue timeline` por CS0103: `LocalAudioFingerprintService` não existe no projeto TimelineTests. Sync Windows, Sync Ubuntu, Cloud Worker e Playwright passaram. Causa: o projeto consumidor não inclui o serviço.
- Correção raiz agrupada no commit `29f5bdb39e157038d03595998e779cafc84fba79`: orçamento 24.000 transferido para `TempoWarpedChromaSubsequenceMatcher`, já compilado pelo TimelineTests; extractor, orquestrador e teste usam a mesma constante. Não foi adicionada referência ao serviço ausente.
- CI #3924 / run `49036195904` valida o SHA `29f5bdb39e157038d03595998e779cafc84fba79`; estado inicial QUEUED. Não declarar aprovação até resultado terminal e inspeção de jobs/logs.
- Correção de processo: as mudanças de código e os registros técnicos do checkpoint foram agrupados em um commit único de código; o comentário da issue #162 registra a falha, a causa e o run novo.
- Próxima ação: consultar #3924 sem reenviar testes anteriores. Se falhar, ler logs e corrigir a causa raiz; se passar, prosseguir para a falha conhecida de ordenação dos pares do ground truth e depois integração opt-in 14B.1b, uma mudança agrupada por run.


## 12/12/2026 — CI #3924 terminal e auditoria 14B.1a
- Windows build #3924 / run `49036195904` / SHA de código `29f5bdb39e157038d03595998e779cafc84fba79`: COMPLETED / SUCCESS, 6/6 jobs. Sync Engine Windows/Ubuntu, Cloud Worker, Playwright, Windows build e Desktop UI smoke/FlaUI Principal passaram.
- Logs examinados: o job Windows executou `dotnet run --project tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj -c Release` sem erro; build/installer concluídos e três artefatos publicados (Windows x64, portable ZIP e installer); FlaUI passou.
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/49036195904
- HEAD documental anterior na branch: `7e0405834c1e21bd9a852868103ccb3aa956cd61`; esse SHA contém apenas `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md` e este resumo. #3924 validou especificamente o SHA de código `29f5bdb...`.
- Auditoria confirmou que `VocalInstrumentalGroundTruthContract.ValidatePairs` ainda ordena por `SourceTimeSeconds` antes de validar. Falta regressão para entrada serializada com source `[1, 3, 2]` e target `[1.2, 3.4, 2.3]`, caso que a ordenação prévia pode mascarar. Próxima alteração: preservar ordem de entrada e adicionar somente esse caso negativo, sem repetir os demais testes já verdes.
- 14B.1b permanece pendente: loader opt-in deve chamar o manifesto validator (hash físico já existente), ler JSON estrito e derivar durações com `WaveAudioMetadataReader`; não duplicar validador.
- Score acústico oficial permanece 92/100. CI verde não valida sincronismo musical real. Permanecem bloqueios de corpus PT-BR autorizado/adjudicado/holdout, trust anchor legítimo, benchmark físico i5/Xeon e aceite playback/Holyrics.
- Issue #162 checkpoint: comentário `7661527849`.


## 12/12/2026 — contagem consolidada de execuções restantes (baseline fechado)
Definição: uma execução = um lote de engenharia coerente, publicado em um único commit de código, com CI terminal e revisão dos logs. Subtarefas, testes unitários e jobs paralelos dentro do mesmo lote não aumentam a contagem.

**Meta 1 — chegar ao primeiro teste acústico com gravações reais: 6 execuções planejadas.**
1. Corrigir a validação de ordem serializada do ground truth 14B.1a e acrescentar a regressão source [1,3,2] (defeito já identificado).
2. Entregar loader opt-in 14B.1b: manifesto/hash físico, JSON estrito, limites/TOCTOU e duração WAV, sem ativar mapper/cues.
3. Fechar composição host-side do adapter mVocalToolkit + fluxo de confiança 14A/14C.4.5, mantendo deny-all até trust anchor legítimo provisionado.
4. Fechar produção/associação de eventos acústicos independentes vocal→instrumental e integração candidate-only com mapper; reutilizar extração existente e não duplicar chroma.
5. Fechar harness de avaliação com onset/offset, cobertura, omissões/extras, P50/P95/máximo, drift e relatório por seção/ocorrência.
6. Preparar e validar o corpus PT-BR real mínimo: pelo menos três pares autorizados, letra correspondente, duas anotações independentes, adjudicação e holdout; em seguida executar o primeiro alinhamento real. O fornecimento/consentimento dos áudios é dependência externa, não pode ser fabricado por engenharia.

**Meta 2 — concluir a validação prática do Principal: mais 3 execuções planejadas (7 a 9).**
7. Corrigir/calibrar o motor somente com base nos erros medidos no primeiro corpus real e repetir avaliação no holdout sem vazamento.
8. Executar benchmark físico em Intel i5 e Xeon (CPU, RAM, latência, estabilidade e sincronismo), registrando hardware e resultados.
9. Executar aceite Principal ponta a ponta: playback, pause/seek/restart, troca de faixa, cues, projeção e Holyrics com gravações autorizadas; fechar relatório e critérios de aprovação.

**Contagem de referência:** 6 execuções até o primeiro teste real; 9 execuções planejadas até a conclusão de validação do Principal. Isso é baseline de trabalho conhecido, não promessa de que nenhum defeito novo aparecerá: falha objetiva em CI ou reprovação acústica pode exigir execução corretiva adicional, que será identificada como correção de um dos nove lotes, sem inventar sublotes nem esconder retrabalho. Não inclui FIO-3/ComfyUI, portagem posterior para Equipe, Android/APK/DeX ou novas funcionalidades fora do aceite de sincronismo Principal.

**Ponto atual:** Windows build #3932 / run `49041425508` SUCCESS 6/6, SHA `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`. A branch HEAD `d9f014f4fc735067a0cf02bc752303c1fdbd53f6` está dois commits à frente, ambos docs-only, sem código pendente de CI. Execuções 1–5/9 concluídas; 6/9 bloqueada por corpus PT-BR autorizado; 7–9 dependem de primeiro teste real, calibração/holdout, benchmark físico Intel i5/Xeon e aceite Principal/Holyrics. Score acústico segue 92/100, sem validação real adjudicada.

**Auditoria 14B/14A no HEAD documental:** `LocalAudioFingerprintService.ExtractTemporalChromaFrames` já reutilizado pelo painel de diagnóstico produz chroma temporal via NAudio em blocos, com cancelamento e teto 24.000 frames; `VocalPlaybackIncrementalSessionOrchestrator` já chama `AcousticAnchorCandidateProducer.ProduceFromFrames`, confere hashes/proveniência e limita vocal 24.000/playback 4.096 frames. O produtor continua unsigned/candidate-only e o mapper somente `MappedForReview`. `MVocalToolkitAlignmentEngineAdapter` já implementa health/catálogo, submit, polling, timeout/cancelamento e parser; `MVocalToolkitTrustedHostComposition` exige manifesto verificado e anchors SPKI provisionados pelo host. Não há trust anchor/manifesto/signer de produção nem integração confiável operacional na UI; a UI atual permanece unsigned e a guarda fail-closed deve ser preservada. Nenhum teste sintético, fixture ou CI representa teste real de sincronismo.

**Compatibilidade da anotação humana (audit 12/12):** `CORPUS_PTBR_ANNOTATION_PROTOCOL.md` requer anotação independente palavra a palavra com `word/start/end/section_id/occurrence_id/layer`; `annotations_to_json.py` preserva `section_id`, `occurrence_id` e `layer`, e `LyricSyncBenchmarkService` avalia timelines `WordCue` com identidades. Já `VocalInstrumentalGroundTruthContract` valida pares de eventos/âncoras (`SourceEventId/TargetEventId`, tempos, `SectionId/OccurrenceId`) e não contém texto lexical nem `Layer`. São dois níveis complementares: preservar os CSV/ELAN originais adjudicados + hashes no corpus privado para a avaliação lexical; produzir artefato/pares vocal→instrumental para a transferência de tempo. Não tentar comprimir nem substituir a anotação palavra-a-palavra por pares de âncora. Antes de executar 6/9, validar a ligação de recording/audio hashes e occurrence identity entre os dois níveis; qualquer conversão deverá preservar a trilha original e ser reversível/auditável.


## PROTOCOLO DE ACOMPANHAMENTO — CONTAGEM FIXA DE EXECUÇÕES (12/12/2026)
- A cada avanço, mostrar ao usuário somente o quadro curto: total planejado, concluídos e conferidos (com lote, SHA, número/link do GitHub Actions e resultado terminal), pendentes numerados e próximo lote.
- Uma execução é um lote coerente com um commit de código e CI terminal conferida. Sublotes, subtarefas, testes individuais e jobs paralelos não aumentam o contador.
- Não marcar concluído por código escrito, commit publicado ou CI ainda em andamento. Só fechar após examinar o run terminal, jobs/logs pertinentes e confirmar o SHA exato.
- Não repetir lotes concluídos sem mudança relevante. Se houver correção, vinculá-la ao lote correspondente e registrar causa/resultado, sem esconder trabalho adicional nem inflar a contagem com sublotes.
- Não aumentar o total silenciosamente. Se surgir trabalho realmente novo fora do escopo dos nove itens, identificar o motivo e atualizar o total e o quadro antes de contá-lo como obrigação.
- O usuário não quer explicações de engenharia macro nem listas extensas de sublotes. Relatórios de progresso devem ser curtos, objetivos e focados no que foi conferido e no que falta.
- Contagem baseline: 9 execuções planejadas para validação do sincronismo Principal; 6 até o primeiro teste real. Estado conferido em 12/12/2026: 5 execuções concluídas e conferidas; execução 6 bloqueada por dependência externa de corpus PT-BR autorizado; 3 pendentes. Nenhuma gravação sintética/online substitui os pares reais consentidos.
- Quadro oficial (atualizar a cada progresso):
  1. [CONCLUÍDA] Corrigir ordem serializada do ground truth + regressão — commit `b41affb0e985b99732a593497a3d56677ed76aab`; Windows build #3925 / run `49037683517` SUCCESS 6/6, logs e artefatos conferidos.
  2. [CONCLUÍDA] Loader opt-in 14B.1b com hash físico/JSON estrito/duração WAV — código `67f1420001ed12ac029652cb74b8b8aa04968ab6`, import de produção corrigido em `04bf97111eb2fe51d1058f98234cac79be954bf4`; CI #3929 / run `49039392877` SUCCESS 6/6, offline tests, build Desktop, três artefatos e FlaUI conferidos.
  3. [CONCLUÍDA] Composição host-side mVocalToolkit e trust 14A/14C.4.5 — commit `291dae0d7ca7fc1a49cbbfbb416d91a991e128dc`; CI #3930 / run `49040118408` SUCCESS 6/6, regressões para chave revogada, manifesto ambíguo, runtime ausente e PT-BR indisponível; UI continua fail-closed sem anchor legítimo.
  4. [CONCLUÍDA] Integração candidate-only vocal→instrumental com mapper — commit `7076df637aa8e551bfb659d4ca96c690859d41f3`; CI #3931 / run `49040755164` SUCCESS 6/6. Artefato canônico, assinatura ECDSA host, trust provider e `MapWithArtifact` produziram apenas `MappedForReview`; rejeição sem trust provider e após adulteração de bytes confirmada.
  5. [CONCLUÍDA] Harness por seção/ocorrência — commit `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`; CI #3932 / run `49041425508` SUCCESS 6/6. Relatório validado com onset/offset, P95/máximo, drift, omissões e ocorrências extras.
  6. [BLOQUEADA EXTERNA] Corpus PT-BR real mínimo: faltam pelo menos três pares de gravações vocal/instrumental autorizadas, letras correspondentes, evidência de direitos/consentimento, duas anotações independentes por gravação, adjudicação e holdout. O repositório contém apenas fixture sintética; não fabricar nem buscar áudio protegido para substituir autorização.
  7. [PENDENTE] Calibração baseada em resultados reais e holdout.
  8. [PENDENTE — HARDWARE] Benchmark físico Intel i5 e Xeon.
  9. [PENDENTE] Aceite Principal playback/seek/restart/cues/projeção/Holyrics.
- Último checkpoint fechado: Windows build #3932, run `49041425508`, SUCCESS 6/6, SHA `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`. Execuções 1/9 a 5/9 concluídas. Harness por ocorrência validado; primeiro teste acústico real aguarda corpus PT-BR autorizado (execução 6/9).
- Escopo excluído da contagem: FIO-3/ComfyUI, Android/APK/DeX e portagem posterior para Equipe.


## Agentes auxiliares e corpus PT-BR — atualização 12/12/2026
- Foram preparados quatro subagentes read-only Antigravity em `.agents/agents/`: continuity-auditor, test-regression-auditor, trust-security-auditor e audio-benchmark-auditor. Eles não estão ativos nesta sessão ChatGPT; exigem execução do Antigravity CLI no workspace local. Um único implementador continua responsável por escrita/push.
- CoVox é candidato de pesquisa vocal PT-BR (22 cantoras, 1.320 vocalizações, estilos cantados e fala pareada), mas licença CC BY-NC-SA limita uso a não comercial e o corpus não fornece acompanhamento instrumental; não fecha a execução 6/9.
- MSingers contém mixdown coral e faixas SATB separadas, pitch tracks e partituras; licença/redistribuição não confirmada e mixdown é vocal coral, não playback instrumental. Não incorporar nem contar como corpus autorizado sem permissão expressa.
- Execução 6/9 continua bloqueada até haver pares vocal/instrumental PT-BR com autorização documentada, letras, duas anotações independentes, adjudicação e holdout.

## Retomada 13/12/2026 — build #3942 e auditoria para desbloqueio

- Branch autorizada: `feature/ai-sync-original-left`; código validado #3942: `14945643af0171c5b921b1efda26a312fc30ada0`; run `49049043293` COMPLETED/SUCCESS 6/6. O HEAD atual após sincronização documental é `9280cde4478521116b8f5bdc5e974875809b46e8` (docs-only, três commits à frente do código validado).
- #3942 fecha 14D.1.3 (cancelamento até a finalização da telemetria). Não altera a qualidade/precisão acústica e não aumenta o contador funcional.
- Auditoria da implementação confirmou que a extração temporal real já existe em `LocalAudioFingerprintService.ExtractTemporalChromaFrames`; `VocalPlaybackIncrementalSessionOrchestrator` já consome o extrator injetado, valida hashes/proveniência e produz apenas candidatos. `AcousticAnchorCandidateProducer`, `PlaybackReferenceAlignmentService`, mapper e trust providers também existem. Não criar outro extrator, matcher, sampler ou orchestrator.
- O gate de produção continua fail-closed: `MVocalToolkitTrustedHostComposition` exige manifesto assinado, runtime/modelo instalado e trust anchors SPKI provisionados pelo host; `SignedAcousticAnchorPairEvidenceTrustProvider` rejeita ausência/revogação/assinatura inválida. Nenhum trust anchor, signer, licença ou runtime operacional legítimo foi provisionado nesta sessão. Não fabricar esses elementos.
- 6/9 permanece bloqueada por corpus real PT-BR autorizado: três pares vocal/instrumental correspondentes, direitos/consentimento, letras, duas anotações palavra-a-palavra independentes, adjudicação e holdout por música. Os candidatos públicos previamente pesquisados não satisfazem sozinhos o pacote: CoVox não confirma instrumental pareado/word timestamps e tem licença não comercial; MSINGERS não confirma licença nem instrumental de playback; JamendoLyrics não lista PT-BR. Não baixar, incorporar nem tratar qualquer um como autorizado sem licença expressa.
- 7/9 não pode calibrar sem os erros reais e holdout. 8/9 requer execução física nos computadores Intel i5 e Xeon; runners hospedados não substituem hardware. 9/9 requer aceite real Principal/Holyrics após os gates anteriores.
- Score acústico permanece 92/100. Contador de referência permanece 5/9 concluídas; a 6ª execução é o primeiro teste acústico real e não pode ser declarada concluída por CI, fixtures, extração local sem corpus, documentação ou teste sintético.
- Próxima ação técnica segura: preservar serviços atuais e não enviar um patch especulativo que repita componentes; manter a fila 6→7→8→9 pronta para execução assim que corpus/trust/hardware estiverem disponíveis. Se existir falha reproduzível independente desses insumos, corrigi-la em lote próprio e medir por CI.
- CONFERE: https://github.com/jabesguitar/Lyravoxen/actions/runs/49049043293 ; issue #162: https://github.com/jabesguitar/Lyravoxen/issues/162.


## Retomada operacional — 13/12/2026 — lote completo sem retrabalho

- Regra de execução confirmada: um lote completo por vez; correções relacionadas, regressões necessárias e continuidade documental agrupadas no mesmo commit. Não criar sublotes fragmentados.
- Não repetir testes verdes no mesmo SHA/escopo sem mudança relevante ou justificativa objetiva. Não iniciar builds concorrentes; aguardar o workflow do SHA atual terminar e conferir todos os jobs.
- Fonte de verdade da retomada: branch/HEAD e GitHub Actions consultados diretamente. Arquivos de retomada são registros auxiliares, não substituem a verificação do estado atual no GitHub.
- Último run confirmado nesta retomada: Windows build #3944, run 49051916072, SHA `beb26f03c18a45c80afd4087af1c094312e84a96`, COMPLETED/SUCCESS, 6/6 jobs. [Actions #3944](https://github.com/jabesguitar/Lyravoxen/actions/runs/49051916072).
- #3944 validou a rejeição antecipada de lotes de segmentos acima do limite antes de hashing/extração; nenhum marco acústico real foi concluído.
- Contador funcional permanece 5/9 (55,56%), score acústico 92/100. 6/9 continua dependente de corpus PT-BR vocal/instrumental autorizado, anotações independentes e adjudicação; 8/9 requer hardware físico Intel i5 e Xeon.


## 13/12/2026 — build #3945 e otimização de segmentação

- Windows build #3945 / run `49052805268`, SHA `64b7f382e9fd745dd28aa3d88c8b4b02ef3ea35a`: COMPLETED/SUCCESS, 6/6 jobs. Incluiu limite global de 24.000 frames da sequência vocal, rejeição antecipada sem enumerar/indexar e atualização do protocolo de lote completo. [Actions #3945](https://github.com/jabesguitar/Lyravoxen/actions/runs/49052805268).
- Pesquisa da Library nesta retomada não encontrou WAV/MP3/FLAC/M4A/OGG elegíveis. Issue #162 mantém CoVox e MSINGERS como candidatos incompletos para transferência vocal→instrumental; não há prova de três pares autorizados com letras, direitos, dupla anotação, adjudicação e holdout.
- Marco funcional continua 5/9 (55,56%); score acústico 92/100. 6/9 não está confirmado. 7/9 depende de métricas reais; 8/9 de benchmark físico Intel i5/Xeon; 9/9 de aceite Principal/Holyrics.
- Próximo lote completo: otimizar a seleção dos frames vocais por seção. A implementação atual percorre a sequência inteira para cada segmento; com 24.000 frames e 2.500 segmentos, o limite teórico permite até 60 milhões de verificações. Nova abordagem deve validar a ordem temporal uma vez e localizar intervalos por busca binária, preservando cancelamento, limite por segmento e diagnósticos.

## Retomada 13/12/2026 — #3946/#3947, agentes e desbloqueio 6/9

- Branch Principal exclusiva: `feature/ai-sync-original-left`. HEAD de código validado: `1a138948e49c9a1bacb3b2632278f8c2b4441d70`.
- #3946 / run `49053561909` / SHA `dd2a55bbc465bf2a807e8e0973cf80c6fe905777`: SUCCESS terminal, 6/6 jobs. Otimização por validação única da timeline + buscas binárias por segmento.
- #3947 / run `49054343591` / SHA `1a138948e49c9a1bacb3b2632278f8c2b4441d70`: SUCCESS terminal, 6/6 jobs: Cloud Worker, Playwright, Sync Windows, Sync Ubuntu, Build Windows Principal e Desktop UI smoke/FlaUI.
- Artefatos #3947 publicados e verificados: Windows x64 `16650049260`, portable ZIP `16650657684`, installer `16651270818`. [Actions #3947](https://github.com/jabesguitar/Lyravoxen/actions/runs/49054343591).
- Lote 14F.15: regressões para início duplicado, fim decrescente, timestamp NaN e frame nulo; todas rejeitam com `invalid_reference_frame_sequence`. 14F.14 agora limita leituras a uma validação linear + buscas logarítmicas + slices limitados. Revisão independente local confirmou 24.072 leituras necessárias versus orçamento 24.148 (folga 76) e compilação/testes sem correção necessária.
- Quatro tarefas auxiliares Claude Sonnet 5.5, em modo read-only: auditoria de áudio/codecs, auditoria de testes, auditoria de trust e revisão independente 14F.14/14F.15. Nenhum agente editou/commitou/pushou; o integrador principal realizou o commit. Relatórios registrados nas issues #164–#166, todas concluídas; #167 foi fechada porque seu diagnóstico unsigned já estava implementado no código e coberto por #3946.
- A issue #162 permanece como tracker principal. Nenhum agente, fixture ou CI é prova de alinhamento acústico real.
- AI Studio já possui o fluxo: importar vocal stem WAV PCM → CTC local em modo sombra → importar playback WAV PCM → extrair cromas temporais via `LocalAudioFingerprintService`/NAudio → `VocalPlaybackIncrementalSessionOrchestrator` → mapa candidato unsigned e NeedsReview. Ver `MainWindow.AiStudioWorkspace.cs` L555–831. Não altera cues, timeline, player ou projeção.
- Toolchain confirmado: NAudio 2.2.1; Whisper.net/Runtime 1.8.1; WhisperX worker com `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; setup Windows prepara Python 3.11, PyTorch CPU, WhisperX/psutil e FFmpeg via winget (`Gyan.FFmpeg`, sem versão fixada no repositório). O AI Studio atualmente exige vocal e playback WAV PCM. Não há adapters Demucs, UVR ou MFA implementados; esses nomes permanecem apenas em documentação.
- VM auxiliar de agentes: Python 3.12.3, .NET e Node disponíveis; FFmpeg/ffprobe, WhisperX, torch, Demucs, MFA, cargo e sox ausentes; 2 CPUs. Não serve para benchmark 14D nem execução acústica com runtime real.
- Corpus: CoVox tem licença CC BY-NC-SA e não confirma instrumental pareado; MSingers não tem licença verificada e não confirma playback instrumental; Team BRAPA Public Corpus está listado com Custom ToS e link de Drive que exige login, sem confirmação de três pares vocal/instrumental correspondentes. Contato público: contato@teambrapa.com.br. Nenhum corpus elegível foi confirmado.
- **Progresso oficial permanece 5/9 (55,56%) e score acústico 92/100.** 6/9 só fecha após alinhamento real com pelo menos três pares PT-BR autorizados, letras/revisões, direitos/consentimento, duas anotações independentes por gravação, adjudicação e holdout. 7/9 requer métricas reais; 8/9 requer i5 e Xeon físicos; 9/9 requer aceite Principal/Holyrics.
- Próxima ação externa objetiva: obter autorização e confirmar conteúdo/estrutura do Team BRAPA ou usar três pares próprios com cessão/consentimento escritos. Não inventar corpus, anotação, signer ou trust anchor.


## 13/12/2026 — 14B.2 e corpus: resultado desta retomada

- Windows #3948 / run `49055409821`: SUCCESS 6/6, incluindo Sync Windows/Ubuntu, Cloud Worker, Playwright, Build Principal, teste da timeline, três artefatos e FlaUI.
- Turbo-Lyrics Windows CPU #28 / run `49055409858`: SUCCESS; dependências fixadas, FFmpeg e checkpoint PT-BR carregado em CPU. Não é validação de precisão musical.
- Lote 14B.2: `AcousticAnchorCandidateProducer` mantém API legada e recebe novo caminho token-aware `ProduceFromAudioFilesWithCancellation`. O token é passado ao extractor; cancelamento durante a extração propaga `OperationCanceledException` e impede iniciar o segundo arquivo.
- Testes de regressão consolidados no OfflineTests: propagação do token, cancelamento no meio da extração, cancelamento prévio e ausência de duração no parser Turbo-Lyrics. A suíte TimelineTests não duplica mais os testes do parser.
- Pesquisa adicional: Database II/USP lista gravações de fala e canto em PT-BR de 11 pares de participantes, mas não confirma stems instrumentais pareados nem licença de uso no produto; dataset CC0 de vogais cantadas contém vogais isoladas, não letras contínuas; GTSinger oferece nove idiomas, nenhum PT-BR, e licença CC BY-NC-SA. Nenhum desses atende ao aceite 6/9.
- Sem arquivos de áudio elegíveis na Library/anexos. Sem novo agente externo nesta sessão; Railway/OpenHands suspenso.
- Contador oficial permanece 5/9 (55,56%); score acústico 92/100. 6/9 requer três pares autorizados, letra, dupla anotação, adjudicação e holdout.


## 13/12/2026 — 14B.2.1: cobertura explícita de cancelamento

- #3949 / run `49056185097`: SUCCESS 6/6 no SHA `0c98000b2dad3ad14f7a58b19fdebd9740a1072f`. Jobs e três artefatos foram verificados; FlaUI passou.
- Método token-aware `AcousticAnchorCandidateProducer.ProduceFromAudioFilesWithCancellation` está implementado preservando a assinatura legada.
- Testes adicionados ao OfflineTests existente para propagação do token, cancelamento durante extração sem iniciar o segundo WAV e cancelamento prévio sem chamar o extrator. Esta atualização documental acompanha o commit de teste; aguardar o próximo CI para validar o novo teste.
- A correção não altera player, scheduler, timeline/cues, projeção ou fluxo de sincronismo manual.
- Contador permanece 5/9 e score 92/100; corpus PT-BR autorizado continua sendo a dependência externa para o primeiro alinhamento real.


## 13/12/2026 — 14C.1 e estado dos lotes

- #3953 / run `49058331487`: SUCCESS 6/6, com FlaUI e três artefatos verificados. Artefatos: x64 `16652752481`, portable `16652603335`, installer `16652314879`.
- O contrato de ground truth rejeita ocorrências com menos de duas âncoras; o mapper e o contrato passam a compartilhar a constante `MinimumAnchorsPerOccurrence`. O teste cobre uma anotação 2+1 inválida.
- #3952 falhou apenas porque a fixture antiga do loader não atendia ao novo contrato; a fixture foi corrigida com duas âncoras por ocorrência e #3953 confirmou sucesso.
- #3950 validou cancelamento token-aware em OfflineTests; #3951 validou SHA-256 do WAV, bloqueio de escrita durante o alinhamento e parser que rejeita hash divergente; Turbo-Lyrics CPU #29 passou com checkpoint PT-BR e FFmpeg.
- 6/9 continua bloqueado por corpus real autorizado; não elevar contador nem score com CI ou fixtures.


## 13/12/2026 — status consolidado pós #3954

- HEAD `7d6f8e330a7c2e2597b8cfe2c87931d2103b0a13`; #3954 / run `49059048607`: SUCCESS 6/6. Artefatos x64 `16652900421`, portable `16652833771`, installer `16652677593`.
- 14C.1: contrato exige no mínimo duas âncoras por ocorrência e usa as constantes do mapper. Fixture 2+1 foi corrigida para 2+2; #3953 e #3954 passaram.
- 14B.2: cancelamento token-aware testado no OfflineTests (#3950). 14B.3: SHA-256 do WAV, lease de leitura durante CTC e parser que rejeita hash divergente (#3951). Turbo-Lyrics Windows CPU #28 e #29 passaram; #29 também executou decodificação FFmpeg e rejeitou silêncio.
- XIM Audio anuncia 2.006 pares vocal/instrumental com direitos comerciais para modelos vocais/separação e sample sob solicitação. Não há distribuição de idiomas publicada: pedir confirmação de pelo menos três pares PT-BR, preço, direitos de avaliação e termos por faixa antes de adquirir. Ainda não foi solicitado nem recebido.
- DAMP-VSEP não é elegível para o produto; CoVox não possui instrumental pareado e é NC-SA; Database II não tem stems e a licença para produto não foi confirmada.
- Progresso funcional segue 5/9 (55,56%), score 92/100. Não há gravações elegíveis na Library/anexos. O marco 6 exige três pares autorizados, letras, dupla anotação independente, adjudicação e holdout.
