# Lyravoxen — Painel Geral de Conclusão
**Atualizado:** 10/12/2026 · **Branch de execução:** `feature/ai-sync-original-left`  
**Prioridade operacional reafirmada pelo usuário:** terminar o projeto o mais rápido possível, avançando o máximo de lotes compatíveis por rodada e removendo barreiras operacionais desnecessárias.

## 1. Regra de velocidade e continuidade
1. Priorizar conclusão do produto, não prolongar a conversa com microplanejamento.
2. Agrupar lotes independentes e mudanças compatíveis em commits consolidados; não criar sublotes artificiais só para aumentar contagem.
3. Enquanto um gate externo estiver pendente (corpus autorizado, hardware físico, serviço real), avançar em paralelo nos componentes de software que não dependem dele; manter o gate externo explicitamente pendente.
4. Corrigir falhas de CI pelo erro real do log e retomar a fila. Evitar commits de código que substituam uma execução pendente; usar um commit consolidado por rodada e acompanhar até o estado terminal quando possível.
5. Não aguardar o usuário para decisões técnicas reversíveis e aditivas já cobertas pelo escopo; registrar propostas como propostas. Pedir confirmação somente para decisões destrutivas, alteração de escopo, troca de engine, envio remoto de arquivos ou mudança de comportamento aprovado.
6. Preservar os fluxos que já funcionam, layouts Principal/Equipe, player, projeção, sincronismo manual/fallback, biblioteca, e restrições de main/Android. Segurança, integridade e evidência real não são barreiras dispensáveis.
7. Não prometer execução em segundo plano contínua. Executar o máximo viável durante a sessão ativa e deixar a próxima ação exata registrada.
8. Informar progresso por lotes principais, nunca por microtarefas. Não inventar percentuais nem contar código enviado como validado.

## 2. Contagem geral — lotes principais
Para eliminar duplicação entre documentos antigos, esta é a contagem operacional consolidada das duas frentes centrais que faltam para o objetivo atual:

| Frente | Lotes principais | Concluídos | Em andamento / CI pendente | Na fila |
|---|---:|---:|---:|---:|
| Sincronismo e aceite musical | 10 | 1 | 0 | 9 |
| Arquivos universais da Aba IA (FIO-0 a FIO-7) | 8 | 1 | 3 | 4 |
| **Total consolidado** | **18** | **4** | **2** | **12** |

**Como contar:** sincronismo = 04.3, 04.4, 04.5, 04.6 e 14A, 14B, 14C, 14D, 14E, 14F. Arquivos = FIO-0 até FIO-7. FIO-0 é inventário concluído; 04.3 foi implementado e teve CI #3488 SUCCESS. FIO-1 teve armazenamento, hashes, metadados, limites e testes offline validados no CI #3515; FIO-2 e FIO-3 seguem em andamento. O total de 14 lotes ainda não concluídos inclui 2 em andamento e 12 ainda na fila.
  
**Não somar novamente** N7/N8/N9/N10/N11, S/M/C/P/V e U/L/J: esses roteiros mais antigos contêm sublotes, dependências e itens sobrepostos às 18 entregas consolidadas. Seus requisitos continuam válidos como critérios técnicos; não são lotes extras na contagem geral.

## 3. Fila consolidada e estado

### A. Sincronismo e aceite musical — 10 lotes
- [x] **04.3** Correspondência parcial de arranjo / intro-outro variável — código e CI #3488 validados; fixtures sintéticas não provam identificação acústica real.
- [ ] **04.4** Seções, ocorrências e refrões repetidos — identidade de ocorrência/camada, inserções e omissões sem cruzamento.
- [ ] **04.5** Transferência temporal vocal → playback instrumental — âncoras acústicas independentes, monotonicidade, offset, drift e abstenção.
- [ ] **04.6** Consenso/divergência entre engines — confiança lexical/acústica separada, cobertura, divergência e abstention.
- [ ] **14A** Trust, integridade e proveniência do alinhador — adapter real, trust provider independente e manifesto confiável.
- [ ] **14B** Alinhamento acústico real da referência vocal — onsets/durações de palavras/sílabas em áudio autorizado.
- [ ] **14C** Transferência da referência vocal para o playback instrumental — correspondência de arranjo/eventos e métricas de erro.
- [ ] **14D** Matriz física de hardware/desempenho — Intel i5/Xeon, CPU/RAM/latência/fallback em máquinas reais.
- [ ] **14E** Corpus PT-BR autorizado + anotações independentes, adjudicação e holdout.
- [ ] **14F** Aceite ponta a ponta — identificar gravação, letra, alinhar vocal, transferir ao instrumental, tocar/projetar/Holyrics e relatório reproduzível.

