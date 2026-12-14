## Protocolo anti-erro V3 / engenharia noturna — 14/12/2026
- Janela autorizada 20h30, 21h30, 22h30 e fechamento 23h30 America/Maceio. Automação 6b2072e26bfc81919a43dbd39e49ef66 atualizada e habilitada, frequência máxima horária. Sem novo trabalho às 23h30; sem prometer execução contínua. Antigravity indisponível; Railway quota esgotada. Sem gastos, main/Equipe/Android/APK/DeX, alteração de workflows ou e-mails enviados.
- Auditoria dos logs de madrugada: #4047 CS0136 saved; #4051 regressão 14F.1 artefato acústico incremental Win/Linux; #4056 FinalizeArtifact HTML após 5 tentativas. Logs posteriores: #4080 Ajuda projeção imediata; #4082 CS0136 catalog; #4084 Ajuda botão Preparar rascunho; #4085 contrato persistência de faixa; #4088/#4089 paridade; #4090 CS1597 LibraryFolder; #4096 PCM publicado recusado. Não confundir quantidade de builds com marcos funcionais.
- Candidato anti-erro em candidate/anti-error-night-4099, base 14aaeb298bbf9c2a9e627d65df45a6b145588b32. Corrige solução-scout: classificação de upload, assinaturas de assertions distintas e upstream concluído com conclusão não-success não é verde. Regressões específicas acrescentadas; testes do candidato ainda pendentes. Executor local sem SDK e DNS GitHub indisponível; revisão textual não substitui execução. Não promover até validar. Base #4099 em andamento na última leitura. Integração somente após terminal verde, revisão e lease.
- Documento e checklist obrigatório: docs/PROTOCOLO_ANTI_ERRO_NOTURNO_2026-12-14.md. Reusar testes da área, Help/Remote, contratos, compilação quando disponível. Em falha determinística corrigir causa e não repetir sem mudança. Retry infra no mesmo SHA, máximo uma vez se autorizado e realmente transitório. Não desativar asserts nem baixar limiares. Preflight e registro de cada run terminal.
- Marco funcional 5/9: prova humana acústica PT-BR, direitos e anotação ainda ausentes. Preparar trabalho independente de maior impacto em paralelo a CI saudável, sem builds vazios.

## Evidências dos incidentes
| Build | Run | Job / motivo | Prevenção |
|---|---|---|---|
|4047|49203173908|151365647417 CS0136 saved|Revisar escopos e compilar WPF|
|4051|49208049343|151380993234 / 151380993357 regressão 14F.1|Reproduzir mapper em Windows/Linux e preservar NeedsReview|
|4056|49219213159|151417162015 FinalizeArtifact HTML|Classificar infraestrutura; preservar SHA e retry controlado|
|4080|49377492078|151966765522 cobertura projeção imediata|Executar csharp_lint e Help|
|4082|49381181729|151980877458 CS0136 catalog|Compilar também projetos de teste|
|4084|49385200408|151994261713 botão Preparar rascunho sem Help|Executar help_coverage|
|4085|49385994467|151997067243 contrato persistência real|Testar persistência e retorno de sucesso|
|4088|49389993661|152011279343 paridade tempos de frase|Revisar contratos e call sites|
|4089|49390531563|152013205764 PrepareLocalAudioProfileAsync|Revisar paridade e call sites|
|4090|49392251301|152020279434 CS1597 LibraryFolder|Compilar aplicação|
|4096|49404801232|152067419660 segment_alignment_abstained|Testar PCM publicado; correção de índice de amostras em #4097|

## Checklist por rodada
1. Ler quatro registros e issues #162/#168. Confirmar HEAD e status exatos, run/attempt, artefatos e base verde. Não confiar em memória desatualizada.
2. Selecionar bloqueio concreto. Capturar erro original, revisar diff, classificação e causa; escrever regressão que reproduza o defeito. Não enfraquecer testes.
3. Revisar chamadas, escopos, partial classes, projetos linked-source, XAML, Ajuda e Remoto. Executar os testes relevantes no workspace isolado. Mínimo para alteração de UI: help_coverage, csharp_lint, ai_layout_parity, gemini_auto_sync_toggle_contract_tests e compilação WPF quando disponível. Para motor: mapper, TimelineTests e OfflineTests conforme escopo. Para solução-scout: python tests/solution_scout_tests.py. Registrar comando, exit code, SHA e limites; ausências são NÃO EXECUTADO.
4. Se CI saudável rodando, preparar candidato isolado sem tocar Principal. Se falha determinística, corrigir causa; após duas assinaturas idênticas, mudar abordagem ou avançar outro bloqueio independente. Erro de infraestrutura confirmado permite no máximo um retry falho no mesmo SHA, não commit vazio.
5. Antes de publicar, confirmar novamente HEAD, CI e fila; lease e fast-forward, escritor único. Sem força, sem branches protegidas ou alteração de workflow. Só integrar lote revisado, não forçar candidato por contagem de ações.
6. Registrar recibo de início/fim, run terminal, artefatos, assinatura, comando e resultado. 23h30 fechamento somente. Preservar versão verde e não declarar 6/9 até prova real. As auditorias de CI aqui não certificam áudio humano.