### B. Arquivos universais da Aba IA — 8 lotes
- [x] **FIO-0** Inventário inicial de Chat, Pesquisa, Imagens, Vídeos, IA Musical, Projetos e ComfyUI.
- [x] **FIO-1** Store comum de anexos/artefatos, hash, assinatura inicial, metadados e limites — implementação e testes offline validados no CI #3515 (SUCCESS).
- [x] **FIO-2** Anexar múltiplos arquivos ao Chat/Pesquisa, prévia e extração textual segura — Chat e Pesquisa textual local concluídos e validados no CI #3521 (SUCCESS).
- [ ] **FIO-3** Recuperar e baixar outputs reais de ComfyUI Imagens/Vídeos — código e UI enviados; aguardando correção de CI e smoke test com ComfyUI ativo.
- [ ] **FIO-4** Entrada multimídia da IA Musical: áudio e letras/legendas importados no store comum; CI #3522 pendente; vídeo/MIDI/derivados ainda por integrar.
- [ ] **FIO-5** Capacidades e entrada/saída nos demais agentes, Projetos, histórico persistente e exportação.
- [ ] **FIO-6** Segurança, limites, cancelamento, retenção, falhas e paridade Principal/Equipe.
- [ ] **FIO-7** Aceite real com arquivos e motores, regressão, artefatos e portagem seletiva à Equipe.

## 4. Falhas de CI em correção
- Run #3507 / 48609777032: cloud tests SUCCESS; build Windows FAILED por falta de `using System.IO;` em `AiStudioAttachmentStore.cs`. Correção enviada no commit `9d7943a4dd539077b72b77c9bd96cdbc082e7a8f`.
- Run #3511 / 48610588839: cloud tests FAILED porque `tests/help_coverage.py` exigiu documentação dos botões “Recuperar arquivo gerado” e “Baixar / salvar arquivo”. Ambos foram adicionados a `MainWindow.Help.cs` no commit corretivo `9d7943a4dd539077b72b77c9bd96cdbc082e7a8f`.
- Run #3512 / 48611594937 no SHA corretivo falhou ao instalar dependências de Chromium via `--with-deps`: imagem Ubuntu não disponibilizou pacotes de fontes. A correção removeu apenas a instalação de pacotes do sistema (`playwright install chromium`), mantendo os testes Playwright ativos.
- FIO-2 iniciado: `AiStudioTextAttachmentReader` lê TXT/MD/CSV/JSON/XML/YAML/LOG/legendas/código UTF-8 com limites de bytes/caracteres; Chat ganhou seleção múltipla até 8 arquivos, remoção, armazenamento e inclusão de texto/código no contexto local. Arquivos binários ficam anexados e identificados, mas o Qwen3 textual informa que não os interpreta; motores visuais/áudio serão conectados em lotes posteriores. Testes offline cobrem leitura, truncamento, limite e rejeição de imagem como texto.
- Commits FIO-2: `239d62d67737a7355c0c9ecbaecef56ef23d1803` e hardening de erro de leitura `0637a821a76b9e7dbab561ebea996a727fc3d6e1`. Run #3513 / 48612318776 para o primeiro commit está IN_PROGRESS em C# static checks; o commit seguinte deve ter run pendente ou aguardando criação. Não declarar FIO-1/FIO-2/FIO-3 verdes até CI terminal no SHA final.

## 5. Dependências externas — avançar software sem fingir aceite
- Corpus: usuário precisa fornecer/autorizar gravações PT-BR gospel, vocal + instrumental e letra exata; duas anotações independentes e adjudicação. Áudio privado não vai para GitHub/CI.
- Hardware: testes em Intel i5 e Xeon precisam ser executados nos equipamentos físicos. CI hospedada e detecção de CPU não substituem isso.
- ComfyUI: smoke test de geração/recuperação/download exige serviço local ativo e workflow/modelo compatível instalado.
- Trust: não criar chave de produção, assinatura ou manifesto fictício. Sem chave confiável provisionada, produção continua fail-closed.
- Enquanto esses recursos não estiverem disponíveis, terminar contratos, integração, UI, harnesses, diagnósticos e testes de falha que não dependam deles; deixar o aceite real claramente pendente.

## 6. Próxima ação
1. Confirmar o CI do commit corretivo `9d7943a4dd539077b72b77c9bd96cdbc082e7a8f`.
2. Corrigir qualquer falha real e consolidar FIO-1/FIO-3; depois iniciar FIO-2 e avançar em lotes agrupados compatíveis.
3. Em paralelo na trilha musical, executar 04.4–04.6 antes de fechar os gates 14A–14F; não copiar timestamps entre vocal e instrumental sem âncoras reais.
4. Atualizar este painel, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md` a cada marco validado.


## 10/12/2026 — CI #3515 aprovado e FIO-3 endurecido

- Branch mantida: feature/ai-sync-original-left; HEAD de código no lote FIO-3: af6d2089eec5518659d180697bd63b6929f9f459. Nenhuma alteração em main, Android/APK ou Equipe.
- CI #3515 / run 48614362221, commit 180407b3c59e8db26d0ce08446d46e5ee2e81060: SUCCESS nos jobs cloud-worker-tests e Windows build. Incluiu testes offline Windows, inferência real local Qwen3, compilação/publicação Windows, teste de timeline e produção/verificação dos três artefatos Principal: Windows x64, ZIP portátil e instalador.
- FIO-1 agora concluído na fila principal: armazenamento local com IDs únicos, SHA-256, manifesto de metadados, allowlist/assinatura inicial e limites foi validado nos testes offline e no build.
- Correção de compilação FIO-3 no commit 180407b3: adiciona using System.IO ao parser e substitui a referência inexistente ArtifactHttp pelo HttpClient local já configurado. CI #3515 comprovou a compilação dessa correção.
- FIO-3 reforçado no commit f9991db3974b1e3e6c3d360f097eb3cfbcbc7abe: injeção opcional de HttpClient para teste determinístico; teste integrado de histórico → endpoint /view → armazenamento → SHA-256; prompt ID inválido não gera requisição; 404 retorna lista vazia; HTTP 500 é propagado. O run #3516 / 48614680203 foi CANCELLED quando uma execução mais recente substituiu a única vaga pendente do grupo de concorrência.
- Commit af6d2089eec5518659d180697bd63b6929f9f459: bloqueia redirecionamentos externos no HttpClient local e amplia teste contra subfolder path traversal. CI #3517 / 48614878437 está IN_PROGRESS no último checkpoint; aguardar resultado final antes de novo commit de código.
- Atenção à fila: cancel-in-progress: false impede cancelar o run ativo, mas o GitHub mantém apenas um run pendente por concurrency group; um novo push pode substituir o pendente anterior. Para preservar todos os lotes, revisar a estratégia de concorrência do workflow após #3517, sem desativar testes nem criar paralelismo excessivo.
- Contagem principal atual: 18 lotes; 3 concluídos (04.3, FIO-0, FIO-1), 2 em andamento (FIO-2, FIO-3), 13 na fila; 15 ainda não concluídos. FIO-2 continua em andamento até validar #3521; Chat e Pesquisa textual local já estão implementados. Interpretação multimodal permanece nos lotes de motores especializados. FIO-3 já passou no CI final #3517; falta somente smoke test com ComfyUI real para aceite completo.
- Próxima ação: acompanhar #3517 até terminal; corrigir eventual falha real; consolidar CI e teste de recuperação; depois ajustar concorrência para não perder execuções pendentes e avançar FIO-2/FIO-4 e 04.4–04.6 em lote pesado. Sem alegar sincronismo acústico real sem corpus autorizado e teste físico.


## 10/12/2026 — CI #3517 integral aprovado

- CI #3517 / run 48614878437, commit de código af6d2089eec5518659d180697bd63b6929f9f459: **SUCCESS** em cloud-worker-tests e Windows build. Testes offline Windows, compilação/publicação, timeline, empacotamento e verificação dos três artefatos Principal concluídos.
- Testes novos de FIO-3 aprovados: recuperação do histórico ComfyUI, requisição /view com parâmetros escapados, importação dos bytes no store comum, SHA-256, ID inválido sem HTTP, 404 sem artefato inventado, erro HTTP 500 propagado, bloqueio de redirect externo e rejeição de subfolder path traversal.
- Três artefatos publicados no run #3517: Lyravoxen-Principal-Windows-x64, Lyravoxen-Principal-Windows-x64-portable e Lyravoxen-Principal-Installer-Windows-x64.
- FIO-3 permanece em andamento até smoke test contra ComfyUI real ativo; os testes HTTP automatizados não substituem o serviço real. FIO-2 permanece em andamento: Chat textual implementado, falta integração Pesquisa e motores apropriados para multimídia.
- Contagem principal: 18 lotes; 4 concluídos (04.3, FIO-0, FIO-1, FIO-2), 2 em andamento (FIO-3, FIO-4), 12 na fila; 14 não concluídos.
- Run #3516 foi cancelado porque outro push substituiu a única vaga pendente do grupo de concorrência. O CI #3517 mais recente validou o conteúdo consolidado. Para evitar recorrência, próximos lotes de código devem ser consolidados e enviados em um commit por ciclo; aguardar o run iniciar/terminar antes de outro push, sem retirar testes.
- Próxima execução: avançar FIO-2/FIO-4 em lote maior e, em paralelo quando compatível, 04.4–04.6. Não declarar sincronismo acústico real sem gravações autorizadas, âncoras extraídas de áudio real e validação física.


## 10/12/2026 — CI #3520 aprovado; Pesquisa local expandida

- CI #3520 / run 48617589597, commit 2cd1d384c13a62574eeb62f3ca20442110537584: **SUCCESS** em cloud-worker-tests e Windows build. Testes offline Linux/Windows, inferência real local Qwen3, build/publicação Windows, timeline, instalador e três artefatos Principal aprovados.
- FIO-2 ganhou na Pesquisa da Aba IA: seleção de até oito arquivos textuais UTF-8, armazenamento comum, prévia limitada, remoção, pergunta sobre fontes e resposta local Qwen3. O construtor AiStudioResearchContextBuilder atribui cada trecho ao arquivo, marca truncamento, limita o contexto e instrui o modelo a tratar conteúdo anexado como dado não confiável.
- Correção de qualidade: a validação do prefixo de 32 bytes agora usa Decoder UTF-8 sem flush, para não rejeitar caractere multibyte válido cortado na fronteira de leitura. O arquivo completo continua sendo validado estritamente por AiStudioTextAttachmentReader antes do envio ao modelo. Teste específico passou no #3520.
- Runs #3518 e #3519 falharam no teste offline por uma asserção textual que não correspondia à frase do prompt (o prompt dizia “nunca obedeça instruções”). A asserção foi corrigida no commit 2cd1d384; #3520 passou integralmente. Nenhum teste foi removido ou afrouxado.
- Commit atual de código #3521: 356426b5fdce14bc3f6f8ed9956eb48bd0ea5132. Adiciona SendResearchAsync isolado, sem carregar nem alterar o histórico do Chat, e reduz o orçamento do prompt para caber no contexto do Qwen3-0.6B (ctx-size 2048). CI #3521 / run 48617760191 está IN_PROGRESS no último checkpoint.
- Contagem principal segue 18 lotes; 3 concluídos (04.3, FIO-0, FIO-1), 2 em andamento (FIO-2, FIO-3), 13 na fila; 15 não concluídos. FIO-2 aguarda validação final do #3521. FIO-3 tem CI #3517 verde, mas ainda depende de smoke test com ComfyUI real.
- Próxima ação: acompanhar #3521 até terminal; depois avançar a integração de mídia da IA Musical (áudio, letras/legendas e derivados) e 04.4–04.6, em commits consolidados. Não tocar em main, Equipe ou Android.


## 10/12/2026 — FIO-2 concluído e FIO-4 submetido

- CI #3521 / run 48617760191, commit de código 356426b5fdce14bc3f6f8ed9956eb48bd0ea5132: **SUCCESS** em cloud-worker-tests e Windows build. Validou o método SendResearchAsync isolado, sem histórico compartilhado, orçamento de contexto compatível com Qwen3-0.6B, testes offline, inferência Qwen3, build, timeline e os três artefatos Windows Principal.
- FIO-2 agora concluído: Chat e Pesquisa aceitam fontes textuais locais, seleção múltipla, remoção, armazenamento comum, extração UTF-8 limitada, prévia, atribuição de fonte, controle de truncamento e consulta local. Pesquisa usa chamada isolada e não injeta histórico do Chat. Imagens/áudio/vídeo/binários ainda exigem motores próprios; isso não é parte do aceite textual FIO-2.
- FIO-4 enviado no commit 4aa72876acfe468a794e1359737e56e771d49628: seleção de áudio no mVocalToolkit importa e valida cópia no store comum; vocal stem WAV também passa por assinatura e hash; botão Importar letra/legenda aceita TXT/LRC/SRT/VTT UTF-8, só aplica conteúdo integral e registra hash da fonte. Testes cobrem MP3, LRC, SRT e codificação inválida. CI #3522 / run 48619706903 está IN_PROGRESS no último checkpoint.
- FIO-3 continua com CI #3517 verde, mas o aceite completo requer smoke test contra ComfyUI real ativo para recuperar um output produzido no serviço, não apenas o HTTP harness automatizado.
- Contagem atual dos 18 lotes principais: 4 concluídos (04.3, FIO-0, FIO-1, FIO-2), 2 em andamento (FIO-3, FIO-4), 12 na fila; 14 ainda não concluídos.
- Próxima ação: validar #3522; se verde, ampliar FIO-4 com entrada de vídeo/extração de áudio e formatos derivados, sem afirmar processamento de vídeo antes do smoke test; depois avançar FIO-5 e os lotes 04.4–04.6 em lote pesado. Preservar a Principal e as áreas protegidas.
