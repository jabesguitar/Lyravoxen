## CHECKPOINT R4 — #4040 terminal / correção focal do teste FlaUI

- HEAD documental observado: `2aad7db0619c37ce3f9dadc4a8e0818957094633`; SHA de código #4040: `6bf505b78e52b8a4df26de1e6d4673a3d2283d93`. [#4040](https://github.com/jabesguitar/Lyravoxen/actions/runs/49193294415) FAILURE terminal: 6 jobs passaram (incluindo Build e reporter); FlaUI falhou na busca por navegação/faixa da marca. A asserção AiStudioReady anterior foi superada. Não declarar aceite visual nem redistribuir como versão final.
- Causa provável confirmada pela documentação de WPF: Border não implementa AutomationPeer; o teste procura SidebarBrandingBand. Image e TabControl possuem peers; usar logo existente (topo coincide com topo da faixa: 38+14=52 DIP). Preservar verificação de geometria, adicionar diagnóstico individual e de retângulos. Não mudar layout nem app. Fonte: https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/ui-automation-of-a-wpf-custom-control .
- Último verde integral #4033. Nenhum rerun do SHA falho; próximo lote limitado ao teste FlaUI existente. Não criar novo marco; 5/9 permanece. Usuário pede avançar continuamente dentro da janela real de execução, sem gastar recursos em atividade artificial. Nenhuma tarefa externa alegada.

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

# ESTADO AUTORITATIVO — 13/12/2026 — WINDOWS BUILD #3961
> Substitui snapshots anteriores onde #3961 ainda aparecia em andamento. Histórico anterior preservado.

- Branch: `feature/ai-sync-original-left` (Principal).
- HEAD documental antes desta atualização: `b013283a943b3ec06b97e3ad620189c804716860`; SHA de código validado em #3961: `b2f35a54b13854a8a560bb13430a49c43df6f13c`.
- Run #3961 / `49068278205`: **SUCCESS 7/7**, terminal confirmado.
- Jobs: Playwright, cloud-worker-tests, Sync Engine Windows, Sync Engine Ubuntu, Windows Principal build, FlaUI Desktop UI smoke e Problem-Solver checkpoint — todos SUCCESS.
- Artefatos não expirados: Windows x64 `16657087549` (88.383.945 bytes); portable `16656943128` (88.379.352 bytes); installer `16657351564` (62.806.258 bytes); checkpoint JSON `16656124999` (1.077 bytes).
- O JSON do reporter foi coletado enquanto o próprio job estava em execução; a consulta posterior confirmou o próprio job terminal SUCCESS. Issue #162 comentário de reconciliação: `7666245634`.
- Hardening #3961 do Solution Scout: redação de Authorization/Bearer/JWT/URLs assinadas e segredos entre aspas; prioridade para erros de compilação/dependência; classificação/fingerprint de falha.
- #3960 / `49067005223` / SHA `3497e98bcd2c6224526c83f4a3155493aa69e38c`: SUCCESS 7/7. #3959 / `49066455511` / SHA `f5597983c246bc9f8c7af9adc3f9570793d35f94`: SUCCESS 6/6.
- Qwen: não há patch de timestamps integrado. O relato anterior de 13/13 não corresponde a um patch persistido. Qwen3-ASR nativo suporta canto/PT-BR, mas o ForcedAligner oficial é Speech-only; qualquer timestamp em canto fica experimental/candidate-only/shadow-only/human review. A rota qwen-asr 0.0.6 fixa Transformers 4.57.6, enquanto o modelo nativo pede >=5.13; avaliar antes de implementar/baixar.
- ccMixter: API oficial listou 9 assets, mas todos os downloads oficiais retornaram HTTP 403; nenhum áudio foi recuperado/processado. Não contornar.
- Gates funcionais permanecem **5/9**, score 92/100. #3961 prova CI/build/FlaUI/reporter, não acústica, holdout, hardware físico nem Holyrics.
- Próxima ação técnica: implementar avaliador diagnóstico 14B.3 em cima de produtores/mappers/ground truth existentes, sem duplicar mapper, sem promoção funcional e sem trust bypass.

---
# ATUALIZAÇÃO DE CONTINUIDADE — 13/12/2026 01:54 BRT

> Esta atualização substitui checkpoints anteriores desta página.

- Branch: `feature/ai-sync-original-left`.
- HEAD atual: `c490676e86d8e7e7cb74e3c72e319c4884557538`.
- Último CI terminal: Windows build #3961 / run `49068278205` / SHA `b2f35a54b13854a8a560bb13430a49c43df6f13c`, SUCCESS 7/7.
- #3962 / run `49068817765` / SHA `c490676e86d8e7e7cb74e3c72e319c4884557538` está QUEUED para validar a implementação 14B.3.
- Ledger: `docs/CI_CHECKPOINT_LEDGER_2026-12-13.md`.
- Solution Scout hardening commit `b2f35a54`: 10/10 testes passaram no #3961, incluindo redaction de Authorization/segredos entre aspas/JWT, prioridade CS+timeout e assinatura estável.
- 14B.3 implementado em `c490676e`: avaliador de candidatos unsigned contra ground truth adjudicado, matching 1:1 por ocorrência e proximidade temporal; calcula cobertura, omissões/extras, P50/P95/máximo e drift ms/min. Sempre `DiagnosticOnly`, revisão humana obrigatória, sem auto-promoção, sem WordCue. CI #3962 ainda não validou o patch.
- A tentativa de agente implementador Railway falhou com HTTP 402 (Agent usage limit reached). Quatro auditorias read-only foram concluídas; não iniciar mais agentes Railway até restaurar o limite. A automação ChatGPT Lyravoxen continua ativa.
- Railway automation foi configurada para 30 minutos entre 02:00 e 11:00 BRT, mas as execuções de agente ficam bloqueadas por 402 até o limite ser atualizado.
- Patch Qwen timestamps 13/13 não está persistido; não contar como validado. Qwen3 ForcedAligner é speech-only; timestamps em canto permanecem candidate-only.
- Gates funcionais seguem 5/9. Não usar percentuais/score antigos sem método reproduzível. CI/fixtures não provam acústica real.
- Dropbox é somente pesquisa auxiliar; nenhuma dependência no aplicativo. Não usar dark web, vazamentos ou contornar 403.
- Próxima ação após #3962: corrigir qualquer falha de build; se verde, avançar na separação de papéis de trust engine/evidência sem criar signer ou contornar fail-closed.

---

# ATUALIZAÇÃO DE CONTINUIDADE — 13/12/2026 01:50 BRT

> Esta seção substitui o checkpoint antigo #3954 como estado atual. O histórico abaixo permanece para rastreabilidade.

- Branch exclusiva: `feature/ai-sync-original-left`.
- HEAD atual: `b2f35a54b13854a8a560bb13430a49c43df6f13c` — hardening do Solution Scout.
- Último CI terminal confirmado antes do hardening: Windows build #3960 / run `49067005223` / SHA `3497e98bcd2c6224526c83f4a3155493aa69e38c`, SUCCESS 7/7.
- Build #3961 / run `49068278205` está validando o hardening; no último snapshot, cloud-worker, Playwright, Sync Engine Ubuntu/Windows passaram e o build Windows estava em execução. Consultar estado terminal antes de declarar resultado.
- Ledger completo, artefatos e runs #3955–#3961: `docs/CI_CHECKPOINT_LEDGER_2026-12-13.md`.
- Solution Scout corrigido em `b2f35a54`: redaction de Authorization/Bearer, segredos entre aspas, JWT e query assinada; códigos CS/MSB/NETSDK e NU priorizados sobre timeout; confiança e assinatura estável de falha; pesquisa de issues limitada ao repo.
- Equipe Railway ativa: `Lyravoxen — Equipe Autônoma de Solução Principal`, acesso FULL, cadência de 30 minutos, entre 02:00 e 11:00 BRT. Quatro auditorias concluídas (continuidade, áudio, trust, regressão). Próximo item de código proposto: avaliador 14B.3 de transferência vocal→instrumental contra ground truth adjudicado, somente diagnóstico, sem promoção. A tarefa de implementação do agente falhou ao inicializar; não há patch 14B.3 entregue ainda.
- A auditoria encontrou divergência no histórico: o alegado patch Qwen timestamps 13/13 não está persistido no repositório. Não declarar esse teste como validado. Qwen3-ASR pode reconhecer canto/BGM; o ForcedAligner oficial é documentado para fala e deve continuar candidate-only para canto.
- #3955 falhou no passo WhisperX evaluator diagnostics com `TypeError: a bytes-like object is required, not 'str'`; #3956 normalizou bytes XML antes do scan e passou 6/6.
- Gates 6–9 seguem bloqueados por corpus PT-BR autorizado e evidência humana, holdout, i5/Xeon físicos e aceite Principal/Holyrics. Estado oficial permanece **5/9**; percentuais e score antigos sem método reproduzível estão descontinuados.
- Dropbox foi apenas fonte auxiliar de consulta; raiz e buscas por WAV/MP3/Lyravoxen/letras/stems não encontraram arquivos. Nenhum SDK, login ou dependência Dropbox no aplicativo.
- Não tocar em `main`, `feature/ai-sync-equipe-right` ou Android/APK/DeX. Não repetir testes verdes. Não usar dark web, vazamentos, contornar 403, fabricar assinaturas, direitos, áudio ou anotações.

## ATUALIZAÇÃO PRIORITÁRIA — CHECKPOINT BUILD #3960 E SOLUCIONADOR — 13/12/2026

- 
- Branch autorizada: `feature/ai-sync-original-left` (Principal).
- SHA do run: `3497e98bcd2c6224526c83f4a3155493aa69e38c`.
- GitHub Actions: [Windows build #3960 / run 49067005223](https://github.com/jabesguitar/Lyravoxen/actions/runs/49067005223).
- Resultado terminal confirmado: **SUCCESS, 7/7 jobs**, incluindo o job novo `Problem-solver checkpoint and failure triage (Principal)`.
- Jobs de validação: cloud-worker-tests (inclui JaCRC 9 testes, private corpus intake e Solution Scout 6 testes), Playwright, Sync Engine Ubuntu, Sync Engine Windows, Windows Principal build e Desktop UI smoke/FlaUI — todos SUCCESS. O job do checkpoint/triagem também SUCCESS.
- Artefatos: Windows x64 id `16656830300` (88.383.972 bytes); Portable ZIP id `16656088051` (88.379.680 bytes); Installer id `16657210040` (62.807.487 bytes); CI Checkpoint JSON id `16657065119` (1.053 bytes). Todos não expirados no momento da consulta.
- O JSON do reporter foi coletado durante o próprio job e registra esse job como `in_progress` no instante da coleta; a consulta posterior ao GitHub confirmou seu estado terminal `success`. A issue #162 recebeu o comentário automático id `7666039975` e o complemento terminal/manual id `7666059747`.
- O mecanismo Problem-Solver está implementado em `tools/solution-scout/record_ci_checkpoint.py`, seis testes adicionados em `tests/solution_scout_tests.py`, workflow atualizado e protocolo em `docs/PROBLEM_SOLVER_ORCHESTRATION_2026-12-13.md`. O primeiro ciclo real passou e anexou o relatório JSON.
- Build #3959: SHA `f5597983c246bc9f8c7af9adc3f9570793d35f94`, run `49066455511`, SUCCESS 6/6. Corrigiu interpretação do estado upstream `done` e dos campos `result.model/result.engine` do mVocalToolkit; não executou modelo/inferência.
- Pesquisa ccMixter: API oficial forneceu metadados de 6 uploads/9 assets; todas as 9 URLs oficiais de download retornaram HTTP 403. Nenhum áudio foi recuperado, inspecionado com ffprobe, alinhado ou enviado ao GitHub. Não contornar o 403.
- Qwen3-ASR: existe worker offline de transcrição, mas ainda sem timestamps e sem chamador integrado no produto. Auditoria isolada produziu patch experimental (não aplicado/commitado) com 13 testes PASS em worktree limpo; o patch precisa ser recuperado, revisado e reaplicado em Principal. O ForcedAligner é speech-only; qualquer timestamp em canto permanece candidate-only/shadow-only/human review. Nenhum modelo foi baixado nem inferido.
- Estado funcional permanece **5/9**, score acústico 92/100. #3960 prova CI/build/UI smoke e funcionamento do checkpoint, não alinhamento acústico PT-BR, calibração, benchmark físico Intel i5/Xeon nem aceite humano Holyrics.
- Próxima ação única: revisar e recuperar o patch Qwen experimental em partes/diff completo; executar os testes direcionados; só então integrar no SHA seguinte após confirmar que não há run ativo.


## Estado atual dos bloqueios 6–9
- **6/9:** continua bloqueado. ccMixter oferece três leads de canto/stems, mas a API oficial negou todos os 9 downloads com HTTP 403; nenhum áudio físico foi recuperado/validado. CoVox é PT-BR vocal-only e NC-SA; MSingers tem quartetos vocais/mixdown, sem acompanhamento instrumental provado e licença comercial não confirmada. Qwen3-ASR pode transcrever canto, mas seu ForcedAligner integrado é speech-only.
- **7/9:** depende de pares PT-BR reais com timestamps adjudicados e holdout congelado. Ainda sem calibração real.
- **8/9:** requer executor Intel i5 e Xeon físicos; nenhum benchmark físico novo registrado.
- **9/9:** requer execução humana Principal/Holyrics end-to-end; nenhum aceite humano novo registrado.

## Solucionador proativo
- Ativado Railway automation `e437ecff-609c-4655-b44d-58089fff738b`, Claude Sonnet 5.5, acesso FULL, tarefas separadas e deduplicadas, um único integrador por vez.
- Ativada automação ChatGPT `6b1cd1c933c08191aa8064f66710c117` como Lyravoxen Autonomous Engineering, cadence horária.
- Reporter GitHub integrado ao workflow e validado em #3960; comentário e JSON checkpoint foram publicados.
- Toda nova compilação deverá ter SHA/run/jobs/artefatos/conclusão registrados. Não repetir testes verdes sem causa.

## ATUALIZAÇÃO PRIORITÁRIA — stems PT-BR reais encontrados no ccMixter — 13/12/2026

- Descobertos dois pacotes de stem vocal/instrumental de Tamy, cantora/compositora brasileira: **Cidade Sol** (vocal isolado + WAVs de guitarra/percussão) e **Que Pena / Tanto Faz** (vocal isolado 4:00/145 BPM + guitarra/beat/FX WAVs). As páginas indicam CC BY-NC 3.0; uso não comercial com atribuição, sem incorporação no produto/installer ou uso comercial sem autorização adicional.
- Curve Music lista sessões brutas: ZIP vocais 41 MB, guitarra/percussão 29,4 MB; stems pré-cortados de Cidade Sol e Que Pena/Tanto Faz. Página: https://ccmixter.org/curve.
- **Zone / Manola Micalizzi** tem acapella 5:10 e um remix com stems instrumentais; idioma/proveniência ainda não verificados; não contar como terceiro par PT-BR.
- “Que Pena / Tanto Faz” pode conter duas composições numa gravação contínua; não contar como duas músicas separadas antes de confirmar fronteiras/identidades.
- “Music Unites Us” foi excluída: o próprio uploader declara vocais/arranjo gerados por Suno, apesar da língua portuguesa.
- Team BRAPA Public Corpus: link Drive para BRAPINHA_v101.7z, mas Custom ToS ainda não foi lido; não usar antes de avaliar o termo integral. GTSinger: nove línguas sem PT-BR e licença CC BY-NC-SA 4.0.
- Fontes e classificação detalhada: `docs/MAPA_DATASETS_PUBLICOS_PTBR_E_BENCHMARKS_2026-12-13.md`.
- Nenhum áudio foi baixado/processado. Stems Tamy são candidatos de primeira validação exploratória não comercial, não prova de sincronismo nem aceite do gate 6/9.
- Estado funcional segue 5/9. Dropbox continua fonte opcional de consulta sem dependência no aplicativo; a busca na conta conectada retornou zero itens.

## ATUALIZAÇÃO PRIORITÁRIA — plano de desbloqueio 6/9 — 13/12/2026

- Plano operacional completo: [docs/PLAN_DEBLOQUEIO_REAL_MARCO_6_DE_9_2026-12-13.md](docs/PLAN_DEBLOQUEIO_REAL_MARCO_6_DE_9_2026-12-13.md), commit `5872b254b12d805ab25d7c776293b17a58c38d70`.
- Estado funcional permanece **5/9**. O obstáculo é externo e de evidência: três pares vocais/instrumentais PT-BR autorizados, letras, duas anotações humanas independentes por música, adjudicação, holdout e runtime/modelo real provisionado pelo host com trust legítimo.
- Correção ELAN UTF-16: commit `d9eb6e843e9f026086fc842ebddfd153f838765b`, Windows build #3956 / run `49060912417` SUCCESS 6/6.
- Testes ampliados para UTF-16 LE/BE e UTF-16 com BOM, incluindo documentos válidos: commit `34c0d74623381306e581b6f6ce35452d2cb8821d`, Windows build #3957 / run `49062081644` SUCCESS 6/6. Isso é CI verde, não evidência acústica.
- Rota preferencial: receber stems exportados da mesma sessão DAW de três músicas distintas de titulares/compositores que autorizem gravação, composição e letra. WAV PCM 24-bit, 44.1/48 kHz, vocal + instrumental no mesmo clock; arquivos privados não entram no GitHub.
- Anotação: ELAN ou Praat; dois anotadores PT-BR independentes, às cegas, e adjudicador distinto. Audacity apenas para inspeção. FFmpeg já cobre conversão/inspeção; nenhum codec novo é requisito.
- Rota comercial alternativa: solicitar amostra PT-BR à XIM Audio. O catálogo publica 2.006 pares alinhados, mas não informa distribuição PT-BR e a licença padrão exclui composição/letras; não comprar/usar sem confirmação escrita de idioma, direitos de áudio e clearance separado das letras/composições.
- Papéis necessários: produtor/titular; anotador A; anotador B; adjudicador; responsável do runtime/mVocalToolkit para pacote/modelo/licença/hash/assinatura/trust anchor; operador Windows Principal.
- Não há ferramenta conectada para iniciar Codex/Claude/Antigravity/Railway coding agent nesta sessão. Não alegar que algum agente foi iniciado. A equipe humana necessária é de anotação e direitos, não um novo agente de código.
- Não recorrer a dark web, vazamentos, credenciais ou modelos sem licença. Não gerar trust anchor/assinatura artificial nem enfraquecer fail-closed.
- Próxima sequência: (1) receber arquivos e autorizações; (2) validar manifesto local; (3) receber seis anotações independentes e três adjudicadas; (4) provisionar runtime legítimo; (5) executar vocal→instrumental em Principal; (6) comparar com ground truth e registrar aceite. Não iniciar novo lote de CI como substituto desses insumos.
- Nenhum áudio/letra privado foi recebido ou commitado. Branch autorizada permanece `feature/ai-sync-original-left`; `main`, Equipe e Android/APK/DeX intocados.

# CHECKPOINT — 13/12/2026 — Windows build #3939 confirmado

## Ponto de retomada autoritativo
- Branch exclusiva: `feature/ai-sync-original-left` (Principal). `main` intocada; `feature/ai-sync-equipe-right` congelada. Android/APK/DeX e layouts permanecem fora desta frente.
- Último commit de código funcional validado: `999ee5da75de90d1c87e9faee82f09cbe9ffd37f`; HEAD documental atual: `b2c3ca0f6a5e9cb791656dbae45f76ca2225110a`.
- Windows build #3939 / run `49045647190`: COMPLETED / SUCCESS, 6/6 jobs: Cloud Worker/OfflineTests, Playwright, Sync Engine Windows, Sync Engine Ubuntu, Build Windows Principal e Desktop UI smoke/FlaUI.
- Artefatos publicados: Windows x64 `16646573385`; portable ZIP `16647430919`; instalador `16646768584`. Verificação de presença dos três artefatos SUCCESS.
- O intake privado PT-BR foi implementado em `tools/whisperx-aligner/validate_corpus_intake.py`, com testes em `tests/corpus_intake_tests.py` e execução integrada no workflow. Valida hashes físicos, WAV PCM, letra UTF-8, metadados/expiração da permissão, recording_id único, vários casos por split, três anotações independentes/adjudicadas por gravação e CSV estrito (header exato/único, seis colunas por linha, quoting válido), além de path traversal/symlink e timestamps.
- Testes de intake são integridade estrutural, não prova de corpus real, sincronismo acústico, calibração ou confiança de produção. Nenhum áudio privado foi enviado ao GitHub.
- Correções CI: #3933 ajustou fixture de hash; #3934 revelou asserção temporal N7 instável; #3935 validou barreira determinística em Linux/Windows; #3936 restringiu corretamente independência de anotações por gravação; #3937 validou expiração e splits múltiplos; #3938 revelou fixtures com escapes newline duplos; #3939 validou parsing CSV estrito e todos os gates.
- Quadro oficial permanece **5/9 (55,56%)**. Execução 6 bloqueada até haver três pares reais PT-BR vocal/instrumental autorizados, letras, duas anotações independentes, adjudicação e holdout. Execução 7 requer medições reais/holdout; 8 requer benchmark físico Intel i5/Xeon; 9 requer aceite Principal/Holyrics.
- Score acústico permanece **92/100**. Mapper review-only, trust fail-closed e shadow-only preservados. Não declarar sucesso acústico com fixtures/CI.
- CI: https://github.com/jabesguitar/Lyravoxen/actions/runs/49045647190

## Estratégia operacional — reduzir retrabalho e paralelizar sem corrida
- Em cada SHA, executar em paralelo somente os jobs independentes já definidos no workflow: Cloud Worker, Playwright, Sync Windows e Sync Ubuntu; o build Windows depende deles e FlaUI valida a aplicação publicada. Aproveitar os jobs paralelos internos já disponíveis.
- Enquanto um build da Principal estiver ativo, adiantar auditoria read-only, leitura de logs/diffs, preparação de patch e documentação. Não mover a branch nem publicar uma sequência de commits que substitua o único run pendente; publicar o próximo SHA somente após o run corrente ficar terminal.
- Documentação Markdown pode ser atualizada em commit separado e não dispara o workflow Windows, pois o workflow ignora `*.md`; agrupar registros por checkpoint, não criar build apenas para documentação.
- Não reexecutar suítes verdes no mesmo SHA. Reexecutar somente para causa-raiz corrigida, novo caso de teste, plataforma faltante ou evidência funcional nova. Registrar sempre SHA + run + job + cenário.
- Não multiplicar workflows concorrentes para rodar novamente o mesmo teste. Usar workflow independente apenas se medir outra dimensão, tiver dataset/harness próprio e não disputar branch/artefatos.
- Testes sintéticos, mocks, compilação, CI e guards fail-closed nunca serão apresentados como validação acústica real.
- Agentes: GitHub MCP/Actions são os recursos efetivamente ativos nesta sessão. CodeRabbit está instalado, mas não foi observada review deste SHA; Codex local foi relatado instalado, sem autenticação/workspace local confirmado nesta sessão. Railway/OpenHands permanece suspenso por orientação do usuário e quota/token indisponível. Não inventar agentes ativos, nem custos/quota.

## Próxima ação técnica — sem reiniciar auditorias concluídas
1. Tratar 14C.4.5 como concluído após #3915 e #3916 SUCCESS; não repetir o guard da UI.
2. Retomar a fila pré-registrada na issue #162 e comentário mais recente: **14B.1 — contrato versionado de ground truth PT-BR para pares de eventos vocal→instrumental**. Primeiro, auditoria de call sites/artefatos existentes para reutilizar produtor, mapper, validação de manifesto e hashes; definir schema/campos mínimos e critério de rejeição antes de codificar.
3. Em seguida, 14B.2 — extração acústica independente e bounded/streaming (onset, energia/fluxo espectral e chroma como feature complementar), com timestamps físicos, orçamento de frames e cancelamento cooperativo. Reutilizar leitor PCM/extração temporal existentes; não criar segundo motor.
4. 14B.3 — associação de eventos entre vocal e playback, monotonicidade e abstenção por ambiguidade; métricas de cobertura, omissões/extras, erro absoluto P50/P95/máximo e drift por seção/ocorrência. Manter candidate-only/NeedsReview.
5. 14B.4 — executar somente com pares de gravações PT-BR autorizados, letras correspondentes e anotações independentes/adjudicadas; fixtures validam schema/contrato, não a qualidade acústica.
6. Manter explícitos os bloqueios externos: 14A signer/ trust anchor independente e host-provisioned legítimo; 14E corpus autorizado + dupla anotação/adjudicação/holdout; 14D benchmark físico Intel i5 e Xeon; 14F playback/seek/restart/projeção/Holyrics. Não simular esses gates nem elevar score.
7. FIO-3 (ComfyUI real) é trilha separada e depende de instância/modelos locais acessíveis; FIO-2 já está concluído e não deve ser repetido.

## Evidência histórica preservada
- #3915 — run `49031076700`, SHA `7edfcdc6c4ee1b0299121a71f56e0ba7c861723f`: SUCCESS 6/6; promoção incremental unsigned bloqueada.
- #3916 — run `49031174517`, SHA `ff781b297ddb8033c095057148d8102dd3dbe26c`: SUCCESS 6/6; guard estático de confiança da UI ligado ao workflow.
- Issue de execução: https://github.com/jabesguitar/Lyravoxen/issues/162
- Workflow run: https://github.com/jabesguitar/Lyravoxen/actions/runs/49031174517
---
---
## Lote 14M.2 — propagação de cancelamento no serviço integrado

- Adicionado teste de regressão em `tests/Lyravoxen.TimelineTests/TempoWarpedChromaSubsequenceMatcherTests.cs` para confirmar que um token já cancelado é propagado por `PlaybackReferenceAlignmentService.AlignSegments` e resulta em `OperationCanceledException`, em vez de iniciar trabalho de alinhamento.
- O teste complementa a cobertura existente de cancelamento do matcher isolado; protege a fronteira do serviço vocal→playback.
- Commit: `11f29c1003536264ac8b06a50fab563d55ead868`.
- CI #3873 / run `48998619398`: QUEUED no momento do registro; não declarar aprovado até conclusão de todos os jobs.
- Escopo: teste de contrato com dados sintéticos; não comprova sincronismo acústico real nem altera o score oficial 92/100.

---

## Lote 14M.1 — integração do alinhador chroma tempo-warped

- A rota `PlaybackReferenceAlignmentService.AlignSegments` deixou de depender exclusivamente do matcher de correspondência fixa e passou a usar `TempoWarpedChromaSubsequenceMatcher.MatchTemporal` através de `ChromaSubsequenceAligner.AlignTempoWarped`.
- O matcher aceita limites mínimo/máximo de início de busca no playback, mantém transposição tonal global por segmento, limite de custo e cancelamento; frames temporais agora validam intervalos e monotonicidade antes do alinhamento.
- Teste integrado cobre duas seções vocais mapeadas a playback com expansão/compressão de frames, mudança de tonalidade por seção e busca sequencial. Resultado permanece candidate-only/NeedsReview; não cria WordCue nem prova sincronismo acústico real.
- Commits: janela do matcher `32bc863`; adapter temporal `d5b5329`; integração no serviço `3377d13`; teste integrado `68a4f1a`; validação temporal `73ea2c2`.
- CI #3863 / run `48995894066` não chegou ao teste integrado porque falhou antes no teste 14L.1: o caminho normal do report não copiava `RightsConsentEvidenceFilesHashVerified`, embora o caminho de retorno antecipado copiasse. Corrigido em `758bcc9`.
- CI #3864 / run `48995996741` falhou na compilação porque os projetos OfflineTests e PlaybackReferenceMapper.Tests não tinham linked source do novo TempoWarpedChromaSubsequenceMatcher. Corrigido nos csproj; CI #3866 / run `48996155986` valida ambos os links e o restante dos lotes 14L–14M.

---

## Lote 14L.2 — casos negativos para evidência legal

- Testes adicionais para schema v2: hash de consentimento divergente, caminho de direitos escapando da raiz do corpus e ausência de arquivo de consentimento.
- Os três cenários devem falhar fechados; schema v2 exige os documentos de direitos e consentimento e não aceita path traversal.
- Commit de testes `e93531f`.
- CI #3858 / run `48995357982` pendente.

---

## Lote 14L.1 — arquivos de evidência de direitos/consentimento com hash

- `AuthorizedSingingCorpusEntry` ganhou campos opcionais para caminhos e SHA-256 separados de documento de direitos e documento de consentimento.
- Schema v2 exige os quatro campos e valida path traversal, symlinks, existência, unicidade de caminho/conteúdo e SHA-256. Schema v1 permanece compatível; documentos não vinculados continuam explicitamente não verificados.
- O coordinator reporta `RightsConsentEvidenceFilesHashVerified`. Com manifesto assinado e schema v2, o status é `rights_consent_legal_review_unverified`: os bytes dos documentos estão vinculados e íntegros, mas seu conteúdo jurídico ainda requer revisão humana/autoridade competente.
- Fixtures sintéticos v2 e integração assinada foram adicionados; não são documentos legais reais e não provam consentimento.
- Commits: validator/schema `feb764a`; report `54e8104`; fixture v2 `4284714`; integração assinada v2 `643990a`.
- CI #3857 / run `48995183896` foi cancelada pela fila após a adição dos testes negativos. CI #3858 / run `48995357982` falhou no teste integrado 14L.1 por ausência do campo de hash no report final; correção em `758bcc9`, CI #3864 valida novamente.

---

## Lote 14K.2 — hardening do trust provider e envelope assinado

- O trust provider agora usa UTC corrente a cada verificação quando não há relógio fixo injetado; relógio fixo permanece disponível apenas para testes determinísticos.
- Importação de public keys inválidas faz dispose seguro; KeyId tem limite de 128 caracteres e assinatura base64 tem limite de 4096.
- O coordinator recusa envelope assinado desacoplado do manifesto/raiz, e fixa/revalida o hash do envelope antes/depois de cada janela.
- Testes: expiração pelo relógio real, envelope detached rejeitado e mutação do envelope durante janela rejeitada.
- Commits: provider `b0d8b53`; coordinator `28c3472`; testes `2802410`.
- CI #3853 / run `48994439903`: SUCCESS 6/6. Sync Windows/Ubuntu, Cloud Worker/Offline, Playwright, Build Windows/Installer/artefatos e FlaUI Principal passaram. Lote 14K.2 validado por CI.

---

## Lote 14K.1 — assinatura e trust provider para manifesto do corpus

- Novo `SignedAuthorizedSingingCorpusManifestTrustProvider` verifica envelope ECDSA/SHA-256 com payload canônico contendo ManifestId, KeyId, hash do manifesto, CorpusOwner, LanguageTag e validade temporal.
- Trust anchors são fornecidos pelo host (public keys base64); IDs revogados, desconhecidos, assinaturas expiradas/futuras, hash divergente e payload adulterado falham fechados. Nenhuma chave de produção foi embutida.
- `AlignmentRecoveryShadowCoordinator` pode receber `SignedManifestEnvelopePath` e trust provider. Verifica envelope dentro da raiz do corpus, exige trust provider e assinatura confiável, e fixa/revalida o hash do envelope antes/depois de cada janela.
- Relatório separa `CorpusManifestIntegrityValidated` de `CorpusManifestSignatureTrusted`. Sem assinatura confiável: `rights_consent_authenticity_unverified`; com assinatura confiável: `rights_evidence_documents_unverified`, pois os documentos legais referenciados ainda não são carregados/revistos.
- Testes usam chave ECDSA efêmera exclusivamente para validar o protocolo criptográfico; isso não constitui trust anchor de produção nem prova de autorização real.
- Commits: provider `9b88da6`; integração `7dd3aed`; testes provider `8cd674f`; teste integrado `e1a40c7`.
- CI #3849 / run `48994180553` foi cancelada antes da execução. O projeto OfflineTests recebeu o linked source do novo trust provider no commit `204892f`; CI #3850 / run `48994268368`: SUCCESS 6/6. Sync Windows/Ubuntu, Cloud Worker/Offline, Playwright, Build Windows/Installer/artefatos e FlaUI Principal passaram. Lote 14K.1 validado por CI.

---

## Lote 14J.4 — integridade do manifesto de corpus no recovery shadow

- `AlignmentRecoverySourceAudioBinding` agora pode apontar para o manifesto JSON e raiz do corpus, e para o RecordingId do asset instrumental alvo.
- O coordinator desserializa o manifesto com schema estrito, valida o corpus completo (hashes físicos de vocal/instrumental/letras/anotações, duas anotações independentes + adjudicação, partições sem leakage e referências de direitos/consentimento), exige que os paths físicos correspondam aos assets declarados e que fonte/destino pertençam à mesma SongIdentity.
- O SHA-256 do manifesto é fixado e revalidado antes/depois de cada janela. Alteração durante a execução falha fechada (`recovery_corpus_manifest_changed`).
- O relatório distingue `CorpusManifestIntegrityValidated` de autorização real. Mesmo com manifesto estruturalmente íntegro, adiciona `rights_consent_authenticity_unverified`: referências textuais não autenticam licença/consentimento e não substituem signer/trust anchor.
- Fixtures de teste gravam um manifesto sintético, validam o par vocal/instrumental, verificam hashes/paths e simulam mutação do manifesto durante uma janela. Isso é teste de contrato, não corpus real autorizado.
- Commits do lote: coordinator `37965e2`, pin/revalidação `1557052`, manifesto de teste `6304962`, integração de teste `5782b07`, separação integridade/autenticidade `b61c320`, assertions `9e15321`, teste de mutação `2be568d`.
- CI #3844 / run `48993596043` foi cancelada pela fila após o teste de mutação do manifesto. CI #3845 / run `48993642031` está pendente e valida o lote 14J.4 completo.

---

## Lote 14J.3 — identidade do registro versus identidade dos arquivos

- A auditoria mostrou que um mesmo registro pode legitimamente conter dois assets separados (stem vocal e stem instrumental). Portanto, igualdade de `SourceRecordingId` e `RecordingId` não deve, isoladamente, bloquear a recuperação.
- Removida a rejeição por igualdade de IDs. A independência física continua exigida: caminhos resolvidos distintos, arquivos sem reparse point e SHA-256 individual vinculado; caminho idêntico segue bloqueado.
- Fixture atualizado para usar o mesmo RecordingId para o par vocal/instrumental e confirmar que os hashes/arquivos permanecem separados.
- Commits: coordinator `d08ce8e`; teste `1669f0f`.
- CI #3837 / run `48992996002` foi cancelada pela fila após o commit do fixture. CI #3838 / run `48993003451`: SUCCESS 6/6 para 14J.1–14J.3 (Sync Windows/Ubuntu, Cloud Worker/Offline, Playwright, Build Windows/Installer/artefatos e FlaUI Principal). CI #3845 / run `48993642031` valida o conjunto 14J.1–14J.4.

---

## Lote 14J.2 — validação do hash de origem no orchestrator autônomo

- `AutonomousAlignmentOrchestrator.RunAdapterAttemptAsync` agora compara `AlignmentCandidate.SourceAudioSha256` com o SHA-256 do arquivo de entrada antes de aceitar candidato como sucesso. Divergência retorna `candidate_source_audio_identity_mismatch`.
- Teste Offline novo injeta adapter que devolve hash de origem diferente e confirma que o resultado é Failed, não sucesso.
- Commits: implementação `2e875f3`; teste `bfdb1df`.
- CI #3836 / run `48992943991` pendente; valida em conjunto com 14J.1.
- Este orchestrator recebe um único áudio; por isso, nesta rota o hash esperado de origem é igual ao hash de entrada. A rota vocal→instrumental usa binding separado e não é colapsada por esta regra.

---

## Lote 14J.1 — identidade de áudio-fonte no pacote de evidências

- `AlignmentEvidenceBundle` agora aceita `SourceAudioSha256` independente. Se ausente, o contrato legado assume que fonte e destino são o mesmo áudio (`AudioSha256`).
- `AlignmentEvidenceValidator` exige que todo `AlignmentCandidate.SourceAudioSha256` corresponda ao hash esperado do bundle; a seleção de evidências independentes também inclui essa identidade.
- O fixture N6 foi corrigido: o campo `SourceAudioSha256` usava indevidamente `modelHash`; agora usa `audioHash` no caso legado. Testes novos verificam rejeição de hash de fonte divergente e aceitação de hashes distintos explicitamente vinculados.
- Commits: contrato `97e7495`; testes `c7fb1cc`.
- CI #3834 / run `48992653992` foi cancelada pela fila após o próximo commit. CI #3836 / run `48992943991` foi cancelada pela fila após o lote seguinte. CI #3837 / run `48992996002` valida 14J.1–14J.3; não declarar aprovados até CI completa.
- O lote não assina manifestos, não autentica direitos e não demonstra sincronismo acústico. Score oficial permanece 92/100.

---

## Próxima auditoria pré-registrada — 14J.1: identidade de áudio-fonte no pacote de evidências

- Gap observado em `AutonomousAlignmentContracts.cs`: `AlignmentEvidenceBundle` vincula `AudioSha256` e `LyricsSha256`, mas não possui hash esperado separado para a gravação vocal de origem; `AlignmentCandidate.SourceAudioSha256` é validado apenas como formato SHA-256, sem comparação com identidade esperada.
- O fixture N6 em `tests/Lyravoxen/OfflineTests/Program.cs` atualmente passa `modelHash` no campo `SourceAudioSha256`, enquanto o orchestrator genérico produz `request.AudioSha256`; a semântica precisa ser alinhada antes de mudar o contrato.
- Próxima ação segura: rastrear todos os produtores/consumidores de `SourceAudioSha256`, definir fallback compatível para fluxos de áudio único e binding explícito para fonte vocal + playback instrumental, e adicionar testes de mismatch. Não promover nem aumentar score.
- Este lote está pré-registrado como auditoria/contrato; ainda não foi implementado nem validado.

---

## Lote 14I.3 — integridade da identidade de origem no recovery (12/12/2026)

- O `AlignmentRecoveryShadowCoordinator` agora recusa que o caminho físico da fonte vocal seja o mesmo caminho do playback instrumental, além de exigir SHA-256 válido em `candidate.SourceAudioSha256` mesmo no modo genérico legado.
- Testes offline: alias de caminho fonte/destino rejeitado antes de executar a engine; candidato com `SourceAudioSha256` malformado rejeitado.
- Commits: coordinator `cd037e2`; testes `8fee3b3`.
- CI #3830 / run `48992087211` foi cancelada pela fila após o commit de testes. CI #3831 / run `48992101305` está pendente e valida o lote 14I.3.
- CI #3829 / run `48991807434`: Sync Windows SUCCESS, Sync Ubuntu SUCCESS, Cloud Worker/Offline SUCCESS e Playwright SUCCESS; Build Windows falhou no Test cue timeline porque o fixture de mutação vocal deixava o WAV temporário alterado para testes posteriores, que agora vinculam o hash físico. Restaurado o arquivo original imediatamente após a asserção de mutação no commit `acc3c14`. CI #3831 / run `48992101305` valida 14I.3; CI #3832 / run `48992264248`: SUCCESS 6/6. Sync Windows, Sync Ubuntu, Cloud Worker/Offline, Playwright, Build Windows/Installer/artefatos e Desktop UI Smoke/FlaUI Principal passaram. Isso valida integralmente os lotes 14I.1–14I.3.
- Esses gates verificam integridade e contrato, não direitos/autorização efetiva nem sincronismo acústico real. Referências de direitos/consentimento seguem como metadados não autenticados; score oficial permanece 92/100.

---

## Lote 14I.2 — proveniência separada no shadow recovery (12/12/2026)

- `AlignmentRecoveryShadowRequest` agora aceita `SourceAudio` opcional para recuperação vocal→instrumental, contendo `SourceRecordingId`, caminho do áudio vocal, SHA-256 esperado e referências identificáveis de proveniência e direitos.
- Quando o binding é fornecido, o coordinator valida independência entre RecordingId de origem e destino, integridade/hash do arquivo vocal antes de executar, revalida antes/depois de cada janela e exige que `AlignmentCandidate.SourceAudioSha256` corresponda ao hash vocal esperado. O hash de destino continua separado em `AudioSha256`.
- O relatório shadow expõe `SourceRecordingId` e `SourceAudioSha256` separadamente. Sem binding, o comportamento genérico legado permanece, mas adiciona `source_audio_identity_unbound`; isso não prova proveniência vocal e não pode ser usado como evidência vocal→instrumental. Hash vocal esperado incorreto é rejeitado antes de agendar a janela.
- Testes offline adicionados: hashes distintos de fonte e destino, mutação do vocal durante a janela e rejeição de candidato com hash vocal divergente.
- Commits do coordinator: `1782f0d` e `1e62da5`; testes: `fdb3349` e `5ee6e2e`. CI #3826 falhou no job Sync engine tests Ubuntu por dependência de tipo não incluído no projeto linked-source; corrigido em `023c8e6`. CI #3827 também falhou no teste incremental por fixture linked sem hashes físicos; corrigido em `9d2392f`. CI #3828 encontrou fixture adicional sem hashes físicos em `IncrementalVocalPlaybackGuardRegressionTests`; corrigido em `d3c60b5`. CI #3829 aguardando execução.
- As referências de direitos/proveniência são apenas identificadores fornecidos; este lote não verifica autenticidade, licença ou consentimento, não cria signer e não promove candidatos. Resultado permanece shadow-only/NeedsReview.
- Score acústico permanece 92/100; CI não substitui gravações autorizadas, dupla anotação/adjudicação, holdout ou teste físico.

---

## Lote 14I.1 — identidade física independente da fonte vocal e do playback (12/12/2026)

- Branch: `feature/ai-sync-original-left`; HEAD de implementação atual: `3f6ad8a58ebce939f4492b550b93962603858e80`.
- A sessão vinculada agora exige SHA-256 físico válido e separado para o WAV vocal de referência e para o WAV instrumental de playback. Os hashes não são comparados entre si; cada um é comparado apenas com o arquivo de seu próprio papel.
- `VocalPlaybackIncrementalSessionOrchestrator` calcula os dois hashes antes da extração e se abstém antes de chamar o extrator se qualquer arquivo divergir da identidade vinculada (`vocal_audio_identity_mismatch` / `playback_audio_identity_mismatch`). A verificação pós-extração existente continua invalidando a sessão se qualquer arquivo mudar durante o processamento.
- Os fingerprints das sequências continuam independentes e são verificados separadamente; identidade física não substitui identidade da sequência.
- Testes adicionados para divergência de hash vocal e instrumental antes da extração, além dos testes existentes para mutação durante extração, proveniência de sequência, cancelamento e revisão obsoleta.
- Commits sequenciais: `265bbd7` contrato; `788fb50` orquestrador; `0465a3b` fixtures; `6a02941` contrato tests; `bb1659e` mismatch tests.
- **Estado:** implementação enviada; CI #3826 / run `48991461454` detectou falha de compilação Linux porque o contrato de sessão referenciava `AlignmentEvidenceValidator`, ausente no conjunto de linked sources desse projeto. Correção isolou a validação SHA-256 no próprio contrato (`023c8e6`). CI #3827 / run `48991528040` encontrou uma segunda falha de fixture: o harness linked `PlaybackReferenceMapper.Tests` ainda criava `SourceBinding` sem os dois hashes físicos, fazendo a sessão abster antes da evidência acústica. Corrigido o fixture no commit `9d2392f` com hashes dos bytes de cada arquivo. CI #3828 / run `48991711943` avançou após corrigir o fixture principal, mas encontrou outro fixture linked (`IncrementalVocalPlaybackGuardRegressionTests`) que ainda não vinculava os hashes físicos. Corrigido no commit `d3c60b5`. CI #3829 / run a confirmar deve validar todos os fixtures; não declarar aprovado antes de todos os jobs exigidos ficarem verdes.
- **Limites:** testes de contrato/fixtures não demonstram sincronismo acústico real. Não houve alteração de UI/player/projeção nem promoção de candidato. Score acústico permanece 92/100. Evidência vocal→instrumental permanece unsigned/NeedsReview; direitos e consentimento reais, signer independente, trust anchor e validação física continuam pendentes.

---

## Auditoria de proveniência — fonte vocal versus playback instrumental

- `AlignmentCandidate` distingue `AudioSha256` e `SourceAudioSha256`. No fluxo vocal→instrumental, não assumir que os hashes são iguais: o primeiro pode identificar o playback instrumental de destino; o segundo pode identificar a gravação vocal de referência.
- `AlignmentRecoveryShadowRequest` atualmente recebe um único `AudioPath` (áudio de destino) e não recebe hash/path esperado da fonte vocal. O coordinator valida `candidate.AudioSha256` e `LyricsSha256`, mas não consegue vincular `SourceAudioSha256` a uma fonte vocal autorizada conhecida.
- Isso é uma lacuna de proveniência, não autorização para comparar ou igualar hashes. Próxima evolução deve introduzir identidade explícita da fonte vocal (hash, RecordingId/asset id e proveniência/consentimento), separada do playback instrumental, e validar ambos antes de qualquer evidência assinada ou promoção. Manter todos os resultados shadow-only/NeedsReview enquanto isso não existir.
- Nenhuma alteração de schema foi feita nesta auditoria; não presumir que o hash da fonte vocal é o hash do playback.

---

## Checkpoint de continuidade — 12/12/2026, #3817 aprovado (limites temporais do candidato)

- #3817 / run [48990109155](https://github.com/jabesguitar/Lyravoxen/actions/runs/48990109155), SHA `59679bfaf2bdf3c51aff7c8994d8876dea0373bc`: **SUCCESS 6/6**. Cloud Worker/Offline, Playwright, Sync Windows, Sync Ubuntu, Build Windows e Desktop UI Smoke Principal/FlaUI passaram.
- 14H.2 aprovado: `AlignmentRecoveryShadowCoordinator` rejeita candidato cujo `WordCue.EndSeconds` ultrapassa `AudioDurationSeconds + 0.05s`, mesmo quando os metadados de duração do candidato coincidem. Teste verifica abstenção por `InvalidDataException`.
- Integridade de arquivo de áudio também aprovada em #3816: hash SHA-256 revalidado antes/depois de cada janela; mutação retorna `Failed/recovery_audio_source_changed`, sem candidato, com issue explícita.
- #3816 / run 48989322538: SUCCESS 6/6; #3813 / run 48988365275: SUCCESS 6/6.
- Branch exclusiva `feature/ai-sync-original-left`; `main` intocada, Equipe congelada, Android/APK/DeX fora do escopo.
- Pesquisa de corpus em `docs/PESQUISA_CORPUS_CANTO_PTBR_E_GROUND_TRUTH_2026-12-12.md`; MSINGERS/UFRGS técnico mas licença/acesso não confirmados; CoVox NC-SA; JamendoLyrics sem PT-BR; DAMP-S-AG exige acordo Smule e é inglês. Nenhum áudio baixado/incorporado.
- Score acústico oficial permanece **92/100**. CI e fixtures sintéticas não provam sincronismo acústico real. Pendentes corpus autorizado PT-BR, anotação dupla/adjudicação/holdout, direitos de gravação/composição, signer independente e trust anchor de produção.
- Próxima ação: auditar semântica de identidade do candidate/source audio hash e agregação de resultados de múltiplas janelas, sem alterar promoção ou sincronismo em produção.

---

## Checkpoint de continuidade — 12/12/2026, #3816 verde e #3817 em validação

- #3816 / run [48989322538](https://github.com/jabesguitar/Lyravoxen/actions/runs/48989322538), SHA `4ebbcdb28dd8b7faba5b3155d1af6b103a1cf3c9`: **SUCCESS 6/6**. Cloud Worker/Offline, Playwright, Sync Windows/Ubuntu, Build Windows e Desktop UI Smoke Principal/FlaUI passaram.
- A integridade do áudio no `AlignmentRecoveryShadowCoordinator` foi reforçada: SHA-256 revalidado antes/depois de cada janela; mutação vira `Failed/recovery_audio_source_changed`, sem candidato, e adiciona issue explícita. A tentativa permanece registrada.
- Nova lacuna identificada: o coordinator validava a timeline de retorno com `WordCueTimelineValidator`, mas não verificava se as palavras do candidato ultrapassavam `AudioDurationSeconds`. A validação foi reforçada e o teste N9.2 agora rejeita cue de sucesso fora da duração real.
- Commit `59679bfaf2bdf3c51aff7c8994d8876dea0373bc` contém a correção e o teste. CI #3817 / run [48990109155](https://github.com/jabesguitar/Lyravoxen/actions/runs/48990109155) está na fila; não considerar aprovado até terminar.
- #3814 e #3815 falharam em versões intermediárias que lançavam InvalidDataException durante mutação de áudio; o tratamento estruturado foi corrigido e aprovado em #3816.
- Branch exclusiva `feature/ai-sync-original-left`; `main` intocada, Equipe congelada, Android/APK/DeX fora do escopo. Sem alterações de player/UI/timeline ativa.
- Pesquisa de corpus em `docs/PESQUISA_CORPUS_CANTO_PTBR_E_GROUND_TRUTH_2026-12-12.md`; MSINGERS/UFRGS técnico mas licença/acesso não confirmados; CoVox NC-SA; JamendoLyrics sem PT-BR; DAMP-S-AG exige acordo Smule e é inglês. Nenhum áudio baixado/incorporado.
- Score acústico oficial permanece **92/100**. CI e fixtures sintéticas não provam sincronismo acústico real. Pendentes corpus autorizado PT-BR, anotação dupla/adjudicação/holdout, direitos das gravações/composições, signer independente e trust anchor de produção.
- Próxima ação: validar #3817; depois auditar identidade de áudio/letra e resultados quando múltiplas janelas são executadas, sem permitir promoção de candidato unsigned.

---

## Checkpoint de continuidade — 12/12/2026, #3816 aprovado (integridade do áudio)

- #3816 / run [48989322538](https://github.com/jabesguitar/Lyravoxen/actions/runs/48989322538), SHA `4ebbcdb28dd8b7faba5b3155d1af6b103a1cf3c9`: **SUCCESS 6/6**. Cloud Worker/Offline, Playwright/Remote Control, Sync Windows, Sync Ubuntu, Build Windows (ZIP/installer/artefatos) e Desktop UI Smoke Principal/FlaUI passaram.
- Correção aprovada: `AlignmentRecoveryShadowCoordinator` recalcula SHA-256 do áudio antes e depois de cada janela. Se o arquivo muda, devolve resultado estruturado `Failed/recovery_audio_source_changed`, sem candidato, e registra `recovery_audio_source_changed_during_window`; tentativa fica visível no relatório. Não deixa exceção escapar do executor.
- #3814 e #3815 falharam porque a primeira versão da proteção lançou `InvalidDataException` fora do executor; a falha foi corrigida em #3816 sem enfraquecer o teste.
- #3813 / run 48988365275 também SUCCESS 6/6, com os limites do planner 14G.3.
- Branch exclusiva `feature/ai-sync-original-left`; `main` intocada, Equipe congelada, Android/APK/DeX fora do escopo. Sem mudanças de player/UI/timeline ativa.
- Pesquisa de corpus em `docs/PESQUISA_CORPUS_CANTO_PTBR_E_GROUND_TRUTH_2026-12-12.md`; MSINGERS/UFRGS técnico mas licença/acesso não confirmados; CoVox NC-SA; JamendoLyrics sem PT-BR; DAMP-S-AG inglês e acordo Smule. Nenhum áudio baixado/incorporado.
- Score acústico oficial permanece **92/100**. CI e testes sintéticos não provam sincronismo acústico real. Pendentes corpus autorizado PT-BR, anotação dupla/adjudicação/holdout, direitos das gravações/composições, signer independente e trust anchor de produção.
- Próxima ação: auditar a semântica de identidade do relatório quando múltiplas janelas são executadas e a integridade do áudio entre janelas, mantendo abstenção e sem promoção de candidato unsigned.

---

## Checkpoint de continuidade — 12/12/2026, mutação de áudio no shadow recovery e #3816

- #3813 / run [48988365275](https://github.com/jabesguitar/Lyravoxen/actions/runs/48988365275): **SUCCESS 6/6**. 14G.3 (limites do planner) aprovado em Windows/Ubuntu, Worker/Offline, Playwright, build e FlaUI.
- Nova auditoria identificou que `AlignmentRecoveryShadowCoordinator` calculava SHA-256 do áudio uma única vez e não revalidava antes/depois das janelas. Uma delegate poderia alterar o arquivo e tentar devolver candidato com o hash antigo.
- #3814 / run [48989183296](https://github.com/jabesguitar/Lyravoxen/actions/runs/48989183296), commit `3ddcc7e`: FAILURE no Cloud Worker/Offline; Sync Windows/Ubuntu e Playwright passaram. A revalidação detectou corretamente a mutação, mas lançou `InvalidDataException` para fora do executor e abortou o harness. Causa registrada no log: `Recovery audio source changed during window execution.`
- #3815 / run [48989203073](https://github.com/jabesguitar/Lyravoxen/actions/runs/48989203073), commit `9f8a27a`: ainda em execução no checkpoint, validando a versão intermediária; não contabilizar como aprovada.
- Correção de tratamento no commit `4ebbcdb28dd8b7faba5b3155d1af6b103a1cf3c9`: a mutação agora é retornada como resultado estruturado `Failed/recovery_audio_source_changed`, sem candidato, e adiciona issue explícita `recovery_audio_source_changed_during_window`. A tentativa fica registrada; não lança exceção para fora do executor.
- CI #3816 / run [48989322538](https://github.com/jabesguitar/Lyravoxen/actions/runs/48989322538) está pendente e deve validar o tratamento estruturado. Não marcar mutação de áudio como aprovada até #3816 ficar verde.
- Branch autorizada `feature/ai-sync-original-left`; `main` intocada, Equipe congelada, Android/APK/DeX fora do escopo. Sem mudanças de player/UI/timeline ativa.
- Pesquisa de corpus registrada em `docs/PESQUISA_CORPUS_CANTO_PTBR_E_GROUND_TRUTH_2026-12-12.md`; MSINGERS/UFRGS com licença/acesso não confirmados; CoVox NC-SA; JamendoLyrics não lista PT-BR; DAMP-S-AG exige acordo Smule e é inglês. Nenhum áudio baixado.
- Score acústico oficial permanece **92/100**. CI e fixtures sintéticas não validam sincronismo acústico real. Pendentes corpus autorizado PT-BR, anotação dupla/adjudicação/holdout, direitos das gravações/composições, signer independente e trust anchor de produção.
- Próxima ação: fechar #3815 e #3816; corrigir pela causa-raiz se necessário. Depois revisar identidade estável entre múltiplas janelas sem permitir promoção de candidato unsigned.

---

## Checkpoint de continuidade — 12/12/2026, #3813 verde e proteção de identidade de áudio em #3815

- #3813 / run [48988365275](https://github.com/jabesguitar/Lyravoxen/actions/runs/48988365275), SHA `92830ce5ce088d2ee326e056ab294757c13062fb`: **SUCCESS 6/6**. Sync Windows/Ubuntu, Cloud Worker/Offline, Playwright, Build Windows e Desktop UI Smoke Principal/FlaUI passaram.
- 14G.3 aprovado: planner segmenta janelas para respeitar `maximumWindowSeconds`, omite cue individual oversized com issue `retry_window_cue_exceeds_maximum_window`, limita quantidade e reporta `retry_window_limit_reached`. Cobertura também exige que as janelas continuem `ShadowOnly`.
- Nova auditoria encontrou uma lacuna de integridade em `AlignmentRecoveryShadowCoordinator`: o SHA-256 do áudio era calculado antes da execução, mas não revalidado durante a execução das janelas. Uma delegate poderia modificar o arquivo e devolver um candidato referenciado ao hash antigo.
- Correção/teste em `3ddcc7e0f731f0da6da79c94a0eaef184dcda7e9` e `9f8a27a2e531ec1cab0752615cddf42d71311d26`: o coordinator revalida SHA-256 antes e depois de cada janela; mutação do arquivo gera rejeição fail-closed, sem candidato aprovado. Teste verifica que a tentativa fica registrada como Failed. CI #3815 / run [48989203073](https://github.com/jabesguitar/Lyravoxen/actions/runs/48989203073) está pendente/iniciando; não considerar aprovado ainda.
- Branch exclusiva `feature/ai-sync-original-left`; `main` intocada, Equipe congelada, Android/APK/DeX fora do escopo. Nenhum player/UI/timeline ativa alterados.
- Pesquisa de corpus em `docs/PESQUISA_CORPUS_CANTO_PTBR_E_GROUND_TRUTH_2026-12-12.md`; MSINGERS/UFRGS é candidato técnico, licença/acesso não confirmados; CoVox NC-SA; JamendoLyrics não lista PT-BR; DAMP-S-AG exige acordo Smule e é inglês. Nenhum áudio baixado/incorporado.
- Score acústico oficial permanece **92/100**. CI e fixtures sintéticas não comprovam sincronismo acústico real. Permanecem pendentes corpus autorizado PT-BR, dupla anotação/adjudicação/holdout, direitos de gravação/composição, signer independente e trust anchor de produção.
- Próxima ação: validar #3815; se verde, revisar se identidade de RecordingId, áudio e letra permanece estável entre janelas múltiplas e se qualquer mudança invalida todo o relatório, sem promover candidato unsigned.

---

## Checkpoint de continuidade — 12/12/2026, 14G.3 aprovado (#3813)

- #3813 / run [48988365275](https://github.com/jabesguitar/Lyravoxen/actions/runs/48988365275), SHA `92830ce5ce088d2ee326e056ab294757c13062fb`: **SUCCESS 6/6**. Sync Windows, Sync Ubuntu, Cloud Worker/Offline, Playwright, Build Windows (ZIP/installer/artifact verification) e Desktop UI Smoke Principal/FlaUI passaram.
- 14G.3 aprovado: o planner divide segmentos longos em janelas dentro de `maximumWindowSeconds`; omite cues individuais que não cabem e registra `retry_window_cue_exceeds_maximum_window`; limita quantidade de janelas e reporta `retry_window_limit_reached`. Testes cobrem divisão, cue oversized, contagem máxima e manutenção de `ShadowOnly`.
- #3811 / run 48988284049 falhou por ausência da declaração local `issues` após a refatoração; causa corrigida em `92830ce`. #3812 foi cancelado na fila ao ser substituído pela execução com correção.
- Último conjunto de validações aprovado: #3810 e #3813, ambos SUCCESS 6/6.
- Branch exclusiva `feature/ai-sync-original-left`; `main` intocada, Equipe congelada, Android/APK/DeX fora do escopo. Sem alterações de player, UI ou timeline ativa.
- Pesquisa de corpus em `docs/PESQUISA_CORPUS_CANTO_PTBR_E_GROUND_TRUTH_2026-12-12.md`; MSINGERS/UFRGS é candidato técnico mas licença/acesso atuais não confirmados; CoVox NC-SA, JamendoLyrics não lista PT-BR, DAMP-S-AG exige acordo Smule. Nenhum áudio foi baixado/incorporado.
- Score acústico oficial permanece **92/100**. CI/testes sintéticos não comprovam sincronismo acústico real. Pendentes corpus autorizado PT-BR, dupla anotação/adjudicação/holdout, direitos de gravação/composição, signer independente e trust anchor de produção.
- Próxima ação: revisar os limites de merge de janelas sobrepostas e o vínculo de identidade do retry plan (candidate, engine, occurrence, audio hash), sem duplicar serviços e sem promover candidato unsigned.

---

## Checkpoint de continuidade — 12/12/2026, 14G.3 corrigido e #3813 pendente

- Última execução terminal aprovada: #3810 / run [48987519658](https://github.com/jabesguitar/Lyravoxen/actions/runs/48987519658), SHA `d8cf1c950c6356524ee2ed0efca1e8eef41f9999`: **SUCCESS 6/6**.
- 14G.3 adiciona segmentação de janelas de deriva para respeitar `maximumWindowSeconds`, omite cue individual que não cabe no limite com issue `retry_window_cue_exceeds_maximum_window`, e reporta `retry_window_limit_reached` ao truncar a quantidade. Testes cobrem divisão de segmentos, cue oversized e limite de contagem.
- #3811 / run [48988284049](https://github.com/jabesguitar/Lyravoxen/actions/runs/48988284049), SHA `1bfcf9c298c58e456e41f8f3ce50d017722bad35`: FAILURE no Cloud Worker / Offline tests, quatro CS0103 porque a lista `issues` não havia sido declarada antes do novo uso no planner. Sync Windows/Ubuntu e Playwright passaram; build e FlaUI foram pulados.
- Correção aplicada no commit `92830ce5ce088d2ee326e056ab294757c13062fb`: inicializa `issues` antes da segmentação. CI #3813 / run [48988365275](https://github.com/jabesguitar/Lyravoxen/actions/runs/48988365275) está pendente para validar a correção. #3812 foi cancelada automaticamente enquanto aguardava na fila, substituída por #3813.
- Nenhum código de player/UI, Android/APK/DeX ou branch Equipe foi alterado. Branch autorizada segue `feature/ai-sync-original-left`; `main` intocada.
- Pesquisa de corpus: `docs/PESQUISA_CORPUS_CANTO_PTBR_E_GROUND_TRUTH_2026-12-12.md`; MSINGERS/UFRGS tem maior aderência técnica, mas licença/acesso atual não confirmados. Não baixar nem incorporar gravações sem autorização. CoVox é CC BY-NC-SA; JamendoLyrics não lista PT-BR; DAMP-S-AG exige acordo Smule e é inglês.
- Score acústico oficial permanece **92/100**. Testes sintéticos/CI não provam sincronismo acústico real. Pendentes: corpus autorizado, anotação dupla/adjudicação/holdout, direitos das gravações e composições, signer independente e trust anchor de produção.
- Próxima ação: validar #3813; se verde, auditar o contrato de segmentação/merge sem duplicar serviços nem promover candidato unsigned.

---

## Checkpoint de continuidade — 12/12/2026, #3810 verde e 14G.3 em validação

- Última execução terminal aprovada: #3810 / run [48987519658](https://github.com/jabesguitar/Lyravoxen/actions/runs/48987519658), SHA `d8cf1c950c6356524ee2ed0efca1e8eef41f9999`: **SUCCESS 6/6** (Cloud Worker/Offline, Playwright, Sync Windows, Sync Ubuntu, Build Windows, Desktop UI Smoke Principal/FlaUI).
- 14G.2: correção validada para prazo global de retry. O coordenador não passa mais remaining budget negativo à política após tentativa tardia; preserva a tentativa em diagnóstico e devolve timeout final. Executor rejeita resposta tardia e propaga cancelamento externo. #3810 passou todos os jobs.
- 14G.3: commit de implementação `1bfcf9c298c58e456e41f8f3ce50d017722bad35` limita cada janela ao máximo configurado, omite cue individual que não cabe no limite e registra `retry_window_cue_exceeds_maximum_window`; mantém janelas separadas dentro do teto e reporta `retry_window_limit_reached` quando o número de janelas é truncado.
- Testes adicionais/asserção shadow-only no commit `20316943a19ceb88b97ab65825e2a1e54b09bf3b`. CI #3812 / run [48988301767](https://github.com/jabesguitar/Lyravoxen/actions/runs/48988301767) foi disparada e está pendente/iniciando; 14G.3 ainda **não** está aprovada.
- Pesquisa de corpus registrada em `docs/PESQUISA_CORPUS_CANTO_PTBR_E_GROUND_TRUTH_2026-12-12.md`; MSINGERS/UFRGS é candidato técnico, mas licença/acesso atuais não confirmados. CoVox CC BY-NC-SA; JamendoLyrics não lista PT-BR; DAMP-S-AG exige acordo Smule e é inglês. Nenhum áudio baixado/incorporado.
- Branch exclusiva: `feature/ai-sync-original-left`; `main` intocada, Equipe congelada, Android/APK/DeX fora do escopo.
- Score acústico oficial permanece **92/100**. Testes sintéticos e CI não provam sincronismo acústico real. Permanecem corpus autorizado PT-BR, anotação dupla/adjudicação/holdout, direitos de gravação/composição, signer independente e trust anchor de produção.
- Próxima ação: validar #3812; corrigir eventual falha pela causa-raiz. Não duplicar planner/retry services nem avançar candidate promotion unsigned.

---

## Checkpoint de continuidade — 12/12/2026, CI #3810 aprovado e pesquisa de corpus registrada

- #3810 / run [48987519658](https://github.com/jabesguitar/Lyravoxen/actions/runs/48987519658), SHA `d8cf1c950c6356524ee2ed0efca1e8eef41f9999`: **SUCCESS 6/6**. Cloud Worker/Offline, Playwright/Remote Control, Sync Windows, Sync Ubuntu, Build Windows e Desktop UI Smoke Test Principal/FlaUI passaram.
- Correção validada: `ShadowAlignmentRetryCoordinator` não envia mais orçamento negativo à política após tentativa tardia; preserva a tentativa original para diagnóstico e converte o resultado final para timeout quando o deadline global expira. O executor rejeita resultado tardio e mantém cancelamento externo separado do timeout. Teste usa delegate não cooperativa que ignora CancellationToken e retorna após deadline.
- #3809 / run 48987392392 falhou inicialmente na etapa Offline por `ArgumentOutOfRangeException(remainingGlobalBudget)`; a causa-raiz foi corrigida no commit `d8cf1c9` e a suíte completa passou em #3810.
- #3808 / run 48986444640: SUCCESS 6/6, incluindo build/installer e FlaUI. #3805 também SUCCESS 6/6.
- Pesquisa de corpus criada em `docs/PESQUISA_CORPUS_CANTO_PTBR_E_GROUND_TRUTH_2026-12-12.md`. MSINGERS/UFRGS é candidato técnico de canto coral brasileiro com mix, vozes separadas e pitch tracks, mas acesso/licença atual não confirmados. CoVox tem PT-BR, mas licença NC-SA e não traz word-level ground truth confirmado. JamendoLyrics oferece timestamps palavra-a-palavra, mas não inclui PT-BR entre os idiomas publicados. DAMP-S-AG exige Smule Research Data License Agreement e é inglês. Nenhum áudio foi baixado ou incorporado.
- Branch exclusiva: `feature/ai-sync-original-left`; `main` intocada, Equipe congelada, Android/APK/DeX fora do escopo. Não duplicar serviços existentes.
- Score acústico oficial permanece **92/100**. CI/testes sintéticos não demonstram sincronismo acústico real. Permanecem pendentes corpus autorizado PT-BR, anotação dupla/adjudicação/holdout, direitos de composição e gravação, signer independente e trust anchor de produção.
- Próxima ação: ampliar cobertura de limites do planner (limite de quantidade e segmentação de janelas) apenas se as regras existentes confirmarem o contrato; depois revisar vínculo de identidade entre áudio, arranjo e playback sem habilitar promoção de candidatos unsigned.

---

## Nota de pesquisa — corpus PT-BR e ground truth, 12/12/2026

- Pesquisa registrada em `docs/PESQUISA_CORPUS_CANTO_PTBR_E_GROUND_TRUTH_2026-12-12.md`.
- Candidato técnico prioritário: MSINGERS/UFRGS (10 excertos corais brasileiros, mix e vozes separadas, trilhas de pitch pYIN e partituras); acesso atual e licença dos áudios não confirmados. Não baixar/incorporar até verificar direitos e termos.
- CoVox oferece vocalizações de canto em PT-BR, mas é CC BY-NC-SA e não fornece ground truth lexical palavra-a-palavra; verificar direitos das composições. JamendoLyrics tem timestamps palavra-a-palavra, mas idiomas listados são EN/FR/DE/ES, não PT-BR. Vocadito tem F0/notas/letras e CC BY 4.0, mas PT-BR não confirmado e sem word timestamps confirmados. DAMP-S-AG é inglês, exige Smule Research Data License Agreement e não é corpus PT-BR.
- Nenhum áudio foi baixado, nenhum conjunto foi aceito e nenhuma licença foi aceita em nome do usuário. Pesquisa não altera o score acústico 92/100 nem o status de trust anchor.

---

## Checkpoint de continuidade — 12/12/2026, #3809 falha diagnosticada e #3810 em validação

- #3808 / run [48986444640](https://github.com/jabesguitar/Lyravoxen/actions/runs/48986444640), SHA `674d57aede09adf017bbf5482fc841e510fa4a9e`: **SUCCESS 6/6**. Build Windows, pacote ZIP, instalador e Desktop UI Smoke Test (Principal/FlaUI) passaram, além de Cloud Worker, Playwright e Sync Windows/Ubuntu. A cobertura 14G.1 do planner passou após ajustar a janela para 12,4s.
- #3809 / run [48987392392](https://github.com/jabesguitar/Lyravoxen/actions/runs/48987392392), SHA `9e89b29d6b6a8cf28eec17f117ba58bc88ce8336`: **FAILURE** no job Cloud Worker / etapa `Test offline media service`; Playwright e Sync Windows/Ubuntu passaram; build e FlaUI foram pulados por dependência. A causa-raiz do teste foi reproduzida: delegate de janela que ignora o CancellationToken retorna depois do prazo; `ShadowAlignmentRetryCoordinator` calculava tempo restante negativo e o passava a `ShadowAlignmentRetryPolicy.Evaluate`, gerando `ArgumentOutOfRangeException(remainingGlobalBudget)`.
- Teste que expôs o defeito e proteção no executor foram introduzidos em `9e89b29d6b6a8cf28eec17f117ba58bc88ce8336`: resultado tardio não deve ser exposto como sucesso; a tentativa original permanece no histórico diagnóstico; cancelamento externo antes da janela deve ser propagado.
- Correção da causa-raiz no commit `d8cf1c950c6356524ee2ed0efca1e8eef41f9999`: após cada tentativa, o coordenador calcula o orçamento restante uma vez; se expirou, converte o resultado final em `TimedOut/retry_global_budget_exhausted` sem chamar a política com tempo negativo. Preserva a tentativa original em `Attempts`. Também verifica cancelamento externo antes de avaliar a política e trata cancelamento durante o delay por orçamento como timeout controlado.
- CI #3810 / run [48987519658](https://github.com/jabesguitar/Lyravoxen/actions/runs/48987519658) está em andamento para validar a correção. No checkpoint, Sync Windows, Sync Ubuntu, Cloud Worker e Playwright estavam em execução.
- Branch exclusiva: `feature/ai-sync-original-left`; `main` intocada, Equipe congelada, Android/APK/DeX fora do escopo. Não duplicar planner, retry policy, coordinator ou executor.
- Score acústico oficial permanece **92/100**. Todos os casos acima são testes sintéticos/contratuais; sincronismo real segue bloqueado por falta de corpus PT-BR autorizado, anotação dupla/adjudicação/holdout, signer independente e trust anchor de produção.
- Próxima ação: fechar #3810; se verde, avançar para o próximo critério registrado sem reabrir cobertura já aprovada. Corrigir regressões pela causa-raiz, sem afrouxar testes.

---

## Checkpoint de continuidade — 12/12/2026, #3808 concluído e #3809 em validação

- #3808 / run [48986444640](https://github.com/jabesguitar/Lyravoxen/actions/runs/48986444640), SHA `674d57aede09adf017bbf5482fc841e510fa4a9e`: **SUCCESS 6/6**. Passaram Cloud Worker, Playwright/Remote Control, Sync Windows, Sync Ubuntu, Build Windows e Desktop UI Smoke Test (Principal/FlaUI). A etapa `Test cue timeline` passou após corrigir a fixture de limite da janela para 12,4s.
- O teste 14G.1 agora cobre janela shadow limitada para deriva temporal, comparação limpa sem retry e cues fora da duração do áudio. Evidência sintética/contratual; não valida sincronismo acústico real.
- Próxima lacuna concreta encontrada na auditoria do executor: `AlignmentRecoveryWindowExecutor` aguardava a delegate de janela sem rejeitar explicitamente uma resposta que só retornasse depois do prazo global quando a delegate ignorava o CancellationToken. Isso poderia expor sucesso tardio com o orçamento já esgotado.
- Correção/testes no commit `9e89b29d6b6a8cf28eec17f117ba58bc88ce8336` (`fix(sync): reject recovery results after global budget`): após a tentativa, o executor verifica cancelamento externo e prazo global; resultado tardio é representado como `TimedOut/retry_global_budget_exhausted`, preservando a tentativa original para diagnóstico. Adicionados testes de delegate não cooperativa que retorna depois do deadline e de cancelamento externo antes de executar a janela. Nenhuma UI/player/cue ativa foi alterada.
- CI #3809 / run [48987392392](https://github.com/jabesguitar/Lyravoxen/actions/runs/48987392392) está em andamento. Jobs Playwright, Cloud Worker e Sync Windows/Ubuntu iniciaram; aguardar build e smoke test para considerar o lote validado.
- Branch exclusiva: `feature/ai-sync-original-left`; `main` intocada, Equipe congelada, Android/APK/DeX fora do escopo.
- Serviços de retry e executor já existiam; não duplicar. Testes N7.4/N9.1/N9.2 já cobrem política, retry transitório, orçamento do coordinator, execução shadow e vínculo de identidade. Nova cobertura limita-se ao deadline no executor e cancelamento externo.
- Evidência vocal→instrumental continua unsigned/NeedsReview; não há signer independente nem trust anchor de produção confirmado. Manter abstenção e revisão humana. Score acústico oficial permanece **92/100**.
- Próxima ação: acompanhar #3809; corrigir eventual falha pela causa-raiz. Se verde, seguir para o próximo critério registrado de runtime/identidade e integração real, sem inventar lotes nem duplicar componentes.

---

## Nota de correção preventiva — 12/12/2026, fixture do planner

- Após o commit `c580d96`, revisão do cálculo da janela identificou que o planner usa os tempos da timeline original, não os tempos da candidata. O fim esperado da janela é `11.4 + 1.0 = 12.4s`, e não 12.9s.
- Corrigido no commit `674d57aede09adf017bbf5482fc841e510fa4a9e`: assertion ajustada para 12.4s, sem mudança no planner nem em código de produção.
- A workflow #3807 / run 48986353900 permanece ativa no SHA anterior por serialização de branch (`cancel-in-progress: false`). O commit `674d57a` deverá ser validado na execução subsequente, após #3807 concluir. Não marcar teste como verde antes disso.
 
---

## Checkpoint de continuidade — 12/12/2026, recuperação #3806 → #3807

- #3805 / run [48985088525](https://github.com/jabesguitar/Lyravoxen/actions/runs/48985088525), commit `473ae0647dae7c6939922c50ae8eee60d7122e7a`: **SUCCESS 6/6**.
- #3806 / run [48985998002](https://github.com/jabesguitar/Lyravoxen/actions/runs/48985998002), commit `dd6916b6a85980d1191df020135a6caa1e172019`: **FAILURE** somente na etapa `Test cue timeline`. Causa-raiz observada no log: quatro erros CS8858 porque `WordCue` é classe, não record; a fixture usou `with`. Build principal, Qwen offline, Rust/adblock, asset checks e jobs Sync Windows/Ubuntu, Cloud Worker e Playwright passaram; a etapa de timeline impediu empacotamento e smoke test.
- Correção enviada no commit `c580d96b35f2622b3ab20c9320f514931995dc82`: os quatro objetos da fixture agora são instanciados explicitamente com `new WordCue`, sem sintaxe `with` e sem alteração de produção.
- CI #3807 / run [48986353900](https://github.com/jabesguitar/Lyravoxen/actions/runs/48986353900) foi iniciado para o commit de correção. Estado no momento do registro: jobs Cloud Worker, Playwright, Sync Ubuntu e Sync Windows em execução; aguardar build e smoke test terminais.
- A cobertura de recuperação planejada verifica: janela limitada para drift medido, ausência de retry para comparação limpa e abstenção quando cues excedem duração de áudio. É cobertura sintética/contratual, não evidência de sincronismo musical real.
- Serviços existentes confirmados: `AlignmentRecoveryWindowPlanner`, `VocalAlignmentDiagnosticsService`, `ShadowAlignmentRetryPolicy`, `ShadowAlignmentRetryCoordinator`, `AlignmentRecoveryWindowExecutor`. Não duplicar. Cobertura dedicada do planner foi adicionada; retry policy/coordinator/executor ainda requerem análise e cobertura futura.
- Branch única: `feature/ai-sync-original-left`. Não alterar `main`, não fazer merge, manter Equipe congelada, não alterar Android/APK/DeX.
- Artefatos vocais permanecem unsigned/NeedsReview; signer independente e trust anchor de produção não comprovados. Manter abstenção/revisão humana. Score acústico oficial permanece **92/100**; não aumentar por testes sintéticos ou CI.
- Próxima ação: confirmar #3807; se verde, fechar a cobertura do planner e avançar para retry policy/coordinator/executor sem alterar a semântica de cancelamento antes de especificá-la.
 
---

## Checkpoint de continuidade — 12/12/2026, CI #3805 e cobertura de recuperação

- Último CI terminal confirmado: Windows build #3805 / run [48985088525](https://github.com/jabesguitar/Lyravoxen/actions/runs/48985088525), commit `473ae0647dae7c6939922c50ae8eee60d7122e7a`, **SUCCESS 6/6**. Passaram Playwright/Remote Control, Sync Windows, Cloud Worker, Sync Ubuntu, Build Windows e Desktop UI Smoke Test (Principal/FlaUI).
- #3805 validou os testes de abstenção para divergência de proveniência da sequência instrumental (`playback_sequence_provenance_mismatch`) e alteração do WAV vocal durante a extração (`audio_file_changed_during_extraction`). São testes sintéticos/contratuais; não comprovam alinhamento acústico em gravações reais.
- Próxima cobertura adicionada na Principal: commit `dd6916b6a85980d1191df020135a6caa1e172019` (`test(sync): cover bounded acoustic recovery window planning`). O diff inclui somente links de fontes já existentes no projeto de testes e casos para janela de deriva limitada, comparação limpa sem retry e cues fora da duração do áudio. **CI deste commit ainda não foi observado; não marcar como aprovado.**
- Auditoria de arquitetura: `AlignmentRecoveryWindowPlanner`, `VocalAlignmentDiagnosticsService`, `ShadowAlignmentRetryPolicy`, `ShadowAlignmentRetryCoordinator` e `AlignmentRecoveryWindowExecutor` já existem. Não duplicar serviços. A cobertura recém-adicionada é do planner; retry policy/coordinator/executor continuam sem cobertura dedicada identificada.
- Branch exclusiva: `feature/ai-sync-original-left`. Não alterar `main`, não fazer merge, manter Equipe congelada, não alterar Android/APK/DeX.
- Evidência vocal→instrumental continua unsigned/NeedsReview; não há signer independente nem trust anchor de produção comprovado. Manter abstenção e revisão humana. Não declarar sincronismo real concluído.
- Score acústico oficial permanece **92/100**. Permanecem pendentes corpus PT-BR autorizado, anotação dupla/adjudicação/holdout, signer e trust legítimos e validação física em CPU.
- Próxima ação: obter CI terminal do commit `dd6916b`; corrigir eventual falha pela causa-raiz. Se passar, adicionar cobertura proporcional para retry policy/coordinator/executor, com semântica de cancelamento e orçamento explicitamente testada; não alterar comportamento de produção sem contrato.
 
---

## Checkpoint de continuidade — 12/12/2026, CI #3804

- Último código validado: commit `8cb465daeffe26f42a61dd2258f16e3397c656a5`, Windows build #3804 / run [48984410334](https://github.com/jabesguitar/Lyravoxen/actions/runs/48984410334), **SUCCESS 6/6**.
- Causa da #3803: `LyricOccurrenceIndexer` existia em `src/Lyravoxen.Desktop/Services`, mas não estava incluído por linked source em `tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj`. Correção: adicionar somente a inclusão explícita do arquivo de produção; sem duplicar implementação ou modificar algoritmo/testes.
- Jobs aprovados em #3804: Cloud Worker, Sync Ubuntu, Playwright/Remote Control, Sync Windows, Build Windows e Desktop UI Smoke Test (Principal/FlaUI).
- Escopo do commit: somente `tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj`.
- Branch exclusiva permanece `feature/ai-sync-original-left`. Não alterar `main`, não fazer merge, manter Equipe congelada, não alterar Android/APK/DeX.
- Auditoria da integração acústica: orquestrador incremental e produtor de candidatos existem; candidatos continuam unsigned/NeedsReview. Provider assinado exige chaves públicas provisionadas pelo host. Não foi comprovado signer independente nem trust anchor de produção; manter abstenção. Não declarar transferência vocal→instrumental como funcional em produção.
- Score acústico oficial permanece 92/100; CI verde valida compilação/testes do commit, não sincronismo acústico real. Permanecem necessários corpus PT-BR autorizado, dupla anotação/adjudicação/holdout, signer/trust legítimos e testes físicos em CPU.
- Próxima ação: auditar a cobertura dos contratos já existentes e selecionar a próxima lacuna de software independente, sem duplicar serviços, sem inventar novos números de lote e sem reabrir critérios já aprovados.

---

## Correção de fixture — 12/12/2026
- Revisão do diff pós-commit detectou que os novos casos de texto haviam sido serializados com escape duplicado (`\\n`/`\\r`) em C#. Corrigido para escapes C# de newline reais (`\n`/`\r\n`) antes da execução de CI. A primeira revisão não foi considerada teste executado.

---

## Checkpoint de continuidade — 12/12/2026, execução automatizada 09:57 BRT

- HEAD remoto confirmado antes desta rodada: `abc33ef9c154153431c626fdc4d81f20c9b5139f` na branch `feature/ai-sync-original-left`. Runs #3800 (`48966053461`) e #3801 (`48966056430`) concluíram SUCCESS; seis jobs em cada execução.
- Auditoria: `ArrangementSubsequenceMatcher` (04.3), `TempoWarpedChromaSubsequenceMatcher` e `VocalAlignmentComparisonService` já existem; não foram duplicados. `LyricOccurrenceIndexer` já preserva `SectionId`, `OccurrenceId`, offsets e stanza, mas não tinha cobertura direta dedicada no arquivo de testes localizado.
- Rodada atual: acrescentada cobertura direcionada ao `SyncBatch044To046Tests.cs` para cabeçalhos de seção não cantados, ocorrências repetidas de refrão, offsets de caracteres e CRLF/stanza. Não houve alteração de lógica de produção, UI, player, scheduler, cues ativos ou projeção.
- Os novos testes ainda dependem de CI; não declarar aprovação antes do run terminal. Fixtures são texto determinístico, não evidência acústica.
- Score acústico oficial permanece 92/100. Permanecem pendentes gravações PT-BR autorizadas com anotação dupla/adjudicação/holdout, signer independente e trust anchor legítimo, além de testes físicos em CPU.
- Próxima ação: verificar o CI da alteração; se verde, encerrar a lacuna de cobertura lexical 04.4 e avançar somente para o critério de software ainda não coberto, sem reabrir 04.3 ou os testes 04.1b.

---

> Antes de continuar, consulte [AGENTS.md](AGENTS.md) e siga o protocolo obrigatório de continuidade do repositório.

# RETOMADA ATUAL — LYRAVOXEN (12/12/2026)

## CHECKPOINT MAIS RECENTE — atualização após CI #3797
- **Pedido do usuário:** avançar o Lyravoxen Principal com rapidez, preservando as decisões acumuladas. O usuário prefere continuar pelo navegador do ChatGPT porque a sessão Desktop não deixou o progresso visível; nenhum comando local é necessário para acompanhar o trabalho.
- **Branch única de desenvolvimento:** `feature/ai-sync-original-left`. A Equipe permanece congelada até a cópia final. Não alterar `main`, Android/APK/DeX.
- **Correção de identidade assíncrona:** commits de código `e441daf`, `1667b66`, `49008d3`; regressões estáticas `b5ed48c`, `d6f921a`. Busca de perfil revalida token, instância do vídeo e VideoId depois dos awaits; candidata de catálogo carrega VideoId próprio e é conferida no clique; trocas para YouTube e áudio local invalidam buscas/candidatas anteriores. Cues salvos, timeline, scheduler, motores e projeção não foram alterados.
- **CI final:** [Windows build #3797 / run 48931940251](https://github.com/jabesguitar/Lyravoxen/actions/runs/48931940251) — **SUCCESS 6/6** no commit de código `d6f921ab5d92adba98468b83219116710bbd93bb`. Passaram Cloud Worker, Playwright/controle remoto, Sync Ubuntu, Sync Windows, build Windows e smoke test Desktop/FlaUI.
- **Artefatos Principal publicados e ativos até 12/03/2027 04:39 UTC:** [Windows x64](https://github.com/jabesguitar/Lyravoxen/actions/runs/48931940251/artifacts/16599295427), [portable](https://github.com/jabesguitar/Lyravoxen/actions/runs/48931940251/artifacts/16599390105), [instalador](https://github.com/jabesguitar/Lyravoxen/actions/runs/48931940251/artifacts/16598842562).
- **Limite da validação:** CI e FlaUI não demonstram sincronismo acústico real nem substituem uma checagem operacional de troca de faixa com busca pendente. O score acústico permanece **92/100**. Permanecem as dependências registradas de trust anchor legítimo, corpus PT-BR autorizado e avaliação independente antes de alegar transferência vocal→instrumental pronta.
- **Próxima ação:** aceite operacional no PC do usuário para verificar troca YouTube A→B enquanto busca/perfil está em andamento, além dos caminhos já definidos de Ao Vivo, Próxima Música e Pedidos. Se passar, não abrir outro lote de engenharia para esta guarda; avançar para os bloqueios de aceite real já documentados.
- **Cópia local desta sessão:** o checkout de trabalho ficou divergente e com alterações locais duplicadas depois que a branch foi atualizada no navegador. O GitHub é a fonte da verdade; não enviar um push desse clone. Abrir/sincronizar a branch atual antes de nova edição.
- **Agentes e serviços:** três subagentes internos fizeram auditorias read-only de risco, CI/testes e continuidade. Não foi iniciado serviço externo/pago nem execução em background; Railway/OpenHands continuam suspensos.

## Confirmações e limites
- #3779 é sucesso de CI/build, não valida sincronismo acústico real.
- Score acústico oficial permanece **92/100**; não alterar por parser, teste sintético, CI ou compilação.
- A evidência real continua dependente de gravações PT-BR autorizadas vocal + playback instrumental, letra correta, dupla anotação independente, adjudicação, holdout e métricas P50/P95/máximo/drift/cobertura/abstenção.
- Não há trust anchor de produção nem signer externo confiável confirmado. O mapper existente deve abster-se sem evidência assinada independente.

## Regras superiores — não negociar nem reabrir
1. Principal única de desenvolvimento: somente `feature/ai-sync-original-left`.
2. `feature/ai-sync-equipe-right` permanece congelada até a cópia final da Principal; na cópia, mudar somente o lado da navegação lateral/botões/abas/ícones, conforme protocolo.
3. Não tocar `main`, não fazer merge, não alterar Android/APK/DeX.
4. Não alterar layout/XAML, player, scheduler, timeline/cues ativos, projeção/Holyrics, sync manual ou fallback sem necessidade comprovada e autorização específica.
5. Não duplicar serviços, engines, adapters, samplers, testes funcionais ou pipelines entre Principal e Equipe.
6. Antes de patch: consultar HEAD e Actions ativas; inventariar o símbolo/serviço/teste/workflow/documento existente; reutilizar código e gates verdes.
7. Testes proporcionais ao diff. Em falha, ler log e corrigir causa-raiz; repetir somente job falho quando apropriado. Não repetir suites verdes sem mudança/justificativa.
8. Não abrir novas séries de lotes/fases por melhorias opcionais. Executar apenas lacunas necessárias para critérios de entrega; separar bloqueios externos dos itens de engenharia que podem ser concluídos.
9. Distinguir decisão do usuário, proposta do assistente ainda não aprovada e implementação verificada. Nunca inventar progresso, score, agentes ativos ou validação real.

## Reclamação e correção de condução — requisito permanente
O usuário registra indignação porque esta é a segunda reconstrução do projeto, atribui os reinícios a falhas anteriores do assistente e relata duplicação de testes Principal/Equipe, retrabalho, retestes e falta de proatividade na pesquisa de ferramentas. Essa reclamação deve ser preservada como relato explícito do usuário. O assistente deve consultar os registros e ativos existentes antes de agir, eliminar duplicação e levar o projeto a critérios de encerramento, não produzir listas intermináveis de lotes.

## Tecnologias e ferramentas já catalogadas — status real
- Engenharia/controladoria: ChatGPT integra, audita e conduz; GitHub MCP executa leitura/escrita documental/código quando autorizado; GitHub Actions é CI, não agente autônomo de programação.
- Codex local: candidato de implementação no Windows, incluído no Go com uso limitado; iniciar pelo usuário/app local e usar worktree isolado. Codex Cloud não presumido no Go.
- Antigravity CLI `agy`: agente local Google candidato gratuito com quota semanal e subagentes; ainda não confirmado instalado/executado nesta sessão. Não habilitar overage pago.
- CodeRabbit OSS: revisão de PR público depois de instalar/autorizar GitHub App; não ativo até conexão.
- Copilot Free: fallback local limitado; não presumir coding agent na nuvem.
- Aider/Cline/Kilo/OpenCode/Claude Code: candidatos; só usar se licença, quota e inferência sem custo adicional forem confirmadas.
- Railway/OpenHands: suspensos pelo usuário por limite de quota; não reativar. Auditoria de estado Railway encontrou automações Principal-first e auditoria Equipe **desativadas**. Tarefas anteriores mostram HTTP 402 por limite de uso e bloqueio Railway→GitHub para escrita. Nenhum agente Railway está em execução comprovada.
- Huawei/Hawaii: proibido até autorização expressa do usuário.
- Áudio já presente/catalogado para reutilização: WhisperX, mVocalToolkit, Qwen3-ASR (shadow-only até benchmark), Whisper.NET, FFmpeg, librosa, DTW/chroma, mir_eval, MFA `portuguese_mfa` (não aprovado como alinhador de canto sem benchmark), sampler psutil existente. Não reintroduzir stable-ts arquivado; revisar licença AGPL de Essentia antes de qualquer incorporação.
- Anotação/inspeção: ELAN (anotações humanas independentes e EAF; importador existente passou #3779); Sonic Visualiser (inspeção de waveform/espectrograma, não engine); MFA como comparador preliminar.
- Corpora: CoVox tem licença CC BY-NC-SA não comercial e não pode ser incorporado a produto comercial; MSingers tem direitos/acesso dos áudios não confirmados. Ambos são candidatos de pesquisa, não corpus autorizado do produto.
- Skills: OpenAI Skills, Anthropic Skills, Composio, VoltAgent e OpenHands extensions são catálogos para inspeção; fixar versão, revisar scripts, licença, permissões e segredos antes de executar.
- Testes/infra: Playwright sharding para web em runners independentes; FlaUI permanece o teste nativo WPF existente; VMs Windows independentes e BrowserStack/Sauce/Device Run são opções condicionadas a acesso, quota e custo. Não ativar serviço pago sem aprovação.
- Nenhuma ferramenta externa é considerada ativa até conexão e execução observável com tarefa, workspace, diff/log/SHA.

## Lacuna técnica prioritária existente
Reutilizar `VocalToInstrumentalAnchorMapper`, `AcousticAnchorCandidateProducer`, `SignedAcousticAnchorPairEvidenceTrustProvider`, trust providers 14A e `hostPublicTrustAnchors`. Não criar segundo mapper/trust store. Lacuna: signer/worker independente e trust anchor legítimo de produção; integrar rota existente ao caller do produto somente com proveniência/assinatura válida, hashes dos dois WAVs, sessão consistente, >=3 âncoras monotônicas e revisão humana. Até lá manter NeedsReview/abstenção e não gerar cues/projeção automática.

## Próxima ação efetiva
1. Continuar auditoria/implementação na Principal após verificar se há Actions ativas no HEAD atual.
2. Não repetir o importador EAF, serializer/validator, avaliador, sampler ou testes já aprovados.
3. Priorizar uma única lacuna de integração comprovável no fluxo existente; se faltar signer/trust anchor/áudio autorizado, registrar bloqueio objetivo e encerrar trabalho dependente, sem criar simulação.
4. A cadeia de regressão 14E.2c está encerrada: #3775–#3777 falharam pela mesma expectativa obsoleta; `c42e344` ajustou a asserção ao erro asset-specific; #3778 e #3779 terminaram SUCCESS 6/6. Não repetir esses testes verdes sem mudança.
5. Os três artifacts #3779 foram consultados no endpoint de artifacts e estão disponíveis/não expirados; o pacote pode seguir para teste controlado no Windows pelo usuário.
6. Ao final de cada alteração, gravar SHA, testes realmente executados, CI terminal e limitações neste arquivo e em MEMORIA_CONTINUA.md.

## Memória entre projetos
Em projetos novos, consultar o catálogo e perguntar ao usuário se deseja usar os auxiliares compatíveis (Codex, Antigravity, CodeRabbit etc.), depois de verificar disponibilidade, plano/custo e permissões. Não declarar essa memória interna do ChatGPT atualizada automaticamente; a fonte persistente confirmada é este repositório.


---

# Histórico cronológico anterior preservado

## 11/12/2026 — Checkpoint compacto para próxima retomada

- Branch autorizada: `feature/ai-sync-original-left`. HEAD documental atual: `aa9cce5d3c6588d73b2f9986404c34f5b4b128d5`.
- Último commit funcional: `dd529a1c45248b8daf5cb1932e88cb2f825657f4`; CI #3779 / run `48910560680` SUCCESS 6/6. Commits posteriores são documentação/instruções de agentes e pesquisa; não alteraram código funcional.
- Artefatos #3779: x64 `16588283068`, portable `16588508051`, installer `16588558105`.
- EAF importer foi validado no Cloud Worker em #3779. Não há aumento do score acústico 92/100; testes de parser/CI não são validação de áudio cantado.
- Agentes: Codex local (Go, uso limitado) e Antigravity CLI `agy` (plano individual gratuito com quota semanal) são candidatos para uso local; CodeRabbit OSS é revisor gratuito de PR público após instalação. Nenhum está conectado/ativo nesta sessão. Gemini CLI antigo não é o caminho gratuito individual. Railway/OpenHands suspensos; Huawei proibido até nova autorização.
- Antigravity já está preparado por `GEMINI.md` → `AGENTS.md`; Copilot recebe instrução curta que aponta para AGENTS. Não afirmar execução de agentes que não foi observada.
- O bloqueio de transferência vocal→instrumental está detalhado acima: reutilizar 14A hostPublicTrustAnchors; falta signer independente e trust anchor de produção. Não criar segundo trust store, mapper ou chave de teste.
- Corpos externos: CoVox (não comercial CC BY-NC-SA) e MSingers (direitos/acesso não confirmados) são candidatos de pesquisa, não ativos de produção. Não baixar/usar sem verificar direitos.
- Próxima ação de engenharia: quando houver autoridade/chave pública legítima e worker independente capaz de assinar a evidência, integrar a rota existente ao produto em modo MappedForReview. Até lá, não simular confiança. Continuar usando os componentes existentes e o inventário já registrado.

## 11/12/2026 — Reutilizar trust anchor existente (não criar segundo trust store)

- O repositório já possui o contrato de trust de engines 14A: `SignedAlignmentEngineTrustProvider` e `MVocalToolkitTrustedHostComposition.TryCreate(... hostPublicTrustAnchors ...)` recebem anchors públicos provisionados pelo host, validam manifestos assinados, hashes, licenças, validade e revogação.
- `SignedAcousticAnchorPairEvidenceTrustProvider` recebe o mesmo tipo de mapa `IReadOnlyDictionary<string,string>` de chaves públicas confiáveis. Portanto, **reutilizar a mesma origem host-provisioned de 14A**; não criar um segundo trust store, nova PKI ou serviço de chaves equivalente.
- A lacuna continua sendo: não há trust anchors de produção provisionados (documento 14A confirma), e `AcousticAnchorCandidateProducer` não assina o artefato. É necessário que um engine/worker confiável emita assinatura sobre o artefato e que o host já confie legitimamente na chave desse engine.
- O caminho mínimo futuro é estender o worker/engine independente que já tenha manifesto 14A confiável para assinar sua própria evidência acústica; o host passa a mesma chave pública ao provider de evidência e ao trust de engine. Não permitir que o app assine seus próprios candidatos e os apresente como evidência independente.
- Reusar o que já existe: contrato de manifesto 14A, hostPublicTrustAnchors, SignedAlignmentEngineTrustProvider, MVocalToolkitTrustedHostComposition, AcousticAnchorEvidenceArtifactValidator, SignedAcousticAnchorPairEvidenceTrustProvider e VocalToInstrumentalAnchorMapper. Não duplicar nenhum desses componentes.
- Critério para seguir: manifesto real assinado por autoridade legítima + trust anchor provisionado pelo host + worker independente capaz de assinar o artefato produzido a partir dos dois WAVs + teste real com gravação autorizada. Até lá, mapper deve abster-se.

## 11/12/2026 — Auditoria objetiva do bloqueio de confiança vocal → instrumental

- `AcousticAnchorCandidateProducer.ProduceFromFrames` chama `PlaybackReferenceAlignmentService.AlignSegments` e produz um artefato **não assinado**, com reason `candidate_artifact_requires_external_signature_and_human_review`. O próprio produtor declara que não assina confiança, não cria `WordCue` e não autoriza projeção.
- `SignedAcousticAnchorPairEvidenceTrustProvider` não cria nem descobre uma chave confiável: seu construtor exige um dicionário `trustedPublicKeysBase64` fornecido pelo chamador, valida chaves ECDSA e verifica assinatura/expiração/revogação.
- `VocalToInstrumentalAnchorMapper.Map` bloqueia sem provider confiável e exige pelo menos três âncoras com proveniência assinada, sessão consistente, hashes dos dois áudios e monotonicidade. Quando aceita, retorna somente `MappedForReview`; nunca aplica automaticamente.
- O teste `AcousticAnchorEvidenceContractTests` gera uma chave ECDSA efêmera chamada `test-ephemeral` em memória. Isso prova o contrato criptográfico, não existe signer/keystore de produção.
- Na inspeção dos pontos de entrada e serviços de UI, não foi encontrado um caller de produção do mapper assinado. Não afirmar que a transferência vocal→instrumental está integrada ao produto.
- Bloqueio real: falta decidir e implementar uma origem de confiança legítima (signer independente + provisionamento de chave pública confiável ou um processo explícito de enrollment local). Não colocar chave privada no repositório, não confiar automaticamente em chave autogerada, não reutilizar chave de teste e não reduzir a exigência para fazer a UI parecer funcional.
- Opção técnica para avaliação, ainda **não aprovada/implementada**: worker de evidência separado, com chave privada protegida pelo Windows CNG/DPAPI e public key fingerprint pinning/enrollment explícito. Isso comprovaria integridade/proveniência local, mas não equivaleria a validação acústica independente; para independência acústica ainda é necessário comparar engines/âncoras reais e revisão humana.
- Próximo passo seguro: pesquisar uma raiz de confiança compatível com execução offline, documentar ameaças/rotação/revogação e propor o menor desenho que preserve abstenção. Não criar outro mapper nem chamar fixture sintética de prova.

## 11/12/2026 — Correção de ferramenta Google: Gemini CLI → Antigravity CLI

- Corrigido o registro anterior que atribuía ao Gemini CLI antigo 1.000 solicitações/dia gratuitas. Essa informação ficou obsoleta: em 18/06/2026 o Google transferiu o acesso individual gratuito para o Antigravity CLI; o Gemini CLI permanece para Code Assist Enterprise/Standard e APIs/Vertex pagos.
- Ferramenta correta a avaliar no Windows do usuário: Antigravity CLI `agy`. O plano Individual gratuito oferece quota básica semanal, sem número fixo de chamadas/dia; inclui CLI, subagentes e agentes paralelos/background. Verificar quota com `agy usage`; não habilitar overage pago. Cloud Remote Agents não são gratuitos no plano Individual; usar CLI local.
- Antigravity CLI lê `AGENTS.md` e `GEMINI.md` automaticamente. `GEMINI.md` foi mantido como ponto de entrada e importa `AGENTS.md`.
- Status: ferramenta pesquisada e documentação do repositório preparada; não está instalada/conectada nesta sessão e não pode ser declarada ativa até o usuário iniciar/autenticar o CLI e existir execução observável.
- Fontes oficiais: https://developers.googleblog.com/an-important-update-transitioning-gemini-cli-to-antigravity-cli/ ; https://antigravity.google/docs/plans/ ; https://antigravity.google/docs/rules/ ; https://antigravity.google/download

## 11/12/2026 — Pesquisa de corpora externos PT-BR para validação (candidatos, não aprovados para produção)

- **CoVox (Max Planck, 2025)**: 1.320 vocalizações, 22 cantoras brasileiras, seis melodias (quatro folclóricas + MPB + erudita), canto em três estilos e fala correspondente; inclui letras originais em português brasileiro e versões com /lu/. Pode apoiar avaliação de robustez de alinhamento vocal em canto PT-BR e comparação fala↔canto. O conjunto não oferece timestamps de palavra prontos nem faixa instrumental de playback; a anotação temporal ainda precisaria ser feita. As cantoras consentiram compartilhamento anônimo **para fins não comerciais** sob CC BY-NC-SA; não usar em distribuição comercial, não incorporar ao app e não redistribuir sem compatibilidade de licença. Acesso indicado pelos autores: https://osf.io/cgexn/. Status: candidato de pesquisa; não baixado nem usado nesta sessão.
- **MSingers / An open dataset for vocal music transcription (UFRGS, SBCM 2017)**: 114 arquivos, dez excertos de obras corais brasileiras com quatro vozes, mixdown do conjunto, faixas vocais separadas, partituras e pitch tracks pYIN; WAV 44,1 kHz/24-bit. Pode apoiar testes de pitch tracking, atribuição de vozes e comparação stem vocal↔mixdown. Não fornece alinhamento lexical/lyrics timestamps e não substitui instrumental playback. O artigo aponta o endpoint antigo http://inf.ufrgs.br/~rschramm/projects/msingers/, cuja disponibilidade atual não foi confirmada; licença/consentimento dos áudios também não foram confirmados. Status: candidato; não baixar nem usar até verificar direitos e acesso.
- Nenhum desses datasets é prova de sincronismo vocal→instrumental. CoVox pode cobrir alinhamento vocal PT-BR; MSingers pode cobrir pitch/voz em coro. A validação de transferência exige instrumental correspondente e âncoras confiáveis.
- Referências consultadas: https://pmc.ncbi.nlm.nih.gov/articles/PMC11991967/ ; https://www.aesthetics.mpg.de/en/newsroom/news/news-article/article/covox-a-matched-vocal-dataset-for-comparing-singing-and-speech-styles.html ; https://git.alice.ufsj.edu.br/Alice/Alice/raw/commit/649eec44ae2f4627a7aed2c48d9c6750c1679065/papers/2017SBCM.pdf

## 11/12/2026 — Registro integral da origem do retrabalho (relato do usuário)

- O usuário afirma que esta é a **segunda vez que o projeto é montado**, e atribui ao assistente os retornos indevidos ao início. Registrar como relato e reclamação explícita do usuário, não apagar nem suavizar.
- Falhas apontadas: o assistente não foi proativo na pesquisa de tecnologias/agentes; o usuário precisou trazer nomes de ferramentas e tecnologias; testes e implementações foram duplicados entre Principal e Equipe; decisões anteriores de manter Equipe congelada e copiá-la somente ao final não foram respeitadas de forma consistente; isso gerou retestes, retrabalho e reinícios.
- Responsabilidade operacional do assistente: antes de cada ação, consultar branch, retomada, memória, AGENTS e inventário do código; verificar se trabalho/serviço/teste já existe; preservar commits e evidências; não recomeçar do zero; não pedir ao usuário que redescubra ferramentas.
- Regra de layout: Principal é a única implementação e fonte de verdade. Equipe permanece congelada; no encerramento, copiar a Principal seletivamente para Equipe e alterar somente o lado/posição dos botões conforme a decisão do usuário. Não manter duas suítes ou motores equivalentes.
- Regra de lote: não inventar novos números de fase/lote para prolongar a engenharia. Só abrir trabalho quando houver bloqueio de entrega reproduzível; consolidar e encerrar o que já atende ao critério.
- Regra de confiança: o usuário pode propor tecnologias/agentes, mas o assistente deve pesquisar alternativas por iniciativa própria. Nenhuma ferramenta candidata vira ativa sem instalação/conexão, execução observada e evidência. Nenhuma sugestão do assistente vira decisão do usuário sem confirmação.
- A finalidade deste registro é impedir repetição dos erros que, segundo o usuário, causaram a segunda reconstrução.

## 11/12/2026 — Resultado #3779 e novo fluxo de validação/anotação

- #3779 / run `48910560680` / commit `dd529a1c45248b8daf5cb1932e88cb2f825657f4`: **SUCCESS integral 6/6**. Sync Windows, Sync Ubuntu, Cloud Worker, Playwright, build Windows e FlaUI Principal concluíram com sucesso.
- O job Cloud Worker executou `python tests/whisperx_evaluator_tests.py` e passou, incluindo os novos testes de importação ELAN EAF.
- Artefatos publicados: Windows x64 `16588283068`, portable `16588508051`, installer `16588558105`; run https://github.com/jabesguitar/Lyravoxen/actions/runs/48910560680.
- Commit funcional `dd529a1`: o conversor existente `annotations_to_json.py` passou a importar ELAN EAF com seleção explícita de tier, conversão ms→s e rejeição de XML inseguro/tempo não resolvido. Testes adicionados ao arquivo Python existente e README atualizado. Nenhum avaliador/engine paralelo foi criado.
- Limite: EAF importado não ganha identidades automaticamente; `section_id`, `occurrence_id` e `layer` continuam exigindo anotação explícita. Fixtures são testes de parser, não evidência de precisão acústica.
- Pesquisa de ferramentas: ELAN escolhido para duas anotações humanas independentes; Sonic Visualiser para inspeção acústica e exportação de camadas; modelo `portuguese_mfa` como comparador automático preliminar (não aprovado para canto sem benchmark).
- Próximo trabalho deve manter foco na integração da rota existente de evidência assinada; não criar novo mapper. `VocalToInstrumentalAnchorMapper`, `AcousticAnchorCandidateProducer` e `SignedAcousticAnchorPairEvidenceTrustProvider` já existem. A UI ainda chama a rota diagnóstica; falta integrar a rota confiável. Trust anchor externo legítimo e corpus PT-BR autorizado continuam bloqueios externos. Sem eles, abster-se.
- Estado do trabalho: branch exclusiva `feature/ai-sync-original-left`; não tocar main, Equipe, Android/APK/DeX.

## 11/12/2026 — Pré-registro: importação direta de anotações ELAN no avaliador existente

- Objetivo delimitado: reduzir trabalho manual de conversão das duas anotações humanas independentes para o formato JSON do avaliador já existente, adicionando leitura direta de arquivos ELAN EAF em `tools/whisperx-aligner/annotations_to_json.py`. Não criar um segundo avaliador, novo harness, novo motor de áudio ou novo projeto de testes.
- Justificativa técnica: o avaliador atual já aceita CSV com `word/start/end` e identidades opcionais; o ELAN armazena anotações alinháveis no EAF com TIME_SLOT_REF1/2 e ANNOTATION_VALUE. A importação será explícita por tier quando houver mais de um tier, convertendo milissegundos para segundos.
- Arquivos planejados: `tools/whisperx-aligner/annotations_to_json.py`; testes adicionais no arquivo existente `tests/whisperx_evaluator_tests.py`; atualização de `tests/fixtures/whisperx-evaluation/README.md` com procedimento de exportação/importação.
- Guardas: não inferir `section_id`, `occurrence_id` ou `layer` pelo nome do tier; não misturar tiers; não aceitar annotations sem tempos válidos; não tratar dados sintéticos como evidência acústica; manter áudio/letras reais fora do Git.
- Critério de aceite: parser EAF com seleção inequívoca de tier, timestamps corretos em segundos, preservação do texto e fail-closed para XML/tier/tempo inválidos; testes específicos do conversor. O gate de qualidade acústica continua exigindo duas anotações independentes, adjudicação e holdout real.
- Ferramentas selecionadas para avaliação humana: ELAN para tiers independentes e exportação estruturada; Sonic Visualiser para inspeção acústica e exportação de camadas CSV/TSV. Montreal Forced Aligner com modelo `portuguese_mfa` é referência automática comparativa, não alinhador de canto aprovado.
- Não alterar UI, engines, mapper vocal→instrumental, timeline, projeção, player, Equipe, main ou Android/APK/DeX.

## 11/12/2026 — Continuidade reforçada, reclamação do usuário e política de ferramentas

### Reclamação e responsabilidade do assistente
O usuário reiterou sua indignação com a reconstrução repetida do projeto, falta de proatividade, dependência das ideias/ferramentas trazidas por ele, duplicação de testes Principal/Equipe, retrabalho e sequência de lotes sem encerramento. A reclamação inclui que o usuário precisou identificar tecnologias, agentes e procedimentos que deveriam ter sido pesquisados pelo assistente. Isso deve ser tratado como requisito permanente de condução e qualidade, não como um pedido para gerar mais checklists ou fases.

### Decisões do usuário que permanecem vinculantes
- Não reiniciar o Lyravoxen nem repetir trabalho aprovado.
- Desenvolver e validar somente em `feature/ai-sync-original-left`; `feature/ai-sync-equipe-right` permanece congelada até a cópia final da Principal, mudando exclusivamente a posição da navegação lateral.
- Não tocar `main`, Android/APK/DeX, layouts protegidos, player, timeline/cues ativos, projeção ou fallback sem necessidade comprovada e autorização.
- Não duplicar serviços, engines, adapters, testes ou pipelines entre Principal e Equipe.
- Não usar Railway/OpenHands neste projeto enquanto a suspensão por limite de tokens/custo permanecer vigente. Não reativar automações, criar novas execuções ou consumir essa quota sem autorização explícita.
- Não usar Hawaii. Não alegar que agentes externos estão trabalhando sem tarefa ativa, acesso ao repositório, branch/workspace isolado e evidências.
- Assistente é o executor principal nesta sessão: pesquisar, auditar, implementar/revisar, ler logs, corrigir e registrar. Agentes externos são auxiliares apenas quando realmente conectados e elegíveis; nunca transferir ao usuário a obrigação de descobrir ferramentas.
- Distinguir sempre pedido/decisão do usuário, proposta do assistente ainda não aprovada e implementação efetivamente verificada.

### Ferramentas e tecnologias — estado real, não presumido
- GitHub MCP está conectado para ler e atualizar a branch autorizada; GitHub Actions executa os gates oficiais. Actions é CI, não agente autônomo de programação.
- Codex Cloud é candidato prioritário para tarefas de codificação em workspace isolado/reutilizável; não está confirmado como conectado nesta sessão. Não declarar execução nem presumir elegibilidade do plano. Configurar somente quando a integração estiver disponível e o ambiente do repositório puder ser publicado.
- GitHub Copilot Coding Agent é candidato para issues/PRs isolados; não está confirmado como conectado/elegível nesta sessão.
- Antigravity CLI (`agy`) é o agente Google gratuito selecionado para avaliação; ainda não está instalado/conectado. Claude Code, Kilo Code, Cline, Aider e OpenCode permanecem candidatos não ativos. Gemini CLI antigo é somente Enterprise/API/Vertex, não alternativa gratuita individual.
- OpenHands SDK/Agent Server é uma alternativa técnica para orquestração self-hosted; a infraestrutura Railway existente está suspensa para este projeto, então não iniciar sua utilização por esse caminho.
- Ferramentas de áudio já catalogadas devem ser reutilizadas antes de adicionar dependências: WhisperX, MFA (validar PT-BR cantado), mVocalToolkit, Qwen3-ASR, Whisper.NET, FFmpeg, librosa, DTW/chroma, mir_eval e sampler psutil existente. Não reintroduzir stable-ts arquivado; revisar licença AGPL antes de Essentia.
- Para reduzir retrabalho: inventário de símbolos/serviços/testes antes do patch; testes específicos do diff; reutilizar gates verdes; paralelizar somente tarefas independentes em workspaces isolados; nenhuma redução de thresholds/cobertura.

### Correção do mapa vocal → instrumental
- `VocalToInstrumentalAnchorMapper` já existe e mapeia `WordCue` para revisão; `AcousticAnchorCandidateProducer` e `SignedAcousticAnchorPairEvidenceTrustProvider` também existem.
- A interface Principal executa atualmente o caminho diagnóstico de chroma/segmentos, mas não chama o caminho com evidência assinada e trust provider.
- A lacuna é integração da rota existente, não criação de outro mapper, outro serviço equivalente ou outra suíte.
- O mapper exige pelo menos três âncoras com evidência independente, hashes vinculados aos dois WAVs e provedor que confie na assinatura. Sem trust anchor externo legítimo, deve bloquear/abster-se. Chave autoassinada local não pode ser apresentada como confiança independente.
- Manter NeedsReview; nunca aplicar automaticamente cues à timeline/projeção ativa.

### Critério de encerramento e anti-expansão
Não criar novos números de lotes/fases por descoberta acessória. Uma pendência só entra no caminho crítico se bloquear um dos critérios de entrega já definidos em AGENTS.md. Após os critérios de software, congelar funcionalidades e passar para validação operacional/aceite, registrando dependências externas objetivas (corpus autorizado, trust anchor, anotações independentes, holdout e hardware). Não inventar percentuais; score acústico permanece 92/100 até avaliação real.

## 11/12/2026 — Auditoria de integração: reutilizar o que já existe, não criar outro mapper
- Confirmado na Principal: `TurboLyricsLocalService.AlignReferenceAsync` executa CTC real em CPU com o modelo PT-BR local, `local_files_only=True`, FFmpeg preparado e `EngineExecutorContract`; a tela `MainWindow.AiStudioWorkspace.cs` já chama esse serviço para o vocal WAV.
- O caminho da UI também extrai chroma temporal dos WAVs vocal/instrumental e chama `VocalPlaybackIncrementalSessionOrchestrator` → `PlaybackReferenceAlignmentService` → `PlaybackReferenceMapper`. A saída dessa rota atual é explicitamente diagnóstica e requer revisão; não altera timeline nem projeção.
- **Não implementar um segundo conversor de WordCue.** Já existe `VocalToInstrumentalAnchorMapper.Map`, que mapeia `WordCue` com âncoras acústicas, proíbe extrapolação e exige `IAcousticAnchorPairEvidenceTrustProvider`; também existe `AcousticAnchorCandidateProducer` e `SignedAcousticAnchorPairEvidenceTrustProvider`. Os projetos de teste `PlaybackReferenceMapper.Tests` e `Lyravoxen.TimelineTests` já cobrem mapa, sessão, guardas e evidência.
- Lacuna de integração identificada: a tela principal usa a rota diagnóstica simples e não chama o caminho com evidência assinada `AcousticAnchorCandidateProducer` → trust provider → `VocalToInstrumentalAnchorMapper`. O próximo trabalho de código, quando houver trust anchor externo válido, deve conectar os componentes existentes e exibir cues mapeadas apenas como prévia NeedsReview. Não criar outro serviço, outro mapper, outra suíte ou nova arquitetura.
- Dependência externa real: chave pública/trust anchor de produtor independente e evidência assinada vinculada aos hashes de ambos os WAVs; não gerar chave autoassinada e apresentá-la como confiança independente. Corpus autorizado e holdout continuam necessários para validação acústica.
- O mapper existente já transforma cues; portanto, não abrir tarefa paralela de “implementar transferência de palavras”. A tarefa única é integração da rota existente e validação com corpus real. Manter a timeline ativa e projeção intocadas.

## 11/12/2026 — Correção obrigatória de condução: anti-retrabalho e fechamento

### Reclamação registrada do usuário
O usuário relata que o projeto foi reconstruído pela segunda vez por falhas de continuidade e condução do assistente; que precisou trazer ferramentas, tecnologias e ideias que deveriam ter sido pesquisadas proativamente; que houve duplicação de testes entre Principal e Equipe, retrabalho e revalidações sem necessidade; e que a sequência de lotes 14, 15, 16, 17 parecia não terminar. A ordem original da Equipe é cópia final da Principal, mudando somente a posição da navegação lateral. Esta reclamação é um requisito permanente de processo, não uma solicitação para abrir mais lotes.

### Protocolo vinculante a partir deste registro
1. **Não reiniciar nem replanejar o projeto do zero.** Antes de qualquer ação, ler este checkpoint, AGENTS.md, os registros de continuidade, o histórico de commits e os gates já aprovados.
2. **Principal única durante o desenvolvimento:** somente `feature/ai-sync-original-left`. A branch `feature/ai-sync-equipe-right` permanece congelada até a cópia final da Principal; não portar nem testar cada lote nas duas variantes. Na cópia final, mudar somente a posição da navegação lateral.
3. **Uma implementação e uma fonte de testes para a lógica compartilhada.** Não criar cópias de testes/serviços só para Principal e Equipe. Testes de layout são específicos; testes do motor compartilhado são executados uma vez na Principal.
4. **Inventário obrigatório antes de codificar.** Pesquisar símbolos, serviços, adapters, runners, fixtures, testes, workflows, documentos, commits e artefatos existentes. Se o ativo já existe e passou no gate correspondente, reutilizá-lo. Nova implementação equivalente é proibida sem prova de insuficiência.
5. **Testes proporcionais ao diff.** Executar primeiro o teste direcionado à alteração. Executar dependências afetadas e a CI consolidada somente nos marcos de integração/aceite. Em falha, ler o log e corrigir a causa raiz; não repetir testes verdes nem reiniciar toda a suíte por conveniência. Reexecutar apenas job falho quando a falha for transitória e o código não mudou.
6. **Sem expansão automática do escopo.** Não criar novos números de lotes, fases, checklists ou tecnologias para manter o projeto em andamento. Uma pendência só entra no caminho crítico se bloquear um critério de entrega definido abaixo. Melhorias opcionais ficam fora do caminho de entrega.
7. **Critérios de encerramento do desenvolvimento Principal:** (a) build e artefatos Windows x64/portable/installer; (b) inicialização e smoke UI Principal; (c) fluxo de sincronização real ligado ao caller do produto, sem adapters simulados contados como execução real; (d) validação acústica em gravações PT-BR autorizadas com referência independente, duas anotações e holdout, incluindo mediana/P95/máximo/drift/cobertura/abstenções; (e) transferência vocal→instrumental demonstrada; (f) teste operacional em ambiente real autorizado. O item (a)-(b) permite começar teste controlado do pacote; não prova (c)-(f).
8. **Fechamento não significa inventar requisitos.** Se os critérios de software estiverem atendidos, congelar novas funcionalidades e entregar para execução/aceite. Se faltar corpus, autorização, anotação ou hardware, registrar como dependência externa objetiva, sem transformar isso em uma série infinita de lotes de código.
9. **Agentes e ferramentas só contam quando executaram.** Antes de delegar, confirmar repositório, branch, permissões, workspace isolado e tarefa. Exigir diff, comandos, logs e resultado. Não alegar que agente está ativo sem tarefa em execução. Não usar Hawaii.
10. **Responsabilidade do assistente:** pesquisar e selecionar ferramentas compatíveis sem exigir que o usuário as descubra; reduzir retrabalho; distinguir requisito do usuário de sugestão; não pedir comandos para ações que já estejam autorizadas; não prometer atividade após o encerramento da sessão.

### Situação técnica confirmada nesta retomada
- #3778 / run `48908231943` / commit `c42e344f1060def5d9fcbca7d0fde767bd56d482`: **SUCCESS**, status terminal concluído, 6/6 jobs (Sync Ubuntu, Playwright, Sync Windows, Cloud Worker, build Windows e FlaUI Principal).
- Artefatos publicados: Windows x64 `16588165394`; installer `16588135424`; portable `16587134563`. SHA-256: x64 `a9aa5e8aa3b4d2e8faf9c61d1f0081957b89000891b826b033424b013b59e975`; installer `f253f7556d9ebe4021f2b8e0d7761b6560484f7493aef8453d38838d22b1d80e`; portable `6c7c93b4ef960ec69af7e0d9e7f7c6ad436be10e3349cd77a0433590b103a55e`.
- #3778 conclui a validação automatizada de 14E.2c. O teste agora espera o código de erro específico `instrumental_duplicate_content_hash`. Isso confirma validação de manifesto/CI; não prova sincronismo acústico real.
- #3775–#3777 foram corrigidos por expectativas de teste que não correspondiam ao comportamento real do validador: asset ausente retornava `vocal_asset_unreadable`; hash duplicado retornava `instrumental_duplicate_content_hash`. Evitar novas asserções especulativas; inspecionar resultado real antes de fixar expectativa.
- A auditoria do validador mostrou que `RightsReference` e `ConsentReference` são atualmente verificados apenas como campos não vazios. Isso não constitui trust anchor nem prova documental de direitos. Não abrir outro lote só para acrescentar campos artificiais; a evidência real deve vir de corpus autorizado e documentação verificável.
- Score acústico continua 92/100. Nenhum aumento por CI verde.
- Estado do agente: o projeto Railway `Lyravoxen Night Engineering` contém serviço OpenHands implantado de `dektionstudio/railway-template-images`, branch `main`, sem conexão comprovada ao repositório Lyravoxen. As automações Railway de engenharia Principal-first e auditoria Equipe estão desativadas. Portanto, nenhum agente externo está comprovadamente executando agora; não declarar o contrário. Hawaii continua proibido.
- Próxima ação operacional: tratar o pacote Principal do #3778 como build disponível para teste controlado; consolidar somente lacunas de execução real já identificadas, sem abrir novas fases artificiais. Equipe permanece congelada.

## 12/12/2026 — Compatibilidade entre anotação lexical e âncoras de transferência
**Compatibilidade da anotação humana (audit 12/12):** `CORPUS_PTBR_ANNOTATION_PROTOCOL.md` requer anotação independente palavra a palavra com `word/start/end/section_id/occurrence_id/layer`; `annotations_to_json.py` preserva `section_id`, `occurrence_id` e `layer`, e `LyricSyncBenchmarkService` avalia timelines `WordCue` com identidades. Já `VocalInstrumentalGroundTruthContract` valida pares de eventos/âncoras (`SourceEventId/TargetEventId`, tempos, `SectionId/OccurrenceId`) e não contém texto lexical nem `Layer`. São dois níveis complementares: preservar os CSV/ELAN originais adjudicados + hashes no corpus privado para a avaliação lexical; produzir artefato/pares vocal→instrumental para a transferência de tempo. Não tentar comprimir nem substituir a anotação palavra-a-palavra por pares de âncora. Antes de executar 6/9, validar a ligação de recording/audio hashes e occurrence identity entre os dois níveis; qualquer conversão deverá preservar a trilha original e ser reversível/auditável.

## 12/12/2026 — Próxima etapa registrada: 14E.2a
- Última CI integral #3770 SUCCESS 6/6, run 48901511999, SHA de código 062c1b2; artefatos Windows x64 16584252890, portable 16584144925, installer 16584349891. HEAD documental atual era f774a95761a8026076db5206fda760496be32556.
- Escopo pré-registrado: `AuthorizedSingingCorpusManifest` C# schema 1 → serialização JSON strict camelCase, `SingingCorpusSplit` como texto, fixture sintética sem áudio/letras/direitos reais, testes round-trip e fail-closed de propriedades/enum inválidos.
- Reutilizar o validador C# e os testes de corpus existentes; manter o runner operacional `cases[]` e seu fixture intactos. Nenhuma mudança a UI/player/Equipa/main/Android.
- Próximo gate: rodar OfflineTests/CI no branch e analisar qualquer falha antes de 14E.2b. Score acústico 92/100; corpus real continua ausente.

## 12/12/2026 — CI #3770 SUCCESS e contrato 14E.2
- #3770 / run `48901511999` / SHA `062c1b228c4f171da2d83172b460f6ea374b2804`: SUCCESS 6/6, com Sync Windows/Ubuntu, Cloud Worker, Playwright, build Windows e smoke FlaUI verdes.
- Artefatos: x64 `16584252890`, portable `16584144925`, instalador `16584349891`; expiram em 2027-03-11 23:53:14 UTC.
- `docs/14E2_MANIFEST_INTEROP_CONTRACT.md` define como próximos passos DTO/JSON/fixture para `AuthorizedSingingCorpusManifest` schema 1, adapter validado e testes fail-closed. O manifesto operacional `cases[]` continua sem campos extras.
- HEAD documental `0f779ea`; depois foram acrescentados o documento 14E.2 e seu registro. Score continua 92/100; corpus PT-BR autorizado/dupla anotação/adjudicação/holdout não foram fornecidos.

## 11/12/2026 — Resultado #3769 e fila #3770
- #3769 / run `48901375024` terminou **SUCCESS 6/6**, inclusive FlaUI, e publicou Windows x64, portable e installer IDs `16583128166`, `16583073127`, `16582958370`.
- O SHA `75e76cf` continha uma exigência transitória incompatível com o manifesto exemplo; a alteração foi removida e o formato do runner restaurado em `062c1b2`. Não usar #3769 como validação de mudança no contrato de manifesto.
- HEAD documental/checkpoint mais recente `e0609a9`; #3770 no SHA `062c1b2` ainda em execução: Ubuntu Sync SUCCESS, Windows Sync/Cloud Worker/Playwright em andamento no último checkpoint.
- Não declarar sincronismo real avançado; score 92/100, sem corpus autorizado PT-BR/anotações/adjudicação/holdout. Próxima tarefa de código exige mapear schema C# 1 para runner Python e fixtures, sem inventar campos ou direitos.

## 11/12/2026 — Correção do formato WhisperX / #3769–#3770
- Patch preliminar `75e76cf` exigia schema v2/owner/date e `language=pt-BR`; ao conferir `manifest.example.json` e o guia, foi constatado que o formato documentado do runner é `cases[]` + `id/audio/lyrics_file`, sem esses campos. A exigência especulativa foi removida em `062c1b228c4f171da2d83172b460f6ea374b2804`.
- #3769 continuava em build Windows (Sync Windows/Ubuntu, Cloud Worker, Playwright, OfflineTests e Qwen3 offline aprovados; etapa ativa Setup Rust toolchain). #3770 no SHA corrigido estava pendente; não presumir sucesso antes do resultado final.
- Próxima ação de código: 14E.2 requer contrato explícito compatível entre runner Python e `AuthorizedSingingCorpusManifest` C# schema 1, com testes e fixture versionado; sem fabricar autorização nem gravar mídia privada no Git. Score acústico 92/100.

## 11/12/2026 — Retomada após Windows build #3764 e lotes 14E.1b–1c
- Contextualização da CI #3764: o único job em falha foi Desktop UI smoke/FlaUI, timeout 0x800705B4 em UIA3 FromHandle dentro de EnumWindows; demais jobs, inclusive build Windows, passaram. Não era erro provado do produto.
- Correção integrada em 544d1e005380f0ecd7b9a99eadaf350c51ebdbe5; run #3765 SUCCESS 6/6. Chamadas COM movidas para fora do callback Win32; nenhum código WPF de produto alterado.
- 14E.1b validado em #3767 (025f5de5...): section_id/occurrence_id/layer não são inventados na predição.
- 14E.1c validado em #3768 (95082637...): CLI evaluate_alignment.py --require-identities recusa saída pendente (exit 2/invalid_input) e aceita saída anotada com relatório.
- Próxima etapa proposta, ainda não implementada: adicionar validação estrita de metadados no manifesto cases do run_validation_batch.py antes do worker, incluindo identidade do caso, relacionamento vocal/playback, licença/consentimento e split de holdout; alinhar o schema com os documentos e o validador C# existente.
- Bloqueios externos permanecem: corpus PT-BR autorizado, anotação dupla/adjudicação/holdout e trust anchor. Sem isso não há teste acústico real nem aumento do score 92/100.



## 11/12/2026 — REGISTRO PERMANENTE DE NÃO-RETRABALHO, ATIVOS E EVIDÊNCIAS

### Regra inviolável de progresso
- **Não repetir trabalho certificado.** Antes de criar código, ferramenta, sampler, adapter, benchmark, teste ou pipeline, pesquisar este registro, o roadmap, os commits e os artefatos existentes.
- Um resultado SUCCESS com SHA/run identificados vira ativo certificado para o escopo exato que foi testado. Reutilizar o resultado; não reconstruir nem reexecutar apenas por rotina.
- Reabrir um ativo somente se houver: (a) falha nova reproduzível; (b) regressão demonstrada; (c) mudança explícita de requisito; ou (d) evidência anterior insuficiente para a afirmação que se pretende fazer. Registrar motivo, evidência e menor correção possível.
- Testes verdes não são repetidos por padrão. Se uma CI consolidada for necessária por alteração nova, executar apenas os gates impactados e dependências obrigatórias; preservar evidências verdes anteriores e explicar a razão da validação.
- Nunca substituir uma implementação existente por uma segunda implementação equivalente sem prova técnica de que a primeira é insuficiente. Preferir extensão e integração do componente já implantado.
- Nunca apagar histórico, reduzir thresholds, enfraquecer gates, trocar evidência real por fixture, marcar pendência como concluída ou declarar perfeição/inerrância sem medição.
- Em cada lote: identificar ativo reutilizado, lacuna objetiva, patch mínimo, critério de aceite, evidência nova e o que explicitamente NÃO foi refeito.

### Ativo certificado — amostragem de processos dos Lotes 61–63
- O sampler da árvore de processos já existe em `tools/whisperx-aligner/run_validation_batch.py`, usando `psutil`.
- Cobertura registrada: PID/process tree e descendentes, CPU amostrada, RSS/memória, pico observado, intervalo de amostragem e `sampling_error_count`.
- **Status: trabalho previamente validado nos Lotes 61–63; não recriar outro sampler em C#, Python ou workflow.**
- Reutilizar o runner e seus dados. Só corrigir se uma falha concreta no sampler existente for reproduzida e apontada por teste/log. A instrumentação adicional 14D.1.1 deve ser tratada como cobertura/contrato e não como justificativa para duplicar o coletor.
- Distinção obrigatória: telemetria amostrada não é perfilamento contínuo nem prova de qualidade acústica. Não ampliar a afirmação além dos campos realmente coletados.

### Inventário técnico a reutilizar — não duplicar
- Alinhamento e áudio: WhisperX; mVocalToolkit (campos de confiança lexical/acústica); Whisper.NET; Qwen3-ASR; FFmpeg; librosa; extração temporal de chroma em `LocalAudioFingerprintService.ExtractTemporalChromaFrames`; DTW/subsequence alignment; separação vocal já presente no projeto.
- Serviços existentes identificados: `VocalPlaybackIncrementalSessionOrchestrator`; `PlaybackReferenceAlignmentService`; `ChromaSubsequenceAligner`; `AutonomousAlignmentOrchestrator`; `MVocalToolkitTrustedHostComposition`; `WhisperXForcedAlignmentClient`; `TurboLyricsLocalService`; `LocalAudioFingerprintService`.
- Integração de produto já existente: `MainWindow.AiStudioWorkspace.cs`, `MainWindow.AiPreparationIntegration.cs`, `MainWindow.AiQuickPanel.cs` e seleção de vocal stem. Auditar o caller real antes de criar outro fluxo.
- Infraestrutura de execução: `EngineExecutorContract`, `WorkerProcessLifecycle`, `HardwareCapabilityService`, worker Cloudflare e manifestos/guards existentes.
- Testes/gates existentes: OfflineTests transacionais, sync Windows e Ubuntu, Cloud Worker, Playwright, FlaUI Principal, Qwen3 offline inference, verificação de assets/payload, build Windows e publicação dos pacotes x64/portable/installer.
- Empacotamento nativo: Rust/native AdBlock e bundle uBlock Origin Lite já fazem parte do pipeline validado.
- Ferramentas já catalogadas no repositório em `docs/TESTING_E_AI_TOOLCHAIN_CATALOG_2026-12-10.md`; consultar antes de recomendar/instalar ferramentas equivalentes.
- Não reintroduzir stable-ts sem justificativa: projeto upstream arquivado. Auditar licença antes de adicionar Essentia (AGPL) ou qualquer dependência.

### Evidências recentes e limites
- CI #3613 / run 48705535972 / SHA 7e152a754fbb2e1e630c723175fb1b3a8274ca79: SUCCESS 6/6. Validou gates automatizados e publicou artefatos Principal x64/portable/installer (IDs 16482218623, 16482528140, 16483922615).
- CI #3614 / run 48705602608 / SHA 71a21862a87b498b23f0929b64c8bcce95e5595a: falha isolada na assertion de CSV com aspas; PID/CPU/memória do worker passaram. Não reimplementar a telemetria.
- Correção de teste: commit a728784abf1a078f903dc6621b5fd5470f0fcd97.
- CI #3615 / run 48706888085 / SHA a728784abf1a078f903dc6621b5fd5470f0fcd97: SUCCESS em todos os seis jobs: Sync Windows, Sync Ubuntu, Cloud Worker, Playwright, Windows build/Qwen3 offline/native AdBlock/artefatos e FlaUI Principal. Artefatos verificados pelo workflow.
- #3615 confirma build e contratos/testes automatizados. **Não** confirma alinhamento acústico real de canto, transferência vocal→instrumental em gravação real, precisão PT-BR adjudicada, nem aceitação física em i5/Xeon/Holyrics.
- Score acústico permanece 92/100 até avaliação real independente e corpus autorizado. Não inflar score por build verde.

### Política de qualidade do sincronismo
- Objetivo de qualidade: desempenho e precisão máximos tecnicamente demonstráveis, com engines complementares concorrentes quando isso acrescentar evidência independente; não sacrificar precisão por velocidade.
- Não criar “votação” cega nem fazer média de timestamps conflitantes. Comparar tokens, limites, confiança lexical/acústica, cobertura, drift, mediana/P95/máximo e proveniência por engine/version/hash; abster-se quando não houver evidência suficiente.
- Alinhamento instrumental deve depender de âncoras acústicas independentes e mapeamento monotônico vocal→instrumental. Sem âncoras reais confiáveis, retornar NeedsReview/abstenção e não criar cues nem projetar automaticamente.
- Candidate-only/review gate pode ser integrado ao caller real sem alterar player, scheduler, timeline/cues ativos, projeção, sync manual ou fallback.
- “Quase perfeito” é objetivo de engenharia, não promessa. Medir erro em áudio cantado PT-BR autorizado, com duas anotações independentes e holdout; reportar mediana, P95, máximo, drift, cobertura e abstenções. Não chamar fixtures sintéticas de validação acústica.

### Regras de branches, continuidade e execução
- Principal: `feature/ai-sync-original-left`; Equipe: `feature/ai-sync-equipe-right`. Implementar e validar Principal primeiro; portar seletivamente e validar Equipe preservando diferenças de layout.
- Proibido alterar `main`, fazer merge, misturar layouts, alterar Android/APK/DeX, player, scheduler, timeline/cues ativos, projeção/Holyrics, sync manual ou fallback.
- GitHub é a fonte de verdade. Registrar cada lote com data, branch, SHA, run ID, jobs, artefatos, hashes e pendências. Não afirmar que memória foi salva sem commit confirmado.
- Janela solicitada pelo usuário: concluir o escopo de engenharia remanescente em até cinco horas; meta operacional agressiva, sem prometer aceite externo que dependa de áudio autorizado ou hardware físico indisponível.
- O trabalho deve avançar no que falta e corrigir somente falhas demonstradas. Nunca voltar a construir o sampler 61–63 ou qualquer ativo já certificado.



## 10/12/2026 — correção da CI #3490 e proteção da fila
- CI #3490 / run 48589805948: cloud-worker-tests SUCCESS; build Windows FAILED no teste `04.5 rejeita mapa temporal não monotônico`. A falha foi causada por um fixture incorreto: os anchors instrumentais 1, 9, 21 eram estritamente crescentes e, portanto, monotônicos. Corrigir o fixture para 1, 22, 21, que realmente cruza a ordem temporal. Não foi uma falha do algoritmo nesse caso.
- A configuração do workflow Principal usava `cancel-in-progress: true`, que cancelava uma validação ativa quando outro push chegava na mesma branch. Alterado para `false` para preservar a execução ativa e permitir que uma execução seguinte aguarde.
- Limite importante: o GitHub mantém no máximo uma execução pendente por grupo de concorrência; novas execuções pendentes podem substituir a anterior. Isso impede cancelamento da ativa, mas não cria um agente de desenvolvimento autônomo nem garante fila ilimitada de lotes.
- Continuidade real de lotes de código ainda exige um executor de agente com credenciais e permissões, ou commits pré-preparados. GitHub Actions sozinho só executa o que está programado; não inventa nem corrige código C# sem um agente de codificação configurado. A correção automática desta rodada é limitada ao fixture determinístico, seguida por nova CI.
- Próxima ação: CI da correção; se verde, avançar com lote 14A na Principal. Se falhar, analisar logs e corrigir antes de seguir.
## 10/12/2026 — execução técnica 04.4–04.6 em andamento
- 04.3 CI #3489 / run 48587029968: COMPLETED / SUCCESS nos jobs cloud-worker-tests e build. HEAD anterior confirmado em 65d9bef6db4af57d2e4a9f4b0d3f7d827ac10619.
- Commit documental de retomada manual: 61e120300bfeca192285a975a3ec481e3df62e8e.
- Implementação preparada para lote consolidado: 04.4 regressões de ocorrências repetidas/omitidas; 04.5 mapa piecewise-linear monotônico baseado exclusivamente em âncoras acústicas independentes, com cobertura, offset/drift e proxy de incerteza (não erro medido), sem criação de cues; 04.6 diagnóstico de consenso entre engines versionadas, com conflitos de tokens e divergência P95/máximo, sem média ou promoção.
- Os testes novos são contratuais/sintéticos e não provam sincronismo acústico real. 14A trust independente, 14B adapter acústico real, 14C validação real da transferência, 14D hardware físico, 14E corpus autorizado e 14F aceite integrado permanecem dependentes de recursos/evidências externos; não serão falsamente marcados como concluídos.
- Nenhuma UI/XAML, player, scheduler, cue ativa, projeção, sync manual, fallback, Android, Equipe ou main alterados.

---

## 10/12/2026 — retomada em execução manual sequencial (sem automação noturna)

- Pedido do usuário: interromper o avanço noturno, pois somente uma das oito execuções previstas ocorreu e o mecanismo consumiu tempo sem entregar sequência útil. Automação `Lyravoxen — avanço noturno` foi pausada pelo assistente; não reativar.
- Regra operacional atual: avançar nesta conversa, em lotes sequenciais, enquanto o usuário estiver presente e emitir comandos de continuidade. Não afirmar execução em segundo plano nem pré-registro automático que não dispara trabalho.
- Ordem aprovada: 04.3 → 04.4 → 04.5 → 04.6 → 14A → 14B → 14C → 14D → 14E → 14F. Desenvolvimento exclusivamente em `feature/ai-sync-original-left`; portagem seletiva para Equipe só após pacote Principal.
- 04.3 commit `65d9bef6db4af57d2e4a9f4b0d3f7d827ac10619`; CI #3489 / run `48587029968` COMPLETED / SUCCESS. Jobs cloud-worker-tests e build SUCCESS; três artefatos do workflow foram publicados conforme o job de verificação. Isso valida build/testes automatizados, não sincronismo acústico real.
- HEAD Principal confirmado: `65d9bef6db4af57d2e4a9f4b0d3f7d827ac10619`. Nenhuma CI de código está ativa neste checkpoint.
- 04.4 tem base implementada em `VocalAlignmentComparisonService`: chaves por section_id/occurrence_id/layer, LCS e abstenção quando identidade parcial. A rodada deve ampliar casos de repetição/omissão/inserção e garantir que refrões homônimos não cruzem ocorrências.
- 04.5: implementar contrato de mapa vocal→instrumental que aceite somente âncoras acústicas independentes, monotonicidade, cobertura, offset/drift e incerteza declarada; sem áudio/âncoras reais, retornar abstenção e não produzir cues.
- 04.6: implementar diagnóstico de consenso entre engines por token/limites/confiança/cobertura; não calcular média cega de timestamps nem aprovar automaticamente.
- 14A: 14A.1 de integridade local já existe; trust independente continua pendente. Não tratar hash autodeclarado pelo adapter como atestação.
- 14B/14C dependem de adapters e gravações autorizadas reais; não alegar implementação acústica real sem engine validada. 14D exige i5/Xeon físicos; 14E exige corpus PT-BR autorizado, duas anotações e holdout; 14F é gate de aceite integrado proposto, não conclusão automática.
- Restrições: não alterar main, Android/APK/DeX, XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback. Não mexer em Equipe até portagem final. Score acústico permanece 92/100.
- Próxima ação: executar 04.4–04.6 em implementação isolada e testes; avançar 14A somente onde houver provider independente comprovável; registrar bloqueios reais para 14B–14F sem preencher lacunas com fixtures.

---



## 08/12/2026 — Correção N7 de namespace + trust gate enviada; nova CI ativa

- Os runs #3071 Principal e #3072 Equipe falharam no build Windows por ausência de System.IO no novo orquestrador; cloud-worker-tests havia passado 21/21 em ambos. Causa corrigida adicionando using System.IO.
- Endurecimento aplicado junto: IAlignmentEngineTrustProvider passa a ser obrigatório para tornar adapter elegível; hashes em formato SHA-256 declarados pelo próprio adapter não bastam. Sem provider confiável, engines são excluídas com reason code. Teste fake apenas valida o filtro.
- Commits de correção: Equipe b21194adf84af5a17503b330775ae1559ef7ec0c; Principal 7f33eb048813cdb57f24dfd6c3e72354b63a9752.
- Novas CIs: Equipe #3073 / run 48179854068; Principal #3074 / run 48179991322. Ambas estavam em cloud-worker-tests, sem falhas, no último check; builds Windows ainda não haviam começado.
- N7.1/N7.2 continuam em validação, não declarar concluídos até ambos builds Windows SUCCESS. Não iniciar N7.3 ainda.


## N7.1 — trust gate de manifesto e correção de namespace a portar (08/12/2026)

- Principal #3071 passou cloud-worker-tests 21/21, mas build falhou por ausência de using System.IO no novo AutonomousAlignmentOrchestrator.cs (File/Path/Directory/FileStream/IOException).
- A Equipe já recebeu a correção e endurecimento: using System.IO + IAlignmentEngineTrustProvider obrigatório para executar adapter. Hashes de código/modelo declarados pelo próprio adapter não bastam; sem provedor confiável de manifesto, engine fica inelegível com reason code. O teste usa provider fake apenas para provar o filtro, nunca para atestar áudio.
- Portar para Principal somente as alterações do orquestrador e do teste N7, preservando o csproj e fixtures originais restaurados do HEAD validado 8244d382.


## N7.1/N7.2 — falha de build Windows identificada (08/12/2026)

- Principal #3071 / run 48178819789: cloud-worker-tests SUCCESS 21/21; build Windows FAILED por falta de using System.IO em AutonomousAlignmentOrchestrator.cs (File, Path, Directory, FileStream, IOException não resolvidos). O erro está no arquivo novo, não em serviços preexistentes.
- Equipe #3072 / run 48178824195: cloud-worker-tests SUCCESS 21/21; build estava em andamento no último check, mas o mesmo erro de namespace é esperado e será corrigido nas duas branches antes de nova validação.
- Correção pontual planejada: adicionar using System.IO; no orquestrador em ambas as branches. Revisar também o gate de confiança dos hashes de engine/model para não aceitar autodeclaração do adapter como prova de proveniência; sem trust provider de manifesto, engine deve ficar inelegível.
- N7.1/N7.2 ainda pendentes de build Windows SUCCESS nas duas variantes. Não iniciar N7.3.


## 08/12/2026 — N7.1/N7.2 implementados; CI em validação

- Código criado: src/Lyravoxen.Desktop/Services/AutonomousAlignmentOrchestrator.cs. Define IAutonomousAlignmentEngineAdapter, request/result/report, filtros de elegibilidade (canto, letra de referência, timestamps de palavra, idioma, instalação, licença conhecida e hashes SHA-256), cálculo de hashes reais de áudio/letra, staging por engine, limite de concorrência baseado em HardwareCapabilityService, timeout por engine, budget global, cancelamento e coleta shadow-only. Não altera cues/projeção/UI.
- Teste OfflineTests adicionado para dois adapters de teste, identidade exata, concorrência limitada e exclusão de licença desconhecida. Fakes só testam scheduler/contratos, não precisão musical.
- Equipe commit de implementação/teste: e21f5362d04d577ae87ff06c854e3c6fb4f72308; HEAD posterior observado 182de9283a3dff8a7a4156c2a37860b4d3d8f3e6 (mudança adicional no harness para executar TestAutonomousAlignmentEvidenceContracts; preservar e auditar antes de portar). Run #3072 / 48178824195: cloud-worker-tests SUCCESS 21/21; build Windows em andamento no último check.
- Principal commit de portagem seletiva: 5c8f4454916bda4d22ecf50dd267f6800af6e56c. Run #3071 / 48178819789: cloud-worker-tests SUCCESS 21/21; build Windows em andamento no último check.
- Correção de portagem: Principal OfflineTests.csproj e Program.cs foram restaurados do HEAD validado 8244d382 e receberam somente a referência/método/teste N7; referências preexistentes AsyncSemaphoreLease e RuntimeModelPathGuard preservadas. O run #3070 falhou porque uma portagem ampla substituiu essas referências; corrigido seletivamente em #3071.
- Run #3067 Team também falhou inicialmente por argumento ausente no fake AlignmentCandidate; fixture corrigido no commit e21f...; #3069 foi cancelado pelo commit seguinte. Não confundir esses runs intermediários com CI final.
- N7.1/N7.2 ainda NÃO estão concluídos: aguardam builds Windows de #3072 e #3071. N7.3 cache e N7.4 retry/report ainda pendentes. Próxima ação: confirmar CI e revisar elegibilidade/proveniência antes de ampliar o orquestrador; sem adapters reais ainda, não há sincronização autônoma real em produção.


## N7 port — recuperação de diferenças pré-existentes na Principal (08/12/2026)

- A CI Principal #3070 / run 48178392896 revelou que a portagem inicial do OfflineTests.csproj da Equipe sobrescreveu referências específicas que já existiam na Principal (AsyncSemaphoreLease.cs e RuntimeModelPathGuard.cs). Isso gerou erros de compilação em TurboLyricsLocalService; não são erros do novo orquestrador.
- A portagem inicial de Program.cs também foi ampla demais. Correção: restaurar Program.cs e csproj da Principal a partir do HEAD validado 8244d382550a47adf71aec04de26c4e9ed4074d8 e aplicar somente o método/teste N7 e a referência do novo arquivo, preservando todas as diferenças legítimas da Principal.
- Nenhuma alteração de serviço de produção fora do orquestrador; comparar os arquivos funcionais compartilhados e preservar referências pré-existentes específicas da branch.


## N7.1/N7.2 — primeira CI encontrou erro de compilação no fixture (08/12/2026)

- Equipe run #3067 / 48178040272 falhou no build de OfflineTests: Program.cs linha 1644, CS7036, construtor AlignmentCandidate recebeu argumentos deslocados e não recebeu Metrics. Causa no fake adapter do teste, não no orquestrador em runtime.
- Correção pontual planejada: adicionar EngineId como segundo argumento do AlignmentCandidate no fixture; revisar assinatura completa e rerodar CI. Nenhum score fake será usado como prova acústica; fixture serve apenas para scheduling e identidade.
- Próxima ação: corrigir fixture na Equipe, validar, depois portar idêntico para Principal. Não iniciar N7.3 antes de N7.1/N7.2 compilarem nas duas variantes.


## N7.1 + N7.2 — implementação em portagem para Principal (08/12/2026)

- Portar o mesmo orquestrador bounded desenvolvido e testado primeiro na Equipe: interface adapter, elegibilidade por capability/licença/hash, SHA-256 de áudio/letra, staging por engine, concorrência adaptativa por hardware, timeout, budget global, cancelamento e relatório shadow-only.
- Arquivos previstos: AutonomousAlignmentOrchestrator.cs; OfflineTests/Program.cs; OfflineTests.csproj. Nenhuma alteração de UI/layout/player/cues/projeção.
- Aguardar CI Equipe; portar sem copiar XAML. Validar os mesmos testes e build na Principal.


## 08/12/2026 — Auditoria de continuidade e roteiro mestre

- Usuário pediu confirmar registro de decisões, propostas, comandos e lotes e avançar sem reiniciar.
- Criado docs/AI_AUTONOMOUS_SYNC_BATCH_ROADMAP.md com lotes N7.1–N7.5, N8–N11 e sequência operacional.
- Equipe #3066 / run 48175843475 / SHA 02945cc2cabebb5c21e5efe8cfa4ea075115108f / SUCCESS.
- Principal #3065 / run 48175614579 / SHA 8244d382550a47adf71aec04de26c4e9ed4074d8 / SUCCESS. SHAs diferentes.
- Próxima etapa: N7.1 + N7.2, shadow-only, sem UI/layout/cues/projeção. Reutilizar EngineExecutorContract, WorkerProcessLifecycle e HardwareCapabilityService.
## 08/12/2026 — N7.1 implementação autorizada pelo protocolo do projeto
N7.1 cria serviço isolado AutonomousAlignmentOrchestrator com adapters injetados, gates de capability/licença/idioma/singing/reference-lyrics, hashes SHA-256 exatos de áudio/letra, scheduling limitado, timeout/cancelamento, isolamento de erros e cache identity-aware com gravação atômica. Sem engine adapter real nesta etapa, sem WordCue gerado, sem promoção, sem UI/projeção. Testes fake provam só infraestrutura. N7.2 adaptará clients existentes após provar contratos; Qwen3-ASR e separação vocal automática seguem em N8.


## 08/12/2026 — Hardening N6 + J16 corrigido e CI concluída

- Última validação #3066 / run 48175843475: `COMPLETED / SUCCESS`, SHA `02945cc2cabebb5c21e5efe8cfa4ea075115108f`; ambos jobs `cloud-worker-tests` e `build` SUCCESS. 
- J16: falha foi divergência histórica entre branches. Equipe tinha versão de AtomicRuntimePromotion que limpava backups quando ativo válido; Principal tinha versão que preserva rollback. Portada versão segura da Principal à Equipe (blob SHA comum `3ed2b9ec861a83a91e41e277ef3d5833aa1ccf11`). Teste atualizado para exigir `false` e preservar backup completo + manifests órfãos quando runtime ativo é válido.
- Run intermediário #3063 Principal falhou em J16 antes de chegar ao N6; Equipe #3064 falhou pela implementação antiga; após sincronizar serviço e expectativa, #3065/#3066 passaram todos os testes e builds.
- N6 provenance hardening: métrica agora requer producer identity/version/hash, evidence artifact SHA-256, benchmark manifest SHA-256, evaluation method/version e calibration report; policy recebe `IAlignmentEvidenceTrustProvider`. Sem provider confiável configurado, BLOCKED. Test provider é fake e só testa a lógica.
- Commits: hardening Equipe `93724c163e27591ef28b5ca95ecab02d5c6c807c`, Principal `acd748c4343ed9cd8d6ff4d2ccc1660bab1b9ed1`; Equipe J16 `05d11ccf61627894f94d067300f0af802a3bf3d3`; Principal J16 `05d11ccf61627894f94d067300f0af802a3bf3d3`. CI final: Equipe `02945cc2cabebb5c21e5efe8cfa4ea075115108f`; Principal `02945cc2cabebb5c21e5efe8cfa4ea075115108f`.
- Artefatos da compilação final:
| Artefato | ID | Bytes | SHA-256 |
|---|---:|---:|---|
| Lyravoxen-Equipe-Windows-x64 | 16224337583 | 88157713 bytes | 8df11c9d310b628aa952080df995d90d354688d85fe0882e0271e669d58ea4b7 |
| Lyravoxen-Equipe-Windows-x64-portable | 16224786767 | 88155503 bytes | 325ee5b2a8d17880b1af47e01e25a920258415c2961359557afc7bc0d3cd8568 |
| Lyravoxen-Equipe-Installer-Windows-x64 | 16224192726 | 62649690 bytes | 33eb7ce28a2ee712659c64a8653a3b6561ca04d483f48830a8aa1ad7d223601b |
- Nenhuma mudança de layout/XAML/UI; nenhuma aplicação automática de timeline. Score de sincronismo musical permanece 92/100, ainda dependente de corpus acústico cantado PT-BR e aceitação física.
- Próximo trabalho: N7, orquestrador local-first em shadow, reusando EngineExecutorContract/WorkerProcessLifecycle/HardwareCapabilityService, com adapters elegíveis por capabilities/licenças, concorrência limitada, timeout/cancelamento, retries e cache idempotente. Antes de iniciar, verificar Actions quiescente. N8 será adapter real Qwen3-ASR e separação vocal automática licenciada; Turbo-Lyrics continua fora do fluxo automático até esse stem estar disponível.


## 08/12/2026 — Divergência Principal/Equipe encontrada em AtomicRuntimePromotion

- #3064 Equipe voltou a falhar em J16 após ajuste de teste. A inspeção direta dos branches identificou causa real: `AtomicRuntimePromotion.cs` não era igual. Equipe ainda apagava backups completos quando `isActiveValid()` retornava true; Principal já preservava rollback material e retornava false.
- Teste sincronizado sozinho não bastava. Correção: portar implementação segura da Principal para Equipe, preservar material de rollback quando runtime ativo válido, e rodar nova CI. Não tocar N6 contracts nem UI/layout.
- Esse achado evidencia que a sincronização entre branches precisa comparar serviços funcionais, não só arquivos N6 recém-criados.


## 08/12/2026 — CI 3063: falha antiga J16 identificada e expectativa alinhada à política atual

- Principal run #3063 / 48175078896 falhou no teste pré-existente J16 em TestInterruptedRuntimePromotionRecovery, Program.cs:120. Não falhou no novo N6: o harness encerrou antes de alcançar o teste N6.
- O código atual de AtomicRuntimePromotion.RecoverInterruptedPromotion retorna false imediatamente quando isActiveValid() é true, e seu comentário diz expressamente que NÃO remove material de rollback durante recovery para preservar pares em caso de falha de filesystem. A falha era o teste exigir limpeza de staleBackup e staleManifest, comportamento incompatível com a política implementada.
- Equipe #3062 / 48174984870 estava em andamento no último estado consultado; conferir run/resultado antes do próximo push.
- Escopo corretivo: somente Program.cs, caso J16 alterado para confirmar false e preservar diretório backup, manifesto e manifesto órfão quando runtime ativo válido. AtomicRuntimePromotion não é alterado. Portar idêntico às duas branches em commit consolidado. N6 provenance gate fica intacto.


## 08/12/2026 — N6 provenance hardening: implementação enviada

- N6 foi reforçado: toda métrica exige produtor/versão, SHA-256 do producer payload, evidence artifact, benchmark manifest, evaluation method/version e calibration report. O validator verifica os hashes e os vínculos com a attestation do bundle.
- PromotionPolicy agora exige IAlignmentEvidenceTrustProvider externo e attestation que vincule calibration id, report hash, benchmark manifest hash, evaluator id/version. Sem provider, retorna BLOCKED. O provedor de teste é fake e só verifica a lógica; não é um validador real de benchmark nem prova de qualidade acústica.
- Arquivos alterados neste escopo: AutonomousAlignmentContracts.cs e OfflineTests/Program.cs; testes atualizados para ausência de trusted provider bloqueada e fake provider de teste. Sem UI/layout/player.
- Próxima ação: espelhar o mesmo commit nas duas branches via Git Data API (um commit por variante), executar #CI; em caso de regressão corrigir e revalidar. N7 só começa após esse gate estabilizar.


## 08/12/2026 — Hardening da proveniência do N6 antes do N7

- Pedido vinculante: o usuário não quer alinhar/corrigir palavras e timestamps manualmente; a integração deve detectar conflitos e reprocessar automaticamente. Não promover uma métrica declarada pela própria engine sem proveniência verificável.
- Auditoria do N6 identificou risco: AlignmentCandidateMetric.Value e CalibrationId eram inseridos pelo candidato/adaptador, sem prova de quem calculou o score ou qual artefato/relatório sustentou o valor. Um adapter poderia preencher score alto; por isso não conectar N6 a produção.
- Alteração planejada antes do código: acrescentar provenance record por métrica (producer id/version/hash, evidence artifact SHA-256, benchmark manifest SHA-256, evaluation method id/version e calibration id); validator exige provenance coerente com bundle; promoção exige trust provider externo configurado, que confirme o relatório de calibração/holdout. Sem provider confiável, promoção deve continuar BLOCKED. O teste positivo usa fake trust provider somente para testar a função, não prova evidência acústica.
- Arquivos de código planejados: AutonomousAlignmentContracts.cs, tests/Lyravoxen.OfflineTests/Program.cs; csproj só se arquivos auxiliares forem criados. Portar igualdade para Principal/Equipe em um commit consolidado por branch; não tocar UI/layout/player.
- Contexto N7: infraestrutura deve reutilizar EngineExecutorContract, WorkerProcessLifecycle e HardwareCapabilityService; N7 apenas coordena em shadow, sem auto-promoção nem aplicação a projeção. Engines Qwen3-ASR e separador vocal serão adapters posteriores em N8; Turbo-Lyrics não pode depender de seleção manual do stem.


## 08/12/2026 — N7 orquestrador: intenção e escopo pré-registrados

- Pedido: IA deve sincronizar sem exigir edição manual; engines precisam trabalhar juntas e se corrigir, com fallback/reprocessamento automático e resultado honesto quando não houver evidência.
- N6 foi aprovado nas duas branches no run #3060 (Equipe) e #3061 (Principal), ambos jobs cloud-worker-tests e build SUCCESS, com três artifacts por variante.
- Próximo lote N7 registrado em docs/N7_AUTONOMOUS_ALIGNMENT_ORCHESTRATOR_PLAN.md. Prevê orquestrador local-first, idempotente, adaptadores por capability/licença, concorrência limitada, cancelamento/timeouts, retries locais limitados, cache por SHA-256 e diagnósticos em shadow.
- N7 explicitamente não muda UI, layouts, projeção, fluxo de Pedidos/Biblioteca ou auto-promoção. Turbo-Lyrics ainda depende de vocal stem; seleção manual pelo operador não deve permanecer no fluxo final, então separador automático fica em N8.
- Próximos arquivos de código propostos: AutonomousAlignmentOrchestrator.cs (+ AlignmentRetryPlanner.cs se necessário); adicionar testes e csproj. Testes com fake adapters apenas para orquestração, nunca para afirmar precisão acústica.
- Antes de código N7, pré-registrar caminho e plano no RETOMADA/MEMORIA de ambas variantes e commitar documentos primeiro. Actions deve estar quiescente por cancel-in-progress.
## 08/12/2026 — Lote N6 implementado: contratos e gate de promoção

- Requisito vinculante do usuário: sincronização manual palavra/timestamp não pode ser o fluxo normal. Objetivo é orquestração de engines que se verificam, refinam e reprocessam automaticamente. Ajuste manual fica só como diagnóstico excepcional; em baixa evidência, não inventar sincronismo.
- Implementação N6 em ambas variantes: `AutonomousAlignmentContracts.cs` define capacidades/licenças/idiomas, candidates, métricas separadas, evidência de áudio/letra, retry plan, decisão de promoção e validator.
- `AutonomousAlignmentPromotionPolicy` exige holdout pré-registrado, ID de calibração exato, diversidade de pelo menos duas engines independentes e métricas calibradas acústica/temporal/estrutural. Gate bloqueado sem todas as provas. Esta fase NÃO promove resultados reais; teste positivo é apenas sintético de política.
- `Lyravoxen.OfflineTests.csproj` inclui contrato novo e `Program.cs` tem testes para áudio/letra divergentes, revisão/licença ausente, hashes, duração, timeline, métricas NaN, timeout, falta de diversidade, calibração/holdout ausentes e cenário sintético completo.
- Equipe commit código: `c872af030edee9a7247dd3c8e13618163440d5a1`; csproj `278d869b419b5d7dfb0debc8c8958248a47294f2`; testes `25e9f09e0a13cdf12e1c5acf451cd7066edf890e`.
- Principal commit código: `0a95b53b60101873592ed9d1e765607f6208c87e`; csproj `b504645282462603d0ba8ff2208885c46fbb256d`; testes `acc0012dfa6d08f4b234f6fdaaa9d9c41ae5f233`.
- CI Equipe #3060 run `48172256783`: `cloud-worker-tests` SUCCESS; build ainda ativo em `Build Windows installer`. Artefatos: Windows x64 ID `16220944861`, portable ID `16224290037`; installer pendente no último checkpoint.
- CI Principal #3061 run `48172266523`: run COMPLETED SUCCESS, `cloud-worker-tests` e `build` SUCCESS. Artefatos: x64 ID `16221304564`, portable ID `16224005351`, installer ID `16223142764`.
- Score funcional musical permanece 92/100; sem aumento por contrato/testes sintéticos. N6 implementa fundação contratual; não faz integração real, separação vocal ou auto-promoção.
- Próximo lote N7: auditoria final dos serviços e contratos, criar orquestrador de jobs idempotente/cancelável, adaptadores para engines existentes (WhisperX, mVocalToolkit, Turbo-Lyrics apenas se houver stem automático), shadow report e retry planner. Não ligar produção/projeção nesta etapa. N8 inclui adapter real Qwen3-ASR e separação vocal licenciada/gerenciada.
- Preservar layout Principal à esquerda e Equipe à direita. Não alterar main, não mesclar. Verificar se Actions está quiescente antes de novo commit por cancel-in-progress.
## 08/12/2026 — N6: requisito de sincronização autônoma multi-IA (registro de continuidade)

- Pedido explícito do usuário: sincronização de letras não deve depender de correção manual de timestamps/palavras como etapa normal. Objetivo do produto: máquina de inteligências integradas, que confronte resultados, corrija/reprocesse automaticamente e prepare timeline pronta para projeção. Revisão manual apenas como contingência excepcional; se qualidade insuficiente, não inventar sincronismo.
- Build #3055 Equipe / run 48168097109 / SHA 759eb31871e25151819215dc9b68c74ec3b272c9 SUCCESS nos jobs cloud-worker-tests e build; três artefatos verificados.
- Build par #3054 Principal / run 48168007266 / SHA 8dcf925f11f7984bcf05213be8b9834dd0d7fbe1 SUCCESS nos mesmos dois jobs; três artefatos verificados.
- Falhas anteriores N5: Principal #3052 e Equipe #3053 falharam na assertion que exigia igualdade exata de 50ms em double. Logs confirmam assertion N5; alteração seguinte usa tolerância abs(delta-50)<0.001. #3054/#3055 passaram. A correção é do teste numérico, não constitui evidência acústica real.
- Achado de arquitetura: LyricEngineShadowRouter continua explicitamente shadow-only, mantém cues originais e NeedsReview=true; VocalAlignmentComparisonService apenas compara timelines já produzidas; parsers mVocalToolkit/Turbo-Lyrics permanecem review-only. Não há promoção automática/orquestração de retries demonstrada.
- Novo documento de especificação registrado: docs/AI_AUTONOMOUS_SYNC_N6_SPEC.md (commit documental b54625769d937095bf8dfbf33624ae65b8f90f6c). Define contrato de evidências, orquestrador, adaptadores, retry plan, refinamento acústico, política calibrada de promoção, projeção automática e lotes N6–N14.
- Pesquisa técnica: Qwen3-ASR upstream declara suporte a Portuguese, Singing Voice e Songs with BGM; Qwen3-ForcedAligner upstream declara áudio speech, portanto é apenas experimental até benchmark de canto. Singhouse/lyricsync oferece referência de arquitetura CTC ensemble, mas aplicativo AGPL-3.0-only; não copiar código sem revisão. Demucs original está arquivado desde 01/01/2025; avaliar alternativa mantida antes de escolhê-lo como novo componente. 
- Score musical permanece 92/100; sem aumento por CI sintética, pesquisa ou spec.
- Próxima ação: auditar os pontos de entrada reais e clientes em Ao Vivo/Próxima Música/Pedidos/Biblioteca; implementar N6 contrato canônico + testes em shadow; depois N7 orquestrador. Não integrar promoção na projeção até calibração acústica PT-BR.
- Não alterar main, não fazer merge, preservar XAML/posições das variantes Principal e Equipe; espelhar código e testes nas duas branches. Antes de novo push, verificar workflows ativos por causa de cancel-in-progress.



## CI do Lote C6a — acompanhamento (feature/ai-sync-equipe-right)
- Commit funcional testado: `cdc94866c60a4996ee6710cc4b34dd798aed5cb7`.
- GitHub Actions run #2696, ID `47905240613`, foi criado e confirmado para o SHA exato acima.
- Job `cloud-worker-tests` iniciou; os passos concluídos até a última consulta foram: continuity_guard, setup .NET, Test offline media service (inclui os novos casos C6a), Help coverage, C# static checks, AI layout parity, asset integrity, WhisperX evaluator e Cloudflare Worker.
- Playwright Chromium estava em instalação; os testes de formulário e página remota ainda estavam pendentes. O job Windows build depende da conclusão do job cloud e ainda não iniciou. Nenhum artefato foi publicado nessa leitura.
- Não declarar CI terminal success nem pacote pronto até confirmar o run completo e os três artefatos.



## Lote C6a — regressão de fronteiras do WordCueTimelineValidator (07/12/2026)
- O histórico recuperado não contém definição inequívoca de escopo para um lote chamado C6/C6a; para não inventar uma decisão anterior, este commit registra um sublote novo e explícito de robustez do sincronismo.
- Implementação: `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj` agora compila diretamente `WordCueTimelineValidator.cs`; `Program.cs` ganhou cinco grupos de assertions para: aceitar exatamente 80 ms de sobreposição; rejeitar sobreposição superior a 80 ms; rejeitar duração zero; rejeitar início negativo; rejeitar limites de sobreposição NaN, infinito ou acima de 0,5 s.
- O código do validador de produção não foi alterado; a cobertura exercita a implementação existente sem alterar limiares nem layouts.
- Commits funcionais espelhados: Principal `b19d7d5ae2d5da6bdec2f0009b85a912440f3484`; Equipe `cdc94866c60a4996ee6710cc4b34dd798aed5cb7`.
- Os arquivos de teste/projeto foram idênticos nas duas branches antes da alteração e foram espelhados com o mesmo conteúdo.
- Verificação CI por SHA consultada imediatamente após o push: nenhum run associado aos dois commits ainda; não declarar teste compilado/aprovado. Ambiente desta sessão não possui dotnet instalado, portanto a execução local de `dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj -c Release` não foi possível.
- A pontuação musical permanece 92/100. Testes de fronteira não substituem B2 acústico com gravações reais nem aceite físico.
- Próxima ação: obter CI nos dois SHAs, verificar resultado do teste offline e build Windows. Se CI não iniciar, investigar o evento de push/Actions antes de novo commit; não empilhar commits.

## Estado dos lotes C6/C7
- Não foi localizada definição histórica verificável para C6/C7 nas memórias recuperadas ou nos documentos atuais; C6a acima é uma divisão técnica nova, não uma reconstrução de decisão do usuário.
- Continuar demais lotes documentados no roadmap: S (sync) e V (multimídia), com prioridade para fluxo B2 e robustez do motor musical.


## RETOMADA — auditoria de CI/IA (07/12/2026 16:43 BRT)

### Situação verificada
- Último HEAD documental anterior à auditoria: `8c6d1183002ba467b1ff9b7147e7436115f17333`. Novo commit documental da auditoria: `cb4a66572646edd4e095f7a267211fd3188d6e47` (MEMORIA_CONTINUA blob SHA `a9c21e496d02e27e776d8a1af210a00bce6285d1`). Nenhum código foi alterado neste registro.
- Último SHA de código/teste conhecido: `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`.
- Runs #2691/#2692 queued em SHAs anteriores e retornam zero jobs. Runs #2693/#2694 startup_failure na Equipe e zero jobs; nenhum artefato.
- Workflow Windows build ativo; concurrency cancel-in-progress=true. Evitar pushes concorrentes.
- Status público GitHub Actions consultado em 07/12/2026 estava operacional; causa específica dos startup_failure não determinada.
- docs/CONTINUITY_AND_QUALITY_PROTOCOL.md ausente (404) na branch.
- Motor musical 92/100; B2 acústico real e aceite físico Windows/Holyrics ainda não executados.
- Gerenciador AI upgrade e runtime visual/serviços de workflow não comprovados como implementados.

### Próximo passo obrigatório
1. Verificar detalhes de fila/runners no GitHub Actions para #2691/#2692 e histórico de startup_failure #2693/#2694.
2. Quando o gatilho puder ser executado sem alterar HEAD nem cancelar execução, rodar workflow_dispatch uma vez por branch e confirmar o SHA exato.
3. Só entregar quatro artefatos Windows (Principal/Equipe instalável + portable) quando existirem em runs aprovados correspondentes às variantes atuais.
4. Executar B2 no PC com três gravações autorizadas PT-BR, letras exatas, duas anotações independentes e adjudicação; depois validar Windows 10/11 e projeção Holyrics.

Não marcar TESTAR REAL verde enquanto qualquer gate estiver faltando.


## Estado operacional final desta sessão — validação pendente de runner (2026-12-07)
- Comando de retomada salvo em `docs/COMANDO_RETOMADA_IA_MULTIMODAL_E_SYNC.md` nas duas branches.
- Último código/teste Principal: `b711480172a0fcd4dbff121e9835500e42ce6e08`; Equipe: `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`. HEADs de branch atuais são posteriores por commits exclusivamente documentais: Principal `87c3d47303b50b126d9292f3bc24ca6b84fd9273`; Equipe `b03518fba64eec71f9f093419e24fb6362a13e3b`.
- Actions: Principal #2691/run `47899693284` continua queued no SHA antigo `f30298bdff63a1b25829f4005020550b86d2677d`. Equipe #2692/run `47899698240` continua queued no SHA antigo `5cbc214b170640bef1df32d800c3d9236a00d925`; Equipe #2693/run `47900524136` terminou `startup_failure` no SHA `b3a747aef1369b744748407dd73201c33f85e550`, sem jobs executados. Nenhum desses runs valida os SHAs de código/teste finais.
- Não repetir pushes nesta rodada para evitar agravar o enfileiramento. Próxima sessão deve primeiro inspecionar Actions/runner e validar o HEAD de código atual, sem mexer no conteúdo aprovado. A CI #2689 é SUCCESS apenas para o SHA anterior de testes lexicais, não para a correção de versão/métrica.
- Artefatos #2689 (Principal) e #2688 (Equipe) permanecem disponíveis para os respectivos SHAs anteriores; não tratá-los como build da correção final.


## HEAD final desta rodada e CI exata pendente (2026-12-07)
- Últimos commits de código/teste após correção de versão e métrica lexical: Principal `b711480172a0fcd4dbff121e9835500e42ce6e08`; Equipe `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`. O último commit adiciona teste de tokens recebidos fora de ordem, garantindo ordenação temporal antes do alinhamento.
- HEADs atuais confirmados: Principal `b711480172a0fcd4dbff121e9835500e42ce6e08`; Equipe `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`.
- A consulta de Actions não mostra run associado a esses SHAs. Runs #2691 (47899693284) e #2692 (47899698240) continuam queued e referem-se a SHAs anteriores `f30298bdff63a1b25829f4005020550b86d2677d` e `5cbc214b170640bef1df32d800c3d9236a00d925`; não podem validar o HEAD final. #2690 também queued em SHA anterior. Não declarar correção de versão/métrica validada por CI até uma execução terminal no SHA atual de cada branch.
- Última CI terminal comprovada: Principal #2689/run `47899565049` SUCCESS no SHA `db6bddf757d6adb8578e1e80309e05433a027943`, artefatos Principal IDs `16094843870`, `16095677398`, `16096546692`; Equipe #2688/run `47894211728` SUCCESS no SHA anterior `5cc30b5a8c0cdfb0ff429ff9fe457234db9396e5`, artefatos IDs `16094440452`, `16091864874`, `16093411703`.
- O build #2689 valida os testes lexicais anteriores, mas não inclui a correção de versão/métrica final. Não usar esses artefatos como release da correção nova.
- Progresso oficial permanece 92/100; nenhuma evidência acústica real ou aceite físico foi adicionada.


## Correção do perfil IA e situação da validação final (2026-12-07)
- Correção aplicada nas duas branches: o identificador do motor foi alinhado ao pacote fixado Whisper.NET 1.8.1 (antes havia string 1.9.1 incorreta); quando WhisperX é aceito, a métrica textual persistida agora vem da própria cobertura lexical do resultado final WhisperX, não da média do rascunho ASR anterior; a descrição distingue cobertura de palavras de similaridade lexical. Nenhuma dessas métricas é confiança acústica calibrada. NeedsReview permanece obrigatório.
- Adicionado guard em `tests/csharp_lint.py` para versão, proveniência da métrica e texto de relatório.
- Commits da correção funcional: Principal `21b167f7ed8a1f70fe9d49cbe2c8bffc1523df10`; Equipe `d12e53b0ed29d957993777d98a3ccad1c213e3be`. Clarificação e teste estático final: Principal `f77832898aafbc29bae596fa8a791bd38d929500` e `f172075eeea125c64cc50104330e5d9a313a19e9`; Equipe `b3a747aef1369b744748407dd73201c33f85e550` e `7f185c2bdcc8e07d585e4cc160a27a4aeaa4e44b`.
- Cuidado de CI: #2691 Principal (run `47899693284`) está queued no SHA anterior `f30298bdff63a1b25829f4005020550b86d2677d`; #2692 Equipe (run `47899698240`) queued no SHA anterior `5cbc214b170640bef1df32d800c3d9236a00d925`. Os HEADs atuais são Principal `f172075eeea125c64cc50104330e5d9a313a19e9` e Equipe `7f185c2bdcc8e07d585e4cc160a27a4aeaa4e44b`; não há ainda run visível associado a esses HEADs. Não declarar esta correção validada por CI até haver runs terminais exatamente nesses SHAs.
- Principal #2689 / run `47899565049` completou SUCCESS no SHA anterior de testes lexicais `db6bddf757d6adb8578e1e80309e05433a027943`, com três artefatos IDs `16094843870`, `16095677398`, `16096546692`; não são os pacotes da correção de versão/métrica.
- Engine continua 92/100; B2 e aceite físico ainda pendentes. Não atribuir pontos por correção de metadados nem por testes sintéticos.


## CI de regressão lexical PT-BR — Principal #2689 (2026-12-07)
- Run `47899565049`, HEAD testado `db6bddf757d6adb8578e1e80309e05433a027943`: `completed/success`; jobs cloud-worker-tests e build SUCCESS.
- A suíte de mídia offline, Ajuda/F1, C# static checks, paridade IA, assets, avaliador WhisperX, Worker, formulário público, página remota móvel, Restore, build nativo, WPF, timeline e empacotamento concluíram sem falhas.
- Artefatos novos e não expirados: Windows x64 ID `16094843870` (87.941.626 bytes); Portable ID `16095677398` (87.942.860 bytes); Installer ID `16096546692` (62.503.461 bytes).
- Estes pacotes incorporam a bateria nova de testes lexicais do WordCueAligner. A Equipe #2690 está queued para validar o mesmo conjunto. Nenhum ponto de precisão acústica foi concedido; engine 92/100.


## Auditoria de consistência do motor — achado para correção após CI #2689/#2690 (2026-12-07)
- Em `MainWindow.AiSyncProfiles.cs`, a versão persistida como engine para o caminho ASR declara `whisper.net-1.9.1-token-timestamps`, mas o `.csproj` das duas variantes fixa Whisper.NET 1.8.1. Corrigir o identificador para 1.8.1 para que cache/diagnóstico não atribua versão falsa.
- Quando `forcedAlignmentUsed` é true, o perfil substitui os tempos pelos cues WhisperX, mas `SyncProfile.Confidence` continua escolhendo a média de similaridade dos alinhamentos manuais anteriores quando `_manualDraftWordAlignmentCount > 0`. O perfil pode, portanto, salvar métrica textual que não corresponde ao conjunto final de cues. Corrigir para usar `forcedAlignmentResult.LexicalCoverage` quando o WhisperX foi realmente aceito; manter o valor explicitamente descrito como cobertura/similaridade lexical, nunca confiança acústica.
- Melhorar `ReferenceDescription` para distinguir cobertura de quantidade de palavras (`Words.Count / ExpectedWordCount`) de similaridade lexical retornada pelo worker. Não alterar limiares nem promover NeedsReview.
- Adicionar guard estático em `tests/csharp_lint.py` para impedir divergência entre versão do pacote e engine version, e garantir que o caminho forced-alignment use sua própria cobertura lexical.
- Não enviar esta correção enquanto #2689 Principal e #2690 Equipe estiverem em execução, para não cancelar CI. Os dois runs cobrem a bateria nova de testes lexicais adicionada nas branches.


## Lote de regressão lexical PT-BR — testes adicionados (2026-12-07)
- O harness `tests/Lyravoxen.OfflineTests` agora compila diretamente `WordCue.cs` e `WordCueAligner.cs` e cobre: normalização de acentos mantendo texto da letra, preservação de timestamps, omissões sem timestamps inventados, fuzzy match somente para palavra longa e acima do limiar, palavras curtas sem fuzzy, timestamps inválidos ignorados, pontuação e referência vazia.
- Commit-base multi-arquivo: Principal `f30298bdff63a1b25829f4005020550b86d2677d`; Equipe `2b1874763a3c9b0e51b6ac3564d07dbd51c03d92`. Complemento que dispara CI: Principal `db6bddf757d6adb8578e1e80309e05433a027943`; Equipe `5cbc214b170640bef1df32d800c3d9236a00d925`.
- Principal run #2689 / 47899565049 iniciou e passou os testes estáticos, paridade, integridade de assets e avaliador WhisperX; Playwright ainda em andamento na última consulta. Equipe ainda sem run visível para o HEAD novo, deve ser disparada/confirmada antes de aceitar paridade.
- Esses são testes lexicais/sintéticos do alinhador; não medem precisão acústica. Engine continua 92/100 e B2 ainda precisa de gravações reais e duas anotações humanas independentes.


## 2026-12-07 — Backlog de excelência IA e sincronismo ampliado
- Nova solicitação do usuário: avaliar as tecnologias adicionais e engenharia reversa legal de soluções abertas; ampliar melhorias do Assistente IA e priorizar sincronismo de letras; buscar qualidade máxima/10 de 10 por dimensão; preservar todas as ideias e progresso no GitHub e gerar comando de retomada ao fim.
- Criado `docs/AI_MULTIMODAL_AND_SYNC_QUALITY_ROADMAP.md` (commit do documento: Principal `e72a5bc9f69b8b4b5879f147c1f274858fdc90ff`; Equipe `7576f883b1b07b8bbe4214a45adaa7c86eaf931d`). Contém inventário open-source e licenças, arquitetura multimídia, roteiro de sincronismo, métricas B2, critérios de segurança, scorecard 10 dimensões, lotes e limites legais de engenharia reversa.
- Tecnologias analisadas: WhisperX BSD-2, stable-ts MIT, Montreal Forced Aligner MIT, whisper-timestamped AGPL-3 (não integrar sem revisão), whisper.cpp MIT, Demucs MIT, librosa ISC, Basic Pitch Apache-2.0, FFmpeg com licença dependente do build; ComfyUI GPL-3.0, templates MIT, Wan2.2 Apache-2.0, LTX-2 código Apache-2.0 com pesos sujeitos a termos próprios, FLUX com licença por checkpoint.
- Nenhuma nota 10/10 atribuída ainda; a escala exige métricas e evidências. A engine musical permanece 92/100 até evidência acústica humana e aceite físico.
- Estado: pesquisa/planejamento registrado; integração de tecnologias adicionais ainda não executada. Próximo passo é auditoria comparativa dos pontos de integração do motor existente e execução dos lotes com testes.
## Pré-registro técnico — Assistente IA multimídia v1 (2026-12-07)

**Pedido do usuário confirmado:** transformar a aba Assistente IA de pesquisa apenas em um espaço de pesquisa + geração de imagens + geração de vídeos, com alta qualidade possível; disponibilizar opção JSON em Portable/EXE sem exigir que o usuário abra/edite JSON; não depender de PowerShell ou configuração manual.

**Decisão técnica de arquitetura (proposta do agente, ainda sem declarar integrada):**
- Manter Biblioteca offline, Pesquisa online/WebView2 e preparação Whisper/WhisperX musical intactas.
- Adicionar áreas internas Imagem e Vídeo ao painel Assistente IA já existente, sem mexer em `MainWindow.xaml`, no layout superior ou na geometria independente Principal/Equipe.
- Manter interface de backend visual abstrata para permitir motores locais e eventuais provedores online opcionais.
- Começar com runtime ComfyUI portátil oficial, instalado/download pelo próprio aplicativo a partir dos links de releases oficiais documentados em `Comfy-Org/ComfyUI/docs/installation.md` (não incluí-lo no instalador/portable-base). Não fixar versão, tamanho ou SHA-256 até consultar a release/asset efetivamente resolvida; a API de releases do suposto repositório `ComfyUI_windows_portable` não foi confirmada. Selecionar NVIDIA/AMD/Intel e legacy cu126 conforme hardware. A distribuição do Core é GPL-3.0 e exige análise de conformidade antes de qualquer redistribuição/combinação.
- Template oficial de workflows ComfyUI é MIT; incluir JSON pequeno de presets com licença/atribuição MIT, mantendo versão/hash de origem. Importar/exportar por botões simples. JSON de fluxo não é vídeo/imagem; é configuração editável do processo. Não executar JSON arbitrário sem validação/allowlist.
- Imagem local candidata: FLUX.2 Klein 4B (4B parâmetros, Apache-2.0, texto-para-imagem e edição de imagem/referências; ~13 GB VRAM indicado pelo fornecedor). Não baixar/embutir sem confirmação de licença/compatibilidade e avaliação de armazenamento.
- Vídeo local inicial candidato: Wan2.2 TI2V-5B (Apache-2.0, texto/imagem para vídeo, 720p/24fps, arquivo principal 10GB na fonte de template; VRAM alta e perfil de execução a medir). Wan 3.0 e LTX-2.5 encontrados nos templates atuais como API nodes de serviços hospedados, não são candidatos a geração local gratuita. LTX-2.5 também tem licença de pesos separada.
- Detectar GPU/vendor/VRAM, RAM e disco; não prometer local generation em hardware incompatível. Perfis (NVIDIA/AMD/Intel/CPU) só serão anunciados se o runtime/modelo real suportar. Sem GPU, oferecer aviso e rota online só opcional, com credenciais/termos/custos explícitos.
- Runtime, modelos e dados visuais devem estar numa pasta VisualAI isolada, nunca no ambiente Whisper/WhisperX. O aplicativo gerenciará instalação, hash, extração segura, início/parada do servidor localhost, health-check, progresso/cancelamento/reparo, sem exigir PowerShell do usuário.
- Não integrar Comfy Desktop AGPL como produto embutido sem licença comercial ou publicação de código exigida. Preferir runtime oficial portátil baixado diretamente pelo usuário via app, com avisos/licenças; exigir revisão jurídica antes do produto público.
- Engenharia reversa fica limitada a código aberto, documentação, APIs e formatos publicados. Proibido contornar DRM, autenticação, licença, API privada ou proteção de acesso.

**Arquivos planejados para a primeira entrega de código (apenas após este pré-registro):**
- `src/Lyravoxen.Desktop/Services/VisualAiRuntimeService.cs` — detecção/paths/manifesto/instalação/start/stop/health check.
- `src/Lyravoxen.Desktop/Services/VisualAiWorkflowService.cs` — catálogo/presets/validação JSON/import/export e submissão API allowlisted.
- `src/Lyravoxen.Desktop/MainWindow.AiQuickPanel.cs` — somente acrescentar duas subáreas WPF internas em Imagem e Vídeo, sem alterar a Pesquisa/Biblioteca nem dimensões globais.
- `src/Lyravoxen.Desktop/MainWindow.Help.cs` — Ajuda/F1 da aba IA, import/export, hardware, modelos e licenças.
- `src/Lyravoxen.Desktop/Lyravoxen.Desktop.csproj` — conteúdo dos presets JSON e referências necessárias (apenas dependências com licença compatível e verificada).
- `assets/visual-ai/workflows/*.json` e `assets/visual-ai/manifest.json` — presets pequenos versionados e atribuição/licenças.
- `tests/visual_ai_contract_tests.py`, atualização de `tests/csharp_lint.py`, `tests/asset_integrity.py`, `tests/help_coverage.py`.
- Espelhar lógica e testes nas duas branches oficiais. Não editar `MainWindow.xaml`, `RemoteControlServer.cs`, Worker, pedidos, biblioteca musical, ou layout geometry neste lote sem dependência provada.

**Critérios de aceite v1:** runtime detectável/gerenciável sem comandos externos; API apenas loopback; instalação com hash; cancelamento/reparo; JSON válido e inválido tratado com segurança; fila e progress real; saída salva em diretório do usuário; Help/F1 cobre cada controle; os quatro pacotes/duas branches passam CI.

**Progresso:** a métrica oficial do motor musical continua 92/100. IA multimídia recebe métrica separada após primeiro código funcional. D1 CI #2687/#2688 e os artefatos (seis IDs) constam no estado consolidado. Sem merge ou edição de main.

---

# LYRAVOXEN — ESTADO ATUAL CONSOLIDADO (07/12/2026)

> Leia primeiro `AGENTS.md`. Este bloco é o resumo vigente; o histórico abaixo é cronológico e pode conter estados antigos devidamente datados.

## Estado vigente
- Escopo: Windows AI Music Sync nas branches oficiais `feature/ai-sync-original-left` (Principal) e `feature/ai-sync-equipe-right` (Equipe).
- D1: concluído por CI terminal. Principal #2687/run `47894204040` SUCCESS, build SHA `4ac141fd2ce93f9804d50b142cd4df35df6fb41d`. Equipe #2688/run `47894211728` SUCCESS, build SHA `5cc30b5a8c0cdfb0ff429ff9fe457234db9396e5`. Cada execução publicou build Windows, Portable ZIP e Installer EXE; seis IDs/tamanhos constam abaixo.
- Correção D1: `System.Windows.Controls.ComboBox` explícito no seletor WPF; regressão protegida pelo `tests/csharp_lint.py`.
- Motor musical: 92/100. CI não acrescenta ponto de precisão. Pendente B2 (três gravações autorizadas pt-BR, letras exatas, duas anotações independentes, adjudicação, duas execuções cada, cobertura/omissões/extras, mediana/P95/drift/CPU/RAM/tempo) e aceite físico Windows/Holyrics/projeção (2 p.p.).
- Assistente IA atual: Biblioteca offline + Pesquisa online WebView2. Não é chatbot geral nem gerador de mídia. Foi solicitado ampliar com geração de imagem e vídeo, pesquisa e workflows JSON simplificados.
- Pesquisa multimídia: ComfyUI possui API HTTP/WebSocket e workflow JSON documentados, licença GPL-3.0; FLUX.1 Schnell modelo Apache-2.0; Wan2.2 TI2V-5B Apache-2.0 (24GB VRAM documentados para 720p); LTX-2.5 pesos sob Community License. Runtime/pesos não são empacotados no instalador base até revisão de licenças e experiência de provisionamento.
- Não expor JSON bruto como requisito: botões simples Importar/Exportar fluxo; fornecer presets; validar schema/versão/nós antes de executar.
- Usuário não executará PowerShell. Runtime visual deve ser instalado/gerenciado pelo aplicativo, com progresso/cancelar/reparar e nenhuma falsa indicação de capacidade em hardware incompatível.
- Preservar layouts aprovados e separar totalmente IA visual do pipeline Whisper/WhisperX.
- Nenhuma engenharia reversa de APIs privadas, bypass DRM/auth/licenças; usar APIs públicas e projetos open source autorizados.
- Não alterar `main`, não mesclar, não fechar PR. Sem Android/DeX/PhoneBox/ArteMica/quizzes.

## Próxima etapa vigente
1. Planejar runtime adapter local com interface verificável e workflow import/export JSON.
2. Integrar apenas depois de revisão de licença/empacotamento; modelos baixados sob demanda fora do instalador/portable base.
3. Acrescentar aba interna Imagem e Vídeo ao Assistente IA existente, mantendo Pesquisa online e Biblioteca offline; atualizar F1 Help.
4. Espelhar serviço, UI e testes nas duas branches, mantendo XAMLs/layouts separados e intactos.
5. Validar tests, Help coverage, asset integrity, CI Windows, Installer + Portable em ambas.
6. Continuar B2/C/E musical sem alterar 92/100 até evidência comprovada.

---



## Próxima etapa — IA visual/multimídia
- Nova solicitação: ampliar Assistente IA para pesquisa, geração de imagem e geração de vídeo, com JSON fácil de importar/exportar e preparação automática no app, sem PowerShell.
- Ainda não foi implementada geração visual. Manter WebView2 e pesquisa musical/geral; não alterar Whisper/WhisperX nem layouts.
- Pré-registro em MEMORIA_CONTINUA e docs/AI_LYRICS_SYNC_ENGINE_PROGRESS. Estudar backend local e licenças antes de empacotar, especialmente ComfyUI GPL-3.0 e pesos LTX-2.5 sob licença própria. Detectar hardware e baixar modelos sob demanda.


## 2026-12-07 — Registro final dos artefatos D1 e pendências de aceite
- D1 validado por CI nas duas branches, runs #2687/#2688 completed/success, com seis artifacts não expirados. IDs, tamanhos e SHA dos builds documentados no início deste arquivo.
- Pacotes podem ser usados para teste físico orientado, mas CI não é aceite físico. Permanecem pendentes os 6 pontos acústicos e 2 pontos físicos.
- Próxima etapa no app multimídia: mapear instalação gerenciada e integração legalmente compatível. Não empacotar ComfyUI/weights no installer atual sem revisão da licença e do efeito no tamanho; manter modelos grandes sob download opcional no próprio app e workflows JSON prontos.


## 2026-12-07 — D1 CI final concluída nas duas variantes
- #2688 / run `47894211728`: `completed / success`; `cloud-worker-tests` SUCCESS e `build` SUCCESS. HEAD: `5cc30b5a8c0cdfb0ff429ff9fe457234db9396e5`.
- Todos os passos concluídos, incluindo Restore, build nativo, WPF Build, asset_integrity, teste cue timeline, Portable ZIP e geração/upload Inno Setup.
- Artefatos não expirados:
  - `Lyravoxen-Equipe-Windows-x64` — ID `16094440452` — 87.969.135 bytes
  - `Lyravoxen-Equipe-Windows-x64-portable` — ID `16091864874` — 87.969.480 bytes
  - `Lyravoxen-Equipe-Installer-Windows-x64` — ID `16093411703` — 62.517.904 bytes
- Esta validação conclui o D1 por CI para as duas variantes e libera os pacotes para a próxima fase de teste físico, mas não prova precisão acústica real nem aceite Windows/Holyrics.
- Progresso ponderado do motor musical permanece **92/100**. Os 6 pontos acústicos e 2 pontos físicos continuam pendentes.

## 2026-12-07 — Execução CI D1 #2687/#2688
- Principal #2687 / run `47894204040` / SHA `4ac141fd2ce93f9804d50b142cd4df35df6fb41d`: cloud-worker-tests SUCCESS. Build job `146893203862` iniciado; estava em Restore (in_progress) na última consulta. Nenhum artefato publicado nessa leitura.
- Equipe #2688 / run `47894211728` / SHA `5cc30b5a8c0cdfb0ff429ff9fe457234db9396e5`: cloud-worker-tests SUCCESS; job Windows `146893338905` queued. Nenhum artefato publicado nessa leitura.
- Não declarar build aprovado nem entregar instalador/portable antes do estado terminal e IDs verdadeiros. Progresso 92/100.


## Atualização CI #2687/#2688 (2026-12-07)
- Runs nas duas variantes passaram até o estágio de Playwright/controle remoto móvel; C# lint e AI parity passaram. O job cloud ainda não estava terminal na última consulta, então aguardar antes de classificar o build.
- Próxima ação: consultar jobs, build e IDs dos quatro pacotes ao concluir. Não distribuir artifacts intermediários; manter 92/100.


## Continuação — estado atual do CI #2685/#2686 (2026-12-07)
- A verificação de WPF ComboBox foi movida para antes do encerramento de `tests/csharp_lint.py`; usa `ROOT_DIR` existente e não depende de novo import. Commits atuais: Principal `e241aee180746c1696f760a0336a1958a195fc7d`; Equipe `8d27ab4f4c2c3e50b16ea241593f758c68cdaebf`.
- Runs #2685/#2686 são a primeira validação dessa versão final do teste; confirmar cloud-worker-tests, Build, timeline, Portable, Windows x64 e Installer, com IDs reais dos artefatos.
- Run #2678 foi cancelado por push concorrente após Build/asset verification terem sucesso; não tratar como terminal SUCCESS.
- Não avançar para artefatos de teste físico antes de ambas variantes terminarem SUCCESS e publicarem instalador/portable.
- Progresso do motor musical continua 92/100.


## 2026-12-07 — Estado retomado: correção de CI e expansão do Assistente IA

- Correção aplicada na Equipe: `fc8ff456920ac6db5997c801b6d545c83152b2ea`; Principal: `e6a32cf2803fbf2e45d0fbcdb96d7dc0cf5fdcba`. Os builds novos precisam ser consultados no estado terminal; não declarar sucesso antes disso.
- Causa: CS0104 em ComboBox no seletor do escopo de pesquisa; qualificado como controle WPF. Nenhuma alteração visual ou nos XAMLs.
- Próxima ação: executar/consultar CI e confirmar artefatos; depois auditar contratos da aba IA e desenhar integração de geração multimídia, com JSON opcional, sem comandos PowerShell para o usuário.
- Progresso 92/100 mantido.
### A1 — regra adicional de segurança

- Resultados LRCLIB `Synced` não têm `SourceVideoId`, mas o caminho atual os autoaplica com base em título/intérprete. O lote A1 vai torná-los candidatos NeedsReview até que a origem declare o mesmo VideoId de destino; a ação manual continuará disponível sem sobrescrever a ficha de origem.

## PRÓXIMO LOTE — A1 NeedsReview por identidade exata (2026-12-07)

- Auditoria: origem `SourceVideoId` já é mantida pela prévia; o carregamento do Ao Vivo não aplica cues de outra gravação, mas a mensagem NeedsReview não é exibida. Próxima Música/controle remoto e JSON de Pedidos ainda podem rotular uma prévia equivalente como sincronizada/autoSync mesmo com origem diferente.
- Lote A1 planejado: helper para diferenciar timeline exata de candidata estrangeira; status NeedsReview visível; impedir `autoSync` quando source VideoId divergir; manter candidatos sem copiar tempos; preservar a ficha original e perfis Validated; teste automatizado de identidade.
- Alterações ainda não iniciadas. Esperar conclusão do CI Principal #2612 antes de iniciar novo push.
- Progresso ponderado oficial: 92/100, sem alteração.

---

## RESULTADO VALIDADO — Equipe CI #2611 (2026-12-07)

- Branch: `feature/ai-sync-equipe-right`; HEAD de código validado `addf6dffff7c31392d07aa46ec70d15bfb0c5be6`.
- Run `47871157403`: cloud-worker-tests SUCCESS; build SUCCESS.
- Build Windows x64 / dotnet publish, asset integrity, teste CueTimeline, portable ZIP e instalador: SUCCESS; artifacts presentes no run.
- IDs: installer `16081164592`; Windows build `16081054796`; portable `16080679983`.
- Este resultado é validação de CI e geração de artefatos; ainda não houve teste físico Windows/Holyrics/projeção. Não é liberação final.
- Principal: CI #2612 / run `47871921676` em andamento após estabilização do teste remoto; build ainda depende de cloud-worker-tests.
- Próxima ação: concluir CI Principal e, em seguida, iniciar lote A1 NeedsReview sem alterar layout antigo.
- Progresso ponderado oficial: 92/100, inalterado.

---

## EM ANDAMENTO — correção mínima dos CIs Windows #2604/#2607 (2026-12-07)

- Branches protegidas: Principal `feature/ai-sync-original-left`; Equipe `feature/ai-sync-equipe-right`.
- HEADs documentais de partida: Principal `5e4292f9ac420720c5c171e5cc6b4faa99437255`; Equipe `8016765ac0ff4c3df5e56239241a1500476bbc9f`. Os commits de código imediatamente anteriores registrados nos históricos são Principal `292526fe89747c0f35dcddcb2de677842f10b4b4` e Equipe `28d63a83937b98aadc30fb7541e604f1947147a0`.
- CI #2604 / run `47869145023`: cloud-worker-tests success; build failure. CI #2607 / run `47869768944`: cloud-worker-tests success; build failure.
- Falhas idênticas comprovadas: CS0103 `Keyboard` sem namespace em `MainWindow.Requests.cs`; CS1061 `LibraryVideo.SyncReviewMessage` ausente em `MainWindow.xaml.cs`.
- Correção planejada, sem alteração de layout: qualificar `System.Windows.Input.Keyboard`; declarar `SyncReviewMessage` como propriedade transitória com JsonIgnore em `Models/LibraryFolder.cs` para preservar dados serializados e permitir o fluxo NeedsReview já iniciado.
- Não alterar outros avisos nem ampliar escopo sem falha demonstrada. Não tocar main, não fazer merge, não alterar layouts/XAML, não misturar Android/APK/DeX/ArteMica/quizzes.
- Etapa atual: pré-registro documental. Próxima ação: implementar as duas correções mínimas nas duas branches e executar a validação completa.
- Progresso ponderado oficial: 92/100, inalterado. Sem teste físico Windows/Holyrics e sem evidência acústica real; não liberar instaladores como conclusão.

---

> Antes de continuar, leia `AGENTS.md` e siga o protocolo obrigatório. Consulte também `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`.

# RETOMADA ATUAL — política permanente Windows Principal + Equipe (06/12/2026)

## Regra permanente aprovada — versões Windows Principal + Equipe (06/12/2026)

- Pedido explícito do usuário: toda alteração futura no Lyravoxen Windows deve manter a versão Principal/Original (navegação à esquerda) e a versão Equipe (navegação à direita), sem alterar a geometria aprovada de cada layout.
- A mudança funcional deve ser portada para as duas variantes; não entregar apenas uma, salvo impedimento documentado ou autorização do usuário.
- Entrega padrão obrigatória: quatro artefatos por ciclo — Principal instalável + Principal portable + Equipe instalável + Equipe portable.
- Preservar dimensões, alturas/larguras, margens, espaçamentos, proporções, alinhamentos, ordem e posição dos controles. Não trocar XAMLs entre variantes; integrar funcionalidades seletivamente.
- “Principal” é a versão original do produto, não a branch Git `main`. Não alterar `main`, não fazer merge automático e não misturar Android/ArteMica/quizzes.
- Branches oficiais de trabalho desta etapa: `feature/ai-sync-original-left` e `feature/ai-sync-equipe-right`.
- Política completa: `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`.
- Artefatos-alvo:
  - `Lyravoxen-Principal-Installer-Windows-x64`
  - `Lyravoxen-Principal-Windows-x64-portable`
  - `Lyravoxen-Equipe-Installer-Windows-x64`
  - `Lyravoxen-Equipe-Windows-x64-portable`
- Antes de declarar entrega completa, confirmar CI verde para os SHAs corretos, os quatro artefatos reais, revisão de diff dos layouts e documentação atualizada. Não inventar resultados.

**Estado desta etapa:** política documental registrada nesta branch. Nenhum código, XAML, workflow de build ou layout foi alterado nesta etapa. Nenhum dos quatro novos pacotes foi compilado por esta alteração documental.

**Próxima ação:** em toda mudança Windows, ler a política, implementar a mesma funcionalidade nas duas variantes, preservar os dois layouts e produzir/verificar os quatro artefatos. Antes de anunciar os quatro pacotes como disponíveis, configurar/confirmar os workflows e executar CI em ambas as branches.

---

> Antes de continuar, leia `AGENTS.md` e siga o protocolo de continuidade obrigatório deste repositório.

## 02/12/2026 — Confirmação de download offline no controle remoto

- **Pedido:** após o usuário escolher 5/7/14/30 dias no celular, o controle deve mostrar a mesma confirmação que o computador apresenta quando a cópia está pronta, incluindo a data de validade. Não mexer no que já funciona.
- **Diagnóstico:** o celular recebia somente a resposta imediata “Download iniciado”; a página não apresentava o resultado final retornado pela rotina de importação. O estado do pedido já era atualizado no PC e consultado pelo controle a cada 3 segundos.
- **Implementação mínima:** o PC mantém o resultado da rotina remota por ID do pedido; o JSON de Ao Vivo/Pedidos agora informa se há download em andamento, cópia local existente e válida, validade formatada em dd/MM/yyyy ou falha/expiração. O controle mostra essa informação no cartão do pedido e altera o botão para “⏳ Baixando” enquanto aguarda ou “✓ Offline” após confirmação.
- **Confirmação verdadeira:** “✓ CÓPIA OFFLINE PRONTA · válida até DD/MM/AAAA” só é publicado quando o arquivo local existe e a validade ainda está ativa; a rotina ImportOfflineForRequestAsync continua sendo a única rotina de download e salvamento. A gravação na Biblioteca continua sendo confirmada por SaveLibrary antes da mensagem de sucesso.
- **Preservação:** não alterados endpoint/comando reqdownload, seleção de dias, autorização/fallback, motor de download, botão desktop, modelo de biblioteca, player/áudio, sincronização, Bíblia, fila, nem layout geral. Ajuda atualizada. A mesma alteração foi aplicada às branches Principal e Equipe.
- **Arquivos alterados:** MainWindow.Remote.cs; MainWindow.NextLyrics.cs; Services/RemoteControlServer.cs; MainWindow.Help.cs; tests/js/phone.test.mjs.
- **Testes acrescentados:** verificam que o controle mostra a mensagem final de validade recebida do PC, que o botão fica concluído/desabilitado e que o estado de download é exibido enquanto pendente.
- **CI:** execução da Principal e da Equipe iniciada; aguardar resultado do job cloud-worker-tests e build Windows. Não distribuir instalador/ZIP antes de CI verde.
- **Teste real pendente:** concluir download de um pedido no PC com celular conectado e confirmar que o cartão atualiza sozinho para “CÓPIA OFFLINE PRONTA · válida até …”; conferir falha/cancelamento sem mensagem de sucesso.


## Objetivo ativo — Lyravoxen Equipe (02/12/2026)

- Branch: `feature/equipe-layout-right-sidebar`; base funcional: branch `feature/lyrics-structure-fast-sync`.
- Versão Principal preservada na branch original. Não houve alteração nela.
- Implementação Equipe: barra lateral de 150 px e área principal foram espelhadas no XAML; logo e seis botões permanecem no mesmo painel e com os mesmos tamanhos, ordem, margens e conteúdo. Alterada somente a posição horizontal e a borda divisória.
- Executável/instalador/artefatos identificados como Equipe para coexistir com a Principal: assembly `LyravoxenEquipe.exe`, diretório e AppId próprios, nomes de artefatos próprios.
- Commits: pré-registro `a3922ef`, `c9f1cd2`, `cf66cd1`; layout `283d075`; identidade de build `54b36fa`; instalador `903fc67`, correção do instalador `44fdc0d`; workflow `812fb5c`, correção de caminho `e3b8466`.
- CI desta branch: ainda não confirmada no momento deste registro. Build e testes pendentes; não distribuir até CI verde.
- Próxima ação: acompanhar/acionar CI completa, conferir os três artefatos e revisar diff final. Teste visual no PC da equipe ainda pendente.


# RETOMADA PRIORITÁRIA — IMPLEMENTAÇÃO DO LAYOUT DO CONTROLE REMOTO (02/12/2026)

## Objetivo ativo
Implementar no controle remoto móvel o layout aprovado pelo usuário, reorganizando somente apresentação e navegação e preservando comandos, serviços, contratos JSON/API e comportamentos funcionais.

**Status:** baseline anterior validado (CI #46893913120 e #46895122852); nova etapa de seletores Bíblia no celular e grade 3-colunas no Estúdio desktop pré-registrada em 02/12/2026; implementação e CI desta etapa pendentes.

- Repositório: `jabesguitar/Lyravoxen`.
- Branch: `feature/lyrics-structure-fast-sync`.
- HEAD-base: `473771edefcc7f3c2fca80e051fae929147b0d28` (commit documental; CI #1462 falhou antes da compilação).
- Backup pré-implementação: `backup/pre-remote-layout-implementation-2026-12-02-473771e`.
- Histórico: `docs/HISTORICO_CONTROLE_REMOTO_LAYOUT_2026-12-01.md`.

## Auditoria da compilação #1462
- Execução: https://github.com/jabesguitar/Lyravoxen/actions/runs/46799814584.
- Commit `473771e`: `docs(remote): record final compact Bible and expanded Live mockup`.
- `cloud-worker-tests` falhou em `Check project continuity protocol`: `RETOMADA_ATUAL.md: missing required continuity marker: Objetivo ativo`.
- As etapas seguintes foram ignoradas e o job `build` ficou `skipped`. Não houve compilação Windows nessa execução.
- O commit alterou somente `docs/HISTORICO_CONTROLE_REMOTO_LAYOUT_2026-12-01.md`; nenhum código de interface foi alterado.

## Estado real no HEAD-base
- Cabeçalho ainda mostra `CONTROLE REMOTO`.
- Navegação ainda usa 3 colunas; Ajuda quebra para outra linha.
- QR continua global, fora de `p-bible`.
- Bíblia ainda não tem cartão móvel de prévia.
- Ao Vivo e Letras ainda acumulam funções em páginas verticais longas.
- Cartões móveis ainda exibem seção, tempo e status junto da letra.
- Ajuda móvel ainda não explica subabas, pois elas não existem no código atual.

## Especificação aprovada
1. Cabeçalho compacto: somente Lyravoxen; manter REDE LOCAL e alternância claro/escuro.
2. Bíblia, Ao Vivo, Letras e Ajuda numa única linha.
3. QR de pedidos somente em Bíblia.
4. Bíblia um pouco mais compacta; versículo anterior/próximo na primeira linha e capítulo anterior/próximo na segunda; incluir prévia da referência/texto/fonte, distinguindo prévia local e saída Holyrics.
5. Ao Vivo com área “No telão agora” maior; manter frase, limpar, voltar ao automático, seek, volume, pausa/continuar e encerrar em controles compactos. Funções secundárias nas subabas Próxima, Pedidos, Fila, Biblioteca e Mais.
6. Letras com subabas Preparar, Blocos e Sincronizar. Preparar mantém pesquisa LRCLIB, fontes externas, colagem e gerar blocos. Blocos mostra grade 2×2/paginação de quatro itens, cartões somente com número e texto. Sincronizar reúne modos, marcação, salvar/descartar, repetir e mover.
7. Ajuda mantém o conteúdo e indica as novas localizações.
8. Não remover botões sem prova de inutilidade.

## Preservações obrigatórias
Não alterar a semântica dos comandos remotos, player, áudio, volume, seek, projeção, sincronização, Pedidos, fila, biblioteca, PIN, QR endpoint, integração Holyrics ou contratos JSON/API. Ocultar seção/tempo/status apenas na apresentação dos cartões, preservando cues e metadados internos. Não mesclar em `main`.

## Arquivos no escopo
- `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs` — HTML/CSS/JS móvel.
- Partial C# responsável por `BuildLiveJson` — acrescentar somente os campos atuais da prévia bíblica, se identificada a declaração; reaproveitar os TextBlocks WPF existentes e não criar novo comando de projeção.
- `tests/js/phone.test.mjs` — regressões de layout, subabas, cartões e comandos.
- Ajuda móvel em `p-help` no HTML servido.
- Este arquivo, `MEMORIA_CONTINUA.md` e histórico temático.

## Validação exigida
- Corrigir o marcador que interrompeu #1462.
- Playwright/mobile: abas em uma linha; QR somente Bíblia; subabas alternam; comandos seguem iguais.
- Prévia bíblica identifica referência, texto local, fonte e estado sem alegar equivalência com Holyrics.
- Cartões mostram número/texto; paginação preserva índice global de `lyricsproject`.
- Sincronização salva segue bloqueando edição e permitindo projeção.
- Help coverage, testes mobile/Worker, checks C#, build WPF/Windows e Portable/Windows/instalador.
- Inspecionar logs e diff; não declarar sucesso sem CI verde.
- Teste manual no telefone segue pendente após CI.

## Próxima ação
Implementar a organização visual com alterações mínimas, executar testes, corrigir somente falhas comprovadas e registrar resultados reais neste arquivo, na memória e no histórico.

## Atualização de implementação — 02/12/2026 (etapa visual 1)
- Commit da página móvel: `6fa45bcaf32205aeef3a38d6014515a2c3d59ebd`, arquivo `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`.
- Commit da prévia bíblica no JSON já existente: `0f3a05af7a5a0ac1e0c763520887fefce27b9b95`, arquivo `src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs`.
- Implementados na página servida: cabeçalho compacto, quatro abas principais, QR movido para Bíblia, cartão de prévia Bíblia, área Ao Vivo com controles compactos e subabas Próxima/Pedidos/Fila/Biblioteca/Mais, Letras com Preparar/Blocos/Sincronizar, paginação visual de quatro cartões e orientação adicional na Ajuda.
- Cartões usam `index` e `text` originais para `lyricsproject`; `section/time/status` e demais dados continuam no objeto recebido, mas não são apresentados nos cartões.
- O JSON `livejson` só recebeu o objeto adicional `biblePreview` usando os TextBlocks existentes; nenhum comando remoto novo foi criado.
- Revisão já identificou uma correção necessária antes dos testes: `pastepanel` foi agrupado em Mais, mas também pode ser aberto pelo comando Criar letra na subaba Próxima; deve ser colocado fora das subabas e permanecer acessível. Testes Playwright precisam trocar explicitamente para a subaba que contém cada controle.
- Uma tentativa intermediária publicou o HTML em caminho incorreto `src/Lyravoxen/Services/RemoteControlServer.cs`; foi removida no commit `b4d6aa092fd9b7a2fe66a198edc88ccac3a9182f`. O serviço correto é somente `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`; a cópia indevida já não existe na branch.
- Ainda **não** houve execução de Playwright, Worker tests ou build Windows para estes commits. Não considerar concluído.
- Próxima ação: pré-registrar e corrigir o painel de colagem, revisar IDs e estado dos painéis, adaptar `tests/js/phone.test.mjs`, executar testes e somente então iniciar CI completa.


## Pré-registro da etapa de integração e testes — 02/12/2026
- **Nova intenção desta etapa:** corrigir o acesso transversal do painel de colagem e alinhar os testes existentes à nova localização dos controles, sem mudar os comandos.
- **Risco encontrado na revisão:** `pastepanel` está dentro de `live-more`, mas pode ser aberto pela ação “Criar letra” em `live-next`; mover o painel para fora das subabas, ainda dentro de `p-live`, para que permaneça visível em qualquer subaba.
- **Paginação:** evitar que o polling de estado force a página de volta à página do bloco selecionado; só reposicionar automaticamente quando o índice selecionado ficar fora da página atualmente visível.
- **Testes previstos:** adaptar `tests/js/phone.test.mjs` para abrir explicitamente as subabas Pedidos, Próxima, Biblioteca, Mais e Preparar/Blocos/Sincronizar antes de interagir; atualizar a asserção de ordem DOM para a nova estrutura.
- **Arquivos planejados:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, `tests/js/phone.test.mjs`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e `docs/HISTORICO_CONTROLE_REMOTO_LAYOUT_2026-12-01.md`.
- **Preservação:** nenhum endpoint, comando, contrato JSON, player, áudio, projeção, Holyrics, fila, biblioteca ou lógica de sincronização será alterado nesta correção.
- **Próxima ação:** aplicar a correção mínima do painel/paginação, adaptar os testes mobile, executar a suíte Playwright e inspecionar a diff antes de abrir a CI completa.

## Pré-registro da correção dos testes de subabas — 02/12/2026
- Workflow testado: https://github.com/jabesguitar/Lyravoxen/actions/runs/46803909271, commit `a0063dab0e830558cd1b669ca6028825351910fc`.
- Resultados: continuidade, offline media, Help coverage, C# static checks, Worker tests e formulário público passaram. Playwright móvel executou 159 verificações e reportou 5 falhas; a build Windows foi `skipped` por depender do job móvel.
- Falhas exatas: `sem próxima: orienta a escolher um pedido` (teste verifica `nextempty` enquanto Pedidos está selecionado); `painel de pedidos começa recolhido` e `painel de pedidos pode ser expandido`, `painel da biblioteca começa recolhido` e `painel da biblioteca pode ser expandido` (os testes repetiram essas verificações depois de os painéis terem sido abertos em verificações anteriores).
- Diagnóstico: expectativas de visibilidade/estado persistido dos testes não acompanharam as novas subabas; não há evidência nestas falhas de defeito nos comandos de pedidos/biblioteca ou de falha de compilação.
- Correção planejada, somente em `tests/js/phone.test.mjs`: alternar para Próxima antes de verificar a mensagem sem música preparada e retornar a Pedidos para selecionar; forçar `details.open=false` antes de verificar que Pedidos/Biblioteca começam recolhidos e podem ser expandidos. Nenhum arquivo de produção, comando, contrato ou comportamento do app será alterado nesta correção.
- Próxima ação: executar a suíte Playwright novamente; se passar, aguardar a CI completa e validar build Windows. Se aparecer falha funcional real, registrar antes de alterar produção.
## Pré-registro — ajuste final da Bíblia no Controle Remoto + análise do relatório (02/12/2026)
- **Estado inicial preservado:** CI #46804201844 concluída com sucesso no commit `a40040ac8273d14651ebb37cda3d0d15a399c570`; passaram o job cloud-worker-tests (incluindo Playwright da página móvel) e a build Windows (build, pacote Portable ZIP e instalador).
- **Backup pré-correção:** `backup/pre-bible-mobile-navigation-2026-12-02-a40040a`.
- **Solicitação nova do usuário:** a navegação/exploração de capítulos na aba Bíblia do controle remoto não funcionou no teste; diminuir controles, acrescentar opção direta para informar o número do capítulo, aumentar bastante a prévia e posicionar o QR de pedidos entre a prévia e os botões. Verificar os comandos do controle e atualizar Ajuda se necessário. As outras abas do controle foram consideradas visualmente boas pelo usuário; manter os comportamentos já testados.
- **Evidência do relatório anexado:** às 10:01–10:03 a aplicação repetiu `Escolha um versículo (ou digite a referência) antes de projetar.`. Em `MainWindow.RemoteLive.cs`, `ChangeBibleChapterForRemoteAsync` chama `ChangeBibleChapterAsync` e logo tenta projetar; em `MainWindow.BibleKeys.cs`, `ChangeBibleChapterAsync` recarrega o capítulo sem passar `selectVerseStart`, e em `MainWindow.xaml.cs` a projeção exige `VerseStart`. Portanto, a troca de capítulo pode deixar a seleção vazia e falhar ao projetar. Corrigir para carregar/selecionar o versículo 1 antes de projetar.
- **Evidência visual:** a prévia móvel estava pequena, QR aparecia depois de todos os controles e o painel informava texto indisponível/sem seleção enquanto o PC registrava catálogo local carregado. O preview precisa crescer e receber os dados de estado atual em polling; se capítulo novo não tiver seleção, o fluxo remoto deve escolher versículo 1.
- **Alteração planejada na Bíblia móvel:** mostrar capítulo atual e contador; adicionar campo numérico compacto `Ir para capítulo`; reduzir altura/padding dos controles; aumentar o texto de prévia (alvo aproximado 250–300 px em tela móvel); mover QR para logo abaixo da prévia e antes dos botões; manter a busca de referência e os botões Versículo/Capítulo existentes.
- **Fluxo de seleção:** ao enviar referência somente com livro+capítulo, selecionar/projetar o versículo 1; ao informar referência completa como `João 10:2` (aceitar também `João 10.2` conforme parser existente), projetar o versículo indicado; ao navegar capítulo anterior/próximo ou escolher número, carregar e projetar o versículo 1. Em limites do livro, mostrar estado claro e não projetar capítulo inválido.
- **Ajuda:** acrescentar instrução do novo campo e do comportamento do versículo inicial; preservar demais tópicos e as abas Ajuda existentes.
- **Preservação:** somente HTML/CSS/JS da Bíblia móvel, produtor do JSON de navegação, roteamento de comando remoto e testes relacionados. Não alterar engine/player/áudio, fila, pedidos, biblioteca, sincronização de letras, Holyrics API, endpoints existentes nem outros painéis aprovados.
- **Análise separada do relatório:** erros WPF antigos `TextElement.FontSize = 0` ocorreram às 21:03:39, 21:03:43 e 21:06:25; não se repetem nas inicializações posteriores registradas a partir de 21:22 e 09:54. Manter como observação histórica, não expandir escopo sem nova evidência.
- **Verificação exigida:** Playwright deve testar quatro abas na linha, preview/QR/ordem dos controles, envio `ref` para capítulo completo e capítulo-only, novo comando de navegação por número e botões `chprev`/`chnext`; C# deve compilar; executar CI Worker + Playwright + build Windows e inspecionar log. Teste físico no celular/integração Holyrics permanece pendente para o usuário.
- **Próxima ação:** implementar o fluxo de seleção de versículo ao trocar capítulo e o seletor numérico, atualizar Help, ampliar preview/realocar QR, ajustar testes, registrar resultados e rodar CI completa.
## Implementação da correção final da Bíblia móvel — 02/12/2026 (código gravado; CI pendente)
- **Baseline verde preservado:** build #46804201844 no commit `a40040ac8273d14651ebb37cda3d0d15a399c570`; backup `backup/pre-bible-mobile-navigation-2026-12-02-a40040a`.
- **Causa confirmada:** `ChangeBibleChapterForRemoteAsync` delegava para `ChangeBibleChapterAsync`, que atualizava o capítulo sem `selectVerseStart`; em seguida tentava `ProjectBibleSelectionAsync`, que exige `VerseStart`. Isso produzia exatamente o status repetido no relatório: “Escolha um versículo (ou digite a referência) antes de projetar.”
- **Correção C#:** nova navegação remota calcula o capítulo alvo (incluindo cruzar para último capítulo do livro anterior/primeiro do livro seguinte), limpa filtro antigo, seleciona livro/capítulo, aguarda catálogo local, carrega explicitamente versículo 1 e projeta. A referência do versículo 1 fica preservada para projeção Holyrics mesmo quando a cópia local não está disponível.
- **Novo comando:** `biblechapter` recebe o número digitado no controle, valida o limite do livro atualmente selecionado no PC, seleciona o capítulo e projeta versículo 1. `ref` remoto agora tem opção para selecionar/projetar o versículo 1 quando recebe somente livro+capítulo; referências com versículo continuam selecionando o versículo informado.
- **JSON:** `livejson` passou a expor `bibleNavigation.book`, `chapter` e `chapterCount`, além de `biblePreview` já existente.
- **Layout móvel:** prévia expandida para cerca de 245–260 px mínimos em telas pequenas; QR movido para imediatamente abaixo da prévia e antes dos comandos; botões da Bíblia compactados; adicionado campo numérico “Ir para capítulo”; informação do livro/capítulo atual é atualizada via polling. A Ajuda móvel explica essa navegação.
- **Arquivos/commits:** `MainWindow.xaml.cs` (`235ee1e`), `MainWindow.RemoteLive.cs` (`539c682`), `MainWindow.Remote.cs` (`c315d9c`), `MainWindow.NextLyrics.cs` (`05593cf`), `Services/RemoteControlServer.cs` (`fbf3958`), `tests/js/phone.test.mjs` (`4c742d2`, `29b4d6a`).
- **Correção de caminho:** um rascunho temporário de `MainWindow.Remote.cs` foi gravado fora de `Lyravoxen.Desktop`; arquivo removido no commit `bc77d25` e roteamento reaplicado ao caminho correto no commit `c315d9c`. O caminho incorreto não deve permanecer na branch.
- **Testes adicionados:** Playwright confere tamanho da prévia, posição QR/prévia/botões, exibição do livro/capítulo, seleção direta por número e referência `João 10.2`; verificações estáticas confirmam que o código C# carrega versículo 1 antes de projetar e que o comando está roteado.
- **Status:** código e testes atualizados, mas Playwright/Worker e build Windows desta nova alteração ainda não foram executados. A build #46804201844 é o baseline anterior, não valida esta etapa.
- **Relatório separado:** exceção antiga `TextElement.FontSize = 0` ocorreu às 21:03:39, 21:03:43 e 21:06:25; não reapareceu nas inicializações subsequentes visíveis às 21:22 e 09:54. Não expandir a correção de Bíblia para esse ponto sem nova ocorrência.
- **Próxima ação:** conferir o diff contra o backup, executar Playwright/Worker e build Windows; corrigir regressões reais; registrar resultados; aguardar teste físico do usuário no celular e verificação de projeção com Holyrics.
## Pré-registro consolidado — refinamento do Ao Vivo e da grade de Letras móvel (02/12/2026)
- **Pedido do usuário:** encerrar a etapa anterior e reunir numa ação a correção da Bíblia móvel já em andamento com dois ajustes finos novos: (1) retirar o botão “Limpar telão” da linha isolada no topo do Ao Vivo e posicioná-lo depois de “Encerrar”, na mesma linha de “Pausar / continuar”; (2) preencher a área de blocos de Letras em três colunas, sem o espaço lateral vazio, reduzindo a rolagem e mantendo a leitura/projeção dos cartões.
- **Etapa anterior incluída nesta mesma rodada:** corrigir navegação de capítulo na Bíblia do controle remoto, com seleção/projeção do versículo 1; campo para informar capítulo; prévia ampliada; QR entre prévia e controles; atualizar Ajuda. Código já gravado em commits anteriores desta branch, mas CI ainda estava em andamento/pendente para o HEAD.
- **Decisão autorizada pelo usuário nesta mensagem:** ajuste estritamente visual de posição do botão Limpar telão na área Ao Vivo. Isto é uma exceção pontual à proteção de outras áreas do app: não mudar o comando, confirmação, estado do player, projeção, modo automático ou comportamento de pausa/encerramento.
- **Grade de Letras:** CSS atual usa 2 colunas e paginação de 4 blocos. Proposta aprovada nesta implementação: 3 colunas com até 6 cartões por página (duas linhas completas), mantendo `item.index` como índice global e mantendo a projeção pelo comando `lyricsproject` sem alteração. Os campos de seção, ocorrência, tempo e estado continuam fora dos cartões.
- **Ajuda:** atualizar Ajuda do controle móvel para esclarecer a posição de Limpar telão e a grade de três colunas/seis cartões por página; sem alterar o restante da Ajuda.
- **Arquivos planejados:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, `tests/js/phone.test.mjs`, `src/Lyravoxen.Desktop/MainWindow.Help.cs` (somente se a revisão identificar instrução desatualizada no help do Windows), `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e `docs/HISTORICO_CONTROLE_REMOTO_LAYOUT_2026-12-01.md`.
- **Preservação obrigatória:** manter os comandos remotos existentes `clearlive`, `endlive`, `lyricsproject`, navegação/paginação por índice global, Player, áudio/volume/seek, sincronização de letras, Bíblia/fluxo novo, pedidos, fila, biblioteca, PIN, QR e endpoints. Não alterar XAML geral, engine de projeção, Holyrics API compartilhada ou abas fora das duas pequenas áreas autorizadas.
- **Backup antes do código:** branch `backup/pre-live-lyrics-remote-finetune-2026-12-02-a618c8f`, baseada no HEAD anterior `a618c8f1ca5dcc6e2b79a816bd6ce4e16a5ba2fd`.
- **Testes planejados:** Playwright verifica posição e ordem Pause → Encerrar → Limpar, ausência da linha isolada para Limpar, preservação dos mesmos comandos/confirm; grade com exatamente três colunas em largura móvel, seis cartões na primeira página e continuação na segunda, projetando com índice global correto; regressões da Bíblia (prévia/QR/campo capítulo/navegação), Ajuda, formulário, Worker, C# e build Windows.
- **Status do pré-registro:** gravar esta intenção nos três arquivos de continuidade antes de editar código. Não considerar qualquer item testado até o CI do commit final concluir.
## Implementação consolidada — Bíblia, Ao Vivo e grade de Letras no controle móvel (02/12/2026)
- **Escopo executado em uma só rodada conforme pedido do usuário:** fechar a correção anterior da Bíblia móvel e combinar dois ajustes finos adicionais; sem refazer as demais abas já aprovadas.
- **Bíblia (etapa incluída):** novo seletor numérico de capítulo, seleção/projeção do versículo 1 ao trocar capítulo, prévia ampliada, QR abaixo da prévia e antes dos botões. Referências completas continuam projetando o versículo indicado. Estado do livro/capítulo chega pelo JSON já utilizado pelo controle.
- **Ao Vivo — solicitação nova do usuário:** removido o botão Limpar telão da linha isolada. Ações exibidas juntas e nesta ordem: Pausar / continuar → Encerrar → Limpar telão. O botão Limpar conserva a confirmação e o comando `clearlive`; Encerrar conserva confirmação e `endlive`; Pausar/continuar conserva `toggle`. “Voltar ao automático” continua aparecendo apenas quando o modo manual está ativo, sem alterar seu comando `auto`.
- **Letras — solicitação nova do usuário:** grade móvel alterada de 2 para 3 colunas; paginação mudou de 4 para 6 cartões por página (duas linhas completas). Cada cartão continua apresentando somente número e texto. Índice original `item.index` continua sendo enviado pelo `lyricsproject`, inclusive em páginas posteriores.
- **Ajuda:** texto da Ajuda móvel atualizado para explicar a linha única de controles do Ao Vivo e a grade de três colunas/seis cartões por página. A Ajuda do Windows não foi modificada porque o ajuste solicitado é exclusivamente na página do controle móvel.
- **Arquivos/commits de código e teste:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs` — commit `2da109aeefec60c038dc8054e1fcc5b8139aa6f1`; `tests/js/phone.test.mjs` — commits `844ccccb489dd9f225737a84349a1972d0a2a573` e `6faad14ece88351cde33a0034f85e6fa79973e3d`.
- **Testes adicionados:** verificam ordem/contagem/parent das três ações Ao Vivo, callbacks originais e confirmação; grade com três colunas no viewport móvel; seis cartões na primeira página e o sétimo na segunda; preservação do índice global `6` ao projetar o sétimo cartão. Mantidas as verificações anteriores da Bíblia, QR, campo de capítulo, referências completas e Ajuda.
- **Falha intermediária diagnosticada:** workflow #46891578069 parou antes dos testes de tela por `ReferenceError: remoteLiveSource is not defined`. O arquivo C# `MainWindow.RemoteLive.cs` estava declarado como `remoteBibleSource`, mas as asserções consultavam `remoteLiveSource`. A declaração foi renomeada no commit `6faad14`; não era defeito do código de navegação bíblica.
- **Preservação:** sem alteração dos endpoints existentes, comandos `toggle`, `endlive`, `clearlive`, `lyricsproject`, player, áudio, sincronização, fila, Pedidos, Biblioteca, Holyrics ou dados de tempo/status internos. Nenhum merge em `main`.
- **Backup:** `backup/pre-live-lyrics-remote-finetune-2026-12-02-a618c8f` aponta para o estado anterior aos dois ajustes finos.
- **Status:** implementação e testes gravados; CI final consolidada ainda pendente. Runs intermediários anteriores foram interrompidos/substituídos por commits posteriores; não tratá-los como validação do estado final.
- **Próxima ação:** executar Playwright da página móvel, Worker/forms/Help/static checks e build Windows completa no commit consolidado; corrigir qualquer falha real pelo log; confirmar a geração dos artefatos. Teste físico no celular e projeção real no Holyrics continuam dependendo da instalação e teste do usuário.
## Resultado da primeira CI consolidada e correção pontual da prévia — 02/12/2026
- Workflow final da rodada: [#46892758271](https://github.com/jabesguitar/Lyravoxen/actions/runs/46892758271), commit `213bda926021212d908cc49b24484c29d15987a6`.
- Passaram: protocolo de continuidade, testes do serviço offline, Help coverage, C# static checks, Worker Cloudflare, instalação do Chromium e formulário público (25 verificações).
- Playwright móvel executou 181 verificações: **180 ok, 1 falha**. A falha foi a única asserção `a prévia da Bíblia ficou bem maior (96 px)`. Não houve falha nas asserções novas da ordem dos três botões do Ao Vivo, na grade de três colunas/seis cartões ou no índice global de projeção.
- Diagnóstico CSS: o elemento da prévia bíblica conserva as classes `slide mini bible-preview-text`. A regra `.slide.mini` é mais específica do que `.bible-preview-text`, portanto a altura mínima antiga de 96 px prevalece. Corrigir com seletor ID `#biblePreviewText` para que o tamanho ampliado seja aplicado também em navegador móvel.
- Correção planejada: somente CSS de `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, definindo `min-height`/`max-height` do `#biblePreviewText` a 260/340 px no geral e 245/320 px em viewport de até 390 px. Preservar HTML, comandos, estado de seleção, posição do QR, botões Ao Vivo, grade e paginação.
- Nenhuma alteração adicional de teste é necessária porque a própria asserção de geometria detectou corretamente o conflito de especificidade.
- Build Windows ficou `skipped` por depender do Playwright móvel. Não existe artefato final desta rodada ainda.
- Próxima ação: aplicar a regra CSS específica, conferir a ordem da cascata, submeter CI e verificar Playwright móvel + build Windows antes de concluir.
## Marco de validação — Playwright verde; build Windows em andamento (02/12/2026)
- Workflow: [#46893186313](https://github.com/jabesguitar/Lyravoxen/actions/runs/46893186313), HEAD `2d4a304fe3eace2c84ad4a7e68b44d22ded6b4ff`.
- Correção CSS da prévia: `#biblePreviewText` agora define altura mínima 260 px em geral e 245 px em viewport móvel até 390 px; seletor ID tem especificidade suficiente para vencer a regra antiga `.slide.mini`.
- **cloud-worker-tests concluído com sucesso:** continuidade, offline service, Help coverage, C# static checks, Worker, Chromium, formulário público e Playwright móvel, tudo `success`. A asserção anterior de 96 px foi resolvida; agora a prévia satisfaz a medida mínima, e os testes do Ao Vivo/Letras continuam verdes.
- **build Windows:** job `build` em execução. Já passaram `Generate application icon`, `Generate compact Windows splash`, `Setup .NET`, `Restore` e `Setup Rust toolchain`. O passo corrente é `Build native adblock engine`; ainda não houve confirmação do WPF `Build`, timeline, ZIP ou instalador.
- **Status real:** controle remoto e testes móveis aprovados; compilação e artefatos Windows ainda não concluídos. Não liberar artefato final até o job `build` concluir `success` e disponibilizar os uploads.
- **Próxima ação de retomada:** consultar run #46893186313, continuar pelo passo `Build native adblock engine`, verificar build WPF, native bundle, uBlock Origin Lite, teste cue timeline, ZIP portátil e instalador. Em caso de falha, ler o log exato e corrigir antes de concluir.
## FECHAMENTO FINAL — CI #46893913120 concluída com sucesso (02/12/2026)
- **Execução final:** https://github.com/jabesguitar/Lyravoxen/actions/runs/46893913120 — commit validado `96b523f98042053b61a2a42b8d8f46ea889a48a6`; conclusão `success`.
- **Job cloud-worker-tests:** sucesso. Incluiu protocolo de continuidade, serviço offline, Help coverage, C# static checks, Cloudflare Worker, formulário público (25 testes) e Playwright móvel (Bíblia, QR, seletor de capítulo, botões Ao Vivo, grade 3 colunas/6 cartões e índices de projeção).
- **Job build Windows:** sucesso. Passaram Setup .NET, Restore, Rust toolchain, build do motor nativo, build WPF, bundle nativo, inclusão do uBlock Origin Lite para Edge, teste da cue timeline, pacote ZIP, build do instalador Inno Setup e upload dos três artefatos.
- **Artefatos gerados e publicados (não expirados):** `Lyravoxen-Installer-Windows-x64` — ID `15611576879`, 61.873.254 bytes; `Lyravoxen-Windows-x64-portable` — ID `15610137352`, 86.772.640 bytes; `Lyravoxen-Windows-x64` — ID `15609887755`, 86.780.033 bytes.
- **Resultado consolidado:** correção funcional de navegação bíblica incluída; prévia bíblica aumentada e QR reposicionado; Ao Vivo com Pausar/continuar, Encerrar e Limpar telão juntos; Letras com 3 colunas e até 6 cartões por página; comandos/índices globais preservados. Todos os testes automáticos e a build Windows passaram.
- **Limite da validação:** Playwright valida a página móvel em navegador automatizado. Ainda cabe ao usuário instalar o artefato no PC/telefone e testar a navegação bíblica conectada ao catálogo real, projeção Holyrics, áudio e os botões em uso real.
- **Backup mantido:** `backup/pre-live-lyrics-remote-finetune-2026-12-02-a618c8f`. Nenhum merge em `main` foi realizado.
- **Próxima etapa:** testes manuais do usuário. Registrar qualquer falha concreta antes de alterar novamente o código.
## Pré-registro — seletores Bíblia no celular + grade de três blocos no Estúdio (02/12/2026)
- **Baseline:** branch `feature/lyrics-structure-fast-sync`, HEAD `c27fa8a3d43f1b9fe04405f4097aa146a70eb541`; CI #46893913120 e #46895122852 concluídas com sucesso para a versão anterior. Nenhum código desta nova etapa foi validado ainda.
- **Backup:** `backup/pre-bible-selectors-and-three-column-editor-2026-12-02-c27fa8a`, criado sobre o HEAD acima antes de alterações.
- **Pedido mais recente do usuário:** juntar na mesma compilação duas mudanças. (1) Controle remoto > Bíblia: pesquisar referência; logo abaixo, seletores manuais Bíblia/Livro, Capítulo e Versículo; em seguida botões funcionais; QR dos pedidos entre botões e prévia; prévia no final, de tamanho intermediário (menor que 245 px, maior que miniatura) e conjunto visível sem rolagem no telefone. Seletores precisam controlar a seleção real no PC; Projetar continua sendo ação explícita. (2) Estúdio de Letras desktop: a imagem anexada mostra duas colunas de cartões no painel e uma terceira faixa vazia destacada em vermelho; reduzir largura/altura dos cartões para três blocos por linha e ocupar a área inteira, melhorando visibilidade e reduzindo rolagem.
- **Confirmação da fonte bíblica:** o comando remoto atua sobre a seleção do PC e a saída final usa a versão selecionada em `BibleSourceBox` (Holyrics ou fonte local). Quando o PC está usando uma versão Holyrics, a prévia textual local atual pode usar outra tradução aberta pelo `BibleReaderService`; a tela informa isso em `BiblePreviewVersionText`/status. O celular não escolhe nem substitui a versão de saída. Incluir no JSON os metadados `sourceTitle`, `sourceIsHolyrics` e `previewSource` para exibir essa distinção sem sugerir que prévia local e saída Holyrics são idênticas.
- **Layout Bíblia (ordem aprovada):** campo de pesquisa existente → três selects na mesma faixa (Bíblia/Livro, Capítulo, Versículo) → botões existentes de Projetar, Limpar, anterior/próximo versículo e capítulo → QR de pedidos → prévia do telão. Reduzir preview para cerca de 155–175 px em viewport de 360–390 px; compactar cartão, gaps e botões. O campo de referência livre continua disponível.
- **Comandos remotos novos planejados:** `biblebook` (selecionar livro por número), `biblechapterselect` (selecionar capítulo e carregar catálogo sem projetar), `bibleverse` (selecionar versículo e atualizar prévia sem projetar). Reutilizar `project` para envio deliberado. Preservar `ref`, `biblechapter`, `chprev`, `chnext`, `prev`, `next`, `clear` existentes e sua semântica.
- **Grade do Estúdio desktop:** XAML atual usa `WrapPanel ItemWidth=272 ItemHeight=170`, fazendo caber apenas duas colunas na largura disponível. Ajustar apenas a apresentação de `LyricsLineCardsList` para três colunas (alvo ItemWidth≈244, ItemHeight≈150), comprimir margem/padding e largura interna do texto; manter dados, `LyricsCardSequenceBuilder`, seleção/projeção por clique, tempo/cues, metadados, sincronização, salvamento, atalhos, eventos e ordenação intocados.
- **Ajuda:** atualizar apenas texto da seção Bíblia do controle remoto para explicar os três seletores, que a seleção não projeta automaticamente e que Projetar confirma; explicar que a saída é a fonte escolhida no PC, e que a prévia local pode ser uma tradução distinta quando a saída é Holyrics. O help desktop do Estúdio só será alterado se já descrever explicitamente o layout de duas colunas.
- **Arquivos no escopo:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, `src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs` (JSON), `src/Lyravoxen.Desktop/MainWindow.Remote.cs`, `src/Lyravoxen.Desktop/MainWindow.RemoteLive.cs`, `src/Lyravoxen.Desktop/MainWindow.xaml` (somente DataTemplate/ItemsPanel da grade de cartões), `tests/js/phone.test.mjs`, `tests/csharp_lint.py` e os três registros MD. `MainWindow.xaml.cs`, `MainWindow.QuickBible.cs`, serviços de áudio/player, projeção, Pedidos, fila, Biblioteca, abas Ao Vivo/Letras do controle e integrações compartilhadas ficam protegidas.
- **Testes planejados:** Playwright verifica ordem dos cinco blocos da Bíblia, opções dos 66 livros, encadeamento livro→capítulo→versículo, seleção sem projetar, Projetar confirma, Limpar e navegação existentes, QR no local correto, tamanho intermediário da prévia, rótulo real da fonte PC e aviso de prévia local distinta. Static/C# verifica comandos roteados e semântica `project`. Teste estático XAML verifica grade desktop com ItemWidth/Height compactos que acomodem três cartões; build WPF valida XML/XAML. Diff confirma nenhum arquivo protegido.
- **Próxima ação:** pré-registro e backup concluídos; implementar com o menor diff possível; atualizar a Ajuda; revisar a diff; executar Playwright/Worker/Help/C# checks e build Windows com ZIP/instalador. Testes reais com Holyrics e computador do usuário continuam necessários após CI.

## 02/12/2026 — Continuação aprovada: seletores funcionais da Bíblia móvel + terceira coluna do Estúdio
- **Pedido do usuário:** no Controle remoto > Bíblia, manter a pesquisa no topo; incluir três controles funcionais Livro, Capítulo e Versículo; deixar os botões de ação acima do QR de pedidos; colocar a prévia menor no fim da página, tudo visível no celular sem rolagem vertical. No Estúdio desktop, preencher a faixa vazia marcada na captura com uma terceira coluna e cartões mais compactos para visualizar mais letra sem rolar.
- **Baseline conferida:** branch `feature/lyrics-structure-fast-sync`, HEAD `9c50eadcedde7b7a99b6ceb38ed682663584807a` (run #1516, commit documental). O run #1516 passou `cloud-worker-tests` e `build` e publicou artefatos, mas não contém as novas alterações funcionais desta etapa.
- **Backup criado antes da edição:** `backup/pre-bible-selectors-three-column-2026-12-02-9c50ead`, apontando para o HEAD `9c50ead`. O backup anterior `backup/pre-bible-selectors-and-three-column-editor-2026-12-02-c27fa8a` permanece preservado.
- **Arquivo .sav:** busca recursiva na árvore versionada do commit-base não encontrou arquivo com extensão `.sav`. A continuidade existente está nos Markdown e nas branches de backup; não inventar ou afirmar a existência de um save não localizado.
- **Comportamento aprovado:** escolher Livro atualiza a lista de capítulos e carrega o capítulo inicial; escolher Capítulo carrega os versículos; escolher Versículo atualiza a prévia. Essas escolhas feitas pelo celular não projetam. O botão Projetar continua sendo a única confirmação de envio da seleção feita por esses controles. A pesquisa de referência existente e os comandos atuais conservam sua semântica.
- **Fonte bíblica:** manter a versão/saída definida no computador. Exibir separadamente o nome da fonte de saída e a origem da prévia local, que pode diferir quando a saída é Holyrics. O controle móvel não troca a versão selecionada no PC.
- **Ordem visual móvel:** pesquisa → Livro/Capítulo/Versículo → botões Projetar/Limpar/versículo anterior-próximo/capítulo anterior-próximo → QR → prévia compacta no final. Reduzir paddings e espaços somente na aba Bíblia; priorizar uma única tela móvel sem rolagem vertical nos tamanhos-alvo de teste.
- **Estúdio desktop:** alterar somente o `ItemsPanel` e o template dos itens de `LyricsLineCardsList` para três cartões por linha; reduzir dimensão, margens e padding o suficiente para preencher a largura disponível e mostrar mais blocos, mantendo texto, ordem, seleção, clique que projeta, cues, atalhos, sincronização e salvamento intactos.
- **Arquivos em escopo:** `RemoteControlServer.cs`, `MainWindow.NextLyrics.cs` (estado JSON), `MainWindow.Remote.cs`, `MainWindow.RemoteLive.cs`, `MainWindow.xaml` (somente template/grade de cartões), testes de controle móvel e verificadores diretamente relacionados, Ajuda e registros Markdown. Não tocar em player/áudio, Holyrics compartilhado, player de Bíblia, Pedidos, biblioteca, fila, outras abas, motor de sincronização ou dados persistidos.
- **Testes requeridos:** encadeamento livro→capítulo→versículo; nenhum comando de projeção durante seleção; Projetar envia a seleção; Limpar e navegações antigas continuam; QR e prévia na ordem; fonte PC versus prévia local; rolagem vertical ausente no viewport alvo; três colunas verificadas por XAML/build e teste visual/estrutural. Executar Help coverage, C# static, Worker/Playwright e build Windows + ZIP + instalador.
- **Status pré-código:** inspeção e backup concluídos; implementação desta etapa ainda não iniciada; nenhum teste novo executado. Não considerar #1516 validação destas mudanças.
- **Próxima ação:** implementar diff mínimo, testar seleção sem projeção, validar grade e layout; registrar resultados reais e submeter a CI completa. Teste físico de Holyrics/celular fica pendente após o build.


## 02/12/2026 — Código atualizado; CI pendente
- Controle remoto > Bíblia: seletores Livro/Capítulo/Versículo com comandos de seleção sem projeção; Projetar é confirmação explícita. Pesquisa por referência e comandos legados preservados. QR reposicionado para entre ações e prévia; botão QR mantém classe e estilo. Prévia reduzida para 155–175 px.
- Estúdio desktop: atualização de grade e cartões está em preparação separada; ainda não foi aplicada neste commit.
- Testes da Bíblia atualizados para seleção sem projeção, confirmação e layout. Nenhum teste/build desta alteração foi executado ainda.


## 02/12/2026 — Grade do Estúdio implementada; CI pendente
- `LyricsLineCardsList` agora usa WrapPanel 244×150 e margens/padding menores para caber três cartões por linha na largura útil. O cartão mostra somente “Bloco N” e o texto da letra.
- Dados internos de seção, ocorrência, tempo, confiança, revisão e estado continuam preservados na classe `LyricsEditorCard`; apenas a apresentação foi simplificada. Eventos, ordem dos controles, clique/projeção e sincronização não foram alterados.
- Verificador estático atualizado para as novas dimensões e largura interna. Build/CI ainda pendentes.


## 02/12/2026 — Correção da cascata CSS da prévia móvel
- Primeiro Playwright da etapa detectou uma falha: no breakpoint de até 390 px, o seletor `#biblePreviewText` ainda mantinha min-height 245 px, vencendo a regra geral de 155 px. Corrigido o override móvel para 155–175 px. A falha foi de cascata CSS, não de QR ou comandos.
- Novo Playwright e build Windows ainda pendentes.


## 02/12/2026 — Correção de compilação após CI #1521
- Build WPF identificou `CS0246` em `MainWindow.Remote.cs`: o novo roteamento de seleção de livro usava `BibleBookInfo`, mas esse arquivo parcial não importava `Lyravoxen.Models`. Adicionado somente o using correspondente.
- A etapa `cloud-worker-tests` passou integralmente. A build Windows parou no compile C# antes de gerar artefatos; novo run será executado após esta correção.


## FECHAMENTO — Implementação e CI #1522 aprovadas (02/12/2026)
- **Commit de código validado:** `00070a46cd64902da81e6fc3e5e80aaaaa659bca` na branch `feature/lyrics-structure-fast-sync`.
- **Workflow:** [#1522 — success](https://github.com/jabesguitar/Lyravoxen/actions/runs/46926044802). Jobs `cloud-worker-tests` e `build` concluídos com sucesso.
- **Validações:** protocolo de continuidade, serviço offline, Help coverage, C# static checks, Cloudflare Worker, formulário público (25 verificações), Playwright móvel (incluindo seletores bíblicos, ausência de projeção automática, ordem/altura da prévia e QR), build WPF, engine nativa, bundle, uBlock Origin Lite, cue timeline, ZIP e instalador.
- **Correção intermediária identificada:** o primeiro build falhou por falta de `using Lyravoxen.Models;` em `MainWindow.Remote.cs`; corrigido no commit acima. A rodada final compilou e empacotou com sucesso.
- **Artefatos gerados (não expirados):** `Lyravoxen-Windows-x64-portable` ID `15632495688` (86.777.135 bytes); `Lyravoxen-Windows-x64` ID `15632440648` (86.783.901 bytes); `Lyravoxen-Installer-Windows-x64` ID `15632221052` (61.881.779 bytes).
- **Escopo concluído:** Estúdio desktop com grade compacta 244×150 e três colunas; cartões exibem apenas “Bloco N” e letra, mantendo metadados internos e lógica de sincronização. Bíblia móvel com seletores Livro/Capítulo/Versículo que atualizam seleção/prévia sem projetar; botão Projetar confirma. QR reposicionado entre ações e prévia, sem alterar tamanho/classe; prévia intermediária em 155–175 px.
- **Preservação:** sem alteração da ordem dos controles da aba Cadastro de Letras, nem dos comandos antigos de busca/navegação/projeção, player/áudio, fila, pedidos, biblioteca, sincronização ou integração Holyrics.
- **Limite da validação:** Playwright e build Windows passaram. Falta teste físico no computador/celular do usuário, inclusive seleção de livro/capítulo/versículo com catálogo real e projeção no Holyrics. Nenhum merge em `main` foi realizado.
- **Próxima ação:** baixar o instalador ou ZIP do run #1522, instalar/testar e relatar qualquer diferença visual ou funcional concreta. Não refazer etapas automáticas já aprovadas sem evidência de regressão.


## 02/12/2026 — Ajuste final do Controle remoto > Bíblia (em validação)
- **Pedido autorizado:** retirar somente o quadro inferior de capítulo numérico (informação “Selecionado”, campo e botão “Ir para capítulo”); mover o QR dos pedidos para logo após os controles; ampliar a prévia do telão. Manter pesquisa, seletores Livro/Capítulo/Versículo, Projetar, Limpar telão e navegação por versículo/capítulo.
- **Baseline:** branch `feature/lyrics-structure-fast-sync`, versão documental #1523 / commit de referência `d5d469568204fd6b08a853c8395d1ad8a98b77a5`. Backup criado: `backup/pre-remove-bible-chapter-box-2026-12-02-d5d4695`.
- **Implementação:** removido apenas o cartão de capítulo manual e seus estilos/atualização visual no HTML móvel; mantido o comando legado `biblechapter` no servidor para não quebrar compatibilidade. QR já estava depois dos controles e permanece nesse lugar. Prévia ampliada de 155–175 px para 230–250 px, inclusive no breakpoint móvel. Ajuda atualizada para refletir seletores, confirmação explícita por Projetar e nova ordem QR/prévia.
- **Proteção funcional:** não alterados comandos bíblicos ativos, integração Holyrics, Ao Vivo, Letras, Cadastro de Letras, Pedidos, fila, Biblioteca, player, sincronização ou código WPF de projeção.
- **Testes atualizados:** Playwright agora exige ausência do campo/botão removidos, prévia entre 220–270 px e QR entre controles e prévia; mantém testes de seleção Livro/Capítulo/Versículo sem projeção automática, botão Projetar, referência completa e demais abas.
- **Status:** alterações registradas no código e nos arquivos de continuidade; testes/CI ainda precisam executar. Não declarar compilação aprovada até o GitHub Actions concluir com sucesso.

- **Revisão estática pós-alteração:** 10 verificações de estrutura passaram: IDs do quadro removido ausentes; nenhum JavaScript restante referencia os elementos removidos; QR segue após os controles e antes da prévia; duas regras CSS (base e breakpoint móvel) fixam a prévia em 230–250 px; Ajuda e testes Playwright refletem o novo comportamento.
- **CI/compilação:** ainda não há execução do GitHub Actions associada aos commits desta alteração. A integração GitHub disponível nesta sessão permite editar/consultar arquivos, mas não oferece a ação `workflow_dispatch`; portanto, não vou declarar Playwright, build WPF, ZIP ou instalador como aprovados. O código está atualizado na branch e aguarda disparo do workflow pelo GitHub Actions.


## 02/12/2026 — Busca/colagem de letras dentro de Pedidos no controle remoto
- **Pedido do usuário:** reproduzir no controle móvel o fluxo já existente em Pedidos do computador: abrir Buscar letra por pedido, pesquisar versões ou colar texto e encaminhar a música para Próxima para conferência/projeção manual.
- **Referência analisada:** `MainWindow.Requests.cs` — `BuildRequestLyricsExpander`, `SearchRequestLyricsAsync`, `SaveRequestLyricsCandidate` e `SaveRequestPlainLyrics`. O fluxo original mantém a letra vinculada ao pedido/VideoId, salva texto sem tempos no arquivo permanente, e não altera a música atual.
- **Implementação:** cada cartão em Ao Vivo > Pedidos no controle remoto agora tem `🔎 Buscar letra`. O painel carrega título/intérprete do pedido, permite pesquisar versões no catálogo gratuito, mostra prévias e estado (sincronizada/somente texto), permite selecionar uma versão ou colar letra autorizada.
- **Encaminhamento:** após salvar texto/versão, a música é preparada automaticamente em Próxima quando essa posição está livre. Se outra música ou faixa offline já estiver preparada, ela é preservada e o painel informa que não substituiu. A música atual nunca é iniciada, pausada ou reposicionada por essa ação. O pedido permanece na lista até o operador usar Preparar, evitando remoção inesperada.
- **Proteção:** aproveita o workspace e as rotinas já existentes do desktop; texto fica vinculado ao VideoId exato. Letras somente em texto não são marcadas como sincronizadas e não rodam automaticamente. Resultados sincronizados continuam protegidos pelas verificações existentes contra substituição de tempos.
- **Arquivos atualizados:** `MainWindow.Requests.cs`, `MainWindow.Remote.cs`, `Services/RemoteControlServer.cs`, `MainWindow.Help.cs`, `tests/js/phone.test.mjs`, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md`.
- **Ajuda:** instruções adicionadas tanto à Ajuda do aplicativo quanto à Ajuda do controle remoto.
- **Testes preparados:** Playwright cobre presença do botão por pedido, carregamento dos metadados, busca e apresentação de candidatos, envio da letra com quebras de estrofe e preparação de Próxima sem tocar a faixa atual. Também verifica que Preparar/Fila/Offline continuam presentes.
- **Backup:** `backup/before-mobile-request-lyrics-2026-12-02` criado antes da implementação.
- **Status:** revisão estática dos arquivos e rotas passou; GitHub Actions ainda não reportou execução associada aos commits desta alteração. Não declarar compilação nem testes Playwright aprovados até o workflow terminar com sucesso.


### Correção de teste — carregamento do painel Buscar letra (02/12/2026)
- Falha observada no CI: os campos Título e Intérprete eram verificados antes de terminar a resposta assíncrona de `reqlyricsstate`; o painel já estava visível, mas ainda não havia concluído a hidratação dos dados. O clique de busca também podia ocorrer antes da liberação dos controles.
- Ajuste: o painel agora mostra “Carregando título e intérprete do pedido…”, mantém campos e ações desabilitados durante a carga, libera os controles a partir dos elementos do próprio painel e marca `data-state-loaded=1` ao concluir.
- Teste Playwright atualizado para aguardar o estado carregado, em vez de apenas aguardar o painel ficar visível.
- Correção de escopo JavaScript: a liberação usa `panel.querySelectorAll('input,textarea,button')`, evitando referências a variáveis locais inexistentes.
- Ainda pendente: confirmar a execução do workflow no commit atual e verificar o resultado completo do teste móvel e da compilação Windows. Nenhum resultado de CI foi declarado como aprovado nesta etapa.


### Ajuste complementar do teste de seleção de versão (02/12/2026)
- O CI passou pelo carregamento do painel e pela busca; a falha seguinte ocorreu após selecionar uma versão, ao aguardar a troca para a aba Próxima.
- Causa identificada no mock de `tests/js/phone.test.mjs`: a resposta simulada usava “próxima música preparada” com inicial minúscula, enquanto o controle procura a frase “Próxima música preparada” para abrir a aba. A resposta real do servidor usa a inicial maiúscula.
- Correção: texto da resposta simulada alinhado ao contrato real, sem alterar código de produção ou comportamento funcional.
- Commit do teste: `b5e84417480d93a6dd46e88f616bed1c5dc62635`. Aguardar nova execução do Actions para validar a suíte completa e a compilação.


## 02/12/2026 — Validade de cópia offline confirmada no celular
- **Pedido do usuário:** em Ao Vivo > Pedidos, ao tocar em ⬇ Offline, a escolha da validade (5, 7, 14 ou 30 dias) deve acontecer no próprio celular; após confirmar, o computador deve executar o download/validação e salvar a cópia na Biblioteca Offline, sem abrir a pergunta dos dias no PC.
- **Causa encontrada:** o botão móvel enviava apenas o ID e o comando remoto chamava diretamente `ImportOfflineForRequest`, que abria `PromptForText` no computador.
- **Implementação:** botão Offline móvel agora solicita os dias no próprio navegador do celular, valida somente 5/7/14/30 e envia `requestId` + `days`. O roteador remoto valida os dados e aguarda a nova rotina assíncrona compartilhada `ImportOfflineForRequestAsync(request, days)`.
- **Preservação:** a janela Pedidos do computador continua usando o mesmo diálogo e agora chama a rotina compartilhada com os dias confirmados. Download YouTube/autorização, download direto MP3/WAV, fallback para arquivo local, pasta Pedidos recebidos, vínculo pelo ID, expiração, salvamento da biblioteca e estado do pedido foram mantidos. A confirmação de autorização de áudio YouTube na primeira utilização e a seleção de arquivo local em caso de fallback continuam no computador, pois são etapas distintas da escolha de validade.
- **Ajuda:** atualizada para explicar a confirmação dos dias no celular e o salvamento no computador.
- **Testes:** Playwright atualizado para simular o prompt móvel e verificar que 14 dias e o ID do pedido chegam ao comando remoto; teste estático verifica que o computador chama a rotina compartilhada. Execução do CI/build ainda pendente.
- **Arquivos alterados:** `MainWindow.Requests.cs`, `MainWindow.Remote.cs`, `Services/RemoteControlServer.cs`, `MainWindow.Help.cs`, `tests/js/phone.test.mjs`, este registro e `MEMORIA_CONTINUA.md`.
- **Escopo protegido:** nenhuma alteração intencional em reprodução, fila, sincronização de letras, Bíblia, layout geral ou demais controles de Ao Vivo.


## 02/12/2026 — Correção do teste de confirmação após o prompt Offline no celular

- Falha observada no Actions: `FALHOU: preparar sem próxima anterior não pede confirmação` (celular: 200 ok, 1 falhas).
- Causa confirmada no teste `tests/js/phone.test.mjs`: o teste global acumula diálogos do Playwright. A nova etapa Offline abre corretamente um `window.prompt` para escolher 5/7/14/30 dias; esse prompt permanecia no array `dialogs`. Mais adiante, a asserção de preparar pedido sem próxima anterior verificava `dialogs.length===0` e interpretava o prompt esperado de prazo como se fosse uma confirmação indevida.
- Correção mínima: o teste agora verifica que o prompt de prazo realmente apareceu e, após validar o payload enviado ao computador, limpa o histórico de diálogos antes do teste independente de preparação da próxima música. Nenhum comportamento de produção foi alterado nesta correção.
- Arquivo alterado: `tests/js/phone.test.mjs`.
- Commit: `b149e6baf3dcc51273f57408ff89fabd74352014`.
- Estado de validação: correção enviada para a branch; ainda é necessário confirmar o resultado do GitHub Actions no commit novo. Não declarar build/testes aprovados até a execução terminar.
- Observação separada: o relatório técnico do usuário também registra `System.IndexOutOfRangeException` em `BuildCurrentLyricsDraftCues()` (LyricsEditor.cs:1538) durante failover YouTube→offline, com zero frases temporizadas. Esse problema é independente e permanece pendente de investigação própria.


### 02/12/2026 — correção do teste de validade Offline no celular (segunda falha)
- Falha reportada: `FALHOU: controle móvel solicita a validade no próprio celular`.
- Causa confirmada por inspeção do teste: `offlinePromptAccepted` era calculado antes do clique no botão Offline. Assim, o teste consultava o histórico de diálogos antes de o `window.prompt` ser disparado e falhava mesmo com o código de produção contendo o prompt e enviando `{requestId, days}` ao computador.
- Correção mínima: mover a verificação de `dialogs.some(...)` para depois do clique e da espera pelo diálogo. O payload continua validado para 14 dias e o teste verifica que o computador chama `ImportOfflineForRequestAsync(request, input.Days)`.
- Nenhum código de produção, fluxo de download ou funcionalidade do aplicativo foi alterado nesta correção; somente `tests/js/phone.test.mjs` foi modificado.
- Commit da correção: `bd320dcc9c328a0fd1ac15be20ceed70ad516e42`.
- Validação: aguardando execução do GitHub Actions acionada pelo push. Não declarar testes ou compilação aprovados até conferir os resultados da execução.


### 02/12/2026 — correção do erro de compilação no salvamento Offline
- Erro reportado no `dotnet publish`: `MainWindow.Requests.cs(1336,59): CS0126 An object of a type convertible to 'string' is required`.
- Causa confirmada: `ImportOfflineForRequestAsync` foi refatorado para retornar `Task<string>`, mas o caminho de cancelamento do fallback para endereço direto ainda continha um `return;` sem valor.
- Correção mínima: substituir esse retorno por `return "Download cancelado.";`, mantendo o cancelamento e a lógica de download/importação intactos.
- Varredura do método completo após a correção: nenhum `return;` sem valor restante; os caminhos de sucesso e exceção já retornavam string.
- Arquivo de produção alterado: `src/Lyravoxen.Desktop/MainWindow.Requests.cs`. Nenhuma outra funcionalidade foi modificada. O aviso CS8629 em `LyricsEditor.cs` e avisos CS8602/CS4014 em `MainWindow.xaml.cs` não são erros bloqueantes deste publish e ficaram fora do escopo.
- Commit: `5645e55c9939ccca2093ae720f3e13fc21de2491`.
- Validação pendente: executar novamente `dotnet publish src/Lyravoxen.Desktop/Lyravoxen.Desktop.csproj -c Release -r win-x64 --self-contained true -o artifacts/windows-x64` e os testes JS/Playwright no Actions. Não declarar compilação aprovada antes de ver o resultado verde.


## ETAPA EM ANDAMENTO — failover automático YouTube ↔ offline (02/12/2026)
- **Base:** `feature/lyrics-structure-fast-sync`, commit `803613a72a8fd18448f92849b034724ba1ff0d8b` (último build #1572 informado pelo usuário como SUCCESS).
- **Pedido:** reduzir o atraso de failover/retorno, usar automaticamente a cópia offline já baixada e manter áudio, posição e letra sem operação manual; não alterar o que já funciona.
- **Relatório analisado:** cópia local correspondente encontrada por ID, mas `Cues=0`; transição tentou iniciar, porém falhou por `IndexOutOfRangeException` em `BuildCurrentLyricsDraftCues → CaptureLyricsEditorDraftBeforeMediaTransition → PlayLocalAudio → SwitchToOfflineAtCurrentPositionAsync`. O estado final também reporta zero frases temporizadas no Ao Vivo.
- **Diagnóstico de código:** monitor de 1 s, limiares de 3 s buffering/5 s sem avanço, mais duas falhas de sonda; página de player já publica tempo/estado a cada 200 ms. Caminho automático passa pela captura de rascunho do editor, que não deve bloquear o áudio.
- **Escopo autorizado:** arquivos do monitor/failover e snapshot do editor estritamente necessários; testes de timeline; Ajuda apenas no texto da troca automática; documentação e continuidade. Não alterar layout, ordem/controles, Pedidos, biblioteca persistida, controle remoto, fila, Bíblia, Holyrics ou tema. Não mesclar em `main`.
- **Critério de sincronização:** preservar e usar cues válidos já carregados. Se tanto a ficha online quanto a cópia offline não tiverem cues, não há tempos para avanço automático da letra; registrar como pré-requisito/limite, nunca fabricar tempos.
- **Concluído antes do código:** AGENTS, instruções Copilot, memória/retomada e arquivos obrigatórios de continuidade foram consultados; branch e HEAD conferidos; roteiro antigo de failover revisado. Pré-registro foi preparado para commit separado antes do código.
- **Pendências:** implementar; incluir testes para transições/limiares e captura resiliente; rodar cloud-worker-tests, Help coverage, C# static, offline media tests, timeline e build Windows; revisar diff; testar queda/retorno de rede e projeção no PC do usuário.
- **Próxima ação:** concluir o pré-registro no GitHub e então aplicar a correção mínima; confirmar o run/artefatos antes de pedir instalação.


## ATUALIZAÇÃO — failover online/offline (02/12/2026, CI pendente)
- Pré-registro: `cdc4d8c25f6a092951f06ce3cd78cbaaf1ac654f`, feito antes do código.
- Captura do rascunho do Cadastro agora é protegida: exceção registrada, mas não bloqueia `PlayLocalAudio`. Armazenamento e isolamento por faixa permanecem.
- Monitor reduz para 2 s em buffering persistente e 3 s sem avanço. A cópia local só é pausada depois que o YouTube confirma reprodução e alinhamento.
- Cues ativos são preservados; o relatório tem Cues=0, portanto a letra não avança automaticamente sem sincronização temporizada preparada.
- Próxima ação: revisar diff, fazer commit, confirmar CI/artefatos e testar perda/retorno real de rede.


## Ajuste complementar — cues salvos no retorno online (02/12/2026)
- O Ao Vivo usa cues da ficha de reprodução salva no retorno YouTube; o rascunho permanece isolado no Cadastro.
- Entrada no failover não refaz a captura do editor; atualiza apenas o estado do editor da mesma faixa e preserva os dados pendentes.
- CI e validação física de rede pendentes.


## BLOQUEIO EXTERNO — workflow não disparado (02/12/2026)
- HEAD atual: `469369ceba317cc1449c8143718cf288da567170`.
- A lista de execuções do GitHub Actions ainda não apresenta run associado a esse HEAD (nem ao commit anterior `c9f3f05`); o último verde continua sendo #1572 no código-base `803613a`.
- O conector disponível permite editar/commitar, mas não executar `workflow_dispatch`. Portanto, não há build, testes, Portable ZIP ou instalador validados para esta etapa.
- Próximo passo: GitHub → Actions → Windows build → Run workflow → selecionar `feature/lyrics-structure-fast-sync`; depois conferir os dois jobs e artefatos.


## ETAPA EM ANDAMENTO — limites da Bíblia + retomada automática do failover (02/12/2026)
- Pedido: corrigir excesso de versículo para o máximo real do capítulo, manter capítulo no máximo do livro; failover deve retomar ponto/volume e voltar ao YouTube sem clique manual; investigar latência aproximada de 4 s.
- Evidências: três capturas do usuário em 02/12/2026; Bíblia Habacuque 3 com entrada 201; failover offline reiniciou do começo/volume diferente; retorno online exigiu Play.
- Auditoria: capítulo já tem clamp; versículo apenas valida 1–176 e rejeita excesso. Contagem precisa vir da fonte selecionada. Failover usa GetPlaybackSeconds + MediaOpened seek; offline recebe OfflineVolumeSlider.Value; retorno depende de sonda HTTP e confirmação.
- Backup: backup/pre-bible-clamp-failover-resume-2026-12-02-2679701, base 2679701e34a8a1e2dc10317795b87eeaec95f594.
- Escopo: QuickBible e contagem; failover/volume/posição; testes; Ajuda; Controle remoto apenas se necessário. Não tocar nas demais abas; sem merge em main.
- Estado: pré-registro e auditoria inicial concluídos; implementação ainda não iniciada. Build #1576 anterior cancelado; #1575 sucesso apenas documental.
- Próxima ação: confirmar fonte da contagem e rastrear posição/volume/estado; implementar e rodar testes/CI.


## ESTADO ATUAL — clamp bíblico + failover (02/12/2026)
- HEAD de código: fce3b46a2cf612166086ab61b3193dfe8f2ff1cf. Backup: backup/pre-bible-clamp-failover-resume-2026-12-02-2679701.
- Bíblia: clamp por contagem real da prévia local; saída Holyrics não espera a prévia e delega validação quando a contagem ainda não chegou. Testes adicionados para 20/21/201 com máximo 19 e capítulo acima do máximo.
- Failover: volume capturado no heartbeat YouTube, transferido para o player local e restaurado ao retornar; autoplay online mudo até estado PLAYING; seek local reaplicado e posição real verificada; limiares 1,5 s.
- Ajuda Ao Vivo e Bíblia atualizadas; Controle remoto não alterado por não haver função remota relacionada.
- CI #1579/#1580 falhou em C# static por uma versão inicial que bloqueava a saída Holyrics pela prévia local; correção no HEAD fce3b46. CI #1582 estava em andamento no último registro. Confirmar resultado, build e artefatos.
- Teste físico ainda pendente. Não distribuir build até Actions verde e não declarar comportamento real aprovado antes do teste de rede.


## Correção da CI #1583 — prioridade do buffering (02/12/2026)
- Diagnóstico confirmado no log: o teste falhou em `player health: buffering below 1.5 seconds is tolerated` (Program.cs linha 815). O monitor aplicava o relógio de ausência de progresso mesmo enquanto o estado do player era BUFFERING, causando failover antes do fim da tolerância de buffering.
- Correção em `YouTubePlaybackHealthMonitor.IsStalled`: quando existe buffering ativo, somente o cronômetro de buffering decide; o relógio de ausência de progresso volta a valer após sair do buffering.
- A bateria de testes já cobre a tolerância de buffering, disparo após o limite, retomada de progresso, ausência de progresso, pausa e seek para trás.
- A CI #1583 falhou apenas na etapa `Test cue timeline`; `cloud-worker-tests` passou e os testes de limites bíblicos passaram antes da falha. A compilação/artefatos ainda não foram validados.
- Próxima etapa: confirmar o novo run completo e corrigir qualquer falha adicional antes de distribuir o Portable.


## NOVA ETAPA — desbloqueio remoto de Letras ao fim da música (02/12/2026)
- **Pedido ativo:** manter a proteção de faixa sincronizada durante reprodução; liberar automaticamente Preparar/Pesquisar/Colar no controle remoto assim que a música terminar. O refresh do navegador deve refletir o estado correto. Manter o botão desktop existente de conferência/edição.
- **Diagnóstico:** `EndPlayback()` seta `_playbackEnded=true`, mas `BuildRemoteLyricsStateJson()` não considera essa flag ao gerar `synchronized`. O HTML do controle bloqueia campos baseado nesse valor. A raiz está no estado JSON enviado pelo desktop, não em cache do navegador.
- **Escopo previsto:** `MainWindow.RemoteLive.cs`, teste de regressão do estado remoto, Ajuda/documentação somente se necessário. Sem alterações ao player, cues, salvamento, outras abas ou ao botão desktop de conferência.
- **Estado:** diagnóstico e pré-registro concluídos; implementação ainda não iniciada.
- **Próxima ação:** corrigir a condição de bloqueio remota, validar fim natural/manual e pausa, atualizar docs e executar CI. Não recomendar instalação antes da CI verde.

## Implementação — desbloqueio remoto após fim da música (02/12/2026)
- Corrigido `synchronized` no JSON remoto: sincronização salva só mantém o Cadastro bloqueado enquanto `!_playbackEnded`.
- Preservados botão desktop de conferência/edição, cues salvas e bloqueio durante pausa.
- Alterados: `MainWindow.RemoteLive.cs`, `tests/js/phone.test.mjs`, `MainWindow.Help.cs`; commits `d78ea69`, `f704b0e`, `9aca7cc`.
- CI #1592 estava em andamento; aguardar nova execução após este registro. Teste físico no celular pendente.
- Próxima ação: validar CI e testar fim natural, encerramento manual, pausa e áudio offline.


## NOVA ETAPA — Download offline pelo Controle remoto (02/12/2026)
- **Pedido:** selecionar 5/7/14/30 dias em Pedidos no celular deve iniciar no PC anfitrião o mesmo download/salvamento que funciona no desktop.
- **Auditoria:** o comando móvel já chega como `reqdownload` e chama a rotina compartilhada `ImportOfflineForRequestAsync`. A rota HTTP espera a conclusão do handler e tem timeout de 45 s; os testes atuais validam somente prompt/payload/chamada, não o início independente nem a gravação final.
- **Escopo:** desacoplar a resposta HTTP da execução no PC, reutilizar a rotina desktop e impedir duplicação do mesmo pedido. Preservar autorização, fallback, armazenamento, validade e o botão desktop; nenhuma mudança em outras abas/funções.
- **Implementação:** o comando remoto agora dispara `CompleteRemoteRequestOfflineAsync` no PC e responde sem esperar o download completo; downloads simultâneos do mesmo pedido são bloqueados. A rotina compartilhada do desktop permanece intacta.
- **Commits:** `45c9876` (código), `221e271` (testes), `f9f7407` (Ajuda). Pré-registro: `130d9ff`, `c3599b9`, `cbba827`.
- **Estado:** código e documentação enviados; CI ainda precisa ser conferida. Teste real no computador/celular ainda pendente.
- **Próxima ação:** confirmar CI verde e depois testar um pedido real: selecionar 30 dias no celular, confirmar que o PC inicia o download e que o arquivo aparece em Biblioteca Offline > Pedidos recebidos com validade de 30 dias.


# OBJETIVO ATIVO — VERSÃO LYRAVOXEN EQUIPE (02/12/2026)

- Branch isolada: `feature/equipe-layout-right-sidebar`, criada a partir de `feature/lyrics-structure-fast-sync`.
- A versão Principal permanece na branch original, sem alterações por esta tarefa.
- Pedido aprovado: criar uma cópia Equipe com a barra lateral de navegação e o logotipo reposicionados para a direita, mantendo exatamente as dimensões, proporções, espaçamentos, identidade visual e seis destinos atuais (Ao Vivo, Cadastro de Letras, Próxima Música, Bíblia, Biblioteca Offline e Ajuda).
- Escopo exclusivo: apresentação/posicionamento da barra lateral no XAML; nenhuma alteração de handlers, comandos, player, sincronização, biblioteca, Bíblia, controle remoto, serviços ou contratos.
- A versão Equipe deve ter artefatos identificáveis separadamente da Principal. Antes de alterar identidade de assembly/instalador ou diretórios de dados, verificar referências e evitar mudanças de comportamento ou colisão de instalação.
- Registro prévio: esta intenção e os arquivos planejados foram registrados antes da implementação. Arquivos de código previstos: `src/Lyravoxen.Desktop/MainWindow.xaml`; workflow Windows e script de instalador somente se forem estritamente necessários para distinguir os artefatos; documentação de continuidade.
- Validação: diff restrito ao layout lateral e empacotamento; testes de continuidade/Help/Worker/mobile/timeline e build Windows; conferir que a Principal não recebeu commits. Não declarar teste físico concluído.
- Estado: pré-registro concluído; implementação pendente.
- Próxima ação: aplicar o espelhamento horizontal da barra lateral na Equipe, sem tocar nos controles internos.


## Correção do download offline pelo controle remoto — 02/12/2026

- Relato confirmado pelo usuário com captura: no controle móvel, Pedidos → Offline → validade (ex.: 30 dias) retornava “Não foi possível identificar o pedido.”; o PC não iniciava o download.
- Causa no código: a página do controle envia JSON com a propriedade camelCase `requestId`; `MainWindow.Remote.cs` desserializava `RemoteRequestOfflineInput` com as opções padrão de `System.Text.Json`, que por padrão não ignoram diferença entre maiúsculas/minúsculas. A propriedade C# é `RequestId`, portanto ficava vazia e a validação rejeitava o comando.
- Correção mínima em ambas as variantes: configurar somente essa desserialização com `PropertyNameCaseInsensitive = true`. Aceita o formato enviado pelo celular e também mantém compatibilidade com o nome PascalCase. Não altera o payload do controle, o protocolo geral nem o caminho do download.
- A execução continua usando `ImportOfflineForRequestAsync(request, days)`, a mesma rotina do botão desktop, com a trava de download duplicado já existente.
- Teste mobile reforçado em `tests/js/phone.test.mjs` para verificar que o handler ativa a desserialização case-insensitive e mantém a chamada à rotina desktop.
- Ajuda atualizada em `MainWindow.Help.cs` com o passo a passo no controle móvel e validade 5/7/14/30 dias.
- Arquivos alterados nas duas branches: `src/Lyravoxen.Desktop/MainWindow.Remote.cs`, `tests/js/phone.test.mjs`, `src/Lyravoxen.Desktop/MainWindow.Help.cs`, além dos dois registros de continuidade.
- Commits Principal: `7ce088c` (handler), `f0c25e7` (teste), `aab6b37` (Ajuda). Commits Equipe: `7acbae0` (handler), `c963d14` (teste), `7a0a984` (Ajuda).
- CI Principal #1616 / run `46977530901`: em andamento no registro inicial. CI Equipe #1620 / run `46977565625`: na fila. Não afirmar aprovação antes da conclusão.
- Não alterados: tela/estrutura visual do controle remoto, fluxo de outros comandos, rotina de importação, player, sincronização, Bíblia, pedidos no desktop, biblioteca offline ou qualquer comportamento que já funciona.
- Próxima ação: acompanhar ambas as CIs; se verdes, validar em uso real com um pedido pendente, selecionar 30 dias no celular, confirmar o início no PC e verificar a cópia na Biblioteca Offline com validade correta.


### Correção de teste após CI — 02/12/2026

- A execução #1637 falhou no passo **Test mobile remote page**, linha 208 de `tests/js/phone.test.mjs`: `TypeError: live is not a function`. Os passos anteriores, incluindo verificações C# e serviço offline, passaram; não foi falha de compilação do aplicativo.
- Causa: a função auxiliar `live()` pertence ao contexto Node.js do teste e foi chamada incorretamente dentro de `page.evaluate`, que executa no contexto do navegador.
- Correção isolada: calcular `const finalOfflineState = live()` no Node e passar esse objeto serializável para `page.evaluate(state => render(state), finalOfflineState)`. Nenhuma lógica do aplicativo, fluxo de download, layout ou funcionalidade foi modificada por essa correção.
- Commits de correção do teste: Principal `dad77c3`; Equipe `5d26213`. Aguardar novas execuções CI antes de declarar aprovado.


## 2026-12-07 — Preparação da integração do motor IA nas variantes Windows (Equipe)

- Pedido do usuário: concluir a integração do motor IA nos layouts Windows Principal e Equipe e nos respectivos controles remotos, preservando integralmente os layouts aprovados; entregar instalável e portable de cada variante.
- Etapa em andamento: auditoria comparativa e preparação do porte seletivo. Nenhuma implementação de IA foi aplicada ainda nesta etapa documental.
- Bases protegidas: Principal usa o layout aprovado da variante esquerda; Equipe usa o layout aprovado da variante direita. Não substituir os respectivos XAMLs nem copiar o controle remoto antigo do branch do motor IA.
- Evidência inicial: o painel IA `MainWindow.AiQuickPanel.cs` existe no branch `feature/ai-lyrics-sync-engine`, mas não está nas duas branches de integração. O projeto IA também contém serviços/modelos de WhisperX e recursos de preparação que precisam ser mapeados individualmente antes de copiar.
- Controle remoto: os arquivos remotos da Equipe nas branches de integração correspondem à referência `feature/equipe-layout-right-sidebar`; o controle remoto do motor IA é anterior e não será usado como base. A Principal será comparada com suas referências aprovadas antes do porte.
- Próximas ações: mapear dependências e pontos de integração do painel/engine; portar seletivamente nas duas variantes; integrar IA no controle remoto atual sem alterar suas áreas; habilitar CI nas branches de integração; executar build e gerar os quatro artefatos.
- Restrições: não alterar `main`, não fazer merge, não declarar 100% de IA (a validação acústica real e o aceite físico continuam pendentes), não declarar artefatos antes de existirem.



## 2026-12-07 — Compatibilidade do motor IA com o serviço de letras atual (Equipe)

- Corrigida incompatibilidade encontrada pela CI: `AiPreparationCoordinator` dependia de `LyricsPreviewService.CheckLocal` e `CheckOnlineAsync`, ausentes no serviço mais recente da variante.
- Portadas somente as duas rotinas necessárias do motor IA para o serviço atual, preservando a implementação recente de `CheckAsync`, resolução de metadados e busca por candidatos. O resultado local sem correspondência usa o estado `NotFound` existente na variante.
- Commit da correção: `5294c7b75014052f17e4c36b7b22169285579851`.
- CI disparada para o commit; na última consulta ainda estava em execução, portanto compilação WPF e artefatos não estão confirmados.
- O painel visual IA do branch do motor depende de controles do XAML antigo que não existem no layout atual. A integração visual deverá ser feita seletivamente no espaço atual, sem substituir o XAML aprovado.
- O controle remoto atual das duas variantes permanece preservado; a integração de ações IA no controle ainda não foi concluída.
- Próxima etapa: validar CI, adaptar a UI IA às duas janelas atuais, conectar handlers/serviços e adicionar comandos IA ao controle remoto atualizado; depois gerar os quatro pacotes.


## 2026-12-07 — REGRA BLOQUEANTE: layout novo é a única base autorizada; integração IA sem regressão

### Decisão explícita do usuário
- O layout novo aprovado de cada variante é a única interface-base válida: Principal (feature/ai-sync-original-left, navegação à esquerda) e Equipe (feature/ai-sync-equipe-right, navegação à direita).
- É proibido alterar, substituir, restaurar, reaproveitar ou voltar ao layout antigo para integrar qualquer funcionalidade. O layout novo só poderá ser modificado mediante solicitação explícita do usuário para mudança, renovação ou criação de layout.
- Esta regra vale para todas as conversas futuras, agentes, lotes, branches, commits, builds, instaladores e portables. Deve ser lida antes de qualquer alteração Windows.
- A IA já existente deve ser reutilizada. Não recriar o motor, não reiniciar o projeto e não usar o painel antigo como fonte de XAML. Adaptar a integração da IA ao layout novo, preservando integralmente geometria, dimensões, posições, abas, ícones, margens e comportamento visual aprovados.
- O painel/controles antigos só podem ser removidos depois de mapear dependências e comprovar que nenhum serviço, modelo ou fluxo do motor IA depende deles. Remover referências obsoletas sem apagar serviços/modelos úteis do motor.
- Integrar também a IA no controle remoto ATUAL, preservando o visual, os comandos e as áreas existentes. Não copiar nem restaurar o controle remoto antigo do branch IA.
- Instalação, dependências, preparação e inicialização necessárias devem ficar incorporadas ao instalador/aplicativo. O usuário não deve precisar executar PowerShell nem comandos manuais.

### Correção de rumo e dificuldade identificada
- O erro de abordagem foi tentar portar o painel IA dependente do XAML antigo antes de adaptar sua camada visual aos XAMLs novos já aprovados.
- A dificuldade real é de integração de dependências e contratos: o painel antigo referencia controles/nomes ausentes no layout novo; é necessário separar motor/serviços/modelos da camada visual antiga e conectar os serviços a entradas e estados compatíveis com a interface atual.
- Isso não justifica recriar a IA, refazer o layout ou executar novamente etapas já concluídas. O trabalho deve ser uma adaptação seletiva, com testes de integração e build.

### Estado comprovado nesta atualização
- Principal run #2358 (47740037463): cloud-worker-tests concluído com SUCCESS; job build ainda em andamento, empacotando Portable ZIP. Nenhum artefato estava publicado na consulta.
- Equipe run #2359 (47740043104): cloud-worker-tests concluído com SUCCESS; job build ainda em andamento, upload do pacote Windows em execução. Nenhum artefato estava publicado na consulta.
- Esses testes validam serviço offline, Help coverage, verificações estáticas C#, Cloudflare Worker, formulário público e página remota móvel. Não validam sincronização acústica por IA nem integração visual da IA nos layouts novos.
- A entrada visual IA ainda não está integrada aos layouts novos e os comandos IA no controle remoto atual ainda estão pendentes. Portanto, esses builds em andamento não devem ser apresentados como entrega IA pronta.

### Próxima execução obrigatória — sem reiniciar o projeto
1. Preservar os XAMLs atuais e comparar seus SHAs antes/depois de cada lote.
2. Isolar/reutilizar motor, serviços e modelos IA já portados; remover dependência do painel/XAML antigo.
3. Integrar entrada e painel IA discretos nas duas interfaces atuais, sem mudança de geometria não autorizada.
4. Integrar comandos/estado IA no controle remoto atual nas duas variantes.
5. Incorporar instalação/preparação/recursos necessários no instalador e no aplicativo; sem comandos PowerShell para o usuário.
6. Rodar CI completa, revisar diffs de XAML/controle remoto, confirmar quatro artefatos reais e só então liberar teste do usuário.
7. Registrar resultados, dificuldades e SHAs reais neste arquivo e em MEMORIA_CONTINUA.md.

Próxima ação: concluir a integração seletiva do motor IA no layout novo e no controle remoto atual; não pedir ao usuário para executar PowerShell. Não declarar concluído nem enviar pacote sem a IA acessível no aplicativo.


## 2026-12-07 — Resultado final das execuções #2358/#2359

- Principal run 47740037463: cloud-worker-tests SUCCESS; job build terminou CANCELLED. Foram publicados somente os artefatos Lyravoxen-Principal-Windows-x64 (ID 16025711352) e Lyravoxen-Principal-Windows-x64-portable (ID 16024874545). Não há artefato de instalador nesta execução.
- Equipe run 47740043104: cloud-worker-tests SUCCESS; job build terminou CANCELLED. Foram publicados somente Lyravoxen-Equipe-Windows-x64 (ID 16025672725) e Lyravoxen-Equipe-Windows-x64-portable (ID 16025572276). Não há artefato de instalador nesta execução.
- Os ZIPs são resultados de build do estado desses commits, não uma entrega da integração IA na interface. A entrada visual IA e a integração no controle remoto atual ainda não foram concluídas; não apresentar esses pacotes como versão IA pronta para teste.
- O usuário solicitou não usar PowerShell: toda preparação/instalação necessária deve estar no instalador/aplicativo. O instalador ainda não foi publicado por esses runs.
- Próxima ação: finalizar integração da IA nas duas interfaces novas e nos controles remotos atuais; ajustar workflow para completar o job build e publicar os instaladores; executar novamente e verificar os quatro artefatos.


## 2026-12-07 — Lote rápido de integração IA: entrada no desktop e no controle remoto atual

- Regra mantida: layout novo é a única base; não substituir XAML, não alterar dimensões/estrutura e não restaurar interface antiga. Alteração visual somente por pedido explícito do usuário. Nesta etapa foram adicionados apenas pontos de acesso funcionais.
- Principal: adicionado botão compacto `✨ IA` na barra de ações existente da aba Ao Vivo, ligado ao método já existente `OpenAiQuickPanel_Click` em `MainWindow.AiQuickPanel.cs`.
- Equipe: mesmo ponto de acesso `✨ IA`, mantendo a variante com navegação lateral direita.
- Controle remoto atual das duas variantes: adicionada aba `✨ IA`, painel de orientação e comando `aiopen`; o handler desktop abre o assistente existente no computador. A navegação JS foi atualizada para mostrar/ocultar corretamente o painel `p-ai` e destacar a aba.
- Reutilização confirmada: `MainWindow.AiQuickPanel.cs`, `AiPreparationCoordinator`, `LiveAudioTranscriptionService` e `WhisperXSetupService` já existem nas branches. Não houve recriação do motor.
- Commits Principal: XAML `2a44e6c`; comando remoto `937c3dd`; aba remota `5dc5598`; correção da navegação remota `8f33746`.
- Commits Equipe: XAML `ef32abc`; comando remoto `b8dead3`; aba remota `78f43ab`; correção da navegação remota `ecbf2aa`.
- Integridade visual: os XAMLs-base eram `934509533f443ac2d51e3bafd818d571fdd1041e` (Principal) e `3acbd41a6b4e46116b6b016cc00f068bd4d7dcd0` (Equipe). As mudanças foram inserções pontuais, sem substituição do layout. Conferir diff final e geometria no teste visual.
- CI dos commits finais de código: Principal run `47741605957`; Equipe run `47741612991`. No momento do registro, ambos estavam `pending`; build, testes e artefatos ainda não confirmados.
- Limite desta entrega parcial: a aba remota abre o assistente na tela do PC; não executa o alinhamento completo remotamente no navegador. A UI IA continua sendo uma janela auxiliar aberta pelo botão do layout atual. Integração remota mais profunda de estados/ações de preparação ainda precisa de validação/implementação.
- Preparação: `WhisperXSetupService` e o script `ai/whisperx-aligner/prepare_whisperx_pt.ps1` já são empacotados pelo projeto e executados pelo próprio aplicativo; o usuário não precisa abrir PowerShell. A preparação do modelo permanece iniciada pela interface IA e exige conexão na primeira instalação. Não afirmar que o modelo já vem pré-instalado no instalador.
- Próximas ações: validar CI final; corrigir falhas concretas; revisar diff de XAML e HTML remoto; finalizar integração de estado/ação IA necessária no controle remoto; confirmar o empacotamento dos quatro artefatos antes de pedir teste ao usuário.


## 2026-12-07 — Correção responsiva das quatro abas principais (Equipe)

- Evidência da falha: workflow `47741674085`, job móvel `146374111679`; 210 verificações aprovadas e uma falha: as quatro abas principais não permaneceram na mesma linha em viewport de 360 px.
- Causa localizada no CSS embutido em `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`: a grade tinha quatro colunas, mas os itens não limitavam explicitamente largura/mínimo/tamanho de caixa, permitindo que regras globais de botões causassem estouro.
- Correção aplicada seletivamente: `.tabs` agora ocupa 100% com `min-width:0` e `box-sizing:border-box`; cada botão recebe `width:100%`, `min-width:0`, `max-width:100%`, `box-sizing:border-box`, `overflow:hidden` e `text-overflow:ellipsis`. Mantidas as quatro colunas e a ordem das abas; sem alteração do layout desktop.
- Commit real: `4c5a40406a33cf28e3b00396cb00ad511d0c9086` na branch `feature/ai-sync-equipe-right`.
- Estado após o commit: CI disparada automaticamente pelo push; aguardando resultado. A correção ainda não é considerada validada até o teste Playwright passar.
- Próxima ação: validar o run desse SHA; se aprovado, repetir a verificação de build e artefatos. A integração funcional completa do motor IA continua pendente e não é declarada concluída.


## 2026-12-07 — Paridade IA e correção de encerramento do reconhecimento

- Branch de trabalho: `feature/ai-sync-equipe-right`. Branch complementar: `feature/ai-sync-original-left`.
- CI final aprovado: Principal run `47753620010` / SHA `9910de3a5043d58224125aae61da57f3d134ca38`; Equipe run `47753633993` / SHA `d0691083cc323e2a8e0ad0e8350c9f685b899552`. Ambos passaram nos jobs de testes e build Windows e publicaram executável, portable e instalador.
- Auditoria: os 22 arquivos relevantes de serviço/modelo do motor antigo estão presentes nas duas branches novas. A integração compartilhada e a revisão de perfis foram alinhadas entre Principal e Equipe; os XAMLs atuais foram preservados.
- Correção crítica: o encerramento anterior podia cancelar o worker antes de drenar os segmentos e remover o handler de transcrição antes da entrega dos eventos finais. Criada `LiveAudioSegmentQueue`; o serviço agora conclui a captura, faz flush do bloco parcial, drena a fila e aguarda o worker. A janela mantém handler/estado ativos e entrega cada callback ao Dispatcher antes de salvar o perfil NeedsReview.
- Testes: fila drenável, ordem dos segmentos, bloco final e fila vazia; testes de paridade verificam a ordem segura de encerramento. C# static checks, paridade IA e Test cue timeline passaram nos dois CIs.
- Progresso oficial do motor permanece 92/100. Restam 6 pontos de avaliação acústica em três gravações reais pt-BR autorizadas com referência independente e 2 pontos de aceite físico Windows/Holyrics/projeção. Não creditar esses pontos por CI sintético.
- Artefatos Principal: IDs `16031760579`, `16031037674`, `16030628182`. Artefatos Equipe: IDs `16031188501`, `16031671190`, `16030784867`.
- A branch histórica `feature/ai-lyrics-sync-engine` ainda existe; está sem proteção e sem PR aberto. A exclusão não foi executada porque a conexão GitHub disponível não oferece ação de apagar branch. Não declarar exclusão.
- Próxima ação: teste acústico real no PC e aceite físico de projeção/Holyrics. Não alterar `main`, não fazer merge automático.


## 2026-12-07 — Estado após auditoria dos lotes

- HEAD Equipe: `bf25f77a3c15605b5ede2d5cff032595a017d8af`; CI #2512 / run `47754466323`: success nos dois jobs e três artefatos Equipe publicados (Windows, portable, installer).
- CI Principal correspondente: run `47753620010` / SHA `9910de3a5043d58224125aae61da57f3d134ca38`: success nos dois jobs e três artefatos Principal publicados.
- Commit `bf25f77` é documental em relação ao pai `d0691083cc323e2a8e0ad0e8350c9f685b899552`; sem alteração de código/XAML nesse commit.
- Achado aberto: botão IA no layout novo abre janela WPF separada criada em `MainWindow.AiQuickPanel.cs`, com tema azul-escuro. O teste de paridade atual só verifica presença estrutural e não assegura integração visual ao layout novo verde. Não marcar paridade visual completa antes da correção/decisão.
- Engine permanece 92/100; 6 pontos exigem três gravações pt-BR autorizadas com anotação independente; 2 pontos exigem teste físico Windows/áudio/projeção/Holyrics. Não simular resultados.
- Nenhuma alteração de código ou novo teste local foi feito nesta auditoria. Próximo passo: definir a apresentação visual correta do Assistente IA e adaptar a menor área possível nas duas variantes; em seguida executar CI das duas e prosseguir com os testes externos.
- Restrições: main intocada, sem merge automático, sem escopo Android/APK, ArteMica ou quizzes.

## 2026-12-07 — IA incorporada ao layout atual, controle remoto e métricas acústicas

- Branch desta variante: `feature/ai-sync-equipe-right`. Não alterar `main`, não fazer merge automático e não misturar projetos.
- Decisão visual confirmada pelo usuário: somente o layout novo; nenhum painel ou janela independente do layout antigo.
- Assistente IA convertido de janela auxiliar para área persistente dentro de WorkspaceTabs, com AiWorkspaceTab/AiWorkspaceHost. A preparação WhisperX e sua barra/status/cancelamento agora aparecem dentro da própria área IA; não há new Window no arquivo MainWindow.AiQuickPanel.cs.
- Equipe: navegação lateral direita preservada; botão IA Musical adicionado na barra existente e seleciona a aba IA.
- O painel usa recursos do tema atual (Accent, TextMuted, Brush_071A3B, Brush_020A18 e Brush_245B88) com fallback seguro. Geometrias-base e organização das outras abas foram preservadas.
- Controle remoto: a aba IA do celular envia aiopen; o desktop seleciona o espaço IA integrado. A página informa que o assistente abre dentro do layout atual. O teste Playwright verifica a aba e o envio do comando.
- Revisão acústica: o score CTC por palavra agora é preservado pelo runner CSV e pelo conversor JSON. O avaliador reporta distribuição global/por ocorrência e a tela de revisão exibe CTC por palavra, mediana e scores ausentes/baixos. O CTC é diagnóstico não calibrado; não é gate automático.
- Testes adicionados: assets/ícone ICO/PNG/splash/worker WhisperX; validação do publish Windows; scores CTC, valores ausentes, faixa [0,1], isolamento de occurrence_id/layer; proibição de janela IA separada; teste de abertura pelo celular.
- Pesquisa de tecnologias registrada em docs/AI_SINGING_ALIGNMENT_TECH_RESEARCH.md: turbo-lyrics como primeiro candidato de shadow benchmark pt-BR; w2v-bert-2.0-music-lyrics-ctc como auxiliar experimental de VAD/onsets; Singhouse como referência de fusão CTC; modelos Echora excluídos por idioma/licença. Nenhum candidato externo foi ativado como padrão.
- CIs #2558/#2560: todos os testes de nuvem passaram, mas o publish Windows falhou por falta de ponto e vírgula no retorno de aiopen. Correção aplicada no código e proteção adicionada ao teste de paridade.
- CIs de correção: Equipe run #2562 / 47758658604; Principal run #2564 / 47758669346. No registro deste lote, a validação de nuvem está em execução; build Windows/artefatos ainda aguardam conclusão. Não declarar sucesso antes do status final.
- Pontuação oficial do motor IA permanece 92/100 (92%). Não atribuir pontos acústicos sem três gravações pt-BR autorizadas com referência independente, nem pontos físicos sem teste Windows/Holyrics.
- Próximas ações: concluir os dois CIs, corrigir falhas concretas, conferir os seis artefatos e hashes, depois executar benchmark com áudio real e aceite físico. Sem áudio autorizado e acesso ao PC/Holyrics, esses gates continuam pendentes.
## 2026-12-07 — correção de namespace WPF e CI de confirmação (feature/ai-sync-equipe-right)
- Alias explícito adicionado: `using Brush = System.Windows.Media.Brush;` no painel IA, evitando ambiguidade com `System.Drawing.Brush`. Código: `5af13660acb5edea1722e99fd734c6bfecbbec6c`.
- Proteção de paridade exige esse alias e verifica o retorno completo do comando remoto `aiopen`. Commit de teste/HEAD de código: `f3e15cca8be38746e54ab2069296c31d5ce0c088`.
- CI 2567 / 47759046166: jobs de nuvem em execução na última consulta. C# static checks, paridade IA, integridade de assets e testes do avaliador passaram; Playwright mobile ainda estava em execução. Build Windows e artefatos ainda não confirmados.
- O CI anterior #2562 identificou a ambiguidade Brush depois da correção do ponto e vírgula; esta alteração é a correção correspondente. Não considerar os pacotes anteriores como aprovados.
- Progresso oficial permanece 92/100. A avaliação acústica pt-BR e o aceite físico continuam sem evidência.

## 2026-12-07 — CI #2567 concluído e artefatos Windows publicados
- Branch: `feature/ai-sync-equipe-right` (Equipe — navegação à direita).
- Run GitHub Actions: 47759046166 — https://github.com/jabesguitar/Lyravoxen/actions/runs/47759046166
- HEAD de código validado: `f3e15cca8be38746e54ab2069296c31d5ce0c088`.
- Resultado final: jobs `cloud-worker-tests` e `build` concluídos com `success`.
- Testes de nuvem concluídos: protocolo de continuidade, testes offline, Help coverage, C# static checks, paridade do layout IA, integridade de assets/worker, testes do avaliador WhisperX/CTC, Cloudflare Worker, formulário público e teste mobile remoto.
- Build concluído: geração de ícone/splash, restore, compilação .NET e motor nativo, verificação dos recursos publicados e payload do worker IA, cue timeline, ZIP portable e instalador Inno Setup. Os três uploads foram concluídos.
- Artefatos publicados (não expirados na consulta de 2026-12-07; expiração indicada pelo GitHub: 2027-03-07):
- Lyravoxen-Equipe-Windows-x64 — artifact ID 16033756037 — sha256:e868d0f87745467c735ce51bb0fc5389c4f6599daaca2dfce8457d1f6dd5f207
- Lyravoxen-Equipe-Installer-Windows-x64 — artifact ID 16033722173 — sha256:3858999ccffd709c5bda760d59d27fec79b720d21812ea59d9b9012b6125eae8
- Lyravoxen-Equipe-Windows-x64-portable — artifact ID 16033970465 — sha256:02c71cb81fbb82f81edd9fbf0cc44a79e68512b5d7b7f3f79cc90a70b733a1b7
- Escopo visual mantido: somente o workspace IA embutido no layout atual; nenhuma janela Assistente IA separada. Principal conserva navegação à esquerda; Equipe conserva navegação à direita.
- Histórico de correções que levou ao verde: (1) ponto e vírgula no retorno remoto `aiopen`; (2) alias `using Brush = System.Windows.Media.Brush;` para eliminar ambiguidade WPF/System.Drawing. Os testes de paridade impedem regressão para a janela antiga.
- **Limite da validação:** CI e artefatos aprovados não equivalem a precisão acústica validada em gravações reais nem a aceite físico no Windows/Holyrics. Progresso oficial do motor permanece **92/100**. Os 6 pontos acústicos dependem de pelo menos três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas; os 2 pontos finais dependem do teste físico com áudio real, pausa/retomada/seek, troca de faixa, projeção palavra a palavra e integração/contingência Holyrics.
- Próxima etapa: obter os três conjuntos de áudio/letra/anotação, executar benchmark reprodutível e comparar WhisperX com candidatos em shadow mode (sem trocar o padrão de produção); em seguida fazer aceite físico no PC Windows/Holyrics. Não ativar turbo-lyrics ou qualquer modelo externo como padrão sem validação pt-BR, recursos e licenças.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR criado por este lote.


## 2026-12-07 — lote de telemetria por fase WhisperX (CI #2574)
- Branch: `feature/ai-sync-equipe-right`; HEAD de código do lote completo: `3ce680fca4e8c281ebce2893ee597fe8a95faceb`.
- Alterações espelhadas nas duas variantes: `align.py` mede importação, carregamento de áudio, carregamento do modelo, alinhamento e pós-processamento; `worker_total_seconds` preserva o tempo total. `run_validation_batch.py` valida tempos finitos/não negativos e registra os tempos no resumo por execução. Campos ausentes permanecem null, nunca zero.
- Testes determinísticos ampliados para arredondamento, preservação, ausência e rejeição de valores negativos/NaN/infinito/não numéricos. Os arquivos Python compartilhados possuem os mesmos blobs nas duas branches.
- CI cloud: run 47790617774 (#2574) — job `cloud-worker-tests` concluído com `success`, incluindo C# static, paridade IA, assets/worker, teste WhisperX evaluator/CTC (com os novos testes), Cloudflare Worker, formulário e página remota mobile. Job `build` está em andamento; Build, verificação de assets/worker, cue timeline e ZIP portable passaram; upload Windows x64 e portable passaram; Inno Setup instalado; compilação do instalador está em andamento e upload do instalador ainda pendente. Artefatos já publicados: Windows x64 ID 16045684616 SHA-256 23c1b4d27335babcc4d2085594b76fd0a1c57cedaa72f74a006d6e6607c43aa3; portable ID 16047181991 SHA-256 6f93bf8404fa91af80b15d7853a0e92cd263ab421a5e657bdc655f5a479baeae. Não declarar job completo até upload do instalador e status terminal do run.
- Os commits de código/teste não alteram o layout: Principal continua com navegação à esquerda; Equipe continua com navegação à direita. Assistente IA permanece embutido no workspace novo, sem janela antiga separada.
- O progresso ponderado permanece **92/100**. Instrumentação de desempenho e CI não comprovam precisão musical. Permanecem 6 pontos condicionados a três gravações cantadas pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas; e 2 pontos condicionados ao aceite físico Windows/Holyrics.
- Próxima ação: concluir os runs finais, registrar os três artefatos e hashes por variante, depois executar o lote offline com três áudios reais e as duas repetições por faixa. Manter resultados/áudios/letras fora do Git.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Complemento — CI #2574 Equipe finalizado (2026-12-07)
- Run 47790617774: `cloud-worker-tests` e `build` completed/success. HEAD de código validado: `3ce680fca4e8c281ebce2893ee597fe8a95faceb`.
- Todos os passos do build passaram: Restore, Build native adblock engine, Build, Verify published assets and AI worker payload, cue timeline, portable ZIP, upload Windows x64, upload portable, instalação Inno Setup, build installer e upload installer.
- Artefatos publicados, não expirados na consulta:
  - Lyravoxen-Equipe-Windows-x64 — ID 16045684616 — sha256:23c1b4d27335babcc4d2085594b76fd0a1c57cedaa72f74a006d6e6607c43aa3
  - Lyravoxen-Equipe-Windows-x64-portable — ID 16047181991 — sha256:6f93bf8404fa91af80b15d7853a0e92cd263ab421a5e657bdc655f5a479baeae
  - Lyravoxen-Equipe-Installer-Windows-x64 — ID 16045934141 — sha256:6457d34b4117b2d55a09ee4ea1c551ee435102d396fc0e6ce4de694f6226dc1d
- O novo lote de telemetria por fase foi incluído nesse build. A validação de nuvem confirmou os testes de diagnóstico WhisperX/CTC e os testes novos de tempos por fase.
- Limite inalterado: build aprovado não valida precisão em canto real nem aceite físico Windows/Holyrics. Motor segue 92/100 até fechar os gates acústico e físico.


## Atualização 2026-12-07 — telemetria estatística WhisperX e CIs recentes
- Os arquivos compartilhados `tools/whisperx-aligner/run_validation_batch.py`, `tests/whisperx_evaluator_tests.py` e `tools/whisperx-aligner/align.py` foram conferidos nas duas branches e possuem blobs idênticos. O runner agora agrega min/mediana/P95/máximo de cada fase globalmente e por gravação; campos null são contados como ausentes, nunca como zero. O resumo vazio não inventa gravações nem estatísticas.
- Testes determinísticos cobrem distribuição global/por caso, P95, ausências e lote vazio.
- Equipe HEAD de código/testes atual: `d13bac184779d1de3301e020a303ced18536fa65`. CI #2578 / run 47837330656 terminou com cloud e build em `success`; link https://github.com/jabesguitar/Lyravoxen/actions/runs/47837330656.
- Artefatos não expirados do #2578:
  - Lyravoxen-Equipe-Windows-x64 — ID 16066828047 — sha256:c3b3d670096ddcc80b06daca724b92545d36a0b83a79acc5e461401a67c3b102
  - Lyravoxen-Equipe-Windows-x64-portable — ID 16066768071 — sha256:9aa51c90c94d9e9f2a1a4c5b3ccdefb7ae17beb400d8de5a338f7f9e3ca8cac6
  - Lyravoxen-Equipe-Installer-Windows-x64 — ID 16068720418 — sha256:a1185e199d27483a22ecbaa2dbe87a7377dc3b0bccc77583e33a4aaf0667cc12
- CI #2579 / run 47838503426 foi iniciado após o teste adicional de lote vazio. Cloud-worker-tests passou em todos os passos (incluindo mobile remoto); job build está em andamento. Não declarar #2579 completo até build e três uploads terminarem.
- O CI #2577 Principal e #2578 Equipe já verificaram o código de telemetria e compilaram as duas variantes. A alteração mais recente do teste de lote vazio na Equipe está sob validação adicional no #2579.
- Progresso do motor permanece **92/100**. Métricas de tempo, testes sintéticos e CI não provam precisão acústica em canto real. Permanecem os 6 pontos dependentes de três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas, e os 2 pontos de aceite físico Windows/Holyrics.
- O setup de IA de canto já está integrado no aplicativo: Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. A preparação inicial requer internet e espaço em disco; depois o modelo deve ser verificado offline. O teste acústico ainda depende dos arquivos reais autorizados.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Fechamento do lote de telemetria estatística — 2026-12-07
- Os três arquivos comuns do worker/testes estão com blobs idênticos nas duas variantes: `align.py`, `run_validation_batch.py`, `whisperx_evaluator_tests.py`.
- O resumo estatístico global e por caso calcula mínimo, mediana, P95 e máximo; ausências ficam null e são contadas explicitamente. O teste adicional de lote vazio confirma que não são inventados casos nem valores estatísticos.
- A suíte de nuvem e o build validaram a telemetria por fase, agregação de distribuição, casos ausentes e lote vazio na Equipe #2579 e na Principal #2577; a Principal recebeu a mesma cobertura de teste no commit de espelhamento e está em novo CI #2580.
- Motor IA permanece 92/100; CI, build e dados sintéticos não substituem a validação de canto real nem o aceite físico Windows/Holyrics.
- O registro de decisões `docs/AI_ENGINE_DECISION_REGISTER.md` consolida decisões aprovadas, requisitos antigos do Windows, ideias experimentais, propostas não aprovadas e itens que não devem ser reintroduzidos sem autorização.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.

### CI Principal #2577 — run 47837322878 — sucesso
- HEAD validado: `36bb805d706fb0757bdba72d6d40cdbdddbd11f6`. Jobs cloud-worker-tests e build: success.
- Lyravoxen-Principal-Windows-x64 — ID 16066763097 — sha256:805eeddf2f4ddc0c335f68ec4bd08f7ec37f28d30f35ba226161cd3f19cb7185
- Lyravoxen-Principal-Windows-x64-portable — ID 16068925764 — sha256:c21e6dfec8c634de98d71812b2141d5e2e27b3576d8f52d74cf75333e8e43d1b
- Lyravoxen-Principal-Installer-Windows-x64 — ID 16068630605 — sha256:38f58250cf2f648e416c879b2014215ac5b4007bad77409a504c69ef03798272

### CI Equipe #2579 — run 47838503426 — sucesso
- HEAD validado: `d13bac184779d1de3301e020a303ced18536fa65`. Jobs cloud-worker-tests e build: success.
- Lyravoxen-Equipe-Windows-x64 — ID 16067979486 — sha256:56d9c2d990c1a1bdd8214466688bef06c49983a0dbf944dd7a5ba6e55173127a
- Lyravoxen-Equipe-Windows-x64-portable — ID 16067198908 — sha256:1c85b006abd4990b36cadccf03f51dcabe403fc82a4108a21442e93638312a49
- Lyravoxen-Equipe-Installer-Windows-x64 — ID 16068781282 — sha256:c291864a98da49cf8cdb40cfed7a868dac32ef63dc8e10355206e1e9e00dbb33

### HEAD atual e CI adicional
- Branch desta documentação: `feature/ai-sync-equipe-right`; HEAD de código/testes atual: `d13bac184779d1de3301e020a303ced18536fa65`.
- A Principal espelhou o teste adicional de lote vazio para manter os arquivos de teste idênticos. CI #2580 / run 47839545917 está em andamento; não declarar concluído até a suíte e o build terminarem.


## Resultado final da validação estatística e publicação — 2026-12-07
- Branch: `feature/ai-sync-equipe-right`; HEAD de código/testes: `d13bac184779d1de3301e020a303ced18536fa65`.
- CI #2579 / run 47838503426: `cloud-worker-tests=success` e `build=success`. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47838503426.
- Os testes incluem validação de tempos por fase, agregação global e por gravação (min/mediana/P95/máximo), contabilização explícita de null e caso de batch vazio sem fabricar valores. Os três arquivos Python comuns (`align.py`, `run_validation_batch.py`, `whisperx_evaluator_tests.py`) possuem blobs idênticos nas duas branches.
- Artefatos publicados e não expirados:
  - Lyravoxen-Equipe-Windows-x64 — ID 16067979486 — sha256:56d9c2d990c1a1bdd8214466688bef06c49983a0dbf944dd7a5ba6e55173127a
  - Lyravoxen-Equipe-Windows-x64-portable — ID 16067198908 — sha256:1c85b006abd4990b36cadccf03f51dcabe403fc82a4108a21442e93638312a49
  - Lyravoxen-Equipe-Installer-Windows-x64 — ID 16068781282 — sha256:c291864a98da49cf8cdb40cfed7a868dac32ef63dc8e10355206e1e9e00dbb33
- Ambos os layouts passaram em cloud CI e build Windows após a cobertura adicional de estatísticas: Principal #2580 e Equipe #2579. Nenhum layout antigo foi reintroduzido; o Assistente IA continua integrado ao workspace atual.
- O setup de preparação de canto permanece integrado no app: Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. Primeira preparação requer internet e espaço em disco; execução de validação posterior exige modelo offline verificado.
- Progresso oficial do motor IA permanece **92/100**. Os 6 pontos acústicos continuam condicionados a três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas. Os 2 pontos finais dependem de aceite físico no Windows/Holyrics. CI/build não substituem esses testes.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Retomada da auditoria — 2026-12-07 — A1/A2 + controle Windows

Estado consultado pelo conector GitHub na branch `feature/ai-sync-equipe-right`. Nenhuma implementação funcional foi alterada nesta etapa.

### Evidências atuais
- Branches oficiais: `feature/ai-sync-original-left` (Principal) e `feature/ai-sync-equipe-right` (Equipe); preservar seus layouts sem cópia de XAML entre branches.
- CIs anteriores do HEAD funcional consultado: Principal #2580 / run 47839545917 / SHA 86952f5c4a9365e818032fb7919516a4946cecd0 — sucesso; Equipe #2579 / run 47838503426 / SHA d13bac184779d1de3301e020a303ced18536fa65 — sucesso. Esses CIs são anteriores a esta retomada e não validam as próximas alterações.
- `MainWindow.xaml.cs` tem uma rota que, quando `preparedLyricsPreview.SourceVideoId` difere do `videoId` atual e a disponibilidade é `Library`, seleciona a ficha com cues de outra gravação e chama `CreateEquivalentSavedPlaybackSnapshot`, tornando os cues ativos na reprodução atual. Esse atalho precisa ser bloqueado por padrão. Correspondências de outra gravação devem aparecer somente como candidatas `NeedsReview`; preservar fonte, cues e perfis validados.
- `MainWindow.Requests.cs` nas duas variantes ainda cria janela com `ScrollViewer` externo e `StackPanel` interno. `RefreshRequestsWindow()` limpa e recria todos os filhos sem preservar offset nem foco. A rolagem estrutural existe, mas a estabilidade da posição após refresh não está implementada; comportamento visual físico ainda precisa ser testado.
- O botão `Baixar offline`, associação do caminho/VideoId/formato/expiração, importação para a pasta Pedidos e preparação da próxima faixa continuam presentes. `PrepareRequestAsNext` evita casar uma cópia de outro vídeo só pelo título. Não alterar essas ações/dados durante correção de scroll.
- A reprodução offline já aplica posição explícita/salva e usa o valor de `OfflineVolumeSlider`. O failover YouTube→offline captura `GetPlaybackSeconds()` e chama `PlayLocalAudio(... preserveProjection: true)`; ainda é necessário auditar a volta offline→YouTube e a sincronização do volume entre os dois players. Não declarar essa continuidade validada sem teste em PC.
- O Assistente IA é uma aba embutida em `AiWorkspaceHost`, com pesquisa offline e online; a regra é manter esse workspace. Não restaurar janela/layout antigo.
- `WhisperDiagnostics.CreateFactory` chama `WhisperFactory.FromPath` (Whisper.NET nativo) e o diagnóstico só reporta AVX, ausência de verificação explícita AVX2/ISA e CRT. Isso é distinto do worker Python WhisperX. Próxima auditoria deve mapear pacotes nativos publicados, ISA e fallback CPU compatível sem AVX2 antes de mudar runtime.
- A preparação atual `AiPreparationCoordinator` faz descoberta/cache/perfis por VideoId e não é forced aligner. WhisperX alignment recebe referência textual; ASR cantado precisa continuar etapa separada.

### Plano A1/A2 e lotes seguintes
1. Bloquear herança automática de cues quando `SourceVideoId != videoId`; guardar candidato separado para revisão; preservar exact-ID e cues manuais.
2. Confirmar restauração por VideoId exato da timeline arquivada e uma fonte única de timeline consumida por Ao Vivo, Pedidos e Próxima Música.
3. Corrigir rolagem/foco de Pedidos sem tocar nas rotinas de download/offline/recebimento; adicionar teste de regressão e espelhar a correção nas duas variantes.
4. Auditar transições online/offline nos dois sentidos, persistência de posição/volume, pause/resume/seek e projeção Holyrics; manter o player atual sem interrupção ao preparar a próxima.
5. Diagnosticar Whisper.NET CPU/ISA e WhisperX Python em separado; avaliar fallback sem AVX2; manter turbo-lyrics/turbo-roformer em shadow mode.
6. Incluir controle Windows/controle remoto do aplicativo no escopo dos testes de regressão, sem misturar o APK/DeX.

### Métricas e limitações
- Progresso funcional oficial permanece 92/100. Nenhum ponto novo é concedido nesta atualização documental; os 6 pontos acústicos exigem validação real em três gravações pt-BR autorizadas com anotação independente/adjudicação, e os 2 restantes exigem teste físico Windows/Holyrics.
- Nenhuma build/CI foi iniciada nesta conversa até este registro. Nenhuma sincronização, scroll, failover, controle remoto ou execução física foi declarada aprovada.
- Regras preservadas: `main` não tocada; sem merge; sem Android/APK/DeX/ArteMica/quizzes; layouts Principal/Equipe separados; não liberar instalador como solução concluída até teste físico.

### Próximo passo exato
Continuar A1/A2 no código existente, primeiro removendo aplicação automática da timeline de VideoId diferente e cobrindo-a por teste automatizado; depois tratar scroll Pedidos e auditoria do failover/volume. Antes de qualquer alteração funcional, confirmar os HEADs e atualizar este registro novamente.


## Atualização de implementação A1/A2 e Pedidos — 2026-12-07

- Principal: proteção de identidade implementada em `MainWindow.xaml.cs` no commit inicial `4289336195ca875d797dfa7f162448105cceb20c`; teste de identidade em `tests/Lyravoxen.TimelineTests/Program.cs` no commit `baa6f9fa7b66e0907a5ff8235c2d66b97edd08b1`; estabilização do viewport e foco de Pedidos em `MainWindow.Requests.cs` no commit atual após portagem `90b3af0fe6e89f46f8504947c15905d71403fcac`.
- Equipe: proteção de identidade `e04f025df2301473641a103a5c24bd4db85a1df7`; teste `01db8a4c65a643e691163ab74652822391a8426a`; viewport/foco Pedidos atual `13ac09a01598b544c70623de3d1687fde6bd37ad`.
- A aplicação automática de timeline oriunda de outro `SourceVideoId` foi removida; a origem fica registrada como candidata, a timeline não é copiada para a reprodução ativa e a ficha original permanece intacta. A candidata ainda precisa de fluxo visual de revisão/aprovação apropriado; não considerar A1/A2 concluído.
- Pedidos agora mantém `ScrollViewer` de referência e captura offset/foco antes de reconstruir o conteúdo em prioridade Background. A função de encontrar/restaurar controle tenta localizar a ação de preparar a faixa pelo `RequestId`. Botão Baixar offline, pasta/arquivo, associação de VideoId, data de expiração e PrepareNext continuam presentes no código.
- Testes do código atual: Principal run #2587 / 47867010179 em execução; Equipe run #2588 / 47867022552 pendente. Não afirmar compilação/testes verdes antes do resultado terminal. Runs anteriores #2581/#2583 foram cancelados devido a pushes sequenciais; não contam como validação.
- Não houve execução de interface no PC, gravação cantada real, confirmação física de scroll, teste online/offline ida e volta com volume/posição, nem teste Holyrics nesta etapa. Não declarar nenhuma dessas aprovações.
- Progresso ponderado permanece 92/100. Nenhum ponto acrescido: falta validar automatizada/CI, 6 pts de evidência acústica real independente e 2 pts de aceite físico.
- Whisper.NET ainda chama `WhisperFactory.FromPath`; diagnóstico mostra AVX e existência da DLL mas não diagnostica ISA exigida, AVX2 nem biblioteca alternativa. WhisperX Python segue separado; não alterar ainda os binários sem mapear pacote nativo/CI.
- Próximos lotes: finalizar CI A1/scroll; adicionar apresentação visual NeedsReview sem ativação automática; consolidar cue timeline compartilhada exata por VideoId nas três abas; mapear persistência da posição e volume em cada transição Youtube↔offline; mapear e corrigir Whisper.NET CPU sem AVX2 com testes; confirmar Pesquisa IA embutida; auditar controle remoto/controle do aplicativo Windows; executar a suíte completa e builds em ambas as variantes.



## Continuidade — auditoria A1/A2, Pedidos, failover e controle Windows — 2026-12-07

### Estado exato desta rodada
- Variante: **Equipe**.
- Branch: `feature/ai-sync-equipe-right`.
- HEAD consultado no GitHub: `28d63a83937b98aadc30fb7541e604f1947147a0`.
- CI associado ao HEAD: #2607 / 47869768944. Última consulta nesta gravação: `in_progress`; não declarar workflow completo nem build Windows verde até resultado terminal.
- Progresso ponderado oficial permanece **92/100**. Nenhum ponto adicional foi atribuído: CI e commits não substituem os critérios de aceitação acústica (6 pts) ou a validação física Windows/Holyrics (2 pts).

### Implementações desta rodada
1. **Identidade A1 — proteção de gravações diferentes.** A busca por metadados continua capaz de localizar uma possível ficha salva, mas deixa de converter automaticamente essa ficha em `LyricsAvailability.Library` quando o `SourceVideoId` é diferente do `VideoId` que está sendo tocado. Não copia cues/timeline de outra gravação para a reprodução. A ficha de origem permanece preservada; a correspondência por ID exato continua elegível para recuperação. A candidata está identificada no log e exige fluxo explícito de revisão; a apresentação/aprovação visual ainda precisa ser concluída.
2. **Pedidos — viewport e foco.** A janela mantém referência ao `ScrollViewer`, captura offset e ação em foco, reconstrói após o refresh, espera o layout (`DispatcherPriority.Loaded`) e restaura posição/foco. Eventos de atualização ocorridos durante o refresh são coalescidos e processados em seguida. Os handlers de baixar offline, importar arquivo, preparar próxima faixa, remover pedido, links, bloqueio e configurações foram preservados.
3. **Offline/online — posição e volume.** O caminho de posição já existente permanece nas duas direções. A Principal recebeu a integração de volume que já existia parcialmente na Equipe: leitura de volume enviado pelo player YouTube, compartilhamento com slider/player local, inicialização do player que retoma online com o volume atual e restauração de volume na confirmação de retorno. Isso é uma implementação no código; não é evidência de teste físico com queda/restauração real de rede.
4. **Controle Windows/Liravox remoto.** O controle remoto já aceita `seek`, volume e mute durante reprodução offline; o seek atualiza `LocalAudioPlayer.Position` e persiste a posição, e volume/mute atualizam slider e estado compartilhado. O caminho remoto YouTube permanece existente.
5. **Workspace IA.** Mantido dentro do layout atual em `AiWorkspaceHost`; pesquisa offline e pesquisa externa continuam separadas. Nenhuma janela ou layout antigo foi reintroduzido.
6. **Whisper.** O projeto já referencia `Whisper.net.Runtime.NoAvx` 1.9.1 junto de `Whisper.net` 1.9.1. Diagnóstico de ISA/runtime e verificação de DLL nativa publicada ainda pendentes. Whisper.NET nativo e WhisperX Python continuam motores distintos; ASR musical e forced alignment ainda devem ser tratados como etapas separadas.

### Verificações CI já observadas
- Em execuções anteriores, ambos os workflows passaram por continuidade, teste offline, Help, C# lint, paridade IA, integridade de assets, diagnóstico WhisperX e Worker; execuções foram canceladas antes dos passos Playwright devido a pushes subsequentes.
- Equipe #2606 falhou por expectativa estática de volume no arquivo errado; a asserção foi corrigida e o HEAD atual está em #2607.
- Principal #2604 passou por continuidade, offline, Help, C# lint, IA parity, asset integrity, WhisperX diagnostics e Worker; estava em instalação Playwright na última consulta.
- Equipe #2607 estava na fase de teste offline ao ser consultada. Aguardar os resultados finais antes de qualquer declaração.
- O build Windows só inicia depois de toda a suíte Linux verde. CI Windows não substitui execução no PC real.

### Pendências obrigatórias / próximo lote
1. Finalizar os CIs atuais #2604 e #2607; corrigir qualquer falha somente depois de ler o log e evitar pushes sequenciais que cancelem workflow.
2. Concluir a visualização/revisão da candidata de sincronização de gravação diferente, mantendo bloqueio de aplicação automática.
3. Confirmar restauração por `VideoId` exato e a timeline compartilhada única no Ao Vivo, Pedidos e Próxima Música.
4. Auditar e executar em PC os cenários offline: download de Pedidos, queda de internet, mesmo segundo e volume, retomada de YouTube, seek, pause/resume, troca de faixa e não interrupção da música atual durante preparação.
5. Testar scroll/foco da janela Pedidos durante chegada/remoção de pedidos, com várias linhas e atualização contínua, sem alterar a função Baixar offline.
6. Testar controle Liravox remoto enquanto toca YouTube e arquivo offline; validar volume, mute, seek e persistência.
7. Fechar diagnóstico Whisper.NET: CPU com AVX sem AVX2; confirmar DLLs nativas empacotadas e seleção Runtime.NoAvx em publish Windows; manter WhisperX Python separado.
8. Auditar ASR cantado, forced alignment, perfis NeedsReview/Validated, turbo-lyrics e turbo-roformer em shadow mode; não validar perfis automaticamente.
9. Executar mesma faixa no Ao Vivo/Pedidos/Próxima Música e verificar projeção Holyrics.
10. Não liberar instalador como solução concluída até validação física no PC.

### Limites de declaração
- Sem evidência de execução física, não afirmar que scroll, failover real, volume ou Holyrics foram aprovados.
- Sem run terminal, não afirmar CI completo.
- Sem três gravações cantadas com anotação independente, manter os 6 pontos acústicos em aberto.
- Sem teste físico Windows/Holyrics, manter os 2 pontos finais em aberto.
- Não tocar `main`, não fazer merge, não misturar Android/APK/DeX/ArteMica/quizzes.

### Comando exato de retomada
Continuar Lyravoxen Windows a partir do HEAD atual desta branch — **não recomeçar**. Primeiro consultar os resultados dos CIs #2604 (Principal) e #2607 (Equipe) e o conteúdo de AGENTS.md, MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md e os documentos AI. Corrigir apenas falhas comprovadas, sem pushes em sequência que cancelem os workflows. Prosseguir com o fluxo visual NeedsReview para correspondências entre VideoIds diferentes, timeline única exata por VideoId nas três áreas, auditoria Whisper.NET Runtime.NoAvx vs WhisperX Python, ASR separado de forced alignment, shadow mode turbo-lyrics/turbo-roformer, Pedidos scroll/offline, failover posição+volume e controle remoto Liravox. Espelhar correções nas branches Principal e Equipe mantendo layouts separados. Atualizar documentação antes/depois. Não tocar main, não fazer merge, não misturar Android/APK/DeX/ArteMica/quizzes. Manter 92/100 até critérios ponderados validados e não liberar instalador antes do teste físico PC/Holyrics.


## Retomada A1 — correção após CI #2618 (2026-12-07)
- Principal: HEAD de código \`40b4dcaa95b428f1e9d298257fe825d7735f0837\` (docs avançaram separadamente); CI #2617 compilou, mas falhou no teste de timeline por fixture sem \`CueCount=2\`.
- Equipe: HEAD \`06783487a8acb96790d74614ab2b96ce0c8336de\`; CI #2618 compilou, mas falhou no mesmo fixture sem \`CueCount=2\`.
- Próximo lote: corrigir os dois fixtures; mostrar \`SyncReviewMessage\` no status do Ao Vivo; impedir confirmação remota para identidade exata; atualizar Ajuda e testar NeedsReview/autoSync no controle remoto.
- Não liberar instalador antes de CI completo e teste físico Windows. Não tocar \`main\`, não fazer merge, não misturar layouts.
- Progresso oficial: **92/100**.


## Retomada — prioridade regressão Pedidos / preservar baseline pré-IA (2026-12-07)
- Diretriz reafirmada pelo usuário: funcionalidades que já estavam aprovadas antes da IA devem continuar como antes. IA é adição; não reescrever/reduzir o produto existente. O único problema funcional que se pretende resolver estruturalmente é sincronização de letras em versões sem cues.
- Lote atual: corrigir fixture duplicado \`CueCount\` (CI Equipe #2624 CS1912), validar harness remoto, diagnosticar rolagem/foco da janela Pedidos e reduzir moderadamente a janela (não a fonte), mantendo ações e conteúdo.
- A janela Pedidos atual é criada em \`MainWindow.Requests.cs\` (920x760, min 720x560), com ScrollViewer vertical; refresh reconstrói toda a árvore e tenta restaurar offset/foco. Investigar se o rebuild/atualizações assíncronas causam perda de interação.
- HEADs no início do lote: Principal \`86b8b2d327c2a0ee4add8bc8613749280f155ed3\`; Equipe \`cdd0559b7f449b61b9f3e5b4758fb2186017101b\`. Não tocar \`main\`, não fazer merge, layouts separados.
- Próximo: corrigir o erro de compilação confirmado; testar scroll/foco com atualizações; atualizar Ajuda; executar CI completo nas duas variantes. Sem liberação antes de teste físico Windows/Holyrics.
- Progresso oficial permanece 92/100.


## Retomada após CI #2629/#2630 — próximo lote Pedidos (2026-12-07)
- Principal #2629 / run \`47878433491\`: completed/success, HEAD \`581966e8688f1c30808b7a48a6586d570bd16786\`. Artefatos Windows, portable e installer publicados com hashes registrados no histórico.
- Equipe #2630 / run \`47878459015\`: completed/success, HEAD \`ff74ad9bd45267dea7b9cec069e1cddf4169e449\`. Artefatos Windows, portable e installer publicados com hashes registrados no histórico.
- Os dois CIs passaram em cloud-worker-tests e build, inclusive Test cue timeline e mobile remote. Isso não substitui teste físico.
- Próximo lote já pré-registrado: reduzir discretamente a janela Pedidos de 920x760 para 860x680 (mínimo 680x500), manter todas as fontes/conteúdo/ações, reforçar rolagem com PreviewMouseWheel e foco; atualizar Ajuda e lint. Aplicar nas duas branches, sem alterar layout global.
- Depois do lote: CIs completos nas duas variantes; testar rolagem real com muitos pedidos, atualização assíncrona, foco, download offline e troca de faixa sem interromper música atual.
- Progresso oficial: 92/100; não pontuar sem evidência funcional ponderada. Não liberar até PC/Holyrics.


## Retomada oficial — A1 validado / A2 e B1 próximos (2026-12-07)

### Repositório e branches
- Repo: https://github.com/jabesguitar/Lyravoxen
- Principal: `feature/ai-sync-original-left` — HEAD funcional `581966e8688f1c30808b7a48a6586d570bd16786`.
- Equipe: `feature/ai-sync-equipe-right` — HEAD funcional `ff74ad9bd45267dea7b9cec069e1cddf4169e449`.
- Não tocar `main`; não fazer merge; manter layouts separados.

### Últimos CIs terminais
| Variante | CI | Run | Resultado |
|---|---:|---|---|
| Principal | #2629 | 47878433491 | SUCCESS |
| Equipe | #2630 | 47878459015 | SUCCESS |

Build Windows, asset verification, Test cue timeline, portable e installer concluídos. Artefatos e hashes registrados no histórico. Isso não substitui teste físico.

### A1 concluído em software
- Autoaplicação só com VideoId de origem idêntico ao destino.
- Catálogo sem SourceVideoId exato e ficha de outra gravação ficam NeedsReview.
- AiPreparationCoordinator marca cache/final como NeedsReview quando a identidade não é exata e define SourceVideoId em previews locais exatos.
- Confirmação manual salva ficha independente e preserva origem/perfis Validated.
- Testes de timeline e remote mobile passaram nas duas variantes.

### Próximas etapas
1. A2: provar que Ao Vivo, Pedidos e Próxima Música resolvem a mesma timeline exata por VideoId.
2. B1: verificar DLL Whisper.NET publicada/carregada, RuntimeOptions.LoadedLibrary e AVX/AVX2/FMA/F16C; avaliar compatibilidade Win10.
3. B2: separar Whisper.NET native ASR de WhisperX Python forced alignment; manter turbo-lyrics/turbo-roformer em shadow mode.
4. C1/C2: Pedidos/offline, scroll/foco, janela 860x680 (mín. 680x500), download/validade e failover posição/volume.
5. D1/D2: workspace IA novo, pesquisa externa/offline independentes.
6. E1: compilar/testar ambos e executar aceite físico Windows/Holyrics.

### Achado B1 pendente
- Whisper.NET 1.9.1 documenta Windows 11/Server 2022; risco para Windows 10.
- Whisper.NET 1.8.1 documenta Visual C++ 2019 e expõe `RuntimeOptions.LoadedLibrary`; avaliar 1.8.1 com runtimes CPU e NoAvx. Ainda não aplicado.
- Sem aceite físico; não liberar instalador como conclusão.

### Progresso
- **92/100**. Não aumentar sem evidência ponderada. Restam 6 pontos acústicos e 2 pontos físicos.


## Pré-registro B1 — auditoria de runtime Whisper.NET (2026-12-07 14:36 -03:00)

- Pedido do usuário: avançar em lotes sem recomeçar; preservar integralmente as funcionalidades anteriores à IA e manter a IA como camada adicional. A aba Pedidos não pode perder rolagem, atualização, foco, download offline ou preparação de música.
- Estado de entrada: A1 já validado automaticamente em Principal #2629 / run 47878433491 / HEAD 581966e8688f1c30808b7a48a6586d570bd16786 e Equipe #2630 / run 47878459015 / HEAD ff74ad9bd45267dea7b9cec069e1cddf4169e449. Os dois jobs de cada run terminaram SUCCESS e os artefatos Windows foram publicados. Testes físicos continuam pendentes.
- Pedido/decisão aprovada: prosseguir com B1 para verificar compatibilidade Windows 10/11 do Whisper.NET, runtime nativo efetivamente publicado/carregado, RuntimeOptions.LoadedLibrary, capacidades AVX/AVX2/FMA/F16C e smoke test do runtime CPU/NoAvx. Avaliar Whisper.NET 1.8.1 contra 1.9.1; não alterar versão/dependências sem evidência e sem CI das duas variantes.
- Escopo planejado: inspeção dos serviços de ASR, projeto Desktop, referências NuGet, publish e testes; eventual alteração mínima de diagnóstico/seleção de runtime somente após confirmação do contrato real da versão do pacote. Whisper.NET nativo permanece ASR; WhisperX Python permanece forced alignment separado. turbo-lyrics/turbo-roformer seguem shadow mode.
- Arquivos candidatos, ainda não autorizados a mudar sem confirmação técnica: src/Lyravoxen.Desktop/*.cs relacionado ao Whisper, src/Lyravoxen.Desktop/Lyravoxen.Desktop.csproj, testes diretamente relacionados e documentação B1. Preservar os dois XAMLs e todo layout aprovado.
- Não tocar main, não fazer merge, não misturar Android/DeX/ArteMica/quizzes. Espelhar qualquer mudança funcional aplicável nas duas branches, mantendo geometrias Principal esquerda e Equipe direita.
- Progresso ponderado permanece 92/100. Pesquisa, logging ou smoke test isolado não recebem pontos acústicos sem as três gravações pt-BR autorizadas e anotação humana independente.
- Próxima ação: mapear os arquivos reais e a API da versão usada, confirmar requisitos de SO/runtime e verificar DLLs no publish; depois decidir se existe correção mínima justificável. Não declarar teste físico Windows/Holyrics concluído.


## Pré-registro A2 — auditoria da timeline única entre Ao Vivo, Pedidos e Próxima Música (2026-12-07)

- Objetivo: provar por rastreamento de código e testes que as três entradas de reprodução convergem para a mesma timeline em memória, vinculada ao VideoId exato; nenhuma área pode aplicar cues de outra gravação sem NeedsReview/validação.
- Escopo: auditar LoadVideoAsync, preparação de Pedidos, preparação de Próxima Música, AiPreparationCoordinator, armazenamento permanente e projeção/timer; adicionar testes de regressão apenas se faltar cobertura demonstrável.
- Preservar player, layouts, XAMLs, comandos remotos, biblioteca offline, Holyrics e todos os comportamentos existentes. Não duplicar nem reconstruir o motor de timeline.
- Critério: demonstrar que o VideoId exato usa os cues da ficha exata; origem diferente fica candidata NeedsReview; confirmação manual salva ficha independente; após carregar a faixa, Ao Vivo/Próxima/Pedidos consomem a mesma lista ativa de cues, sem timeline paralela ou reset indevido.
- Não alterar main, não fazer merge, não misturar Android/DeX/ArteMica/quizzes. Progresso ponderado continua 92/100 até validação acústica e física.


## B1 — instrumentação do runtime Whisper em validação (2026-12-07)

- Implementado nas duas variantes: o diagnóstico existente agora informa RuntimeOptions.LoadedLibrary, versão gerenciada Whisper.net, Windows/arquitetura e AVX/AVX2/FMA/F16C; lista DLLs whisper.dll presentes no pacote. A tela Diagnóstico existente exibe os dados e a inicialização real de LiveAudioTranscriptionService registra o relatório em AppLog.
- O verificador asset_integrity agora exige os campos de diagnóstico e, durante publish, confirma que ao menos uma whisper.dll nativa foi empacotada. Isso verifica presença, não comprova sozinho o caminho da DLL carregada nem o funcionamento em hardware real.
- Commits Principal: de30132590a07ddfcde08d09a9cac64251bd688d (WhisperDiagnostics), 4efe599ab3b0d2b3e2d8c2064880c5c73248b96e (LiveAudioTranscriptionService), 774c3071bca196ef1725039d857a33ea1fa25a47 (MainWindow.Diagnostics), ed1c5bffc3f579a2f2b0df87d402cb27a0419c90 (asset_integrity).
- Commits Equipe: 571d7ddffa271415b500c781bff8ee2962a20ba9 (WhisperDiagnostics), a441a67a48c68be8e1d2c355969382dede477b31 (LiveAudioTranscriptionService), e18a13a943522d91d97dcd58d81788687671fbb6 (MainWindow.Diagnostics), 47d5d9fada1760a46dd1b64d056fc8f341c2418c (asset_integrity).
- CI Principal run 47881326865: cloud-worker-tests SUCCESS; build Windows ainda em andamento no passo Build native adblock engine. CI Equipe run 47881367327: todos os passos de cloud-worker-tests observados concluídos, mas estado terminal ainda não confirmado; build ainda não iniciado.
- Não foi alterada ainda a versão NuGet. Evidência externa: 1.9.1 declara Windows 11/Server 2022 como requisito tanto para CPU como NoAvx; 1.8.1 documenta Windows x86/x64 e Visual C++ 2019 sem aquele requisito mínimo explícito. Avaliar downgrade 1.8.1 + runtime CPU e NoAvx como candidato; ainda não aplicado nem validado.
- Progresso funcional permanece 92/100. Sem teste de áudio cantado real ou validação física, não creditar pontos acústicos/físicos.


## Pré-registro D1 — Ajuda e navegação geral do Assistente IA (2026-12-07)

- Pedido do usuário: o Assistente IA deve servir tanto para pesquisa/navegação geral quanto para pesquisa musical e preparação de letras/sincronização; atualizar a Ajuda e manter o controle remoto coerente.
- Auditoria do HEAD: MainWindow.AiQuickPanel.cs já tem biblioteca offline, seletor Offline/Híbrido/Online e WebView2 embutido, mas a busca online sempre acrescenta “música letra” ao termo e não há barra de endereço nem comandos voltar/avançar/atualizar. MainWindow.Help.cs não mapeia AiWorkspaceTab; a Ajuda dessa aba cai incorretamente em LiveHelp.
- Escopo mínimo planejado: oferecer dois escopos de busca (musical, preservando o comportamento atual por padrão; geral, sem sufixo musical), barra de endereço HTTP/HTTPS e controles de navegação dentro do WebView2 já existente; mapear AiWorkspaceTab para página AiHelp que documenta somente funções reais. Preservar o layout das outras abas e não substituir WebView2 nem criar dependência paga.
- Controle remoto: a aba IA atual envia aiopen e abre o assistente no desktop; não afirmar que o navegador completo é controlável pelo telefone. Documentar essa limitação e não alterar comandos remotos nesta etapa.
- Testes planejados: Help coverage, C# static, Playwright remoto sem regressões, build Windows e verificação de navegação/URL em testes apropriados. A validação física do WebView2 permanece necessária.
- Proposta técnica, ainda sujeita a revisão após inspeção: pesquisa musical como padrão para não quebrar o comportamento existente; modo geral explícito para pesquisas sem sufixo; navegação direta por URL válida. Nenhuma outra alteração visual será feita.
- Não alterar main, não fazer merge, não misturar Android/DeX/ArteMica/quizzes. Progresso ponderado permanece 92/100 até critérios funcionais/acústicos e físicos.


## Pré-registro A3 — importação em lote e corrida de atualização da janela Pedidos (2026-12-07)

- Pedido do usuário: corrigir travamento/rolagem da aba Pedidos; auditar atualização automática, chegada simultânea, preservação de foco, preparação IA, botões e download offline; manter fontes e registros recebidos.
- Achado confirmado no código: CloudTickAsync percorre cada mensagem e chama ImportMessageText; cada chamada faz Save, UpdateRequestsButton, RefreshRequestsWindow e PrecheckRequestLyrics. Em um lote com várias mensagens isso repete reconstrução e pré-verificação sobre a fila inteira, podendo gerar trabalho O(n²).
- Achado de corrida: callback DispatcherPriority.Loaded captura o ScrollViewer antigo e pode executar após fechamento/reabertura da janela, tentando localizar foco em _requestsPanel nulo ou pertencente a outra janela.
- Correção mínima planejada: permitir importação diferida sem efeitos de UI; no CloudTickAsync acumular os novos pedidos e, ao fim do lote, salvar/atualizar/refresh/precheck uma única vez; preservar importação de clipboard e POST individual com comportamento atual. No callback, confirmar identidade da janela/painel/scroll antes de restaurar offset/foco e limpar flags ao fechar.
- Testes planejados: C# static checks para batching, uma única chamada de precheck/refresh por lote e guard de janela; build Windows e testes do Worker/formulário/controle remoto. Teste físico de várias chegadas simultâneas e rolagem permanece pendente.
- Não reduzir fontes, não remover informações/ações, não alterar APIs do Worker, JSON, PIN, IP blocking, download offline ou fluxo de preparação de letra. Preservar janela 860×680 e geometrias dos dois layouts.
- Não alterar main, não fazer merge, não misturar Android/DeX/ArteMica/quizzes. Progresso ponderado permanece 92/100 até validação física/acústica.


## Pré-registro B1b — compatibilidade Windows 10/CPU antigo do Whisper.NET (2026-12-07)

- Evidência: a documentação NuGet do Whisper.NET 1.9.1 exige Windows 11/Windows Server 2022 e Visual C++ Redistributable 2022 tanto para runtime CPU quanto NoAvx. Isso conflita com o requisito do Lyravoxen Windows 10/11.
- A documentação NuGet 1.8.1 lista Windows x86/x64/ARM64 e Visual C++ Redistributable 2019, sem declarar o piso Windows 11. O runtime CPU exige AVX/AVX2/FMA/F16C; o runtime NoAvx é a alternativa para CPUs sem AVX. O loader 1.8.1 seleciona CPU antes de NoAvx por padrão.
- Alteração planejada, somente após a CI de diagnóstico atual: alinhar Whisper.net, Whisper.net.Runtime e Whisper.net.Runtime.NoAvx em 1.8.1 nas duas variantes. Não forçar backend; deixar o loader selecionar CPU otimizado ou NoAvx conforme suporte e DLL disponível.
- Teste de aceitação automática: restore/build/publish nas duas variantes, assert de referências e presença de DLL nativa no publish. Limite: CI Windows atual não substitui teste em Windows 10 real nem prova CPU sem AVX; o relatório do diagnóstico no computador deve confirmar RuntimeOptions.LoadedLibrary e módulos DLL carregados.
- Reversão: se API/restore/build/publish falhar, reverter somente os três PackageReferences ao conjunto anterior 1.9.1 e registrar o erro real; não mexer no motor ASR/WhisperX nem no layout.
- Não alterar main, não fazer merge, não misturar Android/DeX/ArteMica/quizzes. Progresso ponderado continua 92/100.


## B1 — correções de compilação do diagnóstico F16C (2026-12-07)

- Primeira CI de diagnóstico Principal #2642 / run 47881326865: cloud-worker-tests SUCCESS; build falhou com CS0103 porque .NET 8 não possui classe F16c. Correção: consultar F16C por CPUID.
- Segunda CI Principal #2643 / run 47882120456: cloud-worker-tests SUCCESS; build falhou com CS1061 porque X86Base.CpuId retorna tupla (Eax, Ebx, Ecx, Edx), não Vector128. Correção aplicada para usar X86Base.CpuId(1, 0).Ecx e testar bit 29.
- Correção CPUID Principal: WhisperDiagnostics commit 1abad2138899c00b2aae38a3dc9d099ddc05c15c; asset_integrity commit abdb8073dda7b4de309942e85d5c42e67fe6b1e3. Nova CI Principal run 47882947954 (run #2646) pendente no momento deste registro.
- Correção CPUID Equipe: WhisperDiagnostics commit 6415eb6225df5f51c120262a8edcc433355bdb91; asset_integrity commit 9450f5da59f906a621bae8331ed9c334b0f4620a. Nova CI Equipe run 47882972082 (run #2648) em execução; o run anterior 47882143675 foi cancelado por substituição do commit e não é uma falha de teste.
- O código também enumera Process.Modules para reportar caminhos de módulos whisper/ggml realmente carregados, além de DLLs candidatas no diretório runtimes. Ainda aguarda compilação e execução real no PC.
- Progresso ponderado não mudou: 92/100. Não creditar resultado acústico nem teste físico.


## A2 — achado de integração IA nas entradas de reprodução (2026-12-07)

- Comparação com a branch pré-IA feature/lyrics-structure-fast-sync: QueueLyricsCheck usava LyricsPreviewService.CheckAsync; na branch atual usa PrepareAiLyricsAsync com prioridade Request. Isso confirma que a IA foi integrada ao pré-check de Pedidos, mas pode aumentar o custo da preparação quando muitos pedidos chegam juntos.
- Achado adicional: em LoadVideoAsync, a faixa direta Ao Vivo (quando não vem de Próxima já preparada) ainda usa LyricsPreviewService.CheckAsync, enquanto Próxima/Pedidos usam o resolvedor PrepareAiLyricsAsync. As três entradas acabam usando a mesma timeline _cues após carregar, mas o caminho de descoberta/preparação IA não é uniforme.
- Próxima correção mínima planejada: direcionar o caminho direto de Ao Vivo ao resolvedor PrepareAiLyricsAsync com prioridade CurrentPlayback, mantendo o ramo preparado e a mesma lista ativa de cues. Não alterar identidade exata, NeedsReview/Validated, nem autoaplicar gravação diferente.
- Observação: a comparação demonstra diferença de código entre pré-IA e atual; não prova por si só que o uso da IA é a causa única do travamento de Pedidos. O batching A3 e limite de concorrência devem evitar rajadas excessivas sem desativar a camada IA.


## A3 — comparação com a referência pré-IA (2026-12-07)

- Comparação direta de MainWindow.Requests.cs entre feature/lyrics-structure-fast-sync e feature/ai-sync-original-left: o loop CloudTickAsync → ImportMessageText → Save/Update/Refresh/Precheck já era igual na branch pré-IA. Portanto, a repetição O(n²) é uma fragilidade preexistente, não uma regressão comprovadamente introduzida pela IA. A correção continua autorizada pelo pedido atual para suportar chegada simultânea sem travamento.
- Comparação de MainWindow.NextLyrics.cs: a branch pré-IA fazia QueueLyricsCheck com LyricsPreviewService.CheckAsync; a atual usa PrepareAiLyricsAsync com prioridade Request. Esse é o incremento de processamento diretamente associado à integração IA e deve permanecer, com concorrência/atualização controladas.
- A branch pré-IA é apenas referência comportamental; não copiar XAML nem restaurar seu layout. Manter integralmente os layouts novos das branches Principal/Equipe.


## B1 — diagnóstico CPUID compilado e Equipe publicada; B1b em andamento (2026-12-07)

- Equipe run #2648 / 47882972082 concluído SUCCESS: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos reais publicados e não expirados: Lyravoxen-Equipe-Installer-Windows-x64 ID 16088641888 (61.977.259 bytes); Lyravoxen-Equipe-Windows-x64-portable ID 16088379761 (86.896.205 bytes); Lyravoxen-Equipe-Windows-x64 ID 16088369725 (86.904.484 bytes).
- Essa CI compilou o diagnóstico CPUID com X86Base.CpuId(1, 0).Ecx e publicou a DLL Whisper; não prova execução em Windows 10 físico nem seleção correta em CPU sem AVX.
- B1b aplicado nas duas branches: Whisper.net, Whisper.net.Runtime e Whisper.net.Runtime.NoAvx alinhados em 1.8.1, para disponibilizar runtime CPU otimizado e fallback NoAvx sem o requisito Windows 11 declarado na versão 1.9.1. Teste asset_integrity verifica as três referências e o publish continua exigindo whisper.dll.
- Commits B1b Principal: csproj 4f3b994257ab0165aa24a4624d0134f1cd5b472c; teste 10979bfd476c472a08de6c66d57d7459b48d6220. CI Principal run 47884470505 (#2650) pendente.
- Commits B1b Equipe: csproj 2b981d4d8bb1dbb0f7d8ab8f78827599adf5de4f; teste 1c0ede2db2da5e9680b863d55bca4a8fdf2dbb1c. CI Equipe run 47884491798 (#2652) queued.
- Run Principal #2646 / 47882947954 (diagnóstico com 1.9.1) foi substituído pela execução de B1b antes de iniciar; não contar como aprovado nem como falha.
- Progresso ponderado permanece 92/100. Os artefatos Equipe #2648 são intermediários e não devem ser distribuídos como pacote final até B1b e demais lotes concluírem.


## B1b — Whisper.NET 1.8.1 validado por CI nas duas variantes (2026-12-07)

- Principal run #2650 / 47884470505: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos publicados, não expirados: Lyravoxen-Principal-Installer-Windows-x64 ID 16089327544 (62.496.935 bytes); Lyravoxen-Principal-Windows-x64-portable ID 16088869235 (87.939.129 bytes); Lyravoxen-Principal-Windows-x64 ID 16088812631 (87.937.824 bytes).
- Equipe run #2652 / 47884491798: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos publicados, não expirados: Lyravoxen-Equipe-Installer-Windows-x64 ID 16088527679 (62.517.605 bytes); Lyravoxen-Equipe-Windows-x64-portable ID 16090415393 (87.963.500 bytes); Lyravoxen-Equipe-Windows-x64 ID 16089203049 (87.963.909 bytes).
- As duas variantes compilaram com Whisper.net 1.8.1 + Runtime CPU 1.8.1 + Runtime.NoAvx 1.8.1. O publish passou pela verificação asset_integrity que exige DLL whisper.dll e referências alinhadas.
- Esses artefatos são builds de validação intermediária; não são ainda o conjunto final porque os lotes A2/A3/D1 permanecem pendentes. Não orientar o usuário a testar esta revisão antes da próxima CI consolidada.
- Limite da evidência: CI comprova restore/build/publish e presença da DLL; não comprova execução física do Whisper em Windows 10 nem seleção real de backend em CPU sem AVX/AVX2. Isso exige relatório de diagnóstico no computador.
- Progresso ponderado permanece 92/100; sem creditar validação acústica ou física.


## A2/A3 — implementação aplicada; CIs de regressão em execução (2026-12-07)

- A2: LoadVideoAsync agora direciona a reprodução direta Ao Vivo para PrepareAiLyricsAsync com prioridade CurrentPlayback; as entradas Próxima/Pedidos continuam usando o mesmo coordenador e convergem para a timeline ativa _cues. O AiPreparationCoordinator mantém _lookup padrão em LyricsPreviewService.CheckAsync e _onlineLookup em CheckOnlineAsync; portanto a busca local/online legada continua como camada de descoberta, com IA adicional e cache/single-flight. O teste estático antigo foi atualizado para validar ambos os contratos.
- A3: CloudTickAsync importa mensagens com deferUiRefresh=true; depois do lote, salva uma vez, atualiza o contador uma vez e agenda uma atualização/precheck coalescida. ImportMessageText mantém o comportamento imediato para outras origens. HandleSongRequestAsync também usa a agenda coalescida.
- A3: adicionada proteção para callback Loaded verificar identidade de Window/ScrollViewer/Panel antes de restaurar rolagem/foco; ao fechar, flags de refresh pendente/queued são limpas. Metadados de pedidos limitados a duas consultas simultâneas com SemaphoreSlim, sem bloquear o Dispatcher.
- Testes estáticos adicionados para caminho IA CurrentPlayback, preservação de CheckAsync/CheckOnlineAsync no coordenador, batching cloud, coalescing, callback obsoleto e limite de concorrência.
- Principal commits A2/A3: MainWindow.xaml.cs, MainWindow.Requests.cs e MainWindow.NextLyrics.cs foram atualizados em commits sequenciais imediatamente antes do teste estático; os SHAs individuais completos não foram expostos na resposta da ferramenta e não serão inventados. Último commit de código/teste confirmado: csharp_lint `dbdcc17d29520bd83b6f74f8ddf1d5a23fb05911`. CI Principal #2661 / run 47886581434 em execução.
- Equipe commits A2/A3: MainWindow.xaml.cs, MainWindow.Requests.cs e MainWindow.NextLyrics.cs foram atualizados em commits sequenciais equivalentes; os SHAs individuais completos não foram expostos na resposta da ferramenta e não serão inventados. Último commit de código/teste confirmado: csharp_lint `9deb5c2fcd9d4a9dc79f58495b469fc1fed6f1aa`. CI Equipe aguardando disparo/confirmação.
- O primeiro CI da Principal falhou somente porque o teste estático antigo exigia LyricsPreviewService.CheckAsync diretamente no MainWindow.xaml.cs. A inspeção confirmou que o coordenador IA chama CheckAsync/CheckOnlineAsync internamente. Teste corrigido para validar a camada correta; nenhuma funcionalidade foi removida.
- Progresso ponderado permanece 92/100 até CI verde, áudio real e aceite físico.


## A2/A3 — Equipe CI final aprovada; Principal em finalização (2026-12-07)

- Equipe run #2662 / 47886595274: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos não expirados: Lyravoxen-Equipe-Windows-x64 ID 16090672414 (87.964.354 bytes); Lyravoxen-Equipe-Installer-Windows-x64 ID 16089699339 (62.516.572 bytes); Lyravoxen-Equipe-Windows-x64-portable ID 16089228727 (87.964.782 bytes).
- Principal run #2661 / 47886581434: cloud-worker-tests SUCCESS; build ainda em execução no passo Upload portable package no momento do registro.
- A2/A3 continuam sem teste físico de rolagem com rajada de pedidos, execução acústica e confirmação no Holyrics. Não creditar progresso ponderado ainda.


## A2/A3 — validação CI concluída nas duas variantes (2026-12-07)

- Principal run #2661 / 47886581434: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos não expirados: Lyravoxen-Principal-Windows-x64-portable ID 16090398301 (87.939.302 bytes); Lyravoxen-Principal-Installer-Windows-x64 ID 16089298824 (62.498.493 bytes); Lyravoxen-Principal-Windows-x64 ID 16088739898 (87.938.070 bytes).
- Equipe run #2662 / 47886595274: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos não expirados: Lyravoxen-Equipe-Windows-x64 ID 16090672414 (87.964.354 bytes); Lyravoxen-Equipe-Installer-Windows-x64 ID 16089699339 (62.516.572 bytes); Lyravoxen-Equipe-Windows-x64-portable ID 16089228727 (87.964.782 bytes).
- Ambos os runs passaram pelos testes cloud, C# static, timeline, Help coverage, asset integrity, WhisperX evaluator, testes do formulário público/controle remoto e build Windows. Os detalhes individuais estão nos logs dos runs #2661 e #2662.
- A2/A3 ficam aprovados por CI. Ainda pendem: teste físico de rajada de Pedidos/rolagem/foco, validação física de áudio/Whisper em Windows 10 e teste real de projeção no Holyrics. Não declarar esses itens aprovados.
- Progresso funcional ponderado permanece 92/100 porque o critério de incremento requer validação acústica e física, não apenas build.


## D1 — navegação geral e Ajuda do Assistente IA implementadas; CI pendente (2026-12-07)

- MainWindow.AiQuickPanel.cs: seletor de escopo da pesquisa online com padrão Música e letras (preserva o sufixo musical anterior) e opção Pesquisa geral (sem sufixo). O modo de preparação IA Offline/Híbrido/Online permanece separado e inalterado.
- WebView2 recebeu barra de endereço HTTP/HTTPS, busca Google quando o texto não é URL, e comandos Voltar/Avançar/Atualizar/Ir. Não foi adicionada API paga nem dependência externa nova; a pesquisa geral é navegação web integrada, não um chatbot conversacional.
- MainWindow.Help.cs: AiWorkspaceTab agora abre AiHelp própria, com biblioteca offline, busca musical/geral, endereço, navegação, preparação Whisper/WhisperX, NeedsReview/Validated e limitações do controle remoto.
- RemoteControlServer.cs: Ajuda móvel explica que Abrir IA no computador abre o assistente no Windows; a navegação geral e a barra de endereço são operadas no PC, não pelo celular. Nenhum comando remoto foi alterado.
- tests/help_coverage.py ampliado para exigir mapeamento AiWorkspaceTab, documentação dos controles do navegador e explicação na Ajuda remota.
- Commits D1 Principal: AiQuickPanel `25f633f6443967a023caa302234849f363146015`; Help `df960dd667677305baf6c07b0540bf98a908c2c5`; RemoteControlServer `4a21852c34c061514071c56ed4ae443aca52bc97`; help_coverage `889d41c136195c82664fab626993ee1a07ef153c`. CI #2669 / run 47888972363 em execução.
- Commits D1 Equipe: AiQuickPanel `c84327027d82bf0e1d9347b4a13ba6efc77c20b7`; Help `23f9da41bf9e6c0eecf5975d530c356778e6ce23`; RemoteControlServer `1c7a9fa4adfc1e6cb5c3f19948ae48b5b7ee599c`; help_coverage `140e748e92fde6663882a54dd52b1297e189f9df`. CI #2670 / run 47888985125 em execução/fila.
- Limite: pesquisa geral é feita pelo navegador WebView2 integrado; não existe ainda uma conversa/chat de IA geral independente. O controle remoto móvel apenas abre a aba no desktop.
- Progresso ponderado continua 92/100 até validação acústica/física e aceite do usuário.


## 2026-12-07 — Correção de gate de continuidade D1

- Correção da memória para o guard de continuidade no commit `bcf55ff15c457af72100856c84db6fcd4f33c2d5`, restaurando os marcadores `PRIORIDADE ATUAL` e `PROTOCOLO obrigatório` sem apagar histórico. Correção de código `System.Windows.Controls.ComboBox`: `fc8ff456920ac6db5997c801b6d545c83152b2ea`.
- CI Equipe #2678 / run 47892772163 estava ainda em execução na última consulta; confirmar estado terminal, jobs e artifacts.
- Progresso oficial permanece 92/100.

## Retomada auditada — 2026-12-07 16:31 BRT
- Fonte principal consultada: `docs/COMANDO_RETOMADA_IA_MULTIMODAL_E_SYNC.md`.
- Últimos commits de código/teste registrados: Principal `b711480172a0fcd4dbff121e9835500e42ce6e08`; Equipe `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`.
- HEAD documental conferido: Principal `8f7a505fbd11ed998b3ef2fbdfb86150f9973880`; Equipe `2c284859c39b9b90137f3e3dd4d50b159106eaf8`.
- CI Principal #2691/run `47899693284`: queued no SHA antigo `f30298bdff63a1b25829f4005020550b86d2677d`.
- CI Equipe #2692/run `47899698240`: queued no SHA antigo `5cbc214b170640bef1df32d800c3d9236a00d925`.
- CI Equipe #2693/run `47900524136`: startup_failure no SHA `b3a747aef1369b744748407dd73201c33f85e550`, sem jobs.
- Nenhuma das três CIs valida os commits finais de código/teste. Artefatos #2688/#2689 pertencem a versões anteriores; não distribuir como correção mais recente.
- Motor musical permanece 92/100: 6 pontos aguardam evidência acústica humana em três gravações autorizadas PT-BR; 2 pontos aguardam aceite físico Windows/Holyrics/projeção.
- Assistente IA: WebView2 e Biblioteca offline existem. Geração visual e runtime local gerenciado ainda não demonstrados como implementados; scorecard 10 dimensões sem nota até evidências.
- Próximo lote: investigar filas/runners; validar CI terminal exatamente nos HEADs de código/teste; depois testar Ao Vivo/Próxima Música/Pedidos/projeção e fluxo in-app B2; só então publicar novos Installer/Portable.
- Restrições preservadas: não alterar `main`, não mesclar, não fechar PR, não misturar variantes, não tocar Android/DeX/PhoneBox, ArteMica ou quizzes; não alterar layouts XAML.


## Ampliação técnica — IA atualizável, sincronismo de canto e pesquisa legal (2026-12-07)
### Decisões e descobertas novas
- O usuário solicitou maximizar implementação/testes nesta rodada, engines atualizáveis por opção Upgrade, pesquisa comparativa e engenharia reversa limitada à interoperabilidade legal. Prioridade permanece sincronismo musical. Pedido do indicador visual grande e verde **TESTAR REAL** quando todos os pré-requisitos de teste físico estiverem prontos.
- Pesquisa atual encontrou: mVocalToolkit (API local modular) com opções SOFA, HubertFA, TIFA, WFL-ASR, MCFL e mRefiner; turbo-lyrics (alinhamento CTC de letra conhecida e caminho ASR) como referência experimental; ATLAS como benchmark de canto expressivo; syncalong para LRC por linha. São candidatos para harness/benchmark, não dependências aprovadas. Fontes: https://github.com/Megageorgio/mVocalToolkit ; https://github.com/LoggeL/turbo-lyrics ; https://github.com/agiorgio99/atlas ; https://iainchesworthlabs.github.io/iclforge/karaoke/forced-alignment/ .
- Achado crítico: stable-ts foi arquivado em 2026-05-30 segundo a pesquisa consultada. Manter apenas como baseline congelado; não adotar como motor com upgrade futuro. Não confundir alinhadores de fala com canto. Evidência publicada de outros projetos não é evidência do Lyravoxen nem de PT-BR cantado.
- A avaliação experimental deve comparar WhisperX atual, MFA PT-BR, SOFA, HubertFA, TIFA e mRefiner (refinamento pós-alinhamento) no mesmo corpus, letra exata e anotação de referência. turbo-lyrics/CTC e qualquer fine-tune de canto só entram após verificação de licença de código E pesos. Modelo tuneperfect/tunestudio-aligner e base MMS encontrados em licença CC-BY-NC-4.0: não integrar como default redistribuível sem análise jurídica e aprovação de uso; a prioridade é opção comercialmente redistribuível ou treinamento próprio com dados autorizados. Não incorporar ctc-forced-aligner/modelos CC-BY-NC.
- SOFA/HuBERTFA/TIFA e mRefiner devem ser wrappers isolados atrás de IAlignmentEngine; capacidades, idioma, requisitos e licença declarados por manifesto. Não criar média cega entre motores: roteador seleciona candidato, comparador pontua fronteiras, cobertura, drift e divergência; consenso só quando métricas validadas; desacordo vira NeedsReview.
### Gerenciamento de versões e upgrade (novo requisito de produto)
- Criar catálogo/manifesto versionado de engines, modelos, dicionários, vocabulários, runtime e workflow packs: ID, semver/tag, revisão imutável, URL oficial, SHA-256 (obrigatório quando publicado; caso contrário integridade estrutural + TLS e aviso), tamanho, licença SPDX, origem, dependências, idiomas, capabilities, hardware mínimo/recomendado, versão mínima/máxima do app, changelog, assinatura/autenticidade e status de segurança.
- UI Assistente IA > Gerenciar IA: Verificar atualizações, Atualizar agora, selecionar versão, notas da versão, espaço necessário, compatibilidade, licença e consentimento. Canais Stable/Beta/Experimental separados; padrão Stable. Atualização não silenciosa, não substituir versão em uso durante tarefa; baixar para staging, validar hash/assinatura, instalar atomicamente, smoke-test, manter versão anterior e rollback. Atualizar runtime separadamente dos pesos e dos workflows; pin/reproducibilidade por projeto.
- Atualização automática pode notificar, mas instalação exige consentimento. Bloquear downgrade inseguro, dependências incompatíveis e pacote sem origem verificável. Exportar relatório de versões sem segredos.
- Gerenciador deve manter múltiplas versões quando o espaço permitir, snapshots de config, cache de modelos compartilhado com refcount, limpeza segura de versões não usadas, cancelamento e retomada de download, repair, uninstall e rollback. Mostrar armazenamento e custo; não fazer download de dezenas de GB sem confirmação.
- O motor musical e IA visual permanecem isolados. Atualizar ComfyUI/Python/modelos visuais não pode alterar Whisper.NET/WhisperX, e vice-versa.
### Engenharia reversa / auditoria legal
- Permitido: auditoria de código open-source conforme licença; leitura de documentação, issues, changelogs, formatos, protocolos e APIs públicas; testes de interoperabilidade black-box em interfaces autorizadas; análise de comportamento observável de arquivos próprios; comparação de resultados e reprodução independente de funcionalidades.
- Proibido: contornar DRM, autenticação, licenças, paywalls, rate limits, assinaturas, endpoints privados, proteção técnica ou extrair segredos; copiar código proprietário; usar dumps de modelos/dados sem direitos; violar termos. Guardar fonte, versão, licença, atribuição e alterações em THIRD_PARTY_NOTICES/SBOM. Separar clean-room notes quando a análise exigir.
- Para cada tecnologia candidata, gerar ficha: função, repo/model card oficial, licença do código, licença separada dos pesos/dados, dependências, risco de copyleft/non-commercial, atividade de manutenção, plataforma, benchmarks reproduzíveis, integração possível e decisão (adotar/experimentar/rejeitar).
### Bíblia — apenas registro para projeto futuro, NÃO implementar neste repositório Windows
- Próximo projeto de Bíblias próprias deve nascer com camada canônica independente de UI e sem misturar textos/licenças. Estudar USFM 3.2, USX, USJ/JSON como formatos de import/export; OSIS e API SWORD/JSword para interoperabilidade. Não ler/escrever diretamente o formato interno SWORD; usar API. Versificação, cânon, idioma, edição, revisão, copyright, licença, proveniência, notas, referências cruzadas e variantes devem ser metadados explícitos.
- Não copiar traduções protegidas. Cada texto precisa de licença/permite-uso comprovado e checksum; manter textos próprios do usuário separados. CC0 ou domínio público só após validação da edição/território. Nenhuma feature bíblica será adicionada ao Lyravoxen nesta etapa.
- Fontes: https://docs.usfm.bible/usfm/latest/introduction.html ; https://docs.usfm.bible/usfm/latest/release-notes.html ; https://wiki.crosswire.org/File_Formats ; https://crosswire.org/sword/develop/swordmodule/ .
### Critério de avanço e estado
- Esta atualização é pesquisa e decisão arquitetural documentada; não afirma integração de SOFA/HuBERTFA/TIFA/mRefiner nem runtime multimídia. Arquivos VisualAiRuntimeService.cs e VisualAiWorkflowService.cs não existem nas branches verificadas.
- Progresso musical permanece 92/100. IA multimídia continua sem score funcional. Nenhum ponto é concedido por pesquisa.
- Próximo lote executável: (1) runner/CI: runs #2691/#2692 continuam queued sem jobs disponíveis no endpoint consultado; #2693 startup_failure sem jobs; (2) implementar manifesto e UI de upgrade para motores/modelos já existentes sem alterar XAML global; (3) harness comparativo de alinhadores, primeiro com fixtures sintéticas e depois corpus real; (4) criar fluxo in-app para pacote B2 e exibir **TESTAR REAL** grande, verde e habilitado somente quando build atual, checks automatizados, evidência e instruções estiverem prontos; (5) implementar IA visual em etapas isoladas.
- Não mexer em main, não mesclar, não misturar variantes, não alterar layouts, não executar pushes concorrentes enquanto runner estiver bloqueado. Espelhar decisões nas duas branches.


## Preparação do lote C6b — contrato do worker WhisperX (07/12/2026)
- Pedido do usuário: avançar o máximo possível nesta conversa, preservando as duas variantes Windows e sem alterar main/merge/layouts ou misturar Android/DeX/PhoneBox/outros projetos.
- Estado inicial confirmado: C6a teve CI terminal success nas duas branches; runs #2695 (Principal, SHA b19d7d5ae2d5da6bdec2f0009b85a912440f3484) e #2696 (Equipe, SHA cdc94866c60a4996ee6710cc4b34dd798aed5cb7). Ambos jobs cloud-worker-tests e build passaram. Seis artefatos foram publicados, três por variante.
- Intenção desta etapa: testar diretamente o parser público WhisperXForcedAlignmentClient.ParseWorkerOutput com fixtures JSON sintéticas, cobrindo resposta válida e contratos inválidos sem iniciar Python, baixar modelos ou usar áudio real.
- Arquivos planejados: tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj, Program.cs e novo shim de dependências estritamente de teste. Não alterar o comportamento do worker nem limiares do motor.
- O shim fornece somente a normalização textual usada pelo parser e SettingsPath de teste; não substitui código de produção. Os testes devem rejeitar protocolo/status/idioma/modelo/duração/tempos/palavras/telemetria malformados.
- Esta etapa é uma proposta técnica de implementação do agente dentro do pedido amplo do usuário; não altera decisão do usuário nem concede pontos de precisão acústica. NeedsReview permanece.
- Antes de implementação, esta intenção foi registrada conforme AGENTS.md. Após o lote, registrar diffs, CI e artefatos reais. Fazer push/CI de uma branch por vez devido a cancel-in-progress por ref.


## C6b — contrato do parser WhisperX (07/12/2026)
- Implementação espelhada nas branches Windows Principal e Equipe. O teste OfflineTests compila diretamente o WhisperXForcedAlignmentClient.cs de produção, com shim restrito à normalização textual e ao caminho de configuração para não carregar UI/setup nem iniciar Python.
- Adicionados casos sintéticos para contrato v1 válido; preservação do modelo e telemetria; rejeição de protocolo incompatível, status não-ok, idioma não pt, modelo não aprovado, duração zero, recurso negativo, ausência de words, sobreposição excessiva e JSON inválido; score bruto fora de 0..1 é descartado (não usado como confiança).
- O comportamento de produção não foi alterado. Não foram baixados modelos, executado WhisperX real ou usados áudios reais. Estes testes verificam o contrato JSON, não precisão musical.
- Principal commit final do lote: a7dac1943ad227460d0b803b7b3f183e13b1c70c; CI #2703 / run 47907746726 estava in_progress na última consulta, no SHA exato. Equipe commit final: 2139cd200afaa8765e5b5e0034e60406c6d51496; ainda sem run associado retornado na primeira consulta; confirmar evento antes de declarar CI.
- Não executar novos pushes de código na Principal enquanto #2703 estiver ativo devido a cancel-in-progress: true. Confirmar execução da Equipe separadamente.
- C6a terminalmente aprovado: Principal #2695/run 47905197934, SHA b19d7d5ae2d5da6bdec2f0009b85a912440f3484; Equipe #2696/run 47905240613, SHA cdc94866c60a4996ee6710cc4b34dd798aed5cb7. Ambos jobs cloud e build Windows passaram.
- Artefatos C6a (válidos para os SHAs acima): Principal installer ID 16099760364, SHA-256 8a85bcd58f1185434292e11f50adc2ebe2ca9d0628d2ebdc9ca283bf26826162; portable ID 16099735279, SHA-256 922d7e51c78021fa3651769505d9e8b6db7a48eddff81b4dd2d07f13e7c8c549; Windows x64 ID 16099535648, SHA-256 5e92598024875b38fe259c455b9de56804595976ef40387c86f3a2a910505771.
- Equipe installer ID 16098476465, SHA-256 b6f0cf8987f9d1b7d6246fa7256d23afd2fdf3df9af51334fcfc7f39d63fedfd; portable ID 16097758496, SHA-256 e4e6a2a205fe270fc2fbd140feb8ce682370b2c2ee2a26bb52225731996d53cb; Windows x64 ID 16097429100, SHA-256 85f65904676b3f5a87e3dccae3f6e7dd9315b85601612fcb08492dbc251f6936.
- Os seis artefatos C6a expiram em 07/03/2027. São builds CI, não substituem teste de instalação/execução física e não validam B2 acústico.
- Score musical continua 92/100; NeedsReview permanece; aceite físico e evidência acústica real ainda pendentes.


## Preparação do sublote C7a — cancelamento/timeout do worker C# (07/12/2026)
- Proposta técnica do agente, ainda não implementada nem aprovada como definição histórica do lote C7/C7a: endurecer o ciclo de vida do processo local iniciado por WhisperXForcedAlignmentClient.
- Auditoria do código atual identificou que o timeout/cancelamento cobre WriteAsync e WaitForExitAsync, mas a leitura final de stdout/stderr ocorre fora do bloco que captura OperationCanceledException. A drenagem dos streams pode cancelar fora do tratamento que mata o processo.
- Escopo planejado: mover espera e drenagem dos streams para o escopo protegido por cancelamento; centralizar encerramento da árvore do worker, aguardar término com limite de limpeza, observar tarefas stdout/stderr canceladas e preservar distinção entre cancelamento solicitado e timeout interno.
- Teste planejado: processo filho de fixture, sem rede/modelos/áudio, com stdout/stderr redirecionados; validar que o helper termina o processo e observa as tarefas de saída. Não usar PowerShell.
- Arquivos previstos: WhisperXForcedAlignmentClient.cs, OfflineTests/Program.cs, OfflineTests/WhisperXContractTestShims.cs ou novo helper de fixture, além de documentação. Não alterar layout ou política NeedsReview.
- Gate: não enviar código para uma branch enquanto a CI C6b dessa branch estiver pendente/em execução, por cancel-in-progress=true. Só iniciar após confirmação terminal C6b e executar uma branch por vez.
- Este sublote é uma proposta do agente dentro do pedido amplo do usuário. Não atribuir escopo histórico a C7 sem confirmação documental.


### Atualização de execução C6b — Principal #2703
- Run `47907746726`, SHA `a7dac1943ad227460d0b803b7b3f183e13b1c70c`: job cloud-worker-tests concluído com success. Confirmados: teste OfflineTests (inclui parser C6b), Help coverage, C# static checks, paridade de layout, integridade de assets, avaliador WhisperX, Cloudflare Worker; Playwright formulário `25 ok, 0 falhas` e página móvel `160 ok, 0 falhas`.
- Job build Windows estava ativo em Build native adblock engine na última consulta; ainda não há artefatos para C6b.
- Equipe #2704 / run `47907788199` estava pending, sem jobs atribuídos; não alterar a branch até o run iniciar/terminar.
- Esta atualização é documental; não cria novo workflow por paths-ignore de Markdown.


### Resultado terminal Principal / andamento Equipe — C6b
- Principal #2703 / run 47907746726: **completed / success**, SHA a7dac1943ad227460d0b803b7b3f183e13b1c70c. Jobs cloud-worker-tests e build Windows passaram.
- Artefatos Principal C6b: Windows x64 ID 16099464249 SHA-256 50f8a99b16ea24c5ddfd8f19f7d3deb5ed69b219014e3eea0d372ae7f21134a0; Portable ID 16099860982 SHA-256 a4cffdc3b138cfb4e1b810ccc2af14c60b327258eb06851e2b6355c4b82c6ce7; Installer ID 16099267109 SHA-256 cc27c494866fc66c44a60160680b91b8a0423f117d198eb25b44ef075c0fa515.
- Equipe #2704 / run 47907788199, SHA 2139cd200afaa8765e5b5e0034e60406c6d51496: job cloud-worker-tests **completed / success**; job build Windows estava em Restore na última consulta. Sem artefatos Equipe C6b publicados ainda.
- No cloud Equipe: OfflineTests, Help coverage, C# static checks, layout parity, assets, evaluator, Worker Cloudflare, Playwright form e mobile page passaram.
- A atualização é somente Markdown; não dispara build por paths-ignore. Não enviar código à Equipe enquanto #2704 estiver ativo.


## C7a — encerramento/cancelamento de worker C# (Principal em validação; 07/12/2026)
- Implementação Principal commit 72c233ef2279e915e1b41e4a541edf43f6137169: novo WorkerProcessLifecycle.cs com encerramento bounded da árvore do processo (5 s) e observação segura de tarefas de stdout/stderr; WhisperXForcedAlignmentClient agora inclui a drenagem de stdout/stderr dentro do escopo de timeout/cancelamento e invoca o helper; WhisperXSetupService reutiliza o helper quando a preparação é cancelada.
- Teste OfflineTests lança uma instância fixture do próprio executável, aguarda sinal de prontidão, encerra a árvore e confirma saída do processo; nenhum PowerShell, rede, modelo ou áudio é usado.
- CI Principal #2705 / run 47909480518, SHA 72c233ef2279e915e1b41e4a541edf43f6137169: o passo OfflineTests terminou success; C# static checks estava ativo na última consulta. Build Windows ainda não iniciado.
- Equipe ainda não recebeu C7a porque C6b #2704 permanece executando build Windows/instalador. Espelhar somente após #2704 terminal para não cancelar execução útil.
- Limite: TerminateTreeAsync é best-effort, limitado a 5 s e depende da capacidade do SO de matar a árvore enquanto o processo raiz ainda está ativo; não alegar garantia universal contra descendente órfão se o processo raiz já tiver terminado.
- C7a não altera o motor acústico, parser, limiares, layouts ou status NeedsReview. Pontuação musical permanece 92/100.


## Fechamento C6b nas duas variantes + C7a espelhado (07/12/2026)
- C6b Principal #2703 / run 47907746726: completed/success, SHA a7dac1943ad227460d0b803b7b3f183e13b1c70c. Artefatos: Windows ID 16099464249 SHA-256 50f8a99b16ea24c5ddfd8f19f7d3deb5ed69b219014e3eea0d372ae7f21134a0; Portable ID 16099860982 SHA-256 a4cffdc3b138cfb4e1b810ccc2af14c60b327258eb06851e2b6355c4b82c6ce7; Installer ID 16099267109 SHA-256 cc27c494866fc66c44a60160680b91b8a0423f117d198eb25b44ef075c0fa515.
- C6b Equipe #2704 / run 47907788199: completed/success, SHA 2139cd200afaa8765e5b5e0034e60406c6d51496. Artefatos: Windows ID 16097924251 SHA-256 bfa3b60ea4f1453e53c1ffb8e160856cdaa77441c285a3757c6d3b4ee24644cd; Portable ID 16098378361 SHA-256 2632a816a09a4c9ebd8d5e621da421dc759fa2293e30dcef6a1d77f69a54b763; Installer ID 16098094910 SHA-256 619d8f61164ceec84e91f5b68f896843d7c2f4909ccfd0f2a2c86bd8c9ea6d68.
- C7a foi espelhado: Principal commit 72c233ef2279e915e1b41e4a541edf43f6137169; Equipe commit 7034cec830a841ada9abfdc7da6c3086261d6356. Arquivos: WorkerProcessLifecycle.cs novo; ajuste de WhisperXForcedAlignmentClient e WhisperXSetupService; teste de processo fixture no OfflineTests; link do helper no csproj.
- C7a Principal #2705 / run 47909480518: OfflineTests e C# static checks success; build Windows em execução. C7a Equipe #2706 / run 47909761801: OfflineTests em execução na última consulta.
- C6b artifacts expiram em 07/03/2027. Não representam aceite físico nem evidência acústica.
- Score musical permanece 92/100; NeedsReview não foi removido. Ainda faltam três gravações autorizadas PT-BR com anotação independente/adjudicação e o teste físico Windows/Holyrics.


### C7a — confirmação de testes offline nas duas variantes
- Principal #2705 / run 47909480518: job cloud-worker-tests completed/success; OfflineTests, C# static checks, Help, layout parity, assets, evaluator e Cloudflare Worker passaram. O build Windows passou Build, asset verification, cue timeline e pacote Portable; instalador ainda estava sendo gerado.
- Equipe #2706 / run 47909761801: OfflineTests e C# static checks passaram; Playwright Chromium estava em instalação na última consulta, antes dos testes de formulário/móvel.
- Os cinco arquivos funcionais/testes do C7a foram comparados por blob SHA e estão idênticos nas duas branches.
- Nenhum teste de áudio real, WhisperX com canto, Holyrics ou PC físico foi executado.


## Preparação do sublote C7b — falha de pipe/BrokenPipe do worker (07/12/2026)
- Proposta técnica do agente, ainda não implementada e sem atribuição de escopo histórico ao C7 original: tratar IOException quando o worker fecha stdin/stdout antes de concluir.
- Auditoria após C7a: AlignAsync protege cancelamento/timeout e observa as tarefas de stream, mas não possui tratamento específico para falha de pipe (IOException). Um worker que fecha stdin inesperadamente pode deixar a operação falhar sem executar a mesma rotina de encerramento.
- Escopo planejado: tratar IOException no ciclo de comunicação; encerrar a árvore do worker via WorkerProcessLifecycle; observar stdout/stderr; lançar erro de domínio claro sem expor stderr sensível; preservar exceção original como InnerException.
- Teste planejado: processo fixture fecha stdin e continua vivo; o processo pai confirma BrokenPipe ao escrever, chama o mesmo helper de encerramento e confirma que o worker termina. Sem rede, PowerShell, modelos ou áudio.
- Gate: não enviar C7b enquanto C7a #2705/#2706 estiverem ativos; aguardar builds Windows terminais nas duas variantes.


## C7b — BrokenPipe / IOException (Principal implementada; CI pendente)
- Principal commit 177d92fdb920b226360aa53c4722864572116119: WhisperXForcedAlignmentClient captura IOException durante escrita/leitura de streams; termina a árvore do worker, observa stdout/stderr e retorna InvalidOperationException de domínio com a IOException original como InnerException. Não expõe stderr no texto da exceção.
- OfflineTests adiciona fixture que fecha stdin e permanece ativo; o teste tenta escrever 1 MiB, confirma IOException, encerra o processo e verifica saída.
- CI Principal #2707 / run 47911059978 no SHA acima estava executando Test offline media service; resultado ainda não confirmado.
- Não espelhado na Equipe até confirmar C7a #2706 terminal. Preservar execução em andamento.


## C7a terminal nas duas variantes; C7b em validação (07/12/2026)
- C7a Principal #2705 / run 47909480518: completed/success. Artefatos: Windows x64 ID 16097914561 SHA-256 00abf939feabdd01a3b74d0be76be0c40b984806d024562b838b64242cb0c3ed; Portable ID 16101095067 SHA-256 4ae6e2dfef13e15b5f1d94994171827ab618ead3b7fc02936407d4d6244b3e8e; Installer ID 16099757333 SHA-256 b0d80e52059b9d9377d6da189649b9adc92ff950db5cf9a6ceedae0d32b9ea2b.
- C7a Equipe #2706 / run 47909761801: completed/success. Artefatos: Windows x64 ID 16099757955 SHA-256 bcb1c3c08f7384948bcdf2f164d2c26909ed4bb634d2cfc855488a67b33ab954; Portable ID 16100831043 SHA-256 03a2368e686121f62f3c80274d33ac995334fdf7138718ad410bf4bce0ecf0b6; Installer ID 16101780485 SHA-256 b78d11139d9fb3119b48205c013a7bb7d6e5632513d27ae59a26516e25a05e73.
- C7a aprovado nas duas variantes: os jobs cloud-worker-tests e build passaram. Código e testes comparados por blob SHA, idênticos entre branches.
- C7b Principal: commit 177d92fdb920b226360aa53c4722864572116119 acrescentou tratamento IOException/BrokenPipe e fixture de worker que fecha stdin. Run #2707/47911059978 foi cancelado automaticamente quando o teste de fixture ficou bloqueado; correção de teste no commit 056f52d876ee9b5967212b591fcceee906c6cdc8 fecha também Console.In e limita a escrita a 5 s com limpeza em finally.
- C7b Principal run #2708 / 47911605817 está em execução no SHA 056f52d876ee9b5967212b591fcceee906c6cdc8; OfflineTests ainda ativo na última consulta. Não declarar C7b aprovado ainda.
- C7b ainda não foi espelhado na Equipe. Aguardar #2708 terminal; depois espelhar e validar a segunda variante.
- Score musical permanece 92/100. C7a é robustez de processo; não soma pontos de precisão acústica nem substitui corpus PT-BR real/aceite físico.


### C7b — BrokenPipe espelhado nas duas variantes
- Principal: código em commit 177d92fdb920b226360aa53c4722864572116119; fixture corrigida em f612b45ec3e076f974de4f778e6d50a1c36b0650. CI #2709 / run 47912022714 ainda em execução na última consulta; OfflineTests, C# static checks, Help, layout parity, assets, evaluator, Cloudflare Worker e formulário Playwright passaram; página móvel estava ativa.
- Equipe: espelhamento do catch IOException e fixture corrigida em commit 8529bd6a6987675ea3664358c7cad87b5c66759c. CI #2710 / run 47912476277 estava queued, aguardando execução.
- #2708 falhou porque a fixture não fechava o pipe nativo e a escrita atingiu timeout de 5 s. A versão atual faz o processo filho sair, aguarda a saída e tenta escrever no pipe já fechado; a escrita tem timeout e o helper é executado em finally.
- C7b ainda não está aprovado até #2709 e #2710 passarem integralmente, incluindo build Windows e artefatos.


### C7b — testes cloud aprovados nas duas variantes
- Principal #2709 / run 47912022714, SHA f612b45ec3e076f974de4f778e6d50a1c36b0650: job cloud-worker-tests completed/success. OfflineTests passou incluindo os três asserts BrokenPipe; C# static checks, Help, layout parity, assets, evaluator, Cloudflare Worker, formulário e mobile Playwright passaram. Build Windows em execução.
- Equipe #2710 / run 47912476277, SHA 8529bd6a6987675ea3664358c7cad87b5c66759c: job cloud-worker-tests completed/success; os mesmos asserts BrokenPipe e gates cloud passaram. Build Windows em execução.
- O código C7b está espelhado. Não declarar o lote aprovado integralmente até ambos os jobs Windows terminarem e artefatos serem confirmados.


### C7b — Principal terminal success; Equipe em build
- Principal #2709 / run 47912022714: completed/success, SHA f612b45ec3e076f974de4f778e6d50a1c36b0650. Jobs cloud-worker-tests e build Windows passaram.
- Artefatos Principal: Windows x64 ID 16100129233 SHA-256 e22a2b1ab0d4769551d8f5dda2c927a5e894e53946d5415a5e7be648dc809c10; Portable ID 16102516164 SHA-256 08ae0eff629393266c98de0f0ed93db2d95f8875d1d18959270eb8c337ccc4ab; Installer ID 16101157629 SHA-256 78dcca93a25b537ef9974c235d61dca053143c90144c27f8ccc7acb42a8a7ddf.
- Equipe #2710 / run 47912476277, SHA 8529bd6a6987675ea3664358c7cad87b5c66759c: cloud-worker-tests success; build Windows em upload do pacote Portable na última consulta. Artefatos parciais ainda não indicam conclusão até installer.
- C7b não está terminal nas duas variantes até Equipe concluir build/installer.


### C7b terminal success — Equipe (07/12/2026)
- Equipe #2710 / run 47912476277: completed/success, SHA 8529bd6a6987675ea3664358c7cad87b5c66759c. Jobs cloud-worker-tests e build Windows passaram.
- Artefatos Equipe: Windows x64 ID 16102341816 SHA-256 96b1384d6202816b50637473520dcc7b746160f8a0c13642c5553f6ac83dc6cf; Portable ID 16101327458 SHA-256 981b23ac8f43f50b93aac295e63acb486c89a2aa9a80f8af72c6cb62ef7ff8d5; Installer ID 16101129467 SHA-256 374dde0be97fdf270f3bb7a739e64b0869768397cc2e70017396909d1cc7f4da.
- C7b agora está terminalmente aprovado nas duas variantes: Principal #2709 success e Equipe #2710 success. Ambos têm três artefatos.
- Os artefatos C7b expiram em 07/03/2027. Ainda não substituem teste físico em Windows real, projeção Holyrics nem evidência acústica PT-BR.
- Motor musical continua 92/100. Não conceder pontos por testes sintéticos de contrato/processo; NeedsReview permanece.


## Lacunas de continuidade documental verificadas nesta sessão (07/12/2026)
- Conforme AGENTS.md, foram consultados MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md, docs/RETOMADA_CONTINUIDADE_LYRAVOXEN_2026-12-01.md, docs/HISTORICO_CADASTRO_LETRAS.md e os documentos de aceite WhisperX/layout.
- docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md não foi encontrado (404). Não reconstruir nem presumir seu conteúdo; registrar como pendência documental para o responsável do projeto.
- docs/CONTINUITY_AND_QUALITY_PROTOCOL.md também permanece ausente (404), conforme auditoria anterior. AGENTS.md continua sendo o protocolo normativo disponível.
- Esta lacuna não bloqueou os lotes de robustez do worker WhisperX, que foram limitados a serviços de sincronismo/testes e não alteraram a UI/layout.


## ESTADO ATUAL DE RETOMADA — fechamento da rodada C6a–C7b (07/12/2026)
- Escopo: somente Lyravoxen Windows nas branches feature/ai-sync-original-left (Principal) e feature/ai-sync-equipe-right (Equipe). main intocada, sem merge, sem alterações nos layouts.
- Código/testes atuais: Principal C7b `f612b45ec3e076f974de4f778e6d50a1c36b0650`; Equipe C7b `8529bd6a6987675ea3664358c7cad87b5c66759c`.
- CIs terminais aprovadas: C6a #2695/#2696; C6b #2703/#2704; C7a #2705/#2706; C7b #2709/#2710. Runs #2707 e #2708 não são os finais: #2707 cancelado durante fixture bloqueada; #2708 falhou porque o pipe não fechou; o teste foi corrigido e a versão final passou em #2709/#2710.
- Os três artefatos (Windows x64, Portable e Installer) existem para cada variante em C7b. IDs e SHA-256 completos constam nas seções C7b acima; expiração 07/03/2027.
- Verificação de paridade final: WhisperXForcedAlignmentClient.cs, WhisperXSetupService.cs, WorkerProcessLifecycle.cs, OfflineTests/Program.cs e OfflineTests.csproj têm blob SHA idêntico nas duas branches. O shim de teste tem somente diferença de comentário, sem diferença funcional.
- Melhorias concluídas: C6a valida fronteiras de WordCueTimelineValidator; C6b testa parser/contrato JSON WhisperX com resposta válida, rejeições e sanitização de score; C7a centraliza encerramento bounded da árvore do worker e observa stdout/stderr em cancelamento/timeout; C7b trata IOException/BrokenPipe com cleanup e mensagem de domínio sem expor stderr.
- Pontuação musical permanece 92/100. Esses lotes aumentam robustez/contrato de processo; não adicionam evidência de precisão acústica. NeedsReview permanece obrigatório.
- Pendências que impedem TESTAR REAL verde: fluxo B2 com três gravações cantadas PT-BR autorizadas, letras exatas, duas anotações humanas independentes, adjudicação, duas execuções por faixa e métricas de erro/cobertura/omissões/extras/drift/CPU/RAM; aceite físico em Windows 10/11, reprodução local, projeção Holyrics e Quick Presentation.
- Próxima ação proposta: iniciar D1 (separação vocal / Demucs) por auditoria de licença, hardware, formato e arquitetura de adaptador, depois implementar harness/validador de stems sem baixar modelo nem substituir WhisperX até comparação controlada. D2 (fonemas/refrões/repetições/drift) e E1 (roteador de engines/NeedsReview) seguem na fila. Esta ordem é proposta técnica, não aprovação histórica do usuário.
- Documentos obrigatórios ausentes identificados: docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md (404) e docs/CONTINUITY_AND_QUALITY_PROTOCOL.md (404); não inventar o conteúdo. AGENTS.md é o protocolo disponível.


## Pré-registro D1 — separação vocal por stems (2026-12-07)
- Pedido do usuário: continuar Lyravoxen Windows do estado C6a–C7b, avançar D1 e tudo que for verificável nesta sessão, sem reiniciar, misturar variantes, alterar main/layouts ou pedir PowerShell.
- Intenção técnica: auditar e preparar adaptadores locais intercambiáveis de separação vocal, começando com contratos/harness offline de stems sintéticos; preservar áudio original e a trilha WhisperX atual; nenhum modelo grande será baixado ou habilitado antes de validar licença de código e pesos, Windows 10/11, dependências, tamanho e hardware.
- Pesquisa externa inicial: Demucs código MIT, mas licença/proveniência dos pesos exige verificação separada; UVR declara uso de seus próprios modelos sob MIT com atribuição, devendo pin de cada checkpoint; checkpoints BS-RoFormer com licença ausente/desconhecida ficam bloqueados. Nenhum modelo aprovado para redistribuição nesta etapa.
- Escopo de arquivos planejado (sem UI/XAML): novo contrato/validador/manifesto sob `src/Lyravoxen.Desktop/Services/`, fixtures e testes em `tests/Lyravoxen.OfflineTests/`, docs de D1/licenças e continuidade.
- Guardrails: não integrar saída de stems automaticamente no WhisperX ainda; comparação sempre original vs vocal-isolated, manter timeline de origem, validar duração/canais/sample rate/encoding/clip/NaN/inf e reportar divergências como NeedsReview. Sem mudanças em layouts, Player, Holyrics ou UI.
- Pré-registro feito antes da implementação; os próximos commits serão sequenciais por branch devido cancel-in-progress.


## D1 — primeiro contrato de stems implementado; validação CI em andamento (07/12/2026)
- Pedido do usuário: avançar D1 e preparar o máximo possível para testes reais, mantendo Windows-only, duas branches, layouts intactos, `main` intocada e sem merge.
- Implementado `VocalStemManifestValidator` em `src/Lyravoxen.Desktop/Services/VocalStemManifestValidator.cs`: manifesto versionado com engine/model revision, licenças separadas de código/pesos, SHA-256 de modelo/origem/stems, tamanho, duração, sample rate, canais, encoding e caminhos confinados.
- Guardas: versão inválida, licença de pesos desconhecida, hash inválido/divergente, source/stem ausente, path traversal, symlink/junction/reparse point, stem duplicado, duração fora de 50 ms, sample rate divergente, canais inválidos e formatos fora de WAV/FLAC são rejeitados.
- Testes sintéticos adicionados ao `tests/Lyravoxen.OfflineTests`: stem vocal+instrumental válido, duração divergente, path traversal, hash alterado, licença desconhecida, tipos duplicados e sample rate divergente. Não há áudio cantado nem engine neural executada.
- Espelhamento funcional: validator blob SHA `aa8c84b0a2623e184a38de0e4958c45a8a366e0a` idêntico nas duas branches; OfflineTests project e Program.cs também espelhados com blob SHA idêntico. A arquitetura foi documentada em `docs/D1_VOCAL_SEPARATION_ARCHITECTURE.md`.
- Falhas CI corrigidas por evidência: primeira CI revelou `using System.Text` ausente no lint; segunda camada do build WPF revelou `using System.IO` ausente no Desktop, embora OfflineTests tivesse passado. Ambas corrigidas nas duas branches; preservar histórico dos runs falhos, sem chamá-los de aprovados.
- Últimos commits funcionais corrigidos: Principal `3702514ee9a925aa59ec1233431eef11f0b12a5a`; Equipe `62c6eecf8e5fd2e84ec3ce64e34bdfd5e2222ad2`.
- Não há CI final aprovada nem artefatos D1 novos até o próximo registro. Não considerar builds anteriores #2709/#2710 como validação do D1.
- Licenciamento: Demucs código MIT, pesos exigem autorização individual; UVR/MDX é candidato sujeito a licença/hash de cada checkpoint; BS-RoFormer sem weights license está bloqueado. Nenhum modelo baixado, redistribuído ou integrado. WhisperX permanece baseline e NeedsReview obrigatório.
- Não foi alterado XAML/layout, player, Holyrics, UI, app principal, ou `main`. D1 ainda parcial: falta worker/adaptador, leitura real de metadados de áudio, métricas de clipping/NaN/Inf/silêncio, cancelamento/timeout, comparação original vs vocals e benchmark em hardware real.
- Pontuação musical permanece 92/100; testes sintéticos de integridade não medem precisão acústica. B2 e aceite físico Windows/Holyrics continuam pendentes.


## Resultado de CI D1 — Principal concluída; Equipe pendente (07/12/2026)
- Principal #2723 / run 47925058719: COMPLETED / SUCCESS no SHA `3702514ee9a925aa59ec1233431eef11f0b12a5a`. Cloud worker-tests passou com 21 etapas, incluindo OfflineTests para manifesto/stems, C# lint, Help, paridade de layout, verificação de assets/worker IA, WhisperX evaluator, Cloudflare Worker, formulário público e controle remoto móvel. Build Windows passou: build nativo Rust, .NET/WPF, verificação de assets, bundle nativo, uBlock Origin Lite, cue timeline, Portable e Installer.
- Artefatos Principal: `Lyravoxen-Principal-Windows-x64` ID `16105954487` (87.949.411 bytes); `Lyravoxen-Principal-Windows-x64-portable` ID `16108410050` (87.951.799 bytes); `Lyravoxen-Principal-Installer-Windows-x64` ID `16106014169` (62.511.763 bytes). Todos listados como não expirados.
- Equipe #2724 / run `47925072891`, SHA funcional `62c6eecf8e5fd2e84ec3ce64e34bdfd5e2222ad2`: segue `in_progress` no step `Install Playwright Chromium` na última consulta. Os 13 passos anteriores estão verdes; formulário e controle móvel ainda não começaram. Logs de job não disponíveis via endpoint (404 do storage); não há falha publicada.
- Resultado do D1: validado integralmente por CI/build Windows na Principal; código/testes estão espelhados, mas a Equipe ainda não foi validada integralmente. A entrega dupla permanece parcial até #2724 success e seus três artefatos.
- Não foi executado separador neural, não foi baixado modelo, não houve teste acústico PT-BR ou aceite físico Windows/Holyrics. NeedsReview permanece. Pontuação continua 92/100.
- Próxima ação: monitorar #2724 sem novo push. Se o runner concluir Chromium, exigir formulário, remote page, build Windows e três artifacts. Se terminar com falha, obter log/causa e corrigir apenas Equipe, sem refazer Principal.


## Bloqueio de infraestrutura Actions — Equipe #2724 (07/12/2026)
- Run Equipe #2724 / ID `47925072891` / SHA funcional `62c6eecf8e5fd2e84ec3ce64e34bdfd5e2222ad2` segue `in_progress`; job `cloud-worker-tests` ID `146998101524` sem conclusão terminal.
- Treze passos concluídos com sucesso: checkout, setup Node/Python/.NET, protocolo, OfflineTests, Help, C# static checks, paridade do layout, assets/payload IA, diagnostics WhisperX e Cloudflare Worker.
- O step `Install Playwright Chromium` iniciou às 2026-12-07 21:38:16 UTC e não apresenta `completed_at` na consulta. Testes do formulário e do controle móvel não começaram. Build Windows dependente também não começou.
- `fetch_workflow_job_logs` retornou 404 BlobNotFound para o job; causa do atraso não pode ser determinada com os logs disponíveis. Isso é atraso/bloqueio do runner ou storage de logs, não evidência de falha de código.
- Não cancelar nem fazer push adicional nesta branch enquanto #2724 está ativo. Próxima retomada: consultar run #2724 e step 14; se terminar, analisar o resultado e prosseguir build. Se continuar bloqueado ou terminar falhando, usar Run UI/job logs no GitHub Actions para identificar problema do runner Chromium; só então decidir rerun de job específico ou ajuste de workflow, sem refazer Principal.
- A Principal #2723 (run `47925058719`) continua `COMPLETED / SUCCESS` com três artefatos D1 listados; não repetir seu build.
- D1 permanece parcial no produto: ainda não há separador neural real nem comparação acústica; score permanece 92/100, NeedsReview, teste acústico PT-BR e aceite físico pendentes.


## Pré-registro D1b — leitura real de metadados WAV (07/12/2026)
- Pedido do usuário nesta continuação: continuar implementando lotes Windows até esgotar o trabalho verificável, preservando continuidade e gerar novo comando de retomada ao final.
- Resultado CI anterior confirmado antes deste pré-registro: Principal #2723 run `47925058719` COMPLETED/SUCCESS no SHA funcional `3702514ee9a925aa59ec1233431eef11f0b12a5a`; Equipe #2724 run `47925072891` COMPLETED/SUCCESS no SHA funcional `62c6eecf8e5fd2e84ec3ce64e34bdfd5e2222ad2`. Ambas produziram Windows x64, Portable e Installer; artefatos registrados nas seções anteriores.
- Intenção do lote D1b: parar de confiar exclusivamente nos metadados declarados pelo manifesto e ler a estrutura real de WAV PCM antes de aceitar origem/stems. Implementar parser RIFF/WAVE restrito e fail-closed, conferir tamanho/chunks/fmt/data/blockAlign/byteRate/bit depth/sample rate/channels/duração; cruzar os metadados físicos com o manifesto. Exigir conjunto mínimo `vocals + instrumental` e manter timeline da origem.
- Arquivos planejados: novo `src/Lyravoxen.Desktop/Services/WaveAudioMetadataReader.cs`; atualização mínima de `VocalStemManifestValidator.cs`; incluir o novo arquivo no `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj`; ampliar `tests/Lyravoxen.OfflineTests/Program.cs` com WAV sintético válido, chunk truncado, header inconsistente, sample rate/canais/duração divergentes e stems obrigatórios. Atualizar `docs/D1_VOCAL_SEPARATION_ARCHITECTURE.md` e continuidade.
- Limite deliberado: nesta etapa só WAV PCM terá metadados físicos verificados. FLAC ficará bloqueado até implementação e testes de parser FLAC STREAMINFO; não declarar FLAC validado. Nenhum modelo/engine neural será baixado, instalado ou executado. WhisperX permanece baseline. Nenhuma UI/XAML/player/Holyrics/layout será tocada.
- Ordem: registrar este pré-registro primeiro nas duas branches; implementar Principal; validar diff/testes/CI; espelhar Equipe; CI Equipe. Evitar commits paralelos por `cancel-in-progress`.
- Pendências que não serão marcadas como concluídas por este lote: separador neural real, comparação acústica original-vocals, D2, E1, B2 PT-BR, teste físico Windows/Holyrics. Pontuação permanece 92/100.


## D1b — portagem na Equipe aguardando CI (07/12/2026)
- Commit funcional Equipe: `dd08c973b66b949880b5eb863b52a3f3d165ca8a`. Delta funcional portado seletivamente e sem alterar XAML/layout: `WaveAudioMetadataReader.cs`, `VocalStemManifestValidator.cs`, include no OfflineTests csproj e novos casos no Program.cs.
- Os arquivos de teste/validador foram comparados com Principal: o delta D1b foi aplicado sem substituir conteúdo preexistente da Equipe. Validator blob `f3bebbfc274c1797970496f1d95b4160eda78b5b`; Program blob `e8965638a3368419efb8f605f7e06c2762a0a733`; csproj blob `1a84a24cf8e0e123a8af50cabb53472c2e72bccf`.
- CI Equipe ainda não foi observada na última consulta. Aguardar run no SHA exato antes de qualquer outro push; validar OfflineTests, C# lint, cloud, build Windows e três artefatos.
- Principal #2725 SUCCESS no SHA `c8a746f77284a5f536af2c9d4be16c45df5e5e58`, com três artefatos; não repetir Principal.
- Score funcional permanece 92/100; D1b ainda não adiciona precisão acústica, separação neural nem evidência real. Próximo lote D1c só após a CI Equipe aprovar.


## D1b — resultado final das duas variantes e pré-registro D1c (07/12/2026)
- D1b Principal: run #2725 / `47927745669` COMPLETED/SUCCESS, código `c8a746f77284a5f536af2c9d4be16c45df5e5e58`. Artefatos Windows x64 `16109081638`, Portable `16108331661`, Installer `16109385322`.
- D1b Equipe: run #2726 / `47929014752` COMPLETED/SUCCESS, código `dd08c973b66b949880b5eb863b52a3f3d165ca8a`. Artefatos Windows x64 `16108142912`, Portable `16106919767`, Installer `16107583925`.
- Ambos os runs aprovaram cloud-worker-tests e build Windows. D1b validou parser WAV PCM físico e cruzamento com manifesto; FLAC permanece bloqueado. Não houve separação neural real, download de pesos ou alteração do WhisperX.
- Pré-registro D1c: implementar `VocalAlignmentComparisonService` como comparador determinístico de duas timelines `WordCue` (mistura original vs stem vocal), usando alinhamento sequencial por LCS de tokens normalizados para preservar ordem e ocorrências repetidas. Relatório: matched/missing/extra, deltas absolutos de início/fim (mediana/P95/máximo), offset inicial/final e drift. Entradas inválidas ou timelines fora de ordem tornam o resultado não comparável.
- O comparador nunca aprova automaticamente, nunca altera perfil/timeline original e sempre marca `RequiresHumanReview=true`. Métricas são comparativas, não probabilidade de acerto. Não criar threshold clínico/de qualidade sem corpus de referência; apresentar métricas para adjudicação humana.
- Arquivos planejados: novo `src/Lyravoxen.Desktop/Services/VocalAlignmentComparisonService.cs`; include no OfflineTests csproj; testes sintéticos no Program.cs para alinhamento com deslocamento, palavras omitidas/extras, refrões/repetições, timelines inválidas e ausência de autoaprovação; atualizar docs D1 e continuidade.
- Sem UI/XAML, player, Holyrics, layouts ou alteração do alinhador WhisperX. Sem engine neural/modelos. D1c é apenas harness comparativo sintético; evidência acústica real continua pendente.
- Ordem: Principal primeiro, CI completa; depois espelhar delta na Equipe e CI completa. Não empilhar pushes concorrentes. Score permanece 92/100.


## D1c — Principal aprovada; portagem Equipe iniciada (07/12/2026)
- Principal D1c commit `233fae2c8402974c7c0edfc3c08c69b4a2e00887`, run #2727 / `47930421114` COMPLETED/SUCCESS, com três artefatos Windows registrados na Principal.
- Próxima implementação Equipe: portar somente `VocalAlignmentComparisonService.cs`, adicionar seu Compile Include ao OfflineTests csproj e inserir as assertions D1c no Program.cs da Equipe. Não substituir arquivos inteiros; preservar o delta já feito em D1b e diferenças preexistentes.
- Exigir CI Equipe com cloud tests, build Windows e três artefatos. Não marcar D1c concluído nas duas variantes antes desse run.
- O comparador nunca aprova automaticamente; relatório sempre `RequiresHumanReview=true`. Sem áudio real/engine neural. Score permanece 92/100.


## D1c — resultado final das duas variantes e pré-registro D1d (07/12/2026)
- D1c Principal: run #2727 / `47930421114` COMPLETED/SUCCESS, código `233fae2c8402974c7c0edfc3c08c69b4a2e00887`. Artefatos Windows x64 `16109898009`, Portable `16109947922`, Installer `16109459736`.
- D1c Equipe: run #2728 / `47931926963` COMPLETED/SUCCESS, código `6f7a6edb2ec4d3027a0ab225b443dfd836c52344`. Artefatos Windows x64 `16109633241`, Portable `16109839847`, Installer `16110621510`.
- Cloud tests e build Windows passaram em ambas as variantes. Comparador original-vocal D1c está espelhado e validado; nenhuma timeline é aprovada automaticamente. D1c usa somente fixtures sintéticas, não prova qualidade acústica real.
- Pré-registro D1d: criar `WaveAudioSignalAnalyzer` para análise streaming de WAV PCM validado, com peak, RMS, DC offset, clipping fraction e near-silence fraction. Flags são diagnósticas e nunca invalidam automaticamente um stem nem aprovam sincronismo. Preservar áudio e timeline originais.
- Arquivos planejados: `src/Lyravoxen.Desktop/Services/WaveAudioSignalAnalyzer.cs`; include no OfflineTests csproj; fixtures de WAV sintético com silêncio, amplitude saudável e clipping em `Program.cs`; atualizar docs D1 e continuidade.
- Métricas propostas: normalização de amostras PCM 8/16/24/32; clipping em |sample| >= 0.999 e fração >0.1%; near-silence em |sample| <=0.001; DC offset absoluto >0.02; mostly-silent se fração de near-silence >=98% e RMS <=0.003. São heurísticas iniciais de diagnóstico, não thresholds de aceitação musical; documentar como calibráveis e sempre NeedsReview.
- Como o reader atual rejeita WAVE float e codecs comprimidos, NaN/Inf não são representáveis no PCM inteiro suportado; não afirmar detecção de NaN/Inf. FLAC segue bloqueado. Não baixar modelo nem integrar separador neural.
- Sem UI/XAML/player/Holyrics/layout. Ordem Principal → CI completa → Equipe → CI completa. Pontuação permanece 92/100.


## Pré-registro de retomada D1d → D2 → E1 (07/12/2026)

Pedido do usuário: continuar exclusivamente Lyravoxen Windows nas branches feature/ai-sync-original-left (Principal) e feature/ai-sync-equipe-right (Equipe), preservar layouts aprovados, não alterar main, não mesclar automaticamente e avançar o máximo possível com evidências reais.

Auditoria confirmada nesta sessão:
- Principal D1d: SHA de código 4dfd38bbec46a9a661b13d1b8ae77d0f69d657f5; CI #2729 / run 47933265198 COMPLETED/SUCCESS.
- A CI publicou três artefatos: Windows x64 ID 16111896468 (87,963,457 bytes); Portable ID 16112340420 (87,961,945 bytes); Installer ID 16110217942 (62,515,198 bytes). Todos não expirados na consulta.
- Branch principal avançou depois por commit documental 06d1a1c41fb8765ab5970c56b2d2aa28ae6c66a9. Não confundir HEAD documental com SHA testado.
- D1d não está espelhada na Equipe: WaveAudioSignalAnalyzer.cs retorna 404 na branch feature/ai-sync-equipe-right. Head da Equipe consultado: 125fb5611208fe2b0d897f6db7d128c40b0249ac (documental/pré-registro D1d).
- O workflow .github/workflows/windows-build.yml consultado na Equipe inclui Equipe mas não Principal no filtro push e job build; tem workflow_dispatch. Não presumir execução automática para Principal via push nesse workflow. concurrency usa cancel-in-progress: true; não empilhar pushes na mesma branch.
- A análise de sinal PCM cobre peak, RMS, DC offset, clipping fraction, near-silence fraction; suporte PCM inteiro 8/16/24/32; flags apenas diagnósticas. WAVE float, FLAC e codecs comprimidos seguem fora do escopo.
- A regra de layout em docs/WINDOWS_LAYOUT_RELEASE_POLICY.md foi lida: sempre manter Principal + Equipe, preservar XAML/layouts, validar CI completa e artefatos; quatro pacotes mínimos (instalável + portable nas duas variantes).
- O AGENTS.md foi lido; exige registros antes de implementar, sem reescrever história. As leituras das quatro docs centrais em Equipe foram bem-sucedidas. Alguns arquivos auxiliares solicitados não foram encontrados na branch, registrar lacuna se necessário.
- WordCueAligner atual é alinhador ASR/lexical sequencial, normaliza com regex ASCII após remoção de diacríticos; não é alinhador fonético PT-BR nem medidor de confiança acústica. Nenhum arquivo de fonemas encontrado pelo code search (o code search retornou vazio, evidência não conclusiva).
- Pontuação musical oficial permanece 92/100. Sem áudio real PT-BR, sem dupla anotação humana, sem seis execuções B2, sem aceite físico Windows/Holyrics nesta sessão.
- Próximos arquivos planejados: portar D1d seletivamente para Equipe após pré-registro; criar testes D2 de ocorrências/refrões/ordem/drift sem inventar timestamps; projetar E1 como roteador que nunca substitui o original e força NeedsReview em divergências. D2/E1 precisam de arquitetura e testes específicos, não prometer precisão fonética sem motor comprovado.
- Não alterar MainWindow.xaml, geometrias, worker, layouts ou main. Não implementar engine fonética externa nem baixar modelos até licença/runtime/compatibilidade e comparação controlada validados.


## Pré-registro de continuidade D1d → D2 → E1 — 07/12/2026
Protocolo: seguir AGENTS.md e docs/WINDOWS_LAYOUT_RELEASE_POLICY.md antes de qualquer implementação. Pedido do usuário: Lyravoxen Windows apenas; manter branches Principal/Equipe separadas; preservar layouts; não alterar main nem realizar merge; não repetir builds aprovados.

Auditoria GitHub:
- D1d Principal código SHA 4dfd38bbec46a9a661b13d1b8ae77d0f69d657f5; CI #2729/run 47933265198 COMPLETED/SUCCESS.
- Artefatos dessa CI: Windows x64 ID 16111896468 (87,963,457 bytes); Portable ID 16112340420 (87,961,945 bytes); Installer ID 16110217942 (62,515,198 bytes); todos não expirados na consulta.
- HEAD documental posterior da Principal: 06d1a1c41fb8765ab5970c56b2d2aa28ae6c66a9. Não confundir SHA documental com SHA validado pela CI.
- Equipe ainda não contém src/Lyravoxen.Desktop/Services/WaveAudioSignalAnalyzer.cs (consulta 404). HEAD documental consultado da Equipe antes dos novos registros: 125fb5611208fe2b0d897f6db7d128c40b0249ac.
- Quatro documentos centrais foram lidos na Equipe e atualizados em commits separados antes de qualquer implementação: MEMORIA_CONTINUA, RETOMADA_ATUAL, AI_LYRICS_SYNC_ENGINE_PROGRESS e D1_VOCAL_SEPARATION_ARCHITECTURE.
- Workflow .github/workflows/windows-build.yml lido na Equipe: evento push inclui Equipe, não Principal; job build também não inclui Principal em push. workflow_dispatch está habilitado. concurrency group por ref tem cancel-in-progress=true. Não empilhar pushes; Principal precisa de disparo por workflow_dispatch seguro para validação futura.
- AGENTS.md e WINDOWS_LAYOUT_RELEASE_POLICY.md lidos. Preservar os dois XAML e as geometrias; artefatos de ambas as variantes necessários.
- D1d analisa WAV PCM inteiro 8/16/24/32 em streaming e calcula peak, RMS, DC offset, clipping e near-silence. Flags apenas diagnósticas; WAV float, FLAC e comprimidos seguem fora do parser.
- WordCueAligner existente é lexical/ASR e normaliza para ASCII após remover diacríticos; não é alinhador fonético PT-BR nem confiança acústica calibrada.
- B2 ainda sem corpus real: faltam 3 gravações cantadas PT-BR autorizadas, 2 anotações independentes por gravação, 2 execuções por gravação (6 execuções), adjudicação e medições comparativas; falta aceite físico Windows/Holyrics/projeção.
- Progresso funcional permanece 92/100. Não acrescentar pontos por CI sintética.
- Próximas etapas: D1d Equipe seletiva após confirmar os mesmos testes e referências locais; D2 com ocorrências/refrões/ordem/drift e contrato explícito sem inventar tempo; E1 router com comparação, preservação do original e NeedsReview obrigatório. Não reivindicar fonemas PT-BR até existir um motor implementado e avaliado. Não baixar modelos/weights antes de licença, hash, runtime e compatibilidade.


## D1d — portagem de código e regressão Equipe (07/12/2026)
- Pré-registro documental desta etapa está nos quatro documentos da Equipe, com commits prévios 340e1fae (memória), 15bb365c (retomada), 0bc55e90 (progresso) e 93d36cd1 (arquitetura).
- Portado somente WaveAudioSignalAnalyzer.cs da implementação Principal (blob de origem 4c51c11d) para Equipe: commit 6713ba1821cb09cf0d16bee5befb9b00c988fc7f.
- Adicionado Compile Include ao OfflineTests: commit 6a426a050f3e8060086ee3c6facde0d883f8d869.
- Adicionadas assertions independentes para PCM saudável, silencioso e clipping: commit be6c46215d0f0af1153a87ac0e5bc770bf32364c.
- A CI completa ainda não foi acionada/verificada. Não declarar D1d Equipe concluída até confirmar cloud tests, build Windows e artefatos desta execução.
- Próxima ação: revisar arquivo/testes e atualizar os quatro documentos com resultado; depois disparar validação apenas da Equipe, evitando concorrência. O workflow atual possui cancel-in-progress=true.

## D1d Equipe — correção baseada em falha comprovada (07/12/2026)
- CI #2732/run 47936829219 no commit be6c46215d0f0af1153a87ac0e5bc770bf32364c falhou exclusivamente no job cloud-worker-tests, etapa Test offline media service; job Windows foi skipped e nenhum artefato foi gerado.
- Log exato: CS0103 em Program.cs linhas 585, 595 e 601; CreatePcmWave não existia no Program.cs da Equipe.
- Comparação com a Principal demonstrou helper existente MakePcmWav(short[]). Corrigidos somente os testes D1d para reutilizar esse helper existente, preservando serviço e produção.
- Correção commit f40834fa2636b73b168b6c36a4645939b0fadbf0. Necessária nova CI para confirmar a correção.
- As execuções intermediárias #2730 (serviço) e #2731 (csproj) foram canceladas por pushes subsequentes no mesmo grupo de concurrency; não usar como validação.
- Workflow ainda precisa incluir Principal nos eventos push e no job build. A inclusão seletiva de Principal+Equipe foi registrada em workflow commit 56029b0a48bf255f077039b7d858d9c55f731b39, mas nenhuma CI foi acionada após essa alteração nesta anotação.

## D1d Equipe — segunda correção baseada no log CI (07/12/2026)
- CI #2734/run 47936971144, SHA f40834fa2636b73b168b6c36a4645939b0fadbf0, falhou em Test offline media service por símbolos/escopo não existentes no arquivo Equipe: sourceDir e MakePcmWav (CS0103); build Windows não iniciou e não houve artefatos.
- A versão Principal demonstrou o helper MakePcmWav dentro do escopo local do teste, não acessível pelo ponto de inserção usado na Equipe. A correção anterior usou referências inválidas por inferência de outra variante.
- Testes D1d foram reescritos na Equipe usando o root temporário e MakeWav helper local já existente nessa branch. Commit: a202a23b5ca4a9f55e734a42de13c47ef9b8f3fc.
- Necessária nova CI. Não atribuir D1d Equipe aprovado e não reutilizar artefatos anteriores. Revisar próxima falha pelo log exato antes de editar.
- Commits de documentação imediatamente anteriores mantêm o detalhe histórico da primeira falha e correção.

## D1d Equipe — terceira correção de fixture (07/12/2026)
- CI #2735/run 47937078195 no SHA a202a23b5ca4a9f55e734a42de13c47ef9b8f3fc falhou em cloud-worker-tests/Test offline media service, sem execução de build Windows e sem artefatos.
- Erro exato: CS0103 MakePcmWav não existe no escopo no ponto onde os testes D1d foram inseridos. A helper existente na Principal é escopada dentro de outro bloco e não pode ser presumida acessível na Equipe.
- Correção: D1d agora usa um helper local BuildD1dPcmWav, definido no próprio bloco de teste, para construir fixture WAV PCM 16-bit mono; arquivos de fixture ficam no root temporário existente. Commit cf05a63620b5bbc1a65cc93a7412b088f4f73392.
- A próxima CI deve confirmar compilação e execução das assertions; D1d Equipe continua pendente até SUCCESS e artefatos.

## Observação de runner CI #2736 (07/12/2026)
- Run 47937188019, SHA cf05a63620b5bbc1a65cc93a7412b088f4f73392: no último estado consultado, job cloud-worker-tests permanece in_progress; steps 7–13 SUCCESS; step 14 Install Playwright Chromium in_progress; Test public request form e Test mobile remote page ainda pending; build Windows depende do job cloud e ainda não iniciou; nenhum artefato disponível na consulta.
- A consulta via API repetida não avançou o updated_at após 22:44:14Z, mas isso não é evidência suficiente para cancelar/reiniciar o run. Não fazer push concorrente nem declarar CI pendente permanentemente. Próxima sessão deve verificar run #2736 antes de qualquer novo push.
## Portagem seletiva D2-A/D2-B/E1-A para Equipe — 07/12/2026
- Serviços adicionados sem tocar em layouts/XAML: `LyricOccurrenceIndexer.cs` (commit 2cfc5c7c49d5b005469bb2148ee468d6cb0089a9) e `LyricEngineShadowRouter.cs` (commit e37002981d13ed58a02f59d18ddf4c308ba3e6f9).
- OfflineTests csproj atualizado para compilar ambos: commit 9537642719a498a1b75d7d5722f30737bfae74f0.
- Casos de teste D2-B e E1-A portados seletivamente ao Program.cs da Equipe: commit a1db4b3ea3237a8e392c7a8462b57663c7eceda3. A portagem preservou os testes D1d locais já existentes, incluindo o helper BuildD1dPcmWav.
- Não houve substituição integral de Program.cs ou csproj; os deltas foram acrescentados aos arquivos próprios da Equipe.
- CI ainda não disparada para estes commits. A CI D1d #2736 continuava ativa na última leitura, então não empilhar push na branch Equipe antes de encerrar o run.
- Paridade de código/testes proposta concluída no working tree Git, mas aceitação depende de CI e inspeção de diff; não declarar D2-B/E1-A concluídos/validados.

## D2-B/E1-A na Equipe — preservação dos testes D1d (07/12/2026)
- Portagem seletiva inicial dos serviços e testes D2-B/E1-A executada nos commits já registrados nesta seção.
- Revisão comparativa identificou que a cópia de blocos de teste não incluía as assertions de sinal PCM D1d específicas da Equipe. Para não regredir D1d, foram restauradas as três assertions (sinal saudável, silêncio e clipping) com helper self-contained `BuildD1dPcmWav` local ao bloco novo, preservando também as fixtures e helper existentes da Equipe.
- Commit corretivo de testes: `73402237d1ffc7c8f905a307a0cfab1e7294fa7b`.
- Inspeção estática pós-edição: delimitadores de bloco equilibrados; testes D1d, D2-B e E1-A presentes; helper auto-contido presente. Isso não substitui compilação.
- CI #2736 ainda estava em andamento na última observação; não iniciar novo push/re-run até terminar por causa de cancel-in-progress.

## Avanço D2-B fix / D2-C / S1-A / V1-A — 07/12/2026
- D2-B: corrigido cálculo de `StanzaIndex`. A implementação anterior verificava a linha atual (que contém o token) e não contava a linha vazia anterior; agora conta as linhas vazias cruzadas ao avançar para a próxima linha e colapsa sequências de linhas vazias em uma única fronteira de estrofe. Compatível com LF/CRLF. Commit Principal/Equipe do indexer: blob final `212c697e3f6df6ab2016e84a463d9af86b84f0ad`.
- D2-C: novo `VocalAlignmentDiagnosticsService.cs` gera janelas determinísticas por número de palavras, matched/missing/extra, offset inicial/final e drift observado por trecho. Tokens extras são atribuídos a uma única janela (após a ocorrência correspondente anterior), sem duplicação. NeedsReview permanece true; só compara timelines já temporizadas e não mede fonemas/precisão acústica.
- S1-A: novo `LyricSyncBenchmarkService.cs` exige duas anotações humanas independentes (não adjudicadas), exatamente uma referência adjudicada e ao menos duas execuções da mesma versão de engine para cada gravação. Calcula latência mediana/P95/máxima, precisão/cobertura lexical, omissões/extras e mediana do drift. Sem os insumos humanos reais, não produz métricas.
- V1-A: novo `TechnologyEngineRegistry.cs` valida manifesto local (ID/nome/versão/origem HTTPS ou file/licença/SHA-256/runtimes/data), verifica hash de payload e compara versões/compatibilidade, guardando o manifesto atual como rollback. Não baixa, instala, executa ou promove engines.
- Testes sintéticos adicionados ao OfflineTests para D2-C, S1 e V1; a cobertura de D1d e os casos anteriores D2-B/E1 foram preservados. Inspeção estática confirmou inclusões no csproj, marcadores de testes e delimitadores equilibrados; nenhum `dotnet`/CI foi executado após esses commits nesta rodada.
- Paridade de implementação/testes preparada nas branches Principal e Equipe; exige CI completa em cada SHA antes de aprovação. Não alterar layouts/XAML, main ou fazer merge. Progresso oficial permanece 92/100.
- Pendências: revisão compilada/CI, validar edge cases do comparador/benchmark, integrar router a executores reais apenas após contratos de runtime, D2-D contrato fonético, corpus autorizado de três gravações PT-BR com duas anotações independentes cada, adjudicação, seis execuções e teste físico Windows/Holyrics/projeção.


## Auditoria e marco D2-B/D2-C/S1-A/V1-A — CI #2794/#2795 aprovada (2026-12-07)

### Pedido e decisões
- Pedido do usuário: avançar o máximo possível em lotes Windows, evitar repetir CI/testes aprovados, preparar os testes reais acústicos e preservar toda a continuidade no GitHub.
- Decisões aprovadas mantidas: somente branches `feature/ai-sync-original-left` (Principal) e `feature/ai-sync-equipe-right` (Equipe); não alterar `main`, não fazer merge automático, preservar layouts/XAML, manter WhisperX como baseline sem substituição sem benchmark.
- Proposta técnica do agente nesta etapa: fechar primeiro contratos de evidência fonética, execução shadow isolada e persistência do registro, mantendo aprovação humana explícita. Esta proposta não autoriza troca de engine nem mudança visual.

### Auditoria CI — resultados reais
- Principal: HEAD funcional `632ef8179edb396cca395eee71e07a8a6d23dd51`; Actions #2794 / run `47948916131`; jobs `cloud-worker-tests` (147081530506) e `build` (147082388936) COMPLETED/SUCCESS.
- Equipe: HEAD funcional `dcc68f7bae081d299b204dbbf438a79a1b49fa40`; Actions #2795 / run `47948996510`; jobs `cloud-worker-tests` (147081797086) e `build` (147082674516) COMPLETED/SUCCESS.
- Cloud CI validou Test offline media service, Help coverage, C# static checks, AI technology parity, asset/worker payload integrity, WhisperX evaluator diagnostics, Cloudflare Worker, Playwright Chromium, formulário público e página remota móvel. Na Principal os logs reportam formulário 25 ok/0 falhas e celular 160 ok/0 falhas; as etapas equivalentes da Equipe terminaram success.
- Build Windows dos dois runs terminou SUCCESS.
- Artefatos Principal: Windows x64 ID 16118690381 (87,981,618 bytes); portable ID 16116953058 (87,982,477 bytes); installer ID 16115834900 (62,536,415 bytes).
- Artefatos Equipe: Windows x64 ID 16116144377 (88,008,801 bytes); portable ID 16118865178 (88,008,286 bytes); installer ID 16118920184 (62,544,619 bytes).
- Todos não expirados na consulta; expiração 2027-03-07. SHA-256 de ZIP/EXE ainda não calculado. Não alegar hashes.
- Observados avisos não bloqueantes de depreciação Node 20 em actions/* e depreciação do módulo punycode; registrar backlog de atualização de actions/runtime, sem tratar como falha deste run.

### Limites funcionais constatados por leitura dos serviços
- D2-B: indexador lexical fornece identidade global, ocorrência repetida, linha/estrofe, grafia e offsets de origem, inclusive LF/CRLF. Não reconhece fonemas, nem rótulos semânticos de seção.
- D2-C: diagnóstico segmentado contabiliza matches/omissões/extras, offsets e drift observado em timelines já existentes. Não estima qualidade acústica.
- E1-A: shadow router preserva timeline original, mede divergência lexical/temporal, trata falha/timeout relatados, NeedsReview obrigatório e limita comparações LCS a 4.000.000 células. Ainda recebe resultados já produzidos; não cria processos, não executa engine, não gerencia timeout real, isolamento ou fallback real.
- S1-A: avaliador exige duas anotações humanas independentes, uma referência adjudicada e pelo menos duas execuções por gravação/versão; calcula métricas lexicais e latência. Não coleta nem cria corpus e não fornece métricas quando os gates não são atendidos.
- V1-A: registry valida manifestos, versão, licença, origem, SHA-256, runtimes e avaliação de upgrade/rollback de manifesto. Ainda não é persistente, não instala/atualiza engine e não faz rollback de payload.

### Estado e score
- Score funcional oficial permanece 92/100. CI verde e testes sintéticos não equivalem a precisão acústica nem aceite em culto/projeção.
- Não afirmar D2 completo: D2-D (evidência fonética/avaliação por fonema) não está integrado a alinhador acústico calibrado.
- Não afirmar E1 completo: executores reais, isolamento, timeout/cancelamento, fallback e UI/revisão humana ainda pendentes.
- Não afirmar S1 benchmark definitivo: faltam três gravações autorizadas cantadas PT-BR, duas anotações independentes por gravação, adjudicação, duas execuções por gravação (seis), métricas reais e pacote de auditoria.
- Não afirmar V1 completo: faltam persistência, histórico imutável, instalação/upgrade controlados, validação de assinatura/proveniência, rollback de runtime e testes de recuperação.
- Falta teste físico Windows 10/11 em máquina real, Holyrics, troca de música, projeção e estabilidade de sessão.

### Próxima implementação planejada (não declarar concluída até commit/CI)
- D2-D: contrato versionado de evidência fonética PT-BR, com token/ocorrência, IPA ou sequência de fonemas, origem da transcrição, confiança por fonema separada de score lexical, alinhamentos/intervalos, convenções para vogais nasais, encontros consonantais, clíticos e repetições; UNKNOWN permitido e NeedsReview por padrão; nenhuma confiança acústica inventada. Contrato não alegará avaliação fonética sem backend suportado.
- E1-B: interface de executor com processo filho isolado, argumentos sem shell, diretório de trabalho exclusivo, timeout wall-clock, cancelamento, limites de memória/CPU, captura stdout/stderr, validação de saída, path sandbox/reparse guard e fallback seguro; retorno shadow sempre separado do timeline original.
- V1-B: armazenamento JSON versionado/atômico do registry, histórico append-only, migração de schema, validação de arquivo/hash, restauração transacional de manifesto e rollback controlado, sem download automático nesta etapa.
- S1-B: manifesto e estrutura de pacote de corpus anonimizado/autorizado, formato de anotação e adjudicação, checklist de consentimento/licença e gerador de relatório que recusa conjunto incompleto. Sem gravações reais ainda, nenhuma métrica de produção.
- Portar por commit seletivo para as duas branches e validar CI de cada SHA, sem tocar XAML/layout.
- Não empilhar push se workflow concurrency cancel-in-progress estiver ativo; fazer uma branch por vez e confirmar runs/artifacts por SHA.

### Próxima ação do usuário para testes reais
- Selecionar três gravações cantadas PT-BR para as quais tenha autorização de uso e disponibilizá-las, com letra exata de cada gravação. O fluxo exige duas anotações independentes por gravação e uma adjudicação humana por gravação; as duas execuções do engine são feitas sobre cada gravação. Não usar dados sintéticos para score.
- Separadamente, executar artefatos em Windows 10/11 e verificar abrir app, Assistente IA, sincronizar letra, avançar/voltar, saída de projeção/Holyrics, desconectar/reconectar e estabilidade prolongada.

### Regra de continuidade
- Antes de cada lote: AGENTS.md e os documentos centrais de continuidade/política; pré-registro no histórico e retomada antes de editar implementação. Depois de cada marco: atualizar os quatro documentos. Preserve todo o histórico anterior, acrescente esta seção e não reescreva o passado.


## PRÉ-REGISTRO — lotes D2-D / E1-B / S1-B / V1-B (2026-12-08)
Pedido do usuário: avançar lotes maiores e preparar teste acústico PT-BR real sem reiniciar nem modificar layouts.
Escopo desta implementação: contratos e serviços internos sem UI/XAML; evidência fonética versionada e fail-closed; execução local por processo sem shell, timeout/cancelamento e saída limitada; registry local persistente com escrita atômica e histórico/rollback de manifesto; validador de manifesto para corpus PT-BR de exatamente três gravações, consentimento e SHA-256.
Arquivos planejados: `src/Lyravoxen.Desktop/Services/PhoneticEvidenceContract.cs`, `src/Lyravoxen.Desktop/Services/EngineExecutorContract.cs`, `src/Lyravoxen.Desktop/Services/PersistentTechnologyEngineRegistry.cs`, `src/Lyravoxen.Desktop/Services/BenchmarkCorpusManifest.cs`; OfflineTests csproj/Program.cs. A execução do engine não é uma sandbox de segurança do Windows e requer política de isolamento OS para produção. O rollback desta etapa reverte manifesto, não payload instalado. Nenhuma métrica de produção será calculada sem anotações/adjudicação e seis execuções reais.



## PRÉ-REGISTRO — lote E1-B/D2-D/S1-B/V1-B (2026-12-08)
- Pedido: concluir o máximo possível de contratos testáveis e preparar entrada nos testes acústicos reais. Escopo exclusivo Windows, duas branches oficiais, sem mudança XAML/layout, main ou merge.
- Implementações em andamento: contrato de evidência fonética PT-BR ligado a ocorrências exatas de letra; executor local sem shell com timeout/cancelamento e captura limitada; registry persistente com histórico e rollback apenas de manifesto; manifesto de corpus PT-BR com consentimento/direitos e SHA-256.
- Testes planejados: Unknown/Available/invalid phonetic evidence; preservação da grafia/ocorrência; persistência e rollback do registry; corpus de três itens e recusa incompleta; execução local fixture sem shell. A execução de teste deve ocorrer em CI; dotnet local não está disponível neste ambiente.
- Limites: processo filho não equivale a sandbox OS; timeout real/isolamento OS e fallback integrado ao WhisperX seguem pendentes. Contrato fonético não inclui alinhador por fonema nem modelo acústico adicional. Rollback de manifesto não restaura payload de engine. O manifesto do corpus verifica hash/paths/consent references mas não coleta/anonimiza dados.


## Implementação em revisão — lote E1-B/D2-D/S1-B/V1-B (2026-12-08)
- Serviços adicionados de forma espelhada: `PhoneticEvidenceContract.cs`, `EngineExecutorContract.cs`, `PersistentTechnologyEngineRegistry.cs`, `BenchmarkCorpusManifest.cs`.
- OfflineTests csproj foi atualizado nas duas branches para compilar os quatro serviços; Program.cs recebeu fixtures para estado Unknown e Available de evidência fonética, recusa de mismatch de ocorrência/idioma/NeedsReview, persistência de versões/rollback de manifesto, corpus de três entradas com hash correto e recusa de corpus incompleto, e execução local de um processo-fixture sem shell.
- Verificação de conteúdo confirmou os quatro serviços e csproj byte-a-byte idênticos nas duas branches. Program.cs também foi sincronizado para conteúdo idêntico após corrigir fixture duplicada.
- Ainda não validado por dotnet/CI. Não marcar lotes concluídos antes de run CI para os SHAs finais. Score permanece 92/100.
- Revisão estática detectou necessidade de conferir o escape de newline em `EngineExecutorContract.cs` e garantir que fixture echo receba comando correto. Corrigir antes de disparar CI.


## Lote D2-D / E1-B / S1-B / V1-B — código e testes em validação CI (2026-12-08)
- Serviços implementados nas duas branches: `PhoneticEvidenceContract.cs` (schema PT-BR ligado a WordIndex/OccurrenceNumber/grafia original; IPA, evidência por fonema, tempos/confiança opcionais; NeedsReview obrigatório e estado Unknown explícito); `EngineExecutorContract.cs` (ProcessStartInfo sem shell, ArgumentList, diretório de trabalho absoluto, timeout/cancelamento, stdout/stderr limitados, encerramento da árvore via WorkerProcessLifecycle); `PersistentTechnologyEngineRegistry.cs` (JSON local versionado, revisão, histórico, escrita temporária/atômica, rollback de manifesto); `BenchmarkCorpusManifest.cs` (exatamente três gravações PT-BR, consentimento/direitos, paths relativos confinados, sem reparse point e SHA-256 físico).
- Testes do OfflineTests adicionados: evidência Unknown e Available; rejeição de idioma/NeedsReview/mismatch de ocorrência; persistência entre instâncias e rollback de manifesto; manifesto de três itens com hash e rejeição de dois itens; executor de processo fixture sem shell.
- Correção durante revisão estática: marca de truncamento de saída do executor escapada como `\n` literal C#; fixture de processo duplicada/removida e teste de execução garantido. Arquivos de serviço e csproj confirmados idênticos nas duas branches; Program.cs também alinhado byte-a-byte antes dessa última correção e novamente verificado após portagem.
- Commits de implementação foram registrados no histórico da branch (ver commits recentes da branch); a CI ainda precisa confirmar compilação e execução. Não alegar aprovação local: este ambiente não dispõe de dotnet.
- Limite explícito: executor cria processo filho, mas não é sandbox OS; CPU/RAM/job object e ACL/low-integrity/AppContainer ainda requerem hardening Windows. Não conecta automaticamente outro engine nem integra fallback em produção. Contrato fonético não prova que o modelo gera evidência fonética confiável. V1 rollback restaura somente manifesto, não executáveis/pesos. S1-B valida o pacote, não gera rótulos nem métricas.
- Score permanece 92/100. Faltam três gravações autorizadas, seis execuções (duas por arquivo), duas anotações independentes e adjudicação por gravação, benchmark humano/acústico, e ensaio físico Windows/Holyrics.
- Próximo passo: validar CI exata de cada SHA. Corrigir somente falhas reais. Depois integrar E1 com o WhisperX atual e a UI de revisão sem mudar layout; implementar limites nativos Windows e restauração/rollback de payload; completar D2-D apenas com backend que emita fronteiras fonéticas validadas.


## PRÉ-REGISTRO — correção do teste remoto móvel (2026-12-08)
- HEAD Equipe: `8ffb741af63f3d33ecc36215eb886d40dba95281`; CI #2826 falhou no SHA anterior `77325963e0a88ba66c3bea2cc2612fbe6eb3644a` somente na assertion `controle remoto indica sincronização de identidade exata pronta` de `tests/js/phone.test.mjs` (217 ok, 1 falha). Build Windows foi skipped por dependência.
- Causa provável confirmada pelo fluxo do teste: aguarda `confirmbox` oculto antes de aguardar o `pollLive()` assíncrono; o elemento já inicia oculto. Ajuste planejado: esperar explicitamente `#nstatus` conter `Sincronização salva pronta` antes das assertions relacionadas.
- Arquivo planejado: `tests/js/phone.test.mjs` somente; aplicar nas duas branches. Não tocar no app, `MainWindow.xaml`, launch screen, navegação ou layout. Após pré-registro, alterar teste e executar CI em cada variante.
- Pendências acústicas e físicas continuam: três gravações autorizadas PT-BR, seis execuções, duas anotações independentes por gravação, adjudicação e teste Windows/Holyrics/projeção. Score 92/100.


## CI #2828 — Equipe concluída (2026-12-08)
- HEAD validado: `77e75e4c1364e5e2ff93fbb93efc2aee85dcaaa9`; run `47977289282` / #2828 COMPLETED/SUCCESS; jobs `cloud-worker-tests` e `build` SUCCESS.
- Correção Playwright: espera explícita por `#nstatus` conter `Sincronização salva pronta` antes de validar a confirmação; página remota móvel passou. O ajuste foi aplicado nas duas branches.
- Artefatos: Windows x64 ID `16131695872` (88,028,715 bytes); portable ID `16131277285` (88,026,725 bytes); installer ID `16131720834` (62,553,197 bytes). Todos não expirados na consulta.
- Pendência visual: CI executa `New-Splash.ps1` para gerar `LyravoxenSplash_Compact.png`, atualmente referenciado no `.csproj`. O repositório também contém splash Windows 1920x1080 e oficial 1080x1920 não referenciados. Confirmar qual é o splash Windows aprovado antes de declarar entrega visual final.
- Não houve alteração de layout/XAML ou launch nesta correção. Score 92/100; testes reais PT-BR e Holyrics continuam pendentes.


## NOVA DIRETRIZ APROVADA — Identidade musical, sincronização sem erro e Estúdio IA (2026-12-08)
- Usuário esclareceu falha crítica: vídeo em reprodução e letra exibida eram músicas completamente diferentes, não simples drift temporal. Hipótese a investigar: associação indevida por equivalência/cache; causa raiz ainda não comprovada.
- Regra fail-closed: identidade da gravação e letra devem ser verificadas antes do alinhamento/projeção. Sem certeza, bloquear nova letra e preservar última projeção válida. Nunca projetar letra de outra música.
- Um único estado/timeline deve alimentar player, prévia e projeção. Cache por video ID + fingerprint do áudio analisado + hash da letra + versão de modelos/pipeline; não reutilizar equivalência aproximada sem prova.
- Preparação automática aprovada em Ao Vivo, Próxima Música e Pedidos; botão IA no Ao Vivo passa a diagnosticar/corrigir sessão atual, não navegar para a aba IA.
- Projeção por buffer de 3/4/5 linhas, sem duplicar ocorrência, respeitando repetições reais da música. Holyrics exige ACK/confirmação real de envio/encerramento.
- Pesquisa técnica registrada em docs/AI_RELIABILITY_AND_STUDIO_ROADMAP.md: Chromaprint/AcoustID como fingerprint auxiliar; turbo-lyrics, Singhouse/lyricsync, UltraStarKaraokeMaker e WhisperX/wav2vec2 como candidatos a benchmark PT-BR; MelBand-RoFormer/BS-Roformer e pymss para separação opcional; MOSS-Music como segunda opinião experimental pesada; ComfyUI e Wan2.1 como candidatos ao Estúdio IA.
- Estúdio IA aprovado: área central ampla de pesquisa/criação/visualização e navegação lateral para Música, Pesquisa, Imagens, Vídeos/Animação, Projetos e Motores/Atualizações. Pesquisa não pode ser apenas navegador externo.
- Compatibilidade: diagnóstico AVX/AVX2, memória/GPU, dependências Whisper DLL; perfil CPU sem AVX2 e fallback. Não presumir que presença de DLL significa carregamento válido.
- Testes bloqueantes: caso de letra de outra música deve ser rejeitado; três gravações PT-BR autorizadas, seis execuções, duas anotações independentes/adjudicação e ensaio físico Windows/Holyrics.
- Score continua 92/100. Pesquisa não significa implementação; tecnologias devem passar auditoria de licença, hardware e benchmark.
- Preservar Principal/Equipe, não alterar main, não fazer merge, não tocar Android/APK. Detalhes, URLs, licenças, critérios e ordem de lotes estão no documento técnico.


## Hotfix fail-closed — bloqueio de letra de gravação não verificada (2026-12-08)
- Inspeção do código encontrou uma rota de risco concreta em `LyricsPreviewService.CheckAsync`: `FindEquivalentSavedVideo` podia retornar a ficha/cues de outro VideoId como `Availability.Library`, com base em título/canal, e armazenar esse resultado sob o VideoId consultado. Isso é compatível com o sintoma relatado (músicas diferentes), embora o log fornecido não prove sozinho que essa rota específica foi a causa da letra exibida.
- Alteração aplicada nesta branch: equivalência de outra gravação permanece somente como candidata/log para revisão; não retorna mais a ficha salva como letra do destino.
- Alteração aplicada em `MainWindow.xaml.cs`: cues sincronizados do catálogo LRCLIB não são enviados automaticamente à projeção enquanto `SourceVideoId` não comprovar identidade exata com o vídeo atual. O resultado permanece candidato; a projeção automática é bloqueada.
- Comportamento intencional temporário: pode tocar vídeo sem letra automática quando a gravação não está validada. É preferível não projetar do que projetar letra de música diferente. A próxima implementação deve substituir este bloqueio por validação acústica forte e não por fuzzy title matching.
- Principal: serviço commit `4bbdd54c1c74b34b38a24ee2a06f0a366db224b7`; MainWindow commit `e316f94ddd9474a96a4bedcf30eafc214f777d59`.
- Equipe: serviço commit `d8f85da671bf1a0b8ad386e863f4b3eec343e623`; MainWindow commit `3a95a7bc66fe7227f57d722484156ee159b3cd8a`.
- CI e compilação destas alterações ainda pendentes de confirmação. Não considerar hotfix validado até CI verde e teste de regressão de letra de outra música.
- Não alterados: layouts, XAML, main, merge, Android/APK. Score oficial permanece 92/100.


## Diretriz do usuário — Plataforma IA modular e upgrades (2026-12-08)
- Usuário exige implementar, não apenas pesquisar, as melhores tecnologias internacionais e brasileiras aplicáveis ao Lyravoxen Windows, com experiência em português brasileiro e possibilidade de upgrade contínuo sem reconstruir o app.
- Botão de atualização deve pesquisar internet/upstream, exibir melhorias, changelog/versão, compatibilidade e licença; preparar upgrade verificado e oferecer rollback. Nunca ativar release sem hash/assinatura/licença/health check. Não executar scripts ou custom nodes arbitrários.
- Estúdio IA aprovado: rail lateral e workspace central amplo, com IA Musical, Pesquisa, Imagens, Vídeos, Projetos, Motores e Atualizações; prompt PT-BR, prévias, fila, progresso, cancelamento, histórico, logs, hardware/estado local e online.
- Imagem de preview criada em 2026-12-08 é conceito visual, não screenshot de build. Context search não recuperou screenshot original da aba; identificou o painel antigo `MainWindow.AiQuickPanel.cs` com pesquisa local, WebView2 e setup WhisperX.
- Novo código adicionado nas duas branches: `MainWindow.AiStudioWorkspace.cs` (shell e painéis); `AiEngineUpdateCatalogService.cs` (consulta GitHub releases/commits e download de release asset com allowlist HTTPS + SHA256 em staging). Entrada antiga encaminha para novo workspace.
- Estado honesto: pesquisa de versões e staging verificado estão implementados no serviço; ativação automática, assinatura TUF/Sigstore, rollback e adapters reais ComfyUI/Wan ainda pendentes. Não afirmar que motor já está instalado/atualizado.
- Fontes prioritárias e arquitetura detalhadas em `docs/AI_PLATFORM_AND_UPGRADE_ROADMAP.md`, incluindo Singhouse/lyricsync, turbo-lyrics, sherpa-onnx, whisper.cpp, faster-whisper, MMS_FA, Qwen3-ASR/utasub, MOSS-Music, Chromaprint/AcoustID, MelBand/BS-RoFormer, Demucs, ComfyUI, Wan2.1, FFmpeg, ONNX Runtime, OpenVINO, TUF e Sigstore/Cosign.
- Plano de lotes S0-S7, M1-M9, C1-C6, P1-P4 e V1-V6. Estado, critérios e pendências no roadmap.
- Preservar Principal `feature/ai-sync-original-left` e Equipe `feature/ai-sync-equipe-right`; não alterar main, não fazer merge, não tocar Android/APK. Validar CI/build em ambas. Score continua 92/100 até evidências reais.


## Complemento — tecnologias brasileiras PT-BR (2026-12-08)
- mVocalToolkit (Megageorgio) adicionado como candidato prioritário de adapter: API local, jobs com progresso/cancelamento, SOFA/HubertFA/TIFA, WFL-ASR/MCFL, mRefinerModel e catálogo dinâmico; MIT no código, engines/modelos com licenças separadas. https://github.com/Megageorgio/mVocalToolkit
- UltraStarKaraokeMaker (walterfr, Fortaleza-CE) avaliado para Windows e pipeline local; código MIT, mas MMS_FA padrão CC-BY-NC 4.0. Não redistribuir peso NC sem autorização; alternativa Whisper documentada. https://github.com/walterfr/UltraStarKaraokeMaker
- UFPAlign/FalaBrasil/UFPA adicionado como referência de fonemas/sílabas/palavras PT-BR; upstream Linux-only, portanto não instalar no Windows sem port próprio. https://github.com/falabrasil/ufpalign
- Team-BRAPA/DiffSinger é síntese vocal PT-BR, não sincronizador; fica para futuro módulo de criação, condicionado à licença de cada voz/modelo. https://github.com/Team-BRAPA/BRAPA-DiffSinger
- Catálogo de atualização recebeu mVocalToolkit, USKMaker e UFPAlign nas duas branches.


## Qwen3-ASR prioritizado (2026-12-08)
- QwenLM/Qwen3-ASR adicionado ao catálogo. O upstream declara ASR de fala/música/canto e Portuguese; Qwen3-ForcedAligner-0.6B declara timestamps de texto-áudio em 11 idiomas, incluindo Portuguese; pesos do aligner Apache-2.0 (1,84 GB). Candidato prioritário, não validado ainda para canto PT-BR ao vivo. Streaming vLLM não entrega timestamps; usar batch + aligner no pré-processamento. Fontes: https://github.com/QwenLM/Qwen3-ASR e https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B.


## Implementação adicional — diagnóstico local de geração (2026-12-08)
- Criado `Services/ComfyUiLocalService.cs`: verifica somente ComfyUI em loopback `127.0.0.1:8188/system_stats`, coleta Python/PyTorch/dispositivo/VRAM e, para Wan, inspeciona `/object_info` em busca de nós Wan/HunyuanVideo. Não chama workflows nem executa nodes.
- Painéis Imagens e Vídeos agora executam diagnóstico real do backend local. Geração permanece bloqueada até workflow allowlisted, modelo, compatibilidade, licença e execução real serem integrados.
- Painel Atualizações permite selecionar release e baixar artefato apenas quando existe digest SHA-256 publicado, para pasta EngineStaging. O download usa timeout de até 30 minutos e não ativa/executa o arquivo. Instalação/rollback/TUF continuam pendentes.
- Os lotes S0, S1, S2 e parte de S3 estão em implementação; build/CI das últimas alterações ainda pendentes.


## Integração de geração de imagem via ComfyUI (2026-12-08)
- `ComfyUiLocalService` agora consulta a API local em loopback, lista checkpoints instalados e cria workflow controlado com nós padrão (CheckpointLoaderSimple, CLIPTextEncode, EmptyLatentImage, KSampler, VAEDecode, SaveImage), enviando a solicitação a `POST /prompt` e devolvendo o prompt_id.
- Painel Imagens usa a integração real: verifica ComfyUI, lista checkpoints e envia prompt para fila local. Não executa custom nodes/workflows arbitrários. O resultado é gravado na pasta de saída configurada no ComfyUI; o painel informa o ID da tarefa.
- Painel Vídeos faz diagnóstico ComfyUI e procura nós Wan/HunyuanVideo; a geração Wan permanece bloqueada até workflow validado e modelos compatíveis.
- A execução depende de ComfyUI instalado/ativo, checkpoint instalado, GPU/VRAM suficiente e modelos/licenças aceitos pelo usuário. Nenhum modelo é instalado silenciosamente.
- Este é um avanço funcional inicial do Estúdio IA; atualização de motores, adapters Qwen/mVocalToolkit e geração Wan seguem nos próximos lotes.


## Atualização do catálogo — Hugging Face (2026-12-08)
- O botão Atualizações agora consulta também metadados de snapshots no Hugging Face para Qwen3-ASR 0.6B, Qwen3-ForcedAligner 0.6B, MOSS-Music 8B Instruct e wav2vec2 XLSR português, além dos releases/commits GitHub.
- Exibe SHA curto, data, número de arquivos e licença do model card quando disponível. Ainda não baixa esses pesos: o próximo lote deve verificar LFS SHA-256 por arquivo, tamanho, licença, arquitetura e runtime antes de permitir staging/ativação.


## Geração de vídeo Wan 2.1 conectada (2026-12-08)
- Painel Vídeos agora envia workflow nativo Wan 2.1 1.3B para ComfyUI local, com prompt PT-BR, modelo UNET `wan2.1_t2v_1.3B_fp16.safetensors`, text encoder UMT5 e VAE oficial; resolução inicial 832x480, 33 frames a 16 FPS (clipe curto). Requer nós core do ComfyUI e os três modelos já instalados.
- Serviço valida presença dos nós e dos arquivos de modelo antes de enviar `POST /prompt`; não instala pesos automaticamente nem executa custom nodes. Falhas de hardware/modelo são apresentadas sem declarar geração concluída.
- Painel Imagens já envia workflow padrão de texto para imagem via ComfyUI com checkpoint selecionado.
- Catálogo agora acompanha também `Comfy-Org/workflow_templates` e o snapshot `Comfy-Org/Wan_2.1_ComfyUI_repackaged` no Hugging Face para acompanhar atualizações de workflow/modelo.
- Fontes oficiais: workflow Wan 2.1 T2V do ComfyUI (https://comfy.org/workflows/text_to_video_wan/), templates (https://github.com/Comfy-Org/workflow_templates), modelos (https://huggingface.co/Comfy-Org/Wan_2.1_ComfyUI_repackaged).


## Correção de origem de modelo (2026-12-08)
- MOSS-Music 8B Instruct usa o ID oficial Hugging Face `OpenMOSS-Team/MOSS-Music-8B-Instruct` (não `OpenMOSS/...`). Model card declara Apache-2.0 e o snapshot é cerca de 18,1 GB; exigir hardware dedicado/VRAM e não selecionar como motor padrão para PCs Intel antigos.
- Fonte primária: https://huggingface.co/OpenMOSS-Team/MOSS-Music-8B-Instruct


## Diagnóstico de hardware no Estúdio IA (2026-12-08)
- Criado `HardwareCapabilityService`: arquitetura, identificador de CPU, processadores lógicos, memória disponível ao runtime e flags AVX/AVX2/FMA. Painel Motores mostra perfil indicativo Leve/Equilibrado e ajuda a evitar selecionar engine incompatível com CPUs antigas.
- GPU/VRAM é consultada separadamente no diagnóstico ComfyUI; a recomendação de CPU não substitui benchmark nem medição de VRAM.


## mVocalToolkit API local integrada (2026-12-08)
- Criado `Services/MVocalToolkitClient.cs`: cliente HTTP restrito a loopback `127.0.0.1:8765`, consulta `/health` e `/languages?task=align`, identifica modelos anunciados para Portuguese, e implementa contratos de envio `POST /align`, consulta `GET /jobs/{id}` e cancelamento `POST /jobs/{id}/cancel`.
- Painel Motores ganhou botão para verificar o serviço local, versão, GPU e modelos de Portuguese. O adaptador não inicia alinhamento sem áudio local, letra e model ID explícitos.
- Próximo lote: integração do resultado de alinhamento com cues do Lyravoxen, conversão TextGrid/JSON para timeline e gate de confiança. Só usar se o catálogo tiver modelo compatível com PT-BR e o benchmark de canto passar.
- O mVocalToolkit upstream instala via `uv tool install git+https://github.com/Megageorgio/mVocalToolkit`, serve em 127.0.0.1:8765 e oferece jobs com progresso/cancelamento. Para controle do Lyravoxen, iniciar com `mvt serve --no-update` ou `MVT_NO_UPDATE=1` para evitar atualização autônoma não supervisionada; atualizações passam pelo catálogo do app. Código MIT, engines/modelos com licenças próprias.
- API primária: https://github.com/Megageorgio/mVocalToolkit/blob/main/docs/API.md


## Paridade visual Principal/Equipe do Estúdio IA (2026-12-08)
- Principal mantém rail de ferramentas IA à esquerda; Equipe mantém rail à direita, alinhado à navegação principal da variante. Workspace central permanece amplo em ambas; não trocar posição dos botões principais.


## Bancada de teste mVocalToolkit no Estúdio IA (2026-12-08)
- Aba IA Musical recebeu bancada isolada: consultar modelos Portuguese, selecionar áudio local, colar letra, escolher modelo, solicitar alinhamento, consultar estado do job e cancelar.
- Primeiro uso de modelo não instalado exige confirmação, pois o mVocalToolkit pode baixar pesos sob demanda. O cliente só usa loopback local.
- Resultado do mVocalToolkit NÃO é importado automaticamente para a projeção; permanece teste isolado até parser/conversor de saída, validação lexical/acústica, revisão e testes PT-BR. Não conectar ao Ao Vivo antes disso.


## Precisão de escopo Qwen3 (correção técnica 2026-12-08)
- Qwen3-ASR-0.6B/1.7B é candidato forte para transcrição de voz cantada e músicas com acompanhamento; upstream declara Portuguese entre 52 idiomas/dialetos e apresenta benchmarks de canto (M4Singer, MIR-1k-vocal, Opencpop, Popcs). Isso não comprova acurácia em louvor PT-BR; precisa benchmark brasileiro.
- Qwen3-ForcedAligner-0.6B alinha pares texto-fala em 11 idiomas incluindo Portuguese. O upstream o descreve como forced alignment de speech, não como alinhador comprovado de canto. Portanto, não presumir que ele fornece timestamps precisos para música; avaliar em bancada e preferir alinhadores treinados para canto (TIFA/HubertFA/SOFA/turbo-lyrics/Singhouse) para a etapa temporal.
- O catálogo HF agora acompanha os checkpoints Transformers atuais `Qwen/Qwen3-ASR-0.6B-hf` e `Qwen/Qwen3-ForcedAligner-0.6B-hf`.
- Fontes: https://github.com/QwenLM/Qwen3-ASR e https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B-hf.


## ESTADO DE RETOMADA — Estúdio IA modular, motores e bancada de alinhamento (2026-12-08)
- Branch Principal: `feature/ai-sync-original-left`; Equipe: `feature/ai-sync-equipe-right`. main/Android/APK intocados; sem merge.
- Novo workspace `MainWindow.AiStudioWorkspace.cs`: rail lateral, pesquisa integrada, IA Musical, Imagens, Vídeos, Projetos, Motores e Atualizações. Principal rail à esquerda; Equipe rail à direita.
- Pesquisa: WebView2, busca geral/música-letras/Bíblia, endereço, voltar/avançar/atualizar.
- IA Musical: modos Offline/Híbrido/Online preservados; preparação WhisperX preservada; pesquisa local; bancada experimental mVocalToolkit com seleção de áudio, letra, modelo Portuguese, envio POST /align, consulta/cancelamento de job. O resultado mVocalToolkit NÃO entra na projeção ao vivo ainda.
- Motores: HardwareCapabilityService (AVX/AVX2/FMA, arquitetura, processadores lógicos e memória); ComfyUI local; mVocalToolkit local.
- Imagens: ComfyUI local, lista checkpoint e envia workflow texto-para-imagem via /prompt.
- Vídeos: workflow Wan 2.1 1.3B nativo no ComfyUI, 832x480, 33 quadros/16 FPS; verifica nós e arquivos de modelo antes de enviar. Requer os pesos já instalados. Animações avançadas ainda pendentes.
- Atualizações: catálogo GitHub (releases/commits) + Hugging Face (snapshots de modelos); cache de 15 min; download staging de release GitHub somente com HTTPS permitido + SHA-256 publicado; não executa/ativa arquivo. Download HF, TUF/Sigstore, ativação atômica e rollback continuam pendentes.
- Tecnologias pesquisadas e registradas: mVocalToolkit, Qwen3-ASR (ASR de canto; não confundir com Qwen3 ForcedAligner, que é alinhador de speech), Singhouse/lyricsync, turbo-lyrics, WhisperX/wav2vec2, sherpa-onnx, whisper.cpp, UFPAlign/FalaBrasil, UltraStarKaraokeMaker, Chromaprint, RoFormer, Demucs, MOSS-Music, ComfyUI, Wan 2.1, TUF e Sigstore.
- Código recente Principal: mVocalToolkit workbench `ab7af9a6e17c3ed89a50420a1bb4454bbc83f344`; Qwen HF catalog `4d8e811b294048c8a4a7e447404f4b4a6381d029`; mVocalToolkit cancel overload `78906caf0d73ce2652041e1c9d5215b647e265ed`.
- Código recente Equipe: mVocalToolkit workbench `41afef22cf725d7620d9504d0aa3e26fe6eadeff`; Qwen HF catalog `a37da9ec7c6a6c56fc4d5430378a5925f2fedf1b`; mVocalToolkit cancel overload `83506af50755cd34b56dc8fd4369cb9b37595e4b`.
- CI atual Principal #2924 Run 47986666223; Equipe #2925 Run 47986674333. Ambos em execução/na fila na última consulta. CIs anteriores foram canceladas por novos commits; não declarar build validado.
- Docs: `docs/AI_PLATFORM_AND_UPGRADE_ROADMAP.md`, `docs/AI_RELIABILITY_AND_STUDIO_ROADMAP.md`, `docs/AI_STUDIO_PREVIEW_SPEC.md`, `docs/D1_VOCAL_SEPARATION_ARCHITECTURE.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` atualizados nas duas branches.
- Score funcional oficial permanece 92/100; não recalcular sem checklist ponderado e testes.

### Próximas ações obrigatórias
1. Aguardar e auditar CI #2924/#2925; corrigir build/compilação e help/layout parity se falhar.
2. Validar ComfyUI imagem e Wan 2.1 em máquina com modelos reais; verificar fila, outputs, erros e prévia.
3. Verificar se mVocalToolkit anuncia modelos Portuguese; testar canto PT-BR e converter TextGrid/JSON/labels para cues com confiança, sem ativar projeção.
4. Integrar Qwen3-ASR como transcrição/segunda opinião para canto; avaliar Qwen ForcedAligner apenas como speech até benchmark de canto provar o contrário.
5. Implementar fingerprint acústico e gate de identidade antes da letra; manter fail-closed.
6. Implementar TUF/Sigstore, download HF snapshot com hash por arquivo, instalação isolada, health-check, promoção e rollback.
7. Persistir fila/projetos, preview real de imagem/vídeo e workflows de animação.
8. Testar CPU AVX2 e sem AVX2, Intel i5/Xeon, RAM/GPU e Windows 10/11.


## Correção e ampliação do contrato mVocalToolkit (2026-12-08)
- O cliente foi ajustado conforme a API oficial: `POST /align` recebe `input.items`, `model`, `language` e `output.formats=[htk,textgrid,json]` com `return_labels=true`; jobs terminam com estado `done` (além de failed/cancelled), não `completed`.
- Consulta de job usa long-poll curto `GET /jobs/{id}?wait=1` e expõe etapa/progresso no Estúdio IA. Cancelamento usa `POST /jobs/{id}/cancel`.
- Fonte de contrato consultada: https://github.com/Megageorgio/mVocalToolkit/blob/main/docs/API.md (base 127.0.0.1:8765; idiomas/modelos, payload, formatos, jobs e estados documentados).


## Última atualização de continuidade — 2026-12-08
- mVocalToolkit payload corrigido conforme API oficial: service `bfb598e0ee686a6f0f50e8af889e84f8526db1a9`; progresso/job status `29a018e95bce5d8763101f3f4f36d632b3bc8ae9`; UI `68c7b420e437053b66f35a289cf9f0b9cfe8113b` e progresso `d8db7e50b9e0bfa1cfc6695200423490116c78eb`.
- CI Equipe #2933 Run 47986997002 — em execução na última consulta.


## RETOMADA IMEDIATA — CI #2934 → A0 → B (2026-12-08)
- Registro obrigatório pré-correção gravado na MEMORIA_CONTINUA.md, commit `81957fad4f2974a2f25148a0ac22fc3a649d5390`.
- Run #2934 `47988821431`, SHA compilado `ee950f379231af9c01bbb954b03b3dc69845f7b3`: cloud-worker-tests SUCCESS; build FAILURE; sem artefatos.
- Causa confirmada nos logs: ambiguidades WPF/WinForms em Orientation/OpenFileDialog e seis referências HorizontalAlignment.Left; imports System.IO ausentes nos serviços AiEngineUpdateCatalogService, ComfyUiLocalService e MVocalToolkitClient.
- A0 em preparação, ainda sem alteração de código: aliases explícitos `Orientation = System.Windows.Controls.Orientation`, `OpenFileDialog = Microsoft.Win32.OpenFileDialog`; qualificar `System.Windows.HorizontalAlignment.Left`; adicionar `using System.IO;` nos três serviços.
- Branch exclusiva desta correção: `feature/ai-sync-equipe-right`. Não tocar main, Principal, Android/APK/DeX nem alterar a posição do rail direito.
- Próximo passo: implementar o diff mínimo, disparar uma CI e esperar resultado terminal no SHA exato; não empilhar commits enquanto build útil estiver em execução. Depois de build verde, continuar B: converter o resultado real mVocalToolkit para timeline em área experimental, com parser e gate de confiança; ainda não conectar à projeção até validação lexical/acústica.
- Progresso musical oficial continua 92/100; nenhuma pontuação nova sem corpus real, anotações independentes e aceite físico.


## RETOMADA EXATA — CI #2939 após A0 adicional (2026-12-08)
- Branch: `feature/ai-sync-equipe-right`.
- Run #2938 `47993036782`, SHA `f619bbe960976dc6ba99672467dcb2ab79c57a6e`: cloud-worker-tests SUCCESS completo; build FAILURE apenas por cinco CS0176 remanescentes em `MainWindow.AiStudioWorkspace.cs` linhas 554,570,584,595,651. Sem artefatos.
- Correção commitada: `f20e556589672b9a0350632c6cd095d04f78aba4` (qualifica as cinco propriedades como `System.Windows.HorizontalAlignment.Left`).
- CI exata #2939 Run `47994097925`: última leitura, cloud-worker-tests em progresso; build depende dessa etapa. Consultar run/jobs pelo SHA exato antes de qualquer nova alteração. Não empilhar commits: workflow tem cancel-in-progress por branch.
- Todos os testes cloud até #2939 já passaram até C# static checks, AI parity, assets, WhisperX evaluator e Worker; Playwright Chromium já instalado. Formulário público estava em execução na última leitura.
- Se #2939 passar: auditar artefatos e teste de timeline; depois portar A0 seletivamente para `feature/ai-sync-original-left`, uma alteração por vez e aguardar CI. Se falhar: buscar logs do job build e corrigir exclusivamente os erros reais.
- Próximo lote B: integrar resultado real mVocalToolkit. Contrato upstream confirmado: `JobInfo.result.items[].label.tiers` com intervalos start/end/text/confidence e arquivos em `files`; status terminal `done`, não `completed`. O cliente já envia `input.items`, model/language/output e consulta /jobs/{id}?wait=1; UI ainda não converte resultado para timeline, não importa automaticamente. Criar parser/validador + preview isolado/NeedsReview; sem projeção automática.
- Progresso musical continua 92/100. Três gravações autorizadas com anotações independentes e aceite físico Windows/Holyrics ainda faltam.
- Preservar layout Equipe azul/rail direito; não tocar main, Android/APK/DeX, nem variante Principal nesta etapa.


## Auditoria de compatibilidade PT-BR — catálogo mVocalToolkit e alinhadores locais (2026-12-08)
- Catálogo oficial `Megageorgio/mVocalToolkit-catalog`, commit/blob `62833fcc040693d5cd3461ad6b4765f1698817c5`, contém 57 modelos. A inspeção de todos os engines `sofa`, `hubertfa`, `tifa` não encontrou modelo com idioma `pt`. Os itens portugueses (IDs 45–53) são WFL-ASR/MCFL de segmentação fonética, não alinhadores cantados por palavra. Portanto, mVocalToolkit pode estar instalado e anunciar Portuguese para outras tarefas, mas o catálogo público atual não oferece alinhador SOFA/HubertFA/TIFA PT-BR pronto. Não habilitar Align para pt só porque existe modelo de segmentação.
- `falabrasil/ufpalign` é alinhador fonético para Português Brasileiro (Kaldi), MIT, gera TextGrid multinível (fonemas, sílabas, palavras, transcrição fonética e ortográfica), mas o upstream declara Linux-only e requer Kaldi/Praat. É uma referência brasileira relevante e possível serviço isolado futuro; não é drop-in Windows nem default do app.
- `LoggeL/turbo-lyrics` é o candidato mais forte para benchmark sombra: alinhamento de letra conhecida sobre vocal stem, CTC/Viterbi, VAD e gate de qualidade; registra checkpoint Portuguese `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; código MIT e README declara checkpoints CTC registrados Apache-2.0. Fornece palavras com start/end/score, não exige Whisper para referência conhecida, usa CPU e reporta benchmarks de terceiros em Intel/AMD/Apple recentes. Dependências principais: PyTorch >=2.3, Transformers >=4.40, faster-whisper, soxr, NumPy; README declara primeiro download de aproximadamente 2 GB. O projeto classifica Linux/macOS e CI testa Ubuntu/macOS, não Windows; portanto Windows 10/11, CPU AVX2 e Xeon/i5 precisam smoke test dedicado antes de qualquer distribuição. Não assumir performance/precisão PT-BR cantado com base no benchmark alemão.
- `singhouse/lyricsync` tem biblioteca separada dual MIT/AGPL-3.0-only; a implementação documentada usa modelos CTC ingleses (HuBERT/wav2vec2) e não prova suporte PT-BR. Pode-se estudar conceitos de filler states, Viterbi e fusão; não copiar componentes AGPL para o Lyravoxen sem decisão formal. O app Singhouse é AGPL-3.0.
- Plano recomendado: adaptar turbo-lyrics como engine opcional/isolado (venv separado, CPU, cache e cancelamento) e testar primeiro em modo shadow sobre três gravações cantadas PT-BR autorizadas; manter WhisperX como baseline. Comparar erro mediano/P95, cobertura, omissões/extras, repetições, deriva, RTF, RAM e CPU em Windows real. Só promover se passar gate humano e de hardware. mVocalToolkit fica como catálogo multi-engine e alinhador alternativo onde haja modelo compatível; UFPAlign é rota brasileira de laboratório Linux.
- Nenhum resultado externo substitui corpus próprio, não há evidência ainda de desempenho em louvor PT-BR nem de compatibilidade Windows de turbo-lyrics. Score musical permanece 92/100.
Fontes primárias: https://github.com/Megageorgio/mVocalToolkit-catalog/blob/main/catalog.json ; https://github.com/falabrasil/ufpalign ; https://github.com/LoggeL/turbo-lyrics ; https://github.com/singhouse/singhouse/tree/main/lyricsync .


## CI #2939 — A0 Equipe aprovado e pacote completo (2026-12-08)
- Run #2939 / `47994097925`, código SHA `f20e556589672b9a0350632c6cd095d04f78aba4`: COMPLETED / SUCCESS. Cloud-worker-tests e build Windows passaram. As cinco referências HorizontalAlignment remanescentes foram qualificadas; Restore, Rust/native, publish, asset integrity, cue timeline, portable e installer concluídos.
- Artefatos: Windows x64 ID `16138951151`, 88,074,840 bytes, SHA256 `5b2e805b18a0c13252831e9131dab7640f304f85db9f93c275e1f9cee0b993c7`; portable ID `16138199127`, 88,073,568 bytes, SHA256 `8fb786968905ed2de57e85f9083e9049f98714168abfe6e1e4b6b46260ee69be`; installer ID `16137184474`, 62,593,560 bytes, SHA256 `1a64715de793c68469c1dfbd5fbbd1e9ecfd542cdc4bab2718f0363a230bbe09`. Artefatos expiraram em 2027-03-08, se não removidos antes.
- Isso valida build/empacotamento da variante Equipe, não teste físico de instalação/projeção. Layout azul/rail direito preservado por escopo; ainda exige execução real em Windows 10/11 e teste Holyrics.
- Variante Principal: correção A0 commit `e55938ee6ea808925009e66e2e7054c7eed4d37e`; CI #2940 / run `47994444240` com cloud-worker-tests SUCCESS e build Windows ainda em execução na última leitura (Rust native em andamento). Não marcar Principal aprovada até run terminal e três artefatos.

## Protocolo obrigatório de retomada dinâmica — última compilação enviada pelo usuário
- Quando o usuário iniciar a próxima conversa com a última compilação/log/comando, não assumir que o texto é o HEAD atual. Consultar GitHub Actions para ambas as branches oficiais e localizar o run mais recente por branch e seu `head_sha`; validar run/jobs/status/conclusion, logs do job build e lista de artifacts.
- Ler antes de editar: `AGENTS.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/AI_STUDIO_MASTER_EXECUTION_PLAN.md`, `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`, `docs/AI_PLATFORM_AND_UPGRADE_ROADMAP.md`, `docs/AI_SINGING_ALIGNMENT_TECH_RESEARCH.md`, `docs/AI_STUDIO_PREVIEW_SPEC.md`, `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`, `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md` e este comando.
- Retomar a partir do SHA mais novo verificado, preservar lotes e resultados já aprovados; não repetir build aprovado sem mudança de código, não usar build de uma branch como prova da outra. Workflow tem `cancel-in-progress: true` por branch: não empilhar push de código enquanto CI estiver ativa.
- Ordem imediata: confirmar #2940 Principal; se verde, comparar/validar paridade de A0 e seguir lote B com engine PT-BR especializada; se falhar, corrigir somente erros reais do log.
- Lote B recomendado após A0 nas duas variantes: turbo-lyrics como engine opcional isolado, CPU, referência de letra conhecida sobre vocal stem, modo sombra, gate de qualidade, parser WhisperX-compatible e preview NeedsReview; manter WhisperX baseline e mVocalToolkit apenas para modelos realmente compatíveis. Testar Windows antes de distribuir; upstream turbo-lyrics não possui CI Windows.
- Restrições: não tocar `main`, não merge, não alterar Android/APK/DeX, não reverter layout aprovado. Principal = rail esquerdo; Equipe = rail direito. Paridade funcional com portagem seletiva, não copiar XAML.
- Score musical permanece 92/100 até corpus real com três gravações cantadas PT-BR autorizadas, duas anotações independentes e adjudicação por gravação, duas execuções por gravação e aceite físico Windows/Holyrics. Não inventar percentual.

### Comando curto para iniciar a próxima conversa
CONTINUE LYRAVOXEN WINDOWS IA EXATAMENTE DO GITHUB. BUSQUE A ÚLTIMA COMPILAÇÃO DE CADA BRANCH OFICIAL (feature/ai-sync-equipe-right e feature/ai-sync-original-left), IDENTIFIQUE SHA/RUN/STATUS/LOGS/ARTEFATOS E LEIA TODOS OS DOCUMENTOS DE CONTINUIDADE LISTADOS ACIMA. NÃO RECOMECE, NÃO REPITA BUILDS APROVADOS, NÃO TOQUE main/Android/APK/DeX E NÃO ALTERE OS DOIS LAYOUTS. CONCLUA A VALIDAÇÃO A0 NAS DUAS VARIANTES E AVANCE O MÁXIMO DE LOTES REAIS POSSÍVEL, PRIORIZANDO TURBO-LYRICS PT-BR EM MODO SOMBRA, TESTES WINDOWS/CPU, VALIDAÇÃO LEXICAL/ACÚSTICA E REVISÃO HUMANA. ATUALIZE MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md E ROADMAPS APÓS CADA MARCO. MANTENHA O SCORE 92/100 ATÉ EVIDÊNCIA REAL.


## Lote B1 — parser turbo-lyrics e suíte offline (2026-12-08)
- Commit de parser/tests: `c631db35493f1ab1a05deb059c8ea04ed7cceedf`. Primeiro run #2941 falhou somente porque a fixture WAV tentou gravar antes de criar a pasta temporária; não era falha do parser. Correção no commit `9debadddbadb1b4bd36d005572fd927e41fd3ed6` moveu `Directory.CreateDirectory(root)` para antes dos testes.
- CI #2942 / run `47995282775`, SHA `9debadddbadb1b4bd36d005572fd927e41fd3ed6`: cloud-worker-tests COMPLETED/SUCCESS. OfflineTests e C# static checks passaram, incluindo novos testes B1: gate, áudio idêntico, letra/acentos, repetição de refrão, score CTC separado de Confidence lexical, intervalo fora da duração e sobreposição. AI parity, worker, formulário e controle remoto móvel também passaram. Build Windows estava queued na última consulta; aguardar resultado terminal e artefatos.
- Parser `TurboLyricsAlignmentParser.cs` produz candidato não destrutivo, preserva ordem/repetições e marca `NeedsReview=true` sempre. Só considera elegível se gate, sequência lexical, identidade do áudio e timeline forem válidos. Não conecta nem aplica timeline.
- Próximo lote B2: serviço local isolado turbo-lyrics v0.1.0, commit upstream `6b5229ff22b2fb6b2d8b35b542c282f034aff8f2`, com Python 3.11, CPU, modelo wav2vec2 português já baixado pelo WhisperX em `WhisperXModels` (reutilizar, não duplicar 1.26 GB), cache offline e execução via EngineExecutorContract sem shell. O modelo é de ASR de fala/Common Voice, não treinado em canto; precisa teste real. Preferir vocal stem WAV; resultado permanece shadow/NeedsReview.
- Criar smoke workflow Windows para validar import/dependências e carregar modelo local em CPU, pois upstream turbo-lyrics CI oficial testa Linux/macOS e não declara Windows. Não assumir compatibilidade Windows até esse teste.
- Score permanece 92/100; parser sintético não acrescenta pontos de precisão acústica.


## Lote B2 — runner turbo-lyrics isolado e smoke Windows (2026-12-08)
- Commit de serviço/runner: `cce03748058beff52ab23998567172277008b5cd`. Adicionou `TurboLyricsLocalService.cs`, ambiente venv separado, instalação de turbo-lyrics v0.1.0 por commit upstream imutável, reuso do snapshot WhisperX PT-BR, fingerprint SHA-256 do snapshot, smoke de carregamento FP32 CPU, executor sem shell com timeout/cancelamento e parser de resultado em preview. Adicionou workflow dedicado `.github/workflows/turbo-lyrics-windows-compat.yml`.
- Windows compat run `47996230186` no SHA `cce03748058beff52ab23998567172277008b5cd`: COMPLETED/SUCCESS. Python 3.11.9, PyTorch 2.15.0+cpu, turbo-lyrics 0.1.0, Transformers 4.57.6; baixou checkpoint PT-BR pinned e carregou modelo CTC em CPU com FP32; log contém `WINDOWS_CPU_TURBO_LYRICS_MODEL_LOAD_OK`. Isso comprova instalação e load no Windows, não inferência em canto.
- Build Windows #2944/run `47996230099` falhou antes do build porque OfflineTests compilou a classe real WhisperXSetupService junto com o shim `WhisperXContractTestShims.cs`. Correção commit `481fe4204c8b0811d2371c9f7aaf95f3a9b1e935`: removeu o Compile Include duplicado e ampliou o shim com DataRoot/IsPrepared. CI #2945/run `47996357112`: OfflineTests, C# static checks, AI parity, assets, WhisperX, Worker e formulário público passaram; página remota móvel em execução na última consulta, build ainda pendente.
- Auditoria adicional do upstream `turbo-lyrics/audio.py`: decode usa `subprocess.run(["ffmpeg", ...])` e requer ffmpeg disponível em PATH. O worker atual ainda precisa ler `DataRoot/ffmpeg.path`, validar o executável e prefixar sua pasta ao PATH herdado antes de executar. Não declarar fluxo áudio completo até corrigir e testar decode.
- Próxima etapa: (1) aguardar #2945 terminal; (2) corrigir PATH FFmpeg no worker; (3) fortalecer workflow Windows com teste de criação de venv a partir do Python já em venv e decode WAV via ffmpeg; (4) integrar controles de preparar/selecionar vocal stem/alinhamento/preview na área IA Musical, sem aplicação automática; (5) portar seletivamente para Principal e aguardar CI independente.
- O alinhador requer vocal stem WAV e letra conhecida; checkpoint é treinado em fala Common Voice, não canto. Resultado deve continuar shadow/NeedsReview. Progresso oficial 92/100.


## Retomada #2950 — novo ciclo de lotes J0–J11 (2026-12-08)
- Pedido do usuário: gerar novos lotes, loops de execução finitos no limite seguro, registrar toda mudança na Ajuda e no controle remoto, preservar tudo que funciona e extrair máximo da sessão; próxima conversa será iniciada pelo usuário enviando nova compilação, que deve ser descoberta automaticamente no GitHub.
- Ponto de partida confirmado nesta sessão: Equipe HEAD `1ef138fb87edc9ffb5975865c69ba8d89b19437a`; Windows build #2950 / run `47998947125` SUCCESS no SHA `1ef138fb87edc9ffb5975865c69ba8d89b19437a`.
- Jobs #2950: `cloud-worker-tests` SUCCESS; `build` SUCCESS. Artefatos: Windows x64 `16140602747` (88,101,850 bytes), Portable `16140327309` (88,101,025 bytes), Installer `16140756030` (62,617,484 bytes), expiração `2027-03-08`.
- Mudança #2950: separa confiança lexical de score acústico/alinhamento; `Confidence` agora descreve match lexical exato e `AlignmentScore` recebe score do mVocalToolkit. Métrica acústica calibrada ainda não está provada.
- Lacunas: Principal precisa ser consultada/validada no HEAD correspondente; falta evidência B2 real (3 gravações PT-BR, 2 anotadores, adjudicação, 2 execuções/áudio) e teste físico Windows/Holyrics; engine musical fica 92/100.
- Novos lotes adicionados no plano mestre: J0 estado/release; J1 separação lexical/acústica; J2 catálogo/capabilities mVocalToolkit; J3 benchmark shadow; J4 relógio/timeline/1s; J5 orquestrador/entry points; J6 paridade Controle Remoto + Ajuda; J7 harness acústico in-app; J8 upgrades seguros; J9 IA multimídia; J10 build/artefatos das duas variantes; J11 fechamento/retomada.
- A política de release exige Principal e Equipe, instalável e portable. #2950 valida apenas Equipe e não encerra o pacote duplo.
- O workflow atual cancela runs anteriores na mesma branch (`cancel-in-progress: true`) e ignora exclusivamente Markdown no trigger push; novos commits funcionais devem ser serializados, não disparar pushes concorrentes.
- A ausência de `docs/ANDROID_COMPLETION_ROADMAP.md` e `docs/CONTINUITY_AND_QUALITY_PROTOCOL.md` foi confirmada nesta branch. Registrar lacuna; não inventar nem misturar roadmap Android.
- Nenhum código/feature foi alterado neste marco; é atualização documental do plano e estado, sem build novo. Próxima ação: conferir Principal e selecionar J1/J2 após J0.


## Auditoria dinâmica da Principal após #2950 — 2026-12-08
- Branch Principal `feature/ai-sync-original-left` HEAD `27cc39e828ddf45bfb97270053e9d8a3314cec9a`.
- Run `48000109646` (workflow compatibilidade Windows CPU) iniciou no SHA exato e, na última consulta, job `windows-cpu-model-load` estava `in_progress`; nenhum artefato listado.
- Windows build #2951 / run `48000109735` iniciou no mesmo SHA; job `cloud-worker-tests` estava `in_progress`; nenhum artefato listado. Não declarar build Principal aprovado até terminal SUCCESS e artefatos correspondentes.
- As duas execuções têm workflows diferentes e permanecem concorrentes; não disparar novo push nem rerun enquanto estiverem ativas.
- Arquivos de continuidade verificados na Principal: AGENTS, RETOMADA_ATUAL, MEMORIA_CONTINUA, AI_LYRICS_SYNC_ENGINE_PROGRESS, AI_PLATFORM_AND_UPGRADE_ROADMAP, AI_SINGING_ALIGNMENT_TECH_RESEARCH, AI_STUDIO_PREVIEW_SPEC, WHISPERX_PTBR_ACCEPTANCE_RUNBOOK, WINDOWS_LAYOUT_RELEASE_POLICY e comando de retomada existem. `docs/AI_STUDIO_MASTER_EXECUTION_PLAN.md` não foi encontrado na Principal; o plano existe e foi atualizado na Equipe. Antes de portar, fazer comparação e criação seletiva na Principal sem sobrescrever decisões históricas.
- Na Equipe, lotes J0–J11 foram registrados e verificados nos documentos do plano/retomada/memória/comando. A CI #2950 permanece SUCCESS e seus três artefatos estão publicados.
- Próxima ação: aguardar a conclusão dos dois runs Principal; inspecionar logs do primeiro job com falha se houver. Depois comparar mudanças #2950 e lotes J na Principal e planejar portagem seletiva, preservando o rail esquerdo e o layout existente.


## 08/12/2026 — retomada automática e pré-registro do lote J12

**Pedido do usuário:** executar o máximo de lotes reais por conversa, sem parar entre lotes para pedir confirmação de continuidade. A cada nova compilação enviada, recuperar dinamicamente as duas branches no GitHub e seguir do HEAD real. Não imprimir comando de retomada no chat; o registro operacional permanece nos arquivos deste repositório.

**Estado GitHub verificado nesta rodada**
- Principal HEAD de código: `27cc39e828ddf45bfb97270053e9d8a3314cec9a`; Windows build #2951 / run `48000109735`: COMPLETED/SUCCESS. Jobs `cloud-worker-tests` e `build` passaram; Help coverage, testes da página remota móvel, cue timeline, build Windows, portable e installer concluídos.
- Principal artefatos do run #2951: Windows x64 ID `16141033141` (88,075,515 bytes); portable ID `16141720170` (88,074,605 bytes); installer ID `16141500904` (62,595,068 bytes). Todos não expirados na consulta; expiração 2027-03-08.
- Principal workflow CPU compatibility #5 / run `48000109646`: COMPLETED/SUCCESS. Windows Python 3.11, venv aninhado, FFmpeg, instalação do turbo-lyrics fixado, checkpoint CTC PT-BR carregado em CPU, decodificação WAV e controle negativo de silêncio rejeitado.
- Equipe HEAD documental: `c86969ce51fb252206a3957a43f1c54d7d9513e3`; último código validado permanece `1ef138fb87edc9ffb5975865c69ba8d89b19437a`; Windows build #2950 / run `47998947125`: COMPLETED/SUCCESS, jobs cloud e build aprovados.
- Equipe artefatos #2950: Windows x64 ID `16140602747` (88,101,850 bytes); portable ID `16140327309` (88,101,025 bytes); installer ID `16140756030` (62,617,484 bytes). Não expirados na consulta; expiração 2027-03-08.
- `TurboLyricsLocalService.cs`, `MVocalToolkitResultParser.cs` e workflow de compatibilidade são idênticos nas duas branches. Arquivos de UI, Ajuda, parser CTC e testes diferem intencionalmente/por histórico; preservar os dois layouts.
- O teste CPU Windows é evidência de carregamento do modelo e controle negativo, não prova de precisão em música cantada. Score musical permanece 92/100. Corpus PT-BR autorizado, duas anotações independentes por gravação, adjudicação e teste físico Windows/Holyrics continuam pendentes.

**Pré-registro J12 — instalação transacional do runtime Turbo-Lyrics**
- Pedido do usuário: continuar os lotes e gerar ações concretas no GitHub.
- Proposta técnica do agente: substituir a preparação destrutiva atual (`python -m venv --clear` diretamente sobre o ambiente final) por staging isolado, smoke-test antes da promoção, troca com rollback, manifesto atualizado por operação atômica e limpeza segura. Serializar preparação/upgrade e alinhamento para não trocar o ambiente enquanto há job ativo.
- Arquivos planejados: `src/Lyravoxen.Desktop/Services/TurboLyricsLocalService.cs`, novo helper de promoção transacional, `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj`, `tests/Lyravoxen.OfflineTests/Program.cs`, Ajuda/F1 somente se a UX/estado observável mudar.
- Critério: falha no staging ou no manifesto deve preservar o runtime anterior; instalação nova deve só ser marcada verified após o smoke-test; cancelamento/timeout não pode deixar runtime parcial ativo; teste offline cobre promoção, rollback e staging inválido. Não alterar XAML/layout, player ou timeline ao vivo.
- Decisão: pré-registro autorizado pelo pedido amplo de execução contínua; detalhes de arquitetura permanecem proposta técnica até implementação e validação.
- Próximo: implementar primeiro em Equipe e Principal em commits separados; não fazer push enquanto CI da respectiva branch estiver ativa. Manter score 92/100.

**Protocolo de continuidade**
- Ao receber nova compilação, buscar os runs mais recentes de ambas as branches, conferir SHA/jobs/logs/artefatos e ler AGENTS/retomada/memória/roadmaps antes de editar.
- Não pedir que o usuário copie comandos. Não emitir comando de retomada ao final da conversa.
- Avançar lotes independentes até o limite operacional, sem loops infinitos, sem builds redundantes e sem comprometer layouts/funcionalidades aprovados.


## J12 — diagnóstico da primeira CI e correção de fixture (08/12/2026)
- Commit J12 inicial Equipe `cbf94bd25a33c02a6a591ccd82297fe93651ef60`, run Windows #2952 / `48001471213`: cloud-worker-tests FAILURE no teste offline; build foi skipped. Principal commit `d9d808e835833cfe2bfee3bad42092bd4d95152e`, run #2953 / `48001585959`: mesma falha no teste offline; build skipped.
- Causa confirmada no log: `AtomicRuntimePromotion.Promote` rejeitou o fixture porque os diretórios active e staging do teste estavam em pastas-pai diferentes. O runtime real cria ambos sob `TurboLyricsSetupService.Root`, portanto o helper exige mesma pasta-pai para garantir promoção no mesmo volume.
- Todos os grupos de testes offline executados antes do novo teste J12 passaram; a falha é específica do fixture recém-adicionado. Não declarar J12 aprovado.
- Correção pré-registrada: reorganizar os diretórios de sucesso e rollback do teste sob uma pasta-pai comum, mantendo o caso de staging ausente e o caso de falha na promoção do manifesto. Não remover a proteção do helper.
- Workflows CPU compatibility Equipe #6 / `48001471192` e Principal #7 / `48001586006` continuam independentes (concurrency cancel-in-progress=false) e estavam em execução na última consulta; preservar e acompanhar.
- Após corrigir os fixtures, validar CI completa e CPU compatibility; atualizar este registro com os resultados terminais.


## Próximo lote proposto — J13 dependências reproduzíveis
- J12 está em validação CI nas duas branches após correção do fixture de staging; os testes offline avançaram além da etapa que havia falhado.
- Workflow CPU compatibility Equipe #6 / `48001471192` e Principal #7 / `48001586006` concluíram SUCCESS. Os testes comprovam instalação/carregamento do checkpoint em Windows CPU e controle negativo; não comprovam precisão em canto.
- Próxima proposta: congelar versões reais de dependências Python, registrar snapshot/sha no manifesto e validar integridade/reparo offline. As versões devem ser extraídas dos logs atuais antes de codificar, não copiadas por suposição.
- Não iniciar J13 até J12 obter CI Windows SUCCESS nos dois SHAs e os artefatos correspondentes; preservar o estado em andamento.


## J12 — segunda causa identificada na CI Windows (08/12/2026)
- Correção dos fixtures confirmada: OfflineTests passou em ambas as branches nos runs #2954/#2955.
- Cloud-worker-tests COMPLETED/SUCCESS nos dois runs; Help coverage, testes de formulário e página remota móvel passaram.
- Build Windows #2954 Equipe / `48001844151` e #2955 Principal / `48001864311` falharam no compile por ausência de `using System.IO;` em `AtomicRuntimePromotion.cs` (`File`, `Directory`, `FileNotFoundException` não resolvidos). Causa localizada e limitada ao novo helper; não há evidência de regressão em layouts ou outras áreas.
- Próxima correção pré-registrada: adicionar imports explícitos `System.IO` e `System.Linq` ao helper (não depender de implicit usings do projeto WPF), repetir uma compilação por branch e validar artefatos. Manter warnings preexistentes fora do escopo.
- CPU compatibility Equipe #6 / `48001471192` e Principal #7 / `48001586006`: SUCCESS, com modelo CTC PT-BR carregado em CPU, FFmpeg/WAV decode e controle negativo de silêncio rejeitado.


## Próximo lote proposto — J14 recuperação de promoção interrompida
- Após J12/J13, cobrir quedas de processo/energia durante renomeações de runtime/manifesto. O mecanismo atual faz rollback para exceções capturadas no processo; J14 adicionará recuperação de pares `.rollback-<id>` após reinício.
- Preservar sempre a última cópia íntegra; não remover backup órfão sem validar runtime ativo e manifesto.
- Pré-condição: J12 CI aprovada nas duas variantes. Nenhum avanço de score musical por esse lote.


## Evidência concreta para J13 — Windows CPU compatibility #6/#7
Ambas as execuções (#6 Equipe e #7 Principal) usaram Python 3.11.9 x64 e pip 26.3, resolveram o mesmo conjunto:
- torch 2.15.0+cpu; numpy 1.26.4; soxr 1.2.0
- faster-whisper 1.2.1; transformers 4.57.6; turbo-lyrics 0.1.0
- ctranslate2 4.9.2; onnxruntime 1.32.0; av 18.1.1
- huggingface-hub 0.36.2; tokenizers 0.22.2; safetensors 0.8.0
- protobuf 7.36.2; flatbuffers 25.12.19; fsspec 2026.9.0
- MarkupSafe 3.0.4; Jinja2 3.1.6; filelock 4.3.3; setuptools 84.2.1
- certifi 2026.11.20; charset-normalizer 3.5.3; colorama 0.4.6; idna 3.21; requests 2.34.2; urllib3 2.8.0
- mpmath 1.3.0; networkx 3.6.1; sympy 1.14.0; packaging 26.4; PyYAML 6.0.4; regex 2026.12.6; tqdm 4.70.1
Esta lista é o conjunto observado nos logs dos dois runners, não uma alegação de hash/wheel lock ainda. J13 deve materializar lock exato, verificar disponibilidade dos wheels e capturar `pip freeze --all`/SHA no manifesto.


## J12 concluído — CI e artefatos aprovados (08/12/2026)
- Código J12 Equipe: `4a30f195fe827d5e2a77572f72f2f7964a9a9cd8`.
- Windows build #2956 / run `48002525685`: COMPLETED/SUCCESS; `cloud-worker-tests` e `build` SUCCESS. OfflineTests, C# static checks, Help coverage, parity, source assets, evaluator, Worker, formulário público e página remota móvel passaram.
- Artefatos Equipe #2956:
  - Windows x64 ID `16140554635`, 88,104,097 bytes, SHA-256 `e5b016277f52d9470dd4e7a9e1d4620365c72b0b9569739fd04d4498a688e576`.
  - Portable ID `16141422809`, 88,102,683 bytes, SHA-256 `c0f7ad7e71824cf7deae80ed86107d94fc56debb783dac4512c9d2e91f794314`.
  - Installer ID `16141477885`, 62,616,757 bytes, SHA-256 `404674bfd0273d2868fb4983a6f761dbc430f8e47251bc15f3a991e32c779142`.
- CPU compatibility Equipe #6 / run `48001471192`: COMPLETED/SUCCESS; modelo CTC PT-BR carregado, FFmpeg/WAV decode e silêncio rejeitado.
- J12: ambiente staging, smoke test antes da promoção, backup/rollback, manifesto transacional e gate compartilhado entre preparação/alinhamento implementados; fixture de testes corrigido; imports explícitos corrigidos. CI não substitui teste físico de atualização/rollback em PC real.
- Score musical permanece 92/100; não há corpus cantado autorizado nem benchmark adjudicado.
- Próximo: iniciar J13 (lock de dependências e proveniência) somente com versões observadas em #6/#7, sem atualizar versões por inferência.



## J13 — implementação enviada e validação lock-specific em andamento (08/12/2026)
- Código J13 Equipe: `bdcf74827984f59ca7f1fafded803e61dd19c9bf`; adiciona lock Windows CPU exato, recurso embarcado, validação de versões, snapshot `pip freeze --all`, SHA-256 no manifesto schema 2 e detecção de lock/snapshot adulterados.
- Windows build #2958 / run `48005654506`: COMPLETED/SUCCESS, ambos os jobs aprovados. Artefatos:
  - Windows x64 ID `16144125026`, 88,107,552 bytes, SHA-256 `e5abeb2847e3a2a849130c2828ecc6a7b3e2591dea342613e3b931240b44f4d5`.
  - Portable ID `16143501542`, 88,105,361 bytes, SHA-256 `0c6f5ca49ee0d0e151ec148deeac4ed0c5ab7b21cac99d1c5fa1df1cb0349ba4`.
  - Installer ID `16143296648`, 62,618,072 bytes, SHA-256 `503d4768051c77c64d5ba2b2d7b6096f6bffccaf17f10a360169b199a4a4055c`.
- CPU compatibility #8 / run `48005654660`: SUCCESS, porém ainda executou o workflow antigo (dependências por faixa no Python global), portanto não valida o novo lock.
- Workflow CPU atualizado para consumir o lock no venv aninhado, validar todas as versões e carregar o modelo nesse mesmo ambiente. Commit de workflow: `79d59bc72b8bf5e93b2e592af50bf1b3b69bd317`.
- Execuções lock-specific atuais: Windows build #2960 / `48006521577` e CPU compatibility #10 / `48006521582`, ambas IN_PROGRESS na última consulta. Não marcar J13 concluído até ambas terminarem com sucesso e artefatos serem inspecionados.


## J13 — dependência ausente identificada no lock-specific Windows CPU #10
- CPU compatibility #10 / run `48006521582` falhou ao carregar CTC porque o lock não continha `typing-extensions==4.16.0`; logs mostram que huggingface-hub 0.36.2 e torch 2.15.0+cpu exigem esse pacote.
- A etapa de validação de versões imprimiu sucesso porque o lock omisso não era detectado; `pip check` imprimiu a dependência ausente, mas o PowerShell não propagou o código de saída do processo nativo antes de seguir para o modelo.
- Correção pré-registrada: incluir `typing-extensions==4.16.0` no lock, validar o pacote na lista e fazer cada chamada pip do workflow verificar `$LASTEXITCODE` imediatamente. Não confiar apenas em `$ErrorActionPreference` para comandos nativos.
- CPU compatibility Principal #11 / `48006545930` ainda estava em execução na última consulta; acompanhar seu resultado. Build Windows #2960 / `48006521577` também estava em andamento; não fazer novo push até terminar, pois a concorrência de build cancela execuções anteriores.
- J13 não está aprovado até lock + `pip check` + carga de modelo em venv aninhado passarem nas duas variantes.


## J13 — lock específico validado em Windows CPU (08/12/2026)
- CPU compatibility Equipe #12 / run `48007390931`: COMPLETED/SUCCESS usando venv aninhado e lock do repositório. Logs confirmam pip 26.3, todas as versões do lock incluindo `typing-extensions==4.16.0`, `WINDOWS_CPU_DEPENDENCY_LOCK_OK`, `WINDOWS_CPU_TURBO_LYRICS_MODEL_LOAD_OK`, `WINDOWS_FFMPEG_WAV_DECODE_OK` e `WINDOWS_SILENCE_NEGATIVE_CONTROL_REJECTED`.
- CPU compatibility Principal #13 / run `48007473291`: COMPLETED/SUCCESS com os mesmos sinais de validação e mesmas versões.
- O PowerShell agora verifica `$LASTEXITCODE` após cada instalação e `pip check`; o teste offline também confirma que o lock contém `typing-extensions==4.16.0`.
- Gates CPU/lock J13 passaram nas duas variantes. Windows builds lock-specific #2962 / `48007390581` e #2963 / `48007473252` ainda estavam em execução na última consulta; aguardar sucesso e inspecionar os seis artefatos antes de fechar J13.


## J13 concluído — lock de dependências e proveniência validados (08/12/2026)
- Código final Equipe: `5fcee874ff5590dfae663269845b208715097de0`.
- CPU compatibility #12 / run `48007390931`: COMPLETED/SUCCESS no venv aninhado, com lock versionado, pip 26.3, `typing-extensions==4.16.0`, validação de todas as versões, pip check, carregamento CTC PT-BR, FFmpeg/WAV e rejeição de silêncio.
- Windows build #2962 / run `48007390581`: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe #2962:
  - Windows x64 ID `16144615788`, 88,107,549 bytes, SHA-256 `fe3fd8f0eb7959f6517557db1545bd855e9f2b2919c5d3749585a9ad6979be55`.
  - Portable ID `16144058645`, 88,105,478 bytes, SHA-256 `ca02e5eb2692feb8b9482b2d8fe44e8e1b04d15eb22ebcb6c74fa32955331d19`.
  - Installer ID `16144741090`, 62,618,903 bytes, SHA-256 `6a852fb5ceca51e31f4bac7aa625aa2b6ce44a931fbf6f2aac631a20667f6618`.
- Manifest schema 2 registra SHA-256 do lock e snapshot `pip freeze --all`, além do perfil CPython 3.11 / Windows x64 / pip 26.3. `IsPrepared` recusa lock/snapshot ausentes ou alterados.
- O workflow de compatibilidade foi atualizado para usar o mesmo venv aninhado do aplicativo, lock versionado e checagem explícita de exit codes.
- J13 aprovado nas gates CI/CPU; não representa prova de precisão acústica em canto real. Score permanece 92/100.
- Próximo lote: J14 recuperação após interrupção no meio da promoção transacional; pré-registrado, ainda não implementado.



## J14 — correção de compilação pré-registrada (08/12/2026)
- Windows build #2964 / run `48008826211` falhou no OfflineTests antes do build Windows: `TurboLyricsRuntimeManifest` expõe a propriedade `Version`, não `EngineVersion`. O novo método `IsRecoverableRuntimePair` usou o nome incorreto.
- Correção limitada: comparar `manifest.Version == EngineVersion`; manter a validação de source commit, modelo, Python, lock e snapshot.
- CPU compatibility Equipe #14 / run `48008826314` permanece em execução e não compila o C# helper; acompanhar separadamente.
- Não declarar J14 aprovado até testes offline e Windows build passarem nas duas branches, além de verificar cenários de recuperação.


## J14 — recuperação após interrupção implementada; validação parcial
- Código Equipe: `a3b76796e86dbfedaa75051fd97e6745596a482c`; correção do nome da propriedade do manifesto aplicada (`Version`).
- Run Windows #2966 / `48009496821`: cloud-worker-tests COMPLETED/SUCCESS; OfflineTests passou incluindo cenários J14 (runtime novo inválido em quarentena, restauração de manifesto isolado, limpeza segura quando ativo íntegro e preservação de backup incompleto). Job build Windows ainda estava em execução.
- CPU compatibility #16 / `48009496705`: COMPLETED/SUCCESS, lock, modelo CTC, FFmpeg/WAV e controle negativo.
- J14 ainda precisa de build Windows aprovado e validação específica do filesystem Windows.

## Lote J15 — executar testes transacionais também no Windows
- Acrescentar ao job Windows build uma execução de `tests/Lyravoxen.OfflineTests` em Windows antes de publicar artefatos.
- Cobrir as mesmas operações de rename/move, quarentena e recuperação no filesystem Windows/NTFS, além do teste Ubuntu já existente.
- Não alterar layout nem código funcional; gate adicional de compatibilidade Windows.


## J15 — gate transacional nativo Windows/NTFS pré-registrado (08/12/2026)
- Pedido do usuário: prosseguir com o máximo de lotes técnicos possíveis, sem reiniciar o projeto nem repetir validações já aprovadas.
- Evidência verificada: J14 em Principal no código `4d9c1cfb7e9cc147e31f1ad653106ef3dff2421a`, Windows build #2967/run `48009531319` SUCCESS e CPU compatibility #17/run `48009531662` SUCCESS. Equipe no código `a3b76796e86dbfedaa75051fd97e6745596a482c`, Windows build #2966/run `48009496821` SUCCESS e CPU compatibility #16/run `48009496705` SUCCESS.
- Artefatos Principais do run #2967: Windows ID `16145490501` (88,082,245 bytes, sha256 `c60f448ba06ee7e143ab0cbf3d18bba802fd4eff12ddb5c61c7432bca8bb60e7`); portable ID `16143999196` (88,082,320 bytes, sha256 `3fc393cff72d08328255e8c98d0e208af74cce0f9174538fabbdfc37e3dd3dad`); installer ID `16145301638` (62,603,198 bytes, sha256 `32fc7e9dd06e52311f01954e4c1007fa011a6bf7c1f55c7ec770031a63a67c26`).
- Artefatos Equipe do run #2966: Windows ID `16145082935` (88,109,508 bytes, sha256 `5a98a6a2982d2c18e75ed8cadd18d4144345a920aa063af1df8ab9251ac59e7f`); portable ID `16145425912` (88,107,254 bytes, sha256 `4e08a0a1f252ee51e86f3385057ec3a712faa83dd050a139ed13eb8a088dee11`); installer ID `16145690751` (62,617,256 bytes, sha256 `ca26a90cfb7c9b441704f38068fca35b776f0008db09d957dcb9130ba9c9bb7a`). Todos não expirados na consulta.
- J14 teve os cenários de recuperação aprovados no OfflineTests executado em Ubuntu; CPU workflow Windows provou o carregamento do modelo/FFmpeg/controle negativo, não a recuperação NTFS.
- Gap confirmado: `.github/workflows/windows-build.yml` executa OfflineTests apenas em `cloud-worker-tests` Ubuntu. O job `build` Windows compila WPF e TimelineTests, mas não executa OfflineTests nativamente.
- J15 proposto: adicionar ao job Windows build, imediatamente após Setup .NET/Restore ou antes do publish, `dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj -c Release`, com nome explícito de passo. Isso exercita System.IO directory/file moves, rollback e quarentena em Windows/NTFS. Não alterar produção, XAML, player, layout ou timeline.
- Fazer alteração primeiro nesta branch por commit documental; depois implementar em cada branch oficial sequencialmente, aguardando CI de uma antes de iniciar a outra por causa de concurrency cancel-in-progress=true. Validar Windows build e os três artefatos em ambas; o teste Ubuntu existente permanece.
- Não elevar score musical (permanece 92/100). Nenhum corpus cantado PT-BR adjudicado nem teste físico Windows/Holyrics foi realizado.


## Estado de retomada — J15 (08/12/2026)
- J14 concluído nas gates CI e CPU das duas variantes: Principal SHA `4d9c1cfb7e9cc147e31f1ad653106ef3dff2421a` / Windows #2967 `48009531319` SUCCESS / CPU #17 `48009531662` SUCCESS; Equipe SHA de código `a3b76796e86dbfedaa75051fd97e6745596a482c` / Windows #2966 `48009496821` SUCCESS / CPU #16 `48009496705` SUCCESS.
- Os seis artefatos dos dois runs foram confirmados e não expirados; lista completa de IDs, tamanhos e SHA-256 em MEMORIA_CONTINUA.md, na seção J15.
- Pendência técnica: OfflineTests J14 roda em Ubuntu, não em Windows. J15 adicionará o mesmo comando ao job Windows para comprovar rename/move/quarentena no NTFS. Não alterar código de produção ou layouts.
- Próximo: registrar J15 antes do código; implementar workflow gate em Equipe e Principal sequencialmente; confirmar jobs/artefatos em ambas.
- Score musical permanece 92/100; corpus acústico PT-BR autorizado/adjudicado e teste físico Windows/Holyrics pendentes.

 
## Estado atual — após J15 / início de J16 (08/12/2026)
- J15 concluído nas duas variantes: Equipe #2968/run `48029447662`, SHA `05809678cb8dd39b5247872c4c30f927e54af3da`, SUCCESS; Principal #2969/run `48029455658`, SHA `398b7cf3aa263b0a5ad43e1dd6ff95160cb0f488`, SUCCESS. O passo transacional Windows/NTFS passou nos dois.
- Seis artefatos J15 confirmados; IDs, tamanhos e SHA-256 registrados em MEMORIA_CONTINUA.md.
- Próxima etapa J16: testes adversariais de recuperação (suffix mismatch, vários candidatos, orphan manifest e nenhum par válido), apenas em OfflineTests/Program.cs inicialmente; não alterar produção/layout.
- Implementação J16 deve ser registrada antes do código e portada em Principal/Equipe; aguardar CI exata e artefatos de ambas.
- Score musical 92/100; corpus de canto PT-BR adjudicado e aceite físico Windows/Holyrics seguem pendentes.

 
## Próximo lote pré-registrado — J17
- Dependência: J16 deve obter sucesso terminal nas duas variantes.
- Validar topology de paths no helper de promoção: os dois diretórios e manifestos precisam estar no mesmo diretório-pai; rejeitar colisões de caminho antes de tocar no runtime.
- Testar manifests externos e colisões, mantendo rollback/arquivos de runtime intactos em rejeições.
- Alterar apenas AtomicRuntimePromotion.cs e OfflineTests/Program.cs; manter os layouts. Score musical 92/100.

 
## Estado atual — J16 fechado / J17 em execução (08/12/2026)
- J16 SUCCESS nas duas variantes: Equipe SHA `9478b0fe246ece2b36e1885e4663e3029590f07b`, run #2970 `48071437950`; Principal SHA `21fe6c950ab4005dae52825e681618b3114eb1b2`, run #2971 `48071449185`. Ubuntu e Windows NTFS, build, timeline e artefatos passaram.
- Seis artefatos J16 com IDs e SHA-256 registrados em MEMORIA_CONTINUA.md; não expirados na consulta.
- J17: implementar guard de topologia de caminhos em AtomicRuntimePromotion e testes de rejeição de manifestos externos/caminhos colidentes, preservando estado. Alterar somente helper e OfflineTests, em ambas as branches.
- Score musical continua 92/100; precisão acústica real e aceite físico Windows/Holyrics permanecem pendentes.

 
## Próximo lote pré-registrado — J18
- Dependência J17 aprovada nas duas variantes.
- Corrigir limpeza pós-promoção para apagar somente backup completo (diretório + manifesto correspondente), mantendo artefatos órfãos/incompletos; se a remoção de uma metade falhar, não apagar a outra.
- Testar promoção válida com diretório ativo sem manifesto e com manifesto ativo sem diretório, provando preservação do material incompleto.
- Alterar somente AtomicRuntimePromotion.cs e OfflineTests/Program.cs; manter score 92/100.

 
## Estado atual — J17 fechado / J18 em execução (08/12/2026)
- J17 SUCCESS: Equipe SHA `e8498ef69f07c362c88b778ecacc571b9d4d95da` / run #2973 `48072881316`; Principal SHA `0bc98969b95c3ca162a67bed572fdc49174f65c2` / run #2975 `48072903839`. Ubuntu, Windows NTFS, build, timeline e os seis artefatos passaram.
- Artefatos J17, IDs, tamanhos e SHA-256 estão registrados em MEMORIA_CONTINUA.md.
- J18: preservar backups incompletos após promoção e só limpar par com diretório + manifesto correspondentes; teste de diretório órfão e manifesto órfão. Alterações só no helper e OfflineTests, nas duas variantes.
- Score musical permanece 92/100.


## Portagem J19/J20 para a variante Equipe — aguardando CI (08/12/2026)
- Commit de código Equipe: 3968ce840361ab9b465d0e164e3cc90eea53923d.
- Portados seletivamente: retenção fail-safe de backups completos/incompletos no AtomicRuntimePromotion (J19); AsyncSemaphoreLease; RuntimeModelPathGuard; proteção contra reparse points na fingerprint de diretórios; integração do lease no PrepareAsync/AlignReferenceAsync; testes offline de cancelamento/serialização/path traversal; csproj de OfflineTests.
- Ajustado o teste de recuperação que antes esperava apagar o backup rollback mesmo com runtime ativo válido. Agora o teste exige preservação integral do par de backup e manifesto órfão.
- Nenhum XAML, recurso visual, posição de navegação, player, timeline, Main ou APK foi alterado. A variante Equipe mantém a lateral direita.
- Status: código commitado, mas ainda não declarado aprovado. Aguardar Windows build, OfflineTests Ubuntu/NTFS, timeline e artefatos da própria branch Equipe.
- Score musical permanece 92/100; as mudanças são confiabilidade do runtime, não evidência acústica.


# RETOMADA — Estúdio IA conversacional + sincronismo prévio (08/12/2026)

Plano integral: `docs/PLANO_RECONSTRUCAO_ESTUDIO_IA_E_SYNC_PREVIO_2026-12-08.md`.

## CI e HEAD confirmados
- Principal: `feature/ai-sync-original-left`, SHA `dd2412780f4f813c9d511c7ce34844ceb496a000`, Windows #2996/run `48087894135`, SUCCESS. Artefatos: Windows x64 `16183045244`; portable `16183085171`; installer `16181992122`.
- Equipe: `feature/ai-sync-equipe-right`, SHA `36ce1a22a0532e1944239c4afc31b1ba969c0edb`, Windows #2998/run `48089131301`, SUCCESS. Artefatos: Windows x64 `16179484639`; portable `16180118510`; installer `16181242478`.
- Nos dois runs, cloud-worker-tests e build SUCCESS. Isso não comprova aceite real de chat, geração, sincronismo, tremulação ou Holyrics.

## Situação honesta
- IA: Google embutido; Imagens/Vídeos sem geração comprovada; ComfyUI localhost:8188 indisponível; Projetos vazio; Motores sem prova de runtime ativo; Atualizações precisa explicitar hash/licença/instalação; botão IA encaminha incorretamente.
- Sync: usuário demonstrou letra e gravação de canções diferentes associadas. Requisito não atendido. Playback instrumental exige referência cantada compatível e transferência temporal validada.
- Pedidos: tremulação vertical reportada; causa ainda não diagnosticada.
- Score 92/100. B2 acústico (6 pontos) e aceite físico Windows/Holyrics (2 pontos) pendentes.

## Próxima sequência
1. IA-0: mapear views, handlers, navegação, motores, contratos, persistência e estado dos runtimes.
2. SYNC-0: rastrear as três entradas até fingerprint, identificação de versão, fonte da letra, ASR de canto, alinhamento, transferência playback, timeline e projeção.
3. PED-0: reproduzir e isolar causa da tremulação.
4. Registrar arquivos/diff mínimo e pré-registro; então implementar seletivamente nas duas branches.
5. Atualizar Ajuda/testes, verificar CI e artefatos de ambas; manter B2/aceite físico separados.

Proteções: preservar layouts Principal esquerda/Equipe direita; não alterar main, não fazer merge, não tocar Android/APK/DeX. Alterações visuais limitadas ao workspace IA solicitado; Ao Vivo/Próxima/Pedidos somente para integração mínima do sync e correção comprovada da tremulação. Não projetar letra ambígua nem elevar score por CI/testes sintéticos.


## Auditoria IA/SYNC/PED-0 — 08/12/2026
- Pesquisa: Google é chamado diretamente por WebView2 em `BuildResearchPanel()`; Projetos é placeholder estático; Imagens/Vídeos enfileiram no ComfyUI, mas não recuperam o arquivo final para o usuário; botão IA reabre o último painel interno, por isso pode cair em Atualizações.
- Sync: Coordinator consulta catálogo/cache/perfis; não há ASR/alinhamento vocal no worker principal. Fingerprint local e perfil Validated exato funcionam como recuperação, mas perfil novo não é gerado automaticamente ao entrar link. mVocalToolkit adapter não está ligado ao pipeline nem oferece transcrição; WhisperX local é opcional e requer revisão humana.
- Pedidos: refresh por status Request reconstrói toda a lista e restaura scroll/foco; suspeito da tremulação, ainda sem reprodução que confirme.
- Arquivos compartilhados idênticos: AiPreparationIntegration, AiPreparationCoordinator, MVocalToolkitClient, WhisperXForcedAlignmentClient, AiSyncProfiles. Diferem por variante: AiStudioWorkspace, MainWindow.xaml, Requests, NextLyrics. Portar sem copiar XAML.
- Pesquisa técnica: mVocalToolkit API (transcribe/align/separate/refine/jobs) parece candidato a backend; confirmar modelos PT-BR/licenças. TIFA pesos não incluem PT e têm NC-SA. MOSS-Music 8B exige GPU; opcional. Singhouse lyricsync tem CTC Fusion e MIT para a biblioteca, mas app AGPL; avaliar PT-BR. ELYSY é referência de fluxo, não solução final. Chromaprint serve identidade near-duplicate, não mapear arranjos diferentes.
- Hardware capturado: 4 threads, ~7.9GB RAM, AVX sem AVX2/FMA; modelos 8B e vídeo local não são alvo viável desse PC.
- Próxima ação: correção de roteamento do chat, arquitetura/runtime conversacional, integração de transcrição+alinhamento vocal, teste de falso positivo e reprodução do bug Pedidos. Score 92/100; sem implementação de produto nesta auditoria.


## Requisitos adicionais confirmados pelo usuário — agentes cooperativos e intervalos instrumentais (08/12/2026)
- Não repetir apenas recomendações: integrar ferramentas como agentes cooperativos, com contratos de dados, evidências, confiança, comparação e árbitro. O fluxo deve iniciar automaticamente nos três pontos (Ao Vivo, Próxima, Pedidos).
- Pipeline de música: metadados/candidato cover → fingerprint/identidade → stem vocal → Qwen3-ASR canto PT-BR/segunda opinião → validação da letra → ensemble de alinhadores → transferência para playback do mesmo arranjo → detecção de vocal/instrumental → timeline/projeção.
- Playback instrumental não fornece fonemas; obter referência cantada compatível e transferir cues por estrutura/anchors/tempo. Recusar arranjo diferente ou baixa confiança.
- Novo controle de intervalos sem voz com 3 modos: ocultar texto e retornar no canto; manter fundo; exibir mídia fixa/animação/vídeo escolhidos. Seleção por música/intervalo, pré-carregamento, fades, overrides e hotkeys. Retorno de letra ~1 s antes do canto validado.
- Chat precisa pesquisar profundamente com fontes, transcrever áudio, conversar e gerar imagem/vídeo reais. ComfyUI só conta como sucesso após recuperar o output final via history/view, não ao receber prompt_id.
- Pesquisa de ferramentas: Qwen3-ASR (canto/PT), AutoKaraoke (Qwen+MMS; GPL-3), Turbo Lyrics (XLSR PT), inaVAMOS (speech/music/other; auxiliar), Demucs (stems), LangGraph (orquestração). Ver plano para limites/licenças.
- Não houve código implementado nesta atualização; score permanece 92/100.

## PRÉ-REGISTRO 08/12/2026 — IA nativa/offline-first e execução em lotes

### Pedido explícito do usuário
A IA deve ser integrada nativamente ao Lyravoxen Windows e continuar utilizável sem internet depois que runtimes, modelos e dependências forem instalados/verificados. Offline deve incluir chat/respostas/conversa, perguntas sobre conteúdo local, transcrição/áudio, sincronismo musical, geração de imagens e, quando o hardware suportar, vídeos. Ao enviar a última compilação numa conversa nova, o agente identifica run/SHA/branch, lê a memória e continua sem reiniciar.

### Distinção essencial
- “Nativo/offline” significa runtime integrado ao instalador/aplicativo e modelos armazenados localmente, com download inicial controlado/verificado quando houver internet; depois, execução sem conexão. Não significa que todos os pesos gigantes estarão dentro do instalador inicial.
- A assinatura ChatGPT do usuário não fornece automaticamente credencial/API nem permissão técnica para incorporar o modelo ChatGPT dentro de um aplicativo Windows de terceiros. Não copiar sessão/cookies, automatizar a interface ChatGPT ou expor chaves. Para respeitar o pedido sem API paga, a experiência offline usa modelos abertos locais com licenças verificadas. A assinatura ChatGPT permanece independente.
- Recursos locais são condicionados ao hardware. O PC capturado tem 4 processadores lógicos, ~7,9 GB disponíveis e AVX sem AVX2/FMA; chat pequeno e ASR leve são o primeiro alvo, imagem pode exigir GPU/RAM e vídeo generativo de alta qualidade não é realista nesse hardware. Detectar capacidade e não prometer o impossível. Outro PC/GPU na LAN pode ser servidor local sem internet.

### Arquitetura offline-first requerida
1. Offline AI Runtime Manager: detectar/instalar/atualizar/verificar/ativar/desativar runtimes e modelos locais; catálogo versionado com licença, origem, tamanho, SHA-256, arquitetura, requisitos CPU/RAM/VRAM, dependências, capability tags, path containment e status. Downloads retomáveis/canceláveis e atomicamente promovidos; executar somente artefatos verificados; rollback; consentimento.
2. Local Chat Runtime: backend local (avaliar llama.cpp/GGUF como baseline leve, ONNX Runtime/Sherpa para tarefas); conversa offline, histórico local, RAG sobre Ajuda, arquivos e documentos indexados. Sem internet, informar que conhecimento externo não está atualizado; respostas com base local identificam fontes.
3. Local Music Intelligence: workers locais coordenados por contratos: Qwen3-ASR canto quando hardware suportar, mVocalToolkit/lyricsync/Turbo Lyrics/WhisperX como adapters com licença/modelo validados, Demucs/MelBand-RoFormer para stem, fingerprint, lyric verification, aligner ensemble, arrangement transfer e vocal interval segmentation. Cache e execução offline.
4. Local Image Runtime: ComfyUI gerenciado, workflows versionados, modelos baixados/verificados; completar job até recuperar arquivo final. Offline depois da instalação.
5. Local Video Runtime: ComfyUI + Wan ou alternativa leve, capability gate por VRAM/RAM; pacote opcional, não instalado por padrão em PCs modestos; sem modelo adequado, explicar limitação.
6. Audio I/O: VAD, STT local, TTS local quando instalado; microfone e saída local.
7. Dados locais: conversas, projetos, mídia e índices em AppData/DataRoot com backups, retenção e exportação, sem sincronização obrigatória.
8. Híbrido opcional: atualizar catálogos/pesquisa externa quando houver internet ou usar servidor local na LAN. Nuvem/API não obrigatória.
9. Perfis Lite CPU, Balanced CPU/GPU e High VRAM; instalação por componentes, sem baixar modelos redundantes.
10. Licença por código/peso/dataset/custom node/runtime; bloquear redistribuição sem direito. SHA-256 verificado, SBOM/manifest, allowlist e sem executar scripts arbitrários.

### Lotes de implementação
- OFFLINE-0: pré-registro em memória, retomada e plano nas duas branches antes do código.
- OFFLINE-1: catálogo/contrato de capabilities e diagnóstico de runtimes; identificar modelos locais e ausências.
- OFFLINE-2: runtime manager seguro (manifest, path guard, SHA, downloads retomáveis, instalação atômica, rollback, consentimento).
- OFFLINE-3: chat local real (runtime leve, streaming, histórico e RAG) integrado ao painel Pesquisa/Chat.
- OFFLINE-4: ASR/transcrição e TTS locais, seleção de modelo e teste offline.
- OFFLINE-5: Music Intelligence Orchestrator no pipeline automático das três entradas, ensemble e gates.
- OFFLINE-6: ComfyUI gerenciado, geração de imagem offline com output final recuperado.
- OFFLINE-7: vídeo offline opcional com verificação de hardware/modelos.
- OFFLINE-8: projetos, memória local, fila retomável e Ajuda.
- OFFLINE-9: testes rede desligada, instalação limpa, corrupção/hash, interrupção de download, restart, sem GPU e ambas variantes.

### Pré-registro do primeiro lote de código
Primeiro lote autorizado: serviço de catálogo/diagnóstico de capacidades offline, sem redesenhar workspace e sem tocar layouts, player, sincronismo existente ou Pedidos. Arquivos planejados após leitura: novo Services/OfflineAiCapabilityService.cs, integração mínima apenas em BuildEnginePanel() de MainWindow.AiStudioWorkspace.cs, testes dedicados e Ajuda/retomada. Se contratos atuais não permitirem mudança segura, parar e registrar bloqueio.

### Regra de continuidade
Ao receber uma compilação/run do usuário, buscar execução e artefatos no GitHub, identificar branch/SHA, ler AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e plano, conferir commits/lotes e retomar sem reiniciar. Registrar último commit/run/artefatos reais nas duas variantes. Não alterar main, não fazer merge, não tocar Android/APK/DeX, não misturar layouts.

### Estado inicial
OFFLINE-0 pré-registro; implementação ainda não iniciada. Score de sync permanece 92/100; IA offline terá métricas próprias e não altera score antigo. Nenhum recurso declarado funcional sem teste offline real.

## AUDITORIA DE SOLUÇÃO REAL — 08/12/2026 (continuação)

### Correção de rumo exigida pelo usuário
O usuário rejeita novas descrições de abas/arquitetura e exige integração funcional dos motores, com pesquisa internacional de repositórios, forks, implementações e engenharia reversa pública. Não apresentar botão/diagnóstico como IA implementada. Dark web não será usada: não é necessária para obter código legítimo e verificável; priorizar repositórios públicos, releases, issues, papers e documentação. Não executar código clandestino, não usar credenciais/cookies de terceiros, nem contornar licenças.

### Auditoria objetiva da etapa anterior
- O primeiro lote OfflineAiCapabilityService foi apenas diagnóstico de pré-requisitos, não entrega de chat/geração.
- Runs Windows #3003 (48141503434) e #3004 (48141513289) falharam no mesmo erro de compilação: OfflineAiCapabilityService.cs(70,46) CS0103 HttpRequestException não existe no contexto. Causa: falta using System.Net.Http;. Cloud tests passaram; build Windows não. Não ocultar esta falha.
- Primeiro reparo mínimo desta etapa: adicionar using System.Net.Http; ao serviço nas duas branches, gerar novos runs e exigir build/artefatos antes de seguir.

### Pesquisa técnica externa e decisões técnicas preliminares (não confundir com implementação)
1. Chat local Windows: ggml-org/llama.cpp como runtime portátil gerenciado pelo app, llama-server.exe com API HTTP local/OpenAI-compatible; bind estrito em 127.0.0.1, processo controlado, health check, timeout, logs, encerramento, model path sob DataRoot. Alternativa secundária Ollama (Windows nativo e localhost:11434) apenas se compatibilidade/release binário e CPU antiga for melhor; não depender de serviço instalado separadamente.
2. Modelo chat inicial: Qwen3-0.6B GGUF Q4_K_M (~0.4–0.5 GB) como baseline de baixo consumo e smoke test, com aviso explícito de capacidade limitada; perfis maiores opcionais depois de benchmark. Modelo upstream Qwen3-0.6B tem licença Apache-2.0; usar GGUF de terceiro somente com revisão de origem/quantização e hash. Não afirmar que 0.6B é assistente de alta qualidade; serve para validar pipeline local e máquina modesta.
3. Voz/transcrição: Qwen3-ASR-0.6B/1.7B declara suporte offline a português, voz cantada e músicas com acompanhamento; Qwen3-ForcedAligner-0.6B suporta alinhamento português. Integrar como worker Python local isolado após benchmark em hardware, comparar com WhisperX/mVocalToolkit já existentes e não substituir pipeline validado sem testes A/B.
4. Imagem: leejet/stable-diffusion.cpp suporta Windows, CPU AVX/AVX2/AVX512, Vulkan/CUDA e GGUF/safetensors, além de sd-server. Alternativa ComfyUI Windows portable (inclusive CPU) já está no projeto. Implementar execução real + captura de output/history; CPU sem GPU pode ser muito lenta. Começar por SD Turbo/LCM/quantized apenas após validar modelo, licença, runtime e benchmark; não instalar por padrão.
5. Vídeo: ComfyUI + Wan 2.1 1.3B é opção real, mas mesmo versão 1.3B tem modelo/text encoder/vae pesados e ~8.19GB VRAM reportados em referência nativa; não é solução para PC de 8GB RAM/sem AVX2. Tratar como módulo opcional e permitir servidor de inferência na LAN, sem nuvem paga.
6. TTS: avaliar sherpa-onnx/Kokoro e Piper; selecionar voz PT-BR licenciada e testar empacotamento Windows, sem afirmar voz PT-BR pronta até prova.
7. ComfyUI tem API documentada para prompt, history, outputs e /view; não considerar job aceito como geração completa. O Lyravoxen deve consultar histórico, baixar o arquivo e salvar em sua biblioteca local.

### Primeira fatia funcional a construir
- Corrigir build primeiro.
- Implementar LocalChatRuntimeService: detectar/instalar runtime llama-server.exe e GGUF versionados, SHA-256, download retomável/atomicamente promovido, path guard, iniciar processo com argumentos sem shell, porta loopback livre, health-check /health e /v1/models, POST /v1/chat/completions, streaming SSE ou resposta incremental, histórico local persistido, cancelamento, erro legível, unload/stop. Não chamar qualquer API externa. Usar catálogo fixado por versão/arquitetura/licença/hash e consentimento explícito antes de baixar.
- UI do chat já existente deve enviar mensagens ao serviço real e mostrar resposta; sem redesenhar abas.
- Testes: parser do catálogo, path traversal, SHA incorreto, download interrompido, inicialização/health, chat mock HTTP, timeout, cancelamento, persistência e teste offline com modelo real em runner apropriado.
- Depois, integração real do ComfyUI (status/history/output) e depois Qwen3-ASR e pipeline musical. Vídeo só depois da validação de hardware.

### Estado e honestidade
O chat, imagem, vídeo e voz offline ainda NÃO estão entregues. O único lote enviado antes foi diagnóstico e está com build quebrado. Não somar percentual de conclusão sem checklist ponderado e testes. Não declarar funcional até executar prompt local real e desligar a rede durante o teste.

### Proteções permanentes
Duas branches oficiais: feature/ai-sync-original-left e feature/ai-sync-equipe-right; não alterar main, não mesclar, não misturar Android/APK/DeX ou outros projetos; preservar os dois layouts; qualquer mudança funcional deve ir para ambas. Antes de cada novo código, registrar pedido/arquivos no histórico e retomada nas duas branches. Ao receber a última compilação, buscar automaticamente run/SHA/branch/artefatos e continuar esta linha.

## PRÉ-REGISTRO OFFLINE-3A — CHAT LOCAL EXECUTÁVEL (08/12/2026)
Pedido: implementar tecnologia funcional, não apenas telas ou diagnóstico. Área: chat local do Estúdio de IA nas duas variantes Windows. Arquivos planejados: novo Services/LocalChatRuntimeService.cs; integração do painel de chat em MainWindow.AiStudioWorkspace.cs; Ajuda; testes e memória. Não alterar geometria geral nem áreas não relacionadas.

### Artefatos fixados para a primeira prova de inferência local
- Runtime oficial llama.cpp Windows CPU x64 release b13077: https://github.com/ggml-org/llama.cpp/releases/download/b13077/llama-b13077-bin-win-cpu-x64.zip — 25,640,500 bytes — SHA-256 19dacdc381efc6791e5100e12ffa7708591a4c2ef22fac3149d135e0e036df26. Distribuição CPU x64 escolhida para compatibilidade com máquinas antigas; não pressupor AVX2.
- Modelo base Qwen/Qwen3-0.6B-GGUF, arquivo Qwen3-0.6B-Q4_K_M.gguf, commit Hugging Face fixo 8e42d41f70cb6c571f58c3f31bd9287b372d97cc — 397 MB — SHA-256 b0638f08417a2d3c8652760462eb5407c6e30173cf9608ad0820757a281eea0e. Licença upstream Qwen3: Apache-2.0. Modelo 0.6B é smoke-test/baixo consumo, não modelo premium; qualidade limitada, upgrades depois de benchmark.
- API local llama-server: bind exclusivo 127.0.0.1; nunca expor porta em LAN por padrão, nunca usar API externa. Modelo e runtime em WhisperXSetupService.DataRoot, que já resolve armazenamento AppData/portable.
- Instalação com consentimento explícito, download retomável, SHA-256 antes de ativar, extração ZIP com proteção contra path traversal, promoção atômica, processo iniciado sem shell, health check, request real /v1/chat/completions, histórico local e cancelamento/stop.
- O chat só pode ser declarado funcional após teste de inferência real com modelo e repetição com rede desligada. CI Windows sem modelo pode testar contrato/segurança e mock HTTP; não inventar smoke test real.

### Pesquisa técnica confirmada
- llama.cpp b13077 tem asset Windows CPU x64 com SHA oficial de release, e oferece llama-server.
- stable-diffusion.cpp tem release Windows CPU x64 e Vulkan x64 com SHA-256 publicado; isso permite lote posterior de imagem sem empacotar 1.5GB ComfyUI Intel portable por padrão.
- Qwen3-ASR (Apache-2.0) declara áudio speech/singing/song-with-BGM e offline, português; Qwen3-ForcedAligner tem suporte PT.
- ComfyUI tem API de job/history/output, mas a integração atual apenas enfileira prompt; lote posterior deve buscar histórico, baixar output via /view e importar no diretório do Lyravoxen.

### Bloqueios conhecidos
- Runs anteriores #3003/#3004 falharam por falta de using System.Net.Http no diagnóstico; corrigido nos commits 83aff53 e 58897c9. Novos runs #3005/#3006 estão verificando essa correção.
- Não marcar lote concluído até ambos builds passarem. O desenvolvimento do chat pode prosseguir depois da correção confirmada.

## MARCO DE CÓDIGO OFFLINE-3A — 08/12/2026

### Implementação enviada
- Novo serviço LocalChatRuntimeService: instala runtime llama.cpp CPU x64 b13077 e Qwen3-0.6B Q4_K_M GGUF; baixa com retomada por Range; verifica SHA-256; extrai ZIP com validação de path; inicia llama-server apenas em 127.0.0.1:11444; consulta /health; envia POST /v1/chat/completions; mantém histórico JSON local; permite parar o processo.
- O runtime binário é validado pela assinatura SHA-256 do ZIP oficial e gera hash local do executável para detectar corrupção posterior; modelo GGUF é validado pelo SHA-256 fixado.
- Painel CHAT LOCAL conectado ao serviço real; controles de preparar runtime/modelo, enviar mensagem e parar motor. Primeira instalação exige internet e baixa aproximadamente 420 MB; inferência após instalação não chama serviço externo.
- Ajuda atualizada com limitações do modelo 0.6B e fluxo real.

### Commits
- Principal: serviço e UI enviados; HEAD documental/código atual 3230ea18d906a9accad0ed8d46580a87d9d67d1f.
- Equipe: serviço e UI enviados; HEAD documental/código atual 9857312e6ac35afcbc1043a6d67e764b3f38714e.
- Arquivos principais: Services/LocalChatRuntimeService.cs, MainWindow.AiStudioWorkspace.cs, MainWindow.Help.cs.
- Pré-registro OFFLINE-3A já foi commitado antes da implementação em ambas as branches.

### Validação real — status honesto
- Runs Windows #3017 (48143588302) e #3018 (48143598202) estão em andamento no workflow; ambos ainda executam cloud-worker-tests, na etapa Test mobile remote page quando registrados. Nenhum build Windows foi declarado aprovado.
- C# static checks avançaram sem falha visível até a última consulta; Help coverage também avançou sem falha visível. A etapa completa, build e artefatos ainda aguardam conclusão.
- Nenhum modelo foi baixado neste ambiente e nenhum prompt local foi executado. Portanto o chat está implementado no código, mas ainda não está validado como funcional/offline. A validação final requer build CI, instalação do modelo em Windows e teste com internet desligada.
- O modelo Qwen3-0.6B é baseline de baixo consumo, não substituto de um modelo ChatGPT de grande porte; capacidade de resposta limitada. Evoluir para perfil 1.7B/3B apenas após benchmark no hardware.
- Imagens/vídeos ainda não foram completados: a integração ComfyUI atual envia job mas não recupera e importa output final. Próximo lote deve implementar consulta de history, download via /view e armazenamento local; depois integrar stable-diffusion.cpp CPU/Vulkan como alternativa leve. Qwen3-ASR/ForcedAligner continua como próximo lote musical.

### Próxima ação
Aguardar runs #3017/#3018; corrigir qualquer falha exata; quando ambos builds passarem, validar chat com rede desligada. Em seguida executar lote de recuperação real de outputs ComfyUI e lote de Qwen3-ASR, sempre nas duas variantes e com testes reais.

## PESQUISA TÉCNICA REFORÇADA — 08/12/2026 (fontes públicas verificadas)

### Correção de rota e critérios
- O usuário reforça que não quer novas estruturas de UI nem teste manual repetitivo; exige integração de motores reais e evidência objetiva. A preferência por pesquisa na dark web foi registrada, mas a execução será limitada a fontes públicas, repositórios e documentação verificáveis. Não usar executáveis/arquivos de origem obscura: a procedência não garante segurança, integridade ou ausência de malware. A responsabilidade do usuário não torna um binário desconhecido seguro.
- Nenhuma tecnologia deve ser marcada como funcional apenas por instalar, detectar serviço, aceitar prompt ou compilar. Critério de aceite: artefato gerado, baixado/importado, aberto no app, repetível, e teste offline quando a função promete operação offline.

### Descobertas novas, com fontes primárias
1. Chat local: manter llama.cpp como runtime base por suporte a CPU AVX/noAVX, AVX2/AVX512, Vulkan, CUDA, HIP, SYCL e híbrido CPU/GPU. A documentação oficial Qwen3 recomenda escolher build de acordo com ISA/hardware; não assumir AVX2 em Xeon antigo. Fontes: https://github.com/QwenLM/Qwen3/blob/main/docs/source/run_locally/llama.cpp.md ; https://github.com/ggml-org/llama.cpp.
2. Alternativas de runtime a benchmarkar antes de trocar o atual: KoboldCpp (portable one-file com builds CPU/old-PC, API local) e Ollama (serviço local fácil, mas exige gerenciar processo/instalação); Jan é app completo e não deve ser embutido como dependência. Nenhuma substituição até comparar binário, licença, requisitos ISA, API, inicialização/encerramento e RAM em Intel i5/Xeon alvo.
3. Reconhecimento musical: Qwen3-ASR 0.6B/1.7B declara explicitamente suporte a português, offline, fala cantada e músicas com acompanhamento; usar como motor ASR candidato A/B com WhisperX/mVocalToolkit. Qwen3-ForcedAligner suporta timestamps para fala em português, mas a documentação não afirma explicitamente canto; validar letras cantadas com dataset real antes de usá-lo como alinhador definitivo. Fonte: https://github.com/QwenLM/Qwen3-ASR.
4. Separação de voz/instrumental: Ultimate Vocal Remover GUI (UVR 5.6) oferece integração de modelos Demucs e MDX23C, pacotes Windows que incluem Python/PyTorch/dependências, DirectML para Radeon/Intel Arc. É uma referência útil para pipeline vocal, mas seu bundle completo é pesado e não deve ser copiado para o instalador Lyravoxen; avaliar extração do motor/modelos licenciados e execução worker sob demanda. Fontes: https://github.com/Anjok07/ultimatevocalremovergui ; https://github.com/Anjok07/ultimatevocalremovergui/releases.
5. Imagens: stable-diffusion.cpp (preferir upstream https://github.com/leejet/stable-diffusion.cpp e acompanhar forks ativos) suporta Windows, CPU AVX/AVX2/AVX512, CUDA, Vulkan, Metal, OpenCL, SYCL, GGUF/safetensors, VAE tiling/TAESD e inclui suporte recente a famílias de difusão maiores. Melhor candidato para benchmark leve e integração nativa do que empacotar ComfyUI + Python/PyTorch inteiro por padrão. Não afirmar rapidez em CPU: testar resolução pequena, RAM pico e tempo real. Fonte: https://github.com/leejet/stable-diffusion.cpp.
6. Vídeo: LTX-Video v0.9.x está marcado como legado; LTX-2.5 é a linha atual indicada pelo próprio Lightricks (código/pesos no repo LTX-2), com áudio/vídeo sincronizados e multi-shot. Porém requer pipeline PyTorch/ComfyUI e não há evidência de desempenho aceitável em CPU antiga; módulo opcional para máquina com GPU ou servidor local da LAN. Wan2.1 1.3B é alternativa de modelo pequeno, 480P recomendada; repo requer PyTorch >=2.4 e ainda usa modelos pesados. Fontes: https://github.com/Lightricks/LTX-Video ; https://github.com/Lightricks/LTX-2 ; https://github.com/Wan-Video/Wan2.1.
7. ComfyUI: fluxo atual do projeto precisa ser fechado. API oficial: POST /prompt -> prompt_id; acompanhar websocket /ws ou GET /history/{prompt_id}; extrair os outputs e baixar bytes por GET /view?filename=...&subfolder=...&type=output. Só depois salvar no DataRoot/Biblioteca, validar MIME/tamanho e abrir preview. O código atual que apenas retorna prompt_id não completa geração para o usuário. Fontes: https://github.com/Comfy-Org/ComfyUI/blob/master/script_examples/websockets_api_example.py ; https://github.com/Comfy-Org/ComfyUI/blob/master/tests/execution/test_execution.py.

### Ordem técnica revisada
- Gate 0: fechar CI Windows e chat local real; testar em hardware de menor capacidade sem AVX2 e com AVX2. Trocar o modelo 0.6B por perfil 1.7B/3B opcional apenas após benchmark de memória/latência/qualidade.
- Gate 1 (imagens): benchmark stable-diffusion.cpp CPU/noAVX e Vulkan, modelo compacto com licença revisada; integração deve esperar o processo, detectar sucesso, validar e importar PNG final. ComfyUI continua suportado como backend avançado, mas precisa recuperar arquivo de output.
- Gate 2 (música): comparar Qwen3-ASR com WhisperX/mVocalToolkit em conjunto de teste de músicas em português; métricas WER/CER, nomes repetidos/refrões, timestamps e alinhamento por seção; incluir UVR/MDX23C/Demucs como pré-processamento opcional para separar vocal quando o BGM prejudicar a letra.
- Gate 3 (vídeo): LTX-2.5 como candidato principal em GPU; Wan2.1 1.3B como perfil alternativo. Não prometer vídeo offline útil em Xeon CPU sem teste de desempenho; permitir execução remota na LAN sem serviço pago.
- Gate 4 (voz): avaliar TTS local PT-BR e licença da voz; não marcar TTS concluído até gerar WAV real e tocar no app.

### Política de validação anti-retrabalho
- Um único smoke test automatizado por motor antes de liberar interface: entrada de fixture -> inferência real -> arquivo/saída validada -> importação/preview. Testes de unidade e mock para falhas de rede/paths; não usar o usuário como testador de integração.
- Matriz hardware registra CPU/ISA, RAM, GPU/VRAM, sistema e tempos. Seleção automática de backend/modelo; não instalar todos os pesos por padrão.
- Toda versão e modelo com URL oficial fixada, licença, hash SHA-256, tamanho esperado, dependências e caminho de rollback. Sem baixar de domínio/drive desconhecido.
- Status atual permanece: chat foi implementado no código mas ainda aguarda build e inferência real; geração de imagem/vídeo não está concluída; Qwen3-ASR/UVR ainda não integrados.


## DIRETRIZ CENTRAL — IA HÍBRIDA E SINCRONISMO MUSICAL PRIORITÁRIO (08/12/2026)

### Prioridades obrigatórias, sem inversão
1. PRIORIDADE MÁXIMA: sincronismo inteligente de letras com a música. Múltiplas IAs/motores devem cooperar para reconhecer canto e música, identificar trechos e ocorrências repetidas, produzir timestamps/alinhamento, corrigir divergências e preparar antecipadamente os próximos blocos para projeção. A projeção precisa estar pré-carregada e disparar no tempo correto, sem atraso, salto ou repetição errada. O pipeline deve manter compatibilidade com o fluxo atual de projeção e com as duas variantes de layout.
2. IA independente híbrida: um único Lyravoxen deve operar online e offline. Offline: chat, recursos e modelos locais já baixados, processamento local, arquivos e biblioteca sem internet. Online: ampliar capacidades, permitir modelos maiores/serviços opcionais e obter atualizações reais. A alternância online/offline deve ser automática e transparente, sem perder conversa, arquivos, configuração, fila ou sessão. A interface deve informar modo ativo e recursos indisponíveis sem conexão.
3. Atualização real online/offline: online, consultar manifesto/versionamento assinado, baixar componentes/modelos, validar hash e licença, instalar com rollback; offline, permitir importar pacote de atualização previamente baixado por arquivo/local/rede USB, validar assinatura/hash e aplicar sem internet. Não chamar de atualização offline apenas abrir o aplicativo sem conexão.

### Tecnologias candidatas e repositórios oficiais para integração/avaliação
- LLM/chat local e API OpenAI-compatível: llama.cpp — https://github.com/ggml-org/llama.cpp (motor já iniciado no código; validar ISA CPU, chat real e modo sem internet).
- Modelos de chat: Qwen3 — https://github.com/QwenLM/Qwen3 (perfil leve e perfis maiores conforme RAM/CPU; pesos separados do runtime).
- ASR musical e fala cantada em português, offline/streaming: Qwen3-ASR — https://github.com/QwenLM/Qwen3-ASR (candidato prioritário para A/B; README declara singing voice e songs with BGM).
- Alinhamento forçado de texto/áudio: Qwen3-ForcedAligner dentro do projeto Qwen3-ASR — https://github.com/QwenLM/Qwen3-ASR (documentado para speech; canto precisa teste real e não será presumido).
- Separação vocal/instrumental: UVR — https://github.com/Anjok07/ultimatevocalremovergui ; modelos/implementações Demucs — https://github.com/facebookresearch/demucs ; MDX-Net/MDX23C via ecossistema UVR. Usar como pré-processamento opcional, licenças e pesos revisados individualmente.
- Geração de imagens local: stable-diffusion.cpp — https://github.com/leejet/stable-diffusion.cpp (CPU/Vulkan/GPU; benchmark em hardware real antes de selecionar modelos).
- Orquestração multimodal e recuperação de outputs: ComfyUI — https://github.com/Comfy-Org/ComfyUI (não basta enfileirar prompt; recuperar arquivo final por history/view e importar à biblioteca).
- Geração de vídeo e áudio sincronizados: LTX-2 — https://github.com/Lightricks/LTX-2 (linha indicada pelo upstream como atual; GPU/VRAM de alto porte, módulo opcional ou worker LAN).
- Alternativa vídeo 1.3B: Wan2.1 — https://github.com/Wan-Video/Wan2.1 (avaliar tamanho, VRAM e velocidade; não prometer CPU antiga).
- TTS local: Piper — https://github.com/rhasspy/piper (avaliar licença atual do runtime e de cada voz PT-BR; só integrar após produzir WAV real e validar voz/licença).
- Downloads e pacotes: manter downloads retomáveis, SHA-256, manifesto assinado, origem oficial e rollback. Runtime/modelo devem ser módulos opcionais e sob demanda, não empacotar todos os pesos no instalador base.

### Critérios de validação para sincronismo (prioridade máxima)
- Montar conjunto de músicas brasileiras com áudio real e letras de referência, incluindo voz solo, banda cheia, backing vocals, refrões repetidos, introduções instrumentais, mudanças de andamento e gravações ao vivo.
- Medir WER/CER da letra, precisão temporal por palavra/linha, erro de início/fim, detecção de seção e identificação correta da ocorrência de refrão repetido.
- A/B test: pipeline atual WhisperX/mVocalToolkit vs Qwen3-ASR + alinhador; testar separação vocal UVR/Demucs como etapa opcional.
- Teste de projeção end-to-end: preparar letras antes da música, reproduzir áudio, verificar que cada bloco chega antes do instante de exibição e registrar latência/jitter e erros. Regressão nas duas variantes original-left e equipe-right.
- O motor só será considerado validado quando gerar alinhamento e projeção com arquivo/relatório de teste reproduzível; build verde sozinho não basta.

### Online/offline e atualização
- Um único perfil de dados e histórico local; conectividade seleciona recursos disponíveis, não uma aplicação diferente.
- Cache local dos modelos e componentes; após download verificado, inferência local deve funcionar com rede desligada.
- Atualização online: consultar versão, baixar delta/pacote, validar hash/assinatura, preparar staging, trocar atomicamente e permitir rollback.
- Atualização offline: importar pacote assinado de atualização; validar compatibilidade, assinatura/hash, dependências e versão; instalar sem rede e oferecer rollback.
- Registrar claramente o que funciona offline, o que requer internet e o que requer GPU/worker LAN.

### Comando de retomada
Ao usuário enviar a última compilação/execução GitHub Actions, localizar o run mais recente nas branches feature/ai-sync-original-left e feature/ai-sync-equipe-right; identificar SHA, jobs, artefatos e logs; ler este comando, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e plano de IA. Retomar sem pedir ao usuário para repetir contexto. Nunca alterar main nem misturar variantes. Prioridade imediata: (1) confirmar chat local real e build atual; (2) fechar o pipeline de sincronismo musical multi-IA e projeção antecipada; (3) implementar atualização online e pacote offline verificável; (4) recuperar/importar outputs do ComfyUI; (5) integrar os demais motores por gates de teste automatizado. Não marcar recurso concluído sem prova funcional.


## 08/12/2026 — Retomada IA híbrida / SYNC-S1 e pesquisa global

Pedido retomado: sincronismo musical multi-IA, chat local online/offline, atualização verificável e projeção antecipada. Branches exclusivas: Principal feature/ai-sync-original-left e Equipe feature/ai-sync-equipe-right; main e merge proibidos.

Baseline: Principal 3110863 / Windows #3019 / run 48145440053 SUCCESS; Equipe ed905ed / Windows #3020 / run 48145451166 SUCCESS. Ambos com artefatos Windows x64, portable e installer.

SYNC-S1 implementa metadados de seção em LyricOccurrenceIndexer: marcadores conhecidos deixam de ser tokens cantados; cada passagem por verso/refrão recebe índice próprio; ocorrências repetidas preservam ordem e offsets. A primeira execução expôs falha no reconhecimento de marcadores; corrigida por parser delimitador simples e fixture CRLF real. Principal HEAD 258e111 contém a correção, mas ainda necessita CI completa; run #3026 (48151486374) falhou no SHA antigo 5f454710. Equipe HEAD 4c547fa está em validação no run #3025 (48151359008): cloud-worker-tests SUCCESS, build Windows em andamento no momento deste registro.

Pesquisa global registrada em docs/AI_SYNC_GLOBAL_TECHNOLOGY_RESEARCH_2026-12-08.md. Qwen3-ASR declara suporte a canto/música com BGM e Português; Qwen3-ForcedAligner suporta Português, mas o upstream o descreve para fala, então exige validação específica em canto. Singhouse/lyricsync e AutoKaraoke são referências de arquitetura com revisão de licenças obrigatória. Nenhum código externo foi copiado.

Lacunas: mVocalToolkit e Turbo-Lyrics rodam separadamente em modo sombra; não há orquestração multi-IA que combine resultados nem promoção automática segura para timeline/projeção. Não há separador neural integrado; Qwen3-ASR/ForcedAligner ainda não executam no app; chat local precisa smoke test de inferência real/histórico/offline; atualização por pacote offline e rollback pendentes; corpus cantado PT-BR e aceite físico Windows/Holyrics pendentes.

Score musical oficial permanece 92/100; nenhuma pontuação adicional por CI sintética, pesquisa ou parser. Próximas etapas: fechar CI dos dois SHAs; propagar SectionLabel até a prévia de alinhamento; criar smoke test real do chat local; depois integrar pipeline de múltiplas IAs e stems.


## 08/12/2026 — Confirmação final do lote IA local nas duas variantes

- Principal #3030 / run 48154056945 / SHA ecd2dddea32cd561a63c2ac963a445dd5fa892dc: cloud-worker-tests SUCCESS, build SUCCESS e smoke real Qwen3 SUCCESS.
- Equipe #3032 / run 48154776947 / SHA f8579665b2c4e6f21c339794c51bdd7729cfcb29: cloud-worker-tests SUCCESS, build SUCCESS e smoke real Qwen3 SUCCESS.
- Nas duas variantes, o runtime llama.cpp (25.640.500 bytes; SHA-256 19dacdc381efc6791e5100e12ffa7708591a4c2ef22fac3149d135e0e036df26) e o modelo Qwen3-0.6B Q4_K_M (396.704.416 bytes; SHA-256 b0638f08417a2d3c8652760462eb5407c6e30173cf9608ad0820757a281eea0e) foram verificados.
- A inferência retornou LYRAVOXEN_LOCAL_OK e o histórico local recuperou pergunta e resposta.
- Artefatos Equipe: Windows x64 16212239075 (88.14 MB), portable 16212283969 (88.13 MB), installer 16212289094 (62.64 MB).
- Artefatos Principal: Windows x64 16211868729 (88.11 MB), portable 16211269327 (88.11 MB), installer 16210569773 (62.62 MB).
- Turbo-Lyrics Windows CPU model-load SUCCESS nas duas variantes: Principal run 48152625495; Equipe run 48152679925. Ambos validaram carregamento CTC, FFmpeg WAV e rejeição de silêncio.
- O teste de inferência ainda não bloqueou saída externa; Principal recebeu o lote de firewall offline no run #3033. Equipe deve receber a mesma mudança depois da CI atual da Principal.

### SYNC-S3 — pré-registro técnico
Transportar WordIndex/OccurrenceNumber/LineIndex/StanzaIndex/SectionIndex/SectionLabel para WordCue a partir da letra de referência, nos parsers Turbo-Lyrics e mVocalToolkit. Atualizar VocalAlignmentComparisonService para comparar por identidade explícita quando disponível, mantendo LCS como fallback legado; preservar metadados em LyricEngineShadowRouter.CloneCue. Adicionar teste em que a primeira de duas palavras iguais é omitida, verificando que a segunda ocorrência não é deslocada. NeedsReview permanece obrigatório e nenhuma promoção automática será habilitada.

Score musical oficial permanece 92/100. Os testes estruturais e de inferência local não substituem benchmark acústico cantado PT-BR nem aceite físico Windows/Holyrics.


## Correção técnica do pré-registro SYNC-S3 — 08/12/2026

A inspeção comparativa confirma que a Equipe já possui o contrato de identidade de ocorrência em WordCue e no VocalAlignmentComparisonService. O próximo lote deve completar a propagação desse contrato e portá-lo para a Principal, não criar um segundo esquema numérico concorrente.

Contrato canônico:
- SectionId: identidade estável da seção (por exemplo, refrao).
- OccurrenceId: identidade da passagem específica (por exemplo, refrao_02 e refrao_03).
- Layer: camada vocal (lead como padrão; backing/adlib quando explicitamente informado).

Implementação SYNC-S3:
1. Estender LyricWordOccurrence/LyricOccurrenceIndexer para gerar SectionId e OccurrenceId determinísticos a partir de SectionLabel e SectionIndex, preservando WordIndex/OccurrenceNumber no indexador.
2. TurboLyricsAlignmentParser e MVocalToolkitResultParser transferem SectionId/OccurrenceId/Layer para cada WordCue somente quando a sequência lexical e a contagem de cues forem exatas.
3. Completar a propagação nos parsers da Equipe e portar para Principal a comparação já existente na Equipe (SectionId + OccurrenceId + Layer + token).
4. LyricEngineShadowRouter.CloneCue preserva SectionId, OccurrenceId e Layer.
5. Teste obrigatório: primeira ocorrência idêntica omitida, segunda ocorrência continua pareada ao occurrence_id correto; divergência de Layer deve ser rejeitada.
6. NeedsReview permanece obrigatório; nenhuma promoção automática.

### Correção do teste offline estrito
Principal run #3033 / 48155987376 falhou apenas na criação da regra de firewall: o Windows rejeitou a notação de intervalo IP usada em RemoteAddress. O smoke não chegou à inferência. O run #3034 usa CIDR válidos e está em andamento. Após aprovação na Principal, aplicar a mesma regra na Equipe.


## Resultado Principal #3035 — inferência Qwen3 com saída externa bloqueada

A Principal concluiu run #3035 / 48157631054 / SHA 63af0dd14080f7eeb6b4e2a35cca2f2e17074789 com SUCCESS nos jobs cloud-worker-tests e build.

O log confirma:
- OFFLINE_EGRESS_BLOCK_ACTIVE para llama-server.exe, dotnet.exe e pwsh.exe.
- OFFLINE_NETWORK_EGRESS_BLOCKED_OK.
- LOCAL_CHAT_INFERENCE_OK: LYRAVOXEN_LOCAL_OK.
- Runtime e Qwen3-0.6B foram verificados por SHA-256 antes do bloqueio.
- O histórico local foi recuperado pelo smoke harness.

Artefatos Principal: Windows x64 16213847209 (88.11 MB), portable 16214642850 (88.11 MB), installer 16213772354 (62.62 MB).

A Equipe ainda precisa executar exatamente o mesmo teste offline estrito. O código de teste com grupos nativos Internet/Internet6 está preparado para ser aplicado na Equipe depois da validação do lote atual da Principal.


## Pré-registro N2 — endurecer elegibilidade do benchmark humano/acústico (08/12/2026)
Portagem da correção N2 da Principal: o avaliador deve rejeitar anotação humana vazia/inválida, anotadores repetidos, adjudicador sem identidade independente, RunId duplicado, engine sem identidade e execução sem timeline comparável. Métricas ficam nulas em qualquer falha. Arquivos: LyricSyncBenchmarkService.cs e OfflineTests/Program.cs. Preservar o layout Equipe (rail direito), sem alterações em XAML, player, Android ou main. Aguardar CI exata e artefatos desta branch. Score permanece 92/100; gate estrutural não prova benchmark acústico real.


## Pré-registro N3 — comparação pareada de engines por identidade real de áudio/letra (08/12/2026)

### Lacuna identificada
O Lyravoxen já executa mVocalToolkit e Turbo-Lyrics em modo sombra, mas os resultados aparecem em painéis separados. O parser confirma caminho do arquivo, porém caminho igual não é fingerprint de conteúdo. Ainda não há comparação pareada explícita que prove que ambos os engines receberam exatamente os mesmos bytes de áudio e a mesma revisão da letra.

### Objetivo
- Criar um contrato de evidência pareada que receba SHA-256 calculado localmente do áudio e da letra para cada execução.
- Rejeitar comparação se hashes de áudio/letra divergirem, estiverem ausentes/malformados ou se os motores/timelines não forem identificáveis/validáveis.
- Quando as identidades coincidirem, comparar timelines por palavra, seção, ocorrência e camada; calcular métricas de fronteira e encaminhar ao LyricEngineShadowRouter.
- Manter NeedsReview=true e CanPromote=false em todos os casos. A comparação nunca altera a timeline original nem projeta resultado automaticamente.
- Integrar o painel IA Musical para comparar resultados mVocalToolkit e Turbo-Lyrics apenas quando ambos tiverem sido executados com o mesmo vocal stem WAV e a mesma letra exata. Exibir divergência e motivos sem ocultar resultados individuais.

### Arquivos previstos
- Novo `src/Lyravoxen.Desktop/Services/LyricEngineShadowComparisonService.cs`.
- `src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs` (somente conteúdo do painel IA Musical, sem alteração da geometria global/XAML).
- `tests/Lyravoxen.OfflineTests/Program.cs` e csproj.
- Portagem seletiva idêntica nas branches Principal e Equipe.

### Testes
- Mesmo SHA de áudio + mesmo SHA de letra + timelines válidas => comparável, mas revisão obrigatória.
- Áudio diferente, letra diferente, hash malformado/ausente, timeline inválida ou engine sem identidade => comparação bloqueada.
- Refrões repetidos com SectionId/OccurrenceId/Layer são comparados por ocorrência.
- Divergência temporal e lexical aparece em métricas/diagnósticos; nenhum resultado é promovido.
- Atualização de um dos resultados invalida a comparação anterior para evitar comparar jobs de versões diferentes.

### Critério
CI terminal exata nas duas variantes, quatro artefatos verificados e diff visual sem alterações de layout. O lote cria comparação shadow reproduzível, não comprova precisão acústica PT-BR nem acrescenta pontos ao score 92/100.


## Pré-registro N4 — robustez do smoke de inferência Qwen3 (08/12/2026)
Run Equipe #3043 / `48162691833` / SHA `f948bee57ba3b04dcbf6271f1816ce6d6f2119b6`: OfflineTests e C# static checks passaram; build parou no smoke Qwen3 porque a assertion exigia token literal `LYRAVOXEN_LOCAL_OK`, enquanto o modelo respondeu `LYRAVOXEN OK.`. Correção planejada somente em `tests/Lyravoxen.OfflineTests/Program.cs`: prompt curto com sentinela `LYRAVOXEN`; validar resposta não vazia/limitada e presença da sentinela no texto e histórico, mantendo verificações de SHA, runtime ativo, histórico e bloqueio de rede. Portar às duas branches e aguardar CI terminal antes de continuar N3. Não é falha do lote N2; score musical permanece 92/100.


## Resultado N2 + N4 — Equipe (08/12/2026)
- N2 inicial SHA `f948bee57ba3b04dcbf6271f1816ce6d6f2119b6`; run #3043 / `48162691833`: cloud-worker-tests SUCCESS e OfflineTests Windows SUCCESS, mas build parou no smoke Qwen3 por assertion excessivamente literal (`LYRAVOXEN_LOCAL_OK` vs resposta `LYRAVOXEN OK.`). Falha era do teste de formato, não dos testes N2.
- N4 ajustou o smoke para validar resposta não vazia/limitada e presença do sentinela `LYRAVOXEN`, mantendo hash, inferência local e histórico. SHA `d0299e08d42ac42a8e3e45c5be323ff9f0c6ba71`; Windows build #3044 / run `48163479605` SUCCESS em cloud-worker-tests e build.
- Artefatos: Windows x64 `16219341497`, portable `16220261454`, installer `16217258193`. A paridade de chat offline agora tem evidência de CI nesta branch para o smoke atual. Score musical permanece 92/100.


## Resultado N3 — Equipe (08/12/2026)
- Run #3048 / `48164978468` / SHA `23dda379229ae73350817118abfbcf0348d619b3` SUCCESS para contrato pareado e testes unitários iniciais; execução posterior com UI #3050 / `48166270433` / SHA `5ba14d79c5b971863738f59440f1ad9b3cac58d2` SUCCESS nos dois jobs.
- Artefatos #3050: Windows x64 `16221365337`, portable `16219083709`, installer `16218808752`.
- Painel Equipe agora compara mVocalToolkit × Turbo-Lyrics somente quando SHA-256 do áudio e da letra coincidem. Comparação diagnóstica; NeedsReview obrigatório, sem promoção automática.

## Pré-registro N5 — métricas de concordância entre anotadores humanos
- Mesmo escopo da Principal: calcular comparação de todos os pares independentes de anotações com `VocalAlignmentComparisonService`; expor pair count, matched/missing/extra, lexical agreement e mediana/P95/máximo da diferença absoluta das fronteiras de palavras.
- Comparabilidade impossível => benchmark inelegível; diferenças lexicais/temporais válidas são registradas, não escondidas nem convertidas em aprovação automática. Adjudicador continua referência; NeedsReview permanece obrigatório.
- Testes com 2/3 anotadores, alinhamento igual, desvio temporal, omissões/extras e falta de interseção. Portar no serviço/testes sem alterar layout Equipe. Score permanece 92/100.


## 08/12/2026 — Atualização de continuidade: build #3074 e escopo universal de hardware

### Build e evidência
- Run #3074 / 48179991322 concluído `COMPLETED / SUCCESS` para `feature/ai-sync-original-left`, commit `7f33eb048813cdb57f24dfd6c3e72354b63a9752`.
- Jobs: `cloud-worker-tests` SUCCESS e `build` SUCCESS. Etapas incluem testes offline Windows, verificação de inferência Qwen3 chat local, restore/build, cue timeline e geração/upload de Windows build, portable ZIP e installer.
- O escopo de #3074 é trust gate de manifesto confiável e importação I/O do orquestrador N7.
- Não foi possível localizar a branch Equipe pelo termo de busca usado nesta consulta; conferir branch real e run #3073 separadamente. Não declarar paridade/validação dupla ainda.

### Decisão/requisito
- Usuário esclareceu que i5 e Xeon são apenas os equipamentos de teste disponíveis agora; produto precisa funcionar em ampla variedade de CPUs/PCs, do baixo custo ao alto desempenho, e incorporar recursos possíveis de acordo com capacidade.
- Não limitar requisito a marcas Intel ou famílias i5/Xeon. Incluir AMD e outras arquiteturas somente quando dependências/OS e testes oferecerem suporte.
- CPU-first, GPU opcional, fallback e detecção real de instruções/capacidades são princípios de arquitetura; perfis propostos não são certificação.

### Documentos de hardware/licença
- Planejados dois arquivos: `docs/HARDWARE_COMPATIBILITY_MATRIX.md` e `docs/AI_ENGINE_LICENSE_REGISTRY.md`.
- Descrever no primeiro a detecção já presente no `HardwareCapabilityService.cs` (OS, arquitetura, PROCESSOR_IDENTIFIER, logical processors, memória, AVX/AVX2/FMA) e lacunas (GPU/backend/driver, AVX-512, disco, orçamento individual por modelo).
- No segundo, separar licenças de código, pesos, datasets, codecs, runtime e serviços. FFmpeg exige revisar flags de build; engine/modelo com licença/hash/proveniência desconhecida permanece inelegível.
- Lotes U1–U8 e L1–L6 são proposta, não código implementado. Não aumentar percentual funcional sem evidência.

### Próxima ação
- Verificar #3073 e localizar branch Equipe correta.
- Iniciar U1 somente após Actions quiescentes: auditar consumidores de HardwareCapabilityService, contrato de capability, manifestos e inventário de dependências. Documentação deve ser atualizada antes de implementação; portar seletivamente para Principal/Equipe conforme protocolo AGENTS.
- Preservar layouts, XAML, player, projeção e branch main.


## Correção documental de continuidade — execução #3073/#3074 e lotes U/L (08/12/2026)
- Confirmação posterior à gravação documental: run #3073 Equipe / 48179854068 / SHA b21194adf84af5a17503b330775ae1559ef7ec0c COMPLETED/SUCCESS, com jobs cloud-worker-tests e build SUCCESS. Run #3074 Principal / 48179991322 / SHA 7f33eb048813cdb57f24dfd6c3e72354b63a9752 também COMPLETED/SUCCESS, ambos jobs SUCCESS. As duas variantes validaram o trust gate do N7.1/N7.2.
- Commits documentais na Principal foram concluídos: hardware matrix da66c461c01ceebd83df0386ac78a122c6d366c0; license registry b5df182531cd202e11e70d8e5c0b1b0feef2f390; roadmap 36d075e5465444692a10c7909ea111438a0b4484; retomada 48b1d00772899f840c522f12c91047c94641ccd6; memória 37631d09322c8eacd8caca6083fac3491d3c5a1a. O último HEAD da Principal observado nesta verificação é 37631d09322c8eacd8caca6083fac3491d3c5a1a.
- Esses commits são documentais e ainda não foram espelhados na branch Equipe. Código de HardwareCapabilityService não foi alterado. Não recalcular percentual funcional: apenas documentos e CI de infraestrutura aprovados.
- Próxima ação: espelhar os dois documentos de matriz/licenças e as atualizações do roadmap/memória/retomada na Equipe, preservando diferenças próprias; depois U1 auditar consumers do HardwareCapabilityService e manifests. Não alterar main, layouts, player ou projeção.


## 08/12/2026 — Lotes U1 concluído em auditoria; U2a preparado
- Confirmado #3074 Principal / 48179991322 / SHA 7f33eb048813cdb57f24dfd6c3e72354b63a9752 e #3073 Equipe / 48179854068 / SHA b21194adf84af5a17503b330775ae1559ef7ec0c: ambos jobs cloud-worker-tests e build SUCCESS.
- Lida a política AGENTS e Windows layout. Arquivos obrigatórios de retomada, histórico de Cadastro e política Principal/Equipe foram consultados; docs legados de continuidade refletem estado antigo e não substituem RETOMADA_ATUAL.
- U1 audit: HardwareCapabilityProfile tem construtor positional; AutonomousAlignmentOrchestrator usa LogicalProcessors, AvailableMemoryBytes e Avx em DetermineConcurrency; fixture OfflineTests instancia o record posicionalmente. AvailableMemoryBytes é GC TotalAvailableMemoryBytes, não RAM física livre. Não há GPU/driver/VRAM nem AVX-512 no serviço atual. Code search global não retornou resultados confiáveis; consumidores não considerados exaustivamente mapeados.
- Documento `docs/U1_HARDWARE_CONSUMER_AUDIT.md` registra achados e plano U2a.
- U2a em preparação: adição compatível de propriedades init-only SSE/SSE2/AVX-512F e métricas GC; preservar construtor existente, não mexer em scheduler, UI, layout, player, cues, projeção ou trust gate.
- Próxima ação: commitar registros de intenção nas duas branches antes da implementação; então adicionar campos e testes, validar CI nas duas variantes. U3 depende de inventário de memória por engine/modelo.


## U2a — CI de detecção aditiva de capacidades em andamento (08/12/2026)
- Código alterado somente em `src/Lyravoxen.Desktop/Services/HardwareCapabilityService.cs`: propriedades init-only compatíveis `Sse`, `Sse2`, `Avx512F`, `MemoryLoadBytes`, `HighMemoryLoadThresholdBytes`; construtor positional preservado. Recomendação textual deixou de insinuar GPU como critério não detectado.
- Teste atualizado em `tests/Lyravoxen.OfflineTests/Program.cs`: compara flags com .NET intrinsics reais e métricas com `GC.GetGCMemoryInfo()`; explicita que métricas GC não equivalem a RAM física livre. Não foram alterados csproj, scheduler N7, UI, layout, player, cues, projeção ou trust gates.
- Commits funcionais desta variante: service + fixture. HEAD U2a: `3d24a2a29cbe3a26c2fb55bf350b8467c041291e`. CI #3079 / run 48182783230: iniciada, ainda `in_progress` no último check; nenhum sucesso de build declarado. Commits intermediários #3075/#3077 e #3076/#3078 foram cancelados pelo push de correção/qualificação subsequente; não são resultados finais.
- Próxima ação: aguardar run final desta variante, ler qualquer falha real, corrigir somente causa confirmada e repetir nas duas variantes. Após ambas verdes, espelhar resultado e seguir U2b (disco/staging e GPU/backend discovery via mecanismo opcional, sem P/Invoke ad hoc) ou U3 após orçamento por modelo.



## 08/12/2026 — Retomada U2a em CI e pré-registro de lotes U2b/U2c/U3/U4/L1–L6

- Pedido do usuário: avançar no máximo de lotes possíveis sem reiniciar o projeto.
- Runs em acompanhamento: Principal #3079 / run 48182783230 / SHA 3d24a2a29cbe3a26c2fb55bf350b8467c041291e; Equipe #3080 / run 48182790467 / SHA 0da4a7908dc48fbc3d6560592f56e0ef954ddffe. Na última consulta, cloud-worker-tests SUCCESS nas duas e job build ainda em andamento. Não iniciar push funcional até ambas terminarem, devido ao cancel-in-progress do workflow.
- U2a adiciona flags SSE/SSE2/AVX-512F e métricas GC sem alterar assinatura posicional. Métricas GC não significam RAM física livre.
- Próxima ação imediata: consultar novamente os runs. Se ambos SUCCESS, registrar resultados e iniciar U2b; se algum falhar, inspecionar logs/steps e corrigir somente causa confirmada.
- Lotes seguintes pré-registrados no roadmap: U2b armazenamento/staging; U2c provider opcional GPU/backend; U3 orçamento medido por engine/modelo; U4 fallback CPU baseline; L1 SBOM/inventário de componentes; L2–L6 licenças exatas, notices e gate de redistribuição; U6–U8 benchmarks e validação física.
- Inventário L1 preliminar inspecionou csproj, Cargo.toml, lock Python, asset_integrity.py e workflow. Dependências declaradas são pendências de auditoria; nenhuma foi juridicamente aprovada. Confirmar transitivas, pesos, artefatos e hashes.
- Alterações somente Markdown são ignoradas pelo workflow via paths-ignore; esta rodada registra intenção e evidências sem iniciar nova CI. Próximo commit de código deve esperar os runs #3079/#3080 terminais.
- Score funcional musical permanece 92/100; não há nova evidência acústica nem teste físico. Não alterar main, layouts, player, projeção, cues ou trust gates.


## 08/12/2026 — U2a validado nas duas variantes; U2b liberado para implementação
- Principal #3079 / run 48182783230 / SHA 3d24a2a29cbe3a26c2fb55bf350b8467c041291e: COMPLETED / SUCCESS; jobs cloud-worker-tests e build SUCCESS.
- Equipe #3080 / run 48182790467 / SHA 0da4a7908dc48fbc3d6560592f56e0ef954ddffe: COMPLETED / SUCCESS; jobs cloud-worker-tests e build SUCCESS.
- U2a validado em CI Windows x64 e cloud: adição de SSE/SSE2/AVX-512F e métricas GC no HardwareCapabilityProfile, preservando construtor posicional e fixture. Não certifica CPUs físicas sem AVX, não mede RAM física livre e não aumenta score musical.
- Registros documentais U/L foram atualizados nas duas branches. Equipe recebeu os documentos HARDWARE_COMPATIBILITY_MATRIX.md e AI_ENGINE_LICENSE_REGISTRY.md.
- Próximo lote autorizado pelo plano: U2b, diagnóstico passivo de armazenamento/staging, sem criar diretórios, sem alterar scheduler/UI/layout/player/projeção/cues. Arquivos planejados: HardwareCapabilityService.cs e OfflineTests/Program.cs; preservar csproj específicos de cada variante. Depois U2c provider GPU opcional e U3 orçamento por modelo.


## Artefatos CI U2a — quatro pacotes verificados (08/12/2026)
- Principal run 48182783230: app x64 artifact 16226863065 (88,144,242 bytes); portable 16227402399 (88,142,051 bytes); installer 16227374421 (62,644,938 bytes). Todos não expirados.
- Equipe run 48182790467: app x64 artifact 16228521050 (88,169,398 bytes); portable 16227563971 (88,167,654 bytes); installer 16228336365 (62,658,388 bytes). Todos não expirados.
- O workflow produziu os três artefatos por variante. O padrão de release completo considera quatro pacotes (Principal instalável/portable e Equipe instalável/portable); os nomes reais da CI publicam também o app x64 separado, e o portable é um ZIP.


## U2b — implementação Equipe em validação; Principal aguardando (08/12/2026)
- A Equipe recebeu diagnóstico passivo de armazenamento em HardwareCapabilityService.cs e testes em OfflineTests/Program.cs.
- Commits Equipe: 9bf63e0f545e53216364eee7a2ab15f23a2c9baa e correção do fixture 5b095d39b1ddb21a508ebf1f77a0b039468b631e.
- Run #3081 / 48184070696 foi CANCELLED pelo commit corretivo. Run final #3082 / 48184125619 / SHA 5b095d39b1ddb21a508ebf1f77a0b039468b631e estava em andamento na última consulta, sem conclusão terminal.
- Aguardar Equipe SUCCESS antes de portar seletivamente para Principal. Não iniciar U2c/U3 ainda.


## U2b — Equipe CI aprovada; portagem Principal liberada (08/12/2026)
- Run final Equipe #3082 / 48184125619 / SHA 5b095d39b1ddb21a508ebf1f77a0b039468b631e: COMPLETED / SUCCESS. Jobs cloud-worker-tests e build SUCCESS.
- Artefatos do run #3082: app x64 16228452151 (88,170,923 bytes); portable 16229345329 (88,168,815 bytes); instalador 16226889056 (62,652,624 bytes). Artefatos gerados e não expirados no momento da consulta.
- U2b validado na Equipe: StorageCapabilitySnapshot e GetStorageSnapshot consultam raiz do volume, existência do diretório, estado pronto, espaço livre/total e reason code; não criam pasta. Testes incluem caminho existente, staging inexistente sem efeito colateral e caminho com NUL.
- Run #3081 / 48184070696 foi cancelado pelo ajuste do fixture; não conta como falha/sucesso. Run #3082 é o resultado terminal.
- Próxima ação: portar seletivamente o mesmo contrato/testes para Principal, preservando seu csproj e layout; depois CI completa na Principal. U2c e U3 ficam aguardando esta portagem dupla.


## Próxima sequência U2b Principal + L1 inventário (08/12/2026)
- Portagem U2b Principal enviada em commit a23555ca4192eaf3d7f0718d2c7706bdc007c4d5, somente HardwareCapabilityService.cs e OfflineTests/Program.cs; construtor original preservado, sem alterações de csproj/layout.
- CI Principal #3083 / run 48185155456 / SHA a23555ca4192eaf3d7f0718d2c7706bdc007c4d5 estava QUEUED na última consulta. Aguardar resultado terminal; não declarar U2b completo nas duas variantes antes de SUCCESS.
- L1 inventário preliminar: registrar manifests e artefatos conhecidos, lacunas de lock/SBOM, pesos e licenças exatas. Arquivo planejado: docs/L1_COMPONENT_INVENTORY_PRELIMINARY.md, somente evidências observadas; sem aprovar redistribuição ou adicionar dependências.
- Evidências atuais: NuGet direto com versões fixadas no csproj; Python lock com versões, mas sem hashes; Cargo.toml sem Cargo.lock versionado; FFmpeg instalado por Chocolatey sem versão/hash fixados no workflow; uBlock Origin Lite com release fixada, mas download de LICENSE é warning não bloqueante; Qwen3/llama.cpp e Whisper têm hashes/refs fixados em código, mas licenças de pesos/runtime ainda precisam ser confirmadas.
- Depois do inventário: L2 coletar licenças oficiais e transitivas; L3 auditar FFmpeg/codec e redistribuição; L4 notices; L5 trust gate; L6 CI gate. Não mexer no pacote para distribuição até revisão.


## Continuidade após portagem U2b Principal e L1 preliminar (08/12/2026)
- U2b Equipe está aprovado no run #3082 / 48184125619 / SHA 5b095d39b1ddb21a508ebf1f77a0b039468b631e; artefatos app/portable/installer foram publicados.
- Portagem Principal enviada em SHA a23555ca4192eaf3d7f0718d2c7706bdc007c4d5. Run #3083 / 48185155456 estava IN_PROGRESS na última consulta, job cloud-worker-tests executando Test mobile remote page; nenhum resultado terminal ou artefato ainda. Não declarar U2b duplo concluído.
- Criado docs/L1_COMPONENT_INVENTORY_PRELIMINARY.md nas duas branches. L1 parcial: NuGet direto, Python lock, Cargo.toml, Turbo-Lyrics/PT checkpoint, Whisper model, Qwen3/llama.cpp, uBlock, FFmpeg e artefatos observados. Bloqueadores registrados: Cargo.lock ausente, NuGet transitive lock/SBOM ausentes, Python lock sem hashes, FFmpeg sem versão/hash, licença de extensão não bloqueante, pesos/licenças por confirmar, SHA-256 de pacotes finais pendente.
- Próxima ação: concluir #3083; se SUCCESS, U2b duplo aprovado. Depois L2 coletar licenças upstream exatas; L3 fixar Cargo/FFmpeg; L4 SBOM/notices; L5 trust integration; L6 gate de release. U2c GPU só após escolher provider confiável sem dependência obrigatória; U3 só após medir requisitos reais de cada engine.
- Nenhuma alteração em main, layouts, player, projeção, cues, trust gates ou score funcional musical. Não aumentar 92/100 com testes de infraestrutura.


## L2 — coleta inicial de licenças upstream (08/12/2026)
- Foram encontrados arquivos de licença nos repositórios upstream/tag correspondentes para: whisper.net 1.8.1 (MIT, blob e04c158810e2f9ba197799f417611a8f6a6943bf); .NET runtime v8.0.0 (MIT, blob 984713a49622a96da110443c15477613bc12656b); adblock-rust v0.13.6 (MPL-2.0, blob d0a1fa1482eea82e19510e7920cbe3a03e41f691); llama.cpp b13077 (MIT, blob e7dca554bcb802f98408383a864404e3aa4eacca); faster-whisper v1.2.1 (MIT, blob 2d92330dc294fea86caf785fa626d22917850141); CTranslate2 v4.9.2 (MIT, blob aaa6a320e1facba1a794fdfe084ded21ee350c9b); ONNX Runtime v1.32.0 (MIT, blob 48bc6bb4996ac924359e8e28b9ae88970e5ed3fc); Transformers v4.57.6 (Apache-2.0, blob 68b7d66c97d66c58de883ed0c451af2b3183e6f3); PyTorch v2.15.0 (LICENSE file found, full package/third-party review pending).
- Essa coleta identifica arquivos upstream, mas ainda não autoriza redistribuição dos pacotes binários exatos nem dos pesos. Verificar pacote NuGet/wheel/crate efetivamente consumido, transitive dependencies, notices, exceções e build flags.
- Tentativas de localizar NAudio 2.2.1 e QRCoder 1.6.0 por refs/repositórios candidatos não retornaram arquivo de licença verificável; manter pending, sem inferir.
- WebView2, Whisper.net native runtimes, PyAV, numpy, soxr, Hugging Face model checkpoints, Qwen3 weights e Whisper weights ainda exigem revisão individual. O upstream license de uma biblioteca não cobre automaticamente pesos, runtime nativo ou dependências incluídas.
- Próximo passo: consolidar essas evidências no arquivo L2, continuar coleta de pacotes faltantes e obter metadados NuGet/PyPI/Cargo com hashes e SPDX; manter gate de distribuição fechado.


## L2 — evidência de modelos e pesos atualizada (08/12/2026)
- Qwen3-0.6B-GGUF: revisão exata 8e42d41f70cb6c571f58c3f31bd9287b372d97cc mostra licença Apache-2.0 no model card; arquivo Q4_K_M está presente na revisão. Falta arquivar LICENSE/hash do arquivo realmente baixado.
- Wav2Vec2 PT: model card informa Apache-2.0; workflow fixa revisão 634ac655299b e o card identifica Common Voice 6.1 como fonte de treino/validação. Licença/proveniência do dataset ainda precisa ser revisada.
- Whisper ggml-base: o repositório de modelos sandrohanea/whisper.net é marcado model-specific; licença MIT do binding não se transfere automaticamente aos pesos. A licença específica da revisão v4 e atribuição de origem continuam pendentes.
- Evidências e fontes foram registradas em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md nas duas branches. Nenhum modelo foi baixado ou redistribuído nesta coleta; nenhum status approved foi concedido.


## L2a / U4 — metadados NuGet e requisito F16C registrados (08/12/2026)
- NuGet oficial confirma Microsoft.Web.WebView2 1.0.2903.40 com licença Microsoft de condições semelhantes a BSD-3-Clause; NAudio 2.2.1 MIT; QRCoder 1.6.0 MIT; System.Speech 8.0.0 MIT. NAudio declara subpacotes transitivos (Asio/Core/Midi/Wasapi/WinForms/WinMM); inventário de restore continua pendente.
- Whisper.net NuGet 1.8.1 descreve runtime CPU x86/x64 exigindo AVX, AVX2, FMA e F16C; Whisper.net.Runtime.NoAvx é indicado para CPUs sem AVX. A aplicação inclui ambos os runtimes, mas ainda falta comprovar seleção automática em hardware sem AVX.
- WhisperDiagnostics.cs já detecta F16C por CPUID, mas HardwareCapabilityProfile não expõe F16C ainda. Registrar como lacuna U4; qualquer alteração deve ser pré-registrada e validada nas duas variantes.
- Evidências e URLs foram adicionadas em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md. Licença do pacote e licença de pesos continuam separadas.


## U2b — ambas variantes aprovadas; U4a F16C pré-registrado (08/12/2026)
- Principal #3083 / run 48185155456 / SHA a23555ca4192eaf3d7f0718d2c7706bdc007c4d5: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Principal: app x64 16227453950 (88,145,729 bytes); portable 16226809924 (88,142,586 bytes); installer 16229047693 (62,641,167 bytes).
- Equipe #3082 / run 48184125619 / SHA 5b095d39b1ddb21a508ebf1f77a0b039468b631e: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Artefatos: app x64 16228452151 (88,170,923 bytes); portable 16229345329 (88,168,815 bytes); installer 16226889056 (62,652,624 bytes).
- U2b completo nas duas variantes: diagnóstico passivo de volume/staging; não cria diretório; testes cobrem caminho existente, ausente e NUL.
- Próximo sublote U4a pré-registrado: expor F16C no HardwareCapabilityProfile, usando X86Base.CpuId com guarda X86Base.IsSupported e AVX; comparar fixture com a mesma consulta CPUID. Preservar construtor posicional, scheduler e runtime selection. Arquivos: HardwareCapabilityService.cs e OfflineTests/Program.cs nas duas variantes. Não alterar WhisperDiagnostics nem escolher runtime até testar.
- Depois U4a: validar CPU sem AVX fisicamente/em runner especializado; avaliar se runtime NoAvx é realmente selecionado. U2c GPU continua pendente de provider Windows suportado e não deve ser simulado.


## L2b — uBlock Origin Lite GPL-3.0 confirmado (08/12/2026)
- Tag upstream 2026.1124.1811 em uBlockOrigin/uBOL-home contém LICENSE; blob SHA f288702d2fa16d3cdf0035b15a9fcbc552cd88e7; texto GNU GPL v3.
- Workflow atual baixa LICENSE, mas falha gera warning não bloqueante. L6 deve tornar ausência de LICENSE um erro para release e verificar ZIP/hash/versão. Ainda não foi inspecionado o ZIP final para confirmar inclusão do arquivo.
- Registro completo em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md. Não marcar redistribuição aprovada até revisar obrigações do GPL-3.0 e pacote exato.


## L6 — release uBlock com digest oficial pré-validado (08/12/2026)
- GitHub Release oficial uBlockOrigin/uBOL-home tag 2026.1124.1811 informa asset Edge ZIP ID 788304214, 9,127,340 bytes, SHA-256 9f40380e26662ef755848106862dce7820c3f4541a21abc16778e5832a08b647.
- LICENSE no tag tem blob SHA f288702d2fa16d3cdf0035b15a9fcbc552cd88e7 e texto GPL-3.0.
- L6 proposto: workflow deve verificar size/SHA-256 do ZIP, exigir LICENSE, verificar licença/versão e gerar notice; qualquer ausência/falha deve bloquear artefato de release. Não aplicado ainda para não cancelar os runs U4a em andamento.
- Evidência registrada em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md.


## L2d — origem Common Voice do Wav2Vec2 documentada (08/12/2026)
- Model card Wav2Vec2 PT usa Common Voice 6.1 para treino/validação. Documentação oficial Mozilla declara datasets de idioma CC0-1.0, salvo exceção específica de dataset de domínio; a revisão histórica 6.1 ainda precisa de confirmação arquivada.
- O modelo treinado continua marcado Apache-2.0 pelo publisher. Não confundir licença do dataset com licença do modelo.
- Fontes e ressalvas em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md. Status da origem dataset: provisoriamente CC0, pendente validação da revisão exata.


## L2e — peso Whisper base com hash correlacionado ao mirror MIT (08/12/2026)
- ggml-base.bin fixado no código: 147,951,465 bytes / SHA-256 60ed5bc3dd14eea856493d334349b405782ddcaf0028d4b5df4088345fba2efe.
- O mesmo tamanho/hash é exibido para ggml-base.bin no mirror ggerganov/whisper.cpp, cuja página declara MIT. O mirror sandrohanea/whisper.net informa model-specific e ressalta que a licença do binding não se aplica automaticamente aos pesos.
- Estado: evidência MIT declarada para bytes idênticos; confirmar hash no download v4 real e preservar NOTICE/atribuição antes de aprovação final. Detalhes em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md.


## U4a — F16C Equipe aprovado; Principal em validação (08/12/2026)
- Equipe #3084 / run 48186541828 / SHA b7ad42a8e3add3a97264cabe1d60090fa0ab959c: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe: app x64 16227784958 (88,171,128 bytes); portable 16230530243 (88,169,378 bytes); installer 16230585293 (62,654,773 bytes).
- Alteração aditiva: HardwareCapabilityProfile.F16C via X86Base.CpuId(1,0).Ecx bit 29 com guards X86Base.IsSupported e Avx.IsSupported; fixture valida contra a mesma consulta CPUID. Construtor posicional preservado; nenhum runtime é selecionado/ativado por esse campo ainda.
- Principal #3085 / run 48186689250 / SHA 2911391b595d821eaf2faee4c4065ea52bb1407d: na última consulta cloud-worker-tests SUCCESS e build ainda em execução no passo Build Windows installer. Não declarar U4a duplo concluído até terminal SUCCESS.
- Próxima sequência após #3085: registrar resultado duplo, então aplicar L6 ao workflow para validar SHA-256 e LICENSE do uBlock Edge; depois investigar seleção Whisper NoAvx e orçamento por engine.


## U4a — F16C aprovado nas duas variantes (08/12/2026)
- Equipe #3084 / run 48186541828 / SHA b7ad42a8e3add3a97264cabe1d60090fa0ab959c: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Artefatos: app 16227784958, portable 16230530243, installer 16230585293.
- Principal #3085 / run 48186689250 / SHA 2911391b595d821eaf2faee4c4065ea52bb1407d: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Artefatos: app 16230275789, portable 16230485441, installer 16229912906.
- F16C agora faz parte do HardwareCapabilityProfile via CPUID guardado; fixture aprovado nas duas variantes. Isso só reporta capacidade; não altera runtime selection, scheduler ou score musical.
- L6 liberado para implementação: workflow precisa validar digest oficial do uBlock Edge ZIP (9,127,340 bytes; SHA-256 9f40380e26662ef755848106862dce7820c3f4541a21abc16778e5832a08b647), exigir LICENSE GPL-3.0 no tag 2026.1124.1811 e falhar se arquivo ausente. Gerar notice e preservar origem. Fazer alteração equivalente nas duas branches, validar CI; não alterar main.


## L6 — gate uBlock aplicado; CI dupla em andamento (08/12/2026)
- Equipe workflow commit a343684c9527158b8e9351a0a1f2dec2fabb29da; run #3086 / 48188137695.
- Principal workflow commit 01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6; run #3087 / 48188193448.
- A etapa agora fixa o ZIP Edge por tamanho 9,127,340 e SHA-256 9f40380e26662ef755848106862dce7820c3f4541a21abc16778e5832a08b647; confere versão do manifest; exige LICENSE GPL-3.0; verifica Git blob SHA-1 f288702d2fa16d3cdf0035b15a9fcbc552cd88e7; copia LICENSE e cria THIRD_PARTY_NOTICES.txt. Falhas interrompem o build em vez de warning.
- Não declarar L6 concluído até #3086 e #3087 SUCCESS e inspecionar os artefatos para confirmar presença de LICENSE/THIRD_PARTY_NOTICES.
- Não alterar main. Nenhum score musical foi alterado.


## L3 — auditoria de lockfiles e runtimes de mídia pré-registrada (08/12/2026)
- Achados: Cargo.lock não está versionado em native/adblock; workflow executa cargo build sem --locked e cache key usa apenas Cargo.toml. NuGet usa versões diretas fixas mas não foi encontrado packages.lock.json nem RestoreLockedMode. Python lock enumera versões diretas/transitivas e pip usa --no-deps + pip check, porém não fixa hashes de wheels. FFmpeg é instalado por Chocolatey latest somente no workflow Turbo-Lyrics Windows CPU Compatibility, sem versão/hash/buildconf; esta evidência não prova que FFmpeg seja incluído no publish principal. PyAV 18.1.1 e codecs nativos exigem revisão própria.
- L3a: inventariar grafo NuGet restaurado, Cargo e Python com versões, origem e SHA-256; gerar SBOM por artefato.
- L3b: introduzir Cargo.lock e --locked, packages.lock.json e RestoreLockedMode, Python hashes por plataforma e ffmpeg version pin/hash após decidir versão e redistribuição. Alterar apenas após teste de compatibilidade e revisão de tamanho/licenças.
- L3c: capturar ffmpeg -version e -buildconf, identificar codecs/licenças e confirmar se DLLs/libav* entram no publish ou no ambiente do usuário.
- Arquivo de auditoria planejado: docs/L3_LOCKFILE_AND_MEDIA_RUNTIME_AUDIT.md. Sem mudança funcional nesta etapa.


## U3 — auditoria de orçamento por engine/modelo pré-registrada (08/12/2026)
- Código atual: AutonomousAlignmentOrchestrator.DetermineConcurrency usa limites genéricos fixos: 1 worker se <=2 processadores lógicos, AvailableMemoryBytes <8 GiB ou sem AVX; senão limite 2 workers abaixo de 16 GiB e 4 acima, limitado a metade dos logical processors e RequestedMaximumConcurrency.
- AvailableMemoryBytes é GC.GetGCMemoryInfo().TotalAvailableMemoryBytes (orçamento do runtime gerenciado), não RAM física livre do Windows. O profile agora também expõe MemoryLoadBytes/HighMemoryLoadThresholdBytes, igualmente métricas do GC.
- IsEligible não avalia requisitos de RAM/VRAM/disco/ISA por engine; RunAsync cria staging directory diretamente; EngineExecutorContract limita timeout e saída, não memória. U2b só adicionou snapshot de disco, ainda não integrado ao orquestrador.
- U3a: documentar requisitos declarados por engine/modelo/runtime e hashes; distinguir mínimo documentado, recomendado pelo fornecedor e pico medido em benchmark.
- U3b: coletar RAM física disponível via provider Windows seguro e manter métricas GC separadas; integrar StorageCapabilitySnapshot antes de criar staging, sem criar pasta em diagnóstico e com erro explícito no run.
- U3c: perfis adaptativos por engine com orçamento de memória/armazenamento, concurrency e fallback; valores numéricos só após benchmark de baixa/média/alta capacidade.
- U3d: testes com pressão de memória, disco cheio/indisponível, engines incompatíveis e fallback CPU; nunca bloquear inicialização do app por GPU ausente.
- Arquivo de auditoria planejado: docs/U3_ENGINE_RESOURCE_BUDGET_AUDIT.md. Sem alteração de scheduler nesta etapa.


## U4b — risco de seleção do Whisper sem F16C identificado e pré-registrado (08/12/2026)
- Fonte exata Whisper.net v1.8.1: RuntimeOptions.cs define ordem padrão CPU seguida de CpuNoAvx; NativeLibraryLoader.IsRuntimeSupported exclui CPU runtime se faltar AVX, AVX2 ou FMA, mas não verifica F16C.
- A documentação NuGet v1.8.1 exige AVX, AVX2, FMA e F16C para Whisper.net.Runtime em x86/x64; Runtime.NoAvx é o fallback para CPUs sem AVX.
- O Lyravoxen já detecta F16C em WhisperDiagnostics e o profile U4a agora também expõe F16C, mas o app ainda chama WhisperFactory.FromPath sem ajustar RuntimeOptions.RuntimeLibraryOrder. Isso deixa risco específico de CPU que tenha AVX/AVX2/FMA, mas não F16C.
- U4b planejado: política pura de seleção para x86/x64; se faltar qualquer uma das quatro instruções, forçar RuntimeLibrary.CpuNoAvx antes da primeira WhisperFactory; em CPU com todas, manter Cpu e CpuNoAvx como fallback; ARM/ARM64 mantém ordem padrão. Testar policy com perfis sintéticos e preservar a seleção global antes da primeira factory.
- Não adicionar CUDA/Vulkan/OpenVINO; não alterar trust gate, modelo, player ou sincronismo. A implementação só pode ser enviada depois de #3086/#3087 terminarem, para não cancelar L6.


## U4b — implementação de seleção segura Whisper pré-registrada (08/12/2026)
- L6 foi confirmada SUCCESS nas duas variantes (#3086 Equipe / 48188137695 / SHA a343684c9527158b8e9351a0a1f2dec2fabb29da; #3087 Principal / 48188193448 / SHA 01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6). Ambos jobs cloud-worker-tests e build SUCCESS; três artefatos por variante foram gerados e permanecem não expirados.
- Próxima alteração de código autorizada pelo roteiro existente U4b: criar política pura de seleção Whisper x86/x64 que exige AVX+AVX2+FMA+F16C para runtime Cpu; quando faltar qualquer flag, selecionar somente CpuNoAvx antes da primeira WhisperFactory; quando todas existirem, Cpu seguido de CpuNoAvx; ARM/ARM64 preserva a ordem upstream.
- A configuração global só pode ocorrer antes da primeira factory; se RuntimeOptions.LoadedLibrary já estiver definido, não alterar runtime carregado e registrar estado. Não forçar runtime por ForcedRuntimeLibrary.
- Arquivos planejados: novo WhisperRuntimeSelectionPolicy.cs; WhisperDiagnostics.cs; OfflineTests Program.cs e csproj (adicionar somente link do policy, preservando diferenças entre branches); docs U4b, roadmap, retomada e memória. Sem UI/XAML/player/projeção/cues/scheduler/trust gate.
- Testes sintéticos cobrirão x64 completo, ausência individual de AVX/AVX2/FMA/F16C, ARM64 e estado já carregado. CI Windows não substitui teste físico em CPU antiga. Score musical permanece 92/100.


## 08/12/2026 — Lotes B/H: latência bíblica e ativação do Holyrics pré-registrados
- Pedido do usuário: reduzir o atraso perceptível ao avançar/retroceder versículos com saída Holyrics e impedir que o acionamento do Holyrics faça piscar a barra de tarefas nas telas externas de projeção.
- Base funcional de referência: L6 validado em ambas as variantes — Principal run #3087 / 48188193448 / SHA 01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6; Equipe run #3086 / 48188137695 / SHA a343684c9527158b8e9351a0a1f2dec2fabb29da. Ambos os jobs cloud-worker-tests e build SUCCESS.
- Diagnóstico de código confirmado na Principal: MainWindow.xaml.cs espera 110 ms na seleção e, ao navegar capítulo, recarrega a Bíblia; StepBibleVerseAsync projeta em cada passo. HolyricsClient.ShowBibleVerseAsync adquire QuickPresentationGate, fecha/consulta apresentações rápidas, chama API GetCurrentQuickPresentation/CloseCurrentQuickPresentation, envia WM_CLOSE para janelas rápidas, aguarda 140 ms e então chama ShowVerse com quick_presentation=true. Este ciclo repetido é forte candidato para o lag observado e também pode explicar janela/ativação perceptível. Não está demonstrado que seja a causa única do piscar.
- Lote B1: medir/isolar latência em cada fase HTTP/Win32; remover round-trips e delays desnecessários quando nenhuma janela rápida existe; preservar serialização e fallback seguro. B2: avaliar atualização contínua/reutilização de apresentação apenas após confirmar suporte/documentação/versão do Holyrics; ao sair/limpar, fechar apresentação rápida explicitamente. B3: testes de debounce, navegação rápida, mudança de capítulo e erros/timeouts.
- Lote H1: auditar NativeWindows, ciclo de janelas do Holyrics e qualquer ativação/foreground. Identificar HWND/títulos/classes/processos efetivos em ambiente de teste; evitar chamada SetForegroundWindow ou mecanismo que roube foco. H2: projetar modo sem ativação para janelas auxiliares apenas se compatível com o comportamento do Holyrics; preservar a janela principal e o foco do operador. H3: testes multi-monitor/tela cheia/Taskbar com telas externas.
- Arquivos potenciais (não todos autorizados até revisão do diff): src/Lyravoxen.Desktop/MainWindow.xaml.cs (navegação e atualização de estado), src/Lyravoxen.Desktop/Integration/HolyricsClient.cs (protocolo de projeção), src/Lyravoxen.Desktop/Services/NativeWindows.cs (enumerar/fechar/diagnosticar janelas), MainWindow.Help.cs (ajuda Bíblia, se o fluxo mudar), OfflineTests/Program.cs (testes puros de política) e documentação específica.
- As duas branches possuem o mesmo conteúdo em HolyricsClient.cs, NativeWindows.cs e MainWindow.BibleKeys.cs nesta auditoria; MainWindow.xaml.cs e MainWindow.Help.cs divergem e deverão receber portagem seletiva, sem copiar layouts ou substituir XAMLs.
- Decisão de implementação: não forçar SetForegroundWindow nem alterar estilo HWND cegamente. Documentação Microsoft confirma que Windows pisca a barra quando um processo não pode assumir o foreground; documentação Holyrics confirma suporte nativo a projeção e apresentação de versículos, mas a semântica exata de ShowVerse/quick_presentation ainda requer validação da versão instalada. Fontes: Microsoft SetForegroundWindow https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setforegroundwindow ; Holyrics Features https://holyrics.com.br/tips/features.html .
- Aceite: CI Worker + Windows build nas duas variants; testes focados; comparar arquivos comuns; gerar artefatos de ambas. Teste físico pendente com Holyrics, duas telas, barra de tarefas e troca rápida de versículos.
- Métrica de sincronismo musical permanece 92/100; estes lotes não representam evidência acústica.


## Atualização 08/12/2026 — Lotes B/H registrados; U4b portagem Principal pendente
- A execução Equipe #3089 (run 48190725609, SHA a906b6fff07fec957beb1c02ff9421eef08a9faf) está IN_PROGRESS; não enviar push à branch Equipe até o término para não cancelar a validação.
- O Lote B/H foi pré-registrado no documento temático em ambas as variantes e as notas foram acrescentadas à retomada/memória nas duas branches.
- Diagnóstico de Bíblia: seleção aguarda 110 ms; HolyricsClient faz consulta/fechamento/WM_CLOSE/140 ms em cada projeção de versículo e depois ShowVerse quick_presentation=true. Candidato forte para o lag, não causa única comprovada.
- Código U4b já existe na Equipe, mas ausente na Principal: WhisperRuntimeSelectionPolicy.cs, integração de ordem antes da primeira WhisperFactory em WhisperDiagnostics, link no csproj de testes e quatro grupos de casos sintéticos (x64 completo, cada uma das quatro flags ausente, ARM64, runtime já carregado). A portagem Principal foi pré-autorizada pelo roteiro existente; deve ser feita após confirmar o run da Equipe, preservando diferenças de projeto e sem mexer em layout.
- O build #3087 ainda é última execução funcional enviada pelo usuário na Principal; não validar HEAD documental ou funcional atual pelo run anterior.
- A rotina BringToFrontAsync referenciada pela Bíblia não foi encontrada na árvore C#/XAML da Principal; tratar como chamada órfã/possível resolução parcial pendente, não removê-la até checar build e histórico de referência.
- Próxima ação: esperar/confirmar conclusão #3089; portar U4b para Principal, registrar pré-commit específico, executar testes CI Principal; depois aplicar portagem funcional de Bíblia/Holyrics nas duas branches em série.


## 08/12/2026 — U4b Principal: pré-registro documental
- Lote U4b aprovado pelo roteiro anterior: portagem seletiva da política Whisper NoAvx já implementada na Equipe para Principal. Arquivos-alvo: novo WhisperRuntimeSelectionPolicy.cs, WhisperDiagnostics.cs, OfflineTests Program.cs e csproj.
- Política: x86/x64 requer AVX+AVX2+FMA+F16C para runtime otimizado; se faltar qualquer flag, configurar somente CpuNoAvx antes da primeira factory; arquitetura não x86 mantém ordem padrão; não alterar runtime já carregado.
- Nenhuma alteração de layout/UX/player/cues/trust gate/scheduler. Testes sintéticos obrigatórios. Score musical continua 92/100.
- Execução Equipe #3089 run 48190725609 / SHA a906b6fff07fec957beb1c02ff9421eef08a9faf ainda IN_PROGRESS; não alterar branch Equipe até terminal.


## L6 — validação terminal e artefatos confirmados (08/12/2026)
- Equipe #3086 / run 48188137695 / SHA a343684c9527158b8e9351a0a1f2dec2fabb29da: COMPLETED/SUCCESS; jobs cloud-worker-tests e build SUCCESS. Artefatos não expirados: app 16230052058 (88,171,635 bytes; digest SHA-256 0e364ff4a3a01c02fcf4619efe4c5e25edb8205d3302ebd166bb2e0402ffba50); portable 16230621363 (88,169,760 bytes; digest d6b5b3ff6a65f339ff62523df93d980d9c8b5e9083f4679cc48fa57de54963ee); installer 16231646139 (62,658,063 bytes; digest 8aca6164c98cd8536e9931f93adaef8d0a9576a8c8e9c14a2aa8740bd83a9153).
- Principal #3087 / run 48188193448 / SHA 01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6: COMPLETED/SUCCESS; jobs cloud-worker-tests e build SUCCESS. Artefatos não expirados: app 16229794679 (88,146,412 bytes; digest 03c6f3b3d183190af4137d09ddabc312daa1f8da7580e6f88b81e2c747708235); portable 16231845139 (88,142,979 bytes; digest ab2760a73ab304e60944882674f0179b31706eafea08dfeef3a65cc864414228); installer 16231095681 (62,642,365 bytes; digest 51f60c8863d85bef5269506c342b2736f0c9c4319787baa42ad6867b4d4582cb).
- O workflow verifica ZIP oficial do uBlock Edge por tamanho e SHA-256, versão do manifest, LICENSE GPL-3.0 e blob SHA-1; inclui LICENSE e THIRD_PARTY_NOTICES no diretório de publicação. Os jobs verdes comprovam o fluxo de build, não substituem inspeção interna do conteúdo dos ZIPs de artefato.
- L6 concluído quanto ao gate de build e geração dos artefatos; inspeção interna do conteúdo empacotado continua como verificação de distribuição separada.


## U4b — portagem Principal enviada; validação de CI em andamento (08/12/2026)
- Pré-registro: commits documentais já existentes em Principal (RETOMADA/MEMORIA), além do escopo U4b anterior.
- Commits funcionais em Principal, na ordem: política `95cc97d7f0cd6b3c541f5b4f9fcaefee544c2c3f`; integração Whisper `7668f97c845167b933c74a08c7f30440f479a81a`; csproj offline tests `4687823b34c7ffcc05046108fc5a312b492b6112`; testes `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`.
- A política e integração já existiam na Equipe; a Principal foi portata seletivamente. Os testes adicionados cobrem CPU x64 completa, ausência individual de AVX/AVX2/FMA/F16C, ARM64 e runtime já carregado. Releitura da árvore confirmou que o método de teste e sua invocação aparecem uma vez e que o csproj inclui o novo arquivo.
- Principal build: run #3093 / 48191338745, SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77. No último ponto consultado: job cloud-worker-tests ainda em progresso; offline tests, Help coverage, C# static checks, AI parity, assets, WhisperX evaluator e worker passaram; Playwright em curso. Build Windows ainda não apareceu (aguarda Worker).
- Equipe build: run #3089 / 48190725609, SHA a906b6fff07fec957beb1c02ff9421eef08a9faf. Worker SUCCESS. Build passou por testes offline transacionais, Qwen3 local, restore, Rust/adblock, publish, assets, uBlock/manifest/licenças, timeline e portable. Última consulta: upload x64 e portable SUCCESS; instalador Inno Setup em progresso.
- Não iniciar novos pushes em nenhuma branch até runs terminais, pelo `cancel-in-progress` do workflow.
- Nenhum teste físico CPU antiga foi executado. Score musical segue 92/100.


## U4b — implementação enviada nas duas variantes; CI em validação (08/12/2026)
- Equipe código/testes: commit inicial `ad90606b89f7710cc203544d19a775180655c7f7`; correção do namespace do teste `a906b6fff07fec957beb1c02ff9421eef08a9faf`. Run #3089 / 48190725609 / SHA a906b6... COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe não expirados: app 16231514759 (88,173,150 bytes; SHA-256 3ea8ee268f71dab24cffd72c33b4ed4fc6862ab40e49d0b13a55bdd0ad64d1ea); portable 16230843384 (88,170,828 bytes; SHA-256 c842542901fd966f7fe9187ea97cb1eb08823bff98c715902a0d3ddb403b7252); installer 16231153260 (62,661,785 bytes; SHA-256 984d3fbbdfd07ca13b39da2b57cc6f6dd037d333171e9c06f094ae193451a062).
- Principal foi portada seletivamente em quatro commits: policy `95cc97d7f0cd6b3c541f5b4f9fcaefee544c2c3f`; integração `7668f97c845167b933c74a08c7f30440f479a81a`; csproj `4687823b34c7ffcc05046108fc5a312b492b6112`; testes `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`.
- Principal run #3093 / 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77: cloud-worker-tests SUCCESS; build Windows em andamento. Nenhum artefato Principal ainda.
- Os testes sintéticos cobrem x64 completo, ausência individual AVX/AVX2/FMA/F16C, ARM64 e runtime já carregado. CI não certifica CPU física sem AVX/F16C. Score musical permanece 92/100.
- Não enviar novos commits de código até o run #3093 terminar, devido a cancel-in-progress. Após terminal, registrar artefatos e concluir a validação dupla; depois iniciar próximo lote independente.

## 09/12/2026 00:02 — U4b encerrado; próximo foco B/H
- U4b validado nas duas variantes: Principal run #3093 / 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77 COMPLETED/SUCCESS; Equipe run #3089 / 48190725609 / SHA a906b6fff07fec957beb1c02ff9421eef08a9faf COMPLETED/SUCCESS. Worker + Windows build verdes em ambas.
- Principal artefatos: x64 16230543853 / 88,148,061 bytes / SHA-256 ec1a7da715611a5a75aebd97e122f0cbe779c3be853136ae70145a68d51078af; portable 16230244327 / 88,145,117 bytes / SHA-256 2adc8c33993934b46b9f92b509be3d768d8820a410c1db17e0161a4aad2d3a36; installer 16232655470 / 62,647,468 bytes / SHA-256 49c7d9781eeff345d8d063ace80ca45aa04d95e16ccbe5d51322f5a8e3833e2f.
- Equipe artefatos: x64 16231514759 / 88,173,150 bytes / SHA-256 3ea8ee268f71dab24cffd72c33b4ed4fc6862ab40e49d0b13a55bdd0ad64d1ea; portable 16230843384 / 88,170,828 bytes / SHA-256 c842542901fd966f7fe9187ea97cb1eb08823bff98c715902a0d3ddb403b7252; installer 16231153260 / 62,661,785 bytes / SHA-256 984d3fbbdfd07ca13b39da2b57cc6f6dd037d3331719e06f094ae193451a062.
- U4b altera apenas seleção de runtime Whisper e testes; sem layout/player/cues/trust gate. Score musical continua 92/100. CI sintético não substitui teste físico em CPUs antigas.
- Lote B/H: diagnóstico já gravado em docs/LOTES_B_H_BIBLIA_HOLYRICS_LATENCIA_E_TASKBAR_2026-12-08.md. Causa candidata confirmada de lag: debounce 110 ms, e cada ShowBibleVerseAsync chama limpeza de quick presentation; a limpeza executa chamadas HTTP GetCurrentQuickPresentation/CloseCurrentQuickPresentation, WM_CLOSE, espera fixa 140 ms e nova verificação antes de ShowVerse quick_presentation=true. Provável fonte de latência e cintilação, mas sem comprovação como causa única.
- Tarefa seguinte: Lote B1 instrumentar duração de cada fase; B2 reduzir round-trips/delay quando não há popup ativo; não reusar popup sem confirmar API compatível. Lote H1 identificar origem da ativação/taskbar; evitar SetForegroundWindow forçado; H2 não alterar estilo de janela que pertença ao Holyrics sem prova. Executar changes em Principal/Equipe, preservando XAML e testando os dois layouts.
- Não declarar lag/taskbar corrigidos até teste manual com Holyrics, duas telas externas e navegação rápida de versículos. Não alterar main.

## U4b — CI dupla concluída com sucesso (08/12/2026)
- Equipe #3089 / run 48190725609 / SHA a906b6fff07fec957beb1c02ff9421eef08a9faf: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Commits de código/testes: `ad90606b89f7710cc203544d19a775180655c7f7` e `a906b6fff07fec957beb1c02ff9421eef08a9faf`.
- Artefatos Equipe não expirados: app 16231514759 (88,173,150 bytes; SHA-256 3ea8ee268f71dab24cffd72c33b4ed4fc6862ab40e49d0b13a55bdd0ad64d1ea); portable 16230843384 (88,170,828 bytes; SHA-256 c842542901fd966f7fe9187ea97cb1eb08823bff98c715902a0d3ddb403b7252); installer 16231153260 (62,661,785 bytes; SHA-256 984d3fbbdfd07ca13b39da2b57cc6f6dd037d333171e9c06f094ae193451a062).
- Principal #3093 / run 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Commits funcionais: policy `95cc97d7f0cd6b3c541f5b4f9fcaefee544c2c3f`; integração `7668f97c845167b933c74a08c7f30440f479a81a`; csproj `4687823b34c7ffcc05046108fc5a312b492b6112`; testes `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`.
- Artefatos Principal não expirados: app 16230543853 (88,148,061 bytes; SHA-256 ec1a7da715611a5a75aebd97e122f0cbe779c3be853136ae70145a68d51078af); portable 16230244327 (88,145,117 bytes; SHA-256 2adc8c33993934b46b9f92b509be3d768d8820a410c1db17e0161a4aad2d3a36); installer 16232655470 (62,647,468 bytes; SHA-256 49c7d9781eeff345d8d063ace80ca45aa04d95e16ccbe5d51322f5a8e3833e2f).
- Política implementada: x86/x64 exige AVX+AVX2+FMA+F16C para Cpu; se faltar qualquer flag, RuntimeLibraryOrder contém somente CpuNoAvx; se completo, Cpu seguido de CpuNoAvx; ARM/ARM64 preserva ordem padrão. Configuração antes de WhisperFactory; não usa ForcedRuntimeLibrary e não reconfigura runtime já carregado.
- Testes sintéticos passam para CPU completa, ausência individual de cada flag, ARM64 e runtime já carregado. CI não certifica CPU física sem AVX/F16C. Testar fisicamente em i5/Xeon disponível continua pendente.
- U4b está concluído em código e CI nas duas variantes. Score de sincronismo musical permanece 92/100; nenhuma evidência acústica nova foi gerada.


## U3a — catálogo factual de requisitos por engine/modelo pré-registrado (08/12/2026)
- Após U4b SUCCESS nas duas variantes, iniciar inventário técnico U3a sem alterar scheduler nem limiares. Escopo: separar requisitos documentados pelo fornecedor, configuração atual do Lyravoxen, medições CI disponíveis e dados desconhecidos para Whisper.net/NoAvx, WhisperX/Wav2Vec2 PT, Turbo-Lyrics/Wav2Vec2 PT e Qwen3 Chat/llama.cpp.
- Fontes internas: csproj, WhisperDiagnostics/WhisperRuntimeSelectionPolicy, WhisperXSetupService, scripts de preparação/verificação, TurboLyricsLocalService, lock Python, workflow de compatibilidade, LocalChatRuntimeService e contratos N7. Fontes oficiais só podem preencher requisitos quando vinculadas à versão/tag/hash exatos.
- Arquivos planejados: atualizar docs/U3_ENGINE_RESOURCE_BUDGET_AUDIT.md e docs/AI_AUTONOMOUS_SYNC_BATCH_ROADMAP.md; registrar em RETOMADA_ATUAL.md e MEMORIA_CONTINUA.md.
- Cada engine receberá status explícito: documentado, CI, medido ou desconhecido; não inventar RAM/VRAM mínima, pico de memória ou compatibilidade por família CPU. Não alterar DetermineConcurrency, contratos de execução, trust gate, player, cues ou layouts.
- Critério: catálogo identifica o que já pode ser afirmado e lista lacunas mensuráveis para U3b/U3c/U6. Score musical permanece 92/100.

## B1/H1 — correção de foco não intrusivo pré-registrada (09/12/2026)
- Evidência: após cada ShowBibleVerseAsync, MainWindow.xaml.cs chama BringToFrontAsync. MainWindow.QuickBible.cs agenda duas tentativas (300 ms e 800 ms), manda janelas Holyrics para trás e altera Topmost, chama Activate e Focus no campo Bíblia. A ativação repetida é candidata forte ao flash de taskbar/foco.
- Lote B1/H1 aprovado: remover apenas a chamada pós-projeção e manter método de navegação/foco por teclado intacto. Não ativar janela Lyravoxen automaticamente depois de projetar; o operador pode permanecer na janela que já estava usando. Não alterar XAML, layout, Topmost pin manual ou foco iniciado pelo próprio usuário.
- O helper fica sem chamadas após a alteração; não excluí-lo até uma busca de referências confirmar que não é usado por outro caminho.
- Esta etapa não resolve ainda a janela rápida Holyrics piscando se o próprio ShowVerse a ativa; é correção parcial de disputa de foco. Teste físico com duas telas continua obrigatório.
- Após CI nas duas variantes, Lote B2 tratará a limpeza HTTP/Win32 e Lote H2 mapeará HWND/owner/class/style no computador real. Não usar SetForegroundWindow, não mudar estilos de janelas de terceiros.

## U3a concluído; U3b pré-registrado (08/12/2026)
- U3a registrou requisitos documentados e lacunas de Whisper.NET/NoAvx, WhisperX/Wav2Vec2 PT, Turbo-Lyrics/Wav2Vec2 PT, Qwen3 Chat/llama.cpp e parser mVocalToolkit em docs/U3_ENGINE_RESOURCE_BUDGET_AUDIT.md, espelhado nas duas variantes.
- Não foram inventados limites de RAM/VRAM nem picos de consumo. Qwen3 Chat foi explicitamente separado de ASR/forced alignment; parser mVocalToolkit não foi tratado como engine em execução.
- U3b planejado para adicionar snapshot de RAM física disponível/total por provider Windows suportado, com estado desconhecido seguro fora do Windows/falha de consulta; manter métricas GC separadas. Integrar snapshot U2b ao staging antes de criar diretório e bloquear apenas volume indisponível/sem espaço livre, sem threshold estimado de espaço por engine.
- Arquivos planejados U3b: HardwareCapabilityService.cs, AutonomousAlignmentOrchestrator.cs, OfflineTests/Program.cs e docs de continuidade; preservar construtor posicional, não mudar scheduler para valores por modelo ainda, não tocar UI/layout/player/cues/trust gate.
- Testes: provider Windows no runner, estado unknown em plataforma não suportada/falha simulada, volume ausente/sem espaço e staging que não deve ser criado em falha. Testes de memória não substituem benchmark de engine. Score musical permanece 92/100.

## B1/H1 — alteração de foco enviada; validação CI em andamento (09/12/2026)
- Removida somente a chamada pós-projeção a BringToFrontAsync em MainWindow.xaml.cs. O método permanece no código, mas sem chamadas nesse caminho; não alterar o PinTop manual. XAML/layout intocados.
- Ajuda foi atualizada nas duas variantes para manter a explicação original de limpeza de quick presentations/permissões e acrescentar que Lyravoxen preserva o foco atual sem reativar a janela automaticamente.
- Principal: commit funcional `94b8ad0ec0c0a07e35e178905ce52cdee28122b1`, commit Ajuda atualizado `9cbe418f41f8064ce966ee58a7053ffc40ffca9d`; run #3101 / 48193250216 em andamento, último estado Worker/testes offline em execução.
- Equipe: commit funcional `a3950d4b6562d5ab95f359d3436a8a3b41c15894`, commit Ajuda `501b38dbb7fc182fb1a6faa752930d56f0f31379`; run #3102 / 48193256495 em andamento, Worker em execução.
- Runs #3098/#3099 falharam por causa de lint: Principal Ajuda tinha perdido a frase de prevenção de quick windows/permissões; Equipe U3b tinha atributos MarshalAs/StructLayout não reconhecidos por csharp_lint.py. Ajuda restaurada com conteúdo compatível; lint recebeu commit independente 'recognize standard interop attributes'. Builds finais ainda pendentes.
- Nenhum teste real com Holyrics/multimonitor foi feito. Mudança apenas elimina a reativação repetida do Lyravoxen, não prova que o Holyrics não pisque por abrir sua quick presentation. Lotes B2/H2 continuam pendentes.
## 09/12/2026 — B1/H1 foco não intrusivo validado por CI nas duas variantes
- Correção: removida a chamada a BringToFrontAsync após cada ShowBibleVerseAsync. Isso evita duas tentativas atrasadas de trazer o Lyravoxen à frente (300 ms e 800 ms), alternar Topmost/Activate e forçar foco ao campo Bíblia. Método auxiliar permanece sem chamadas nesse fluxo; XAML e layout não foram alterados.
- Ajuda manteve a explicação de GetCurrentQuickPresentation, CloseCurrentQuickPresentation, fallback de janelas rápidas, permissões do token e proteção contra acúmulo; acrescenta a preservação do foco do operador.
- Principal run #3101 / 48193250216 / SHA 9cbe418f41f8064ce966ee58a7053ffc40ffca9d: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Principal artefatos não expirados: x64 16231909023, 88,148,093 bytes, SHA-256 6a74662625d9ebdc5238ffb1d0a676df556b3c3201a09f9ceaf0430d4583c335; portable 16233915634, 88,145,803 bytes, SHA-256 c4be925098be4f625f35cce1f2b10bf3c28caf5be79fb5e247000f88908edf76; installer 16233290786, 62,649,436 bytes, SHA-256 10cfc448057a0a75664548293579b44cce5229b1a2c22e022352e66e5d457e49.
- Equipe run #3102 / 48193256495 / SHA 501b38dbb7fc182fb1a6faa752930d56f0f31379: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Equipe artefatos não expirados: x64 16231889091, 88,174,894 bytes, SHA-256 73a686edfc75fab0ed1dabc045840138884ad22a6c44ba9249c693f245aab2b8; portable 16231014823, 88,172,029 bytes, SHA-256 5feaedda167390fc9b353758e830a2adf139e9bcd188ba470ca065dda2c4ebf6; installer 16234030381, 62,660,930 bytes, SHA-256 3719377a60dc0407752f4ef42f3cdc5fbeefd0324eba006e6ebd7fb992688353.
- CI validou Help coverage, lint C#, testes offline, Qwen3 offline, AI parity, assets/worker, WhisperX evaluator, Worker Playwright (formulário e remoto móvel), build Windows, verificação uBlock/GPL, timeline e pacote/instalador.
- Limitação: não houve teste físico Holyrics + duas telas. A alteração elimina o re-foco do Lyravoxen, mas não prova que ShowVerse não ative a janela rápida do próprio Holyrics. B2 (latência HTTP/Win32) e H2/H3 (HWND/tela externa) continuam pendentes. Score musical continua 92/100.

## U3b — Equipe aprovado; portagem Principal pré-registrada (09/12/2026)
- Equipe #3102 / run 48193256495 / SHA 501b38dbb7fc182fb1a6faa752930d56f0f31379: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Código U3b: `ad3ad068569a31e34865e0c08f6745a347dbc94d`; fixture NUL corrigido em `d4f7b354faf5af8c936e65a670943469af72144a`; linter allowlist em `35551ac9518a9bc1f9da989e7fbc9db2b3703cc7`.
- Artefatos Equipe não expirados: app 16231889091 (88,174,894 bytes; SHA-256 73a686edfc75fab0ed1dabc045840138884ad22a6c44ba9249c693f245aab2b8); portable 16231014823 (88,172,029 bytes; SHA-256 5feaedda167390fc9b353758e830a2adf139e9bcd188ba470ca065dda2c4ebf6); installer 16234030381 (62,660,930 bytes; SHA-256 3719377a60dc0407752f4ef42f3cdc5fbeefd0324eba006e6ebd7fb992688353).
- Principal #3101 / run 48193250216 / SHA 9cbe418f41f8064ce966ee58a7053ffc40ffca9d: COMPLETED/SUCCESS antes da portagem U3b; jobs cloud-worker-tests e build SUCCESS. Artefatos: app 16231909023 (88,148,093 bytes; SHA-256 6a74662625d9ebdc5238ffb1d0a676df556b3c3201a09f9ceaf0430d4583c335); portable 16233915634 (88,145,803 bytes; SHA-256 c4be925098be4f625f35cce1f2b10bf3c28caf5be79fb5e247000f88908edf76); installer 16233290786 (62,649,436 bytes; SHA-256 10cfc448057a0a75664548293579b44cce5229b1a2c22e022352e66e5d457e49).
- Próxima ação: portar seletivamente HardwareCapabilityService, AutonomousAlignmentOrchestrator, Program.cs e a exceção específica do C# static checker para Principal; preservar testes/arquivos exclusivos da branch. Depois executar CI terminal. Sem alterar layouts ou limiares do scheduler; score musical segue 92/100.

## B2 — atualização do checkpoint antes do patch (09/12/2026)
- B1/H1 já passou CI nas duas variantes (#3101 Principal e #3102 Equipe, ambos SUCCESS). A correção retirou apenas BringToFrontAsync pós-projeção.
- B2: fast path e telemetria foram registrados no documento LOTES_B_H... em ambas as branches. O patch funcional ainda não foi enviado nesta etapa.
- Próximo patch deve manter o fluxo existente quando a apresentação rápida está ativa; somente ignorar CloseCurrentQuickPresentation/140 ms/GET redundante quando a API confirmar data vazia e a contagem nativa for zero. Instrumentação usa Stopwatch e registra apenas duração/status/contagens sem token, referência ou conteúdo.
- Ambos os layouts permanecem preservados. Score musical segue 92/100; esta correção refere-se apenas à latência da Bíblia e não mede sincronismo de letra.
## B2 — fast path e telemetria Holyrics enviados (09/12/2026)
- `HolyricsClient.ShowBibleVerseAsync` agora mede gate wait, consulta API, fechamento, Win32, espera de drenagem, verificação residual, ShowVerse e duração total via Stopwatch. Logs incluem somente tempos, status/caminho e contagens; não incluem token, host/URL, referência bíblica ou texto.
- Novo fast path: quando GetCurrentQuickPresentation responde sucesso com data vazia e CountQuickPresentationWindows()==0, retorna `empty_fast_path` sem CloseCurrentQuickPresentation, WM_CLOSE, espera fixa de 140 ms nem segunda consulta GET.
- Caminho com apresentação ativa conserva fechamento API, fechamento nativo, pausa/checagem, fallback nativo para 401/403 e limite MaxQuickPresentationsToClose. ShowVerse continua `quick_presentation=true`; sem alteração de layout.
- Arquivo idêntico nas duas branches; novo SHA `59419412a23c13fa5380dc9ef7151cc0020bd5b0`.
- CI pendente nos dois branches. Ainda sem teste físico Holyrics; fast path só reduz overhead quando não há quick window antes do envio. Em fluxo de troca contínua pode permanecer uma quick window ativa, então o ganho steady-state ainda precisa ser medido e a estratégia de reuso continua futura.
## REGRA PERMANENTE DE PROTEÇÃO DO QUE JÁ FUNCIONA — PRIORIDADE IA/SINCRONISMO (09/12/2026)

**Prioridade máxima do projeto:** tecnologias de IA ligadas à sincronização musical; integração funcional entre engines; aba Assistente IA / abas de IA e seus fluxos reais de execução, diagnóstico, comparação e validação. A implementação deve avançar pelo maior número de lotes possível por ciclo, sem sacrificar segurança, testes, licenças nem qualidade.

### Regra de não regressão — obrigatória antes de cada lote

1. **Não mexer no que está funcionando.** Nenhum lote pode substituir, remover, desativar, reconfigurar ou alterar comportamento aprovado de uma engine, serviço, aba, tela, integração, fluxo ou recurso existente sem necessidade técnica demonstrada e autorização expressa do usuário.
2. Antes de codificar, registrar no plano/retomada: (a) comportamento funcional atual que deve permanecer; (b) arquivos/serviços/API que serão tocados; (c) componentes explicitamente fora do escopo; (d) compatibilidade e efeitos colaterais previstos; (e) testes de regressão que demonstrarão que o comportamento antigo continua funcionando.
3. Implementações novas devem ser **aditivas e isoladas** sempre que possível: adapter/engine/plugin/pipeline novo, feature flag ou modo shadow, contrato versionado, diagnósticos claros e fallback para a rota estável já existente.
4. **Não substituir a engine principal nem mudar a seleção ativa por conveniência.** Não alterar prioridade, pesos, ordem, provider, modelo, runtime, licença ou configuração de uma engine existente sem evidência comparativa, gate de qualidade aprovado e autorização explícita.
5. Nunca remover fallback estável, modo offline, funcionamento local, armazenamento, histórico, sincronismo manual, operação atual da aba IA ou integração já validada para introduzir uma nova tecnologia. A rota anterior deve continuar disponível até a nova rota provar equivalência ou superioridade em testes relevantes.
6. Testes obrigatórios antes da implementação e após cada lote: baseline da rota atual; contrato/API; testes unitários/offline; integração/worker; paridade Principal e Equipe; regressão de UI/abas; build; logs sem dados sensíveis. Para sincronismo musical, testar identidade exata de áudio/letra, PT-BR, palavras repetidas/seções, monotonicidade temporal, confiança lexical separada da acústica, mediana/P95/drift e holdout independente. Teste sintético não equivale a validação acústica real.
7. Se o diff alterar comportamento funcional existente não necessário ao lote, **parar e reduzir o escopo**; não aceitar o patch até o comportamento ser preservado. Em caso de dúvida, manter o comportamento atual e criar caminho novo em paralelo.
8. Não considerar sugestão do assistente como aprovação. Qualquer troca de engine/tecnologia, remoção de recurso ou mudança de comportamento requer confirmação expressa do usuário.
9. Alterações de Bíblia/Holyrics, taskbar, UI geral ou outros subsistemas ficam subordinadas à prioridade IA/sincronismo. Não podem atrasar, alterar ou quebrar engines, aba Assistente IA, abas de IA ou pipeline de sincronismo. Só tratar correção transversal se houver dependência comprovada e patch mínimo isolado.
10. Preservar os layouts Principal e Equipe; portar mudanças comuns seletivamente, sem copiar ou substituir XAML/posições específicas.

### Checklist de autorização e proteção pré-implementação

- [ ] Baseline atual capturado e comportamento aprovado enumerado.
- [ ] Mudança nova isolada/aditiva; nenhum recurso atual removido ou desativado.
- [ ] Fallback e modo offline preservados.
- [ ] Engines existentes continuam configuradas e disponíveis.
- [ ] Plano de rollback e logs sem segredos preparados.
- [ ] Testes de regressão relacionados escolhidos e executáveis.
- [ ] Paridade Principal/Equipe preservada.
- [ ] Escopo e diferenças registrados na retomada e memória antes do commit funcional.

**Regra de aceite:** se não for possível demonstrar que o comportamento que já funciona foi preservado, o lote não está aprovado para implementação/merge. Preferir não implementar a arriscar regressão.

**Regra de continuidade:** a cada retomada, ler esta regra antes de executar qualquer lote. Não assumir aprovação implícita de mudanças propostas pelo assistente.
## B2 — fast path de Bíblia e telemetria validado por CI nas duas variantes (09/12/2026)
- Principal #3105 / run 48195211341 / SHA 8e9cb045d6c18d00cbccbae11d6f760e68238f9f: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Principal artefatos: x64 16233207163 / 88,151,574 bytes / SHA-256 c32dfd680b6e2c71172d3b31d01a307791696f5c37406a8ebddfd011a7e05b44; portable 16232777639 / 88,150,094 bytes / SHA-256 b1bb499bb0e3edf438442760a28b05172518b50f4ec41c6fc0da1df716166d8e; installer 16234791465 / 62,652,038 bytes / SHA-256 6a446a44ffae0a2ae6fcb13a3b28dd039ade59cb4e7f38184bf0fd812320f3d8.
- Equipe #3106 / run 48195219585 / SHA fba1d7b531af30740608950e1cc69558f2ec4920: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Equipe artefatos: x64 16233463805 / 88,177,619 bytes / SHA-256 9ff67f4f11f74d7965340eb65dbed252eb7cbf12d98e0a78ff43a049a5186461; portable 16234461060 / 88,173,803 bytes / SHA-256 1a824db38dea9c565d5d4d88066a1448b148bfe1ffec0c6e87478ba018ef3444; installer 16232742869 / 62,663,538 bytes / SHA-256 7a8cc633e96906bb9e0ad323659d3e0a56c08a3118118e5997efb723b360d577.
- Implementado no mesmo HolyricsClient nas duas variantes: telemetria Stopwatch por fase sem segredos/conteúdo bíblico e fast path `empty_fast_path` somente quando API válida declara vazio e a contagem nativa é zero. Nesse caso não executa close, WM_CLOSE, espera 140 ms nem segunda consulta. Quando há estado ativo/desconhecido, o fallback de limpeza/segurança permanece.
- Primeiro build #3103/#3104 falhou só pela omissão do `using System.IO`; correção em `8e9cb045...` e `fba1d7b...`; runs #3105/#3106 passaram em CI.
- Limite: sem teste físico Holyrics, não há medida de ganho em troca sequencial enquanto quick presentation permanece ativa. A taskbar ainda não tem aceite multimonitor. B2 CI concluído, validação funcional no PC ainda pendente.
- Prioridade retomada agora: IA/sincronismo musical N7.1–N7.5. A regra de não regressão do usuário é mandatória: não substituir engines/fluxos funcionais; implementar aditivamente em shadow, preservar offline/fallback, sem promover cues nem alterar player/UI.
## U3b — portagem Principal pré-registrada após regra de não regressão (09/12/2026)
- Baseline: U3b Equipe foi validado no run #3102 / 48193256495 / SHA 501b38dbb7fc182fb1a6faa752930d56f0f31379. Principal #3101 validou B1/H1, mas ainda não recebeu U3b. Diferença confirmada em AutonomousAlignmentOrchestrator.cs: Equipe coleta perfil físico e storage snapshot; bloqueia volume não pronto/sem espaço apenas se há engines elegíveis e não cria staging quando nenhuma engine é elegível. Principal ainda cria staging incondicionalmente.
- Autorização para portagem é a sequência já prevista no roadmap U3b, reafirmada com a nova regra de não regressão: alterar somente HardwareCapabilityService.cs, AutonomousAlignmentOrchestrator.cs, OfflineTests/Program.cs e regra do `tests/csharp_lint.py` estritamente necessária para os atributos Windows MarshalAs/StructLayout.
- Não alterar assinatura positional de HardwareCapabilityProfile, critérios de elegibilidade, limites de concorrência, timeout, budget, adapter contract, trust provider, shadow-only, cues, player, UI ou XAML. Não alterar prioridade/seleção de engines. Preservar fallback e todas as rotas atuais.
- Testes que serão portados: RAM física Windows GlobalMemoryStatusEx; desconhecido em plataformas sem provider; separação RAM física/GC; snapshot storage com diretório existente/inexistente e NUL; sem pasta quando zero engines elegíveis; bloquear staging quando consulta de volume falha. O teste sintético não certifica hardware físico.
- Aceite: testes offline e C# lint passam, Worker + build Windows SUCCESS na Principal, comparação de diffs contra Equipe confirma portagem apenas dos blocos faltantes; depois do SUCCESS duplo, N7.1/N7.2 seguem em shadow sem promover resultados.
- Nenhuma alteração de código foi feita nesta portagem ainda. Commit documental antecede o patch.

## 08/12/2026 — Retomada pós-build #3105/#3106 e proteção pré-implementação (continuidade IA)

### Estado mais recente confirmado
- Branch Equipe: `feature/ai-sync-equipe-right`; build #3106, run 48195219585, commit `fba1d7b531af30740608950e1cc69558f2ec4920`: cloud-worker-tests SUCCESS e build SUCCESS.
- Branch Principal/original: `feature/ai-sync-original-left`; build #3105, run 48195211341, commit `8e9cb045d6c18d00cbccbae11d6f760e68238f9f`: cloud-worker-tests SUCCESS e build SUCCESS.
- Os runs #3103 (Equipe, 48194500356) e #3104 (Principal, 48194489484) falharam no step Build por ausência de `using System.IO`; os testes de cloud-worker-tests passaram. Correção pontual foi aplicada nas respectivas branches e validada nos runs #3106/#3105.
- Os dois commits de documentação criados após os commits apresentados pelo usuário avançaram HEADs das branches; consultar HEAD em cada retomada e não assumir que SHA do build é ainda HEAD atual.
- O build Windows mais recente não altera por si só a pontuação de precisão musical. Score de sincronismo continua 92/100 até corpus PT-BR cantado, holdout independente e validação acústica/operacional real. Não inventar percentual nem promover score por CI de infraestrutura.

### Prioridade vinculante do usuário
Prioridade máxima: tecnologia de IA de sincronismo musical, interligação funcional das engines, aba Assistente IA e demais abas de IA, com capacidades online e offline. Avançar o máximo de lotes tecnicamente seguros por ciclo, sem pular gates e sem sacrificar estabilidade.

### REGRA DO USUÁRIO — NÃO ALTERAR O QUE JÁ ESTÁ FUNCIONANDO
Esta regra precisa ser lida e aplicada **antes de qualquer proposta de implementação e antes de cada lote**, e deve permanecer nos arquivos de retomada/memória das duas branches:

1. Não modificar, substituir, remover, desativar ou reconfigurar comportamento funcional já existente sem necessidade técnica demonstrada e autorização expressa do usuário.
2. Antes de codificar cada lote, registrar o baseline funcional que será preservado, arquivos/contratos estritamente necessários, exclusões explícitas, risco de regressão e testes que protegem o comportamento atual.
3. Preferir sempre implementação aditiva e paralela: novos adapters/providers/engines, pipeline separado, feature flag e shadow mode; não substituir a engine principal nem mudar seleção, pesos, ordem, configuração ou provider da rota atual.
4. Manter disponíveis a sincronização atual, fluxo manual, modo offline, armazenamento/histórico, fallback e telas/abas atuais. Não remover fallback ou caminho estável para introduzir tecnologia nova.
5. Se uma mudança puder afetar o comportamento existente, isolá-la atrás de opção independente ou não implementá-la. Na dúvida, preservar o estado atual e criar a funcionalidade em paralelo.
6. Nenhuma sugestão do assistente significa autorização. Alteração destrutiva, troca de engine ativa, mudança de fluxo/UX ou retirada de recurso exige aprovação explícita do usuário.
7. Antes e depois de cada lote: testes da rota antiga, testes de contrato e unidade, integração/offline, compatibilidade online/offline, regressão de abas/UI, CI Windows, paridade Principal/Equipe e revisão do diff. Para sincronismo: gravação exata, letra/hash, PT-BR, palavras repetidas/seções, monotonicidade, confiança lexical separada da acústica, mediana/P95/máximo/drift e holdout independente.
8. Testes fakes/sintéticos validam contratos e infraestrutura, nunca precisão musical real. Sem evidência real suficiente, declarar baixa confiança e preservar resultado anterior; não promover cues automaticamente.
9. Manter separados os layouts: Equipe com ações à direita; Principal/original com ações à esquerda. Portar somente código comum necessário, preservando diferenças legítimas de XAML, navegação e UX.
10. Não tocar em `main`; não fazer merge; não misturar ArteMica, quizzes ou outros projetos. Subsistemas Bíblia/Holyrics, taskbar e UI geral ficam subordinados à prioridade IA e só recebem correção mínima quando houver dependência demonstrada.
11. A compatibilidade de CPU deve ser aditiva e baseada em capabilities verificadas; CPU básica continua suportada, sem presumir AVX/AVX2 obrigatório. GPU é opcional. Não introduzir APIs pagas nem nuvem obrigatória; processamento local/offline permanece caminho válido.
12. Se o diff sair do escopo ou tocar comportamento funcional não relacionado, interromper a alteração, reduzir o lote e registrar o motivo antes de prosseguir.

### Lotes e estado de trabalho a retomar
- N7.1/N7.2: orquestrador `AutonomousAlignmentOrchestrator` e trust gate já existem; builds mais recentes confirmam correções de namespace e manifesto confiável, mas isso não prova adapters reais de canto nem precisão musical.
- N7.3: auditar implementação atual antes de declarar pendente/concluído; completar cache idempotente por hash exato da gravação/áudio/letra/modelo/configuração, staging isolado, escrita atômica e validação de identidade ao ler. Preservar cache/fluxos antigos.
- N7.4: retry determinístico e limitado apenas para falha/timeout/divergência, segmentado por seção/ocorrência e com contexto; proibir média cega e mutação de cues ativas. Relatório shadow-only.
- N7.5: provar concorrência, timeout, cancelamento, retry, cache, proveniência/trust, execução offline e paridade entre variantes; CI verde nas duas branches antes de fechar N7.
- N8: investigar e integrar adapter real de ASR para canto PT-BR (Qwen3-ASR, separado do chat) e separador vocal local/licenciado com código/pesos/versionamento/hash/manifesto verificados. Gerar stem em staging automaticamente, validar WAV PCM, duração, canais, sample rate e SHA-256. Não exigir escolha manual de stem. Engines desconhecidas/licença/hash não verificados não se tornam elegíveis.
- N9: alinhamento acústico/lexical/fonético/temporal/estrutural, repetição de refrões, melisma, pickups, instrumental, drift e reprocessamento automático de janelas problemáticas. Medir em corpus independente PT-BR cantado.
- N10: benchmark versionado, holdout independente e avaliador confiável; calibrar thresholds e permitir abstenção. Sem evidência confiável, não promover.
- N11: integração das rotas online/offline preservando UI e layouts, testes em Ao Vivo, Biblioteca, Holyrics, remoto e hardware baixo/médio/alto (incluindo Xeon/i5 e CPU sem AVX/AVX2); artefatos Principal e Equipe separados.

### Sequência obrigatória por ciclo/lote
1. Ler `AGENTS.md`, `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md`, `docs/AI_AUTONOMOUS_SYNC_BATCH_ROADMAP.md` e regra de proteção acima.
2. Verificar HEAD real das duas branches, Actions ativas e diferenças de código/layout; não trabalhar sobre SHA obsoleto.
3. Documentar baseline, intenção, escopo, não-escopo, riscos e testes antes da alteração funcional.
4. Implementar na Equipe em patch mínimo/aditivo; testar e validar CI.
5. Inspecionar logs e diff completos. Corrigir a causa específica, sem mascarar falhas ou alterar comportamento antigo.
6. Portar seletivamente para Principal; manter layout original intacto; validar CI separadamente.
7. Comparar resultados e serviços compartilhados, registrar SHAs distintos e artefatos.
8. Só iniciar lote dependente após ambos os builds verdes e gates de regressão aprovados.

### Próxima ação
Auditar N7.3–N7.5 no código atual de ambas as branches, mapear os adapters reais já disponíveis e os contratos de cache/retry. Registrar primeiro o plano pré-implementação. Em seguida executar N7.3 em escopo aditivo, sem trocar engine, alterar UI/abas ou promover cues. Depois N7.4 e N7.5 em lotes isolados. Avançar para N8 somente após fechar e validar N7 nas duas variantes.


## 08/12/2026 — N7.3 cache shadow aditivo enviado; CI inicial encontrou e corrigiu referência do harness

- Serviço novo `AlignmentShadowResultCache.cs` criado para guardar somente payloads diagnósticos/shadow. Identidade inclui RecordingId, SHA-256 exato do áudio e letra, idioma, engine/version, model/revision, schema do pipeline e hash da configuração.
- Envelope com schema, data/hora UTC, payload JSON e SHA-256 do payload; leitura confere identidade completa, schema e hash; escrita usa arquivo temporário exclusivo, flush e rename atômico; payload limitado a 4 MB. Cache é dedicado e não toca biblioteca offline, runtime de engine nem timeline ativa.
- Testes adicionados para miss/hit, áudio/letra/modelo/config diferentes, adulteração de payload, identidade inválida, escritores simultâneos e temporário interrompido. A fixture usa raw string literal JSON.
- Primeira CI Equipe #3116 / run 48197127494 / commit 465dba1a7faf8376d488c7af840be573bb7469cb: cloud-worker-tests falhou porque o novo serviço ainda não estava incluído no OfflineTests.csproj; build ficou skipped. Logs confirmaram CS0246 para os novos tipos. Referência de compilação foi adicionada seletivamente.
- Nova CI Equipe #3119 / run 48197300076 / commit e0c72cadebeecd10a5124e52b381cc1d2c2dca24: em andamento na última consulta; cloud-worker-tests ainda executava, sem falha observada até então.
- Principal #3120 / run 48197329705 / commit 4adb25d0700f38e8442387114dd882397ae47fce: em andamento na última consulta; cloud-worker-tests ainda executava, sem falha observada.
- O serviço/teste também foi portado seletivamente à Principal e a referência csproj correspondente foi adicionada, preservando outras referências específicas da branch. Os hashes dos arquivos não foram copiados para substituir diferenças funcionais existentes.
- N7.3 ainda NÃO está concluído: depende de ambos os runs #3119 e #3120 terminarem SUCCESS, seguido de inspeção de logs e diff. Não integrar o cache no fluxo de produção/playback nesta fase.
- N7.4 retries e N7.5 fechamento continuam pendentes; N8 (ASR cantado real e separador vocal) vem depois. Score musical permanece 92/100; o cache valida infraestrutura, não qualidade acústica.
- Regra mantida: não alterar comportamento funcional existente; novo caminho shadow é aditivo; offline/manual/fallback e layout original/equipe permanecem protegidos.


## 08/12/2026 — Correção pontual do duplicado no orquestrador (Principal/original)
- Run #3120 / 48197329705 / commit de CI 4adb25d0700f38e8442387114dd882397ae47fce falhou no OfflineTests ao compilar `AutonomousAlignmentOrchestrator.cs`: CS0128 porque a variante Principal já declara `profile`, `concurrency` e `eligible` antes do bloco de staging, enquanto a Equipe declara após o staging. A portagem do lote N7.3 preservou o corpo diferente mas deixou as declarações repetidas.
- Correção estrita em commit `2f7e656d1bd2e853c7578ac982495b91ce947e55`: removidas somente as declarações duplicadas posteriores ao staging da Principal; as declarações originais pré-staging foram preservadas. Nenhuma alteração na lógica do scheduler, engine, cues, UI ou layout.
- Nova CI da Principal pendente de resultado. N7.3 não pode ser considerado aprovado até a compilação/testes/build em ambas as variantes terminarem SUCCESS.


## 08/12/2026 — Atualização CI N7.3 após correção dos harnesses
- Equipe #3119 / run 48197300076 foi criada no commit e0c72cadebeecd10a5124e52b381cc1d2c2dca24 e permanecia IN_PROGRESS no último polling; nenhuma falha reportada até o ponto consultado. O HEAD avançou depois com registros documentais; verificar se o run foi cancelado por cancel-in-progress e criar nova CI no HEAD final, se necessário.
- Principal #3120 / run 48197329705 / commit 4adb25d0700f38e8442387114dd882397ae47fce falhou no harness por declarações repetidas no orquestrador. A correção cirúrgica foi commitada como 2f7e656d1bd2e853c7578ac982495b91ce947e55; o registro documental posterior gerou HEAD 9055640fa95cee2d166025a585ed34997310161f. A CI do SHA corrigido ainda não foi encontrada na consulta final.
- Observação operacional: docs commits posteriores alteraram o HEAD durante Actions cancel-in-progress, então os resultados dos runs intermediários não validam os HEADs finais. É obrigatório disparar/confirmar builds para os SHA finais Equipe e Principal antes de fechar N7.3.
- Não confundir falhas do harness (reference link e duplicação local de scheduler) com falha de precisão musical. Ambas devem ser corrigidas sem alterar engines/fluxos de produção.


## 08/12/2026 — Rodada intensiva N7.3/N7.4 e preparação N8 (continuidade)

### Lotes de código enviados nas duas variantes
- N7.3: `AlignmentShadowResultCache.cs` — cache dedicado apenas a resultados shadow; identidade exata de gravação/áudio/letra/idioma/engine/modelo/configuração; envelope versionado, SHA-256 do payload, validação fail-closed, escrita temporária/flush/rename atômico, limites de tamanho. Não acessa nem altera cache da biblioteca, timeline ativa ou runtime instalado.
- N7.3 testes: miss/hit, isolamento por hashes/versões, payload adulterado, identidade inválida, concorrência e arquivo temporário interrompido. Serviço ligado explicitamente ao OfflineTests.csproj nas duas variantes.
- N7.4: `ShadowAlignmentRetryPolicy.cs` + `ShadowAlignmentRetryCoordinator.cs` — no máximo duas tentativas adicionais pela política (orquestrador atualmente configura uma tentativa adicional), retry apenas de falhas transitórias/timeout; cancelamento, incompatibilidade, divergência de identidade e falhas permanentes não repetem; backoff determinístico, budget global e staging por tentativa.
- N7.4 foi conectado ao `AutonomousAlignmentOrchestrator` exclusivamente no caminho shadow. Cada tentativa usa subdiretório próprio; os resultados não são aplicados a cues/projeção. Testes cobrem falha IO transitória seguida de sucesso, limites, cancelamento, budget global e preservação do shadow-only.
- N7.5: a suíte existente também protege o baseline: `LyricEngineShadowRouter` mantém cópia isolada da timeline original como EffectiveCues, exige NeedsReview e não expõe operação de promoção; testes de identidade de áudio/letra e engines incompatíveis continuam ativos. O gate completo N7.5 ainda depende dos dois builds finais e de auditoria final dos logs/diff.

### Compilações mais recentes desta rodada
- Equipe #3135 / run 48198399832 / SHA `45150bf6b3567cee5de3bbe1664479ab40b6c37a`: no último polling, Offline media tests SUCCESS, Help coverage SUCCESS, C# static checks SUCCESS, AI technology parity SUCCESS, source assets/worker payload SUCCESS, WhisperX evaluator diagnostics SUCCESS e Cloudflare Worker SUCCESS; Playwright Chromium ainda em execução. Sem falhas observadas até então.
- Principal #3136 / run 48198421869 / SHA `d1175544ef68b67daee92c08beb668e0da4e85c8`: no último polling, Offline media tests SUCCESS, Help coverage SUCCESS, C# static checks SUCCESS, AI technology parity SUCCESS, source assets/worker payload SUCCESS, WhisperX evaluator diagnostics SUCCESS, Cloudflare Worker SUCCESS e public request form SUCCESS; mobile remote Playwright ainda em execução. Sem falhas observadas até então.
- Esses runs incluem a integração do retry no orquestrador e o teste de retry transitório por adapter. Não declarar build Windows SUCCESS até os jobs finalizarem e o job build rodar.
- Runs intermediários #3122–#3134 foram cancelados por commits posteriores ou falharam antes das correções; não contam como validação dos HEADs finais.

### N8 — auditoria e gate tecnológico
- Novo documento `docs/N8_QWEN3_ASR_AND_VOCAL_SEPARATION_IMPLEMENTATION_GATE.md` criado nas duas branches.
- Qwen3-ASR 0.6B é o candidato lexical prioritário: upstream declara Portuguese, Singing Voice e Songs with BGM; package qwen-asr declara Apache-2.0. Antes de runtime: pin de package/model revision, hash real de cada artefato, licença de pesos/dependências, instalação isolada e smoke de inferência offline CPU.
- Qwen3-ForcedAligner aceita português, mas upstream classifica tarefa como speech; não declarar alinhador de canto validado.
- Demucs: código MIT e CLI para vocals, porém repo arquivado e licença dos pesos não resolvida; pesos bloqueados de distribuição/auto-download até aprovação. Avaliar alternativas por licença de pesos individual.
- N8 ainda não tem engine real integrada. Próximo código só após pin imutável, hashes, runtime isolado, Windows CPU smoke e escolha de separador licenciado. Não criar fake ASR nem habilitar provider incompleto.

### Regra de preservação
- Nada altera main, faz merge, troca engine ativa, apaga cache antigo, modifica manual sync, offline library, projeção, cues ou XAML/layout.
- Equipe à direita e Principal à esquerda seguem independentes. Correções específicas da Principal foram limitadas à restauração da ordem das declarações scheduler/profile antes do gate de staging; nenhuma mudança de lógica de engine.
- Score oficial continua 92/100. CI de infraestrutura, retry fake e cache shadow não concedem pontos de precisão acústica. Corpus PT-BR cantado autorizado, duas anotações independentes/adjudicação e aceite físico Windows/Holyrics seguem pendentes.

### Próxima sequência
1. Esperar #3135 e #3136 terminarem; inspecionar falhas/logs, depois confirmar build Windows de ambas.
2. Fechar N7.5 com diff review e matriz regressiva; não integrar cache/retry em produção ainda.
3. Iniciar N8.1/N8.2: pin Qwen3-ASR-0.6B e pacote, manifesto verificável, runtime Python isolado, CPU smoke Windows, teste de inferência real autorizada e execução offline.
4. Em paralelo auditar modelos de separação vocal; Demucs weights ficam bloqueados até resolução da licença.
5. N9/N10: alinhamento acústico/fonético e benchmark independente; N11: conectar apenas após validação e sem substituir o fluxo atual.


## 08/12/2026 — N8.1/N8.2 worker local e N9 recovery-window planner
- N8.1/N8.2 scaffold em `tools/qwen3-asr/`: worker CPU/offline, contrato JSON, schema, bootstrap pin `qwen-asr==0.0.6` e testes negativos de manifesto. Exige revisão imutável, hash confiável do manifesto e SHA-256 de todos os arquivos; recusa symlinks/traversal.
- N8 ainda não é runtime de produto: faltam lock transitivo com hashes de wheels, manifesto completo com hashes verificados de todos os arquivos na revisão pinada, integração C# trusted manifest, timeout/cancelamento e smoke de inferência real Windows com fixture autorizada. Não registrar engine como instalada nem habilitar UI.
- N9: `AlignmentRecoveryWindowPlanner` cria propostas determinísticas e limitadas de janelas locais a partir de omissões/extras/drift; preserva contexto, limites de duração/tentativas, identidade candidate/engine e estado shadow-only. Não executa retries nem altera cues.
- Testes offline adicionados para limites, identidade, shadow e entrada inválida. CI das duas variantes será a validação inicial.
- Score musical permanece 92/100 até benchmark cantado PT-BR independente e medição acústica real.

## Checkpoint N8/N9
- N7 corretivo: Equipe #3137 / 48199437793 e Principal #3138 / 48199455428; cloud-worker-tests e build SUCCESS em ambos.
- N8 worker scaffold e N9 planner enviados em código, sem integração à UI/engine ativa. Próxima validação: CI das duas branches; depois N8.3 adapter C# com processo cancelável e N9 executor de retry por janela.
- Não alterar main, Android/APK, layouts, engine ativa ou score 92/100.


## 09/12/2026 — Pré-registro N8.4/N8.5/N9.2/N9.3/N10 e N8.6/N8.7

Pedido do usuário: avançar nos cinco lotes N8.4, N8.5, N9.2, N9.3 e N10; depois seguir para N8.6 e N8.7. Escopo comum nas duas variantes, sem tocar main, Android, layouts, player, projeção ou engines estáveis.

Baseline preservado: N8.3 Qwen3AsrWorkerClient e N9.1 AlignmentRecoveryWindowExecutor permanecem shadow-only; cues/timeline/projeção não são alterados. N8.3 ainda não foi smoke-tested com Qwen3-ASR cantado real. A inferência Qwen3 Chat offline do workflow não é evidência de ASR. Score musical permanece 92/100.

Falha de CI a corrigir antes de lotes: Equipe run 48202359783 (#3147), job build 147958573558; Principal run 48202369777 (#3148), job build 147958515660. Ambos cloud-worker-tests SUCCESS; build Windows FAILED no step Build por CS0103/CS0246 em Qwen3AsrWorkerClient.cs: ausência de System.IO (Path, Directory, File, FileStream e exceções). Correção mínima planejada: adicionar using System.IO; nas duas branches e preservar o restante do arquivo.

Arquivos planejados e gates:
- N8.4: manifesto/lock offline confiável, hashes verificáveis e licenças por artefato. Não inventar hash nem tratar requirements-bootstrap como lock completo; se a origem de hash não estiver disponível, documentar bloqueio e manter worker inelegível.
- N8.5: smoke Windows CPU com áudio cantado PT-BR autorizado, execução offline, tempo/RAM/CPU, timeout/cancelamento e identidade SHA. Sem áudio autorizado disponível, criar harness e checklist, mas não declarar smoke real.
- N9.2: ligar executor de recuperação ao orquestrador apenas em shadow, com limites e identidade; nenhuma promoção de WordCue.
- N9.3: harness versionado para CER/WER, omissões/extras, cobertura, drift P50/P95/máximo, CPU/RAM e holdout; fakes/sintéticos não contam como benchmark real.
- N10: contratos de calibração/holdout, proveniência do avaliador, abstention e gates de promoção; sem dados independentes, promoção permanece bloqueada.
- N8.6/N8.7: auditar separadores e pesos por licença exata, hash e redistribuição; Demucs permanece bloqueado enquanto licença dos pesos não for resolvida. Só após aprovação técnica/legal implementar staging de stem e validação WAV PCM.

Próxima ação: corrigir System.IO e validar CI nas duas variantes antes de empilhar implementação. Não fazer push enquanto Actions da mesma branch estiverem ativas, pois cancel-in-progress cancela runs anteriores.


## CHECKPOINT DE RETOMADA — 09/12/2026 — N8.3/N9.1 validados nas duas variantes

### Última compilação Windows concluída
- **Equipe / layout com navegação à direita**
  - Branch: `feature/ai-sync-equipe-right`
  - Run #3153: `48203378137`
  - SHA compilado: `a60b3ad35829fb00dff67bb77e1258b59305d6e2`
  - Resultado geral: SUCCESS
  - Jobs: cloud-worker-tests `147961073254` SUCCESS; build Windows `147962026092` SUCCESS.
  - Artefatos listados pela API: portable ZIP ID `16236978455` (88,197,920 bytes); Windows x64 ID `16236698807` (88,198,854 bytes); installer ID `16236518670` (62,676,604 bytes). Todos não expirados na consulta.
  - Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48203378137
- **Principal/Original / layout com navegação à esquerda**
  - Branch: `feature/ai-sync-original-left`
  - Run #3154: `48203385567`
  - SHA compilado: `c46986eedadb0ed5e24a7be7d89bd4075fba7be3`
  - Resultado geral: SUCCESS
  - Jobs: cloud-worker-tests `147961097717` SUCCESS; build Windows `147962050142` SUCCESS.
  - **ATENÇÃO — entrega parcial a reconciliar:** a API de artifacts listou somente dois itens e ambos estão incorretamente nomeados como Equipe: Windows x64 ID `16236967992` (88,173,815 bytes) e portable ID `16236179041` (88,171,392 bytes). Não foi listado installer para esta run, embora os steps do job indiquem “Upload Windows installer” SUCCESS. Não afirmar quatro artefatos finais nem que os artefatos desta run representam Principal até auditar workflow/artifact upload e corrigir a identificação/ausência.
  - Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48203385567
- Runs anteriores #3151 (Equipe, `48202359783`) e #3152 (Principal, `48202369777`) falharam no Build por falta de `using System.IO;` em `Qwen3AsrWorkerClient.cs`. Correção mínima aplicada nas duas variantes. Não usar as runs antigas como estado final.
- A compilação #3153/#3154 confirmou: testes offline Windows SUCCESS, inferência offline **Qwen3 Chat** SUCCESS, restore/build .NET SUCCESS, engine nativa adblock SUCCESS, verificação de assets/AI worker SUCCESS, cue timeline SUCCESS, portable packaging SUCCESS e steps de installer SUCCESS. **A inferência Qwen3 Chat NÃO é inferência Qwen3-ASR** e não prova reconhecimento de canto.
- Commits corretivos: Equipe `a60b3ad35829fb00dff67bb77e1258b59305d6e2`; Principal `c46986eedadb0ed5e24a7be7d89bd4075fba7be3`.
- Os commits documentais de pré-registro foram enviados antes da correção: Equipe RETOMADA `9b9dd234`, MEMORIA `bb74831a`, roadmap `434dddeb`; Principal RETOMADA `c74cb1b7`, MEMORIA `a7a57b6b`, roadmap `735f6906`.

### Baseline técnico preservado
- N8.1/N8.2: worker Qwen3-ASR scaffold offline, modelo `Qwen/Qwen3-ASR-0.6B`, revision `deba00eb976b8daf9805ffd5d0fdcd7cafbb21b2`, package `qwen-asr==0.0.6`, manifesto/schema, verificação fail-closed de hashes e paths. O bootstrap pin NÃO é lock transitivo completo.
- N8.3: `Qwen3AsrWorkerClient.cs` implementado, invoca `EngineExecutorContract` sem shell, modo offline, valida manifesto confiável, SHA do áudio, identidade da saída, revisão/model/package/idioma e timeout/cancelamento; retorna resultado isolado shadow-only.
- N9.1: `AlignmentRecoveryWindowExecutor.cs` executa janelas de recuperação de forma sequencial/bounded com retry coordinator, budget, timeout/cancelamento e relatório shadow-only.
- N9 planner: `AlignmentRecoveryWindowPlanner.cs` propõe janelas a partir de diagnósticos de drift, omissões/extras e segmentos sem matches.
- Nenhum dos lotes N8.3/N9.1 promoveu WordCue, modificou timeline, player, projeção, manual sync, fallback, UI ou layouts. Manter esse isolamento.
- O worker Qwen3-ASR ainda **não** foi smoke-tested com áudio cantado PT-BR real em Windows. Não declarar Qwen3-ASR operacional em produção.
- Score musical oficial: **92/100**, inalterado. Não elevar por CI, scaffolds, fakes, Qwen3 Chat ou testes sintéticos.

### Sequência aprovada pelo usuário — executar sem reiniciar e sem pausas artificiais
O usuário autorizou: implementar primeiro os cinco lotes N8.4, N8.5, N9.2, N9.3 e N10; depois seguir para N8.6 e N8.7. Trabalhar nas duas branches oficiais, portagem seletiva e CI sequencial. “Máximo de lotes” não significa empilhar pushes enquanto Actions estão ativas: workflow tem cancel-in-progress e commits concorrentes cancelam validação.

1. **N8.4 — integridade e distribuição confiável do Qwen3-ASR**
   - Produzir lock transitivo completo com versões e hashes das wheels/artefatos, origem, licença e compatibilidade Windows/CPU.
   - Gerar/validar manifesto de modelo na revisão pinada com SHA-256 real de cada arquivo e origem verificável. Não inventar hashes; não aceitar hash autodeclarado sem origem confiável.
   - Resolver confiança do manifesto (digest fixado por release/registro confiável), schema, path traversal/symlink, notice/licenças e instalação offline verificável.
   - Se algum hash upstream não puder ser verificado, manter runtime inelegível e registrar exatamente a lacuna; não transformar `requirements-bootstrap.txt` em lock final.
2. **N8.5 — smoke real Qwen3-ASR Windows CPU**
   - Executar o worker real em Windows 10/11, CPU float32, batch 1, rede desabilitada, ambiente isolado, áudio autorizado cantado PT-BR.
   - Verificar modelo carregado, JSON, identidade/SHA do áudio, idioma, texto, tempo, pico de RAM/CPU, timeout, cancelamento e encerramento de descendentes.
   - Se ainda não existir fixture cantada autorizada, preparar harness e roteiro, mas marcar smoke real como BLOQUEADO por mídia; não usar inferência Qwen3 Chat nem fala sintética como substituto.
3. **N9.2 — integrar recuperação por janelas ao orquestrador**
   - Conectar planner + executor ao fluxo shadow/orquestrador com identidade exata de gravação/letra/candidate/engine, budget global, limites de janela/retry e cancelamento.
   - Saída somente diagnóstica; não escrever/promover WordCue, não alterar timeline/projeção e não mudar engine ativa.
4. **N9.3 — harness de benchmark**
   - Versionar dataset manifest e harness para CER/WER, omissões, extras, substituições, cobertura, taxa de abstenção, erro temporal por palavra/linha, drift por seção/ocorrência (mediana/P50, P95, máximo), CPU/RAM/tempo e estabilidade.
   - Separar lexical vs acústico; identidade exata de gravação/letra; refrões/repetições, melisma, backing vocals, BGM, pickups e trechos instrumentais.
   - Relatórios com proveniência e configuração reproduzível; sintético/fake apenas valida o harness, nunca recebe crédito acústico.
5. **N10 — calibração, holdout e gate de promoção**
   - Calibração em conjunto separado e holdout independente sem vazamento; registrar thresholds antes da avaliação.
   - Confiança lexical separada de confiança acústica calibrada; medir precisão/recall, cobertura, falsos alinhamentos, taxa de abstenção e drift.
   - Exigir avaliador/proveniência confiável, identidade de mídia/letra, duas anotações humanas independentes por faixa e adjudicação.
   - Até todos os gates passarem, NeedsReview/abstention obrigatório e promoção automática bloqueada; preservar último resultado bom.
6. **N8.6 — seleção legal/técnica do separador vocal**
   - Auditar código, pesos, datasets, runtime, licença exata, redistribuição, hashes, origem e compatibilidade de cada candidato.
   - Demucs permanece BLOQUEADO enquanto a licença dos pesos exatos não estiver resolvida. Não baixar/distribuir pesos não aprovados.
   - Comparar alternativas apenas com artefatos legalmente verificáveis e benchmark autorizado.
7. **N8.7 — geração e validação automática de stem**
   - Só após N8.6 aprovado, implementar separador em runtime isolado, offline após download consentido, staging privado, hash/proveniência e cancelamento.
   - Validar WAV PCM, duração, canais, sample rate, clipping/silêncio, alinhamento temporal e SHA; preservar áudio original.
   - Conectar stem ao pipeline em shadow; não exigir seleção manual, mas também não promover resultado até validação acústica e licença.

### Critérios transversais e bloqueios
- Portar toda alteração funcional para Equipe e Principal seletivamente; não trocar/copiar XAML nem alterar geometria. Não tocar `main`, Android/APK, player, projeção, biblioteca, sincronismo manual, fallback, engines ativas ou layouts.
- Sem APIs pagas ou nuvem obrigatória. Online apenas para download/atualização com consentimento; inferência local offline.
- Não assumir AVX2/GPU; CPU baseline e compatibilidade devem ser medidas, não presumidas.
- Para teste real ainda hoje: depende de áudio cantado PT-BR autorizado disponível e de tempo de execução do modelo; não prometer conclusão antes de executar.
- Antes de novo lote: verificar HEAD/branch, Actions quiescentes, ler AGENTS, RETOMADA, MEMORIA, roadmap, gate N8 e este comando; pré-registrar arquivos/aceite. Fazer commits sequenciais para evitar cancel-in-progress.
- A pendência de artefatos da Principal na run #3154 deve ser investigada/corrigida como gate de entrega sem mexer no layout; confirmar quatro artefatos finais (Principal portable/installer e Equipe portable/installer) e nomes/identidades corretos.
- Atualizar cronologia e retomada após cada marco, registrando SHA, run, jobs, artifacts e testes reais.
- Não afirmar percentual de progresso ou 100% sem métricas verificáveis. Score 92/100 permanece fixo até evidência acústica independente e aceite físico.

### Instrução para a próxima conversa
O usuário vai enviar apenas a última compilação/execução do GitHub Actions após aguardar #3153/#3154 (já concluídas com SUCCESS). **Não pedir que repita histórico nem que copie comando.** Identificar automaticamente o run/branch/SHA a partir da mensagem, consultar o HEAD mais recente das duas branches e estes arquivos do GitHub, confirmar se houve commits posteriores e continuar do primeiro lote pendente, sem reiniciar N8.3/N9.1. Primeiro resolver a discrepância de artefatos da Principal; depois executar N8.4, N8.5, N9.2, N9.3, N10, N8.6 e N8.7 na sequência aprovada, em máximo de lotes possível, mantendo commits/CI sequenciais e gates reais.


## OBJETIVO ATIVO — lote em curso (09/12/2026)
Branch: `feature/ai-sync-original-left`.
Próxima ação: correção de nomes/entrega de artefatos; depois N8.4, N8.5 (harness; teste real condicionado a áudio autorizado), N9.2, N9.3 e N10; manter N8.6/N8.7 bloqueados onde licença/dados reais faltarem. O baseline N8.3/N9.1 permanece concluído e shadow-only. Score musical 92/100.
Preservar layout específico da branch; não tocar `main`, player, projeção, cues ativas, sincronismo manual, fallback, biblioteca, Android ou arteMica.


## Retomada atual — 08/12/2026
Runs #3160 Equipe e #3161 Principal terminaram COMPLETED/SUCCESS e seus três artefatos foram confirmados. Próximo: N8.4 lock verificado, N9.3a testes WER/CER de erros lexicais não-zero, N8.5 harness ASR cantado PT-BR condicionado a áudio autorizado e N10 holdout/provider. Score 92/100. Não reiniciar N8.3/N9.1; preservar main/layout/player/projeção/cues ativas/sync manual/fallback.


# CHECKPOINT DE RETOMADA — 09/12/2026 — BUILDS #3160/#3161 FECHADAS

## Compilação final comprovada
- Equipe #3160 / run 48208429054 / SHA compilado defa721235c65c1ae3a64e4e9f64f4509e1e2bf5: cloud-worker-tests SUCCESS; build SUCCESS.
- Principal #3161 / run 48208451736 / SHA compilado 84f707730d5a0f7fe551da9efcc48f3d17e87c47: cloud-worker-tests SUCCESS; build SUCCESS.
- Artefatos confirmados via API, 3/3 por variante:
  - Equipe Windows x64 ID 16239368366, 88,207,695 bytes, SHA256 ea2248281e1dd902b4d6b0c75f568b14475c23c95f6f029ce9420a2965213776.
  - Equipe portable ID 16238553456, 88,204,430 bytes, SHA256 d4c7bba339f28f1c5198df1dd7556cda67f07702240d5a1ee9ab2b5d95ac16b7.
  - Equipe installer ID 16239772237, 62,686,075 bytes, SHA256 c62b907e4e7b7a6e9aaf1f04fc5aef81a5020219bfaa5cdd5cbafc9f535c74d4.
  - Principal Windows x64 ID 16240836454, 88,183,545 bytes, SHA256 18da7d6ee2b7fe96aff0abd853a2e7266d179e5ba4889e0bb2fb3aa0bb05c1dc.
  - Principal portable ID 16240425663, 88,182,740 bytes, SHA256 27dbcb67854f735f245f7438306ba3ef80000e4730dbfa85c927039a30554346.
  - Principal installer ID 16239463380, 62,669,515 bytes, SHA256 c5c0c566083cf6d82aeaaab9cebb45f9b177a3b2592adf0a37f98d602351e598.

## Lotes implementados — não repetir
- N8.3: cliente/worker Qwen3-ASR e guardas base existentes; ainda não equivale a smoke real de canto.
- N9.1: planner/executor de recuperação por janelas existente.
- N9.2: AlignmentRecoveryShadowCoordinator em shadow-only, valida SHA de áudio/letra e identidade recording/candidate/engine/model/language/duração; não escreve WordCue nem timeline ativa.
- N9.3 base: benchmark WER/CER, substituições e P95/máximo temporal; ainda faltam casos não-zero de substituição/omissão/inserção e distinção null/zero.
- Packaging: variante dinâmica Principal/Equipe, nome de installer Principal, upload portable corrigido e verificador final que exige três artefatos.
- CI também passou por OfflineTests, lint C#, IA parity, asset integrity, WhisperX, Qwen manifest, Cloudflare Worker, formulário, controle remoto mobile, Windows build/publish, bundle nativo, extensão Edge e cue timeline.

## Lotes restantes — ordem e dependências
1. N8.4 — lock Python transitive completo, hashes de wheels/modelos, origem/licença e trust manifest verificável. Fail-closed; não inventar hashes.
2. N9.3a — testes WER/CER de substituição, omissão, inserção e drift não-zero; distinguir null de zero; ampliar provenance/corpus sem alegar precisão real.
3. N8.5 — harness Qwen3-ASR Windows CPU offline: SHA, timeout, cancelamento, duração, CPU/RSS e JSON validado. Smoke real exige áudio cantado PT-BR autorizado; Qwen3 Chat não conta.
4. N10 — holdout independente pré-registrado, provider confiável, proveniência, adjudicação e abstenção. Sem promoção automática sem evidência real.
5. N8.6 — auditoria de licença/pesos/runtime do separador vocal. Demucs permanece bloqueado até licença exata e aprovação.
6. N8.7 — geração/validação de stem apenas após N8.6; WAV PCM, duração, canais, sample rate, clipping/silêncio, alinhamento, SHA e staging privado.
7. Testes físicos: Intel i5/Xeon, canto PT-BR real autorizado, sync, Holyrics/projeção, controle remoto, biblioteca e offline/online.
8. Release final após gates reais e aceite. Score acústico segue 92/100; CI sintética não aumenta score.

## Comandos/protocolo de retomada
- Na próxima conversa o usuário enviará apenas a última compilação. Extrair run ID, número, branch e SHA automaticamente; não pedir histórico nem repetir lotes concluídos.
- Consultar HEAD das duas branches; ler RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, roadmap, os dois comandos de retomada, N8_QWEN3_ASR_AND_VOCAL_SEPARATION_IMPLEMENTATION_GATE.md e AGENTS.md se presente.
- Confirmar Actions ativas antes de push. cancel-in-progress pode cancelar run da mesma branch; commits sequenciais por branch e aguardar terminal.
- Implementar primeiro em uma variante, portar seletivamente para a outra preservando layout Principal/esquerda e Equipe/direita.
- Validar testes .NET offline, lint, IA parity, assets, WhisperX, Qwen manifest, Cloudflare/Playwright, Windows build e inventário 3/3 de artefatos por variante.
- Atualizar cronologia, retomada, memória, roadmap e comandos após cada marco.
- Não tocar main, merge, XAML/layout, player, projeção, timeline/cues ativas, sync manual, fallback, biblioteca ou Android. Não misturar ArteMica/quizzes.
- Não declarar 100% ou aumentar score sem benchmark acústico independente e aceite físico. Sem API paga/nuvem obrigatória; medir compatibilidade CPU, não presumir AVX2/GPU.

## Próxima ação
A compilação e a publicação das duas variantes estão fechadas. Começar o próximo ciclo com N8.4 e N9.3a em lotes independentes; preparar N8.5 harness quando possível. N10 depende de holdout/provider; N8.6/N8.7 bloqueados por licença. Testes físicos continuam pendentes.


## 08/12/2026 — F1–F8: autorização de rodada e pré-registro
- Pedido do usuário: executar o máximo possível dos oito lotes operacionais F1–F8, sem reiniciar o projeto.
- Confirmados #3160 Equipe (defa721) e #3161 Principal (84f7077), dois jobs SUCCESS em cada e seis artefatos presentes.
- Novo rastreador `docs/F1_F8_FINAL_VALIDATION_TRACKER.md` nas duas branches registra mapeamento para N8/N9/N10, status, bloqueios, critérios e não regressão.
- F1 validado somente em CI; F2 e F7 exigem hardware/áudio real. N8.4 e N9.3a são as próximas frentes de código, ainda não executadas nesta rodada.
- Não alterar main, XAML, player, projeção, cues, fallback, biblioteca, controle remoto ou Android. Score 92/100 inalterado.
- Próxima ação: auditar contratos e testes existentes de N9.3a e dependências N8.4 antes de qualquer commit funcional; validar CI nas duas branches.


## F1–F4 — rodada de avanço (09/12/2026)
- F1: rechecados os registros de publicação dos seis artefatos de #3160/#3161; nomes, IDs e SHA-256 já constam neste checkpoint. Integridade declarada pelo gate final da API em ambos. Download e execução local dos pacotes ainda não foram feitos.
- F2: CI e pacotes confirmados; instalação limpa/upgrade, Intel i5, Xeon e CPU sem AVX continuam pendentes de execução física. Não contar como homologado por build.
- F3: auditoria do tree confirmou tools/qwen3-asr/requirements-bootstrap.txt e runtime-manifest.schema.json, mas não há lock transitive com hashes no caminho auditado. Não foram inventados hashes nem liberada a engine; manter fail-closed. N8.3 preservado.
- F4/N9.3a: adicionados testes offline em tests/Lyravoxen.OfflineTests/Program.cs para WER/CER zero versus null, substituição, inserção, omissão e P95/máximo de boundary delta de 125 ms. Apenas fixtures sintéticas; não equivalem a precisão acústica real. Algoritmo de benchmark e cues ativas não foram alterados.
- Equipe commit ee9be121e227b0f151f48a8588306ad0c05c7041, run #3162 / 48211968449; cloud-worker-tests estava IN_PROGRESS na última consulta.
- Principal commit a1f6353ceb565be907abf71045094cbfb8f9a98f, run #3163 / 48211985792; cloud-worker-tests estava IN_PROGRESS na última consulta.
- Próximo: aguardar CI terminal nas duas variantes; corrigir qualquer falha pelos logs. Não avançar para F5 até confirmar ambas estáveis.
- Score acústico permanece 92/100; não alterar main, XAML, layouts, player, projeção, sync manual, cues ativas, fallback, biblioteca, remoto ou Android.


## F5–F8 — preparação e avanço documental (09/12/2026)
- Criado `docs/F5_F8_REAL_WORLD_ACCEPTANCE_PLAN.md` nas duas variantes. O documento separa evidência automatizada existente, critérios complementares e testes físicos obrigatórios.
- F5: contratos de importação/armazenamento offline, integridade/hash, expiração, staging/rollback e Qwen Chat offline têm cobertura automatizada; falta provar queda/retorno real de rede durante reprodução e preservação de posição/letra.
- F6: timeline, seek, blocos de projeção, ocorrências e controle remoto móvel têm testes automatizados; falta validar player, telas/projetor, Holyrics e controle via celular em rede real.
- F7: preparado protocolo de corpus PT-BR autorizado com hashes de áudio/letra, duas anotações independentes, adjudicação, repetições, WER/CER, mediana/P95/máximo/drift e métricas de CPU/RAM. Continua pendente de gravações autorizadas e execução real.
- F8: preparado checklist de homologação para ambas as variantes, artefatos 3/3, instalação limpa/upgrade, i5/Xeon/CPU sem AVX, regressão visual, relatório e aprovação do usuário. Não é homologação concluída.
- Runs #3162 / 48211968449 (Equipe) e #3163 / 48211985792 (Principal): cloud-worker-tests SUCCESS em ambos; jobs build ainda IN_PROGRESS na última consulta. Equipe já publicou temporariamente x64 artifact 16241416736 e portable 16242436060; installer ainda não verificado. Principal ainda sem artefatos na última consulta. Não declarar builds finais.
- Próxima ação: aguardar terminal SUCCESS dos dois runs antes de qualquer alteração funcional; depois executar F5 automatizado e F6 automatizado em lotes isolados, Equipe primeiro e portagem seletiva para Principal.
- F7/F8: o assistente pode preparar código de coleta, validação, documentação e auditorias; áudio autorizado, máquinas i5/Xeon, rede local, telas e Holyrics dependem de execução física do usuário.
- Score acústico permanece 92/100. Não tocar main, Android, XAML/layout, player, projeção, timeline/cues ativas, sync manual, fallback, biblioteca ou remoto fora do escopo aprovado.


## 09/12/2026 — Registro crítico de falhas e retomada obrigatória
- Issue de aceite: https://github.com/jabesguitar/Lyravoxen/issues/159
- Registro de reclamações, mensagem original, requisitos, capturas e pesquisa técnica: docs/USER_ACCEPTANCE_FAILURE_REGISTER_2026-12-09.md
- Prioridade: playback instrumental; referência cantada para identificar composição/letra; troca de faixa detectada em playlist/radio; pré-projeção de blocos de 4 linhas (configurável) ~1 s antes da voz; bloquear projeção sem confiança.
- Corrigir botão IA de Ao Vivo para indicador de estado; redesenhar Estúdio IA em workspace amplo com controles laterais; corrigir Chat/Enter, Pesquisa, Imagens, Vídeos, Projetos, Motores/Atualizações; corrigir Pedidos, Próxima Música e Cadastro.
- Preservar funções aprovadas; inventariar regressões antes de alterar código. Equipe primeiro, CI terminal SUCCESS, portagem seletiva para Original e CI independente. Não alterar main, Android ou fazer merge.
- 11 capturas recebidas; binários ainda não foram anexados ao GitHub por limitação de upload da integração. Nomes e conteúdo visual estão documentados no registro; não inventar links.
- Pesquisa pública inicial no issue e registro: Essentia cover identification, lrc_fix, turbo-lyrics e lyric-align. Não aprovados antes de licença, integração e benchmark PT-BR. Nenhuma busca dark web foi feita.
- CI #3169 / 48216938947: cloud-worker-tests SUCCESS e build SUCCESS; teste manual da janela Pedidos ainda pendente. Commits 0aecf94fef674b19b0687bd996bf21885e0c9d4c e 692f15d079efaa6ef8774f66a2e40a330d4aea42.
- Score acústico permanece 92/100. Nenhum teste físico foi declarado concluído.


## 09/12/2026 — Portagem seletiva 14A.1 após validação Equipe

- A branch Equipe `feature/ai-sync-batch-13c-current-session-guard` foi validada na CI #3265 / run 48239365412, SHA `647cbb0e163e8be586416bfdf8908f587d4ef4fd`: Cloud SUCCESS, Windows build SUCCESS, três artefatos publicados e verificados.
- Portagem seletiva apenas do sublote 14A.1 (integridade local do manifesto WhisperX: hash dos pesos, contagem/bytes e hash do worker `align.py`, rejeição de alterações e diretório vazio). Não é trust provider independente nem sincronismo acústico validado.
- Sem merge/cherry-pick global: portar somente arquivos de serviço, script, manifesto e testes; preservar XAML, layout Principal à esquerda, navegação, dimensões, logo, player, projeção, sync manual e fallback.
- 14A.1 continua parcial; 14A depende de trust provider/benchmark; 14B depende do mapa de alta resolução vocal→instrumental; 14C regressão visual real; 14D matriz física; 14E gravações autorizadas.
- Issue #159 e `docs/USER_ACCEPTANCE_FAILURE_REGISTER_2026-12-09.md` são a fonte das reclamações/promessas anteriores. CI/build não é aceite musical. Nenhuma porcentagem é declarada.


## 09/12/2026 — Fechamento da portagem Principal 14A.1 / CI #3266

- Branch `feature/ai-sync-original-left`; commit funcional `26c5f40486eb90251022345221b7ee42c88cd635`; CI #3266 / run 48240268699 COMPLETED / SUCCESS (cloud-worker-tests SUCCESS; Windows build SUCCESS).
- Artefatos Principal publicados e verificados: Windows x64 ID 16254103122, 88,188,542 bytes, SHA-256 `4937688547c57d95f8cfda642c5b8072556671f73b67dff3be9ccd07015094cd`; portable ID 16254113202, 88,186,433 bytes, SHA-256 `d660341837bbfa987d45f6c7541bdf0b00b00ff87c8be557e32d7518b60efb22`; installer ID 16254547587, 62,670,844 bytes, SHA-256 `9bff42df852f584d921c772477c6023ec9af27ff295149c6dd38fc5efff020f0`.
- Portagem seletiva 14A.1 Equipe→Principal validada. Diff do commit de código contém somente: novo `WhisperXRuntimeAttestationValidator.cs`, inclusão no csproj de testes, testes C#/Python e atualização de `verify_model.py`/PowerShell. Nenhum XAML/layout/asset visual foi alterado; Principal permanece à esquerda.
- Logs Windows e Cloud confirmam os quatro testes 14A.1: manifesto válido, pesos alterados, worker alterado e diretório vazio. Os testes não executam alinhamento de áudio cantado.
- Avisos não bloqueantes: CS8604 em `ProjectionWindow.xaml.cs:113,120,146`; CS8602 em `MainWindow.AiSyncProfiles.cs:154` e `MainWindow.xaml.cs:1186,1516,1531,1539,1798,1833`; CS4014 em `MainWindow.HolyricsWordSlides.cs:90,125` e `MainWindow.xaml.cs:2965,3262,4701`; CS8629 em `MainWindow.LyricsEditor.cs:985`; CS8604 em `LyricEngineShadowComparisonService.cs:72`; CA2014 em `WaveAudioMetadataReader.cs:49,62`; Node punycode/url.parse e Node 20 deprecation; Inno Architecture `x64` deprecation. Nenhum erro fatal.
- N7 permanece shadow-only com adapters de teste; D1 usa WAV/stems sintéticos; N6 continua bloqueando promoção sem trust provider confiável. A CI não contém gravação PT-BR autorizada nem comparação vocal→instrumental real.
- A aceitação real anterior continua pendente (issue #159 e failure register). Não considerar o sucesso de build como resolução das três tentativas frustradas. Nenhuma porcentagem declarada.
- Próxima ação técnica: 14A.2 — trust provider independente, licença/proveniência e benchmark/holdout; depois adapter acústico real. 14B — mapa de subsequência de alta resolução vocal→instrumental. 14C — inspeção visual/manual Principal/Equipe. 14D — matriz física. 14E — gravações autorizadas e anotações independentes.


## 09/12/2026 — Portagem seletiva 14G.2 para Principal/Equipe (em validação)
- Pedido do usuário: retomar após CI #3319 verde e enviar o maior número seguro de lotes nesta rodada.
- Base de referência do lote: branch de implementação `feature/ai-sync-batch-13c-current-session-guard`, commit de código `3168013d9f5462a2e7192e46cc6f5878c75a2b4b`, CI #3319 / run `48356894551` SUCCESS. Progresso validado: contrato remoto aceita candidato de revisão humana com `CanProject=false`; o JSON legado permanece compatível; mobile testa apresentação e bloqueio de projeção.
- Portagem seletiva em andamento nesta branch Principal: `feature/ai-sync-original-left`. Não alterar `main`, não mesclar branches e não substituir XAML/layout.
- Arquivos adicionados/alterados: `RemoteAiSyncStatusContract.cs`, `RemoteAiSyncStatusContractTests.cs`, `tests/Lyravoxen.TimelineTests/Program.cs`, `tests/Lyravoxen.TimelineTests.csproj`, `MainWindow.Remote.cs`, `Services/RemoteControlServer.cs`, `tests/js/phone.test.mjs`, `tests/ai_layout_parity.py`.
- Commits de portagem já enviados (sequência da branch): `9bf4f1e8476c71980dacf0f3eab9538c4ae541a6`, `53e11e4a13f8e93b30bb412adb61372f7b8246a6`, `ccac7407e8d2e12bd8f2be58bc22170c5d3606bb`, `bd23ebe26a24535747297aab576181803d5d6511`, `f0b5bd72a0676cf871447e0358cd5b35cbf84a1c`, `ed8d07671c2f26a47d450dcc1b56b80c8c847d34`, `61f55643e7471853e2a5afd1c86522d8bb4e7a05`, `7562331b54cdedb883f088bd4c4c676f897255db`, `c7690fb9de7f0b5311958b4d7f41ea025aabea5d`, `638eb9937a7b7c3dc032878188befc2eee45a4dc`, `d6bcf7d29c617b74e5f8e76038c81f143bdbd4dc`.
- CI #3334 / run `48360591941` falhou no guard `tests/ai_layout_parity.py`, porque ainda exigia o antigo `act('aiopen')` na área IA remota, embora a etapa esteja migrando para `syncstatus`; build Windows foi skipped. CI #3336 / run `48360906353` foi cancelada por commit posterior, não contar como validação.
- Correção da assertion foi enviada e a resposta do comando `syncstatus` foi conectada ao renderer do celular. CI #3338 / run `48360965464` começou antes da última correção de renderer; CI #3340 / run `48361083591` é o gate do SHA `d6bcf7d29c617b74e5f8e76038c81f143bdbd4dc`, status inicial pending. Não declarar aprovação até concluir cloud + build e conferir artefatos Principal.
- Portagem irmã Equipe em `feature/ai-sync-equipe-right`, com arquivos funcionalmente equivalentes adaptados sem copiar XAML: commits `8b3f826eca490c46d5a8309563142fb48d86dce2`, `820e590f119c44362d7b7a9862a40b56388384f6`, `4e65084411a6f5ee9a40d3e6b36bcf7e2cc3d9e9`, `1201bc451bd11891ddd12eface66358f6d9c5332`, `aca8ac3fe0e6516be495f42b80b19b586a63b4d6`, `b78776153e74883db0ac5cc0d080c28660a65dec`, `5d7bd2ca9e4a2626c8a099c536b28b431b9badde`, `0b41b5f30d9160321dcd6fa1ba1d72ad5f100059`, `511f46885f47027fabb70c7e228e7404995a6cd2`, `7e26c16f06f7bfff70fa151b0e7a47fd4c340f0c`, `8929120a6908a5f76a5858b96f4235065d6e54a8`.
- CI #3335 / run `48360606839` falhou na mesma assertion obsoleta; build skipped. CI #3337 / run `48360915481` foi cancelada por novo commit. CI #3339 / run `48360976419` começou antes da última correção de renderer; aguardar o gate final disparado pelo SHA `8929120a6908a5f76a5858b96f4235065d6e54a8` e verificar a CI mais recente antes de declarar estado.
- Falhas intermediárias foram analisadas por logs reais; os testes anteriores ao guard passaram. Não contar runs canceladas ou falhas como sucesso. O excesso de commits sequenciais gerou execuções canceladas pela configuração `cancel-in-progress: true`; evitar repetir isso: agrupar qualquer correção restante em um único commit por branch e aguardar os gates finais.
- A integração 14G.3 segue bloqueada: o workspace contém alinhamentos reais mVocalToolkit/Turbo-Lyrics, porém não há produtor que instancie/atualize `AiSyncIncrementalSessionContract.Session` nem conexão real com `VocalPlaybackWordOnsetMapper`. Não inventar SessionId/PlaybackId, não tratar alinhamento vocal como alinhamento do playback instrumental, não liberar cues/projeção. Próxima etapa possível: projetar a ligação a partir de dados reais disponíveis, mantendo `CanProject=false`, somente quando fonte de áudio instrumental e identidade exata forem comprovadas.
- Proteções: preservar as engines, fallback/offline, sincronismo manual, player, cues, scheduler, projeção/Holyrics, geometria dos layouts Principal à esquerda e Equipe à direita. Nenhum XAML foi intencionalmente alterado nesta portagem.
- Estado no momento do registro: portagem funcional 14G.2 em CI nas duas variantes; aprovação final e quatro artefatos (Principal x64/portable, Equipe x64/portable) pendentes.


## 10/12/2026 — Protocolo de execução centralizada e fila consolidada 04.3–14F

### Decisão operacional do usuário
- O desenvolvimento passa a ocorrer primeiro e de forma centralizada na branch `feature/ai-sync-original-left` (Principal).
- Executar e consolidar os lotes compatíveis na Principal: implementação, testes, correções, revisão de diff, validação automatizada e documentação.
- Somente depois do conjunto aprovado será feita portagem seletiva para `feature/ai-sync-equipe-right`, preservando o layout Equipe (controles à direita), diferenças próprias e funcionalidades específicas. A Equipe terá CI de validação final; não repetir nela o desenvolvimento já concluído na Principal.
- Não fazer merge entre branches, não alterar `main`, Android/APK/DeX, XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback sem lote e autorização específicos.
- Para economizar Actions, agrupar mudanças compatíveis em um commit por rodada/branch e evitar commits sucessivos enquanto CI estiver ativa (`cancel-in-progress`). Não sacrificar gates ou esconder falhas para reduzir tempo.

### Estado de entrada verificado
- Principal commit `171c931b43caf8e7284961254e48af379320efca`, portagem 04.1b/04.2.
- CI Principal #3488 / run `48582200280`: **COMPLETED / SUCCESS**, jobs `cloud-worker-tests` e `build` SUCCESS, atualizado em 10/12/2026. A portagem 04.1b/04.2 está validada por CI na Principal.
- Equipe mantém o commit `389bca6d59feae9bb0b17c0c99252e670e70e911` e sua CI #3487 / run `48581003648` SUCCESS; não iniciar nova alteração nela até a portagem final consolidada.
- Testes 04.1b/04.2 cobrem ranking de arranjos, empate/margem/abstenção, ordenação determinística, features malformadas e comparação diagnóstica de timelines vocal/original. Fixtures são sintéticas; não demonstram reconhecimento de arranjo real nem sincronismo acústico.
- Score de evidência acústica permanece **92/100**. CI #3488 não altera esse score.

### Fila solicitada — execução sequencial na Principal
1. **04.3 — Intro/outro variável e correspondência parcial de arranjo:** tratar introduções/finais diferentes, cortes e transições; medir cobertura de trecho comum, posição relativa e margem; rejeitar correspondências curtas/ambíguas. Não assumir que semelhança harmônica identifica composição.
2. **04.4 — Seções e ocorrências repetidas:** mapear verso/pré-refrão/refrão/ponte, distinguir refrões repetidos e repetições omitidas/adicionadas; preservar occurrence_id e layer; impedir cruzamento entre ocorrências homônimas.
3. **04.5 — Transferência temporal vocal→instrumental:** construir mapa monotônico de âncoras/eventos entre referência vocal e playback instrumental, modelar offset e drift local, estimar incerteza/cobertura e abster quando faltarem âncoras acústicas independentes. A comparação lexical de WordCue não é prova de alinhamento do instrumental; não copiar timestamps crus nem liberar cues sem áudio e anchors reais.
4. **04.6 — Consenso/divergência entre motores:** normalizar resultados por fonte/modelo/versão, comparar tokens, limites, confiança e cobertura; calibrar divergência e abstention; nunca fazer média cega de timestamps nem promover motor sem benchmark independente.
5. **14A — Trust, integridade e proveniência do alinhador:** completar atestação independente de runtime/modelos/worker, hashes, versões, licença, origem e validação fail-closed; separar trust de qualidade acústica.
6. **14B — Alinhamento acústico de referência vocal:** adapter real para áudio autorizado, onsets/durações por palavra/sílaba e métricas; manter shadow/review até benchmark.
7. **14C — Transferência de referência para playback instrumental:** mapear eventos musicais e correspondência de arranjo, quantificar erro/uncertainty/drift; não exigir vocal no playback e não inferir alinhamento por letra apenas.
8. **14D — Matriz física e desempenho:** testes em Intel i5/Xeon e perfis CPU/AVX, RAM/latência, concorrência e fallback; resultados precisam ser coletados em hardware real, não presumidos por CI hospedada.
9. **14E — Corpus PT-BR autorizado e holdout independente:** gravações com direitos/consentimento e proveniência, duas anotações independentes, adjudicação, holdout não usado no ajuste e métricas WER/CER/onset/P50/P95/máximo/drift.
10. **14F — Gate integrado de aceitação ponta a ponta (proposta operacional):** combinar 14A–14E e demonstrar pipeline completo em gravações autorizadas: identificar composição/arranjo, obter letra e referência, alinhar vocal, transferir ao instrumental, validar confiança/abstenção, produzir relatório reproduzível e testar playback/projeção/Holyrics. Exige evidência real e aprovação humana; não é considerado concluído por testes sintéticos, CI ou build.

### Regras de avanço e dependências
- Fazer o máximo de trabalho independente em uma rodada consolidada, mas manter os lotes em sequência lógica; se um gate bloquear dependentes, avançar apenas tarefas não dependentes e registrar o bloqueio com evidência.
- Antes de cada push, consultar Actions ativas na Principal; aguardar terminal para evitar cancelamento de CI. Preferir um único commit consolidado por rodada.
- Cada lote: escopo explícito → implementação mínima → testes direcionados → suíte relevante → revisão de diff → CI terminal → registro de evidência e limitações.
- Não usar mocks/fixtures como prova acústica. Resultados reais precisam registrar SHA do áudio/letra/modelo, licença/consentimento, equipamento, versão, métricas e protocolo.
- A transferência para Equipe é uma etapa final separada, seletiva, com diff revisado e CI própria; não executar em paralelo com desenvolvimento Principal.
- Se a execução desta conversa terminar, não presumir que o agente continuará trabalhando em segundo plano. A automação agendada existente é um mecanismo separado, sujeito aos horários e limites configurados; ela não equivale a uma execução contínua ininterrupta.

### Próxima ação imediata
- Iniciar 04.3–04.6 em uma rodada consolidada na Principal, depois avançar 14A–14F conforme dependências e evidências disponíveis. Primeiro revisar serviços e contratos existentes para não duplicar implementação. Portagem Equipe somente após o pacote Principal estar aprovado.


## 10/12/2026 — Implementação 04.3 na Principal (CI pendente)
- Protocolo centralizado registrado no commit `7be6a8e22cd9659f09a3f2c7d43474586f3d9391`; CI anterior #3488 / `48582200280` SUCCESS.
- Implementado `ArrangementSubsequenceMatcher` para busca de subsequência local em features chroma, tolerando intro/outro adicionais e variação de extensão dentro de cobertura mínima; retorna intervalo, similaridade, cobertura, margem e abstenção para ocorrências repetidas ambíguas.
- Testes 04.3 adicionados para intro/outro diferentes, duplicidade não sobreposta, negativo difícil, silêncio e threshold inválido.
- Arquivos: `src/Lyravoxen.Desktop/Services/ArrangementSubsequenceMatcher.cs`, `tests/Lyravoxen.TimelineTests/ArrangementSubsequenceMatcherTests.cs`, `tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj` e `tests/Lyravoxen.TimelineTests/Program.cs`.
- Ainda não enviado: revisar diff e conferir se o contrato/threshold é adequado; depois um único commit consolidado e CI. Não contar como validado até CI terminal.
- Limite de evidência: testes sintéticos de features, não análise de gravações; não demonstram identidade musical, transferência vocal/instrumental ou sincronismo acústico. Score continua 92/100.
- Próximo: 04.4 — fortalecer ocorrências de seções repetidas; depois 04.5/04.6 e gates 14A–14F conforme dependências e corpus autorizado.


## 10/12/2026 — 14A trust gate: auditoria de proveniência independente

- CI #3491 / run 48591658379, SHA c8f830d6a73b0c9f7fb7862c1f6b196f3035c13c: COMPLETED / SUCCESS nos jobs cloud-worker-tests e build. Isso libera a rodada seguinte, mas não atesta qualidade acústica.
- Auditoria dos contratos existentes: AutonomousAlignmentOrchestrator já exige IAlignmentEngineTrustProvider não nulo para tornar um adapter elegível e falha fechado quando ausente; porém a interface não possui implementação de produção identificada no branch. CodeSha256/ModelSha256 continuam sendo declarados pelo adapter e não bastam como atestação independente.
- WhisperXRuntimeAttestationValidator verifica hashes reais de diretório de modelo e worker contra manifesto local, mas o próprio contrato declara que isso é integridade local, não assinatura confiável, aprovação de licença ou prova de precisão cantada.
- AlignmentEvidenceTrustProvider de N6 também é uma interface injetada; não foi localizada raiz de confiança/assinatura independente provisionada. Portanto 14A NÃO está concluído e nenhum adapter pode ser tratado como trusted apenas por manifesto local, hash autodeclarado ou teste fake.
- Resultado 14A desta rodada: lacuna concreta identificada e documentada; promoção permanece BLOCKED. Não inserir chave pública, assinatura ou licença inventada. Para fechar a cadeia é necessário provisionar uma autoridade de confiança independente com chave pública fixa por configuração segura/revisada, manifesto assinado que vincule engine ID/versão, hash do código/runtime, model ID/revision/hash, origem imutável, SPDX e expiração/revogação; validar assinatura antes de elegibilidade. O segredo de assinatura nunca deve estar no repositório nem ser solicitado no chat.
- Próximo trabalho permitido sem essa chave: implementar contrato/verificador criptográfico desacoplado com trust anchors fornecidos pelo host, testes positivos apenas com chave efêmera de teste e negativos para assinatura inválida, chave desconhecida, expiração, revogação, identidade/hash/licença divergentes. O provider de produção deve continuar ausente/deny-all até existir trust anchor legítimo provisionado.
- Dependências reais 14B/14C: nenhum resultado de fixture, adapter simulado ou manifesto local será considerado alinhamento acústico real; precisam de runtime/engine efetivamente instalado e gravação PT-BR autorizada.
- Escopo preservado: apenas Principal; sem main/merge/Equipe/Android/XAML/UI/player/cues/projeção/sync manual/fallback. Score acústico permanece 92/100.


## 10/12/2026 — 14A.2 e gates 14B–14F
- Commit de código 14A.2: `0d98ee8fc868c7d9d113139647714ebb92bb62b1`. Implementado `SignedAlignmentEngineTrustProvider`: assinatura ECDSA/SHA-256, trust anchors SPKI injetados pelo host, janela de validade, revogação, licença/evidência e recomputação de hashes de payloads. Testes criptográficos usam chave efêmera; não constituem autoridade de produção.
- 14A permanece parcial: não há chave pública de produção provisionada nem aprovação de licenças reais. Sem trust anchor, deny-all. CI #3492 / run 48595134166 está em andamento; não declarar compilação/testes aprovados antes do resultado terminal.
- 14B especifica alinhamento acústico vocal com referência humana; bloqueado por engine elegível e gravação autorizada.
- 14C especifica transferência por eventos/arranjo com âncoras independentes; mapa 04.5 não extrai nem valida âncoras reais.
- 14D define medições i5/Xeon/ISA/RAM/latência; medições físicas pendentes.
- 14E define corpus autorizado, partições sem vazamento, duas anotações, adjudicação e holdout; corpus real pendente.
- 14F define gate integrado proposto, dependente de 14A–14E e aceite humano; não concluído.
- Documentos novos: 14B_REAL_VOCAL_ACOUSTIC_ALIGNMENT.md; 14C_VOCAL_TO_INSTRUMENTAL_TRANSFER.md; 14D_PHYSICAL_HARDWARE_MATRIX.md; 14E_PTBR_AUTHORIZED_CORPUS.md; 14F_END_TO_END_ACCEPTANCE_GATE.md.
- Score acústico permanece 92/100. Nenhuma gravação real, hardware físico ou licença foi presumida.


## 10/12/2026 — 14E.1 schema de corpus com anotação independente (CI pendente)
- Implementado `AuthorizedSingingCorpusManifestValidator` e adicionado ao OfflineTests: valida pares vocal/instrumental, letra literal, hashes SHA-256 recalculados, referências de direitos/consentimento, três identidades musicais, partições train/calibration/holdout sem vazamento por música, dois anotadores independentes e uma adjudicação.
- Testes estruturais criam arquivos temporários sintéticos apenas para validar integridade, caminho seguro, hash e partição; não constituem corpus PT-BR real nem ground truth acústico.
- Correção preventiva na validação: tratar entradas de anotação nulas sem dereference; pendente validação pela CI seguinte.


## 10/12/2026 — correção de namespace no 14A.2
- CI #3492 / run 48595134166: cloud-worker-tests SUCCESS; build Windows FAILED exclusivamente porque `SignedAlignmentEngineTrustProvider.cs` usava `IOException` e `Directory` sem importar `System.IO`. Log/erro: CS0103 para ambos símbolos. Não houve falha nos testes offline.
- Correção aplicada no commit seguinte: adicionar `using System.IO;` explicitamente. CI #3494 está validando a etapa de corpus; próximo run inclui esta correção e validação completa do trust provider.

 
## 10/12/2026 — Auditoria pós-CI #3496 e correção do estado 14A

- HEAD confirmado em `feature/ai-sync-original-left`: `314d8500a708475b7f187c077949324c4cee0433`; run #3496 / 48596590233 concluído com SUCCESS nos jobs `cloud-worker-tests` e `build`. A alteração do commit foi apenas adicionar `using System.IO` ao validador do corpus.
- Corrigida a leitura anterior de 14A: o verificador `SignedAlignmentEngineTrustProvider` já existe no código, com ECDSA/SHA-256, anchors SPKI injetados pelo host, expiração, revogação, licenças/evidências e hashes recalculados. Os testes usam chave efêmera e não são confiança de produção.
- `AutonomousAlignmentOrchestrator` já exige trust provider e bloqueia engines não confiáveis. Não foi identificado provisionamento de trust anchor de produção nem manifesto real assinado; manter deny-all até provisionamento legítimo.
- `MVocalToolkitClient` implementa health, catálogo pt, submit, poll e cancel contra serviço local 127.0.0.1:8765. `MVocalToolkitResultParser` exige identidade do áudio, sequência lexical e timeline de palavras/fonemas; permanece review-only (`ProductionGateEnabled=false`, `NeedsReview=true`). O fluxo atual de preparação WhisperX também salva perfil como NeedsReview.
- Não foi encontrada implementação de produção de `IAutonomousAlignmentEngineAdapter` conectada ao orquestrador. Portanto a lacuna prioritária é integrar o ciclo de vida real do motor ao adapter/orquestrador, sem contornar o trust gate.
- 14B/14C seguem sem evidência de alinhamento acústico real ou transferência vocal→instrumental. 14D depende dos computadores físicos; 14E depende de corpus com direitos/consentimento e anotações independentes; 14F depende dos gates anteriores.
- Próximos lotes consolidados: (1) adapter mVocalToolkit end-to-end com submit/poll/cancel/timeout, identidade/hash e parser; (2) testes de integração do adapter com falha/abstenção e áudio/letra divergentes; (3) harness de avaliação com métricas onset/offset, cobertura e drift contra anotação adjudicada; (4) preparação do mapeamento de âncoras vocais/instrumentais sem copiar timestamps; (5) regressão de layouts Principal/Equipe em branches separadas após Principal.
- Limites explícitos: sem inventar trust anchor, licença, corpus, hardware ou percentuais. CI verde comprova build/testes automatizados, não sincronismo musical real. Escopo preservado: Principal; não alterar main, Android/APK, layout Equipe ou desktop fora deste branch.
- Próxima ação humana indispensável para 14E: disponibilizar par vocal + instrumental de uma música com autorização de uso e letra literal correspondente; ampliar para mínimo operacional de três músicas para holdout.


## 10/12/2026 — Lote 14B.1: integração executável mVocalToolkit (em andamento)
- Pedido do usuário: avançar com implementação concreta e fazer o GitHub Actions executar; o commit anterior só documental foi ignorado por paths-ignore.
- Intenção: adicionar adapter real entre MVocalToolkitClient, MVocalToolkitResultParser e IAutonomousAlignmentEngineAdapter, com polling limitado, cancelamento remoto, identidade e hash já exigidos pelo orquestrador.
- Arquivo planejado: src/Lyravoxen.Desktop/Services/MVocalToolkitAlignmentEngineAdapter.cs. Testes: adicionar cobertura no OfflineTests para validações puras do adapter, se viável sem serviço externo.
- Preservar: Principal; não alterar main, Equipe, Android/APK, XAML, player, projeção, cues, sincronismo manual ou engines existentes. Adapter novo permanece shadow-only/review-only.
- Segurança: sem trust anchor/manifesto de produção, o orquestrador deve continuar negando elegibilidade; sem serviço/modelo instalado, nenhuma alegação de execução real. Não inferir precisão acústica de confiança lexical.
- Estado: preparação registrada antes da implementação; próxima ação é adicionar o adapter e disparar CI por alteração C#.

 
## 10/12/2026 — Lotes 14B.1–14C.1 (atualização de execução)
- CI #3497 / run 48600716903, SHA 126547a: SUCCESS em cloud-worker-tests e build Windows.
- CI #3498 / run 48600890936, SHA 5013868: SUCCESS em cloud-worker-tests e build Windows; os testes offline incluíram o adapter mVocalToolkit e os artefatos Windows passaram pela etapa de verificação.
- 14B.1: criado MVocalToolkitAlignmentEngineAdapter sobre o cliente/parser já existentes; health/catálogo, submit, polling, timeout, cancelamento, identidade de áudio/letra e saída estritamente review-only.
- 14B.2: commit 0db1f9b adiciona validação do model ID reportado pelo runtime e cancelamento remoto em falhas pós-submit. CI #3499 / run 48602991245 em andamento no último polling.
- 14C.1: criado VocalToInstrumentalAnchorMapper (d79cfdb), que transforma cues vocais por interpolação temporal piecewise-linear apenas dentro do intervalo coberto por pelo menos três âncoras acústicas independentes, monotônicas, não ambíguas e com hash de evidência. Não extrapola e nunca aplica automaticamente.
- Testes 14C adicionados em commits 731f532 e be2d6f5: mapa monotônico, âncora cruzada, ambiguidade e extrapolação proibida. CI #3502 / run 48603296793 estava pendente; #3500 e #3501 foram canceladas/substituídas por execuções mais novas. Validar #3502 no SHA be2d6f5.
- Issue #162 atualizada com o estado e bloqueios.
- Ainda não há trust anchor/manifesto de produção, serviço local confirmado, gravações autorizadas, extração acústica automática de âncoras, corpus adjudicado, medições físicas i5/Xeon nem aceite Holyrics.
- Próximo: finalizar CI #3499/#3502, depois composição segura host-side do adapter/trust, extração/associação de âncoras e harness acústico. Manter deny-all sem confiança legítima.
- Restrições: somente Principal nesta rodada; sem main, Equipe, Android/APK, XAML, player, cues ativos ou layout. Fixtures e CI não são evidência de sincronismo real.

## 10/12/2026 — 14B.3 composição host-side assinada (em validação CI)
- Correção de compilação do adapter: commit 6b85556398069d6edae0a0a4a03082feb2ea4a61 adicionou System.IO; CI #3503 / run 48605881934 SUCCESS nos jobs cloud-worker-tests e build Windows.
- 14B.3: criado MVocalToolkitTrustedHostComposition.cs (commit 5accc166b72e2e605a20494b162283b5de3aceb1). A composição exige runtime disponível, modelo português exato instalado, manifesto único mVocalToolkit, assinatura ECDSA/hash dos payloads conferidos por SignedAlignmentEngineTrustProvider e chave pública provisionada pelo host. Sem trust anchor, assinatura, payload ou modelo correspondente, falha fechado.
- A composição gera apenas AutonomousAlignmentOrchestrator shadow-only; não promove cues nem ativa sincronização automática. A aplicação ainda não chama esta composição no fluxo de playback: o passo seguinte é conectar um bootstrap host com configuração assinada administrada, sem inventar chaves/manifestos nem alterar UI/player.
- Testes de composição incluídos no Program.cs; csproj atualizado para compilar a nova classe. Commit de inclusão: 7fed2b9fea4c52319646c9b36e4983b8934b64ab; commit de testes: 8f2510f486d4e754d3205b72b4aabcfe4965be5a.
- CI #3504 / run 48607486606 estava ativa em cloud-worker-tests; CI #3505 / run 48607504310 foi cancelada/substituída; CI #3506 / run 48607553669 estava pendente e contém o estado final dos testes e da classe host. Não declarar 14B.3 validado até #3506 terminar com build Windows SUCCESS.
- Limites: testes de composição com chave efêmera são testes contratuais, não trust de produção. Nenhuma chave de produção foi criada; sem configuração legítima, produção continua deny-all. Nenhum áudio autorizado ou teste acústico real foi executado.


## 10/12/2026 — pré-registro FIO: entrada e saída universal de arquivos na Aba IA
- Pedido do usuário: cada agente da Aba IA deve aceitar anexos adequados à sua tarefa; chat e ferramentas devem receber áudio, vídeo, imagem, documentos e arquivos técnicos para análise/solução de problemas; resultados gerados (imagem, vídeo, áudio, documentos e outros) devem ser recuperáveis, visualizáveis e baixáveis.
- Registro detalhado: `docs/AI_STUDIO_UNIVERSAL_FILE_IO_SPEC_2026-12-10.md` (matriz inicial de formatos, capacidades por agente, segurança, arquitetura proposta, lotes FIO-0 a FIO-7 e critérios de aceite).
- Inspeção inicial confirmou que `MainWindow.AiStudioWorkspace.cs` já tem seleção de áudio no painel musical, mas não uma camada universal compartilhada por todos os agentes. `ComfyUiLocalService.cs` faz diagnóstico do serviço local; a recuperação/validação do arquivo final do ComfyUI ainda precisa ser fechada. `LocalChatRuntimeService.cs` não implica suporte binário multimodal nativo; cada modelo/pipeline deve declarar capabilities reais.
- Separação de autoria: pedido do usuário é requisito; contratos AttachmentStore/Inspector, capabilities, conversões derivadas, retenção/hash e sequência FIO são propostas técnicas ainda sujeitas a refinamento. Não substituir engines, não enviar arquivos à nuvem sem transparência/consentimento e não executar anexos.
- Estado: pré-registro documental; nenhum código funcional/UI alterado neste lote. Próximo: FIO-0 inventário completo após CI #3506, sem empilhar commits de código durante build ativo. Preservar player, projeção, sincronismo, layouts Principal/Equipe, Android/APK e branch main.
- CI contemporânea: #3504 / run 48607486606 SUCCESS em cloud-worker-tests e build; #3506 / run 48607553669 cloud-worker-tests SUCCESS e build Windows ainda em andamento no instante do registro. Isso não valida áudio/acústica real.


## FIO-0 inventário inicial + FIO-1 contrato de armazenamento (10/12/2026)
- Inventário do Estúdio IA: `MainWindow.AiStudioWorkspace.cs` contém um seletor de arquivo apenas no fluxo de áudio musical (mVocalToolkit/Turbo-Lyrics); `BuildChatPanel` aceita somente texto e envia string ao `LocalChatRuntimeService`; `BuildGenerationPanel` recebe prompt e enfileira imagem/vídeo no ComfyUI, mas não oferece arquivos de referência nem recupera bytes finais. `BuildProjectsPanel` informa que tarefas ainda não são persistidas.
- `LocalChatRuntimeService.SendAsync` envia conteúdo textual ao endpoint local OpenAI-compatible; não é um modelo multimodal binário. A primeira fase deve anexar e extrair texto/metadata suportados, e só enviar imagem/áudio/vídeo diretamente quando uma capability/modelo real suportar isso.
- `ComfyUiLocalService.QueueImageGenerationAsync` e `QueueWanTextToVideoAsync` retornam somente `prompt_id`; não consultam history nem fazem download via `/view`. A interface atual informa que o arquivo ficará na pasta do ComfyUI, sem incorporá-lo à biblioteca. Isso é uma lacuna funcional prioritária do lote FIO-3.
- FIO-1 implementado na branch Principal: novo `AiStudioAttachmentStore.cs`, inclusão no OfflineTests e casos para PNG por assinatura, SHA-256, manifesto sidecar, IDs exclusivos, rejeição de conteúdo incompatível/executável, limite de tamanho e WAV RIFF. O store copia para pasta local, mantém nome sanitizado e não executa nem renderiza anexos.
- Limite do FIO-1: assinatura/allowlist é triagem inicial, não antivírus, parser completo nem garantia de arquivo benigno; não extrai ZIP, não interpreta documentos, não implementa UI, upload/chat multimodal ou download de geração ainda. Não usar a saída como prova de decodificação ou de capacidade do motor.
- Commit funcional: `38e38dd2d0e2c0699f132c62b82953d7d6fb69f5`. CI #3507 / run 48609777032 foi criado como PENDING no primeiro check; #3506 / run 48607553669 ainda estava em build no check imediatamente anterior. Aguardando CI #3507 para declarar compilação/testes aprovados.
- Próximos lotes: FIO-2 anexos e prévia no chat/pesquisa com extração segura compatível com Qwen local; FIO-3 fechar ComfyUI history/`/view` e importar artefato final; depois capacidades por agente/projetos e portagem seletiva Equipe. Não alterar layout, player, projeção, sync manual, Android/APK ou main.


## FIO-3 — recuperação e download de outputs ComfyUI (10/12/2026)
- Implementação aditiva: `ComfyUiOutputManifestParser.cs` interpreta apenas outputs finais `type=output`, valida prompt ID, nome/subpasta sem traversal e extensão permitida; ignora temporários e tipos perigosos.
- `ComfyUiLocalService.RetrieveGeneratedArtifactsAsync` consulta `/history/{prompt_id}`, recupera bytes por `/view` e importa cada arquivo para o armazenamento local FIO-1 com assinatura/MIME inicial, limite e SHA-256.
- Painel de geração de Imagens/Vídeos ganhou lista de artefatos, botão para recuperar depois de a tarefa terminar e botão para salvar/baixar em local escolhido pelo usuário. A geração ainda é executada no ComfyUI local; a interface não declara conclusão até recuperar o arquivo.
- Teste parser cobre imagem/vídeo, rejeição de traversal, temporários e extensões não permitidas. Não há teste end-to-end contra uma instância real do ComfyUI nesta rodada; a recuperação real permanece pendente de smoke test com backend ativo.
- Commits: implementação FIO-3 `6d18f45fbb8c2520d6a74ebe3e609a68d10d2fde`; correção de literais/linhas `da783eb6cd7687a2516158c2f9c2aba1950ff0a9`; controles de UI `bd74a826124261da77aeac4fa783513e6526f783`. Os runs #3508–#3510 foram cancelados/supersedidos pela fila de concorrência antes de iniciar; #3511 / run 48610588839 está PENDING no último check. Run #3507 / 48609777032 ainda valida FIO-1 e estava executando testes offline Windows.
- Próximo: não empilhar commits até #3511 iniciar; analisar falhas dos testes/build e corrigir; depois FIO-2 (anexos no Chat/Pesquisa com extração textual suportada) e ampliar entradas por agente. Não afirmar que Chat Qwen3 local já entende imagem/áudio/vídeo diretamente.


## 10/12/2026 — prioridade máxima de conclusão e contagem geral consolidada
- Reafirmação explícita do usuário: concluir o Lyravoxen o mais rápido possível; avançar o máximo possível de lotes em cada rodada; remover esperas, microetapas e barreiras operacionais desnecessárias; manter uma contagem geral clara do que falta. Não encerrar a rodada apenas com planejamento quando houver trabalho técnico executável.
- Regra operacional: agrupar entregas independentes em commits consolidados; enquanto dependências externas (corpus autorizado, hardware físico, serviço local real) estiverem pendentes, avançar nos componentes de software não dependentes; corrigir falhas pelos logs; não pedir confirmação para alterações aditivas/reversíveis já dentro do escopo. Pedir confirmação para mudanças destrutivas, troca de engine, envio remoto de arquivos ou alteração de comportamento aprovado.
- Limites que não serão removidos: não regressão, integridade, segurança de anexos, trust/proveniência, direitos/consentimento do corpus e evidência acústica real. Não fingir teste real, CI verde ou progresso.
- Painel único: `docs/LYRAVOXEN_GLOBAL_COMPLETION_TRACKER_2026-12-10.md`. Contagem consolidada: 18 lotes principais (10 sincronismo: 04.3–04.6 + 14A–14F; 8 arquivos da Aba IA: FIO-0–FIO-7). Estado do checkpoint: 2 concluídos (04.3 e FIO-0 inventário), 2 em andamento/CI pendente (FIO-1 e FIO-3), 14 na fila. Portanto, 16 lotes principais ainda não validados. Roteiros antigos N7/N8/N9/N10/N11, S/M/C/P/V e U/L/J se sobrepõem e não devem ser somados novamente.
- Correção enviada: commit `9d7943a4dd539077b72b77c9bd96cdbc082e7a8f` adiciona `using System.IO;` em AiStudioAttachmentStore.cs e documenta “Recuperar arquivo gerado” e “Baixar / salvar arquivo” na Ajuda, corrigindo as duas causas observadas nos runs #3507 e #3511. O SHA corretivo ainda aguarda CI terminal confirmada.
- Próxima ação: confirmar Actions para o SHA corretivo; fechar FIO-1/FIO-3; em seguida agrupar FIO-2 e lotes independentes compatíveis. Em paralelo avançar 04.4–04.6. Manter execução centralizada na Principal; portagem seletiva à Equipe somente após pacote aprovado. Não alterar main, Android/APK, layouts, player, projeção, sync manual/fallback.
- Continuidade: não afirmar que esta preferência foi gravada diretamente no resumo de Memória persistente do ChatGPT; o registro verificável e autoritativo desta decisão está no painel e nos documentos do repositório.


## 10/12/2026 — FIO-2 primeira entrega e prioridade de conclusão
- FIO-2 começou: Chat local permite anexar até 8 arquivos por mensagem, selecionar múltiplos, remover item antes do envio, importar ao armazenamento local e anexar texto/código UTF-8 ao contexto com limites. Qwen3 local continua textual: imagem/áudio/vídeo/documentos binários são armazenados/identificados, mas não interpretados por esse modelo; integração com motores adequados permanece nos lotes seguintes.
- Novo `AiStudioTextAttachmentReader.cs` com allowlist textual, máximo 96 KiB por arquivo, 12.000 caracteres e truncamento explícito; testes offline para leitura, truncamento, limite e rejeição de conteúdo binário. Ajuda documenta “Anexar arquivos” e “Remover anexo”.
- Commit inicial FIO-2 `239d62d67737a7355c0c9ecbaecef56ef23d1803`; hardening para tratar erro de leitura sem exceção não tratada `0637a821a76b9e7dbab561ebea996a727fc3d6e1`.
- CI #3512 / run 48611594937 falhou na etapa Playwright install --with-deps devido a pacotes de fontes ausentes na imagem Ubuntu, não por erro C#. O workflow foi ajustado para instalar apenas Chromium e manter os testes de formulário/controle remoto ativos.
- CI #3513 / run 48612318776, SHA do primeiro FIO-2, estava IN_PROGRESS em C# static checks no último check. Aguardar run do SHA final `0637a821...` e corrigir logs reais antes de novos lotes de código.
- Contagem atual no painel: 18 lotes principais; 2 concluídos (04.3 e FIO-0 inventário), 3 em andamento (FIO-1, FIO-2, FIO-3), 13 na fila. Restam 16 não validados. Não somar novamente sublotes N7/N8/N9/N10/N11, S/M/C/P/V ou U/L/J.
- Prioridade permanente reiterada: máxima velocidade de conclusão; agrupar lotes compatíveis, desenvolver componentes não bloqueados enquanto aguardam corpus/hardware/serviço real, reduzir confirmações e burocracia sem remover não regressão, segurança, integridade ou aceite real.


## 10/12/2026 — continuidade após CI #3515

- CI #3515 / run 48614362221, commit 180407b3c59e8db26d0ce08446d46e5ee2e81060: SUCCESS nos testes em nuvem e build Windows Principal. Inferência real local Qwen3, testes offline Windows, build/publicação, timeline e os três artefatos (build x64, portátil ZIP e instalador) concluídos.
- FIO-1 foi validado e encerrado como lote principal: store comum, SHA-256, metadados, limites e testes passaram.
- Correção FIO-3 no commit 180407b3: Path resolvido com using System.IO; referência ArtifactHttp inexistente substituída pelo HttpClient local. Build passou no #3515.
- Teste de recuperação HTTP com HttpClient injetável no commit f9991db3974b1e3e6c3d360f097eb3cfbcbc7abe: histórico, download de bytes, armazenamento, SHA-256, ID inválido, 404 e 500.
- Hardening no commit af6d2089eec5518659d180697bd63b6929f9f459: bloqueio de redirecionamentos externos e rejeição de path traversal no subfolder. CI #3517 / run 48614878437 em andamento.
- Run #3516 foi cancelado por substituição da vaga pendente do concurrency group quando o commit seguinte foi enviado. O run ativo #3515 não foi cancelado. Depois de #3517, ajustar o workflow para preservar execuções futuras sem enfraquecer os testes.
- Contagem consolidada: 18 lotes principais; 3 concluídos (04.3, FIO-0, FIO-1), 2 em andamento (FIO-2, FIO-3), 13 na fila; 15 ainda não concluídos. FIO-2 parcial (Chat, falta Pesquisa/multimodal); FIO-3 aguarda CI final e ComfyUI real.
- Próximo: fechar #3517, corrigir logs se houver falha, ajustar concorrência e avançar lotes maiores de FIO-2/FIO-4 e 04.4–04.6. Preservar Principal, Equipe, player, projeção, sync manual/fallback, main e Android.


## 10/12/2026 — CI #3517 integral aprovado

- CI #3517 / run 48614878437, commit de código af6d2089eec5518659d180697bd63b6929f9f459: **SUCCESS** em cloud-worker-tests e Windows build. Testes offline Windows, compilação/publicação, timeline, empacotamento e verificação dos três artefatos Principal concluídos.
- Testes novos de FIO-3 aprovados: recuperação do histórico ComfyUI, requisição /view com parâmetros escapados, importação dos bytes no store comum, SHA-256, ID inválido sem HTTP, 404 sem artefato inventado, erro HTTP 500 propagado, bloqueio de redirect externo e rejeição de subfolder path traversal.
- Três artefatos publicados no run #3517: Lyravoxen-Principal-Windows-x64, Lyravoxen-Principal-Windows-x64-portable e Lyravoxen-Principal-Installer-Windows-x64.
- FIO-3 permanece em andamento até smoke test contra ComfyUI real ativo; os testes HTTP automatizados não substituem o serviço real. FIO-2 permanece em andamento: Chat textual implementado, falta integração Pesquisa e motores apropriados para multimídia.
- Contagem principal: 18 lotes; 3 concluídos (04.3, FIO-0, FIO-1), 2 em andamento (FIO-2, FIO-3), 13 na fila; 15 não concluídos.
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

 
## 10/12/2026 — preparação da portagem seletiva Equipe → Principal (14.3A–14.3C + testes Windows)

- Baseline Principal/Original: branch `feature/ai-sync-original-left`, HEAD antes desta etapa `9dbdd8ab369c43ccce0dbc326935dd5e49bcefa4`. CI #3522 / run 48619706903 / commit `4aa72876acfe468a794e1359737e56e771d49628` terminou SUCCESS (FIO-4 importação de áudio/letra).
- Equipe validada para portagem seletiva: CI #3550 / 48637672937 SUCCESS completo, incluindo FlaUI; CI #3552 / 48639158067 teve sync-engine-tests SUCCESS em Ubuntu 24.04 e Windows, mas Playwright falhou antes do browser por HTTP 403 no apt Microsoft; correção sem apt está em CI #3553.
- Auditoria da Principal: `ChromaSubsequenceAligner.cs`, `PlaybackReferenceMapper.cs`, `tests/PlaybackReferenceMapper.Tests` e `tests/Lyravoxen.DesktopUiSmokeTests` não existem nesta branch. `LocalAudioFingerprintService.cs` existe, mas não contém `ExtractTemporalChromaFrames`; sua implementação inline de `CompareArrangementFeatures` é diferente da Equipe, porém a funcionalidade é equivalente e deve ser preservada.
- Plano aditivo: portar os dois serviços 14.3B/14.3A, adicionar somente o método temporal WAV ao LocalAudioFingerprintService Principal, preservando seu comparador inline; adicionar testes de mapper/chroma/WAV e FlaUI; paralelizar cloud, Playwright e sync-engine tests; adicionar FlaUI para o executável Principal `Lyravoxen.exe`.
- Escopo protegido: nenhuma alteração em XAML, geometria, navegação à esquerda, player, projeção, cues de runtime, fallback/offline, outras abas, Android/APK/DeX ou branch Equipe. Não copiar XAML nem substituir arquivos de layout.
- Paridade: Playwright do Controle Remoto continuará como gate obrigatório; qualquer função futura aplicável ao operador móvel deve ter equivalente remoto e Ajuda/tutorial atualizado. Esta portagem atual é de serviços diagnósticos e testes, sem nova interface de usuário.
- Critério: CI Principal deve aprovar sync-engine-tests em Ubuntu/Windows, cloud, Playwright, build e FlaUI; artefatos Principal devem ser gerados. Testes WAV são sintéticos e não comprovam sincronismo musical real.

 
## 10/12/2026 — auditoria e atualização de GitHub Actions para Node 24

- CI #3553 passou integralmente; os logs ainda registraram aviso de depreciação Node.js 20 em actions/checkout@v4, actions/download-artifact@v4 e actions/setup-dotnet@v4.
- Auditoria dos releases oficiais e action.yml confirmou runtimes Node 24 nas versões atuais: checkout v7.0.1, setup-dotnet v6.1.0, setup-node v7.2.0, setup-python v7.1.0, cache v6.1.0, upload-artifact v7.0.2 e download-artifact v8.0.2.
- Próximo commit atualizará apenas as referências de actions no workflow; sem mudança de produto, UI, engines ou artefatos. Validar novamente build, cache, upload/download e FlaUI em cada branch.

 
## 10/12/2026 — Principal validada com 14.3A/B/C e FlaUI

- CI #3554 / 48640417149 / SHA 9682f417cf263f0264af4729921b9ce18ed5785e: SUCCESS completo. Cloud, Playwright do Controle Remoto/formulário, sync-engine-tests Ubuntu 24.04 e Windows, build Principal e FlaUI passaram.
- FlaUI iniciou o artefato publicado, localizou `Lyravoxen | Estúdio de Letras`, confirmou janela habilitada e FileVersion 1.1.0.0.
- Artefatos Principal #3554: Windows x64 ID 16453837056 (88,260,194 bytes); portable ID 16452433795 (88,256,305 bytes); installer ID 16452209078 (62,720,099 bytes). Todos não expirados.
- Portagem aditiva 14.3A/B/C concluída sem alteração de XAML/layout ou player: mapper, interpolação sem extrapolação, alinhador cromático, extração temporal WAV e testes em Ubuntu/Windows.
- CI #3556 valida versões Node24 de GitHub Actions; na última consulta, cloud, Playwright, sync tests Ubuntu/Windows passaram e build Windows estava em andamento.
- Próximo sublote 14.3D: serviço que combina segmentos temporais da voz de referência com playback instrumental, gera âncoras monotônicas e produz mapa diagnóstico NeedsReview. Não criar WordCue nem autorizar projeção automática.
- 14.3E ainda depende de gravações autorizadas reais, holdout e métricas acústicas. Depois, integração shadow/preview e paridade do Controle Remoto/Ajuda.
- Preservar layout Principal à esquerda, não tocar main/Equipe/Android/APK/DeX.

 
## 10/12/2026 — diagnóstico FlaUI após upgrade Node 24

- CI #3555 (Equipe) e #3556 (Principal): cloud, Playwright, sync-engine-tests Ubuntu/Windows e build/artefatos SUCCESS. Falha exclusiva no job FlaUI.
- Download Artifact v8 baixou os artefatos corretamente e conferiu SHA-256. Não houve erro de empacotamento nem de runtime da aplicação reportado antes do teste.
- Erro FlaUI: COMException 0x80131505 `Operation timed out` em `Application.GetAllTopLevelWindows`, dentro de UIAutomation `FindAllChildren` global filtrado por PID. O método de enumeração global do desktop é o ponto instável; não é evidência de falha do executável.
- Correção do harness: enumerar HWNDs Win32 com `EnumWindows`, filtrar pelo `Application.ProcessId`, ler título por `GetWindowText`, anexar FlaUI com `automation.FromHandle(hwnd).AsWindow()` e manter retry para COMException transitória. Continuar exigindo título `Estúdio de Letras`, IsEnabled e versão do executável.
- Não alterar o produto, XAML, player ou layout. Reexecutar FlaUI em Equipe e Principal.

 
## 10/12/2026 — sublote 14.3D aprovado na Equipe; portagem Principal

- CI #3557 / 48642374782 na Equipe: sync-engine-tests SUCCESS em Ubuntu 24.04 e Windows, cloud SUCCESS e Playwright SUCCESS. Os seis novos checks 14.3D passaram: alinhamento de seções vocais ao playback, offsets por seção, mapa diagnóstico, abstenção em repetição ambígua, desambiguação por janela explícita e rejeição de segmentos fora de ordem. Build/instalador Equipe ainda finalizando na última consulta.
- Próxima portagem aditiva para Principal: PlaybackReferenceAlignmentService, busca por faixa de tempo no ChromaSubsequenceAligner e testes 14.3D. Preservar método existente de fingerprint, comparador inline, XAML/layout, player, cues e demais áreas.
- O serviço gera somente mapa NeedsReview; não cria WordCue nem autoriza projeção. Testes são cromagramas sintéticos, não evidência de sincronismo acústico real.
- CI #3559/#3561 valida o harness FlaUI baseado em HWND e as actions Node24 na Principal; ainda em execução.


## 10/12/2026 — correção FlaUI e regra operacional Principal-first
- O usuário confirmou que, para economizar tempo e GitHub Actions, a Principal (`feature/ai-sync-original-left`) será a fonte única de implementação e validação durante o desenvolvimento dos lotes.
- Centralizar na Principal os lotes compatíveis, correções, testes e documentação, agrupando alterações em commits consolidados. Consultar Actions ativas antes de cada push e não empilhar commits enquanto CI estiver executando.
- Somente após concluir e validar o pacote integrado na Principal, criar/atualizar a Equipe (`feature/ai-sync-equipe-right`) por portagem seletiva a partir da Principal, preservando layout à direita e diferenças próprias. Executar na Equipe somente a validação final; não repetir desenvolvimento/testes intermediários já aprovados.
- Continuam proibidos: alteração de `main`, merges, Android/APK/DeX e mudanças em XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback fora dos lotes autorizados.
- Diagnóstico dos runs recentes: #3560/#3561 e os jobs FlaUI relacionados falharam por erros de compilação no harness (`CS8803`/`CS0106` após tentativa anterior e `CS1628` por captura do parâmetro `out queryError` dentro do callback de `EnumWindows`). Logs anteriores também mostraram timeout de UI Automation em enumeração global; o uso de HWND Win32 por PID foi mantido.
- Correção aplicada na Principal: commit `f93cef006e329cf88cba2daf5bbd9e6aee3724e5`, arquivo `tests/Lyravoxen.DesktopUiSmokeTests/Program.cs`. O callback agora grava exceção em variável local e atribui ao parâmetro `out` após `EnumWindows`; mantém PID, título esperado e anexo `FromHandle(hwnd)`. Esta mudança só corrige o harness de teste, não o produto nem a interface.
- Run #3562 / 48643328343: sync engine Windows/Ubuntu, Playwright, Cloud Worker e build/artifacts passaram; falha exclusiva no Desktop UI smoke test. Não contar run como verde completo.
- CI do commit `f93cef0` deverá comprovar compilação do harness e execução FlaUI. Até o resultado terminal, não declarar smoke test corrigido nem portagem 14.3D integralmente aprovada na Principal.
- A portagem de alinhamento de seções 14.3D continua diagnóstica/NeedsReview, sem criar WordCue ou autorizar projeção. Features/cromagramas sintéticos não provam sincronismo acústico real. A medição real PT-BR autorizada e holdout independente continuam pendentes.


## 10/12/2026 — CI #3563 aprovada e protocolo de continuidade máxima por rodada

- CI #3563 / run 48644996474 / commit de código `f93cef006e329cf88cba2daf5bbd9e6aee3724e5`: **COMPLETED / SUCCESS**. Todos os seis jobs passaram: cloud-worker-tests, sync engine Ubuntu 24.04, Remote Control/public form Playwright, sync engine Windows, build Windows e Desktop UI smoke test Principal/FlaUI.
- O FlaUI executou com sucesso a etapa `Verify published Principal WPF window with FlaUI`; o harness que enumerava HWNDs por PID e evitava capturar o parâmetro `out` está validado nesta CI.
- Artefatos publicados e não expirados: Principal Windows x64 ID `16456051521` (88,264,713 bytes); portable ID `16455451667` (88,259,187 bytes); instalador ID `16455628295` (62,728,929 bytes). Verificação do workflow confirmou os três artefatos.
- O run valida build, testes automatizados e smoke da janela WPF; não é evidência de sincronismo acústico real. Não altera o score acústico 92/100 nem substitui gravações PT-BR autorizadas, holdout independente e validação física.
- HEAD da Principal no momento do registro: `4b54ecc2fdfb31e815960730cf21d3e69e7408d9`; a CI #3563 foi executada no commit de código `f93cef0`. Os commits posteriores na branch foram documentais.

### Regra obrigatória de continuidade máxima em toda conversa que receber uma compilação

- Quando o usuário enviar uma compilação, tratá-la como gatilho para uma rodada de trabalho contínua do Lyravoxen: identificar run/branch/SHA, verificar todos os jobs, logs e artefatos; ler os registros de continuidade; retomar do próximo lote real ainda não concluído.
- Não encerrar a rodada apenas porque uma compilação terminou, passou, falhou ou porque um lote foi concluído. Depois de cada resultado terminal: analisar, corrigir se necessário, preparar o próximo lote, implementar o máximo de trabalho independente seguro, executar testes, revisar diff, registrar e disparar a próxima validação quando apropriado.
- Enquanto uma CI estiver ativa, continuar imediatamente as auditorias, leituras, análise de código, desenho do patch e preparação de testes que não exijam push. Não ficar apenas aguardando o usuário enviar outra mensagem.
- Ao terminar uma CI, voltar ao ciclo de trabalho na mesma conversa, sem exigir que o usuário escreva “avance” ou “continue”. A conversa só deve ser encerrada quando não houver mais ação útil e segura executável nesta rodada, ou quando faltar insumo externo indispensável (por exemplo, gravação autorizada, credencial, decisão do usuário ou acesso físico).
- Consolidar alterações compatíveis; antes de push, conferir Actions ativas e a política de concorrência do workflow para não cancelar nem substituir validação útil. Não criar commits vazios ou meramente cosméticos para simular continuidade.
- Limite técnico transparente: o assistente não executa trabalho indefinidamente em segundo plano depois que a resposta termina, e o GitHub Actions só executa tarefas já programadas. A continuidade máxima descrita aqui é operacional dentro de cada rodada ativa da conversa; não prometer agente autônomo entre mensagens.
- Manter fonte única Principal `feature/ai-sync-original-left`; não tocar `main`, não fazer merge, não desenvolver em paralelo na Equipe e não alterar Android/APK/DeX, layouts/XAML, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback fora de autorização específica.
- Próxima sequência após #3563: fechar revisão integrada 04.4–04.6 (já há contratos/testes em `SyncBatch044To046Tests.cs`, confirmar execução no job e gaps de validação); avançar 14A trust/proveniência independente; preparar 14B/14C somente com adapters/áudio autorizados reais; 14D hardware físico; 14E corpus/holdout autorizado; 14F aceite integrado. Não contar fixtures sintéticas como prova acústica.

## Rodada de continuidade máxima — 10/12/2026 — avanço 04.6 e auditoria 14A

- CI #3563 / run 48644996474 / commit de código `f93cef006e329cf88cba2daf5bbd9e6aee3724e5`: COMPLETED/SUCCESS em todos os seis jobs, inclusive Desktop UI smoke test Principal/FlaUI. Artefatos não expirados: Windows x64 ID 16456051521 (88,264,713 bytes), portable ID 16455451667 (88,259,187 bytes), instalador ID 16455628295 (62,728,929 bytes).
- Protocolo de continuidade máxima por rodada foi registrado também em `docs/COMANDO_RETOMADA_LYRAVOXEN_IA_OFFLINE_ONLINE.md`; commits documentais: `d16c789924d0e8166589d5675afe52973d56baed` (RETOMADA) e `95311d051a02a3d6f8264b070ee879442d6c3440` (comando).
- Lote 04.6: comparador de consenso passou a alinhar cada motor à sequência de referência por LCS, em vez de comparar índices crus. Quando houver metadados, a chave inclui section_id + occurrence_id + layer + token; identidade parcial causa abstenção. Cobertura e divergências incluem posições não pareadas (substituição/omissão/inserção). Não há média de timestamps, seleção de vencedor nem promoção.
- Testes novos em `tests/Lyravoxen.TimelineTests/SyncBatch044To046Tests.cs`: omissão da primeira palavra sem deslocar comparações posteriores e refrões repetidos com occurrence_id. Commits de código: `01ebeeb6e8402096c9cca6f4cdcc44e60826b323` (serviço) e `54b314ff7b8dc35fe2fb85dec60679c110521221` (testes).
- CI #3564 / run 48646801520 (SHA 01ebeeb6...) e CI #3565 / run 48646808208 (SHA 54b314f...) foram disparadas; ambas tinham cloud, Playwright e sync-engine Ubuntu/Windows SUCCESS no último check e estavam no job Windows build / testes offline. O passo `Test cue timeline`, que executa `SyncBatch044To046Tests`, ainda aguardava execução. Não declarar 04.6 aprovado até ambos os runs relevantes terminarem e #3565 validar os novos testes.
- Auditoria 14A: `SignedAlignmentEngineTrustProvider` verifica ECDSA, validade/revogação da chave, identidade, licença declarada e hashes de código/modelo. Gap encontrado: hashes de evidência de licença são validados apenas pelo formato SHA-256, não contra arquivos de licença efetivos. Além disso, a composição `MVocalToolkitTrustedHostComposition` exige trust anchors públicos provisionados pelo host; os testes usam chaves efêmeras, e a composição não está ligada ao runtime da Aba IA. `MainWindow.AiStudioWorkspace.cs` continua com alinhamento mVocal explicitamente iniciado pelo usuário e resultado em prévia, sem promoção automática.
- 14A permanece incompleto: precisa de evidências/licenças reais, trust anchor público aprovado pelo fornecedor/distribuidor, manifesto assinado real e composição runtime segura. Não gerar chave de fornecedor, não inventar hash e não ativar adapter sem esses insumos.
- Achado de CI: `.github/workflows/windows-build.yml` define concurrency group como `lyravoxen-${{ github.ref }}-${{ github.sha }}`. Como SHA muda a cada commit, execuções da mesma branch entram em grupos diferentes; `cancel-in-progress: false` sozinho não serializa a fila por branch. Após os runs #3564/#3565 ficarem terminais, corrigir para grupo por branch (`lyravoxen-${{ github.ref }}`) com `cancel-in-progress: false`, preservando a execução ativa. Lembrar que GitHub mantém apenas uma execução pendente por grupo.
- Próxima ação: concluir #3564/#3565; corrigir eventual falha dos novos testes; consolidar correção da concorrência em um commit junto ao próximo lote seguro. Depois fechar auditoria 14A no que for implementável sem credenciais, documentar dependências externas e avançar lotes independentes sem alegar sincronismo real.

## 10/12/2026 — fechamento 04.6, correção do fixture e serialização CI por branch

- CI #3564 / run 48646801520 / SHA `01ebeeb6e8402096c9cca6f4cdcc44e60826b323`: **COMPLETED / SUCCESS**. Cloud Worker, Playwright, sync tests Ubuntu/Windows, build Windows, Test cue timeline e Desktop UI smoke test Principal/FlaUI passaram. Três artefatos Principal publicados: Windows x64 ID `16456803614` (88,266,211 bytes), portable ID `16455323569` (88,261,477 bytes), installer ID `16457090433` (62,726,899 bytes). Observação: esse SHA contém a nova implementação LCS, mas não o teste de omissão acrescentado no commit seguinte.
- CI #3565 / run 48646808208 / SHA `54b314ff7b8dc35fe2fb85dec60679c110521221`: **COMPLETED / FAILURE** exclusivamente no teste novo `04.6 alinha por sequência e não compara por índice após omissão inicial`, em `SyncBatch044To046Tests.cs:71/107`. Todos os demais gates anteriores à etapa de timeline passaram; FlaUI foi skipped por dependência do build.
- Causa raiz do teste: o fixture de `omittedFirst` posicionava a palavra "e" em 0,025s e "paz" em 1,025s, embora o caso pretendesse que fossem os tempos correspondentes às palavras 1s e 2s da timeline completa. O algoritmo LCS estava pareando a sequência correta; o fixture estava deslocado em um segundo.
- Correção consolidada no commit `fc0fc09f578d8dac9953df6bdf264342af4952b7`: fixture ajustado para `index + 1 + .025`; adicionado teste com ordem de motores invertida; adicionada proteção de orçamento LCS de 1.000.000 células para abster-se antes de alocar matriz excessiva. Sem reduzir asserts nem alterar tolerâncias para esconder falha.
- Correção de concorrência no mesmo commit: workflow `.github/workflows/windows-build.yml` agora usa `group: lyravoxen-${{ github.ref }}` (por branch, sem SHA) e `cancel-in-progress: false`. Isso serializa runs por branch e preserva a ativa; GitHub mantém no máximo uma execução pendente por grupo, portanto commits devem continuar consolidados e sequenciais.
- CI #3566 / run `48648159788` / SHA `fc0fc09f578d8dac9953df6bdf264342af4952b7`: disparada e **IN_PROGRESS** no último check; jobs cloud-worker-tests, Playwright e sync engine Ubuntu/Windows em execução. A etapa Test cue timeline precisa confirmar os novos casos antes de declarar 04.6 aprovado.
- Próxima ação: acompanhar #3566 até terminal; se falhar, ler o log específico e corrigir causa raiz; se passar, registrar 04.6 validado por CI. Depois avançar a integração 14A apenas com trust anchors e evidências de licença reais; o provider ainda não está ligado ao runtime e não há chave de fornecedor aprovada no repositório. Não tocar main, Equipe, Android/APK/DeX nem áreas protegidas.

## 10/12/2026 — CI #3566 aprovada e hardening 14A iniciado

- CI #3566 / run 48648159788 / SHA `fc0fc09f578d8dac9953df6bdf264342af4952b7`: **COMPLETED / SUCCESS** em todos os seis jobs: cloud-worker-tests, sync engine Ubuntu, Playwright, sync engine Windows, build e Desktop UI smoke test Principal/FlaUI.
- A etapa `Test cue timeline` passou com os novos casos 04.6: omissão inicial alinhada por sequência, inversão da ordem dos motores, refrões com occurrence_id e abstenção pelo orçamento LCS. A correção do fixture foi validada sem reduzir cobertura.
- Três artefatos Principal não expirados: Windows x64 ID `16456922081` (88,266,326 bytes); portable ID `16457206775` (88,262,296 bytes); instalador ID `16455669484` (62,727,761 bytes).
- A configuração de concorrência por branch está validada no commit; `cancel-in-progress: false` preserva o run ativo e o grupo não inclui SHA.
- Próximo sublote 14A: validar o conteúdo dos arquivos de evidência de licença, não apenas o formato SHA-256 declarado. A composição runtime continua bloqueada até trust anchors públicos aprovados e manifesto real assinado; testes usam chaves efêmeras e não representam confiança de fornecedor.

## 10/12/2026 — CI #3567 aprovada; 14A license evidence validada; 04.6 pairwise em andamento

- CI #3567 / run 48649596814 / SHA `d369b7941f69c8839996e1007c22ea50a0844e10`: COMPLETED/SUCCESS em todos os seis jobs, incluindo Desktop UI smoke test Principal/FlaUI. Três artefatos Principal verificados: Windows x64 ID 16458845374 (88,266,490 bytes), portable ID 16457897224 (88,262,684 bytes), installer ID 16458057305 (62,726,439 bytes).
- 14A sublote de evidência de licença: `SignedAlignmentEngineManifestEntry` agora exige caminhos para evidências de licença do código e do modelo; `SignedAlignmentEngineTrustProvider` calcula SHA-256 dos arquivos reais e compara com os valores assinados no manifesto. Testes adulteram cada evidência após assinatura e exigem rejeição. OfflineTests e build passaram em #3567.
- Limite preservado: testes usam chaves ECDSA efêmeras e arquivos de licença fixture. Não provam trust anchor de fornecedor, licença comercial, assinatura oficial nem integração runtime. A composição ainda exige chaves públicas provisionadas pelo host; a Aba IA não foi conectada a uma chave inventada.
- Continuação 04.6: comparador alterado para diagnóstico pairwise de todos os motores, sem escolher o primeiro como referência. Cobertura é o mínimo de palavras alinhadas entre pares; conflitos contabilizam tokens não pareados entre comparações. Orçamento: até 1.000.000 células por par e 8.000.000 células totais; acima disso, abstenção.
- Teste adicional: três motores (dois completos e um com omissão) devem gerar o mesmo diagnóstico ao inverter a ordem da lista, mantendo comparação de todos os pares.
- Próxima CI validará o comparador pairwise. Não declarar o sublote 04.6 encerrado até timeline, build e FlaUI passarem. Próxima dependência 14A externa: trust anchors públicos aprovados e manifesto assinado real.

## 10/12/2026 — CI #3568 aprovada; extensão de regressões 04.6

- CI #3568 / run 48651013325 / SHA `dac3ad0b192186d28311c1178403b1b3e89f6dd0`: **COMPLETED / SUCCESS** em todos os seis jobs, incluindo timeline pairwise, build Windows, artefatos e FlaUI.
- Três artefatos Principal não expirados: Windows x64 ID 16457283029 (88,266,342 bytes), portable ID 16457911930 (88,262,071 bytes), instalador ID 16457814127 (62,728,713 bytes).
- 04.6 pairwise validado: todas as combinações de motores são comparadas por LCS; mínimo de palavras pareadas determina cobertura; inserções/omissões/substituições entram no total de não pareados; nenhum motor é escolhido como referência ou vencedor. Orçamento LCS por par e total protege memória/CPU.
- Próxima extensão de testes: inserção no meio sem deslocar timestamps seguintes; engine_id duplicado; identidade de ocorrência parcial deve abster-se. Fixtures continuam sintéticos e não provam alinhamento acústico real.

## 10/12/2026 — CI #3569 aprovada; auditoria de confiança da fonte mVocalToolkit

- CI #3569 / run 48652371496 / SHA `92dd33710f655ceaf2af76850db1ce83fea649ec`: **COMPLETED / SUCCESS** em todos os seis jobs, incluindo Playwright, sync engine Ubuntu/Windows, Cloud Worker, build Windows, Test cue timeline e FlaUI.
- Três artefatos Principal não expirados: Windows x64 ID `16459625570` (88,266,355 bytes); portable ID `16459610679` (88,261,921 bytes); instalador ID `16458417946` (62,732,121 bytes).
- 04.6 pairwise agora também tem regressões para inserção no meio sem deslocar timestamps seguintes, engine_id duplicado (rejeição) e identidade de ocorrência parcial (abstenção). Timeline/build/FlaUI passaram.
- Auditoria da fonte oficial `Megageorgio/mVocalToolkit`: branch main em 10/12/2026 aponta para commit `9d1a32cd7d2c0a6a9929c7ba46715a3b5a69bb30` (versão 0.1.6). A verificação de assinatura do GitHub retorna `verified=false`, razão `unsigned`. Endpoint de Releases retorna lista vazia. Árvore completa não contém arquivos/caminhos de trust anchor, assinatura, manifesto assinado ou atestação (a única correspondência de segurança é LICENSE).
- O LICENSE do repositório declara MIT para o código do toolkit; README esclarece que engines e modelos têm licenças próprias. README também descreve auto-update no início do servidor a partir da branch GitHub ou pasta local, com reinício do processo. Instalação oficial documentada via `uv tool install git+https://github.com/Megageorgio/mVocalToolkit`.
- Conclusão: não há atualmente chave pública de fornecedor, manifesto de engine/modelo assinado ou release assinada publicados no repositório oficial. Portanto, não é tecnicamente correto criar trust anchor de fornecedor ou habilitar o mVocalToolkit como engine de confiança baseada em assinatura. O gate 14A deve continuar BLOCKED para esse fornecedor até publicação de uma chave/manifesto verificáveis.
- Alternativa possível, ainda NÃO aprovada: política explícita de confiança por fonte GitHub fixada em repository + commit SHA + hash de árvore, com confirmação humana e rótulo distinto de assinatura de fornecedor. Essa política reduz risco de atualização flutuante, mas não equivale a assinatura criptográfica do fornecedor e exige decisão explícita do usuário antes de implementação.
- Próxima ação: preservar 14A fail-closed; manter atualização mVocalToolkit desabilitada como confiança automática até decisão; avançar apenas tarefas independentes que não dependam desse trust anchor. Não inventar chave, assinatura, licença de modelo ou atestação.

## 10/12/2026 — endurecimento fail-closed do contrato 04.5

- O campo booleano `IsIndependentAcousticEvidence` era autodeclarado pelo chamador e, isoladamente, não comprovava origem acústica. O contrato foi substituído por `AcousticAnchorEvidence` com ProducerId/Version, MethodId, hashes do áudio vocal e instrumental e hash do artefato de evidência.
- `VocalInstrumentalAnchorMap.Build` agora exige `IAcousticAnchorEvidenceTrustProvider`; sem provedor, sem evidência completa ou se a verificação falhar, retorna InvalidAnchors e não mapeia timestamps. Hashes são validados sintaticamente antes da chamada ao trust provider.
- Testes usam `FixtureAnchorEvidenceTrustProvider` apenas para validar o contrato, incluindo ausência de provider, evidência ausente e digest malformado. Isso NÃO é um provider real nem prova acústica; nenhuma gravação, assinatura de fornecedor ou artefato real foi introduzido.
- Próximo gate 14B/14C continua exigindo implementação de provider real, proveniência verificável do produtor, hashes vinculados aos dois áudios e gravações autorizadas. Não reativar o booleano nem tratar fixture como evidência.

## 10/12/2026 — diagnóstico e correção de CI #3570

- CI #3570 / run 48653782019 / commit `50137ec1a92b8c06b9dd35eb9497d3d3e835b530`: build Windows e etapas anteriores passaram; `Test cue timeline` falhou ao compilar porque o novo serviço/teste referenciou `AlignmentEvidenceValidator`, classe não incluída no projeto `Lyravoxen.TimelineTests`.
- Causa é dependência de teste/projeto, não falha de regra de sincronismo nem relaxamento de confiança. Correção: validar formato SHA-256 localmente no serviço isolado e no fixture provider (64 caracteres hexadecimais), remover a dependência cruzada e manter os testes de provider ausente/evidência ausente/digest inválido.
- Nova CI necessária para validar o serviço e a suíte completa. Manter provider real ausente como BLOCKED; fixture fake não é prova acústica.

## 10/12/2026 — CI #3571 aprovada; novo gate de consistência de sessão acústica

- CI #3571 / run 48654873235 / SHA `b237716ebd57f819138f8e344023717817b07d64`: **COMPLETED / SUCCESS** em todos os seis jobs, incluindo Test cue timeline e FlaUI.
- Artefatos Principal verificados: Windows x64 ID `16458649928` (88,267,719 bytes); portable ID `16459334726` (88,265,164 bytes); installer ID `16460396570` (62,728,567 bytes).
- O contrato 04.5 fail-closed compila e passa os testes sem depender de AlignmentEvidenceValidator no projeto TimelineTests. O formato SHA-256 é validado localmente; ausência de trust provider ou evidência incompleta continua bloqueando o mapa.
- Novo hardening: todas as âncoras de um mesmo mapa devem compartilhar ProducerId, ProducerVersion, MethodId, VocalAudioSha256 e InstrumentalAudioSha256. Evidências de arquivos/execuções diferentes não podem ser misturadas; novo teste exige abstenção quando um hash de áudio diverge.
- O trust provider de produção e as gravações autorizadas continuam pendentes. Fixture provider apenas valida o contrato; não atesta precisão acústica nem origem de fornecedor.


## 10/12/2026 — retomada após CI #3572 (19h, Principal)

- Pedido do usuário: continuar a partir da última compilação reportada, avançando o máximo de lotes possível durante sua ausência; ao terminar ou falhar uma CI, retomar a próxima ação sem aguardar novo comando dentro da mesma sessão.
- Escopo respeitado nesta retomada: somente a branch `feature/ai-sync-original-left`; nenhum push em `main`, nenhuma mesclagem, nenhuma alteração Android/APK/DeX, XAML/layout, player, scheduler, cues/timeline ativa, projeção, sync manual/fallback ou branch Equipe nesta rodada.
- HEAD verificado: `1258d974d3d9cfd69db0a22f8c35769ed7178f82`, commit `fix(sync): bind acoustic anchors to one audio evidence session`.
- CI #3572 / run `48656185513`: COMPLETED / SUCCESS. Jobs aprovados: Cloud Worker, Sync engine tests Windows, Playwright Remote Control/public form, Sync engine tests Ubuntu, Windows build e Desktop UI smoke/FlaUI Principal.
- Artefatos do run #3572, ainda não expirados: Principal Windows x64 ID `16461066185` (88,267,966 bytes); Principal portable ID `16462045370` (88,265,433 bytes); Principal installer ID `16461770705` (62,729,509 bytes). Expiração informada: 10/03/2027 21:52 UTC.
- Revisão do serviço `VocalInstrumentalAnchorMap`: exige provider de trust, hashes SHA-256 válidos, sessão uniforme (produtor/versão/método e os dois áudios), monotonicidade estrita, cobertura e confiança. Não extrapola fora da faixa coberta, não cria WordCue e exige revisão humana.
- Testes existentes já cobrem provider ausente, evidência ausente/malformada, mistura de hash de áudio entre âncoras, monotonicidade, interpolação e ausência de extrapolação. Não duplicar esses casos.
- Limite crítico 14A: fornecedor mVocalToolkit não publica atualmente trust anchor/manifesto assinado verificável; não inventar chave nem considerar assinatura/fixture como confiança oficial. Provider real continua BLOCKED.
- Limite crítico 14B–14E: adapter acústico de produção, gravações autorizadas PT-BR, dupla anotação/holdout independente e matriz física i5/Xeon continuam pendentes. CI e fixtures sintéticas não validam precisão musical. Score acústico permanece 92/100, sem alteração.
- Próximo avanço seguro: mapear interfaces reais disponíveis para o provider de trust externo e para a aquisição/validação de âncoras acústicas; adicionar integração somente quando houver produtor verificável e artefatos autorizados. Enquanto isso, avançar em hardening não dependente (p.ex. limites/estabilidade do mapa, diagnósticos e documentação) sem promover resultado a acústico real.
- Regra de continuidade operacional: esta sessão pode executar ações sequenciais enquanto estiver ativa, mas não mantém execução autônoma após terminar a resposta; GitHub Actions executa workflows definidos e não desenvolve nem prepara o próximo lote automaticamente. Não prometer atividade contínua entre turnos.


## 10/12/2026 — despacho consolidado 14A–14F

- Pedido do usuário: enviar em um único ciclo os lotes 14A, 14B, 14C, 14E e 14F, incluindo 14D como dependência obrigatória de hardware; não aguardar confirmação entre frentes.
- Auditoria do HEAD encontrou fundações existentes: 14A verificador ECDSA/manifesto/hash/licença; 14B clientes/parsers WhisperX e mVocalToolkit; 14C alinhador cromático, alinhamento por segmentos e mapeadores vocal→instrumental; 14D detecção de capacidades; 14E validador de manifesto/corpus; 14F gate E2E documental. Não duplicar esses componentes.
- 14A BLOCKED para confiança de produção: não há trust anchor e manifesto legítimos de fornecedor provisionados. Não inventar chave nem promover engine por fixture.
- 14B PARTIAL/BLOCKED: faltam adapter de produção confiável, gravação PT-BR autorizada e comparação com anotação humana independente.
- 14C PARTIAL/BLOCKED: mapeadores são diagnósticos/NeedsReview; falta extração/matching acústico real e proveniência vinculada aos hashes dos dois áudios. O booleano `AcousticAnchorPair.IndependentlyExtracted` é autodeclarado e não constitui prova de origem; próximo hardening deve validar producer/version/method, SHA do vocal, SHA do playback e SHA do artefato na mesma sessão.
- 14D BLOCKED: medições físicas i5/Xeon pendentes; CI hospedada não é benchmark físico.
- 14E PARTIAL/BLOCKED: validador implementado, mas fixtures são sintéticas; nenhum corpus real autorizado foi fornecido. Não fabricar direitos, consentimentos ou anotações.
- 14F BLOCKED até evidências reais 14A–14E e teste humano ponta a ponta.
- Preservar branch Principal `feature/ai-sync-original-left`; não tocar `main`, Equipe, Android/APK/DeX, XAML/layout, player, scheduler, cues/timeline ativa, projeção, sync manual ou fallback. Score acústico permanece 92/100.
- Esta etapa registra o despacho integrado e as dependências reais; não afirma implementação ou validação acústica que não ocorreu. Próxima ação técnica: revisar todos os chamadores de `AcousticAnchorPair`, implementar proveniência de sessão validada em modo compatível, adicionar testes negativos e executar uma CI consolidada. Aguardar corpus e trust anchor legítimos para gates externos.
- Limite operacional: esta sessão não continua executando em background após o fim da resposta; o push inicia somente os workflows configurados.


## 10/12/2026 — testes adicionais 14C enviados; CI pendente

- Commit `0acc7929d1eb620774f646e2c546c6b373997471` adiciona quatro regressões em `tests/Lyravoxen.OfflineTests/Program.cs`: identidade duplicada de evento vocal, identidade duplicada de evento playback, escala temporal local fora dos limites e preservação de seção/ocorrência/camada após mapeamento.
- Alteração é exclusivamente de testes; nenhum timestamp de produção, engine ativa, UI, player, projeção ou fallback foi alterado.
- O pacote documental consolidado 14A–14F foi registrado no commit `8f6fb464206d581ba58fb9c63c3d6be74450ccbc` e arquivo `docs/14A_14F_CONSOLIDATED_DISPATCH_2026-12-10.md`.
- A consulta de Actions não encontrou execução para o SHA `0acc7929`; o workflow `windows-build.yml` ignora alterações exclusivamente Markdown e não foi encontrado recurso conectado para disparar `workflow_dispatch`. O ambiente desta sessão também não tem .NET SDK (`dotnet: command not found`). Portanto, os novos testes estão ENVIADOS, mas NÃO EXECUTADOS/VALIDADOS; não declarar CI verde.
- Próxima ação necessária: executar o workflow no GitHub para o SHA `0acc7929` ou realizar push autenticado que dispare Actions; corrigir qualquer falha antes de avançar para implementação adicional. 14A–14F permanecem nos estados BLOCKED/PARTIAL descritos no despacho consolidado; score acústico 92/100.


## 10/12/2026 — pré-registro do lote 14C.1: proveniência tipada do mapper

- Pedido do usuário nesta retomada: avançar em sequência, aplicando o comando de continuidade sem reiniciar etapas concluídas.
- Evidência confirmada: CI #3573 / run 48680040544 / SHA de código 0acc7929d1eb620774f646e2c546c6b373997471 concluiu SUCCESS em seis jobs: cloud-worker-tests, Sync engine tests Windows e Ubuntu, Playwright Remote Control/public form, Windows build/testes offline/empacotamento e Desktop UI smoke Principal/FlaUI.
- Artefatos Principal da mesma execução: Windows x64 ID 16471303132 (88,267,952 bytes); portable ID 16471223241 (88,264,387 bytes); Installer ID 16472018123 (62,732,883 bytes). Todos não expirados na consulta.
- HEAD documental atual observado: 9885df0b083736e231a949695a6e7265ec2671b7. A CI #3573 valida o SHA 0acc7929, não o commit documental posterior.
- Intenção do próximo lote: substituir a aceitação do booleano autodeclarado `AcousticAnchorPair.IndependentlyExtracted` por evidência tipada vinculada a uma sessão única: SessionId, producer/version/method, SHA-256 do áudio vocal, SHA-256 do playback e SHA-256 do artefato de cada evento; exigir `IAcousticAnchorPairEvidenceTrustProvider` para validar cada evidência.
- Arquivos planejados: `src/Lyravoxen.Desktop/Services/VocalToInstrumentalAnchorMapper.cs` e `tests/Lyravoxen.OfflineTests/Program.cs`; depois atualizar este arquivo e `MEMORIA_CONTINUA.md` com resultado. O parâmetro booleano antigo será mantido apenas para compatibilidade de construção, mas não será aceito como prova. A sobrecarga antiga do mapper deve falhar fechada sem provider confiável.
- Proteções: manter resultado apenas MappedForReview, nunca aplicar cues automaticamente; preservar IDs de seção/ocorrência/camada, monotonicidade, escalas, limites de áudio e proibição de extrapolação. Não alterar engine ativa, player, scheduler, timeline/cues ativos, UI/XAML, projeção/Holyrics, sync manual/fallback, Android, Equipe ou main.
- Testes planejados: provider ausente; evidência ausente/incompleta; provider rejeitando ou lançando exceção; hash de vocal/playback divergente; sessão/produtor/versão/método cruzados; artefato divergente do fingerprint; evidência consistente aceita apenas para revisão; regressões atuais 14C preservadas.
- Limite de aceite: provider fake prova somente o contrato. 14C continua PARTIAL/BLOCKED para produção até existir trust provider real, extração acústica real e gravações autorizadas. Score acústico permanece 92/100.
- Ordem operacional: registrar este plano antes do código; implementar somente após este commit; executar CI consolidada; ler logs se falhar; atualizar os registros após resultado. Não prometer execução em background depois do fim da sessão.


## 10/12/2026 — 14C.1 implementado; CI integrada #3575 em andamento

- Implementação Principal: commit `bb53fa2f8c280f87addd181295154357715cbeb5` altera somente `VocalToInstrumentalAnchorMapper.cs`; introduz `AcousticAnchorPairEvidence`, identidade de sessão, producer/version/method, SHA-256 do áudio vocal e playback, SHA do artefato por evento e interface `IAcousticAnchorPairEvidenceTrustProvider`. A flag legada `IndependentlyExtracted` permanece por compatibilidade de construção, mas não autentica a origem. A sobrecarga legada sem provider falha fechada. Resultado continua MappedForReview e nunca aplica cues automaticamente.
- Testes Principal: commit `aa2e67bd79c13c913359f05c3712389b21ec3d6c` atualiza `tests/Lyravoxen.OfflineTests/Program.cs` e cobre provider ausente/rejeitado/lançando exceção, evidência ausente, sessão cruzada, hash vocal/playback divergente, fingerprint/artefato divergente, flag legada ignorada, monotonicidade, ambiguidade, escala, não extrapolação e preservação de SectionId/OccurrenceId/Layer.
- CI intermediária #3574 / run 48681503181 / commit `bb53fa2`: FAILED no teste offline antigo que ainda esperava mapeamento sem provider. Sync engine tests Windows/Ubuntu e Playwright passaram. Falha esperada da divisão entre commit de código e commit de testes; não ocultar.
- CI integrada #3575 / run 48681561011 / commit `aa2e67b`: cloud-worker-tests SUCCESS (inclui OfflineTests e C# static checks), Sync engine tests Windows SUCCESS, Sync engine tests Ubuntu SUCCESS, Playwright Remote Control/public form SUCCESS. Build Windows está em andamento; último passo observado: Build native adblock engine. Ainda não declarar CI completa nem artefatos publicados.
- Não há provider de confiança acústica de produção configurado. O provider dos testes é fixture; 14C.1 valida o contrato e o fail-closed, mas não prova origem acústica real. Continuam necessários trust anchor/produtor legítimo, gravações autorizadas e holdout independente. Score acústico permanece 92/100.
- Próxima ação: aguardar o run #3575 terminal; se falhar, obter log e corrigir a causa exata. Se SUCCESS, verificar os três artefatos Principal e registrar IDs/tamanhos/digests; depois preparar portagem seletiva Equipe conforme política de duas variantes, sem tocar layouts.
- HEAD funcional observado: `aa2e67bd79c13c913359f05c3712389b21ec3d6c`; estes commits documentais não alteram código nem devem disparar CI (paths-ignore Markdown).


## 10/12/2026 — CI #3575 fechada; Principal 14C.1 validada

- CI #3575 / run 48681561011 / commit de código `aa2e67bd79c13c913359f05c3712389b21ec3d6c`: COMPLETED / SUCCESS em todos os seis jobs: cloud-worker-tests, Sync engine tests Windows, Sync engine tests Ubuntu, Remote Control/public form Playwright, build Windows e Desktop UI smoke Principal/FlaUI.
- O job cloud-worker-tests aprovou OfflineTests e C# static checks; os dois jobs de Sync engine tests passaram; Playwright passou; build Windows passou com teste offline transacional, inferência Qwen3 local, compilação, cue timeline, empacotamento e verificação dos artefatos; FlaUI passou.
- Artefatos Principal verificados para o SHA `aa2e67b`:
  - Windows x64 ID `16473750128`, 88,269,047 bytes, SHA-256 `8f227cfa2afed3eb759860801124eb17efe9f175873cf51890f2ebe155df76d4`.
  - Portable ID `16473600018`, 88,266,358 bytes, SHA-256 `03ad5a53ee3de6d142203a4cefead427c25acf43828bae905d6f1bd68e5ce5f8`.
  - Installer ID `16471434902`, 62,730,368 bytes, SHA-256 `dd07d3ca548185bd96f338722c51a06b0460e35fa7b7a1e042a58dcab7514a48`.
  - Os três artefatos estavam não expirados na consulta, com validade até 11/03/2027 UTC.
- A CI intermediária #3574 permanece registrada como FAIL no teste offline antigo que não havia sido atualizado ainda; o commit seguinte #3575 validou o conjunto integrado e passou em todos os jobs.
- 14C.1: implementação e regressões automatizadas validadas na Principal. O resultado continua apenas MappedForReview, sem aplicação automática. O fake provider valida somente o contrato; não existe trust provider acústico de produção nem trust anchor de fornecedor provisionado. Não alegar extração acústica real ou aumento do score 92/100.
- Próxima ação aprovada pelo protocolo de duas variantes: preparar portagem seletiva do mapper e testes para `feature/ai-sync-equipe-right`, após ler AGENTS.md e os registros dessa branch; preservar o layout Equipe, não copiar XAML e não alterar main/Android/DeX.


## 10/12/2026 — portagem Equipe concluída; próximo sublote 14C.2

- Equipe `feature/ai-sync-equipe-right` recebeu portagem aditiva 14C.1 no commit `27d412a29b282fed450977d14334488ba41d2770`. CI #3576 / run 48683180299 terminou SUCCESS em seis jobs, incluindo sync tests Windows/Ubuntu, cloud, Playwright, build Windows e FlaUI Equipe.
- Artefatos Equipe #3576: installer ID `16473139149` (62,720,581 bytes; SHA-256 `62bbc0f701cd5f7c9056a996297c40ee449d2731bfc7a481a7daba470d2c2e23`); portable ID `16471574334` (88,249,132 bytes; SHA-256 `4f6d3ecc905d91008bc2f5cb52c1fab18af75c8e6c14b2a33e1129a06ae0299b`); Windows x64 ID `16471459685` (88,251,406 bytes; SHA-256 `11c0f489e2bc719b1eb21974faed5a2d11b5960a47cf33f61c0b531a73802102`). Não expirados na consulta.
- Equipe também corrigiu CS1628 no harness FlaUI; a nova execução #3576 validou o smoke test de janela. A falha #3560 foi encerrada com correção mínima e verificação positiva.
- Estado conjunto: 14C.1 agora está portado e CI-validado nas duas variantes. Principal #3575 / run 48681561011 / SHA `aa2e67b` SUCCESS; Equipe #3576 / run 48683180299 / SHA `27d412a` SUCCESS. Artefatos Windows, portable e installer foram publicados nas duas variantes.
- Limite científico: testes automatizados e provider fake validam o contrato, não sincronismo acústico real. Sem provider criptográfico de produção, trust anchor legítimo e gravações autorizadas/holdout, 14C permanece PARTIAL/BLOCKED para produção. Score acústico permanece 92/100.
- Próximo sublote 14C.2, pré-registrado para ambas as branches: acrescentar assinatura ECDSA verificável às evidências acústicas, com KeyId, assinatura sobre payload canônico, issued/expires, trust anchors explícitos, revogação e fail-closed. Testes usarão chaves efêmeras de fixture; nenhuma chave de teste será provisionada no host. A composição de produção continuará bloqueada até existir trust anchor legítimo.
- Arquivos planejados: `VocalToInstrumentalAnchorMapper.cs` em ambas as branches (campos assinados), novo `SignedAcousticAnchorPairEvidenceTrustProvider.cs`, testes nos respectivos projetos isolados, e atualização dos dois registros de continuidade em ambas as branches. Preservar engines ativas, layouts, player, scheduler, timeline/cues, projeção, sync manual/fallback, Android/APK/DeX e main.
- Antes do código 14C.2: atualizar os registros em ambas as branches com a intenção/arquivos/fora de escopo; depois implementar, executar CI consolidada nas duas variantes e verificar os seis artefatos novamente.


### Detalhamento técnico pré-código — 14C.2

- Estender `AcousticAnchorPairEvidence` com campos opcionais e retrocompatíveis: `SchemaVersion=1`, `KeyId`, `IssuedAtUtc`, `ExpiresAtUtc` e `SignatureBase64`. Os sete campos atuais de identidade/sessão/hash permanecem na mesma ordem.
- Criar `SignedAcousticAnchorPairEvidenceTrustProvider` (ECDSA P-256, chave pública SubjectPublicKeyInfo em Base64, SHA-256), com allowlist explícita de KeyId, lista de revogação, janela de validade UTC e descarte seguro das instâncias ECDsa.
- A assinatura cobre payload JSON canônico versionado, com ordem fixa de campos e hashes normalizados em lowercase; exclui apenas SignatureBase64. O payload inclui session, producer/version/method, hashes vocal/playback/evento, KeyId e issued/expires.
- Rejeitar schema desconhecido, campos obrigatórios vazios, hash inválido, chave ausente/revogada/desconhecida, assinatura Base64 inválida, assinatura adulterada, issued no futuro, expiry vencida ou intervalo de validade invertido. Exceções do provider mantêm o mapper fail-closed.
- Testes usarão uma chave ECDSA P-256 gerada em memória, descartada ao fim do teste. Cobrir assinatura válida, integração do mapper com todos os anchors assinados, payload adulterado, assinatura malformada, chave desconhecida, chave revogada, evidência futura e expirada. Nenhuma chave fixture será incluída no repositório nem no runtime do produto.
- O provider criptográfico será uma implementação disponível, mas não será instalado/composto como confiança de produção sem chave pública legítima do fornecedor, provisionada fora dos testes e validada pelo processo 14A.


## 10/12/2026 — 14C.2 ECDSA validado na Principal

- Commit `e63bdee41ab9bfa60af8882a46beb12c09a01ecf` adicionou `SignedAcousticAnchorPairEvidenceTrustProvider.cs`, campos assinados retrocompatíveis ao contrato, teste ECDSA e referência no OfflineTests.
- CI #3577 / run 48684599905: SUCCESS em todos os seis jobs (cloud-worker-tests, Sync engine Windows/Ubuntu, Playwright, build Windows e FlaUI Principal).
- Artefatos Principal SHA `e63bdee`: Windows x64 ID `16473157781`, 88,271,549 bytes, SHA-256 `25a9e61c9962b0c737f4d2073d03433efdf5a6a4f821e1b87ad302ad2e3414bf`; portable ID `16474460193`, 88,268,219 bytes, SHA-256 `31b90a2860e3a020fbdb53d632ab4a0bf72cec797aed3e4e2c79e45173053fcb`; installer ID `16473403442`, 62,721,850 bytes, SHA-256 `e1cd4d8561ecfd865e423a42062abbf92dd6afe838322f50da0d4c0d0c5527d4`. Todos não expirados; validade até 11/03/2027 UTC.
- Provider ECDSA valida assinatura SHA-256 sobre payload JSON canônico, KeyId allowlisted, revogação, schema version, issued/expires UTC, hashes e falha fechada. Testes usam chave P-256 efêmera; nenhuma chave fixture é persistida.
- Limite: provider está disponível como implementação, mas ainda não foi composto no host com trust anchor legítimo do fornecedor. 14C segue PARTIAL/BLOCKED para produção até provisionar chave legítima e validar eventos extraídos de gravações autorizadas. Score 92/100.
- Próximo trabalho: auditar a instrumentação já existente de hardware/benchmark antes de abrir 14D.1; não criar harness duplicado se os serviços existentes cobrirem a medição i5/Xeon.


## 10/12/2026 — pré-registro 14D.1: harness de medição física

- Auditoria concluída: `HardwareCapabilityService` já captura OS/arquitetura, `PROCESSOR_IDENTIFIER`, logical processors, AVX/SSE/FMA/F16C, orçamento GC, RAM física quando suportada e armazenamento; `LyricSyncBenchmarkService` já calcula mediana/P95/máximo de latência, WER/CER, precisão/cobertura e drift com duas anotações independentes + adjudicação; `BenchmarkCorpusManifestValidator` valida exatamente três gravações PT-BR com hashes de áudio/letra, consentimento/direitos e caminhos seguros.
- Lacuna confirmada: ainda não há snapshot unificado por execução que associe hardware, CPU time do processo, working set/peak, real-time factor, cold/warm, engine/version, worker version, SHA do modelo e SHA do áudio, nem export JSON/CSV dessa medição.
- Implementar `src/Lyravoxen.Desktop/Services/HardwareBenchmarkExecutionService.cs`: wrapper async de uma execução real com Stopwatch, Process.TotalProcessorTime, working set, memória gerenciada, HardwareCapabilityService e cálculo de real-time factor. Incluir validação de identificadores/hashes/duração e reportar perfil de hardware sem inferir compatibilidade não medida.
- O mesmo serviço exportará JSON e CSV com timestamp UTC, runId, cold/warm, engine/version, workerVersion, audio/model SHA-256, duração, elapsed, CPU time, CPU média normalizada pelos logical processors, working set atual/pico, memória gerenciada e HardwareCapabilityProfile.
- Testes cross-platform usarão operação controlada de curta duração e diretório temporário; validarão métricas finitas, RTF, campos obrigatórios, export JSON/CSV e rejeição de hash/duração inválidos. Esses testes validam o harness, não o desempenho de i5/Xeon.
- Integrar o serviço aos projetos de teste existentes sem substituir `LyricSyncBenchmarkService`, `HardwareCapabilityService` ou `BenchmarkCorpusManifestValidator`. Não inventar métricas de GPU/VRAM quando a plataforma não fornece API confiável.
- Arquivos planejados: novo `HardwareBenchmarkExecutionService.cs`; `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj` e `Program.cs` (Principal); `tests/PlaybackReferenceMapper.Tests/PlaybackReferenceMapper.Tests.csproj` e `Program.cs` (Equipe); atualizar `docs/14D_PHYSICAL_HARDWARE_MATRIX.md` na Equipe se ausente e os dois registros de continuidade em ambas as branches.
- Limites de aceite: nenhum número de i5/Xeon será publicado sem execução nos dispositivos físicos. CI hospedada prova somente build/testes do harness. Medições reais exigem Intel i5 de referência e Xeon da igreja, três repetições por condição e separação cold/warm conforme matriz 14D.
- Proteções: não tocar main, Android/APK/DeX, XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics ou sync manual/fallback.


## 11/12/2026 — 14D.1 harness enviado; correção CSV aguardando gate Windows

- Desenvolvimento Principal-first conforme protocolo salvo. Baseline: 14C.2 ECDSA em #3577 SUCCESS; #3578 Equipe SUCCESS.
- Commit Principal `3faaa7660acedd5492244cb2e669ee2891d90274` (`feat(benchmark): capture reproducible hardware execution metrics`) criou `HardwareBenchmarkExecutionService.cs`, ligou-o ao OfflineTests e acrescentou teste de métricas e export JSON/CSV.
- Run #3579 / `48686261795` FAILED exclusivamente por sintaxe no escape CSV na linha 132; Sync engine Windows/Ubuntu e Playwright passaram. Build e FlaUI foram skipped por dependência.
- Correção mínima em commit `a626488c0ed720c5b73ca3efe441902ddc3acacf` muda EscapeCsv para duplicar aspas internas segundo CSV convencional. Novo run #3581 / `48686459970` está em andamento na Principal.
- No #3581, quatro gates iniciais COMPLETED/SUCCESS: cloud-worker-tests (OfflineTests Linux, C# static checks, IA parity, asset integrity, WhisperX, Qwen3 manifest, Cloudflare Worker), Playwright (formulário e página móvel), Sync engine Windows, Sync engine Ubuntu.
- Build Windows iniciou; seleção Principal, ícone, splash e setup .NET passaram. `Run transactional offline tests on Windows` estava IN_PROGRESS na última consulta; Qwen3, Rust, publish, timeline, três artefatos e FlaUI ainda pendentes.
- Revisão encontrou duas ressalvas 14D.1: `PeakWorkingSet64` é pico de vida do processo, não pico isolado da inferência; `Process.GetCurrentProcess()` captura o host, não necessariamente worker subprocesso. Não rotular como métrica do motor externo sem PID correto; manter limitação explícita ou ampliar API aditiva.
- CSV: cabeçalho cobre parte do HardwareCapabilityProfile, mas ainda não exporta todos os campos SSE/SSE2/AVX512F/F16C e GC load, nem falha da consulta de memória física. Avaliar expansão 14D.1.1 após #3581.
- Equipe recebeu commit `722e97fd54c3eab25defe19c8a21f152fcd7a8a8` de 14D.1 anteriormente, mas protocolo vigente é Principal-first; não enviar novas alterações à Equipe até a Principal fechar o pacote e a portagem seletiva ser revista.
- Score acústico permanece 92/100. Harness e CI não medem desempenho físico i5/Xeon nem sincronismo acústico real. Hardware exige três execuções cold e três warm por condição/dispositivo com CPU/ISA/RAM, SHA áudio/modelo/worker, latência/RTF/CPU/RAM.
- Para 14E/14F faltam três gravações PT-BR autorizadas, consentimento/licença, vocal/playback stems e hashes, duas anotações independentes e adjudicação/holdout.
- Gates externos: 14A trust anchor oficial de fornecedor; 14B adapter elegível e gravações autorizadas; 14C proveniência acústica real de sessão e correspondência vocal→instrumental; 14D benchmark físico i5/Xeon; 14E corpus autorizado/adjudicado; 14F E2E com aceite humano e Holyrics. Fixtures/builds não provam sincronismo real.
- Automação `Lyravoxen — avanço noturno` reativada: oito execuções horárias de 04h a 11h no fuso America/Maceio. É agendada, não contínua entre execuções. Prompt mantém Principal-first, lotes 04.3–04.6/14A–14F, sem main/merge.
- Próxima ação: acompanhar #3581 até terminal; se Windows OfflineTests falhar, obter log e corrigir causa exata; se passar, acompanhar Qwen3, Rust, build, timeline, artefatos e FlaUI. Após fechar, atualizar matriz 14D e os dois registros em commit documental consolidado.


## 10/12/2026 — 14D.1 harness: falhas de integração corrigidas, CI seguinte pendente

- 14D.1 foi adicionado nas duas branches: novo `HardwareBenchmarkExecutionService.cs`, snapshot com perfil de hardware + CPU time + working set/pico + memória gerenciada + RTF, cold/warm, engine/worker version e hashes de áudio/modelo, export JSON/CSV. Testes usam operação curta controlada; não representam medição física i5/Xeon.
- CI inicial Principal #3579 / SHA `3faaa76`: cloud-worker-tests falhou por escape CSV com literal C# inválido; sync tests Windows/Ubuntu e Playwright passaram; build/UI foram skipped.
- CI inicial Equipe #3580 / SHA `722e97f`: sync tests Windows/Ubuntu falharam pelo mesmo erro de sintaxe CSV; cloud e Playwright passaram; build/UI foram skipped.
- Correção #3581 Principal / SHA `16b14e9` e #3582 Equipe / SHA `5db8e92`: escape CSV agora dobra aspas corretamente e o teste usa campo com vírgula para validar quoting. Sync tests Windows/Ubuntu e cloud passaram nas duas variantes. #3582 build falhou por falta de `using System.IO` no serviço compilado pelo projeto desktop (ImplicitUsings desativado); FlaUI foi skipped. #3581 ainda estava com build em andamento na última consulta.
- Correção adicional #3583 Principal / SHA `932d9bf` e #3584 Equipe / SHA `22c7bd2`: adiciona import explícito `System.IO` no serviço de benchmark. CI #3583 estava pending e #3584 in_progress na última consulta. Não declarar 14D.1 validado até ambos passarem build e FlaUI.
- Nenhuma falha foi ocultada: o harness permanece experimental e sem integração ao motor de sincronismo ativo. Não usar resultados de CI como medição física. A medição i5/Xeon exige executar o harness nos dispositivos reais, com três repetições cold/warm e corpus autorizado.


## 11/12/2026 — 14D.1 benchmark harness e limpeza pós-CI #3585
- CI Principal #3585 / run 48687238431 / SHA 932d9bf041d5c722a0e53f45f6ee9d30ad2bc462: COMPLETED / SUCCESS em seis jobs: cloud-worker-tests, sync Windows, sync Ubuntu, Playwright, build Windows e Desktop UI smoke test (FlaUI). Build publicou e verificou os três artefatos Windows.
- Lote 14D.1: harness HardwareBenchmarkExecutionService implementado antes deste checkpoint, com captura de duração/RTF, CPU do processo atual, working set, memória gerenciada, perfil de hardware, hashes e exportação JSON/CSV; testes OfflineTests validaram exportação e rejeição de hash inválido/tipo de execução inválido. CI #3585 compilou e executou o teste offline.
- Revisão detectou import System.IO duplicado no arquivo do harness. Removido e ordenados imports no commit dba26f9386afef84446255b7ca7fa8d5d5058f8e (Principal). CI correspondente ainda precisa ser consultada; não marcar a limpeza como validada antes do resultado terminal.
- Limitação registrada em docs/14D_PHYSICAL_HARDWARE_MATRIX.md: PeakWorkingSet64 representa pico desde o início do processo, não pico da inferência; CPU/memória são do processo Lyravoxen, não de worker externo; memória gerenciada é snapshot instantâneo. Não chamar de medição por worker/inferência sem amostragem e PID do processo-alvo.
- Nenhum teste físico em i5/Xeon foi executado. Nenhuma evidência acústica real foi criada. Score acústico permanece 92/100.
- Próxima ação: aguardar CI do commit dba26f9, corrigir apenas falhas comprovadas, depois avançar para a próxima unidade do roadmap na Principal. Não iniciar push concorrente na mesma branch. Manter 14A–14F com os bloqueios de autoridade de trust, engine acústica elegível, gravações autorizadas, corpus adjudicado e aceite humano.


## 11/12/2026 — achado de integridade criptográfica no 14C.2 (a corrigir)
- Revisão do `VocalToInstrumentalAnchorMapper` e `SignedAcousticAnchorPairEvidenceTrustProvider` identificou que a assinatura cobre o hash do artefato, mas o mapper consome IDs, tempos e scores recebidos separadamente sem comparar esses valores com o conteúdo assinado. Assim, uma alteração dos campos do anchor mantendo o mesmo artefato/hash assinado pode passar pela verificação atual.
- Correção planejada: incluir no payload assinado os campos efetivamente usados pelo mapper (IDs de evento, timestamps de origem/destino, fingerprint e scores usados nos gates) e comparar exatamente antes do mapeamento. Adicionar testes de adulteração isolada de cada campo, preservando o caso positivo.
- Achado documentado em `docs/14C_VOCAL_TO_INSTRUMENTAL_TRANSFER.md`. Não corrigido ainda; não alegar que 14C está seguro/fechado. Próxima tarefa após CI #3587: implementar 14C.2 em commit consolidado Principal, executar CI terminal e somente então seguir.


## 11/12/2026 — aceleração contínua e fila pré-registrada 14C.3–14F.1

- Pedido explícito do usuário: consultar e aplicar o comando de aceleração já registrado no repositório; pré-registrar o máximo de lotes possíveis para reduzir interrupções e retomar automaticamente após cada CI, sem exigir nova ordem dentro da sessão.
- Protocolo confirmado em RETOMADA_ATUAL.md (regra de continuidade máxima, linhas 3780–3787) e docs/COMANDO_RETOMADA_LYRAVOXEN_IA_OFFLINE_ONLINE.md (seção “Continuidade máxima automática por rodada de conversa”). A regra exige continuar auditoria e preparação enquanto CI roda, corrigir falhas, avançar após SUCCESS e não encerrar só porque um lote/CI terminou.
- Novo plano detalhado pré-registrado: docs/ACCELERACAO_CONTINUA_LOTES_14C3_14F1_2026-12-11.md. Fila: 14C.3 produtor de eventos acústicos a partir de cromagrama; 14C.4 ponte autenticada para o mapper; 14B.1 benchmark comparativo PT-BR shadow-only; 14D.1.1 precisão do harness de hardware/worker; 14E.1 pacote de corpus/anotações/holdout; 14A.2 composição de confiança fail-closed; 14F.1 gate E2E.
- Estado de partida: commit funcional 1ebf89f829db546aabc6bcd795ca862be383a325, CI #3594/run 48691681010. Na última leitura, cloud-worker-tests, sync Windows, sync Ubuntu e Playwright estavam SUCCESS; job build estava IN_PROGRESS. Não declarar CI terminal até verificar run e artefatos.
- A correção em 1ebf89f ajusta o fixture de escala local para atualizar também o TargetTimeSeconds da evidência assinada, permitindo que o teste avalie a regra de escala em vez de ser bloqueado antes por divergência de assinatura.
- A fila é pré-registro de trabalho, não workflow autônomo: windows-build.yml ignora Markdown no push; documentação não dispara CI nem executa código. Concorrência por branch usa cancel-in-progress=false e permite uma execução ativa e uma pendente; não empilhar pushes de código.
- Decisão vigente do usuário: IA geral offline retirada do escopo. Não desenvolver novos modelos/runtimes offline para IA geral. Preservar testes offline, validadores, arquivos de áudio locais e componentes de sincronismo existentes até prova e autorização de mudança.
- Sequência operacional: finalizar #3594; corrigir se falhar; após SUCCESS iniciar 14C.3 e 14C.4; preparar 14B.1/14D.1.1/14E.1 em paralelo sem push; executar 14A.2 somente fail-closed até existir trust anchor real; 14F.1 depois dos gates. Principal-first; Equipe só recebe portagem seletiva após pacote Principal verde.
- Bloqueios reais: gravações PT-BR autorizadas com vocal/playback, duas anotações independentes e adjudicação/holdout; trust anchor/manifesto legítimos de fornecedor; credenciais/endpoints de engines quando necessários; hardware i5/Xeon e palco/Holyrics. Score acústico permanece 92/100.


## 11/12/2026 — estado operacional 14C.3

- Comando permanente de continuidade consultado e aplicado. Não solicitar novo comando entre lotes enquanto houver trabalho útil e seguro na sessão.
- CI #3594 / run 48691681010 / SHA 1ebf89f829db546aabc6bcd795ca862be383a325: COMPLETED / SUCCESS em seis jobs, incluindo FlaUI. Build Windows e verificação dos três artefatos passaram.
- Lote atual: 14C.3 — produtor diagnóstico de eventos acústicos com proveniência de vocal/playback, em feature/ai-sync-original-left.
- Escopo: adicionar serviço isolado que calcule SHA-256 dos dois arquivos antes/depois da extração, produza IDs/timestamps/métricas determinísticas e hash canônico dos campos consumidos; falhar fechado em mutação/áudio inválido/ambiguidade. Não assinar evidência nem criar chave; assinatura externa confiável é gate separado.
- Proteções: sem WordCue, autoapply, projeção, player, scheduler, timeline ativa, XAML/layout, sync manual/fallback, Android/APK/DeX, Equipe paralela, main ou merge. Manter NeedsReview.
- Arquivos previstos: novo serviço em src/Lyravoxen.Desktop/Services/, inclusão explícita no csproj de OfflineTests e testes isolados em Program.cs; atualizar docs 14C, plano de aceleração e memória após validação.
- #3594 sucesso não significa sincronismo acústico real. Score permanece 92/100; corpus autorizado PT-BR, duas anotações independentes/adjudicação/holdout e trust anchor legítimo continuam pendentes.
- Próxima ação: implementar 14C.3, executar testes, revisar diff e disparar CI; após terminal SUCCESS avançar 14C.4.


## 11/12/2026 — 14C.3 implementado; CI #3600 pendente
- CI #3594 / run 48691681010 foi verificada terminal SUCCESS nos seis jobs, incluindo FlaUI e build Windows/artefatos.
- Implementação inicial 14C.3 enviada à Principal. Serviço novo: `AcousticAnchorCandidateProducer.cs`; inclusão no OfflineTests csproj; novos testes em Program.cs para eventos/IDs/fingerprints/hash canônico, determinismo, sessão, hash inválido e silêncio.
- Commits: `ee2639c`, `5d18ed2`, `8393883`, `7deccad`, `458f80b`, `52ad257`. CI #3600 / run 48692971840 para SHA `52ad257b4e9f6cd99edccf99e6ba4a55bd90ce62` estava PENDING; aguardar jobs e logs antes de novo push de código.
- Revisão pendente 14C.3: expor JSON canônico do artefato para assinatura por host externo; limitar sessão e quantidade de segmentos. Preparar sem push enquanto CI ativa.
- Não considerar 14C.3 validado até CI terminal verde. Não assina, não cria cues, não promove nem projeta. Score acústico 92/100; dados reais autorizados e anotação independente seguem pendentes.


## Auditoria paralela durante CI #3595/#3600 (11/12/2026)
- 14B.1: os componentes encontrados são WhisperX local-only (ambiente HF offline e modelo local), Qwen3-ASR offline-only, mVocalToolkit via serviço loopback e TurboLyricsAlignmentParser (parser, não engine/endpoint). Não há adapter de engine de canto online pronto para benchmark real nesta auditoria. Manter o harness shadow-only; não inventar endpoint/credencial nem adicionar runtime offline à IA geral. Próximo passo é normalizar capacidades/saídas dos adapters existentes e registrar bloqueio para benchmark real até existir endpoint autorizado ou gravação anotada.
- 14D.1.1: HardwareBenchmarkExecutionService mede o processo host atual. WorkingSet/PeakWorkingSet pertencem ao host; PeakWorkingSet é pico de vida do processo, e ManagedMemory é snapshot GC. Não há PID/telemetria amostrada do worker. CSV ainda omite SSE/SSE2/AVX512F/F16C, GC MemoryLoad/HighMemoryLoadThreshold e PhysicalMemoryFailureReason, embora parte exista no perfil serializado JSON. A extensão deve separar explicitamente métricas host e worker e nunca renomear pico de vida como pico da inferência.
- 14E.1: AuthorizedSingingCorpusManifestValidator já valida PT-BR, mínimo de três músicas distintas, partições train/calibration/holdout, hashes de vocal/instrumental/letra/anotações, consentimento/direitos, duas anotações independentes + uma adjudicação, paths seguros, symlinks, duplicidade de paths/conteúdo e leakage de música entre splits. Não duplicar o validador; auditar extensão de duração/formato/identidade do arranjo e schema verificável de anotações. Corpus real permanece privado e ausente.
- CI de código: #3595 / run 48692907264 / SHA ee2639c está in_progress no build Windows, com cloud, Playwright e sync Windows/Ubuntu SUCCESS; teste offline transacional em andamento. #3596–#3599 foram canceladas pela concorrência de pushes sucessivos. #3600 / run 48692971840 / SHA 52ad257 está PENDING aguardando o grupo de concorrência; esta é a validação que contém o conjunto final de serviço + csproj + testes. Não enviar novos commits de código até #3595 e #3600 ficarem terminais.


### Revisão de dependências 14C.3 antes do resultado da CI
- A inspeção do `Lyravoxen.OfflineTests.csproj` mostrou que o projeto de testes ainda não inclui `TemporalChromaFrame`, `ChromaSubsequenceAligner`, `PlaybackReferenceMapper` e `PlaybackReferenceAlignmentService`; portanto, a compilação de testes do #3600 provavelmente exigirá inclusão explícita desses quatro arquivos.
- O novo serviço também chama diretamente `LocalAudioFingerprintService`, que depende de NAudio e modelos Desktop não ligados ao projeto OfflineTests. A correção preparada é injetar um delegate de extração temporal em `ProduceFromAudioFiles`, permitindo ao host Desktop passar `LocalAudioFingerprintService.ExtractTemporalChromaFrames` e aos testes fornecer frames controlados, sem adicionar dependência WPF/NAudio à suíte cross-platform.
- Não aplicar enquanto #3595/#3600 estiverem ativos. Após o resultado terminal, fazer a correção mínima, adicionar teste de hashes reais dos arquivos e detecção de mutação durante o delegate, atualizar docs e disparar uma única CI consolidada.

- Compatibilidade com o mapper: a revisão do contrato 14C.2 confirma que `AcousticAnchorPair.FingerprintSha256` deve ser igual ao `EvidenceArtifactSha256` assinado. O hash por frame hoje produzido deve ser nomeado separadamente como `FeatureFingerprintSha256`; o candidato final deve expor `FingerprintSha256 = EvidenceArtifactSha256`, sem circularidade no payload canônico. Expor também o JSON canônico exato (bytes UTF-8 usados no SHA-256) para assinatura externa. Ajustar após #3595/#3600 terminal.


## CI #3595 — diagnóstico e correção pendente após build
- CI #3595 / run 48692907264 / SHA `ee2639c8409081d29e21389c4a41bb7b382dd7eb`: cloud-worker-tests, Playwright, sync Windows e sync Ubuntu SUCCESS; build Windows FAILED; FlaUI SKIPPED. Offline tests transacionais e Qwen3 chat inference concluíram SUCCESS antes do build.
- Causa raiz no build: `AcousticAnchorCandidateProducer.cs` sem `using System.IO;` (File, IOException, InvalidDataException, FileStream, FileMode, FileAccess, FileShare, FileOptions não resolvidos) e serialização de fingerprint com propriedades anônimas duplicadas (CS0833).
- Correção parcial já presente no SHA mais recente `52ad257`: agrupa features em objetos `source` e `target`, e corrige cálculo de hash de arquivo para não aplicar SHA-256 duas vezes. A importação explícita `System.IO` ainda precisa ser adicionada.
- CI #3600 / run 48692971840 / SHA `52ad257b4e9f6cd99edccf99e6ba4a55bd90ce62` está IN_PROGRESS com sync Ubuntu/Windows, Playwright e cloud-worker-tests executando. Aguardar terminal; não enviar push de código durante esta execução.
- Próximo pacote corretivo consolidado: import explícito `System.IO`; injeção de extractor temporal no serviço para evitar dependência NAudio/Desktop no projeto de testes; links explícitos de `ChromaSubsequenceAligner.cs`, `PlaybackReferenceMapper.cs` e `PlaybackReferenceAlignmentService.cs` no OfflineTests; payload JSON canônico exposto; `FeatureFingerprintSha256` separado e `FingerprintSha256` igual ao hash do artefato conforme contrato do mapper. Testar hash real e mutação durante extração.


## CI #3600 — falha localizada na suíte OfflineTests
- CI #3600 / run 48692971840 / SHA `52ad257b4e9f6cd99edccf99e6ba4a55bd90ce62`: sync Ubuntu SUCCESS; cloud-worker-tests FAILED na etapa `Test offline media service`; sync Windows e Playwright ainda estavam em execução na última leitura. Build/FlaUI ainda aguardam dependências do workflow.
- Log do cloud-worker-tests confirmou somente dependências de compilação ausentes no projeto OfflineTests: `PlaybackReferenceSegmentDiagnostic`, `VocalReferenceSegment` e `TemporalChromaFrame` não encontrados, pois os arquivos `PlaybackReferenceAlignmentService.cs`, `ChromaSubsequenceAligner.cs` e `PlaybackReferenceMapper.cs` não estão ligados no csproj.
- Causa raiz confirmada, não inferida: incluir os três arquivos de serviço/contratos explicitamente no OfflineTests csproj. Também aplicar a correção preparada de injetar o extractor temporal para evitar referência Desktop/NAudio não disponível nessa suíte; adicionar `using System.IO;` explícito no serviço.
- Aguardando conclusão terminal do #3600 para consolidar a correção num único push. Preservar os resultados já SUCCESS; não cancelar nem empilhar código.


## 11/12/2026 — correção consolidada 14C.3 enviada; validação em andamento
- CI #3600 / run 48692971840 / SHA `52ad257`: COMPLETED / FAILURE. Sync Ubuntu, sync Windows e Playwright SUCCESS; cloud-worker-tests falhou somente por referências de tipos não ligadas no csproj OfflineTests (`TemporalChromaFrame`, `VocalReferenceSegment`, `PlaybackReferenceSegmentDiagnostic`). Build/FlaUI foram skipped por dependência do cloud gate.
- Correção consolidada iniciada com commits `0230fc2`, `5fd630d`, `8cd5f92`: serviço agora injeta o extrator temporal, inclui `System.IO`, disponibiliza JSON canônico exato, separa `FeatureFingerprintSha256` e faz `FingerprintSha256` corresponder ao hash do artefato; OfflineTests liga explicitamente ChromaSubsequenceAligner, PlaybackReferenceMapper e PlaybackReferenceAlignmentService; testes cobrem hashes reais dos arquivos e mutação durante extração.
- CI #3601 / run 48693647708 / SHA `0230fc24d31294c993c191bdc03bb16f41a12519`: IN_PROGRESS; primeira etapa de serviço e jobs de sync/cloud estão executando. CI #3602 foi CANCELLED por concorrência; CI #3603 / run 48693658880 / SHA `8cd5f92ad8295c108121e44ffaec2f8b7fd60555` está PENDING e contém o conjunto final serviço + csproj + testes. Não enviar outro push de código até #3601/#3603 terminais.
- Não marcar 14C.3 como concluído até #3603 verde e revisão dos testes; depois prosseguir 14C.4.


## CI #3601 — validação intermediária do serviço isolado
- CI #3601 / run 48693647708 / SHA `0230fc24d31294c993c191bdc03bb16f41a12519`: sync Ubuntu SUCCESS; cloud-worker-tests FAILED porque esta execução foi disparada pelo commit intermediário do serviço antes do commit do csproj; log confirma os mesmos tipos ainda não ligados (`TemporalChromaFrame`, `VocalReferenceSegment`, `PlaybackReferenceSegmentDiagnostic`). Sync Windows e Playwright ainda estavam em andamento na última consulta.
- A correção do csproj está no commit subsequente `5fd630d`; a validação completa com csproj + testes está no #3603 / run 48693658880, pendente. Não tratar #3601 como teste do pacote completo e não enviar novos pushes de código.


## CI #3603 — testes de contrato 14C.3 aprovados; build em andamento
- CI #3603 / run 48693658880 / SHA `8cd5f92ad8295c108121e44ffaec2f8b7fd60555`: cloud-worker-tests SUCCESS; sync engine Ubuntu SUCCESS; sync engine Windows SUCCESS; Playwright SUCCESS. Job build iniciou; FlaUI ainda depende do build.
- Log cloud confirmou explicitamente PASS para: quatro eventos monotônicos review-only; fingerprint e hash canônico; determinismo; sessão vinculada ao hash; SHA-256 exato dos arquivos vocal/playback; bloqueio por mutação durante extração; rejeição de hash inválido; abstenção em cromagrama silencioso.
- 14C.3 ainda não é terminal até build Windows, publicação/verificação de artefatos e FlaUI SUCCESS. Não enviar novo código enquanto build/FlaUI estiverem ativos.


### Preparação técnica 14C.4 — ponte de evidência assinada
- A ponte consumirá `AcousticAnchorCandidateProductionResult` e uma coleção de `AcousticAnchorPairEvidence` assinada por host externo. Antes do mapper, recalcular SHA-256 de `EvidenceArtifactJson` em UTF-8 e exigir igualdade exata com `EvidenceArtifactSha256`.
- Exigir correspondência 1:1, sem duplicatas, entre cada candidato e a evidência assinada: SessionId, ProducerId/Version, MethodId, hashes vocal/playback, SourceEventId, TargetEventId, timestamps, similarity, margin e fingerprint. Para compatibilidade com o contrato 14C.2, `FingerprintSha256` e `EvidenceArtifactSha256` devem ser iguais ao hash do artefato; `FeatureFingerprintSha256` permanece no conteúdo canônico como fingerprint de sinal.
- A ponte não assina e não possui chave privada. Só aceita evidências assinadas pelo signer externo e verificadas por `IAcousticAnchorPairEvidenceTrustProvider`; chamar o mapper existente sem bypass. Resultado permitido: `MappedForReview`, `RequiresHumanReview=true`, `CanApplyAutomatically=false`.
- Casos negativos: artefato alterado, JSON/hash divergente, evidência faltante/excedente, replay de sessão, arquivo vocal/playback trocado, IDs/tempos/scores adulterados, fingerprint divergente, assinatura inválida/expirada/chave desconhecida/revogada e provider ausente/exception. Qualquer falha resulta BLOCKED sem WordCue aplicado.


## 11/12/2026 — CI #3605 e #3606
- #3605 / run 48698941558 / commit 7fd0c72: SUCCESS 6/6, incluindo Windows build, três artefatos e FlaUI Principal. 14C.4 byte-integrity/1:1 contract, 14D.1.1 worker telemetry contract e 14F incremental-session contract passaram nos testes.
- #3606 / run 48699904166 / commit 6ad51c9: SUCCESS 6/6. Portagem 14B.2 DTW cromático passou sync Windows/Ubuntu, cloud worker, Playwright, build e FlaUI. Artefatos: x64 16481860670, installer 16481816140, portable 16480976814.
- 14E/14A cloud contracts passaram: direitos/consentimento, hashes, anotação independente/adjudicação, splits sem vazamento; assinatura, hashes, expiração, revogação, chaves desconhecidas e fail-closed.
- 14B.1: resumo multi-engine preparado para comparar WhisperX e mVocalToolkit com mesma referência adjudicada; commit pendente da CI seguinte.
- 14D.1.1 é API contratual opcional: PID precisa ser fornecido pelo chamador e worker estar vivo na amostragem; integração em execução real ainda pendente.
- 14F é contrato/teste portado, não pipeline E2E completo. 14F.1 permanece gate posterior.
- Branch exclusiva feature/ai-sync-original-left. Main, Equipe, Android/APK/DeX, layouts, player, scheduler e projeção não foram alterados.
- Score 92/100 preservado; não declarar sincronismo real sem corpus autorizado, holdout, trust anchor de fornecedor, hardware físico e playback/Holyrics.


## 11/12/2026 — #3607 e #3608
- #3607 / run 48700837126 / commit 58a237b: core tests e build Windows passaram; multi-engine 14B.1 testou resumo comparativo shadow-only. Artefatos: x64/portable/installer a verificar no run summary.
- #3608 / run 48701674488 / commit 6f6d5be: sync Windows/Ubuntu, cloud worker e Playwright SUCCESS. Build Windows falhou em dois nomes de exceção por falta de `using System.IO` no novo orquestrador 14F.1; correção preparada, FlaUI skipped. Próximo commit adiciona somente import e atualiza o registro.
- 14F.1 contrato E2E vocal→playback passou nos sync tests, mas a integração com UI/worker real ainda depende de caller e corpus autorizado.
- Manter 14B.2 candidate-only; 14B.1 shadow-only; 14C.4 NeedsReview; sem projeção automática.


## 11/12/2026 — #3611 diagnóstico 14F.1
- #3611 / run 48703476695 / commit 79da2e6: cloud, sync Windows/Ubuntu e Playwright SUCCESS; build Windows chegou ao teste de timeline e falhou corretamente por ambiguidade sintética (`subsequence_candidates_too_close`).
- A sessão foi Abstained em 3/4; o gate não publicou mapa ambíguo. Fixture one-hot tinha janelas vizinhas cromaticamente próximas. Próxima correção usa vetores determinísticos densos para produzir ocorrência única; thresholds permanecem.
- 14D.1.1 métricas do processo WhisperX preparadas, ainda não commitadas/CI-validated.


# 11/12/2026 — rodada a partir da CI #3612
- Última CI do checkpoint: #3612 / run 48704143994 / commit `861742034b515926a2c38fdbe84397038b059408`, branch `feature/ai-sync-original-left`, COMPLETED/SUCCESS com 6/6 jobs: Playwright, Sync Windows, Sync Ubuntu, Cloud Worker, build Windows e FlaUI Principal.
- Commit #3612 alterou fixture de `VocalPlaybackIncrementalSessionOrchestratorTests` para vetores cromáticos determinísticos densos e não periódicos. Não reduziu thresholds. O contrato incremental passou; não prova áudio real.
- 14D.1.1: serviço na Principal já expõe PID, CPU delta, working set e pico do worker via provider opcional; esse provider ainda depende do caller real e a captura é pontual antes/depois, não amostragem contínua. O pico é PeakWorkingSet do processo desde sua criação, não pico isolado da inferência. ManagedMemory é snapshot GC.
- Commit #3613 / run 48705535972 / SHA `7e152a754fbb2e1e630c723175fb1b3a8274ca79`: reforçou testes para exigir PID, CPU delta, working set atual/pico do worker quando vivo. Sync Windows/Ubuntu, Cloud Worker e Playwright SUCCESS; job build Windows em andamento na última leitura, iniciado pelos testes Offline transacionais. FlaUI e artefatos aguardam build.
- Commit #3614 / run 48705602608 / SHA `71a21862a87b498b23f0929b64c8bcce95e5595a`: amplia assertions para confirmar colunas CSV PID/CPU/working-set/availability do worker. Run pendente atrás da #3613 por serialização do workflow; não declarar sucesso antes de terminal.
- Fila sequencial ativa no GitHub Actions. Não enviar outro commit de código na Principal até #3613 concluir; depois validar #3614 e corrigir somente a partir de logs.
- Score acústico oficial permanece 92/100. CI, contrato e fixtures sintéticas não alteram score. Continuam pendentes corpus cantado PT-BR autorizado, duas anotações e adjudicação, holdout por música, trust anchor legítimo de fornecedor, chamada do worker/UI real, execução física i5/Xeon e aceitação playback/Holyrics.
- Restrições mantidas: não alterar `main`, sem merge, sem Android/APK/DeX, sem XAML/layout, player, scheduler, timeline/cues ativos, projeção/Holyrics, sync manual ou fallback. Preservar Principal e Equipe como branches independentes.


## 11/12/2026 — plano de conclusão enxuto (meta do usuário: 5–6 horas)
- Pedido do usuário: rejeita a estimativa anterior de 60–120 horas; define meta de 5–6 horas para concluir a entrega funcional. Reconhece trabalhos e testes anteriores; não reconstruir nem repetir fases já validadas. Registrar a meta como janela-alvo, não promessa infundada.
- Correção de rumo: a estimativa 60–120h foi retirada por superdimensionar gates externos como se fossem reconstrução do produto. Prioridade é integrar e fechar o caminho funcional mínimo usando componentes existentes.
- Evidência: CI #3613 / run 48705535972 / SHA 7e152a7 terminou SUCCESS 6/6, incluindo build Windows, OfflineTests, Qwen3 offline inference, Rust/native AdBlock, três artefatos Principal e FlaUI. Artefatos: x64 16482218623, portable 16482528140, installer 16483922615.
- Falha isolada #3614: run 48705602608 / SHA 71a2186 falhou somente na assertion do CSV por string de aspas excessivamente escapada; worker PID/CPU/memória passou. Correção mínima aplicada no commit a728784 (uma linha de teste), CI #3615 / run 48706888085 em execução. Não alterar serviço/runtime para corrigir assertion de formatação.
- Tecnologia já disponível: WhisperX forced alignment, mVocalToolkit adapter/client/parser, Qwen3-ASR worker, Whisper.NET, FFmpeg, librosa/DTW/chroma, vocal separation e pipeline de avaliação; FlaUI, Playwright, OfflineTests e runners Windows/Ubuntu já estão no workflow. Não trocar engines nem refazer parsers/aligners existentes.
- Skills/agentes: memória anterior cita perfis locais audio-sync-evaluation, device-farm-testing, ci-failure-triage e tool-and-model-audit; não estão presentes como skills instaladas nesta sessão. O documento docs/ACCELERATED_TESTING_AI_SKILLS_ROADMAP.md não foi encontrado no branch atual. Não afirmar que agentes externos foram acionados; usar os papéis como checklists.
- VMs: windows-latest e ubuntu-24.04 do GitHub Actions já são runners virtualizados e cobrem build/testes automatizados. Não simulam fielmente Intel i5/Xeon, áudio de hardware ou saída Holyrics; teste físico só quando necessário para esses critérios.
- Plano comprimido 5–6h: (1) até 30 min: terminar #3615 e inspecionar artefatos; (2) 90 min: ligar orquestrador 14F.1 ao caller/worker existente e fornecer PID/proveniência reais, com diff mínimo; (3) 60 min: smoke integrado com WhisperX/mVocalToolkit e fontes de teste autorizadas já disponíveis; (4) 60 min: validar Principal e Equipe nos runners existentes e corrigir apenas falhas reproduzíveis; (5) 60–90 min: gerar/verificar quatro entregáveis Windows (Principal/Equipe instalável/portable), FlaUI/Playwright e documentar somente os testes manuais externos restantes.
- Regra de corte: não adicionar engine, modelo, framework de testes, pesquisa especulativa ou redesign; não repetir testes verdes. Dependência de trust anchor, corpus privado, hardware físico ou aceite Holyrics deve ser descrita como dependência externa específica, não convertida em horas de desenvolvimento.
- Escopo protegido: não alterar main, não fazer merge, preservar Principal/Equipe e layouts; sem Android/APK/DeX, player, scheduler, timeline/cues ativos, projeção/Holyrics, sincronismo manual ou fallback.
- Próximo passo: aguardar #3615. Se SUCCESS, voltar à integração real 14F.1, localizar caller WhisperX/Qwen3 e worker process handle, fazer o menor patch end-to-end. Se falhar, corrigir somente a causa do log.

## 11/12/2026 — atualização após #3613/#3614 e auditoria de reuso
- #3613 / run 48705535972 / SHA 7e152a7: COMPLETED/SUCCESS 6/6. Windows build, OfflineTests, Qwen3 offline inference, Rust/native AdBlock, verificação de assets, timeline, publicação dos três artefatos e FlaUI Principal passaram. Artefatos Principal x64 16482218623, portable 16482528140, installer 16483922615.
- #3614 / run 48705602608 / SHA 71a2186: FAILURE apenas no assert de CSV; log: worker PID/CPU delta/memória passou, falha na asserção de cabeçalhos CSV por aspas escapadas em excesso. Não é falha do serviço/worker.
- #3615 / run 48706888085 / SHA a728784: correção de uma linha no teste de aspas CSV. Sync Windows/Ubuntu, Cloud Worker e Playwright SUCCESS; build Windows ativo. OfflineTests passou; Qwen3 offline inference em execução na última consulta. Aguardar terminal e FlaUI.
- Auditoria de reuso encontrou amostragem de processo já implementada em tools/whisperx-aligner/run_validation_batch.py: psutil, processo raiz + descendentes, CPU amostrada, RSS máximo observado, sampling interval e sampling_error_count. Lotes históricos 61–63 e CI #2321/#2322/#2324 já validaram a base. Não duplicar amostrador C#; 14D.1.1 atual é contrato opcional e não deve consumir mais tempo depois do #3615.
- Auditoria 14F: LocalAudioFingerprintService.ExtractTemporalChromaFrames já extrai TemporalChromaFrame com timestamps reais; VocalPlaybackIncrementalSessionOrchestrator aceita extractor injetado, valida binding/proveniência e produz mapa candidate-only NeedsReview. MainWindow.AiStudioWorkspace já tem seleção de vocal stem, mVocalToolkit e Turbo-Lyrics; a lacuna objetiva é ligar playback source + segmentos de letra + extractor/orchestrator ao fluxo existente, sem novo motor, sem gerar cues nem projetar automaticamente.
- Histórico para não repetir: CI #2331/#2332 e #3346/#3347 foram aprovadas; #3605/#3606 também passaram com artefatos; #3613 agora passou. Essas entregas comprovam builds e contratos, mas o histórico também registra que playback/YouTube/Holyrics reais já divergiram em teste anterior e que corpus/aceite acústico real continuou pendente. Portanto, reutilizar tudo e não declarar qualidade acústica por build verde.
- Plano ativo: meta de 5–6 horas solicitada pelo usuário, com timebox e corte de escopo em docs/PLANO_CONCLUSAO_ACELERADO_5_6H.md. Não repetir 14D; fechar #3615; concentrar o trabalho em integração runtime mínima 14F.1; validar ambos os layouts e pacotes; dependências físicas externas devem ser isoladas como NOT VALIDATED.
- Automação Lyravoxen — avanço noturno foi atualizada com o plano comprimido, Principal-first, reuso de ferramentas existentes, não duplicação do sampler e sequência de CI. Mantida programação já configurada; não prometer execução contínua entre disparos.

## 11/12/2026 — protocolo de automação OpenHands noturna e retomada sem repetição

### Pedido e decisão do usuário
- Pedido explícito: automatizar o máximo de micro-lotes seguros do Lyravoxen durante a janela noturna até 10:30 (fuso America/Maceio), sem depender de novos comandos do usuário entre execuções.
- Pedido explícito: quando o usuário trouxer a última compilação/execução do GitHub Actions para esta conversa, retomar exatamente do último estado registrado, sem recomeçar etapas, repetir testes verdes ou pedir novamente o contexto já documentado.
- Pedido explícito: manter no GitHub as ordens operacionais, atualizações, resultados, falhas, decisões aprovadas/pendentes, commits, SHAs, IDs de CI e próxima ação.
- Decisão: preservar o protocolo de engenharia já usado no projeto; o comando de aceleração aumenta a cadência e elimina espera por instrução humana, mas não autoriza commits concorrentes, lotes inventados, gates enfraquecidos ou validação fictícia.

### Configuração-alvo da automação
- Nome: `Lyravoxen — Engenharia contínua (01h–10h30)`.
- Repositório: `jabesguitar/Lyravoxen`.
- Branch de execução: `feature/ai-sync-original-left`; Equipe somente após validação Principal e portagem seletiva. Nunca usar `main`.
- Fuso: `America/Maceio`.
- Cron: `0,8,16,24,32,40,48,56 1-10 * * *` — oportunidades de disparo a cada 8 minutos entre 01:00 e 10:56. A janela de edição termina às 10:30: a execução iniciada às 10:24 deve encerrar/validar ou reverter patch até 10:30; disparos às 10:32, 10:40, 10:48 e 10:56 são somente leitura/no-op e relatório.
- Timeout por execução: 360 segundos (6 minutos); no máximo um micro-lote delimitado por execução. As 76 ocorrências programadas são oportunidades, não garantia de 76 lotes, commits ou compilações.
- Cada ocorrência inicia uma sessão nova. O agente deve recuperar todo o estado pelo GitHub; não presumir memória transitória entre execuções.
- Não executar duas sessões concorrentes na mesma branch. Não empilhar push se houver CI ativa que exija serialização. A próxima ocorrência retoma do último checkpoint.
- Importante: a configuração corrigida foi preparada em `openhands-lyravoxen-nightly-10h30-corrigida.automation.json`, mas precisa ser importada/ativada no Canvas para substituir a configuração anterior. Não registrar como aplicada até confirmar no Canvas.
- A captura do usuário em 11/12 mostrou o Canvas de conversa com alertas `Disconnected (check URL or network)`. Isso indica que o backend do chat não estava acessível naquela tela; não prova, isoladamente, que a automação agendada falhou. Verificar o histórico de runs do Canvas e a conectividade do backend antes de declarar operação saudável.

### Comando operacional de aceleração
- Ao iniciar, confirmar janela, branch, HEAD, árvore limpa, última CI e ausência de outra execução concorrente.
- Ler `AGENTS.md`, `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md`, `docs/PLANO_CONCLUSAO_ACELERADO_5_6H.md` e todos os documentos apontados pela retomada.
- Selecionar a próxima pendência real já registrada. Prioridade técnica atual: integrar 14F.1 ao caller/worker real do AI Studio usando seleção de vocal stem e referência instrumental, `LocalAudioFingerprintService.ExtractTemporalChromaFrames`, identidade de sessão e proveniência; saída apenas candidate-only/NeedsReview.
- Após cada micro-lote validado, atualizar memória cronológica e retomada compacta, registrar arquivos, diff, SHA, testes executados, CI/run IDs, resultados, falhas, bloqueios, decisões e próxima ação. Commitar a continuidade antes do commit funcional quando houver alteração funcional, conforme `AGENTS.md`.
- Avançar imediatamente para outra pendência independente já documentada quando uma etapa estiver bloqueada por corpus autorizado, duas anotações independentes, trust anchor ou hardware físico. Registrar NOT VALIDATED; não simular evidência.
- Reutilizar engines/serviços existentes e ativos certificados. Não duplicar o sampler Lotes 61–63. Não repetir CI #3615 SUCCESS 6/6 sem mudança que invalide aquela evidência.
- Não criar lotes ou IDs por invenção; não alterar `main`, não fazer merge, não misturar layouts, não tocar Android/APK/DeX, player, scheduler, timeline/cues ativos, projeção/Holyrics, sync manual ou fallback.
- Não inventar percentuais. Score acústico oficial permanece 92/100 até validação adjudicada com corpus real autorizado e holdout.
- Não considerar automação ligada como prova de execução. Confirmar cada run por histórico do Canvas; confirmar progresso de código por commit/PR/CI no GitHub.

### Comando de retomada para a próxima conversa
Quando o usuário enviar a última compilação/execução do GitHub Actions:
1. Identificar repositório `jabesguitar/Lyravoxen`, branch, run ID, número, SHA, conclusão, jobs e artefatos.
2. Consultar o HEAD atual de `feature/ai-sync-original-left` e `feature/ai-sync-equipe-right`, além das CIs mais recentes; não presumir que a compilação enviada é a última.
3. Ler `AGENTS.md`, `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md`, `docs/PLANO_CONCLUSAO_ACELERADO_5_6H.md` e este documento.
4. Comparar o SHA do run com o HEAD e identificar commits/lotes posteriores, falhas e trabalho já certificado.
5. Retomar na próxima pendência aberta, sem refazer trabalho concluído e sem pedir ao usuário que repita decisões documentadas.
6. Se não houver mudança após a última CI, diagnosticar a automação pelo histórico de runs e backend antes de iniciar outro lote manual.

### Estado comprovado neste registro
- Última CI GitHub observada: #3615 / run 48706888085 / SHA a728784abf1a078f903dc6621b5fd5470f0fcd97 — SUCCESS 6/6.
- Consulta posterior ao GitHub Actions ainda mostrava #3615 como execução mais recente; não foi observado commit ou run posterior associado à automação noturna naquele momento.
- O Canvas exibiu a automação antiga como Active e uma notificação `Automation dispatched`, mas a tela inicial tinha contador de 0 runs antes disso. O despacho não foi tratado como prova de execução concluída.
- Na captura mais recente, a conversa do OpenHands apresentou `Disconnected`; requer diagnóstico de backend/URL/rede.
- A correção de horário 01:00–10:30 foi preparada em arquivo separado, mas não há confirmação de que foi importada/ativada.
- Próxima ação obrigatória: verificar a conectividade do backend e o histórico real de execuções do Canvas; aplicar a configuração corrigida sem deixar duas automações ativas; observar uma execução real e confirmar seu resultado antes de declarar a automação operacional.


### Diagnóstico adicional do backend OpenHands — 11/12/2026
- Railway confirma a variável `LOCAL_BACKEND_API_KEY` definida no serviço (o valor foi mantido oculto e não deve ser exposto em chat/Markdown).
- Logs do deployment `1989c814-3d93-40ae-8d92-c281d72b187a` mostram `Application startup complete`, Automation Server pronto na porta 18001, frontend/proxy na porta 8000 e `GET /health` com HTTP 200.
- O mesmo log registra: bind host `::` não é loopback; o launcher recusou injetar a session API key no HTML e informou que a UI usará a tela de entrada de API key. Isso é compatível com a mensagem `Disconnected` se a chave do backend ainda não tiver sido informada/validada no Canvas.
- A chave de backend é diferente da chave de provedor LLM e de `OH_SECRET_KEY`. Para conectar, usar o valor de `LOCAL_BACKEND_API_KEY` em Railway > serviço OpenHands > Variables, na tela de API-key do Canvas ou em suas configurações de conexão de backend. Nunca colar a chave no GitHub, neste documento ou na conversa.
- Requisições do navegador para os arquivos estáticos e páginas `/canvas` e `/canvas/automations` retornaram HTTP 200; isso comprova entrega do frontend, não autenticação funcional do backend nem execução de agente.
- Referência oficial consultada: documentação OpenHands Agent Canvas, seção “Session Keys And The API-Key Prompt” e modo public/self-hosted. A UI exige a chave do backend quando o launcher não pode injetá-la com segurança.
- Próximo passo: o usuário deve autenticar o backend no Canvas usando a variável já existente. Depois, validar o indicador Connected, abrir Automate, conferir que somente a nova automação está ativa e confirmar um run real. Não criar/rotacionar chaves sem necessidade.


## Retomada atual — após #3621 / pré-registro 14C.1 (11/12/2026)

- Repositório/branch de execução: `jabesguitar/Lyravoxen` / `feature/ai-sync-original-left` (Principal).
- Entrada: Windows build #3621 / run `48721687471` / SHA `2fe0c0b54e4ac5c767eadc1f1364d0568171cfcb` SUCCESS 6/6. Jobs: Cloud Worker, Playwright remoto/formulário, sync Windows, sync Ubuntu, build Windows com três artifacts, FlaUI Principal.
- HEAD ao retomar: `abb01986363a624a6ffac49a6f2170e42c5ac13f`, checkpoint documental de 14F.2. Não houve código depois da #3621.
- 14F.2 concluído e validado; artifacts #3621: x64 `16489994228`, portable `16490153820`, installer `16490044388`.
- O caller AI Studio já faz comparação vocal→instrumental WAV em modo candidate-only/NeedsReview; preserva hash/proveniência/letra e não aplica cues nem projeção.
- 14E/14F real seguem NOT VALIDATED/BLOCKED: nenhum corpus de áudio autorizado foi encontrado no repo; faltam consentimento/direitos, holdout por música, duas anotações e adjudicação.
- 14C tem contratos/producer/validator/trust provider, porém o runner de teste não compila/valida essa cadeia. Próximo lote de código: 14C.1 — cobertura automatizada isolada de artefato canônico e confiança ECDSA, fail-closed. Não introduzir trust anchor de produção.
- Pré-registro criado em commit `0bc3074cb6eb62dc172f7cf25892d97b6ec69d6b` (manifesto 14A–14F atualizado). Atualizar este checkpoint e a memória antes de implementação.
- Escopo de arquivos: `tests/PlaybackReferenceMapper.Tests/PlaybackReferenceMapper.Tests.csproj`, novo arquivo dedicado de testes 14C.1 e entry point `Program.cs`. Serviços produtivos e UI/layout ficam intactos.
- Preservar Principal/Equipe independentes, trabalhar Principal-first; não alterar main, não fazer merge, sem Android/APK/DeX, sem XAML/layout, player/scheduler, timeline/cues/projeção, sync manual ou fallback.
- Não repetir CI #3621; rodar uma CI consolidada depois do lote e revisar somente os jobs afetados. Não enviar novo commit enquanto Actions estiver ativa.
- Score acústico oficial permanece 92/100. CI e fixtures não são evidência de sincronismo real.


## Atualização de execução — 14C.1, após #3637 (11/12/2026)

- A CI #3637 (48751066084, SHA 07c3215e72b0d87caa1108de1ee6ceaf135c2473) terminou FAILURE: Playwright SUCCESS; Sync Windows FAILURE; Sync Ubuntu FAILURE; cloud-worker FAILURE; build e FlaUI skipped.
- Causa Windows/Ubuntu: o fixture do teste novo chamava o validador canônico com anchors sem AcousticAnchorPairEvidence; o validador corretamente exige evidência tipada e correspondência one-to-one. Corrigido em tests/PlaybackReferenceMapper.Tests/AcousticAnchorEvidenceContractTests.cs: BuildAnchors agora constrói evidência com identidade de sessão/produtor/método, hashes de áudio, hash do artefato e fingerprint individual por evento.
- Causa cloud-worker: tests/Lyravoxen.OfflineTests/Program.cs ainda montava o anchor 14C.4 usando candidate.FingerprintSha256 (hash do artefato) em vez de candidate.FeatureFingerprintSha256 (fingerprint individual). Corrigido no commit a93765b1ba16784bc50a07d6322ffbe93ad7909a.
- #3638 (48752468936, SHA fb00d001e2263a65ef9018a1b4d31f09c1846423) mostrou Sync Windows SUCCESS e Sync Ubuntu SUCCESS; cloud-worker FAILURE porque esse SHA antecede a correção de Program.cs; Playwright ainda estava em execução na última consulta. Não declarar run completo.
- #3639 e #3640 foram CANCELLED por commits posteriores; não contar como validações.
- Depois, adicionados teste explícito de rejeição de substituição do fingerprint de evento (aa31d2faf30648984ba871205290bf33ddc71e48) e clarificação do rótulo da asserção de hash do artefato (61d67f9b4b848db41052a779292d1e5e0d56d1b5).
- HEAD registrado neste checkpoint: 61d67f9b4b848db41052a779292d1e5e0d56d1b5. Aguardando CI que compile exatamente esse HEAD; não usar #3638/#3637 como prova do HEAD final.
- O contrato foi mantido estrito: EvidenceArtifactSha256 é o hash do JSON canônico; FeatureFingerprintSha256/AcousticAnchorPair.FingerprintSha256/Evidence.FingerprintSha256 são por evento. ECDSA, identidade, áudio, sessão, expiração/revogação e cobertura continuam exigidos.
- Não introduzida chave de produção, não houve alteração de UI/player/timeline/cues/projeção. Não alterar main nem feature/ai-sync-equipe-right.
- 14C.1 segue NÃO CONCLUÍDO até uma CI integral verde. 14E/14F acústico real seguem NOT VALIDATED/BLOCKED sem gravações autorizadas e adjudicação. Score acústico oficial permanece 92/100; CI sintética não altera métrica.
- Próxima ação: obter execução limpa para HEAD 61d67f9; analisar todos os jobs, corrigir falhas objetivas, e somente após CI verde registrar 14C.1 concluído e avançar para o próximo lote 14C/14D pré-registrado. Não empilhar mudanças sobre jobs ainda ativos.


## 11/12/2026 — aceleração paralela externa e checkpoint #3645

- Novo plano operacional completo: `docs/ACCELERACAO_PARALELA_AGENTES_E_DEVICE_FARMS_2026-12-11.md`.
- CI #3645 / run `48755777089` / SHA `b64a1381017e04c342af1dc0b97b1c813fe9ab1d`: **SUCCESS 6/6**. Sync Windows, sync Ubuntu 24.04, Cloud Worker, Playwright, build Windows com OfflineTests/Qwen3/Rust AdBlock/pacotes e FlaUI Principal passaram. Reutilizar esta evidência; não repetir sem alteração que justifique.
- A estratégia aprovada para avaliação é paralelizar agentes e testes fora da fila única do GitHub: Codex Cloud, Claude Code, GitHub Copilot coding agent e OpenHands; Playwright sharding/BrowserStack Automate para web; VMs Windows independentes + FlaUI para WPF; Google Developer Device Platform Device Run, BrowserStack App Automate e Sauce Labs para testes mobile quando houver pacote aplicável.
- O catálogo anterior já continha Appium, Maestro, Playwright, FlaUI, AWS Device Farm, BrowserStack, Sauce Labs, Kobiton, TestMu/LambdaTest, Google Device Platform e skills. Consultar o catálogo antes de criar duplicatas.
- **Não ativar serviço pago ou credencial sem autorização do usuário.** As integrações dependem de contas, planos, quotas, secrets e acessos externos. Nenhuma integração foi instalada nesta alteração documental.
- Principal-first continua obrigatório: `feature/ai-sync-original-left`; depois portar seletivamente para `feature/ai-sync-equipe-right`. Corrigir qualquer instrução antiga conflitante do catálogo que diga Equipe-first.
- Meta solicitada: reduzir o ciclo em 80–90%; ainda não medida. Só declarar o ganho após comparar tempo, cobertura, concorrência e regressões. Alvo de planejamento inferior a meio dia não elimina dependências externas.
- Não reiniciar projeto, não reimplementar sampler psutil dos lotes 61–63, não enfraquecer gates, não alterar main/Equipe/Android/APK/DeX/layout/player/scheduler/cues/timeline/projeção/sync manual/fallback.
- Bloqueios para conclusão acústica integral permanecem: trust anchor/manifesto legítimo 14A, adapter licenciado e elegível 14B, corpus PT-BR autorizado com duas anotações + adjudicação 14E, hardware físico i5/Xeon 14D e aceite Holyrics 14F. Score acústico 92/100 permanece inalterado.
- Próxima ação: auditar o pipeline e dividir apenas suítes independentes em shards/runners paralelos; preparar evidências padronizadas; delegar tarefas isoladas a agentes somente após confirmar acessos e sem sobreposição de arquivos.


## 11/12/2026 — protocolo persistente de agentes externos e testes paralelos

- Instrução obrigatória para toda nova conversa/agente: ler `AGENTS.md` e `docs/ACCELERACAO_PARALELA_AGENTES_E_DEVICE_FARMS_2026-12-11.md` antes de qualquer execução. O plano define tecnologias, distribuição de tarefas, requisitos de acesso, evidências e continuidade.
- GitHub continua como fonte da verdade/registro, mas não será tratado como executor único. Estratégia: OpenHands Automation + Agent Server/SDK como dispatcher persistente por agenda/webhook/evento, agentes Codex Cloud/Claude Code/Copilot em workspaces isolados e Playwright sharding/VMs Windows + FlaUI para testes paralelos.
- Device farms: BrowserStack/Sauce para navegadores e mobile; Google Developer Device Platform Device Run como alternativa mobile em Preview. Mobile só quando o pacote mobile for escopo autorizado; não alterar Android/APK/DeX nesta fase.
- Estado confirmado em 11/12: plano e instruções foram commitados; integrações externas ainda NÃO estão instaladas/conectadas, nenhum token/secret foi configurado e nenhum agente externo foi iniciado. Não afirmar execução contínua entre conversas até provisionar e verificar o dispatcher e os executores.
- Meta operacional do usuário: redução de 80–90% do tempo de ciclo sem perda de qualidade. Executar paralelismo e medir baseline/tempo/cobertura; não declarar número garantido sem medição nem reduzir critérios para atingir meta.
- Próximo passo técnico: provisionar dispatcher e agentes com acesso mínimo, registrar credenciais no secret manager (nunca no Git), criar workspaces/branches isolados, distribuir as frentes 14A/14B, 14C, 14D, 14E/14F e infraestrutura de testes sem sobreposição; integrar somente após revisão.
- Último commit documental das instruções de agente: `b59425baae1d6e9e638565bc34776e6fbd8f15fc`; plano detalhado atualizado no commit `7edeea28aa69747ef8c4f216ad7e47fb4a1d6171`.


## 11/12/2026 — Registro operacional de agentes e tecnologias verificado

- Registro completo e copiável criado em `docs/REGISTRO_OPERACIONAL_PERMANENTE_AGENTES_E_TECNOLOGIAS_2026-12-11.md`.
- Commit documental: `7244996ded6ba96176f6a29812448295c4e6f165`.
- Railway/OpenHands confirmado: projeto Lyravoxen Night Engineering, serviço implantado SUCCESS, volume persistente 500 MB, agente Claude Sonnet 5.5 disponível.
- Automação existente `Lyravoxen — agente paralelo de engenharia Principal-first`, ID `e437ecff-609c-4655-b44d-58089fff738b`, habilitada, FULL Railway access, MEMBER execution, trigger diário `0 7 * * *` UTC (04h Brasília).
- A Railway GitHub App não tem autorização de escrita em `jabesguitar/Lyravoxen`; os agentes trabalham/testam em workspaces isolados, mas os patches não podem ser publicados. Não contornar permissões nem repetir push bloqueado.
- 14C.5: patch local pronto, SHA-256 `993cb6ed2253a5b828cace94b972909332da445aa89f031f35ce237067affb7b`; PlaybackReferenceMapper.Tests passou; OfflineTests 341 PASS/0 FAIL. Não commitado.
- 14E.1: CLI de manifesto e 14 testes PASS; SHA-256 `528382ee03775702a0daf02c2aa138f2819c411d50c8c4a79dba79180e540484`; schema snake_case ainda precisa ser confirmado. Não commitado.
- Auditoria paralela: Linux 2 vCPU executou suítes C#/Playwright; 25 forms + 165 phone passaram. FlaUI/build Windows/Qwen3 PowerShell não executáveis nesse runner. Sem baseline CI comparável, ganho percentual não medido.
- Próxima ação: recuperar patches 14C.5/14E.1 por caminho autorizado; continuar 14B/14D em agentes sem sobreposição; medir duração dos jobs do run 48755777089 antes de alterar workflows.
- Em toda retomada, consultar automação, runs e tarefas Railway antes de iniciar agentes novos. Não recriar infraestrutura já existente.

 
## 11/12/2026 — retomada após CI #3646 e auditoria dos agentes

- Branch Principal: `feature/ai-sync-original-left`.
- HEAD remoto confirmado: `5f3f3e4e47bcc7a06262c9c3fadbea1b7e346244`.
- Commit `5f3f3e4e`: 14C.5 — validação estrutural de WAV/PCM antes da extração e tratamento de `InvalidDataException` como bloqueio fail-closed.
- CI #3646 / run `48762343233`, SHA `5f3f3e4e47bcc7a06262c9c3fadbea1b7e346244`: **SUCCESS 6/6**. Sync Windows, Sync Ubuntu, Cloud Worker, Playwright, Windows build e FlaUI Principal concluídos com sucesso. Evidência: https://github.com/jabesguitar/Lyravoxen/actions/runs/48762343233.
- Não repetir os seis gates sem alteração que os invalide. A CI não valida áudio cantado real, corpus adjudicado ou hardware físico.
- Auditoria do runner `PlaybackReferenceMapper.Tests`: `AcousticAnchorEvidenceContractTests.cs` já é compilado e chamado pelo `Program.cs`; `dotnet run --project tests/PlaybackReferenceMapper.Tests/PlaybackReferenceMapper.Tests.csproj -c Release` passou com 42 linhas OK. Não criar wiring duplicado.
- 14E.2: agente produziu patch experimental isolado, 38 verificações passaram; arquivos declarados: `HoldoutPreRegistrationValidator.cs` e projeto `tests/Lyravoxen.HoldoutPreRegistration.Tests`. SHA-256 do diff: `d0104964e1dce0c7467a2561db534e9276565407063fe58a5053c4fb60ffa6f8`. **Patch não foi publicado e não está disponível no GitHub nem no workspace desta sessão**; não registrar como integrado/concluído. Contrato continua proposta experimental, não política oficial.
- Railway: duas execuções falharam com HTTP 402 por limite de uso do agente. Uma tarefa 14D e uma auditoria 14A/14B/14F terminaram sem patch. Acesso de leitura ao repo funcionou, mas o agente Railway recebeu recusa de credencial no `git push --dry-run`; não presumir escrita Railway autorizada. O conector GitHub do ChatGPT segue com escrita confirmada.
- 14F.1 já está integrado no caller do AI Studio: seleção de WAV instrumental, comparação vocal→playback, proveniência/hash e resultado candidate-only/NeedsReview. A retomada antiga de 14F.1 foi superada pelos commits `605ba691`, `924f30cf`, `2b925d8` e pelo 14F.2 em `2fe0c0b`; não reimplementar essa integração.
- Próxima ação interna: revisão de robustez do parser RIFF/WAVE em `AcousticAnchorCandidateProducer.ValidateWavPcm`. Verificar se o tamanho declarado do contêiner RIFF limita corretamente a leitura de chunks e se há testes negativos para tamanho declarado inconsistente. Só alterar o menor escopo necessário; preservar o fail-closed e o score acústico 92/100.
- Bloqueios externos mantidos: trust anchor legítimo/manifesto 14A; corpus PT-BR autorizado com duas anotações e adjudicação 14E; hardware físico i5/Xeon 14D; aceite humano Holyrics 14F. Não afirmar sincronismo acústico real.
- Proteções: não alterar `main`, não fazer merge, não misturar layouts, não tocar Android/APK/DeX, não duplicar sampler dos Lotes 61–63, não alterar cues/timeline/projeção ativa, sync manual ou fallback.

 
## 11/12/2026 — CI #3647: hardening RIFF e correção de expectativa

- Commit testado: `a86776e0b02f68fc73c22892cf857b8de92e0ba2`, run #3647 / `48800775219`.
- Resultado: **FAILURE**. Sync Windows, Sync Ubuntu 24.04 e Playwright passaram; `cloud-worker-tests` falhou; build e FlaUI foram skipped por dependência.
- Causa exata no log: `headeronly.wav` (arquivo fisicamente truncado para 20 bytes, mas cujo cabeçalho RIFF ainda declara o tamanho completo) passou a retornar `source_audio_wav_truncated` depois que o parser começou a respeitar `riffEnd`. O teste antigo ainda esperava `source_audio_wav_invalid`. A classificação mais específica `wav_truncated` é intencional; corrigir somente a expectativa do teste.
- Nenhuma falha foi observada nos três novos casos de RIFF-size underflow/undersized/oversized antes do ponto em que a execução interrompeu.
- Próximo micro-passo: ajustar a expectativa do caso `headeronly.wav` para `source_audio_wav_truncated`; não alterar a validação de produção. Aguardar a CI #3647 terminar (já terminou) antes do próximo commit.
- Próxima auditoria independente após a correção: rejeitar valores fora do enum `SingingCorpusSplit` no manifesto 14E, com teste negativo; hoje o tipo enum pode receber inteiros indefinidos via desserialização. Registrar antes de implementar.
- Não alterar score 92/100, não afirmar sincronismo real, não tocar layout/Android/player/scheduler/timeline/projeção/sync manual/fallback.

 
## 11/12/2026 — lote 14E: enum de partição fail-closed

- Enquanto a CI #3648 do hardening RIFF executava, foi preparado lote independente para o manifesto do corpus autorizado.
- `AuthorizedSingingCorpusManifestValidator.Validate` agora rejeita `SingingCorpusSplit` fora dos valores definidos (`Train`, `Calibration`, `Holdout`) com `recording_split_invalid`. Isso fecha a lacuna de desserialização de enum numérico inválido, sem alterar o schema, o split válido ou qualquer runtime.
- Teste negativo dedicado adicionado ao `TestAuthorizedSingingCorpusManifest`, usando valor `(SingingCorpusSplit)99`.
- Commit subsequente enfileirado depois da CI #3648 por concorrência serial do workflow; não significa validação até a execução correspondente concluir.
- Agentes Railway: sem agente ativo disponível para novos lotes; execuções recentes retornaram HTTP 402 por limite de uso. Agentes concluídos anteriormente foram auditados; nenhum patch pendente foi recuperado/publicado. O trabalho desta rodada foi realizado diretamente pelo conector GitHub.
- Preservar: não tocar `main`, não fazer merge, não alterar Android/APK/DeX, layout, player, scheduler, timeline, projeção ou sync manual/fallback. Não declarar sincronismo acústico real.

 
## 11/12/2026 — pré-registro de portagem seletiva Equipe → Principal

- Base Principal: `2c0b4adbb3764b396c50ac9ba6f2018a7564ed0d`.
- CI #3649 validou cloud-worker, Sync Windows/Ubuntu, Playwright e build Windows, mas FlaUI Principal falhou com `TimeoutException: UIA Timeout` em `FindMainWindow`. A repetição do FlaUI de #3648 também terminou sem sucesso; build #3648 passou e os quatro gates iniciais passaram.
- Na branch Equipe, 14E foi validado em #3652 SUCCESS 6/6, incluindo 11 verificações de contrato e artefatos Windows/portable/installer. #3653 valida fixtures WAV PCM estruturalmente válidos; #3654 valida a captura de TimeoutException no probe UIA.
- Após #3654 confirmar FlaUI Equipe SUCCESS, portar seletivamente para Principal: os testes negativos adicionais 14E (anotador duplicado, adjudicação múltipla, caminho reutilizado, letra vazia, direitos ausentes), fixtures WAV válidos e a captura de `TimeoutException` em `tests/Lyravoxen.DesktopUiSmokeTests/Program.cs`.
- Arquivos planejados: `tests/Lyravoxen.OfflineTests/Program.cs` e `tests/Lyravoxen.DesktopUiSmokeTests/Program.cs`; nenhum XAML, layout, engine ou runtime será alterado nesta portagem.
- Não iniciar portagem antes da validação Equipe #3654. Depois, executar CI Principal e exigir FlaUI terminal; não confundir UIA smoke com validação acústica.

 
## 11/12/2026 — Principal #3655: portagem Equipe validada

- Commit validado: `63aab5deb0af816a4cf58b7cc3f628e61de6e7b8`; run `48805053794`; **SUCCESS 6/6**.
- Passaram: cloud-worker-tests, Playwright, Sync Windows, Sync Ubuntu, build Windows e FlaUI Principal. A correção de `TimeoutException` no probe UIA foi validada no Principal; o smoke test visual passou.
- 14E tests ampliados e fixtures WAV PCM válidos foram portados seletivamente da Equipe para Principal. O lote continua validando apenas estrutura; não comprova áudio/tempo acústico real.
- Artefatos Principal:
  - Installer ID `16533918575`, 62,762,683 bytes, SHA-256 `4089f540ec3f9cae79c3371496d0299c50bff894cdde8bbd4cb92f70232b65f0`.
  - Portable ID `16533262370`, 88,316,186 bytes, SHA-256 `048439584dadce09ce13ab67d8455e9f3b3d083e9e59ba8a775f598daf67b03d`.
  - Windows x64 ID `16531913186`, 88,321,442 bytes, SHA-256 `b05a6163b06d1362d8b075e643c5ab88be039d5ce31d4fa389a89d4c25cf507d`.
  - Todos não expirados; validade até 11/03/2027 14:41:21 UTC.
- Próximo: concluir 14E.3 na Equipe (validação do conteúdo CSV de anotação com o formato já usado por `annotations_to_json.py`/`evaluate_alignment.py`); só depois portar para Principal. O primeiro teste positivo identificou hash de fixtures idênticos entre músicas; foi corrigido com identidade de seção/ocorrência por música.

 
## 11/12/2026 — pré-registro de portagem 14E.3 CSV para Principal

- Equipe está validando `SingingCorpusAnnotationCsvValidator`, que usa o formato já consumido por `annotations_to_json.py`/`evaluate_alignment.py`: `word,start,end` obrigatórios; score opcional 0..1; tempos finitos, início >= 0 e fim > início; identidades section/occurrence/layer opcionais.
- A CI #3659 identificou falta de `using System.IO;` no build final; corrigido no commit Equipe `484530d7`. CI #3660 em execução.
- Após CI #3660 SUCCESS 6/6, portar seletivamente para Principal: novo arquivo `SingingCorpusAnnotationCsvValidator.cs`, chamada no `AuthorizedSingingCorpusManifestValidator`, include no OfflineTests csproj e fixtures/testes CSV em `Program.cs`.
- Não portar antes de CI terminal Equipe; não relaxar regras de parsing, não alterar engine/runtime/layout. A validação do CSV prova apenas estrutura e intervalos declarados, não a correção acústica.


## U1 — hardening do staging portado seletivamente para Principal (11/12/2026)
- Mesma proteção de U1 aplicada em AiEngineUpdateCatalogService: SHA-256 estrito, filename seguro, temporário exclusivo, destino versionado por digest e limpeza garantida do parcial.
- OfflineTests da Principal agora compila o serviço e testa hash/nome/path traversal; preservadas as demais referências e testes específicos desta branch.
- A portagem é funcionalmente correspondente à Equipe, mas aguarda CI independente. Nenhuma alteração XAML/layout.


## 11/12/2026 — REGRA DEFINITIVA DE DESENVOLVIMENTO: PRINCIPAL PRIMEIRO, EQUIPE SOMENTE NO FECHAMENTO

- **Fonte única de implementação e validação:** `feature/ai-sync-original-left` (Principal).
- Todos os lotes, correções, integrações e testes funcionais/automatizados do projeto devem ser implementados e validados primeiro e somente na Principal.
- Durante o desenvolvimento, não portar cada lote para `feature/ai-sync-equipe-right`, não executar ciclos paralelos Principal/Equipe e não repetir a mesma bateria de testes nas duas variantes.
- **Equipe fica congelada durante a execução dos lotes**, preservando seu estado visual atual. Não iniciar novas implementações nem novas baterias de CI na Equipe durante esta fase.
- **Somente no encerramento do projeto**, copiar a implementação completa e já validada da Principal para `feature/ai-sync-equipe-right`.
- Na cópia final, preservar a identidade da Equipe e alterar exclusivamente os elementos de navegação lateral que diferem da Principal: abas, ícones e botões correspondentes. Não introduzir diferenças funcionais.
- Depois da cópia final, fazer apenas a verificação de integridade da portagem e a compilação de entrega da Equipe; não repetir nela toda a suíte funcional da Principal.
- Não alterar `main`, não fazer merge, não misturar layouts e não tocar Android/APK/DeX nesta frente.
- Esta regra substitui instruções anteriores que pediam implementar e testar cada lote separadamente nas duas branches.
- Execuções de Equipe já iniciadas antes desta decisão permanecem apenas como histórico; não justificam novos ciclos de desenvolvimento ou testes duplicados.

## 11/12/2026 — Lote U2 iniciado exclusivamente na Principal
- Implementação U2 portada e adaptada diretamente na Principal: snapshot Hugging Face fixado por commit SHA de 40 caracteres, inspeção da árvore de arquivos do snapshot, metadados por arquivo e separação explícita entre Git OID e digest LFS SHA-256.
- `HuggingFaceModelFile` expõe caminho, tamanho, Git OID, LFS SHA-256 e indicador de digest verificado. `AiEngineUpdate.ModelFiles` é opcional para manter compatibilidade com os construtores existentes.
- Parser rejeita raiz inválida, entradas que não sejam objetos, path traversal, separadores invertidos, segmentos vazios/`.`/`..`, caminhos duplicados, tamanho ausente/negativo e digest LFS ausente/inválido para elegibilidade.
- Pesos não são baixados nem instalados automaticamente. Arquivos sem SHA-256 LFS válido permanecem inelegíveis para ativação automática.
- Testes offline adicionados para metadados válidos e casos negativos; ainda aguardam execução da CI no commit final deste lote.
- Commits de implementação: `4aac52edc52c9d43fed99c93ca2d266613a385a9`; correção/robustez: `a5af1cccc7ffb7b9328ccbb14d7953520196de87`.
- Pendências antes de aprovar U2: confirmar CI/build/OfflineTests; verificar paginação/limites da API de árvore HF; confirmar formato real de metadados em snapshots grandes; ampliar testes de commit SHA inválido e árvore vazia. Não declarar U2 concluído até essas verificações.
- Nenhuma alteração foi feita na branch Equipe nesta etapa.
## 11/12/2026 — DECISÃO REAFIRMADA: CÓPIA FINAL DA PRINCIPAL PARA EQUIPE; NÃO DUPLICAR EXECUÇÃO
- O usuário esclareceu que o aplicativo nasceu como uma única versão Principal. A Equipe foi criada posteriormente como cópia, mudando apenas a lateral dos botões; esse procedimento já foi realizado anteriormente e compilado com sucesso.
- Regra vinculante: implementar e validar todos os lotes somente em feature/ai-sync-original-left (Principal). Manter feature/ai-sync-equipe-right congelada durante o desenvolvimento.
- No encerramento integral, copiar a Principal concluída para Equipe e mudar exclusivamente a navegação lateral: botões/abas/ícones passam do lado da Principal para o lado oposto na Equipe. Não mudar funcionalidades, serviços, conteúdo, dimensões ou demais elementos.
- Não fazer portagem, compilação ou suíte de testes duplicada a cada lote. Na Equipe, somente revisão final de diferenças laterais, integridade e uma compilação de entrega. A bateria funcional da Principal é a referência.
- Esta decisão prevalece sobre a seção 8 antiga de AGENTS.md, sobre docs/WINDOWS_LAYOUT_RELEASE_POLICY.md e sobre qualquer instrução histórica de paridade/testes paralelos. Não apagar o histórico; aplicar a precedência atual.
- O usuário informou que removeu/desativou a versão de IA offline para economizar. Não reintroduzir downloads de modelos, runtimes ou execução offline sem autorização expressa.
- Antes de cada lote, consultar commits, testes, logs, artefatos, inventário de serviços e agentes já registrados. Reutilizar resultados verdes; repetir somente quando houver mudança relevante, regressão ou evidência insuficiente. Não recriar componentes equivalentes.
- Consultar docs/REGISTRO_OPERACIONAL_PERMANENTE_AGENTES_E_TECNOLOGIAS_2026-12-11.md e docs/TESTING_E_AI_TOOLCHAIN_CATALOG_2026-12-10.md; reutilizar agentes existentes e gratuitos quando realmente disponíveis. Não afirmar execução/push de agente sem evidência verificável. Respeitar o bloqueio Railway→GitHub já documentado.
- Protocolo completo e checklist de encerramento: docs/PRINCIPAL_FIRST_FINAL_EQUIPE_COPY_PROTOCOL.md.
- Esta entrada será considerada efetivamente registrada somente após confirmação do commit GitHub que a contém.
## 11/12/2026 — pré-registro de correção U2 na Principal (CI #3740/#3741)
- Pedido autorizado: avançar sem esperar novo comando, sem repetir trabalho validado e exclusivamente na Principal. A Equipe permanece congelada até a cópia final.
- Estado remoto confirmado: Principal HEAD `f175d4663f91206ec121f9736a1d0147bcf34be1`; commits U2 `4aac52edc52c9d43fed99c93ca2d266613a385a9` e `a5af1cccc7ffb7b9328ccbb14d7953520196de87` estão no histórico.
- CI do U2: run `48858601358` (commit `4aac52e`) falhou em `cloud-worker-tests`; run `48858662055` (commit `a5af1cc`) também falhou no mesmo job. Sync Windows/Ubuntu e Playwright passaram; build e FlaUI foram skipped por dependência.
- Causa exata: teste U2 inseriu string raw multilinha inválida em C# (`var valid = """[` sem quebra de linha após o delimitador); a compilação produziu cascata de CS1002/CS1022/CS8997. No commit inicial também havia escape de barra invertida excessivo em `path.Contains`; corrigido em `a5af1cc`. O próximo patch deve corrigir a string de fixture para raw string de uma linha ou string literal corretamente escapada, sem relaxar parser.
- Lacuna funcional confirmada: Hugging Face documenta que `expand=true` retorna apenas 50 entradas por página; o código atual consome uma única página. Implementar paginação pelo cabeçalho HTTP `Link` com `rel=next`, validação estrita de HTTPS/host/caminho, proteção contra loop e limite de páginas; manter revisão fixada no commit SHA.
- Endurecer parser para metadados LFS compatíveis com `lfs.oid` (`sha256:<hex>`) e `lfs.sha256` (`<hex>`), detectar conflito entre campos, conferir tamanho LFS quando declarado e rejeitar duplicidade entre páginas. Testar paginação, link externo/host inesperado, loop, árvore vazia, SHA de commit inválido e entradas malformadas.
- Arquivos previstos: `src/Lyravoxen.Desktop/Services/AiEngineUpdateCatalogService.cs`, `tests/Lyravoxen.OfflineTests/Program.cs`, e somente documentação de retomada/memória. Sem XAML/UI/player/scheduler/cues/Android/Equipe.
- Critério de aceite: testes OfflineTests U2 aprovados; CI Principal terminal com cloud-worker, sync Windows/Ubuntu, Playwright, build Windows e FlaUI Principal conforme gates do workflow; artefatos Principal verificados. Não marcar U2 concluído até confirmar a API paginada e o formato real dos metadados.
- Agentes Railway verificados em 11/12: automação Principal-first e automação antiga Equipe estão desabilitadas; execuções recentes falharam por limite de uso 402. Não iniciar novas execuções pagas. Continuar diretamente com as ferramentas GitHub autorizadas.
- Esta nota é pré-registro anterior ao patch; registrar depois SHA, CI e resultado real. Não alterar `main` nem a branch Equipe.
## 11/12/2026 — U2 Principal: paginação HF, parser LFS e CI 6/6
- Commit funcional: `985c0fffd9ace921717d10fa5de70f0bc241824a` (`fix(updater): paginate and validate immutable Hugging Face snapshots`).
- CI Principal run `48860136324`: **SUCCESS 6/6** — cloud-worker-tests, Playwright, Sync Ubuntu, Sync Windows, Windows build e Desktop UI smoke Principal/FlaUI.
- Testes U2 passaram em Linux e Windows: SHA de commit imutável de 40 hex; árvore vazia; `Link rel=next`; bloqueio de host/rota externos; agregação de páginas; rejeição de duplicidade entre páginas; validação de paths; `lfs.oid` e `lfs.sha256`; conflito de digest/tamanho e JSON malformado.
- Compilação Windows, engine nativa AdBlock, verificação de assets, teste de timeline e FlaUI Principal passaram. Três artefatos publicados e não expirados (expiram em 11/03/2027):
  - Windows x64 ID `16562951518`, 88,326,282 bytes, SHA-256 `98e0c34233874518f1bea74c959aece6b4c25615995ca87f1fcaa2654d8b52b8`.
  - Portable ID `16562178841`, 88,320,405 bytes, SHA-256 `15a0d992ab19579c28cec02d818f99c353c03a50ea52af66989f33a2a4cf9231`.
  - Installer ID `16561409151`, 62,764,091 bytes, SHA-256 `77c585da87214fd386fbfd74112cb062e4ebcdfa576bee61ff715705c00ea6fa`.
- Link da CI: https://github.com/jabesguitar/Lyravoxen/actions/runs/48860136324
- Observação: a CI verifica parser/paginação por fixtures HTTP e helper, mas não executou consulta externa real ao Hugging Face nesta rodada. A referência oficial documenta limite de 50 entradas por página com `expand=true`: https://huggingface.co/docs/huggingface_hub/package_reference/hf_api.
- U2.1 ainda pré-registrado: extrair a paginação HTTP para helper injetável e cobrir o ciclo completo com `StubHandler`; incluir `InvalidDataException`/`OverflowException` no isolamento por modelo do `CheckAsync`, para uma árvore malformada não abortar todo o catálogo. Fazer apenas esse patch focado; não repetir trabalho U2 já aprovado.
- U3a inventário factual já concluído. U3b já existe na Principal (RAM física via GlobalMemoryStatusEx, snapshot de armazenamento e staging condicionado a engines elegíveis); seus testes `U3b` passaram no mesmo run. Não recriar nem repetir U3a/U3b.
- Próximo lote após U2.1: U3c — contrato versionado de requisitos de recursos por engine/modelo e avaliação de compatibilidade; valores desconhecidos permanecem `unknown`, sem estimativas ou limiares inventados. Pré-registro detalhado em `docs/AI_UPDATE_SYSTEM_BATCH_PLAN.md`.
- U1 staging continua validado no Principal; o teste específico de cancelamento real e limpeza de `.partial` permanece como lacuna registrada, sem reabrir a implementação U1 já verde.
- Equipe permanece congelada. Nenhum código, teste ou build foi enviado para `feature/ai-sync-equipe-right`.
## 11/12/2026 — U2.1 HTTP pagination end-to-end simulada; CI Principal #48861821578 SUCCESS 6/6
- Commit U2.1: `e0a93cf8a6f47416c1839210a23dbd12ecb7410a` (`test(updater): exercise paginated Hugging Face HTTP flow`).
- CI `48861821578`: SUCCESS 6/6 — Sync Ubuntu, Sync Windows, Playwright, Cloud Worker, build Windows e FlaUI Principal.
- Testes U2.1 passaram: duas páginas HTTP simuladas com `Link rel=next`; agregação de snapshot; bloqueio de loop antes da segunda requisição; rejeição de redirect para host externo e URI inicial não confiável.
- Três artefatos Principal publicados e verificados:
- Lyravoxen-Principal-Windows-x64-portable: ID 16564855291, 88321052 bytes, sha256:be1508d686747b02c2813f62fb85dfde9546cf94770bbda7716f1dba18c66455, expira 2027-03-11T19:46:54Z.
- Lyravoxen-Principal-Windows-x64: ID 16564835269, 88327198 bytes, sha256:98f3cdd8a673e189e847087afb04419e74a35d188b2bbdd02c16dd99e99ee66c, expira 2027-03-11T19:46:54Z.
- Lyravoxen-Principal-Installer-Windows-x64: ID 16562797066, 62764624 bytes, sha256:83045ca765d829611220f74447bbabfe2526e8740703c5d3de10d5482ac4ff27, expira 2027-03-11T19:46:54Z.
- U2.1 ainda tem uma correção pequena pendente: o catch do loop de ModelSources em `CheckAsync` ainda não inclui `InvalidDataException` e `OverflowException` (o catch do loop Sources já inclui). Corrigir antes de declarar o tratamento fail-soft completo; não alterar parser/paginação que já passaram.
- U3c pré-registrado: adicionar contrato de requisitos versionado e avaliação Compatible/Incompatible/Unknown na `TechnologyEngineRegistry`, sem alterar `AlignmentEngineCapability`, trust provider, engine ativa, scheduler ou execução. Valores sem evidência permanecem unknown.
- Fontes pesquisadas: Qwen3-ForcedAligner model card lista o arquivo `model.safetensors` com 1.84 GB, mas não declara mínimo de RAM/VRAM/CPU; Qwen3-ASR lista português e uso em fala/canto, sem mínimos de hardware. mVocalToolkit documenta ambientes isolados e downloads sob demanda. Não inferir RAM/VRAM a partir do tamanho do peso.
- O usuário retirou a versão/execução de IA offline para economizar; nenhum peso foi baixado/instalado por U2. Continuar apenas com metadados, sem reintroduzir execução offline ou downloads automáticos.
- Próxima implementação focada: catch por modelo U2 + U3c resource manifest/evaluator e testes; tudo exclusivamente na Principal. Equipe continua congelada.
## 11/12/2026 — U3c concluído na Principal; CI #48863405806 SUCCESS 6/6
- Commit: `ac2897403002951d7fab47ee120cbc25d8f90dd8` (`feat(updater): assess versioned engine resource requirements`).
- CI run `48863405806`: SUCCESS 6/6 — Cloud Worker, Playwright, Sync Ubuntu, Sync Windows, build Windows e FlaUI Principal.
- U2.1 catch fail-soft também corrigido neste commit: `InvalidDataException` e `OverflowException` agora são isoladas por item tanto em Sources quanto em ModelSources; uma árvore HF malformada não interrompe o catálogo inteiro.
- U3c adicionou `EngineResourceRequirements` schema 1 como propriedade init opcional de `TechnologyEngineManifest`, sem alterar construtor posicional nem schema 1 de `SignedAlignmentEngineManifest`.
- Validador exige números positivos, consistência min/recomendado e origem HTTPS + revisão imutável + SHA-256 para qualquer requisito declarado.
- `EngineResourceCompatibilityEvaluator` retorna Compatible/Incompatible/Unknown; compara arquitetura, CPU ISA, logical processors, RAM física total/disponível e staging. VRAM/backend permanecem Unknown sem provider. ModelBytes é informativo e não vira estimativa de RAM/staging.
- Upgrade comparison marca mudança de requisitos de recurso e mantém aprovação humana; não promove engine, não altera scheduler, engine ativa, adapters ou layout.
- Dez testes U3c passaram no Cloud Worker e Windows: manifest válido, compatibilidade conhecida, CPU ISA ausente, espaço insuficiente, RAM física indisponível, GPU desconhecida, requisitos ausentes, valores negativos, falta de evidência e mudança no upgrade assessment.
- Artefatos Principal publicados e verificados:
- Windows x64 ID `16563222872`, 88,334,014 bytes, SHA-256 `bd874fe0744680357c04106ec213c212154a09be296849b4202cb771401f1483`.
- Portable ID `16564366623`, 88,327,169 bytes, SHA-256 `c5e1da0703e25fe5b7caaa9dfcf16f1990ee9b803c624a0a1a865666e60c0e6f`.
- Installer ID `16564278977`, 62,766,577 bytes, SHA-256 `1e9b113dc5cfbfd6ee22d0a0ef8be83b199e8aa11721667475b85090892d0c66`.
- Todos expiram em 11/03/2027. CI: https://github.com/jabesguitar/Lyravoxen/actions/runs/48863405806
- Limite da evidência: valores de RAM/VRAM/CPU dos modelos upstream não foram inventados nem preenchidos; a maioria permanece unknown. O teste é contratual/sintético, não prova pressão física real em i5/Xeon.
- Próximo lote pré-registrado: U3d — ampliar cenários de compatibilidade para arquitetura, processadores, RAM física total/disponível, storage não pronto/insuficiente, feature ISA desconhecida, avisos de recomendação e não inferência de RAM a partir do tamanho do modelo. Reutilizar HardwareCapabilityService e sampler existente; não duplicar coletor.
- Equipe permanece congelada; nenhuma alteração ou CI duplicada nela.

## 11/12/2026 — checkpoint de retomada após #3747
- Última compilação informada/validada: Windows build #3747, run `48864676392`, SHA `dbeaaa8d8363b5943e9886b2407a997b2923dc1e`, branch `feature/ai-sync-original-left`; SUCCESS 6/6 jobs e três artefatos publicados (x64 `16563558703`, portable `16564357444`, installer `16564877166`).
- U3d fechado no commit de entrada. Não repetir.
- Estado: 14C.3 implementado; 14C.4 é próxima pendência de integração entre artefato canônico JSON, evidências assinadas externas e VocalToInstrumentalAnchorMapper. Não assinar no cliente, não criar chave de fornecedor, não liberar automaticamente. Sem trust anchor legítimo, deny-all/NeedsReview.
- 14D.1.1 tem telemetria worker em snapshot via PID e exportação; faltam amostragem periódica integrada ao worker real e testes físicos i5/Xeon. Reutilizar sampler psutil existente dos Lotes 61–63.
- 14E.1 tem validador do manifesto; corpus real PT-BR autorizado e anotações independentes ainda não foram disponibilizados.
- 14B.1 permanece shadow-only por ausência de engine online de canto com endpoint/credencial validados; não inventar acesso.
- Próxima ação: implementar/testar 14C.4 em Principal, registrando antes a intenção no histórico/retomada/memória. Depois continuar somente lotes seguros e não dependentes de insumo externo.
- A branch Equipe permanece congelada até a cópia final, alterando apenas lado da navegação. Sem main, merge, Android/APK/DeX, layout, player, scheduler, timeline/cues ativos, projeção, sync manual ou fallback.
- Score acústico permanece 92/100; build/fixtures não comprovam sincronismo musical real.


## 11/12/2026 — retomada após #3749 e estimativa honesta de encerramento
- Última compilação: Windows build #3749 / run `48866928760` / SHA `64fad71f9d4a1aec458bd3d8cc928682a652eec6`, COMPLETED/SUCCESS 6/6. Jobs de sync Windows/Ubuntu, Cloud Worker, Playwright, build Windows e FlaUI Principal passaram.
- Artefatos Principal: x64 `16566835863`, portable `16564874782`, installer `16565443872` (todos não expirados na última consulta).
- #3748 falhou por CS0128/CS1061 no teste 14C.4; #3749 validou a correção e executou com sucesso os novos casos negativos. 14C.4: regressões de contrato validadas; trust de fornecedor real ainda BLOCKED.
- Usuário retirou Railway/OpenHands deste projeto, por limite/erros, e o mantém para outro projeto. Não criar tarefas/automações nem tocar nesse serviço para Lyravoxen. Agentes alternativos catalogados não estão conectados/confirmados nesta sessão; não inventar execução. GitHub Actions + GitHub MCP são os executores confirmados.
- Assistente IA já tem caminho manual: alinhamento vocal por CTC shadow, escolha de instrumental, hashes antes/depois, extração chroma/proveniência, sessão incremental e mapa candidate-only NeedsReview; nada é projetado. Falta avaliação acústica real/corpus/trust/hardware.
- Estimativa: entrega técnica da Principal + fechamento de integração review-only + espelho Equipe e compilação final: ~3 lotes internos, 2–4 slots CI adicionais (condicionais a diff e gates). Fechamento acústico real: mais 6–9 sublotes condicionais, 4–7 slots CI para integração/tests, além de corpus PT-BR autorizado, trust pack do fornecedor, duas anotações + adjudicação, campanhas cold/warm no i5 e Xeon e aceite playback/Holyrics. Não é possível garantir o término dessa segunda etapa sem os insumos externos.
- Divisão: “entrega técnica” não equivale a “sincronismo acústico validado”. O score legado 92/100 permanece inalterado.
- Principal-first e Equipe congelada; ao final copiar Principal para Equipe, alterar somente a lateral e compilar uma vez. Sem main/merge/Android/APK/DeX/layout/player/scheduler/timeline/projeção/sync manual/fallback.
- Próxima ação: examinar se existe mudança interna necessária para encadear a evidência externa em 14F; se não houver, não criar trabalho artificial e preparar checklist da cópia final Equipe.


## 11/12/2026 — 14F.3 enviado: regressões de guarda da sessão incremental
- O usuário autorizou avançar lotes em sequência sem pedir confirmação a cada etapa. Railway/OpenHands continua explicitamente excluído do Lyravoxen; não iniciar tarefas nele. Não afirmar que agentes alternativos estão ativos sem conectores/sessões confirmados.
- Novo arquivo `tests/PlaybackReferenceMapper.Tests/IncrementalVocalPlaybackGuardRegressionTests.cs` adicionado no commit `6e9db8524ff3ed1f215de2a969c2c4eb0dacfa6d`; suite registrada no entrypoint `Program.cs` no commit `f15c45cb727d25604b935d01efc05da868c84a58`.
- Casos adicionados 14F.3: rejeição de playbackId incorreto; track identity incorreta; cancelamento antes da extração sem publicar mapa; proveniência do playback divergente depois de alteração de frames; revisão de letra divergente; vocal source divergente. Todos exigem ausência de mapa publicável e motivo/state esperado. Estes são testes de regressão sintéticos do contrato, não prova de sincronismo musical real.
- CI do novo SHA ainda não apareceu na última consulta imediatamente após os commits; deve ser aguardada/inspecionada antes de declarar validado. O workflow é acionado por alterações em código/testes, mas ignora Markdown.
- Próximo sublote: auditar a integração dos testes 14F.3 na suíte completa e, se CI passar, avançar para validação adicional do builder/segmentação (ordem, duplicidade, identidade e fronteiras) sem promover saída a cue/projeção. Em seguida documentar o resultado e avançar outro lote.


## 11/12/2026 — 14F.4 enviado: regressões de fronteira/identidade dos segmentos
- Novo teste `tests/PlaybackReferenceMapper.Tests/VocalReferenceSegmentBoundaryRegressionTests.cs` no commit `a8228097aae7a1292eb38916481d518500596339`, registrado em `Program.cs` no commit `a6d5936ea6a15d65a2cc7948b5885d95560d3073`.
- Casos 14F.4: normalização determinística de spans fora de ordem; rejeição de reentrada da mesma estrofe após ocorrência posterior; aceitação de fronteiras adjacentes; rejeição de identidade de seção negativa; rejeição de fronteiras temporais não finitas. Mantém o builder sem alteração de timeline/projeção.
- 14F.3 (commits `6e9db852` e `f15c45cb`) e 14F.4 agora estão enfileirados no workflow Windows. #3750 e #3751 foram observados em andamento/pendente; não declarar nenhum deles verde até o resultado final. O commit #3752 deve ser inspecionado após a conclusão da fila.
- Próxima sequência: aguardar os gates, corrigir exclusivamente falhas reproduzíveis, depois avançar para revisão final de integração e preparação da cópia Equipe. Nenhum dado sintético será contado como sincronismo real.


## 11/12/2026 — CI terminal 14F.3/14F.4 e pré-registro 14F.5
- Pedido do usuário: acelerar os lotes ao máximo nesta sessão, sem reiniciar o projeto, sem pedir autorização repetida e sem comprometer os gates de qualidade.
- Verificação terminal do workflow #3753 / run `48868906981` / SHA `a6d5936ea6a15d65a2cc7948b5885d95560d3073`: **SUCCESS 6/6**. Playwright, Cloud Worker, Sync Windows, Sync Ubuntu, build Windows e Desktop UI smoke Principal/FlaUI concluídos com sucesso. O job FlaUI terminou SUCCESS; steps 1–11 concluídos.
- A mesma rodada validou a suite 14F.3 registrada em `f15c45cb727d25604b935d01ef05da868c84a58` e 14F.4 registrada em `a6d5936ea6a15d65a2cc7948b5885d95560d3073`. Run anterior #3750 / `48868782577` também terminou SUCCESS 6/6, mas o gate integrado de ambos é #3753.
- 14F.3: seis regressões de vínculo/proveniência/cancelamento da sessão incremental; 14F.4: cinco regressões de normalização/identidade/fronteiras de segmentos. São provas contratuais sintéticas; não elevam score acústico nem comprovam alinhamento de canto real.
- Pré-registro do próximo sublote 14F.5: adicionar testes de contrato para `PlaybackReferenceMapper` cobrindo interpolação dentro do intervalo, inclusão dos limites, recusa de extrapolação, rejeição de mapa inválido/não monotônico e preservação do estado `NeedsReview`/candidate-only. Reutilizar o mapper existente; não alterar algoritmo de produção, timeline, cues, projeção, player, scheduler, layout ou trust provider. Confirmar comportamento atual antes de codificar; se o código já cumprir integralmente os casos, registrar auditoria sem patch artificial.
- Próxima ação: após este pré-registro, implementar somente a suíte isolada 14F.5 se houver lacuna verificável; executar CI Principal e registrar SHA/resultado. Equipe permanece congelada até cópia final; sem main/merge/Android/APK/DeX.


## 11/12/2026 — 14F.5 implementado; validação CI pendente
- Após o pré-registro e confirmação de que faltavam testes explícitos de fronteira, foi adicionada a suíte `tests/PlaybackReferenceMapper.Tests/PlaybackReferenceMapperBoundaryContractRegressionTests.cs` no commit `be34d95a5326863885ac6ccd1f89cd4106f3f083`.
- A suíte cobre: interpolação inclusiva no primeiro/último anchor; rejeição de mapa nulo/não comparável; timestamps não finitos; menos que quatro anchors; gaps acima do limite de continuidade; mantém `NeedsReview` e não altera o mapper de produção.
- Registro no entrypoint `tests/PlaybackReferenceMapper.Tests/Program.cs`: commit `098f03c664452d8a51b240d4722e153deabeca0f`.
- Workflow #3754 / run `48871611802` foi observado em execução no commit de criação do arquivo. Como o registro no entrypoint ocorreu no commit subsequente, não considerar a suíte 14F.5 validada até localizar e aguardar a CI correspondente ao SHA `098f03c664452d8a51b240d4722e153deabeca0f` (ou confirmar que o run incorpora esse SHA). Não fazer pushes concorrentes enquanto o workflow serializado estiver em andamento.
- Natureza da evidência: regressões determinísticas do contrato de interpolação; não são gravações reais, não validam canto/tempo acústico e não alteram score 92/100. Sem mudança em produção, UI, timeline, cues, projeção, player, scheduler, trust provider, layout, Equipe ou main.
- Próxima ação: aguardar CI do SHA com o registro incluído, corrigir apenas falhas reproduzíveis e depois executar auditoria final do fluxo candidate-only e checklist de cópia final Principal→Equipe.


## 11/12/2026 — resultado final 14F.3/14F.4 (#3753)
- Run #3753 `48868906981`, SHA `a6d5936ea6a15d65a2cc7948b5885d95560d3073`: **SUCCESS 6/6**; FlaUI Principal finalizado SUCCESS. O workflow integrou as regressões 14F.3 e 14F.4.
- Artefatos da Principal publicados e confirmados não expirados: Windows x64 ID `16566268887` (88,334,025 bytes); portable ID `16567712888` (88,327,250 bytes); installer ID `16567638420` (62,776,977 bytes). Expiração informada: 11/03/2027 20:27:01 UTC.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48868906981
- Estes resultados validam CI/build/UI smoke e testes sintéticos de contrato; não substituem corpus acústico PT-BR, assinatura/trust de fornecedor, campanhas físicas i5/Xeon ou aceite Holyrics.


## 11/12/2026 — 14F.5 validado (#3755) e pré-registro 14F.6
- Run #3755 / `48871626273` / SHA `098f03c664452d8a51b240d4722e153deabeca0f`: **SUCCESS 6/6**. Testes Sync Windows/Ubuntu, Cloud Worker, Playwright, build Windows e Desktop UI smoke Principal/FlaUI aprovados.
- Os sete cenários 14F.5 aparecem explicitamente como OK no log Windows: mapper review-only; limites inicial/final inclusivos; mapa nulo/não comparável; timestamps não finitos; anchors insuficientes; gap acima do limite de continuidade. O teste mantém o resultado NeedsReview; nenhuma alteração no mapper de produção.
- Artefatos Principal publicados e confirmados não expirados: x64 ID `16567708907` (88,334,023 bytes); portable ID `16567394506` (88,327,297 bytes); installer ID `16570181123` (62,771,557 bytes). Expiração: 11/03/2027 20:42:30 UTC.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48871626273
- 14F.3, 14F.4 e 14F.5 têm CI terminal SUCCESS; são contratos/testes determinísticos e não constituem prova acústica real.
- Pré-registro 14F.6: reforçar cancelamento cooperativo no `VocalPlaybackIncrementalSessionOrchestrator`: verificar CancellationToken imediatamente após cada extração (vocal e playback), antes/depois do alinhamento síncrono e antes da publicação/transição Ready. Adicionar regressões em que o extrator cancela a sessão durante a extração vocal e durante a extração instrumental, mesmo que retorne frames; assegurar estado Cancelled, mapa nulo, e que a fase seguinte não execute quando a sessão já estiver cancelada. Não alterar UI, player, scheduler, timeline, cues, projeção, trust provider, thresholds, layouts ou Equipe.
- Motivo: inspeção do orquestrador mostrou que o token era verificado no início e passado ao extrator, mas não era verificado explicitamente depois que o extrator retornava. Um extrator que completasse mesmo após cancelamento poderia permitir trabalho subsequente/candidato obsoleto. Patch pequeno e fail-safe.
- Sequência: registrar intenção antes do patch; implementar 14F.6 em Principal; CI sequencial; registrar SHA e resultado terminal. Não empilhar pushes durante CI.


## 11/12/2026 — 14F.6 validado (#3756/#3757); pré-registro 14F.7
- Implementação 14F.6 no orquestrador: commit `590bbb3b440a5e6fac075c13fb5f47d400155972`; verifica cancelamento imediatamente após extração vocal/instrumental, antes/depois do alinhamento e antes da publicação/transição Ready.
- Testes 14F.6: commit `577f01c6a5e28604db944b7d44d9e909614eded1`; dois cenários novos demonstram que cancelamento durante extração vocal impede extração instrumental e que cancelamento durante extração instrumental impede alinhamento. Ambos exigem estado Cancelled e mapa nulo.
- CI #3756 / run `48874978813` / SHA `590bbb3b440a5e6fac075c13fb5f47d400155972`: SUCCESS 6/6, incluindo Sync Windows/Ubuntu, Cloud Worker, Playwright, build Principal e FlaUI. Este SHA contém a correção de produção, mas ainda não a suíte nova 14F.6.
- CI #3757 / run `48875003984` / SHA `577f01c6a5e28604db944b7d44d9e909614eded1`: **SUCCESS 6/6**; logs Windows confirmam explicitamente os dois casos 14F.6 OK. Inclui Cloud Worker, Playwright, Sync Windows/Ubuntu, build e FlaUI.
- Artefatos Principal #3757, não expirados: x64 ID `16569458315` (88,334,088 bytes); portable ID `16570151325` (88,327,442 bytes); installer ID `16569523201` (62,766,098 bytes). Expiração: 11/03/2027 21:02:13 UTC. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48875003984
- Limite: CI/testes sintéticos validam o comportamento de cancelamento, não sincronismo acústico real nem reprodução ao vivo durante processamento.
- Pré-registro 14F.7: corrigir o contrato `AiSyncIncrementalSessionContract.CanStartPlayback`, que atualmente permite iniciar apenas em AligningVocal/MappingPlayback/Ready e nega ExtractingAudio mesmo após progresso mensurável. A exigência documentada do usuário permite começar a tocar com 10%, 20%, 50% etc. Ajustar somente o contrato para permitir início em ExtractingAudio quando `TotalWorkUnits > 0` e `CompletedWorkUnits > 0`; manter Queued/0% bloqueado. Adicionar testes de 0%, 10% e 20%; manter `CanPublishValidatedBlock` restrito a MappingPlayback/Ready e a bloco validado. Não alterar player, scheduler, timeline, cues, projeção, UI ou layouts. Esta etapa é de contrato e não será descrita como integração de playback real.


## 11/12/2026 — 14F.7 validado (#3758/#3759); pré-registro 14F.8
- 14F.7 produção: `AiSyncIncrementalSessionContract.CanStartPlayback` agora permite iniciar durante `ExtractingAudio` somente quando `TotalWorkUnits > 0` e `CompletedWorkUnits > 0`; 0% e estado Queued continuam bloqueados. Commit `7bd8921d5d487819fae131a152baed382d29fff4`.
- Testes em `AiSyncIncrementalSessionContractTests.cs`: 0%, 10%, 20% e separação entre autorização de iniciar playback e publicação de blocos. Commit `9f2d7116530f97c074c482711aef0b3f1c9d0acf`; a classe é chamada pelo runner `tests/Lyravoxen.TimelineTests/Program.cs`.
- CI #3758 / run `48877251393` / SHA `7bd8921d5d487819fae131a152baed382d29fff4`: SUCCESS 6/6 (sync Windows/Ubuntu, Cloud Worker, Playwright, build Principal e FlaUI).
- CI #3759 / run `48877277461` / SHA `9f2d7116530f97c074c482711aef0b3f1c9d0acf`: **SUCCESS 6/6**; o passo `Test cue timeline` executou o runner que chama `AiSyncIncrementalSessionContractTests.Run()` e terminou sem exceção; build Windows e FlaUI também passaram.
- Artefatos Principal #3759, não expirados: x64 ID `16572235833` (88,334,151 bytes); portable ID `16571595647` (88,327,717 bytes); installer ID `16571536134` (62,777,861 bytes). Expiração 11/03/2027 21:15:21 UTC. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48877277461
- Limite: 14F.7 atualiza o contrato de prontidão, não integra o controle ao botão/player em runtime. A reprodução efetiva enquanto o AI Studio processa ainda exige verificação de caller; não alterar player/scheduler nesta frente sem lote específico.
- Pré-registro 14F.8: reforçar separação entre início antecipado de playback e publicação de candidato. Testar que `CanPublishBoundCandidate` recusa estado `ExtractingAudio` mesmo com 10% e binding/proveniência válidos; recusa também `Abstained`, `Cancelled` e `Failed`; manter somente MappingPlayback/Ready com bloco validado. Teste isolado em `AiSyncIncrementalSessionContractTests`; sem alteração de produção, UI, player, scheduler, timeline, cues ou projeção.


## 11/12/2026 — 14F.8 confirmado (#3760) e início da prontidão para áudio real
- HEAD Principal: `07cca81c618e2412ac69c90ad230e35daf43d019`; commit pai documental `18a8e5f967c648617a3901537d8b530e66e5f4c2`. Branch: `feature/ai-sync-original-left`.
- Commit de código/teste `07cca81c`: `test(sync): separate early playback from bound candidate publication`; alterou somente `tests/Lyravoxen.TimelineTests/AiSyncIncrementalSessionContractTests.cs`. O runner `tests/Lyravoxen.TimelineTests/Program.cs` já chama esta suíte.
- 14F.8: confirma playback antecipado em `ExtractingAudio` com 10% mas impede publicação de candidato ligado; também rejeita `Abstained`, `Failed` e `Cancelled`. O gate positivo continua exigindo `MappingPlayback/Ready`, binding/proveniência completos e bloco validado. Nenhuma mudança de produção/player/UI/timeline/cues/projeção.
- CI #3760 / run `48879992163` / commit `07cca81c`: **SUCCESS 6/6**, concluída em 11/12/2026 21:37:15 UTC. Jobs: Sync Windows SUCCESS, Sync Ubuntu SUCCESS, Cloud Worker SUCCESS, Playwright SUCCESS, Windows build SUCCESS, Desktop UI smoke Principal/FlaUI SUCCESS. URL: https://github.com/jabesguitar/Lyravoxen/actions/runs/48879992163
- Artefatos #3760 publicados e não expirados (expiração 11/03/2027 21:31:07 UTC): Windows x64 ID `16570229050`, 88,334,144 bytes; portable ID `16571497250`, 88,327,462 bytes; installer ID `16571278099`, 62,763,050 bytes. A etapa de verificação dos três artefatos terminou SUCCESS.
- #3759 / run `48877277461` permanece SUCCESS 6/6 para o contrato anterior 14F.7; o lote 14F.8 foi o commit seguinte de teste.
- Auditoria da chamada AI Studio: `MainWindow.AiStudioWorkspace.cs` extrai vocal e playback antes de criar o `VocalPlaybackIncrementalSessionOrchestrator`; a função extratora injetada entrega ao orquestrador quadros já extraídos. Portanto, testes 14F.7/14F.8 validam apenas o contrato de estados e gates, não provam playback real concorrente com extração acústica no caller.
- Próximos gates reais, sem corpus inventado: (14A) trust anchor/manifesto legítimo e verificável do fornecedor; (14E) pelo menos 3 músicas/gravações PT-BR distintas com autorização/licença/consentimento e pares vocal + playback instrumental; dois anotadores independentes por palavra, adjudicação e holdout separado por música/arranjo. Executar `tools/whisperx-aligner/run_validation_batch.py` com modelo/ambiente offline já verificado e sem baixar modelos nesta fase; completar identidades section_id/occurrence_id/layer nos CSVs e rodar `annotations_to_json.py` e `evaluate_alignment.py --require-identities`. Medir cobertura, WER/CER, omissões/extras, erro onset/offset/ponto médio mediana/P95/máximo e drift.
- (14D) medir nos computadores físicos Intel i5 e Xeon de destino, com modelo/geração, CPU/ISA, RAM, GPU, Windows, três repetições cold/warm e CSV/JSON. Reutilizar `run_validation_batch.py` e seu sampler psutil; não duplicar sampler nem inferir resultado pela CI hospedada.
- (14F) depois dos gates anteriores, testar no Windows/Holyrics com início de playback enquanto processamento está em curso, seek/restart, correspondência vocal→instrumental e projeção; nenhuma cue deve ser aplicada automaticamente sem revisão/aceite humano.
- Progresso: não recalcular score/percentual por CI. Score acústico oficial permanece **92/100**; os pontos acústicos e de aceite físico continuam BLOCKED/PENDENTES até evidência real adjudicada e execução física.
- Aceleração: #3760 usou cinco jobs CI em paralelo antes do FlaUI e concluiu 6/6; não há baseline comparável para declarar ganho 80–90%. Railway/OpenHands está expressamente excluído pelo usuário: as automações consultadas estão desabilitadas e houve erro 402 de limite de uso; não reativar/criar automação. Nenhum agente externo gratuito adicional está conectado/verificado neste contexto.
- Preservar: não alterar main, feature/ai-sync-equipe-right, Android/APK/DeX, UI/layout/player/scheduler/timeline/cues/projeção/manual sync/fallback nesta etapa. Principal-first.


## 11/12/2026 — Decisão operacional: Railway suspensa por limite de tokens; execução assistida continua
- Pedido do usuário: a Railway consumiu/atingiu o limite de tokens e o uso dela neste projeto fica suspenso. Não iniciar, reativar, recriar nem agendar tarefas Railway/OpenHands para Lyravoxen até nova autorização explícita do usuário e confirmação de quota disponível. Preservar a infraestrutura/projetos Railway não relacionados.
- A suspensão é do executor Railway, não significa abandonar nem apagar o projeto Lyravoxen. A continuidade técnica fica pausada quanto a agentes Railway, mas o trabalho pode avançar nesta sessão por GitHub MCP e CI existente, quando a tarefa puder ser executada e validada por essas ferramentas. Não prometer execução autônoma entre conversas.
- Distribuição de trabalho aprovada: assistente ChatGPT assume a maior parte do trabalho pesado — auditoria de código, análise de dependências, planejamento, implementação/revisão de patches via integração autorizada, testes possíveis, leitura de logs, correção e integração. Agentes externos só podem receber tarefas quando estiverem realmente conectados, com quota gratuita/limite confirmado e autorização de repositório; nunca presumir disponibilidade.
- Delegação inteligente: agentes especializados recebem tarefas pequenas, independentes, delimitadas por arquivos e sem sobreposição (ex.: auditoria read-only, revisão de testes, pesquisa de documentação/licenças, análise de logs, revisão de segurança). Assistente mantém arquitetura, integração, decisões técnicas, regressões, validação final e controle de qualidade. Não disparar serviços pagos nem usar Railway tokens.
- Não inventar agentes gratuitos ativos. Estado verificado nesta sessão: Railway/OpenHands estava online, porém tarefas Claude Sonnet 5.5 retornaram 402 Payment Required / Agent usage limit reached; portanto indisponível para nova execução. GitHub MCP permanece disponível para leitura/escrita conforme permissões da integração; GitHub Actions é executor de CI, não agente de codificação.
- Prioridade de lotes: continuar Principal-first em `feature/ai-sync-original-left`, sem tocar `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX ou layouts protegidos. Enviar lotes pequenos, sequenciais e auditáveis, agrupando somente tarefas independentes; aguardar CI terminal antes de empilhar alteração dependente.
- Para próximos projetos: antes de iniciar, apresentar ao usuário o catálogo de agentes/ferramentas realmente disponíveis naquele momento, distinguindo gratuitos, pagos, conectados, desconectados e sujeitos a quota. Perguntar se deseja utilizá-los; não instalar, autorizar, comprar ou iniciar serviços sem consentimento. Preferência operacional: assistente como executor principal e agentes como especialistas auxiliares, sem dependência de Railway.
- Estado do projeto no momento desta decisão: HEAD Principal `cfebe4f4ac8c620969554a3381bc501fb82bb6f3`; último CI #3760 SUCCESS 6/6; score acústico oficial 92/100 sem alteração. Próximos gates ainda dependem de corpus PT-BR autorizado, manifesto/trust anchor verificável e testes físicos i5/Xeon/Holyrics. CI sintético não substitui validação acústica real.
- Esta decisão registra uma preferência operacional do usuário; não altera por si só a arquitetura, os requisitos acústicos ou os critérios de aceite.


## 11/12/2026 — Bloco 1 em execução: fechar lacuna de regressão 14F.8
- Pedido confirmado nesta retomada: avançar sem solicitar novo comando entre etapas seguras; trabalhar na Principal `feature/ai-sync-original-left`.
- Auditoria do contrato `AiSyncIncrementalSessionContract.CanPublishBoundCandidate` confirmou que a produção já restringe publicação a `MappingPlayback` ou `Ready`, com binding completo, revisão, fontes, hashes/proveniência e bloco validado. Não alterar esse comportamento.
- Lacuna objetiva: `AiSyncIncrementalSessionContractTests.Run()` já cobre rejeição de `ExtractingAudio`, `Abstained` e `Failed` em 14F.8, mas não contém a regressão explícita para `Cancelled`, embora a fila 14F.8 exija esse caso.
- Intenção pré-registrada: acrescentar teste de regressão para `Cancelled` usando sessão bound, comprovando simultaneamente que `CanPublishBoundCandidate` e `CanStartPlayback` negam uma sessão cancelada. Alterar somente `tests/Lyravoxen.TimelineTests/AiSyncIncrementalSessionContractTests.cs`; não tocar produção, player, scheduler, timeline, cues, UI, layouts, main, Equipe ou Android.
- Aceite: o runner Timeline executa a nova assertion; CI da Principal deve concluir os jobs aplicáveis. Trata-se de cobertura contratual, não de prova de sincronismo acústico real. Score permanece 92/100.


## 11/12/2026 — Próximo bloco pré-registrado: 14F.9, caller real de playback incremental
- Após o fechamento da CI #3761, avançar sem aguardar nova ordem para auditar a ligação do contrato 14F ao fluxo de reprodução real.
- Evidência de partida: `MainWindow.AiStudioWorkspace.cs` extrai vocal e playback antes de criar `VocalPlaybackIncrementalSessionOrchestrator`; o orquestrador recebe frames já extraídos por delegate. O contrato `CanStartPlayback` não aparece conectado nesse caller. A operação é assíncrona e não desabilita explicitamente os controles gerais do player neste trecho, mas isso não prova integração funcional do início de playback com progresso medido.
- Intenção: rastrear o caminho de playback efetivo (Ao Vivo/player), estados/controles durante extração e pontos de cancelamento; determinar se o playback independente permanece disponível durante a operação. Só então implementar a menor ponte mensurável e testável, sem assumir que a permissão do contrato inicia o player.
- Arquivos candidatos: `MainWindow.AiStudioWorkspace.cs`, `VocalPlaybackIncrementalSessionOrchestrator.cs`, contrato e testes Timeline diretamente relacionados. Alterar somente após confirmar chamadas e APIs reais.
- Critérios: playback não pode ser iniciado automaticamente por mera permissão; início manual deve permanecer responsivo durante extração; progresso só pode ser reportado a partir de trabalho efetivamente concluído; nenhuma publicação de bloco durante ExtractingAudio; cancelar/abster/falhar impede publicação; manter NeedsReview e timeline original.
- Fora de escopo: não mudar layouts, player geral, scheduler, cues ativas, projeção, sync manual/fallback, Equipe, main, Android/APK/DeX. Nenhum áudio/corpus autorizado ou hardware físico será presumido. Score acústico permanece 92/100.


## 11/12/2026 — 14F.9.1 publicado: testes de cancelamento/falha durante extração
- Commit de teste `c47d7ad31a71eef99f67fbc9041c033b47e94691` acrescenta cobertura ao `VocalPlaybackIncrementalSessionOrchestratorTests`.
- Novo caso cancela a operação durante a extração do playback, depois da extração vocal concluída: exige estado terminal Cancelled, progresso medido 1/4 (25%), sem mapa e sem candidato comparável.
- Novo caso injeta falha IO durante extração do playback: exige estado Failed, preserva 1/4 unidade concluída e bloqueia mapa/candidato.
- Estes testes exercitam transições reais do orquestrador com fixtures sintéticas; não comprovam alinhamento acústico real, desempenho físico ou integração do botão/player.
- CI do commit deve concluir antes de declarar cobertura validada. Score acústico oficial permanece 92/100.

## 11/12/2026 — 14F.9.2 publicado: rejeição antes de abrir áudio
- Commit `617f420275d212781f894de87af30a28874dc841` acrescenta uma regressão: playbackId divergente deve retornar `session_binding_or_source_mismatch` antes de chamar qualquer extractor de áudio.
- Em conjunto com 14F.9.1, cobertura agora verifica: cancelamento no início, cancelamento durante a segunda extração, falha IO durante extração, divergência de revisão da letra, divergência de playback e mismatch de proveniência.
- Todos são testes de contrato/orquestração com fixtures sintéticas; não equivalem a gravação autorizada, prova acústica, integração do player nem medição física. Score acústico oficial permanece 92/100.
- CI do commit `617f420...` pendente de conclusão; não declarar sucesso antes do estado terminal.

## 11/12/2026 — 14F.9.3: extração vocal vazia falha em modo fechado
- Commit de teste: `511854578e7534fa9f44368d7511f3ef42bcf1d4`.
- Regressão adicionada em `VocalPlaybackIncrementalSessionOrchestratorTests.cs`: quando o extrator retorna sequência vocal vazia, a operação termina em `Failed` com `session_failed_ArgumentException`, mantém progresso em 0/4, não chama a extração do playback e não publica mapa/candidato.
- A alteração cobre uma entrada estruturalmente inválida na fronteira do extrator; não altera produção nem relaxa os gates de proveniência.
- CI da nova revisão deve concluir antes de marcar o teste como validado. Fixtures sintéticas não representam sincronismo acústico real. Score acústico oficial permanece 92/100.


## 11/12/2026 — Pré-registro e correção FlaUI #3764 (smoke UI Principal)
- Pedido do usuário nesta retomada: contextualizar a build #3764 e continuar a execução sequencial dos lotes; fonte da verdade é o GitHub, sem confirmação intermediária.
- Evidência terminal #3764 / run 48884902226 / SHA de checkout 511854578e7534fa9f44368d7511f3ef42bcf1d4: sync Windows SUCCESS, sync Ubuntu SUCCESS, Cloud Worker SUCCESS, Playwright SUCCESS, build Windows SUCCESS (inclui geração de x64/portable/installer e verificação de artefatos); falhou exclusivamente Desktop UI smoke test (Principal/FlaUI).
- Log exato: FlaUI.Core.Tools.Com.Call → FlaUI.UIA3.UIA3Automation.FromHandle(IntPtr hwnd) → Program.cs:114, dentro do callback EnumWindows; Win32 0x800705B4 (timeout). Download do artefato e SHA-256 passaram. Portanto a regressão é do harness de UI Automation, não do motor sync nem da extração vocal vazia 14F.9.3.
- Intenção pré-registrada antes do patch: alterar somente tests/Lyravoxen.DesktopUiSmokeTests/Program.cs; coletar HWNDs/títulos do PID exclusivamente via Win32 dentro de EnumWindows e realizar automation.FromHandle após o callback retornar. Preservar título esperado, PID, timeout total, estado enabled, diagnóstico, encerramento do processo e demais subsistemas.
- Critério de aceite: compile e execute o smoke test FlaUI no Windows runner; em paralelo, preservar testes Sync Windows/Ubuntu, Cloud Worker, Playwright e build/artifacts. Não aumentar artificialmente timeout nem remover o gate UI.
- Fora do escopo: produção WPF, UI/XAML/layout, player, scheduler, timeline/cues, projeção/Holyrics, sync manual/fallback, IA/extração, Equipe, main, Android/APK/DeX.
- Status: patch aplicado nesta revisão, CI ainda não executada; nenhuma validação declarada. Score acústico oficial continua 92/100; falha de harness não altera evidência acústica.

## 11/12/2026 — 14F.9.3 + correção do harness FlaUI (#3764 → #3765 SUCCESS)
- Branch Principal: feature/ai-sync-original-left. Commit de código/teste sync: 511854578e7534fa9f44368d7511f3ef42bcf1d4 adicionou regressão fail-closed: extração vocal vazia termina em Failed / session_failed_ArgumentException, preserva progresso 0/4, não extrai playback e não publica mapa/candidato. Isto não foi a causa da falha #3764.
- Diagnóstico #3764 / run 48884902226: cinco jobs/gates de base e build Windows SUCCESS; falhou exclusivamente Desktop UI smoke test (Principal / FlaUI). Log mostrou Win32 0x800705B4 em UIA3Automation.FromHandle dentro do callback EnumWindows (Program.cs:114). O executável publicado/artefato baixado e seu SHA-256 passaram.
- Correção isolada do harness em tests/Lyravoxen.DesktopUiSmokeTests/Program.cs: EnumWindows agora coleta somente HWND/título/PID via Win32; chamadas FlaUI FromHandle foram movidas para depois da enumeração, preservando prazo 90s, título Estúdio de Letras, PID, enabled, diagnóstico e cleanup. Nenhuma alteração em produção WPF, UI, player, scheduler, timeline/cues, projeção, extração, engine, Equipe ou main.
- Commit da correção: 544d1e005380f0ecd7b9a99eadaf350c51ebdbe5 (fix(test): avoid FlaUI COM calls inside EnumWindows callback).
- CI #3765 / run 48887672473 / SHA 544d1e005380f0ecd7b9a99eadaf350c51ebdbe5: **SUCCESS 6/6**, concluída em 11/12/2026 22:24:03 UTC. Jobs verdes: Sync Ubuntu, Sync Windows, Playwright (form/remoto móvel), Cloud Worker, build Windows Principal e Desktop UI smoke Principal/FlaUI. O novo FlaUI localizou e validou a janela WPF; regressão #3764 resolvida.
- Artefatos Principal #3765 publicados, não expirados (expiração 11/03/2027 22:18:11 UTC): x64 ID 16575950195 (88,334,126 bytes); portable ID 16575302020 (88,327,496 bytes); installer ID 16576000378 (62,779,169 bytes). A etapa Verify three published release artifacts passou. Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/48887672473.
- O run #3763 / 48884284414 (commit 617f420) também terminou SUCCESS; #3762 / 48884201386 foi cancelado e não conta como gate verde. Não retriar #3764, pois o commit #3765 corrigiu o defeito e passou pela mesma validação.
- Próximos lotes elegíveis: seguir Principal-first e somente após #3765 terminal; auditar a fronteira de dados reais 14A/14E sem fabricar trust anchor/corpus; consolidar anotação e métricas do harness WhisperX já existente; planejar 14D somente com Intel i5/Xeon físicos disponíveis; 14F runtime/Holyrics depende de gravações autorizadas e aprovação humana. Preservar as APIs/engines e não alterar os fluxos estáveis.
- Bloqueios reais não resolvidos por esta CI: trust anchor/manifesto de fornecedor autenticável; pelo menos três gravações PT-BR distintas e autorizadas (vocal + playback), duas anotações independentes por palavra, adjudicação e holdout; acesso físico ao i5/Xeon; validação manual de playback/seek/Holyrics. Fixtures, contratos e build não provam sincronismo acústico real.
- Score acústico oficial permanece **92/100**; não recalcular percentual funcional nem declarar ganho de 5 pontos percentuais com base em smoke/build. Railway/OpenHands continua suspensa pelo usuário; não foram iniciados agentes externos. Equipe congelada até cópia final; não alterar main, merge ou Android/APK/DeX.
- Próxima ação de implementação deve ser pré-registrada antes de qualquer alteração, reutilizando adapters, scripts, samplers e ferramentas existentes; sem novo push enquanto qualquer CI Principal estiver ativa.

## 11/12/2026 — Pré-registro 14E.1b: identidades de predição explicitamente pendentes
- CI #3765 / run 48887672473 / SHA 544d1e005380f0ecd7b9a99eadaf350c51ebdbe5 terminou SUCCESS 6/6. FlaUI Principal passou após isolar UI Automation fora do callback EnumWindows; três artefatos Windows confirmados.
- Auditoria read-only do WhisperX identificou que run_validation_batch.py grava section_id/occurrence_id vazios e layer=lead nas linhas predicted_words.csv. Atribuir lead por suposição mascara a ausência de anotação e conflita com --require-identities.
- Intenção: alterar somente tools/whisperx-aligner/run_validation_batch.py e tests/whisperx_evaluator_tests.py para exportar section_id/occurrence_id/layer como NULL (colunas vazias em CSV) e adicionar regressão que exige a ausência explícita de identidade como pendente; preservar word, start, end, score, métricas, tempos, worker response, model pin, guardas de autorização e processo de execução.
- Não criar identidade a partir de ordem prevista, texto ou score. A camada vocal pode ser lead/backing/harmony/ad-lib e só anotação humana pode identificar. O avaliador --require-identities deve rejeitar predições antes da anotação. Manter avaliação não obrigatória legacy compatível.
- Fora do escopo: produção WPF, engines, orquestrador, playback, player/scheduler, timeline/cues ativa, projeção/Holyrics, layout, Equipe, main, Android/APK/DeX, pipeline offline geral. Nenhum áudio/manifesto/consentimento é criado.
- Critério: tests/whisperx_evaluator_tests.py em CI; todas as regressões atuais permanecem verdes; diff limitado aos dois arquivos; sem corpus ou timestamps sintéticos apresentados como prova musical.

## 11/12/2026 — 14E.1b implementado; CI #3766 pendente
- Pedido do usuário: continuar os lotes automaticamente e registrar cada marco na Principal.
- Auditoria: run_validation_batch.py exportava section_id/occurrence_id vazios, mas atribuía layer=lead por suposição. Isso poderia transformar uma previsão não anotada em alegação de camada lead.
- Implementação: `tools/whisperx-aligner/run_validation_batch.py` agora exporta `section_id`, `occurrence_id` e `layer` vazios até anotação humana. Preserva palavra, timestamps, score, estrutura CSV e demais resultados.
- Testes: `tests/whisperx_evaluator_tests.py` adiciona teste de regressão garantindo que identidades não anotadas permaneçam ausentes e que a avaliação estrita (`--require-identities`) rejeite a predição até anotação humana.
- Commits: export `bd19cf4287348d8ce467c1fe912d062bc83698e1`; testes `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`.
- CI #3766 / run 48889122614 foi criada no primeiro commit (SHA `bd19cf4`); ela valida o export antes do commit de teste. Branch HEAD após os dois commits: `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`. **Aguardar uma CI cujo SHA inclua o commit de testes antes de declarar 14E.1b validado.**
- Sem corpus, licença/consentimento ou anotação humana; este lote não valida áudio musical. Score acústico oficial segue 92/100. Sem alterações no worker, modelo, engine, WPF, UI, player, scheduler, timeline/cues, projeção, Equipe, main ou Android.

## 11/12/2026 — Resultado CI #3766 e espera da CI #3767 (14E.1b)
- Run #3766 / 48889122614 / SHA `bd19cf4287348d8ce467c1fe912d062bc83698e1`: **SUCCESS 6/6**. Jobs: Playwright, Sync Windows, Sync Ubuntu, Cloud Worker, Windows build Principal, Desktop UI smoke/FlaUI. O FlaUI baixou o executável publicado e validou a janela WPF; três artefatos foram gerados e verificados.
- Artefatos #3766: installer ID `16575274740`; Windows x64 ID `16574664717`; portable ID `16574024989`. Não expirados; expiração `2027-03-11T22:27:22Z`.
- #3766 foi disparado pelo commit de export `bd19cf4`, portanto não incorpora o segundo commit de teste `025f5de`. A CI #3767, com SHA `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`, está `queued` após serialização; requer resultado terminal antes de concluir 14E.1b.
- O sublote 14E.1b remove a inferência incorreta `layer=lead` no CSV previsto; as identidades `section_id`, `occurrence_id` e `layer` agora ficam vazias até anotação humana. Novo teste garante preservação da incompletude e rejeição pelo gate de identidades estritas.
- Guia `docs/14E1_CORPUS_VALIDATOR_CLI.md` atualizado no commit `0d14f54` para descrever o fix integrado e a necessidade de aguardar #3767.
- Score acústico continua 92/100; não há corpus autorizado e anotado neste repositório. CI/build não comprovam sincronismo acústico real.

## 11/12/2026 — 14E.1b validado; CI #3767 SUCCESS
- Run #3767 / `48889128092` / SHA testado `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`: **SUCCESS 6/6**, terminou 11/12/2026 22:39:24 UTC. Jobs: Sync Windows, Sync Ubuntu, Playwright, Cloud Worker, Build Windows Principal e Desktop UI smoke/FlaUI.
- O job Cloud Worker executou `tests/whisperx_evaluator_tests.py`; a regressão 14E.1b para identidades pendentes passou sem quebrar testes de score CTC, ocorrências/camadas ou medição de fases.
- `tools/whisperx-aligner/run_validation_batch.py`: `section_id`, `occurrence_id` e `layer` permanecem vazios em `predicted_words.csv` até anotação humana. Removida a atribuição presumida `layer=lead`. Palavra, timestamps e score preservados.
- `tests/whisperx_evaluator_tests.py`: teste de export pendente adicionado e executado na CI. A identidade em falta deve bloquear avaliação estrita `--require-identities`; não atribuir identidades com base em ordem prevista/texto/score.
- Artefatos #3767, não expirados; expiração `2027-03-11T22:27:24Z`: Windows x64 ID `16577245253` (88,334,127 bytes), portable ID `16576366496` (88,327,757 bytes), installer ID `16576132608` (62,782,632 bytes). Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/48889128092.
- #3766 / `48889122614` também SUCCESS 6/6 para o commit de export `bd19cf4`; #3767 valida o commit com teste `025f5de`.
- Limite de evidência: teste sintético CSV/identidade e CI não validam áudio, música, sincronismo acústico nem vocal→instrumental real. Não há corpus PT-BR autorizado, anotações independentes, holdout ou trust anchor. Score oficial permanece 92/100.

## 11/12/2026 — Pré-registro 14E.1c: chamar o avaliador estrito real no teste
- Auditoria do teste `test_predicted_csv_does_not_invent_layer_or_occurrence` mostrou que ele valida a ausência de identidades, mas duplica manualmente a regra de `--require-identities` em vez de executar o CLI real `tools/whisperx-aligner/evaluate_alignment.py`.
- Intenção: alterar somente `tests/whisperx_evaluator_tests.py`; substituir a verificação manual por subprocess real com `sys.executable`, JSON temporário e `evaluate_alignment.py --require-identities`; exigir exit code 2 e JSON status invalid_input com indicação de `predicted[0]` e os três campos. Também validar caminho anotado completo retorna zero e JSON status measured/no_matches sem alterar o avaliador.
- Reutilizar CSV pendente exportado e parser já existente; nenhuma identidade humana será inventada. Manter os outros testes e arquivos intocados; sem áudio/corpus, sem alteração a produção/engines/UI/player/scheduler/timeline/Equipe/main/Android.
- Critério: suite `tests/whisperx_evaluator_tests.py` verde no Cloud Worker CI; nova rodada Principal completa precisa concluir 6/6, incluindo build/FlaUI.

## 11/12/2026 — Lote 14E.1c validado; CI #3768 SUCCESS
- Run #3768 / `48891186680` / SHA `95082637e040babccf973cb7d1c82905e7e7d8ab`: **SUCCESS 6/6**, finalizado 11/12/2026 22:46:58 UTC. Jobs verdes: Cloud Worker, Sync Windows, Sync Ubuntu, Playwright, build Windows Principal e Desktop UI smoke/FlaUI.
- A etapa Cloud Worker `Test WhisperX evaluator diagnostics` executou `tests/whisperx_evaluator_tests.py` com o teste 14E.1c. O teste chama subprocess real `evaluate_alignment.py --require-identities`: export sem section/occurrence/layer retorna exit code 2 e `invalid_input`; cópia com as três identidades anotadas é aceita e produz relatório. CI confirmou.
- Commit de teste: `95082637e040babccf973cb7d1c82905e7e7d8ab`. O export de identidades pendentes é `bd19cf4287348d8ce467c1fe912d062bc83698e1`; o teste original 14E.1b foi `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`.
- Artefatos #3768, não expirados; expiração `2027-03-11T22:40:42Z`: Windows x64 ID `16578711026` (88,334,125 bytes), portable ID `16578051210` (88,327,567 bytes), installer ID `16579055676` (62,772,793 bytes). Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/48891186680.
- Status do sublote 14E.1: validação de contrato/export/teste/CI **concluída**. Isso não valida 14E real: não há corpus PT-BR autorizado de vocal+playback, anotação independente, adjudicação nem holdout disponíveis. Score acústico oficial continua 92/100.

## 12/12/2026 — Retomada após CI #3772 e avanço 14E.2a
- CI #3772 / run `48904111269` / SHA `65bcabf5f39fa1eb272af69fb9c458cfa90e6fab`: **SUCCESS 6/6** — Sync Windows, Sync Ubuntu, Cloud Worker, Playwright, build Windows, Desktop UI smoke/FlaUI Principal. O build também verificou inferência offline Qwen3 e publicou três artefatos Windows (x64, portable, installer); os IDs exatos devem ser consultados nos artifacts do run, não presumidos.
- O commit #3772 removeu a propriedade auxiliar `_fixtureNotice` do JSON de fixture sintética para manter o formato estrito; o aviso não deve ser embutido no schema.
- Confirmada a regra atual de `AGENTS.md`: desenvolvimento exclusivamente em `feature/ai-sync-original-left`; congelar Equipe até a cópia final. Não tocar main, Android/APK/DeX, UI/player/projeção/scheduler.
- 14E.2a já está implementado no branch: `AuthorizedSingingCorpusManifestJson.cs`, fixture `manifest.synthetic.example.json`, testes em `tests/Lyravoxen.OfflineTests/Program.cs` para round-trip, camelCase, enums textuais e rejeição fail-closed de enum/propriedade/annotations desconhecidos; o runner operacional WhisperX `cases[]` permanece separado e inalterado.
- Correção de continuidade: o checkpoint anterior citava `docs/14E2_MANIFEST_INTEROP_CONTRACT.md` e documentos 14E.2 que não existem no tree atual. Não tratá-los como fonte; os ativos concretos acima são a evidência presente. A revisão de `RETOMADA_ATUAL.md`/tree demonstra que o serializer/teste já existem; não recriar.
- Próximo sublote sugerido (14E.2b): auditar os testes existentes e fortalecer a distinção entre fixture sintética (não é autorização nem corpus elegível) e manifesto de pesquisa real; revisar sem alterar o runner operacional `cases[]`. Antes de qualquer alteração, criar registro prévio conforme AGENTS.
- Limitações externas não resolvidas: corpus real PT-BR autorizado, arquivos vocal/playback/letra privados, duas anotações independentes + adjudicação, holdout congelado por identidade de música e trust anchor ainda não fornecidos. Sem eles não há benchmark acústico real nem aceite final. Score acústico permanece 92/100.
- Verificação de agentes: Railway projeto `Lyravoxen Night Engineering` tem serviço OpenHands ativo, mas está implantado do template `dektionstudio/railway-template-images`, branch `main`, diretório `/openhands`; não está conectado ao repositório Lyravoxen nem comprovado como agente de código para esta branch. Não foi usado. Agente Hawaii excluído por instrução do usuário. A integração GitHub disponível permite commits/Actions, mas não execução local direta de testes .NET/Python nesta sessão.


## 12/12/2026 — Pré-registro obrigatório do lote 14E.2b
- Pré-registro criado antes do patch, conforme AGENTS. CI de baseline: #3772 SUCCESS 6/6, SHA `65bcabf5f39fa1eb272af69fb9c458cfa90e6fab`.
- Ativos reutilizados: serializer estrito `AuthorizedSingingCorpusManifestJson.cs`; validator de corpus; fixture sintética schema 1; testes 14E.2a em `tests/Lyravoxen.OfflineTests/Program.cs`; formato operacional WhisperX `cases[]`.
- Lacuna objetiva: os testes garantem round-trip/schema restrito, mas ainda não explicitam por asserção que valores marcadores de direitos/consentimento e paths synthetic-only não qualificam corpus real, nem que _fixtureNotice é proibido no JSON estrito.
- Patch mínimo planejado: somente o bloco de teste `TestAuthorizedSingingCorpusManifestJson` em `tests/Lyravoxen.OfflineTests/Program.cs`, adicionando asserções redigidas de marcador sintético e distinção `cases[]` versus `recordings[]`, além da rejeição de `_fixtureNotice`.
- Aceite: teste OfflineTests/CI deve provar que fixture não é autorização e que JSON operacional continua separado; nenhuma alteração no formato de produção, runner, UI, player, Equipe, main ou Android.
- Não refazer: serializer, validator, sampler, WhisperX runner, contratos de alinhamento já aprovados. Não incluir áudio, letras ou documentos de consentimento privados.


## 12/12/2026 — 14E.2b aplicado; aguardando CI
- Patch de teste em `tests/Lyravoxen.OfflineTests/Program.cs`: fixture schema 1 identifica explicitamente placeholders de direitos/consentimento e caminhos `synthetic-only/`; formato `cases[]` permanece separado de `recordings[]`; adicionada regressão para rejeitar `_fixtureNotice` como propriedade não mapeada no JSON estrito.
- Commit inicial `891c8a75d1d4067b2983c8f26e3b893458999f52` recebeu correção de escaping C# no commit `8042ee071682f8453805343f62ec45e0b233c496`; diff final confirmado mostra literal `"schemaVersion": 1` e injeção `_fixtureNotice` válidas para `String.Replace`.
- Não executado localmente: o conector GitHub usado nesta sessão não oferece execução .NET local. CI será a primeira execução real do teste após o patch. Não declarar aprovado até resultado terminal.
- Escopo permanece só teste; nenhum runner operacional, serializer, validator, mídia real, UI, player, Equipe, main ou Android alterado.
- Próxima ação: executar/verificar Windows build e, se verde, preparar 14E.2c; se falhar, inspecionar logs de OfflineTests e corrigir a causa antes de prosseguir.

## 12/12/2026 — Diagnóstico CI #3773 e correção de sintaxe
- CI #3773 / run `48906754105` / SHA `891c8a75d1d4067b2983c8f26e3b893458999f52`: job `cloud-worker-tests` FAILED na execução de `dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj -c Release`; Ubuntu Sync SUCCESS; Windows Sync/Playwright ainda estavam em execução quando consultados.
- Log exato: `Program.cs(3558)` CS1003/CS1056 por escaping extra em string C# passada a `String.Replace`; falha sintática introduzida pelo patch 14E.2b, não falha do serializer/validator.
- Correção mínima em commit `8042ee071682f8453805343f62ec45e0b233c496`: literal C# usa agora strings escapadas de forma válida e a inserção de `_fixtureNotice` é montada como JSON válido. O diff foi relido depois do patch.
- CI #3774 / run `48906773697` foi criada para o SHA `8042ee0`; no checkpoint deste registro, estava pendente/sem jobs listados. Aguardar resultado terminal para aceitar 14E.2b.
- Não criar outro lote antes de #3774 terminar. Se #3774 ainda executar SHA antigo ou falhar, consultar branch head e logs antes de nova ação.

## 12/12/2026 — Estado de fila Actions e limite de agentes
- #3773 (run `48906754105`) continua formalmente `in_progress`; job `cloud-worker-tests` falhou por CS1003/CS1056 na revisão de teste SHA `891c8a7`, Sync Ubuntu e Windows passaram, Playwright estava ativo na última consulta.
- #3774 (run `48906773697`, SHA `8042ee071682f8453805343f62ec45e0b233c496`) permanece `pending`, sem jobs iniciados. O SHA contém correção de escaping revisada; não há prova de execução/aceitação até liberar runner.
- Nenhum novo lote funcional deve ser empilhado enquanto #3773/#3774 estiverem pendentes/ativos. Sem commits adicionais neste intervalo.
- Investigação OpenHands Railway: projeto `Lyravoxen Night Engineering`, serviço `OpenHands` em execução do repositório-template `dektionstudio/railway-template-images`, branch `main`, root `/openhands`, sem repositório Lyravoxen ligado; deployment SUCCESS apenas do template. `fork_list` retornou zero forks. Não foi usado como agente do projeto; não afirmar que agentes externos codificaram/testaram.
- Hawaii permanece excluído por instrução. Conector GitHub usado nesta sessão não tem executor de shell local, embora Actions execute os gates; não inventar resultado local.

## 12/12/2026 — Snapshot de execução #3774 (ainda ativa)
- #3774 / run `48906773697` / SHA de código `8042ee071682f8453805343f62ec45e0b233c496`: status `in_progress`; jobs `cloud-worker-tests`, Playwright, Sync Ubuntu e Sync Windows em execução na consulta mais recente.
- Diff do SHA verificado: alteração apenas da expressão de strings escapadas no teste `TestAuthorizedSingingCorpusManifestJson`, corrigindo os erros CS1003/CS1056 observados em #3773.
- O HEAD da branch após registros de continuidade avançou documentalmente; #3774 testa precisamente o SHA `8042ee0`, não os commits documentais posteriores.
- Não enviar novo commit funcional nem declarar 14E.2b aprovado enquanto o resultado de #3774 não for terminal.

## 12/12/2026 — Snapshot mais recente #3774 / 14E.2b
- Run #3774 `48906773697`, SHA testado `8042ee071682f8453805343f62ec45e0b233c496`: permanece `in_progress` no último checkpoint desta sessão.
- Jobs completos SUCCESS: `cloud-worker-tests`, Playwright (incluindo teste da página remota móvel), Sync engine Ubuntu e Sync engine Windows.
- Build Windows Principal (`150412511232`): OfflineTests transacionais SUCCESS; cache Qwen3 SUCCESS; inferência real Qwen3 offline SUCCESS; cache NuGet SUCCESS; restore .NET SUCCESS; setup Rust SUCCESS; cache Cargo SUCCESS. Passo ativo: `Build native adblock engine` (sem conclusão/erro disponibilizado); build .NET, asset verification, cue timeline, x64/portable/installer e FlaUI ainda não iniciados.
- Logs do job ativo ainda não estavam publicados pelo endpoint de logs (BlobNotFound durante execução); isso não é falha de build. Não reexecutar nem empilhar outra workflow enquanto #3774 estiver ativo.
- #3773 terminal FAILURE foi causado pela sintaxe C# no commit anterior `891c8a7`; fix em `8042ee0` validou os testes de entrada e OfflineTests dos dois sistemas. 14E.2b só será fechado depois de todo o run #3774 terminar e build/FlaUI passarem.
- A branch HEAD tem commits documentais posteriores; #3774 executa o código exato de `8042ee0`. O resumo das mudanças inclui 14E.2b apenas em testes sintéticos: marcadores de direitos/consentimento como placeholders, distinção `cases[]` e `recordings[]`, rejeição de `_fixtureNotice` no serializer strict.
- Próxima ação: consultar #3774; se Rust terminar, acompanhar build/timeline/artefatos/FlaUI; se falhar, ler logs completos e corrigir apenas causa comprovada. Se SUCCESS integral, registrar artefatos e avançar 14E.2c após auditoria de lacunas; score acústico mantém 92/100.

## 12/12/2026 — #3774 SUCCESS integral e pré-registro 14E.2c
- CI #3774 / run `48906773697` / SHA de código `8042ee071682f8453805343f62ec45e0b233c496`: **SUCCESS**, seis jobs verdes, incluindo Cloud Worker, Playwright, Sync Ubuntu, Sync Windows, build Principal e Desktop UI smoke/FlaUI.
- Build Principal confirmou OfflineTests Windows, inferência real Qwen3 offline, restore .NET, setup/cache Rust/Cargo, compilação nativa AdBlock, build, verificação de assets/payload, timeline, empacotamento e publicação. Artefatos: x64 `16586913841`, portable `16586708487`, installer `16586129091`.
- 14E.2b fechado em nível de código/CI. Isso não valida alinhamento acústico de canto; corpus real PT-BR autorizado, dupla anotação/adjudicação, holdout e trust anchor continuam pendentes. Score acústico não muda (92/100).
- Pré-registro 14E.2c: somente testes OfflineTests para robustez do validador de manifesto de corpus. Alvos: hash duplicado entre assets, asset ausente/ilegível, lyrics UTF-8 inválido, caminho absoluto e rejeição de links simbólicos quando suportado. Confirmar que cada mutação é isolada e que o manifesto baseline volta a validar.
- Reutilizar `AuthorizedSingingCorpusManifestValidator.cs` sem mudar comportamento, `AuthorizedSingingCorpusManifestJson.cs`, fixture sintética e `TestAuthorizedSingingCorpusManifest` existente. Arquivo planejado: `tests/Lyravoxen.OfflineTests/Program.cs` apenas. Não tocar runner operacional `cases[]`, engine, UI/player, Equipe, main, Android/APK/DeX.
- Gate de aceite: OfflineTests/Cloud Worker + Sync Windows/Ubuntu + Playwright + build Principal + FlaUI. Se qualquer teste falhar, corrigir causa comprovada antes de novo sublote. 14E.2c é segurança do contrato sintético, não prova de autorização nem benchmark acústico.


## 12/12/2026 — Auditoria das execuções #3775–#3779 e economia de retestes
- #3775 (run 48907886223), #3776 (48907899540) e #3777 (48908134206) falharam no mesmo job/passagem `Test offline media service`; as verificações anteriores e demais jobs de entrada passaram. Logs de #3776 mostraram que o teste de conteúdo duplicado esperava `duplicate_content_hash`, mas o validador já separava o erro por asset e retornava `instrumental_duplicate_content_hash`.
- Causa-raiz: expectativa de teste desatualizada, não falha do validador. Corrigida na asserção de `tests/Lyravoxen.OfflineTests/Program.cs` pelo commit `c42e344f1060def5d9fcbca7d0fde767bd56d482`; nenhuma mudança de regra no validador.
- Run #3778 / `48908231943` no SHA `c42e344`: SUCCESS 6/6, incluindo build e FlaUI. Essa é a validação terminal da correção; não repetir #3775–#3777 nem reexecutar suites verdes sem alteração.
- Run #3779 / `48910560680` no SHA funcional `dd529a1c45248b8daf5cb1932e88cb2f825657f4`: SUCCESS 6/6. Jobs: Playwright/public form, Cloud Worker, Sync Ubuntu, Sync Windows, Windows build e FlaUI Principal. Todos os steps do build SUCCESS, incluindo OfflineTests Windows, Qwen3 offline chat smoke, AdBlock Rust, .NET build, assets/worker payload, cue timeline, portable ZIP, installer e validação dos 3 artifacts.
- #3779 também executou com sucesso os testes WhisperX evaluator diagnostics (incluindo importador ELAN EAF), Qwen3-ASR worker manifest guards, Cloudflare Worker, formulário público e página remota móvel.
- Artefatos #3779: Windows x64 `16588283068`; portable `16588508051`; installer `16588558105`.
- Este marco permite iniciar teste controlado da compilação Windows e do fluxo UI Principal, mas não comprova sincronismo cantado nem transferência vocal→instrumental real. Score acústico permanece 92/100 até corpus real PT-BR autorizado e holdout adjudicado.
- A sequência #3775–#3779 fica encerrada; o trabalho já concluído não deve ser reaberto. Não alterar validador para acomodar expectativa genérica obsoleta.


## Continuidade — 12/12/2026 (ciclo #3786 → #3792)

- Contexto: no run #3786, a compilação passou; somente `Test cue timeline` falhou. O diagnóstico foi `state=Abstained`, `reason=audio_source_missing`: o teste passava nomes de WAV inexistentes, e o orquestrador valida a existência e o hash dos arquivos antes de chamar o extrator. Não era falha de linked-source nem de compilação.
- Correção em `a341858c464bf962d6cfd920eb01b030f410fe19`: o teste cria WAVs PCM temporários para vocal e playback e verifica também que uma fonte ausente resulta em abstenção antes de qualquer extração. O run #3787 (48922005448) passou 6/6.
- Issue #167: o texto diagnóstico já existente no AI Studio mostra SHA-256 do artefato, produtor/versão, método, motivo e estado unsigned/revisão; explicita que não há assinatura independente e que o artefato não pode alimentar `VocalToInstrumentalAnchorMapper`. Não adiciona botão/layout nem aplica candidatos à timeline.
- Revisão final do diff: em relação a `dce0933ef24f7cf339c461d4da3d39ea2707aec0`, apenas `MainWindow.AiStudioWorkspace.cs` (+12) e `VocalPlaybackIncrementalSessionOrchestratorTests.cs` (+61/-12); sem reescrita líquida de line endings. Revisão no SHA de código `b2aa4567a67b78c29092c25971f5b037c4d711dc`.
- Gate final: GitHub Actions run #3792 (48924450320) terminou success 6/6: sync engine Windows e Ubuntu, cloud worker, Playwright, build Windows (incluindo Test cue timeline e artefatos) e Desktop UI smoke test/FlaUI.
- Auditorias read-only paralelas nesta sessão confirmaram: (164) o AI Studio já chama o orquestrador e não precisa de wiring duplicado; (165) ainda não há signer acústico de produção nem provisionamento/callsite de chaves confiáveis; (166) TimelineTests já compila o produtor e o orquestrador. A lacuna remanescente é autoridade legítima para assinatura e provisionamento de trust anchors.
- Manter abstenção, `NeedsReview`, bloqueio fail-closed do mapper e score acústico 92/100 até existir signer/keys de produção e validação independente. Nenhuma alteração foi feita em main, Equipe, Android, layout, cues ou projeção.


## PRÉ-REGISTRO DE CORREÇÃO — proteção contra resposta assíncrona obsoleta (12/12/2026)
- Base: código #3792, SHA `b2aa4567a67b78c29092c25971f5b037c4d711dc`; branch exclusiva `feature/ai-sync-original-left`.
- Achado reproduzível por inspeção estática: em `CheckCurrentVideoLyricsAsync`, a chamada assíncrona `TryApplyValidatedYouTubeProfileAsync` pode retornar `false` após a identidade da mídia mudar. O fluxo então continua sem revalidar token/instância/VideoId e pode escrever status, metadados ou candidata de letra na faixa nova. `UseCatalogLyrics_Click` também não confirma que a candidata pertence ao vídeo atualmente carregado.
- Correção mínima autorizada: após o await, validar token, referência da ficha e VideoId antes de qualquer continuação; associar candidata ao VideoId; limpar/inutilizar candidata e invalidar token na transição efetiva de mídia; rejeitar clique de candidata obsoleta; proteger também a mensagem de erro contra atualização tardia.
- Arquivos permitidos: `src/Lyravoxen.Desktop/MainWindow.LinkLyrics.cs` e `src/Lyravoxen.Desktop/MainWindow.xaml.cs`. Testes apenas os diretamente afetados já existentes; não criar suite paralela nem mexer em XAML/layout, player HTML, scheduler, cues/timeline, projeção, engines acústicas, Equipe, main ou Android.
- Critérios: diff mínimo; candidate antiga nunca é aplicada após troca; resultado/erro assíncrono antigo não altera UI/metadados da faixa nova; identidade da mesma música em reload também fica protegida por token/instância.
- Estado deste pré-registro: autorizado para implementação controlada, ainda não é patch nem teste concluído. Executar após confirmar HEAD e Actions; CI terminal obrigatória no SHA do patch.


## IMPLEMENTAÇÃO DO PATCH PRÉ-REGISTRADO — aguardando CI #3797 (12/12/2026)
- Patch implementado na Principal após o pré-registro: commits `e441daf92c581a3f9ce4c5cb2f1f50d84207aac5`, `1667b66337bc22d01037ebad1016800817a1d1ba`, `49008d3fcf037c0f6845fc6cf56636960a5f92e6`.
- Verificações regressivas estruturais adicionadas ao verificador existente: `b5ed48c1711c74f849cb590b746ac1215cbc61be` e ajuste de regex `d6f921ab5d92adba98468b83219116710bbd93bb`.
- Arquivos de produto alterados: `MainWindow.LinkLyrics.cs` e `MainWindow.xaml.cs`. Arquivo de teste existente alterado: `tests/csharp_lint.py`.
- Conteúdo: token + referência de objeto + VideoId revalidados após os dois awaits de perfil; candidata de catálogo vinculada ao VideoId e validada no clique; candidata e token invalidados na transição de YouTube e áudio local; exceção tardia não altera status da faixa atual.
- CI #3795 (run `48931882599`) foi cancelada pela atualização subsequente. CI #3797 (run `48931940251`) concluiu SUCCESS no SHA `d6f921ab5d92adba98468b83219116710bbd93bb`; seis jobs conferidos: Playwright/public form, Sync Ubuntu, Sync Windows, cloud-worker-tests, Windows build e Desktop UI smoke/FlaUI Principal. O patch passou os gates automatizados; teste físico de troca de faixa durante consulta permanece pendente.
- Teste físico de troca de faixa durante consulta continua pendente; verificação estática e compilação não substituem esse ensaio.


## Confirmação posterior de CI — 12/12/2026
- #3793 / run `48931862903`, SHA `e441daf92c581a3f9ce4c5cb2f1f50d84207aac5`: SUCCESS.
- #3797 / run `48931940251`, SHA `d6f921ab5d92adba98468b83219116710bbd93bb`: SUCCESS, seis jobs confirmados individualmente. O build/teste automatizado não comprova sincronismo acústico real nem substitui o teste físico de troca de faixa.
- A automação ChatGPT Night Shift aceitou uma execução manual nesta conversa. A programação nativa segue horária das 02h às 10h em America/Maceio; frequência externa de 40 minutos ainda não está configurada/validada.


## Auditoria autônoma — 12/12/2026 02:03 (BRT)
- Branch autorizada consultada: `feature/ai-sync-original-left`; commit de referência confirmado: [580672bbb0a7d4a7b7794855192e9635eab1cfef](https://github.com/jabesguitar/Lyravoxen/commit/580672bbb0a7d4a7b7794855192e9635eab1cfef), documental (“docs: record acoustic candidate CI recovery”). O código validado continua em `b2aa4567a67b78c29092c25971f5b037c4d711dc`, Windows build #3792 / run 48924450320, SUCCESS 6/6.
- Consultada a lista de runs `push` associada ao commit documental 580672: nenhum run retornado. Portanto, não há novo build para esse commit; não se disparou build redundante nem se declarou CI ativa/concluída para o tip documental.
- Releitura dos requisitos 14A–14E e do plano: a lacuna de entrega permanece confiança independente legítima (signer + chave pública provisionada pelo host) e corpus PT-BR autorizado com dupla anotação/adjudicação/holdout. A rota de candidato permanece unsigned/NeedsReview; mapper deve abster-se. Score acústico preservado em 92/100.
- Inspeção adicional da implementação WhisperX: `WhisperXRuntimeAttestationValidator` verifica status/identidade, diretório e fingerprint do modelo e hash do worker; `verify_model.py` produz esses campos e `prepare_whisperx_pt.ps1` instala/valida runtime CPU. Isso é integridade local, não assinatura de confiança, teste físico de CPU, inferência de canto nem calibração acústica. Não foi encontrada evidência nova que autorize alterar esse contrato nesta execução.
- Limitação da consulta: a integração GitHub disponível nesta execução não expôs uma listagem geral de Actions em andamento; a consulta por SHA 580672 retornou vazia. Nenhuma alteração de código nem build foi iniciada. Nenhuma mudança em main, Equipe, Android/APK/DeX, layout, player, timeline/cues ou projeção.
- Próxima ação concreta: quando houver signer independente e trust anchor legítimo provisionado, ligar a evidência assinada existente ao provider/mapper já implementado; paralelamente, executar 14E apenas com gravações PT-BR autorizadas. Não criar segundo trust store, chave efêmera de produção ou corpus presumido.


## Auditoria autônoma — 12/12/2026 03:04 BRT
- Reabertos nesta execução: `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `AGENTS.md`, requisitos 14A–14E e plano de sincronismo; branch consultada: `feature/ai-sync-original-left`.
- Último commit documental confirmado por diff: [7db594e08ba4add200190b2953ac304ecd35ce89](https://github.com/jabesguitar/Lyravoxen/commit/7db594e08ba4add200190b2953ac304ecd35ce89), alterou somente `MEMORIA_CONTINUA.md`. A consulta de runs push para esse SHA retornou vazia.
- Código validado permanece `b2aa4567a67b78c29092c25971f5b037c4d711dc`, Windows build #3792 / run 48924450320. Os seis jobs foram consultados individualmente e estão SUCCESS: Sync Ubuntu, Sync Windows, Cloud Worker, Playwright/public form, Windows build e FlaUI Principal.
- A sequência registrada continua bloqueada por dependências externas reais: signer independente e trust anchor legítimo provisionado pelo host; corpus PT-BR autorizado com dupla anotação, adjudicação e holdout; teste físico de CPU/Whisper e aceite operacional de troca de faixa. Nenhuma evidência nova permite integração segura ou alteração do score 92/100.
- Nenhum patch de código foi feito e nenhum build foi disparado. A integração disponível não ofereceu listagem global de Actions ativas; portanto não afirmo ausência global de runs concorrentes. Não foram tocados `main`, Equipe congelada, Android/APK/DeX ou superfícies protegidas.
- Próxima ação: executar a validação física no hardware/áudios autorizados quando disponíveis; até lá manter candidato unsigned em NeedsReview/abstenção e não criar signer, trust store ou corpus sintético como substituto.


## Auditoria autônoma — 12/12/2026 04:01 BRT
- HEAD da branch Principal confirmado por comparação GitHub: `bfd3f2d000eeb3da4ae0a029fa807f998b321575`; o único commit após `b911b366261d62c6e37fc20c15b35886b15dc1c2` alterou somente `MEMORIA_CONTINUA.md`. Nenhum commit funcional novo foi encontrado nesta retomada.
- Reconsultados `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `AGENTS.md`, requisitos 14A–14E e plano do Estúdio IA/SYNC. Branch autorizada permanece exclusivamente `feature/ai-sync-original-left`.
- Último SHA de código validado permanece `b2aa4567a67b78c29092c25971f5b037c4d711dc`, Windows build #3792 / run [48924450320](https://github.com/jabesguitar/Lyravoxen/actions/runs/48924450320), COMPLETED/SUCCESS. Jobs e passos foram consultados: Sync Ubuntu, Sync Windows, Cloud Worker, Playwright/public form, build Windows e Desktop UI smoke/FlaUI Principal, todos SUCCESS.
- Busca de workflow runs para o HEAD documental `bfd3f2d0` retornou vazia. Isso confirma ausência de run associada a esse SHA, não é uma listagem global de execuções ativas. Não foi possível obter uma listagem global de runs ativos por meio das ações GitHub disponíveis nesta execução; nenhum build novo foi disparado porque não houve alteração funcional.
- Decisão técnica: não criar signer, trust store ou chave de produção por conta própria. Continuam bloqueadores externos a autoridade independente de assinatura e trust anchor legítimo provisionado pelo host, corpus PT-BR autorizado com anotação dupla/adjudicação/holdout e testes físicos de CPU/Whisper e troca de faixa. Evidência unsigned continua em NeedsReview/abstenção; score acústico permanece 92/100.
- Nenhum código, UI, player, scheduler, timeline/cues, projeção, `main`, Equipe congelada ou Android/APK/DeX foi alterado. Nenhum teste acústico real foi alegado.
- Próxima ação concreta: quando o host disponibilizar o trust anchor legítimo e o worker independente, integrar assinatura ao provider/mapper existentes; em paralelo, executar aceite 14E somente com gravações PT-BR autorizadas e medições adjudicadas. Até lá, não duplicar componentes nem simular evidência.


## Auditoria automatizada — 12/12/2026, 05:00 (sem alteração funcional)
- Branch autorizada consultada: `feature/ai-sync-original-left`; confirmação de existência obtida. Foram lidos este checkpoint, MEMORIA_CONTINUA.md, AGENTS.md, o registro SYNC_INTELLIGENCE_REQUIREMENTS_AND_LOTOS_2026-12-09.md e o plano do Estúdio IA.
- A auditoria confirmou o bloqueio de confiança já registrado: o produtor emite artefato unsigned; o provider assinado depende de chaves públicas confiáveis fornecidas pelo host; não foi localizada evidência de signer independente de produção ou trust anchor provisionado. Não criar chave de teste, segundo trust store ou assinatura pelo próprio app.
- O commit `580672bbb0a7d4a7b7794855192e9635eab1cfef` foi consultado diretamente. Seu diff é documental e registra a recuperação #3787 e o build #3792; a consulta específica de Actions para esse SHA não retornou runs. Para `b2aa4567a67b78c29092c25971f5b037c4d711dc`, foi confirmado Windows build #3792 / run `48924450320`, completed/success.
- Limitação desta auditoria: a integração disponível não forneceu endpoint de listagem global de Actions por branch; portanto não foi possível provar ausência de outra execução ativa nem determinar o HEAD remoto exato da branch por essa consulta. Nenhum build novo foi disparado e nenhum arquivo de código foi alterado.
- Próxima ação: retomar somente após identificar uma lacuna de integração independente que possa ser resolvida sem signer/trust externo; manter abstenção e NeedsReview até autoridade legítima e evidência autorizada. Score acústico permanece 92/100.


## 12/12/2026 06:04 — Retomada automatizada: HEAD e CI reconciliados
- Branch autorizada consultada diretamente pelo endpoint Git ref: HEAD documental `5ac6e29e8ff96bc6757305715b27e59e26fcd7aa`. O diff desse commit altera somente `MEMORIA_CONTINUA.md`; não contém mudança de produto.
- `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `AGENTS.md`, `docs/SYNC_INTELLIGENCE_REQUIREMENTS_AND_LOTOS_2026-12-09.md` e `docs/PLANO_RECONSTRUCAO_ESTUDIO_IA_E_SYNC_PREVIO_2026-12-08.md` foram consultados na Principal.
- Actions da branch: último run identificado #3797 / `48931940251`, SHA de código `d6f921ab5d92adba98468b83219116710bbd93bb`, COMPLETED/SUCCESS. Os seis jobs foram consultados individualmente; Playwright, Sync Ubuntu, Sync Windows, Cloud Worker, build Windows e FlaUI Principal terminaram SUCCESS. Steps de timeline, inferência offline Qwen3 e publicação dos três artefatos também SUCCESS. #3793 no SHA `e441daf...` também SUCCESS; #3794–#3796 cancelados por commits posteriores. Nenhuma execução ativa apareceu na listagem recente da branch.
- HEAD atual é documental e posterior ao SHA testado #3797. Não foi disparado build: não houve alteração funcional.
- Inspeção do caminho atual: `VocalPlaybackIncrementalSessionOrchestrator` chama o produtor de candidatos e constrói apenas mapa diagnóstico/revisável; `AcousticAnchorCandidateProducer` declara explicitamente que não assina, não cria WordCue e não autoriza projeção; `SignedAcousticAnchorPairEvidenceTrustProvider` exige chaves públicas confiáveis fornecidas pelo host. Não foi acrescentada chave, signer, trust store ou caller alternativo.
- Critério de aceite bloqueado: signer/worker independente e trust anchor de produção legitimamente provisionado pelo host. Sem isso, manter UNSIGNED/NeedsReview/abstenção. Validação acústica 14E continua bloqueada também por gravações PT-BR autorizadas, duas anotações independentes, adjudicação e holdout. CPU/Whisper físico e troca real de faixa seguem pendentes do PC Windows do usuário.
- Resultado desta execução: auditoria read-only e reconciliação documental; nenhum código/teste foi alterado ou executado localmente. Score acústico oficial permanece 92/100.
- Próxima ação: quando a autoridade de assinatura e o anchor do host existirem, ligar a evidência assinada ao provider/mapper já existentes com regressão específica; em separado, executar aceite físico e 14E com corpus autorizado. Não criar substitutos sintéticos.


## 12/12/2026 — 04.1b: abstention when no runner-up exists
- Defeito confirmado: `ArrangementCandidateRanker.Rank` tratava conjunto com um único candidato como se o runner-up tivesse similaridade zero, fabricando margem top-1/top-2 sem concorrente.
- Correção mínima: `61a065dfac853c909a08aac4067cb28296ff0a0a`; conjunto unitário retorna `Ambiguous`, sem Best/RunnerUp/margem, razão `insufficient_candidates_to_establish_margin`.
- Regressão direcionada: `5684124a808dc930adf6b3f5dd088d5113b4b131`; confirma abstenção para candidato único. Testes existentes de ranking/negativos difíceis permanecem no mesmo runner.
- CI: #3798 (SHA 61a065d) `in_progress`; #3799 (SHA 5684124) `pending` na última consulta. Steps observados incluíam checkout/setup e início de testes; nenhum resultado final ainda. Build Windows completo não confirmado para estes SHAs.
- Fixtures são determinísticas; não demonstram sincronismo acústico real. Score permanece 92/100. Nenhuma UI, player, scheduler, timeline/cues ativos ou projeção foi alterada.
- Próxima ação: aguardar #3798/#3799 e corrigir falhas pela causa-raiz; então seguir ao critério 04.2 já registrado, sem repetir 04.1b.


## 12/12/2026 — Correção de regressão 04.1b após CI #3798/#3799
- Runs #3798 (run 48960498315, SHA 61a065d) e #3799 (run 48960503025, SHA 5684124) falharam ambos no job Windows build, etapa "Test cue timeline". Os jobs Sync Windows/Ubuntu, Cloud Worker e Playwright passaram nos dois runs; build/restore/native adblock/asset checks passaram, mas o teste de timeline impediu empacotamento e publicação.
- Causa-raiz confirmada nos logs: a nova regra de candidato único retornava Ambiguous antes de aplicar o limiar de similaridade. Assim, features malformadas (similaridade 0) eram classificadas Ambiguous, contrariando o contrato já testado de NoMatch. Não foi falha do parser nem motivo para enfraquecer o teste.
- Correção mínima: 5c1bbf1afe44b6ad570e12b1a831f4d601888d1d move a verificação de similaridade mínima antes da abstenção por ausência de runner-up. Um candidato único abaixo do limiar retorna NoMatch; candidato único que supera o limiar permanece Ambiguous, pois não há margem top-1/top-2.
- Regressão direcionada: db66655d947c3e95412b0d6fdde01dffe725dd45 acrescenta caso explícito de candidato único válido estruturalmente, mas abaixo do limiar; o caso malformado existente permanece ativo.
- CI do novo SHA: #3801 / 48966056430: pending/null.
- Fixtures determinísticas apenas; não demonstram sincronismo acústico real. Score permanece 92/100. UI, player, scheduler, timeline/cues ativos e projeção não foram alterados.
- Próxima ação: acompanhar o novo CI até estado terminal; se verde, fechar 04.1b e avançar para o critério 04.2 já registrado, sem repetir a suíte anterior. Se falhar, corrigir a causa-raiz pelo log.


## 12/12/2026 — Fechamento 04.1b após Windows build #3801
- CI do SHA de teste `db66655d947c3e95412b0d6fdde01dffe725dd45`: [Windows build #3801 / run 48966056430](https://github.com/jabesguitar/Lyravoxen/actions/runs/48966056430) terminou `completed/success`.
- Jobs verificados individualmente: Remote Control/Public Form Playwright, Sync Ubuntu, Cloud Worker, Sync Windows, build Windows e Desktop UI smoke/FlaUI Principal — todos SUCCESS (6/6). No build Windows passaram testes offline, inferência Qwen3 offline, build .NET, engine nativo, cue timeline, empacotamento portable/installer e verificação dos três artefatos.
- A correção de ranking 04.1b fica validada em CI: o piso de similaridade é aplicado antes da abstenção por falta de runner-up; candidato único abaixo do limiar => NoMatch; candidato único acima => Ambiguous por margem não demonstrável. A regressão específica foi incluída no SHA `db66655d`; os negativos anteriores permaneceram.
- Esta é validação de software/CI e empacotamento, não prova de identificação de cover confiável nem sincronismo acústico PT-BR. Score oficial permanece 92/100.
- Nenhuma alteração em UI/layout, player, scheduler, timeline/cues ativos, projeção, Android/APK/DeX, main ou Equipe congelada.
- Próxima ação: iniciar inspeção read-only do critério 04.2 já registrado (subsequência/covers com intro/outro variáveis, recortes e duração diferente), inventariando primeiro o matcher e os testes já existentes na Principal; não criar duplicatas nem promover mapa/timing sem validação independente.


## 12/12/2026 — CI #3871: regressão no contrato 14C.4 identificada
- HEAD auditado da Principal: `fb2773862ae6ba13da5274f033d1e46946a3ee04`; commit altera somente `tests/Lyravoxen.OfflineTests/Program.cs`.
- GitHub Actions #3871 / run `48997256760`: FAILURE. Sync Engine Ubuntu, Sync Engine Windows e Playwright SUCCESS; `cloud-worker-tests` falhou em `Test offline media service`; build e FlaUI foram SKIPPED por dependência.
- Falha exata: `TestAcousticAnchorCandidateProducer`, Program.cs linha 1156. `AcousticAnchorEvidenceArtifactValidator.TryValidate` recebeu zero anchors; o log informa `accepted=False; reason=acoustic_artifact_invalid; candidates=0; anchors=0`. Portanto, o produtor não entregou candidatos comparáveis para o fixture atual e a validação falhou no guard inicial de quantidade de âncoras.
- Auditoria de código: `AcousticAnchorCandidateProducer.ProduceFromFrames` retorna lista vazia quando `PlaybackReferenceAlignmentService.AlignSegments` não retorna mapa comparável. A integração atual usa `ChromaSubsequenceAligner.AlignTempoWarped`; a falha não foi atribuída sem evidência a serialização, assinatura ou validator. Não alterar thresholds nem afrouxar o validator para mascarar ausência de alinhamento.
- Nenhuma alteração de código nesta execução. Não havia execução ativa na branch na consulta; as dez execuções mais recentes estavam em estado terminal, sendo #3871 a mais recente.
- Próxima ação: reproduzir isoladamente o fixture de `TestAcousticAnchorCandidateProducer`, registrar `first.ReasonCode` e diagnósticos por segmento; inspecionar o resultado temporal do matcher e comparar com o contrato pré-14M.1. Corrigir a causa no matcher/fixture somente após identificar por que os dois segmentos não geram quatro anchors. Preservar falha fechada e cobertura 1:1 de 14C.4.
- Score acústico permanece 92/100. Fixtures sintéticas e CI não validam sincronismo acústico real. Permanecem pendentes gravações PT-BR autorizadas, adjudicação/holdout, signer/âncora de produção e ensaio físico.


## 12/12/2026 — correção 14C.4 e retomada da compilação
- Último commit de engenharia: `0f20ef7300109e45e47cc989e1afccbed2e0b70e` (`fix(sync): honor configured minimum reference frames`), na branch exclusiva `feature/ai-sync-original-left`.
- Diagnóstico de CI #3871 / run `48997256760`: jobs Sync Engine Ubuntu, Sync Engine Windows e Playwright passaram; `cloud-worker-tests` falhou no teste offline 14C.4, fazendo com que Build Windows e FlaUI fossem ignorados. A saída mostrou `candidates=0; anchors=0`; o produtor não recebeu mapa comparável, portanto o validator rejeitou corretamente o artefato sem âncoras.
- Causa identificada na cadeia `PlaybackReferenceAlignmentService.AlignSegments` → `ChromaSubsequenceAligner.AlignTempoWarped`: o caller permite mínimo explícito de 6 frames, mas o adapter elevava silenciosamente `MinimumPathFrames` para 8; o matcher retornava `sequence_too_short` antes de alinhar os segmentos de seis frames do fixture 14C.3.
- Correção: `MinimumPathFrames` agora respeita o `minimumReferenceFrames` validado pelo caller. O teste OfflineTests passou a exigir que o produtor gere quatro candidatos a partir dos segmentos de seis frames e imprime `ReasonCode`/diagnósticos se houver regressão. Não foram reduzidos limiares de similaridade/margem, mínimo de âncoras, validação do artefato ou confiança.
- CI #3872 / run `48997765286`, SHA `0f20ef7300109e45e47cc989e1afccbed2e0b70e`: disparada automaticamente pelo push e confirmada `in_progress` na última consulta. Ainda não há resultado final; build não deve ser declarado concluído até jobs e artefatos terminarem.
- Automação `Lyravoxen Continuous Engineering` permanece habilitada, recorrência horária. Prompt corrigido para exigir trabalho de engenharia concreto em cada execução, diagnóstico/correção de falhas e não apenas monitoramento. Uma execução imediata foi acionada nesta conversa; sua execução anterior concluiu auditoria e registro documental antes da correção acima.
- Próxima ação: acompanhar #3872; se 14C.4 passar, examinar o próximo bloqueio real e fechar a lacuna 14.3D/#3870 sem sobrepor builds. Se falhar, usar o novo diagnóstico de produtor/segmentos para corrigir a causa raiz. Não iniciar push concorrente enquanto a validação atual estiver ativa.
- Score acústico oficial permanece 92/100. Esta correção é de contrato/fixture sintético e não prova sincronismo acústico real. Permanecem necessários gravações PT-BR autorizadas, revisão independente/adjudicação, holdout, trust anchor de produção e teste físico.


## Retomada operacional — 12/12/2026 — cancelamento ponta a ponta (auditoria seguinte)

- Correção imediata 14M.2 publicada no código: `70c739c47fad584d0346ad6e7327cfc5b9cb2353`; CI #3874 / run `48999219491` está em execução. Quatro jobs já concluíram SUCCESS: Sync Windows, Sync Ubuntu, Cloud Worker e Playwright. Build Windows permanece em execução no job nativo de adblock; ainda não há conclusão geral.
- Auditoria do caminho assíncrono encontrou que `VocalPlaybackIncrementalSessionOrchestrator.AlignAsync` recebe e verifica o CancellationToken durante extração, mas chama `AcousticAnchorCandidateProducer.ProduceFromFrames` sem encaminhá-lo. O produtor chama `PlaybackReferenceAlignmentService.AlignSegments` sem token e não tem verificações nos loops de geração do artefato.
- Próxima correção identificada (não implementada): adicionar propagação opcional e retrocompatível do CancellationToken ao produtor de candidatos, encaminhar o token a `AlignSegments`, observar cancelamento antes/depois de operações de extração e durante a criação de candidatos, e encaminhá-lo a partir de `AlignAsync`. Acrescentar somente regressões pontuais para cancelamento antes do alinhamento e durante a fase produtora, sem duplicar as suítes nem alterar critérios de matching.
- Não publicar novo commit de código enquanto CI #3874 estiver ativa, para não cancelar/substituir a validação atual. Após conclusão, verificar todos os jobs; se SUCCESS, executar a correção descrita; se FAILURE, corrigir primeiro a causa observada.
- Escopo continua exclusivamente `feature/ai-sync-original-left`; Equipe congelada, sem main/merge/Android. Score acústico permanece 92/100. Fixtures sintéticas e cancelamento de contrato não comprovam sincronismo acústico real.


## 12/12/2026 — Propagação de cancelamento até o produtor de âncoras (14M.3)

- CI #3874 / run 48999219491 concluiu SUCCESS 6/6, incluindo Sync Windows/Ubuntu, Cloud Worker, Playwright, Build/artefatos e smoke test FlaUI da Principal.
- Correção implementada na branch exclusiva `feature/ai-sync-original-left`: `AcousticAnchorCandidateProducer.ProduceFromFrames` agora recebe `CancellationToken` opcional e retrocompatível, verifica cancelamento antes/depois do alinhamento e durante a criação dos candidatos, e encaminha o token a `PlaybackReferenceAlignmentService.AlignSegments`.
- `ProduceFromAudioFiles` também aceita token opcional e verifica cancelamento entre validação/hash/extrações; a API do extrator síncrono legado não foi alterada.
- `VocalPlaybackIncrementalSessionOrchestrator.AlignAsync` encaminha seu token ao produtor. Teste contratual existente `AcousticAnchorEvidenceContractTests` ganhou regressão para produtor já cancelado; não foi criada suíte paralela.
- Commits de código: produtor `948ccc4`, encaminhamento no orquestrador `41fb7a8`, regressão `58e5c42` (HEAD de código).
- CI #3875 / run 49000024805 foi iniciada no commit intermediário e permanece em execução; CI #3876 / run 49000028061 foi cancelada pela fila ao chegar o próximo push; CI #3877 / run 49000032472 está pendente para validar o HEAD completo `58e5c42`. Não criar commits de código concorrentes; aguardar a validação do HEAD final.
- Esta alteração melhora cancelamento cooperativo, não valida sincronismo acústico real, não cria assinatura/trust anchor, não aplica mapa automaticamente e não altera o score acústico oficial 92/100.


## 12/12/2026 — Auditoria read-only do fluxo Principal e fila CI

- Auditoria de `MainWindow.AiStudioWorkspace.cs` (região do fluxo vocal → instrumental): a UI já instancia `VocalPlaybackIncrementalSessionOrchestrator`, vincula os dois WAVs e a revisão de letra, chama `AlignAsync` com o token da sessão e exibe explicitamente `UNSIGNED`/não elegível para `VocalToInstrumentalAnchorMapper`. Também declara que timeline, cues ativas e projeção permanecem intactas. Não duplicar essa integração nem criar outro mapper.
- `MVocalToolkitTrustedHostComposition` recebe `hostPublicTrustAnchors` por parâmetro e delega ao `SignedAlignmentEngineTrustProvider`; `SignedAcousticAnchorPairEvidenceTrustProvider` também exige dicionário confiável fornecido pelo host. A auditoria não encontrou evidência de origem host-provisioned de produção para assinatura acústica. A decisão permanece: não criar chave automática, trust store paralelo ou aceitar chave efêmera de teste.
- CI #3875 / run 49000024805: quatro jobs de teste SUCCESS; build Windows SUCCESS, incluindo compilação, inferência Qwen3, timeline, pacote portable, instalador e verificação dos três artefatos. Smoke test FlaUI da Principal está em execução. CI #3877 / run 49000032472, para HEAD de código `58e5c42`, segue pendente na fila; não iniciar commits de código concorrentes.
- Próxima ação após gate: concluir #3875, aguardar #3877 validar o HEAD completo; corrigir falha real se houver. Depois avaliar o cancelamento cooperativo durante produção (além do teste de token pré-cancelado) sem duplicar harness. Score acústico 92/100 e critérios de evidência real permanecem inalterados.


## 12/12/2026 — CI #3877 iniciou validação integral do HEAD 58e5c42

- CI #3875 / run 49000024805 concluiu SUCCESS 6/6 (incluindo smoke test FlaUI da Principal) no commit intermediário 948ccc4.
- CI #3877 / run 49000032472 agora validou com SUCCESS os quatro jobs iniciais no HEAD de código `58e5c42a0de826313b0530e148cdb4c7d60275c6`: Cloud Worker (incluindo C# static checks, paridade IA, WhisperX/Qwen3 e worker), Sync Windows, Sync Ubuntu e Playwright (formulário público e remoto mobile). O job `build` está queued após esses quatro gates; ainda não declarar a CI completa.
- Nenhuma alteração de código adicional foi enviada após `58e5c42`; a branch contém apenas commits documentais posteriores, sem mudar o SHA de código testado. Aguardar build, artefatos e smoke test FlaUI para conclusão total.


## 12/12/2026 — validação concluída de 14M.2
- CI #3874 / run 48999219491 para o commit funcional 70c739c47fad584d0346ad6e7327cfc5b9cb2353 concluiu SUCCESS em todos os seis jobs: Sync Windows, Sync Ubuntu, Cloud Worker/Offline, Playwright, Build Windows/artefatos e FlaUI Principal.
- O teste integrado 14M.2 de cancelamento já cancelado em PlaybackReferenceAlignmentService.AlignSegments passou no job Sync Windows; o build Windows também executou testes Offline, inferência local Qwen3, build, timeline, empacotamento e publicação dos três artefatos.
- Correção validada: ThrowIfCancellationRequested no início de AlignSegments, antes de validações que poderiam retornar cedo. Teste existente preservado; nenhum limiar ou validador foi enfraquecido.
- Esta validação é de contrato/código com fixtures; não comprova sincronismo acústico PT-BR nem altera o score 92/100.
- Próxima ação: antes de avançar para 14N/14O, auditar o teste integrado de ocorrência repetida/ambiguidade no caminho AlignSegments e a fronteira candidate-only do mapper. Não criar signer, trust store ou evidência sintética de produção. A assinatura continua bloqueada por autoridade independente e trust anchor legitimamente provisionado pelo host; teste acústico real requer gravações PT-BR autorizadas, dupla anotação, adjudicação e holdout.
- Escopo respeitado: somente Principal; Equipe congelada, main, Android/APK/DeX, UI, player, scheduler, timeline ativa e projeção intocados.


---

## Auditoria de composição acústica após #3905 — 12/12/2026

### Checkpoint de CI confirmado
- Último commit de código reportado pelo usuário: `a4773b50b7a9b7743e3f01bbeb141423491a643f`.
- Run `49020898227`, Windows build #3905: COMPLETED / SUCCESS, 6/6 jobs.
- Jobs: Cloud Worker/Offline, Sync Engine Ubuntu, Sync Engine Windows, Playwright, Build Windows com offline tests/Qwen3 local/Rust AdBlock/cue timeline/portable/installer e Desktop UI Smoke/FlaUI Principal.
- A documentação de STATUS, retomada e memória foi atualizada em commits separados. Esses commits são documentação e não constituem nova validação de código.

### Auditoria do caminho acústico existente
- `VocalPlaybackIncrementalSessionOrchestrator` extrai chroma dos dois arquivos, verifica hashes/proveniência, chama `AcousticAnchorCandidateProducer`, gera `PlaybackReferenceMapper` e retorna `candidate_ready_requires_human_review`. A sessão `Ready` é apenas o estado do contrato de sessão; resultado continua `NeedsReview`, sem cues/projeção.
- `AcousticAnchorCandidateProducer` produz artefato determinístico não assinado. O código o descreve como diagnóstico/candidate-only.
- `VocalToInstrumentalAnchorMapper` exige evidência assinada e `IAcousticAnchorPairEvidenceTrustProvider`; sem provider confiável, abstém. `SignedAcousticAnchorPairEvidenceTrustProvider` verifica ECDSA, mas depende de chaves públicas provisionadas pelo host.
- `AutonomousAlignmentOrchestrator` exige `IAlignmentEngineTrustProvider` e hashes/licenças/modelo confiáveis antes de executar qualquer adapter. O adapter mVocalToolkit está implementado, mas sua composição host-side real não foi localizada nesta auditoria.
- O orquestrador incremental não chama o adapter mVocalToolkit nem o mapper assinado. Portanto, são caminhos existentes mas ainda separados; não afirmar integração de produção.

### Próxima ação técnica
1. Mapear o host composition root e os call sites da UI sem alterar layout/XAML/player/projeção.
2. Verificar como o trust provider de engines é provisionado e se pode ser reutilizado; não criar store/chave alternativa.
3. Integrar somente o passo seguro de diagnóstico/preview se houver call site compatível, mantendo candidate-only/NeedsReview. A assinatura/promovibilidade depende de signer/trust anchor externo legítimo.
4. Manter a fila finita de aceite: 14B âncoras vocais→instrumentais; 14A trust/signing legítimos; 14E corpus PT-BR autorizado com dupla anotação/adjudicação/holdout; 14D i5/Xeon físicos; 14F aceite ponta a ponta/Holyrics.

### Restrições e auxiliares
- Railway/OpenHands suspenso por instrução expressa do usuário devido a quota/token; não iniciar, reativar nem recuperar tarefas.
- GitHub MCP e Actions são os executores disponíveis nesta sessão; automação ChatGPT existente segue horária e limitada por janela. CodeRabbit instalado, mas sem review observado; Codex local sem login/workspace observados neste turno.
- Score oficial permanece 92/100, sem nova medição acústica. Não alterar main, Equipe, Android/APK/DeX, layouts, player, scheduler, timeline ativa ou projeção.


# CHECKPOINT — 12/12/2026 — CI #3910 e Turbo-Lyrics #27 concluídos

## Branch e escopo
- Branch autorizada e atual: `feature/ai-sync-original-left` (Principal).
- HEAD validado: `70efe63a8b062a6a1efc126fe7e8795bc63a438d`.
- Não alterar `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX, layouts, player, scheduler, timeline ativa ou projeção.
- Railway/OpenHands continua suspenso por falta de token/quota. Automação ChatGPT de engenharia permanece horária.

## CI terminal
- #3906 SUCCESS — run `49024497409`, SHA `69ec9db77bb8f0c4b17666877364f0559209574a`.
- #3907 SUCCESS — run `49025219297`, SHA `357ff488b3d1bb6105b68d477ec6c921f9e6b804`.
- #3908 SUCCESS 6/6 — run `49026001068`, SHA `36b5529e4f24fb0b56c5483347af87ec633d413c`.
- #3909 SUCCESS 6/6 — run `49026038883`, SHA `8ff02a8f497b370c4327691bce799bffc956d446`.
- #3910 SUCCESS 6/6 — run `49027144073`, SHA `70efe63a8b062a6a1efc126fe7e8795bc63a438d`.
- Turbo-Lyrics Windows CPU Compatibility #27 SUCCESS — run `49027143823`, mesmo SHA.

## Trabalho publicado em #3910
- 14C.4.3: 14 casos determinísticos de fronteira do artefato JSON passaram em Windows e Ubuntu (JSON vazio/null/array/truncado, campos/candidatos ausentes, tipos errados, IDs duplicados, timestamps inválidos e candidato excedente com IDs únicos).
- 14C.4.4: composição host-side compartilha snapshot consistente de trust anchors/revogações entre manifesto mVocal e evidência acústica; teste ECDSA com chave pública do host e descarte do provider no Dispose passaram.
- Turbo-Lyrics: parser agora bloqueia scores CTC individuais e agregados fora de [0,1]; regressões para score negativo, score >1 e média >1 passaram.
- Chat local: histórico aceita somente papéis user/assistant, remove null/vazio/oversized e limita contexto às últimas 12 mensagens; testes contra injeção system/developer passaram.
- Inferência real local: `LOCAL_CHAT_INFERENCE_OK: LYRAVOXEN.`
- Turbo-Lyrics #27: carregamento do checkpoint PT-BR em Windows CPU, FFmpeg WAV decode e controle negativo de silêncio rejeitado passaram.
- Build Windows, motor nativo Rust, artefatos app/ZIP/instalador e smoke FlaUI Principal passaram.

## Próxima sequência
1. 14C.4.5 — auditar call path UI/mapper: manter UNSIGNED/NeedsReview sem trust externo e provar que nenhum mapper/cue/projeção é aplicado sem evidência assinada.
2. 14B — fechar a extração/associação acústica independente vocal→instrumental e métricas por ocorrência.
3. 14A — provisionamento legítimo de trust anchor/signer externo; sem gerar chaves de produção.
4. 14E — corpus PT-BR autorizado, dupla anotação, adjudicação e holdout.
5. 14D — benchmark físico em Intel i5 e Xeon.
6. 14F — aceite ponta a ponta em playback/seek/restart/projeção/Holyrics.
7. IA integrada ao app — tornar Projetos persistente para jobs ComfyUI imagem/vídeo, com estados, logs, artefatos, retry e cancelamento seguro de jobs pendentes; preservar layout.
8. Continuar Qwen3/WhisperX/ASR e testes funcionais no Principal.

## Limites de evidência
- Score acústico oficial permanece 92/100; não houve nova medição acústica PT-BR adjudicada.
- Candidate-only/NeedsReview; nenhum sincronismo real foi promovido.
- CI verde, inferência Qwen3, carregamento do modelo CTC e fixtures sintéticas não substituem gravações cantadas autorizadas, signer externo, hardware físico e teste Holyrics real.


## Retomada técnica — 12/12/2026 — 14B extração cancelável

- HEAD de código/documentação confirmado: `a4773b50b7a9b7743e3f01bbeb141423491a643f` na Principal. Branch pesquisada e confirmada; não houve alteração de código nesta execução.
- CI #3905 / run `49020898227`: COMPLETED / SUCCESS; seis jobs concluídos: Cloud Worker/Offline, Sync Ubuntu, Sync Windows, Playwright, Build Windows (testes offline/Qwen3, build, timeline, pacotes e três artefatos) e FlaUI Principal.
- 14B.1.2: limite `maximumFrames` já é verificado antes de alocar/adicionar o frame excedente; teste com máximo 4 presente e aprovado no run acima. Não duplicar.
- Auditoria do `AcousticAnchorCandidateProducer.ProduceFromAudioFiles`: o parâmetro `extractFrames` é `Func<string, IReadOnlyList<TemporalChromaFrame>>`. O token é verificado antes/depois da chamada, mas não pode ser passado ao extrator durante a execução. Portanto, cancelamento de sessão não interrompe a extração em andamento nessa fronteira. O extrator `LocalAudioFingerprintService.ExtractTemporalChromaFrames` já aceita CancellationToken, então existe caminho técnico para corrigir sem serviço novo.
- Próximo lote concreto: adicionar overload/token-aware delegate `Func<string, CancellationToken, IReadOnlyList<TemporalChromaFrame>>`, preservar compatibilidade do overload legado (explicitamente não cancelável durante callback), atualizar o chamador real para encaminhar token e acrescentar regressão que cancela dentro do callback e comprova propagação/ausência de artefato. Antes do patch, localizar todos os call sites e o teste `AcousticAnchorEvidenceContractTests`; não duplicar harness.
- Issue #162 confirma que producer/mapper são review-only; trust anchor/signer de produção, serviço mVocalToolkit disponível e corpus PT-BR autorizado com anotação dupla/adjudicação/holdout continuam bloqueios externos. Não gerar chave local para simular confiança.
- Inventário de agentes efetivamente conectado nesta execução: GitHub MCP (leitura/commits/arquivos/Actions). GitHub Actions é CI, não agente escritor; nenhum worker de codificação/revisão independente executado. Sem atribuições fictícias.
- Score oficial 92/100, inalterado. Fixtures e CI não comprovam sincronismo acústico real.


# CHECKPOINT — 12/12/2026 — FIO-2 Projetos IA e cancelamento seguro validados

## Branch e escopo
- Branch autorizada: `feature/ai-sync-original-left` (Principal).
- HEAD validado: `d95a88241f0af6f809a43430ec0de4815c26f7d0`.
- Sem alterações em `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX, layouts, player, scheduler, timeline ativa ou projeção.
- Railway/OpenHands continua suspenso por falta de token/quota. Automação ChatGPT de engenharia permanece horária.

## CI e workflows terminais
- #3910 SUCCESS 6/6 — run `49027144073`, SHA `70efe63a8b062a6a1efc126fe7e8795bc63a438d`.
- Turbo-Lyrics Windows CPU Compatibility #27 SUCCESS — run `49027143823`; modelo CTC PT-BR em CPU, FFmpeg WAV decode e silêncio rejeitado.
- #3911 falhou apenas no gate Help coverage por quatro rótulos de Projetos sem documentação; corrigido em `MainWindow.Help.cs`.
- #3912 SUCCESS 6/6 em árvore documental intermediária, mas não contabilizado para validar FIO-2 porque sua árvore não continha o lote completo.
- #3913 SUCCESS 6/6 — run `49029254007`, SHA `89b87d3d25494554c52264d89368904d13c3c10f`; contém FIO-2 e Help coverage.
- #3914 SUCCESS 6/6 — run `49030104495`, SHA `d95a88241f0af6f809a43430ec0de4815c26f7d0`; confirmação fail-closed de cancelamento.
- #3906–#3909 também SUCCESS conforme checkpoints anteriores.

## FIO-2 — aba Projetos do Estúdio IA
- Jobs ComfyUI de imagem/vídeo persistidos atomicamente em arquivo local limitado.
- Histórico inclui tipo, motor, modelo, prompt, ID externo, estado, logs, caminhos de artefatos e timestamps.
- Aba Projetos permite atualizar estado, visualizar detalhes/logs, repetir jobs terminais, recuperar artefatos e cancelar apenas jobs pendentes.
- Nunca interrompe globalmente job em execução.
- Cancelamento só é confirmado quando o histórico ComfyUI reporta explicitamente `cancelled`; estado Unknown não é sucesso.
- Logs #3913/#3914: persistência, transições, retry, pending/running/completed/cancelled, race de cancelamento e IDs seguros passaram.
- Help coverage documenta Atualizar histórico, Cancelar pendente, Recuperar arquivos e Repetir tarefa.
- Qwen3 local passou novamente: `LOCAL_CHAT_INFERENCE_OK: LYRAVOXEN.`
- Build Windows, Rust, app/ZIP/instalador e FlaUI Principal passaram.

## Próximas ações
1. **FIO-3 — validação prática ComfyUI:** teste local com instância ComfyUI e modelo real, incluindo gerar imagem/vídeo, atualizar, recuperar arquivos, retry e cancelamento pendente; registrar evidências sem simular resultado.
2. **14C.4.5 — diagnóstico UI/mapper:** garantir UNSIGNED/NeedsReview sem trust externo e ausência de aplicação de mapper/cue/projeção sem evidência assinada.
3. **14B — alinhamento acústico:** fechar extração e associação independente vocal→instrumental e métricas por ocorrência.
4. **14A — trust anchor/signer externo** provisionado legitimamente, sem gerar chaves de produção.
5. **14E — corpus PT-BR autorizado**, dupla anotação, adjudicação e holdout.
6. **14D — benchmark físico** Intel i5 e Xeon.
7. **14F — aceite ponta a ponta** playback/seek/restart/projeção/Holyrics.
8. Continuar motores IA no app (WhisperX/ASR/ComfyUI) sem alterar layouts.

## Limites de evidência
- Score acústico oficial permanece 92/100; sem nova medição acústica PT-BR adjudicada.
- CI/fixtures/mapper e carregamento de modelos não provam sincronismo real em canto.
- FIO-2 está validado por testes e build, mas geração real exige teste com ComfyUI/modelos instalados no computador do usuário.
- Dependências externas de gravações autorizadas, signer/trust anchors, hardware físico e aceite Holyrics permanecem explícitas.


## Atualização de retomada — auditoria 14B.1 (12/12/2026)
- O Windows build #3916 / run `49031174517` continua sendo o último gate de código confirmado: SUCCESS 6/6. O commit documental da auditoria não altera código e não dispara build.
- Auditoria read-only encontrou os componentes reutilizáveis: `AuthorizedSingingCorpusManifestValidator`, `AuthorizedSingingCorpusManifestJson`, `AlignmentRecoveryShadowCoordinator`, `AcousticAnchorPair` e `VocalToInstrumentalAnchorMapper`.
- Gap 14B.1: o manifesto tipa a identidade e hash dos arquivos de anotação, mas não interpreta seu conteúdo como pares de eventos temporalmente adjudicados. As âncoras do mapper são evidência assinada do produtor, não ground truth humano.
- Registro detalhado publicado em `docs/EXECUTION_QUEUE_LYRAVOXEN_COMPLETION_2026-12-12.md`, commit documental `388f33dfa746f0555e47c19e146d1075347404a9`; issue #162 comentário `7660938293`.
- Próximo sublote: 14B.1a — DTO/codec/validator versionados e isolados, ligados aos hashes vocais/instrumentais já existentes, com testes positivos/negativos OfflineTests. Não modificar schema legado até o contrato isolado estar validado. Manter candidate-only/NeedsReview, sem declarar sincronismo real.


## Atualização 14B.1a — contrato implementado, CI aguardando (12/12/2026)
- Código: `VocalInstrumentalGroundTruthContract.cs`, commit `0226a40dd9f9320a64e6ad3d45b16f0814e115d0`.
- Projeto OfflineTests ligado ao novo contrato: `8bad9185851cdf4c1af0bf70975855d6d0835810`.
- Testes adicionados: `b1a9b1c926c1054607d106a51b4b8c8147803f4b`.
- CI Windows #3919 / run `49033232817`: PENDING, sem jobs iniciados na última consulta. Aguardar terminal antes de novo push de código.
- Revisão de diff detectou que a chamada preexistente `TestAuthorizedSingingCorpusManifest(root)` foi substituída inadvertidamente ao inserir o novo teste. Restaurá-la junto da chamada 14B.1a após o término do run; não descartar os testes legados.
- Contrato permanece isolado: não integrado ao manifesto em produção, não usado pelo mapper, não promove cues. Fixtures apenas testam estrutura.
- Próxima sequência após corrigir/validar: 14B.1b — integração opt-in e hash físico do arquivo de anotação no loader; depois 14B.2 produtor acústico independente, mantendo shadow-only.


## 12/12/2026 — Automação 11: restauração do fixture 14B.1a e auditoria 14B.2

- HEAD de entrada verificado pela referência remota da Principal: `2b7b44b4952b78c51877ef1ddc06c34747cc9021` (documentação 14B.2). O commit funcional de testes `b1a9b1c926c1054607d106a51b4b8c8147803f4b` iniciou CI #3919 / run `49033232817`.
- #3919 terminou FAILURE: Cloud Worker/OfflineTests falhou em `TestAlignmentRecoveryShadowCoordinator` porque `authorized-corpus/manifest.json` não existia. O diff de 14B.1a havia substituído, em vez de complementar, a chamada antiga `TestAuthorizedSingingCorpusManifest(root)`; essa função prepara o fixture físico usado pelo teste de recovery. Sync Windows, Sync Ubuntu e Playwright passaram; Build Windows e FlaUI foram skipped devido ao gate Cloud Worker.
- Correção mínima: restaurada a chamada `TestAuthorizedSingingCorpusManifest(root)` antes de `TestAuthorizedSingingCorpusManifestJson()` e `TestVocalInstrumentalGroundTruthContract(root)`, sem remover o novo teste. Commit `82c90f7c1f20afb1befdeb5d499d04fb25aa3286`.
- CI #3920 / run `49034048325`, SHA `82c90f7c1f20afb1befdeb5d499d04fb25aa3286`: IN_PROGRESS no checkpoint. Sync Ubuntu SUCCESS; Sync Windows, Cloud Worker e Playwright ainda em execução. Não declarar aprovação até terminal e inspeção de todos os jobs.
- Auditoria 14B.2 corrigiu uma conclusão anterior: já existe extração PCM/áudio temporal em `LocalAudioFingerprintService.ExtractTemporalChromaFrames`, com chroma normalizado, timestamps físicos derivados de sampleFrame/sampleRate, processamento em blocos, cancelamento cooperativo e limite de 24.000 frames. Reutilizar este serviço; não criar outro extrator de chroma.
- O produtor `AcousticAnchorCandidateProducer.ProduceFromAudioFiles` ainda recebe extractor delegado; o orquestrador `VocalPlaybackIncrementalSessionOrchestrator` recebe `Func<string,CancellationToken,Task<IReadOnlyList<TemporalChromaFrame>>>` e usa o core `ProduceFromFrames`. A rota de UI não foi encontrada chamando o produtor/orquestrador nesta auditoria; a execução permanece diagnóstica e sem promoção.
- Lacuna concreta adicional para 14B.2: o orquestrador limita playback a `MaxPlaybackFrames=4096`, mas não impõe limite explícito à sequência vocal antes de `ComputeSequenceProvenance` alocar o array canônico e serializar. O extrator atual limita a 24.000, mas o delegate é injetável e pode retornar coleção maior. Próximo patch seguro: limite explícito de 24.000 frames vocais antes do hash/proveniência + regressão com `CountOnlyReadOnlyList`; preservar o limite playback 4096. Não ampliar o escopo para onset/fluxo espectral sem contrato/medição separado.
- Agentes: nenhum agente externo executou tarefa observável nesta rodada. GitHub MCP foi usado para inspeção/edição; GitHub Actions executa CI, não autoria de código. Não inventar delegações.
- Próxima ação: aguardar #3920 terminal; se verde, implementar o limite vocal e teste 14B.2 no orquestrador; se falhar, ler o log integral e corrigir a causa raiz primeiro. Depois registrar ambos os resultados e continuar a sequência de alinhamento.
- Score acústico oficial permanece 92/100. Fixtures, CI e extração sintética/automatizada não são validação acústica PT-BR real. Permanecem bloqueios: corpus autorizado, dupla anotação, adjudicação, holdout, trust anchor/signature legítimos e benchmark físico Intel i5/Xeon.
- Restrições mantidas: somente `feature/ai-sync-original-left`; sem `main`, merge, Equipe congelada, Android/APK/DeX, UI/layout, player, scheduler, timeline/cues ativos ou projeção.

## 12/12/2026 — regra anti-retrabalho obrigatória e checkpoint #3924
- Regra permanente completa em `AGENTS.md`: antes de toda retomada/compilação, conferir branch HEAD, último SHA efetivamente verde, Actions recentes, jobs/logs, estado compacto, fila, retomada/memória e issue #162. Não repetir testes/lotes/builds aprovados sem mudança relevante e justificativa. Conferir call sites, projetos consumidores, `Compile Include`, fixtures e diff. Não substituir chamadas legadas. Agrupar mudanças dependentes em um commit. Aguardar CI terminal. Atualizar todos os registros. Alertar em destaque se alguma ordem puder atrasar/invalidar o trabalho.
- Erros explicitamente proibidos: regressão de teste legado; afirmar sucesso antes de terminal/jobs; push fragmentado que cancela runs; declarar componente ausente sem pesquisar; referenciar tipo fora do projeto consumidor; repetir teste verde sem motivo; perder SHA/run de retomada.
- #3923 / run `49035009266` falhou na etapa Windows `Test cue timeline` por CS0103: `LocalAudioFingerprintService` não existe no projeto TimelineTests. Sync Windows, Sync Ubuntu, Cloud Worker e Playwright passaram. Causa: o projeto consumidor não inclui o serviço.
- Correção raiz agrupada no commit `29f5bdb39e157038d03595998e779cafc84fba79`: orçamento 24.000 transferido para `TempoWarpedChromaSubsequenceMatcher`, já compilado pelo TimelineTests; extractor, orquestrador e teste usam a mesma constante. Não foi adicionada referência ao serviço ausente.
- CI #3924 / run `49036195904` valida o SHA `29f5bdb39e157038d03595998e779cafc84fba79`; estado inicial QUEUED. Não declarar aprovação até resultado terminal e inspeção de jobs/logs.
- Correção de processo: as mudanças de código e os registros técnicos do checkpoint foram agrupados em um commit único de código; o comentário da issue #162 registra a falha, a causa e o run novo.
- Próxima ação: consultar #3924 sem reenviar testes anteriores. Se falhar, ler logs e corrigir a causa raiz; se passar, prosseguir para a falha conhecida de ordenação dos pares do ground truth e depois integração opt-in 14B.1b, uma mudança agrupada por run.


## 12/12/2026 — regra de contagem oficial do usuário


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


## Preferência operacional permanente do usuário — 12/12/2026
- Comunicação curta, objetiva e prática; agir antes de explicar.
- Ao final de cada progresso, apresentar CONFERE com commit, CI, resultado real, contador 0/9–9/9 e bloqueio seguinte.
- Em retomada, conferir branch, SHA e último workflow antes de alterar. Se uma CI estiver ativa, não publicar commit que a cancele.


## Auditoria automatizada — 13/12/2026 — intake CSV e retomada

- HEAD de código confirmado pelo estado operacional e commit: `bddefd1dc440fa323df374dcae84bca218cb1659`; Windows build #3935 / run `49043966998` COMPLETED / SUCCESS, 6/6. Jobs e etapas finais conferidos; não há run ativo para esse SHA.
- #3935 validou `tools/whisperx-aligner/validate_corpus_intake.py` e `tests/corpus_intake_tests.py`, além dos demais gates já registrados. O teste N7 usa barreira determinística; sem relaxar política de concorrência.
- Auditoria read-only do intake encontrou uma lacuna de robustez no parser CSV: `csv.DictReader` aceita linhas com colunas excedentes (armazenadas em chave `None`) e cabeçalhos duplicados podem colapsar chaves. A validação atual verifica campos requeridos e valores, mas não exige largura exata/nomes únicos do cabeçalho. Isso pode permitir anotação malformada a passar como válida. Nenhuma alteração de código foi feita nesta execução.
- Correção proposta para o próximo lote: trocar somente a leitura da anotação por parsing estrito de cabeçalho/linhas (nomes únicos, conjunto de colunas esperado, contagem exata por linha, CSV strict), mantendo limites de 4 MiB/100.000 linhas, UTF-8 estrito, hashes e regras atuais. Adicionar regressões para cabeçalho duplicado e coluna excedente; não modificar critérios de consentimento, anotação ou confiança.
- O intake é ferramenta de integridade, não valida direito material, correspondência musical nem sincronismo acústico. Corpus real autorizado continua ausente; execução oficial permanece 5/9, score 92/100.
- Inventário de agentes desta execução: GitHub MCP/Actions usados para leitura e auditoria; nenhum agente de implementação/revisão externo teve sessão executável observada. Huawei/Hawaii, Railway e OpenHands não utilizados.
- Próxima ação concreta: aplicar a correção estrita em um único commit coerente contendo validator + testes, validar localmente quando runtime disponível e executar um único Windows build; depois registrar SHA/run/jobs terminais nos dois checkpoints.

## 13/12/2026 — checkpoint após Windows build #3942

- Branch exclusiva: `feature/ai-sync-original-left`; HEAD documental consultado: `ccea350dc085ec020fa71c7553db04e7a5bb5bdc`. `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX e layouts permanecem intocados.
- Windows build #3942 / run `49049043293`, commit `14945643af0171c5b921b1efda26a312fc30ada0`: COMPLETED / SUCCESS, 6/6 jobs: Cloud Worker/OfflineTests, Sync Ubuntu, Playwright, Sync Windows, Build Windows Principal e Desktop UI smoke/FlaUI.
- Lote 14D.1.3: cancelamento agora é verificado depois da coleta final de telemetria, evitando devolver resultado quando o token é cancelado durante amostragem. Regressão executada em OfflineTests Linux e Windows. Artefatos #3942: Windows x64 `16648014287`, portable `16648563373`, installer `16648826248`; publicados/verificados conforme comentário da issue #162.
- Contagem oficial permanece **5/9 (55,56%)**. As execuções 1–5 estão concluídas e conferidas; 6/9 permanece BLOQUEADA EXTERNAMENTE pela ausência de pelo menos três pares PT-BR vocal/instrumental autorizados, letras correspondentes, direitos/consentimento, duas anotações independentes por gravação, adjudicação e holdout. 7/9 depende de calibração/holdout real; 8/9 depende de medições físicas Intel i5 e Xeon; 9/9 depende de aceite Principal/Holyrics.
- Score acústico permanece **92/100**; #3942 valida cancelamento do benchmark, não sincronismo musical. Não usar fixtures, CI, compilação ou artefatos como prova acústica real.
- Próximo passo sem duplicação: continuar apenas trabalho independente do corpus na fila 14B/14C, após auditoria de contratos e call sites; manter `MappedForReview`, `NeedsReview`, shadow-only e trust fail-closed. Não criar trust anchor/credenciais, não publicar mídia privada e não iniciar etapa 7 antes dos dados reais.
- CONFERE: https://github.com/jabesguitar/Lyravoxen/actions/runs/49049043293 ; issue: https://github.com/jabesguitar/Lyravoxen/issues/162.


## CHECKPOINT DE RETOMADA — 13/12/2026 — reconciliação após #3942

- Branch autorizada: `feature/ai-sync-original-left` (Principal). Nenhuma alteração em `main`, Equipe congelada, Android/APK/DeX ou layouts.
- Último SHA de código funcional com CI terminal confirmado nesta auditoria: `14945643af0171c5b921b1efda26a312fc30ada0` — lote 14D.1.3.
- Windows build #3942 / run `49049043293`: COMPLETED / SUCCESS, 6/6 jobs: Cloud Worker/OfflineTests, Sync Ubuntu, Playwright, Sync Windows, Build Windows Principal e FlaUI Principal. Os seis jobs foram consultados individualmente; nenhum falhou.
- Artefatos #3942 verificados no registro do projeto: x64 `16648014287`, portable ZIP `16648563373`, instalador `16648826248`.
- A fila operacional e a issue #162 avançaram além do checkpoint #3939. O checkpoint anterior deste arquivo estava desatualizado; a fila/issue confirmam #3940, #3941 e #3942. Commits posteriores de documentação incluem `ccea350dc085ec020fa71c7553db04e7a5bb5bdc`, `37baa1c8bb22c1a4cb4ea8f16274fe31b2bb1d19`, `9280cde4478521116b8f5bdc5e974875809b46e8`, `57b048d2460ff4661a334f7fa36d3e23a1d17d45` e `b4f4bc8a6ec731b909df0c72be257d6cc625d557`; são registros, não novas validações de código.
- 14D.1.3: cancelamento verificado antes da amostragem, após o delegate e imediatamente antes da publicação da telemetria; três regressões passaram em OfflineTests Linux/Windows. Isso valida cancelamento/telemetria, não medição física em i5/Xeon.
- Intake privado PT-BR já está implementado e endurecido: CSV estrito, cabeçalho exato/único, seis campos por linha, aspas válidas, validade da autorização, IDs únicos, WAV/paths/hashes e anotações independentes por gravação. Não repetir parser nem seus testes sem nova falha demonstrada. #3939 / run `49045647190` permanece SUCCESS 6/6 para esse conjunto.
- 14B.1 ainda é o próximo lote de engenharia: auditar contratos/call sites existentes e definir schema versionado de ground truth para eventos vocal→instrumental, reutilizando produtor, mapper, manifesto e hashes já existentes. Não duplicar extrator/orquestrador/mapper. 14B.2 depois: extração independente bounded/streaming com timestamps físicos e cancelamento; 14B.3: associação monotônica e abstenção por ambiguidade.
- Bloqueios externos: não há trust anchor/signer legítimo provisionado, runtime/credencial/licença de fornecedor comprovados, nem três pares PT-BR autorizados com letras, direitos/consentimento, anotações independentes, adjudicação e holdout. Não fabricar esses elementos. 6/9 permanece bloqueada; 7/9 depende de medições/holdout reais; 8/9 exige i5 e Xeon físicos; 9/9 exige aceite Principal/Holyrics.
- Score acústico oficial permanece 92/100. Build, fixtures e testes sintéticos não comprovam sincronismo acústico.
- Ferramentas/colaboração observadas nesta execução: GitHub MCP e GitHub Actions para leitura. Nenhum agente externo executou tarefa ou forneceu diff revisável; não atribuir participação fictícia.
- Esta atualização é documental e não dispara build. Próxima ação: obter o HEAD remoto atual pela API de referência (a integração disponível nesta execução não expôs SHA de branch) e então auditar os contratos/call sites 14B.1 antes de qualquer alteração de código.

## CHECKPOINT DE RETOMADA — 13/12/2026 — Windows build #3947

- Branch autorizada: `feature/ai-sync-original-left`; HEAD de código `1a138948e49c9a1bacb3b2632278f8c2b4441d70`.
- #3946 run `49053561909`: SUCCESS 6/6. #3947 run `49054343591`: SUCCESS 6/6, incluindo Cloud Worker, Playwright, Sync Windows, Sync Ubuntu, Build Windows Principal e Desktop UI smoke/FlaUI.
- #3947 publicou/verificou x64 `16650049260`, portable `16650657684`, installer `16651270818`.
- 14F.15 adicionou casos inválidos para timeline (início duplicado, fim decrescente, NaN, frame nulo). 14F.14 recebeu orçamento estrito de leituras. Revisão independente Claude Sonnet 5.5 executou localmente PlaybackReferenceMapper.Tests: todos os casos passaram; budget 24.148 versus 24.072 leituras esperadas.
- Issues #164/#165/#166 concluídas após auditorias read-only; #167 fechada porque o diagnóstico UNSIGNED já estava implementado. Issue #162 continua tracker principal.
- Quatro tarefas auxiliares Claude Sonnet 5.5: áudio/toolchain, testes/regressões, trust/security e revisão independente do commit. Nenhum agente editou o repositório; commit foi feito pelo integrador principal.
- App AI Studio já contém fluxo vocal stem WAV PCM → CTC experimental em shadow → instrumental WAV PCM → cromas temporais NAudio → candidato vocal→instrumental unsigned/NeedsReview. Sem aplicação à timeline/projeção.
- Toolchain: NAudio 2.2.1; Whisper.net/Runtime 1.8.1; WhisperX com modelo PT-BR; setup instala Python 3.11, torch CPU, WhisperX/psutil e FFmpeg via winget. Versões de FFmpeg/WhisperX/torch não fixadas no repo. Sem adapters Demucs/UVR/MFA. A VM auxiliar tem 2 CPUs e não possui FFmpeg/ffprobe/WhisperX/torch/Demucs/MFA; não usar para benchmark.
- Corpus: CoVox CC BY-NC-SA sem instrumental pareado; MSingers licença não confirmada e sem playback instrumental confirmado; Team BRAPA Custom ToS/Drive, conteúdo pareado não verificado; contato público contato@teambrapa.com.br. Nenhum corpus elegível confirmado.
- 6/9 continua bloqueada externamente: três pares PT-BR vocal/instrumental autorizados, letras, direitos/consentimento, duas anotações independentes por gravação, adjudicação e holdout. Contagem 5/9 (55,56%); score acústico 92/100. CI/fixtures/testes sintéticos não alteram essa métrica.
- Próximo passo: obter corpus e permissões; usar o fluxo já existente no AI Studio e comparar com ground truth. Não criar extrator, matcher, mapper, UI ou trust anchor duplicados.


## CHECKPOINT OPERACIONAL — 13/12/2026 — retomada após CI #3948

- Branch autorizada confirmada: `feature/ai-sync-original-left`; HEAD remoto observado: `f19b2d0ba9e5a7b10c66c0a2cd683be783327e69`.
- Último Windows build desta branch: #3948 / run `49055409821`, SHA `f19b2d0ba9e5a7b10c66c0a2cd683be783327e69`, terminal SUCCESS 6/6. Jobs: Playwright, Sync Windows, Sync Ubuntu, Cloud Worker/Offline, Build Windows e FlaUI Principal.
- Também terminou SUCCESS o workflow separado Turbo-Lyrics Windows CPU Compatibility #28 / run `49055409858`, no mesmo SHA; ele não substitui o build principal.
- A auditoria de continuidade encontrou este arquivo ainda apontando #3939/HEAD antigo. Este registro corrige o checkpoint sem reescrever o histórico anterior.
- Auditoria de código: 14B.1 já possui contrato versionado `VocalInstrumentalGroundTruthContract` e loader `VocalInstrumentalGroundTruthLoader`; não criar contrato/loader duplicado. O contrato valida identidade de gravação/arranjo, hashes dos dois WAVs, três anotações (duas independentes + uma adjudicada), IDs únicos, ordem temporal estritamente crescente, limites de duração e identidade de seção/ocorrência.
- 14B.2 parcial: `LocalAudioFingerprintService.ExtractTemporalChromaFrames` já tem limite explícito de frames e token cooperativo; `VocalPlaybackIncrementalSessionOrchestrator` recebe extrator assíncrono com CancellationToken e verifica limite depois do retorno. `AcousticAnchorCandidateProducer.ProduceFromAudioFiles` ainda recebe `Func<string, IReadOnlyList<TemporalChromaFrame>>`, portanto esse caminho público não transmite o token ao extrator. Não declarar cancelamento cooperativo durante extração nesse entry point.
- Próximo lote: adicionar caminho compatível de extração token-aware ao produtor sem quebrar chamadores existentes; regressão deve provar que o token chega ao extrator e que OperationCanceledException não vira resultado de bloqueio genérico. Antes de editar, conferir call sites e limites existentes; depois CI consolidado.
- Sem agente externo delegado nesta execução; GitHub MCP/Actions foram os únicos recursos efetivamente observados.
- Bloqueios reais inalterados: corpus PT-BR autorizado/pares vocal-instrumental, letras e direitos/consentimento verificáveis, dupla anotação/adjudicação/holdout, trust anchor host-provisioned legítimo e benchmark físico i5/Xeon. Score acústico 92/100; execução 5/9 não deve ser incrementada por CI.
- Escopo protegido: nenhuma alteração em main, Equipe congelada, Android/APK/DeX, layout, player, scheduler, timeline/cues ou projeção.

 
## 13/12/2026 — lote 14B.2: cancelamento cooperativo do produtor acústico

- HEAD base antes do lote: `60e06b23152c0d31ed457f6933961715f1dd06be` (Principal).
- CI #3948 / run `49055409821`: SUCCESS 6/6; Turbo-Lyrics Windows CPU #28 / run `49055409858`: SUCCESS. O carregamento do checkpoint PT-BR em CPU comprova preparação do runtime, não precisão de canto.
- O AI Studio já transmite CancellationToken diretamente para `LocalAudioFingerprintService.ExtractTemporalChromaFrames` via `VocalPlaybackIncrementalSessionOrchestrator`. A lacuna auditada era a API pública `AcousticAnchorCandidateProducer.ProduceFromAudioFiles`, cujo delegate legado não recebia token.
- Implementado no lote: preservar a assinatura legada e adicionar `ProduceFromAudioFilesWithCancellation`, que encaminha o mesmo CancellationToken para cada extração; `OperationCanceledException` permanece propagada e não é convertida em resultado de bloqueio genérico.
- Testes novos no harness OfflineTests: token recebido pelo extractor, cancelamento durante a primeira extração impede iniciar a segunda, e token previamente cancelado não chama o extractor. A compatibilidade legada continua coberta.
- A regressão de duração ausente do parser Turbo-Lyrics foi consolidada no método de teste existente em OfflineTests; removida a cópia redundante de testes do projeto TimelineTests.
- Nenhum novo agente externo foi acionado nesta sessão; somente GitHub MCP/Actions observados. Railway/OpenHands permanece suspenso.
- O progresso funcional permanece 5/9 (55,56%) e score acústico 92/100. O 6/9 ainda exige três pares PT-BR vocal/instrumental autorizados, letras, duas anotações independentes, adjudicação e holdout. Não contar CI como prova musical.


## 13/12/2026 — 14B.2.1: regressões de cancelamento e CI #3949

- Código de produção 14B.2: commit `0c98000b2dad3ad14f7a58b19fdebd9740a1072f`; método `ProduceFromAudioFilesWithCancellation` mantém o método legado e encaminha o token ao extractor.
- Windows build #3949 / run `49056185097`: terminal SUCCESS 6/6; Sync Windows, Sync Ubuntu, Cloud Worker/Offline, Playwright, Build Principal, TimelineTests, três artefatos e FlaUI passaram. Artefatos: x64 `16651498852`, portable `16651533772`, installer `16652016107`.
- A revisão do lote detectou que o commit 14B.2 precisava de testes explícitos para o token-aware path. Cobertura acrescentada no harness OfflineTests existente: token entregue ao delegate, cancelamento durante a primeira extração impede a segunda, token previamente cancelado não chama o delegate; caminho legado permanece testado.
- O CI #3950 / run `49056845642` confirmou a cobertura: SUCCESS 6/6. 14B.2.1 está validado.
- Não foram iniciados agentes auxiliares nesta sessão; Railway/OpenHands permanece suspenso. Nenhuma gravação privada foi baixada ou publicada.
- Progresso funcional 5/9 (55,56%), score acústico 92/100. A barreira 6/9 continua sendo corpus PT-BR autorizado com vocal + instrumental, letras, dupla anotação, adjudicação e holdout.


## 13/12/2026 — 14C.1: cobertura mínima por ocorrência

- #3953 / run `49058331487`: SUCCESS 6/6 no commit `e54c640e26b5c131c55e17c6d5e17d4a283a2248`; Cloud Worker, Sync Windows/Ubuntu, Playwright, Build Principal, timeline, três artefatos e FlaUI passaram.
- Artefatos #3953: x64 `16652752481`, portable `16652603335`, installer `16652314879`.
- O contrato de ground truth agora rejeita ocorrências com menos de duas âncoras, alinhado ao requisito do mapper. A fixture válida foi ampliada para quatro pares, duas âncoras por ocorrência. O teste 14C cobre explicitamente a distribuição inválida 2+1.
- A centralização dos limites foi concluída no commit `7d6f8e330a7c2e2597b8cfe2c87931d2103b0a13`: mínimo global, mínimo por ocorrência e máximo são constantes compartilhadas pelo mapper e pelo contrato.
- CI #3952 / run `49058188879` falhou no Cloud Worker porque uma fixture antiga do loader ainda tinha 2+1; corrigida em `e54c640e`, sem relaxar a validação de produção.
- 14B.2.1 / #3950 / run `49056845642`: SUCCESS 6/6; cancelamento durante extração, cancelamento prévio e compatibilidade legada passaram em OfflineTests.
- 14B.3 / #3951 / run `49057512548`: SUCCESS 6/6; CTC agora vincula resultado ao SHA-256 do WAV e bloqueia alteração do arquivo durante a execução. Turbo-Lyrics Windows CPU #29 / run `49057512540`: SUCCESS, com modelo carregado, FFmpeg decodificando WAV e controle negativo de silêncio rejeitado.
- Agentes externos não foram iniciados nesta sessão; Railway/OpenHands permanece suspenso.
- 5/9 (55,56%) e score 92/100 permanecem. 6/9 depende de três pares PT-BR vocal/instrumental autorizados, letras, dupla anotação, adjudicação e holdout.


## 13/12/2026 — checkpoint após #3954

- HEAD Principal: `7d6f8e330a7c2e2597b8cfe2c87931d2103b0a13`; #3954 / run `49059048607`: SUCCESS 6/6; artefatos x64 `16652900421`, portable `16652833771`, installer `16652677593`.
- O limite de âncoras por ocorrência foi centralizado em `VocalToInstrumentalAnchorMapper.MinimumAnchorsPerOccurrence`; o contrato de ground truth reutiliza também `MinimumAnchorCount` e `MaximumAnchorCount`. O lote 14C.1 está validado.
- #3953 validou o fixture de loader com duas âncoras por ocorrência. #3952 falhou apenas com o fixture antigo 2+1; nenhum critério de produção foi relaxado.
- #3950 validou cancelamento token-aware; #3951 validou SHA-256 e bloqueio de alteração do WAV durante CTC; #28 e #29 validaram runtime Turbo-Lyrics Windows CPU, FFmpeg e rejeição do controle negativo de silêncio.
- Pesquisa de corpus: XIM Audio anuncia 2.006 pares acapella/instrumental, com direitos comerciais para modelos vocais/separação e avaliação mediante solicitação; não publica a distribuição por idioma. É candidato para pedir amostra e confirmar PT-BR/preço/licença por faixa, ainda não autorizado nem obtido. DAMP-VSEP está excluído por restrição de uso em produto; CoVox não tem instrumental e é NC-SA; Database II não tem stems e não teve licença de produto confirmada.
- Sem gravações elegíveis na Library/anexos. Nenhuma sessão nova de agente externo foi iniciada; Railway/OpenHands permanece suspenso.
- Contador funcional 5/9 (55,56%), score 92/100. O 6/9 segue condicionado a três pares PT-BR vocal/instrumental autorizados, letras, dupla anotação, adjudicação e holdout.


## 13/12/2026 — Lote de checkpoint #3954 e transição para validação externa

- Run confirmado diretamente em Actions: Windows build #3954 / run `49059048607`, commit de código `7d6f8e330a7c2e2597b8cfe2c87931d2103b0a13`, branch `feature/ai-sync-original-left`, status terminal `completed/success`. Jobs observados: cloud-worker-tests, Sync Engine Ubuntu, Playwright, Sync Engine Windows e build Windows Principal (inclui OfflineTests, TimelineTests, verificação de assets/worker, timeline, empacotamento e FlaUI smoke). Todos SUCCESS.
- Artefatos do run consultados via API: Windows x64 `16653231437` (88,383,950 bytes; SHA-256 do ZIP `7d9fc28fed5fd07aca9e862b5df693d5f8a7f42f707b8f536249699d6b69bf5b`), portable `16653291235` (88,379,287 bytes; SHA-256 do ZIP `68afd127ea50a096691075a15e9cfe24b98c3c196eb70900d47fee909c299042`) e installer `16652689515` (62,814,023 bytes; SHA-256 do ZIP `d3ccd5cb98f44db2e897a71c85aae53fc91a931a7d311138a8ce46d81b1b4a43`). Todos não expirados. Os IDs encontrados no endpoint de artefatos são a referência desta consulta.
- 14C.1: `VocalInstrumentalGroundTruthContract` reutiliza `MinimumAnchorCount`, `MinimumAnchorsPerOccurrence` e `MaximumAnchorCount` de `VocalToInstrumentalAnchorMapper`; o contrato exige no mínimo duas âncoras por ocorrência. #3953/#3954 SUCCESS; fixture antiga 2+1 corrigida em #3953 sem reduzir critério de produção. #3952 permanece registrado como falha apenas de fixture.
- #3950 confirmou cancelamento cooperativo no produtor; #3951 confirmou SHA-256 do WAV durante CTC e bloqueio de alteração; Turbo-Lyrics Windows CPU #29 executou modelo PT-BR/FFmpeg e rejeitou silêncio. Esses testes confirmam contratos/runtime, não a precisão de canto.
- Auditoria do código confirmou produtor de candidatos unsigned/candidate-only, orquestrador incremental com hashes/proveniência e cancelamento, mapper `MappedForReview`, e artefato sujeito a validação externa/assinatura. Os testes existentes já cobrem adulteração byte-level, replay cross-session, substituição de hash/evento/timestamp/ocorrência/margem e cobertura incompleta. Não duplicar esses testes nem criar um segundo extrator/mapper/harness.
- **Transição de entrega:** desenvolvimento de suporte 1–5/9 permanece concluído. O próximo marco 6/9 não é desbloqueável por mais fixtures ou compilações: requer pelo menos três pares PT-BR vocal/instrumental autorizados, letras correspondentes, prova de direitos/consentimento, duas anotações independentes por gravação, adjudicação e holdout. Trust anchor/manifesto/signer legítimo do fornecedor também precisa ser provisionado pelo host; não criar chave, assinatura ou gravação artificial.
- Dependências seguintes, em ordem: 6/9 execução acústica em corpus autorizado; 7/9 calibração e holdout com métricas medidas; 8/9 benchmark físico Intel i5 e Xeon; 9/9 aceite Principal/Holyrics em playback/seek/restart/troca de faixa/projeção. Não aumentar contador/score por CI, build, fixtures ou pacote.
- Pacote #3954 está pronto para instalação e teste controlado pelo usuário. Nenhum áudio privado foi baixado ou enviado ao GitHub. Nenhum agente externo novo foi iniciado; Railway/OpenHands continua suspensa.
- Resultado funcional permanece 5/9 (55,56%); score acústico 92/100.


## 13/12/2026 — correção OfflineTests após Windows build #3967
- Run #3967 / `49070478980`, SHA `fa6d5e4209d4005c1f624ce48ced2dbb5071e81c`: FAILURE no job `cloud-worker-tests`, etapa `Test offline media service`. Sync Engine Ubuntu/Windows e Playwright passaram; build Windows e FlaUI foram skipped.
- Causa-raiz confirmada pelo log: o `Lyravoxen.OfflineTests.csproj` não compilava explicitamente `src/Lyravoxen.Desktop/Services/LocalVocalInstrumentalGroundTruthRepository.cs`, apesar de `Program.cs` usar o tipo nas regressões 14B.3. Erros CS0103 (quatro referências) e CS8422 derivados. Também apareceu CS8321: `TestAutonomousAlignmentEvidenceContracts` declarado mas não chamado; manter cobertura e verificar o registro do teste.
- Correção enviada à branch exclusiva `feature/ai-sync-original-left`: commit `39f2743a9507a938487822aaa50c9b5da057e865`, adicionando Compile Include explícito para o repositório de ground truth local no OfflineTests. Sem alterações de produção.
- Build #3968 / run `49071261983` foi localizado e está **IN_PROGRESS** no SHA corretivo. Jobs Playwright, Sync Windows, Sync Ubuntu e Cloud Worker começaram; não declarar validação antes do estado terminal e logs.
- O job Problem-Solver executa checkpoint/triagem e publica comentários em #162; é observabilidade/diagnóstico e não agente autônomo de escrita de código.
- A automação ChatGPT `Lyravoxen Autonomous Engineering` foi atualizada com sucesso: GitHub/GitHub Actions somente, sem Railway/OpenHands/agentes externos, janela 02:30–10:40 America/Maceio. Limite real de automações: uma execução por hora; não promete 14 ciclos nem intervalos de 2/20/30 min. Próxima execução: 14/12/2026 05:30 BRT.
- Equipe de solução: CI Observer/reporting está implementado; Failure Investigator, Public Tech Scout, Integration Engineer e Evidence Gatekeeper são papéis descritos no protocolo, não quatro agentes vivos confirmados. Operação externa Railway está descontinuada por solicitação do usuário; registros históricos serão tratados como históricos e não como disponibilidade atual.
- Marcos funcionais permanecem **5/9**. 6/9 exige corpus PT-BR autorizado vocal/instrumental, letras, direitos/consentimento, duas anotações independentes, adjudicação e execução acústica real; 7/9 holdout/calibração; 8/9 hardware físico i5/Xeon; 9/9 aceite Principal/Holyrics.


## 13/12/2026 — Correção 14B.3 e build #3969 reconciliado

- Commit de código: `633afd91ef668d089382b25e23c2660a2b8c8cee` — `fix(sync): use optimal monotonic matching for transfer diagnostics`.
- Defeito corrigido: a associação gulosa nearest-first podia consumir o candidato mais próximo do primeiro evento e deixar o evento seguinte sem uma correspondência válida, subcontando matches e distorcendo cobertura/omissões/extras.
- Novo algoritmo: programação dinâmica monotônica 1:1, priorizando maior cardinalidade e depois menor erro temporal absoluto agregado; decisão limitada ao máximo contratual de 5.000 âncoras. Nova regressão adversarial cobre o caso e passou.
- Build #3969 / run `49112116787`: **COMPLETED / SUCCESS 7/7** na branch `feature/ai-sync-original-left`. Jobs: cloud-worker-tests, Sync Engine Ubuntu, Sync Engine Windows, Playwright, Build Windows Principal, Desktop UI smoke/FlaUI e Problem-Solver checkpoint — todos SUCCESS.
- O log Cloud Worker contém 564 linhas `PASS`; a regressão `14B.3 uses maximum-cardinality monotonic matching instead of a nearest-first greedy assignment` está explicitamente PASS. OfflineTests Windows, Qwen3 local inference smoke, native adblock build, build Windows, asset verification, cue timeline, ZIP portátil, installer e FlaUI também passaram.
- Artefatos não expirados:
  - Windows x64 id `16675133241`, 88.399.439 bytes, SHA-256 `012ed633a4906ae1e84bd897c9728f3ef1f0d40919a5f1552ee345e6474daca9`.
  - Portable id `16675632122`, 88.396.075 bytes, SHA-256 `04096690fe4a8c4f163450a4c65f4bcebf88b06e07d74c876529e19131d7a412`.
  - Installer id `16674804234`, 62.820.709 bytes, SHA-256 `c4f8dcf789683cf77bd13c5d135314cd9153cd7171e36c80a25a229449175c77`.
  - Checkpoint JSON id `16675353610`, 1.074 bytes, SHA-256 `f07aaee9f53ce3abf0f92e8dce4984f467760580dd0b70ad876e3253646143dd`.
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/49112116787
- A automação ChatGPT `Lyravoxen Autonomous Engineering` foi pausada/desativada por solicitação expressa do usuário. Não depender de execução noturna; trabalho deve ocorrer em sessão ativa.
- Limite de evidência: o algoritmo e a CI foram validados com fixtures/contratos sintéticos. Não foi executada gravação PT-BR autorizada, anotação dupla cega/adjudicação, holdout, benchmark físico i5/Xeon ou aceite Holyrics. Marco funcional permanece **5/9** e score acústico **92/100**.


## 13/12/2026 — cancelamento cooperativo 14B.3 e build #3970

- Commit de código: `adefbae818a8b71e332752765d98b864670cd442` — `fix(sync): propagate cancellation through transfer evaluation`.
- O AI Studio agora encaminha o `CancellationToken` ao avaliador. O avaliador verifica cancelamento na entrada dos dois overloads, durante validação de candidatos, nas linhas/colunas da programação dinâmica e durante o backtracking; o caminho de resultado do produtor também verifica antes/depois de validar o artefato.
- Testes regressivos: cancelamento no overload de lista e no overload de resultado do produtor. Ambos PASS no Cloud Worker e no OfflineTests Windows.
- Build #3970 / run `49112954829`: **COMPLETED / SUCCESS 7/7** na branch autorizada. Jobs: Sync Ubuntu, Sync Windows, Playwright, Cloud Worker, Build Windows Principal, FlaUI e Problem-Solver checkpoint — todos SUCCESS.
- Cloud Worker log: 566 linhas `PASS`, zero falhas. OfflineTests Windows, Qwen3 offline inference, native adblock, build, asset verification, cue timeline, ZIP, installer, verificação de três artefatos e FlaUI passaram.
- Artefatos:
  - Windows x64 id `16675124446`, 88.399.381 bytes, SHA-256 `970a19ea2a4627824a6a121cbf739a3bf93c0ddaa63f4354c95afd0e8ec0b43a`.
  - Portable id `16675373369`, 88.396.273 bytes, SHA-256 `756701b2e77dec07278901dce95c7e49edcc0a811155afd16295c7490d4daeb6`.
  - Installer id `16675259010`, 62.816.832 bytes, SHA-256 `ea8eec6f980d1c37ea8d9517c1cca6123e05a95ff08682bafd626582ccf7f1b5`.
  - Checkpoint id `16676265803`, 1.078 bytes, SHA-256 `97e9c3273b4dbff9b22a46fd8da37771d825a7f757cb554ff1d4657193988407`.
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/49112954829
- A automação ChatGPT noturna continua desativada por solicitação do usuário.
- Limite de evidência: o cancelamento cooperativo foi validado por testes/CI, não por gravação musical real. Sem corpus PT-BR autorizado, anotação dupla/adjudicação, holdout, benchmark físico i5/Xeon e aceite Holyrics, marco funcional permanece **5/9** e score acústico **92/100**.


## 13/12/2026 — 14D.1.4 telemetria amostrada por execução e build #3971

- Commit de código: `75f114ac961dd0ce0d18590e0193f9e7228cdc34` — `feat(benchmark): sample per-run host and worker memory peaks`.
- Corrigida a lacuna do benchmark: `PeakWorkingSet64` continua preservado como pico de vida do processo; novos campos capturam o pico amostrado durante a execução, separadamente para processo principal e worker estável.
- Amostragem periódica a cada **50 ms**, com contagem de amostras e intervalo registrado. JSON e CSV exportam `ProcessPeakWorkingSetDuringRunBytes`, `ProcessTelemetrySampleCount`, `WorkerPeakWorkingSetDuringRunBytes`, `WorkerTelemetrySampleCount` e `TelemetrySamplingIntervalMilliseconds`.
- O pico do worker só é publicado quando PID e StartTimeUtc permanecem iguais antes/depois e correspondem à identidade observada durante a amostragem; se a identidade não é estável, o campo fica ausente. O pico amostrado é aproximado e pode não capturar transientes menores que 50 ms.
- Testes 14D.1.4 passaram no Cloud Worker e no Windows OfflineTests. Os dois asserts novos foram explicitamente encontrados como PASS nos logs Windows.
- Build #3971 / run `49113719022`: **COMPLETED / SUCCESS 7/7** — Sync Ubuntu, Sync Windows, Playwright, Cloud Worker, Build Windows Principal, FlaUI e Problem-Solver checkpoint.
- Cloud Worker log: 568 linhas PASS, sem falhas.
- Artefatos:
  - Windows x64 id `16676650523`, 88.402.143 bytes, SHA-256 `3ec561050ce014aed7deec1dd721ae6ef311e2f2056a99748cfb9744c4aa3907`.
  - Portable id `16676665577`, 88.399.793 bytes, SHA-256 `94e3dca361f15002c4fb207c5076521ff7ae35abe8104172f0823721be683534`.
  - Installer id `16676675309`, 62.822.149 bytes, SHA-256 `67c48a1f2f715a4ebda2a7d47e5451b20664111207219c3f601a5cfe271ac33a`.
  - Checkpoint JSON id `16676261426`, 1.076 bytes, SHA-256 `92c9809ba465ac9e9146d62dc79270ad1245c047b6271d8b191b7f5b96ed118d`.
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/49113719022
- Limite de evidência: estes valores são amostras do runner de CI e fixtures; não são medições físicas do Intel i5 ou Xeon do usuário. O marco 8/9 continua pendente até benchmark repetido nos dois equipamentos, com dados reais de hardware. Marco funcional geral permanece **5/9**, score acústico **92/100**.
- A automação ChatGPT noturna permanece desativada por solicitação do usuário.


## 13/12/2026 — Lote 14D.2: Benchmark Runner local publicado (#3976)

- HEAD validado: `e99e623ea4b3070c0793e19719a02ee913f832d9` — `fix(benchmark): import filesystem APIs in runner`.
- Run #3976: https://github.com/jabesguitar/Lyravoxen/actions/runs/49115712713 — **COMPLETED / SUCCESS 7/7**.
- Jobs SUCCESS: Cloud Worker, Sync Windows, Playwright, Sync Ubuntu, Build Windows Principal, FlaUI e Problem-Solver checkpoint.
- Novo projeto: `tools/Lyravoxen.BenchmarkRunner`. O executável self-contained Windows abre seletores de WAV quando iniciado sem argumentos; aceita também `--vocal`, `--instrumental`, `--corpus-root` e `--output`.
- Exige correspondência SHA-256 exata com o corpus local autorizado, direitos completos e anotação adjudicada. Deriva segmentos da adjudicação e executa o produtor cromático local três vezes em sequência (primeira execução + duas aquecidas).
- Produz `hardware-runs.json`, `hardware-runs.csv`, `summary.json` e `summary.md` em Documents/Lyravoxen/BenchmarkRuns. Registra hardware, CPU, memória amostrada, elapsed, RTF, estado do produtor e contagem de candidatos.
- Não copia nem envia áudio, não acessa rede/Dropbox, não assina nem promove cues. O artefato é diagnóstico e mede o produtor cromático in-process; não é WhisperX nem modelo neural externo.
- Na versão inicial #3976 ainda não havia métricas de precisão temporal; essa limitação foi removida em #3978 pela integração do avaliador adjudicado. A versão atual calcula coverage, omissões/extras, P50/P95/máximo/drift, mas permanece diagnóstica e não valida holdout automaticamente. Trust permanece não estabelecido; aceitação permanece false.
- Smoke test `--self-test`: PASS.
- Artefato auxiliar: `Lyravoxen-BenchmarkRunner-Windows-x64`, id `16676862764`, 78.207.757 bytes, SHA-256 `d404551c728e388f4ee8267cdba0203c88a46d4ecf1b99069998270e17310a9e`.
- Artefatos principais: installer id `16677435340`, 62.825.850 bytes, SHA-256 `a9d449e92070054189fbbd506eef85a16ea869e6ccfaf7f28b63c88d02c640c4`; Windows x64 id `16677042142`, 88.402.139 bytes, SHA-256 `8e778b205e2bd8d7da8d340f5d08e57d9489317fd8d5969988fca71da44aa41d`; portable id `16676704304`, 88.399.777 bytes, SHA-256 `53746665a70cc8e1ef7a0d65e5c08629e8a8788385afb0bdbc55613337befef2`; checkpoint id `16677177631`, 1.111 bytes, SHA-256 `c57d201f22449cf20890a762c8ef1d5dfab84013ce668d9e17076a5c1447c9f8`.
- Transientes de integração documentados: #3972 falhou porque o commit inicial de scaffolding ainda não continha `Program.cs`; #3975 falhou por ausência de `using System.IO`. A entrada do Runner e o import foram corrigidos e #3976 validou o projeto completo. Não são falhas do produtor acústico.
- A automação noturna do ChatGPT foi desativada a pedido do usuário.
- Estado funcional oficial continua **5/9**, score acústico **92/100**. A compilação, o smoke test do Runner e os artefatos não elevam marcos acústicos. Próxima engenharia: integrar o avaliador adjudicado ao relatório do Runner (coverage, omissions/extras, P50/P95/max/drift), sem declarar aceitação; depois executar com corpus autorizado nos Intel i5 e Xeon.

- Atualização #3978: o `VocalInstrumentalTransferEvaluator` foi integrado ao Runner. Agora calcula coverage, omissões/extras, P50/mediana, P95, máximo e drift por minuto contra a adjudicação; `alignment-evaluation.csv` traz o resumo por execução e `summary.json` inclui o relatório completo e métricas por ocorrência.
- A avaliação continua diagnóstica: `DiagnosticOnly=true`, `RequiresHumanReview=true`, `CanApplyAutomatically=false`, `IsAcousticAcceptanceEvidence=false`. `HoldoutValidated=false`: esta versão ainda não filtra/restringe automaticamente a partição Holdout.
- O Runner executa uma gravação por invocação, com três repetições sequenciais. O manifesto precisa ser válido (mínimo três gravações, split sem vazamento, direitos/consentimento e anotações independentes + adjudicação); o par selecionado deve corresponder aos hashes do manifesto.
- Build #3977 falhou apenas por chamada ambígua de overload no self-test (`Evaluate(null, null)`); corrigido com cast explícito para `AcousticAnchorCandidateProductionResult?`. #3978 validou o conjunto completo.
- Run #3978: https://github.com/jabesguitar/Lyravoxen/actions/runs/49117114099 — **SUCCESS 7/7**; commit `c9b7876622e6495e9164411168186a8d5e319836`.
- Runner artefact id `16677696992`, 78.209.864 bytes, SHA-256 `63d36dc0573d706d7b07cc9266a21e53b2a3606a5c81b7e506e5752c658de3bc`.
- Artefatos principais #3978: Windows x64 id `16678120345`, installer id `16678110330`, portable id `16677164232`, checkpoint id `16678101017`.


## 13/12/2026 — Retomada da automação Gemini para playback (Lote 1)
- Ponto de partida confirmado: branch `feature/ai-sync-original-left`, builds Windows #3982 (run `49118428030`, commit `fd66ca93d321fa09679a6b638aad6ca2f75f3712`) e #3983 (run `49119349562`, commit `7f6ed541d27c456c7316fe910e4c71af19b46c9a`) SUCCESS, 7/7 jobs. Esses dois commits só mudaram `tools/Lyravoxen.BenchmarkRunner/Program.cs`; nenhum é prova acústica.
- Backup pré-alteração: branch `backup/pre-gemini-live-automation-2026-12-13` a partir de `ada98311e8cee5f290a05730b05b443f697081eb` (substitui tag, pois a ação de Git disponível criou branch de backup).
- `AGENTS.md` recebeu adição da ordem do usuário e suspensão explícita de Benchmark Runner/holdout/certificação.
- Lote 1 em preparação: UI de configuração/teste da API Gemini; armazenamento DPAPI CurrentUser em `%LOCALAPPDATA%\Lyravoxen\gemini-api-key.dat`, chave nunca incluída no repo; descoberta dinâmica do modelo por `supportedGenerationMethods`; projeção atualizada para antecipação de 1,0 s. A sincronização vocal→instrumental ainda exige vídeo/áudio acessível e duas fontes independentes; não marcar Pronta sem isso.
- Mantidas intactas as branches `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX e os marcos 6–9/corpus/assinaturas/Qwen/ComfyUI.
- Próxima ação: compilar pelo workflow Desktop da branch e corrigir eventuais falhas antes de avançar a próxima parte do lote.


## 13/12/2026 — Lote 1 Gemini/antecipação e correção do teste de Ajuda
- Commit `03715639030ad9e1a0e2b58e933f43b646cff5e1` alterou `src/Lyravoxen.Desktop/MainWindow.xaml.cs`, `MainWindow.xaml`, `.csproj` e acrescentou checkpoint nos dois registros. Chave Gemini via DPAPI CurrentUser em `%LOCALAPPDATA%\\Lyravoxen\\gemini-api-key.dat`; descoberta dinâmica de modelos através de `supportedGenerationMethods`; tempo de antecipação da timeline alterado de 1,5 para 1,0 segundo.
- Windows build #3984 / run `49122076679` inicialmente falhou apenas em `tests/help_coverage.py`, que listou o novo botão e os botões do diálogo como sem cobertura. Testes de media offline passaram; sync engine Ubuntu e Windows passaram; Playwright de pedido mobile iniciou.
- Correção em andamento: inserir item explícito para `🤖 Gemini · chave e teste` em `MainWindow.Help.cs`, com o funcionamento do armazenamento local e os limites do teste. Reexecutar uma única compilação após a correção. Não contar Lote 1 validado enquanto Windows build não encerrar verde.


## 13/12/2026 — Lote 2: candidato de sincronização Gemini vocal→playback
- Serviço `GeminiLyricsService` implementa envio de dois `file_data.file_uri` (versão cantada como referência e playback como destino) e letra por linha, recebendo tempos do playback.
- Valida índice único, texto idêntico, segundos finitos e crescentes e confiança mínima 0,75. A resposta do Gemini não conta como segunda fonte; sem segunda referência temporizada independente, fica Revisar e preserva os cues prévios.
- Botão do Ao Vivo: `🤖 IA · Sincronizar playback`. Recupera letra do cadastro ou do resolvedor de IA existente, solicita o link da versão cantada e guarda histórico por VideoId em `%LOCALAPPDATA%\\Lyravoxen\\gemini-sync-results.json`.
- Este lote é candidato e ainda depende de compilação e teste com vídeos públicos reais. A operação totalmente sem entrada manual não está concluída: a seleção da versão cantada ainda é manual nesta entrega.


## 13/12/2026 — Correção de fonte vocal e independência do alinhamento
- O primeiro código do Lote 2 inicialmente solicitava ao operador o link vocal. Isso não atende ao requisito de automação. Corrigido para buscar primeiro a gravação cantada sincronizada no catálogo LRCLIB e nas fichas locais/permanentes; só usa uma gravação diferente do playback e com cues temporizados.
- A referência independente é agora a versão cantada com cues originados em registro/catálogo separado. O resultado Gemini é comparado linha a linha com os tempos da referência; sem cobertura suficiente ou diferença mediana/P95 acima de 1,5 s, continua Revisar.
- Não aplicar automaticamente sobre cues já existentes enquanto não houver identidade de arranjo/correspondência validada. O helper não transfere tempos da gravação cantada diretamente; apenas fornece o conjunto independente para comparar.
- Build #3986 / run `49122787782`: todos os jobs, inclusive build, instalador e FlaUI, concluíram SUCCESS; nenhum step de publicação ou smoke-test do Benchmark Runner foi executado.


## 13/12/2026 — Correção de compilação e escopo da fonte independente
- Build #3987 / run `49123386283` falhou no step `Build` por `CS0246 HttpClient` em `GeminiLyricsService.cs:16`; teste transacional, cache/modelo offline, restore e toolchain anteriores passaram. Corrigido adicionando `using System.Net.Http;`.
- Corrigido critério de independência: tempos da versão cantada não são comparáveis diretamente aos tempos do playback. A validação agora recebe apenas cues anteriores do próprio VideoId do playback, filtrados para excluir itens NeedsReview. Sem timeline anterior confiável no playback, Gemini permanece Revisar. A versão vocal continua sendo usada como vídeo-fonte para o modelo, mas não serve como fonte temporal para a decisão Pronta.
- O botão de Ao Vivo agora cancela o token Gemini ao carregar outro VideoId, para impedir que uma resposta atrasada sobrescreva a faixa corrente. A fase Conferindo é reportada explicitamente antes da persistência/resultado final.
- A busca de versão vocal aceita vídeo salvo com identidade título/intérprete e URL, mesmo sem cues; o alinhamento multimodal é quem deve calcular os tempos no playback. Cues da fonte vocal não são usados na segunda validação.


## 13/12/2026 — Correção do CS1955 Gemini e checkpoint de build
- Baseline: #3986 / run `49122787782` / SHA `6fc5cb07a8d706d3cffe414e52abaacfd38c00de` SUCCESS.
- #3987 / run `49123386283`: falha `CS0246 HttpClient` em `src/Lyravoxen.Desktop/Services/GeminiLyricsService.cs:16`; a correção `using System.Net.Http;` já está presente no HEAD subsequente.
- #3988 / run `49123677933`: ultrapassou CS0246 e revelou o erro seguinte em `PersistGeminiCandidate`.
- #3989 / run `49124188209`: único erro fatal identificado no log, `CS1955` em `src/Lyravoxen.Desktop/MainWindow.xaml.cs:2022`, causado pelo fechamento incorreto dos genéricos em `JsonSerializer.Deserialize`.
- Correção mínima: `Deserialize<Dictionary<string, List<GeminiPlaybackCandidate>>>(File.ReadAllText(path))`. Nenhuma mudança na regra de revisão, cues aprovados, timeline, player, projeção, XAML/layout ou fallback.
- Backup verificado: branch `backup/pre-gemini-build-fix-3989-20261213` no SHA anterior `2594201a01289b7e0de518f2d15023b1665f7478`. Não foi possível criar uma tag Git pela integração disponível; branch de backup usada em seu lugar.
- Próxima etapa obrigatória: aguardar o CI do commit corretivo, analisar eventual novo erro até build Windows verde e verificar o inventário dos três artefatos. Teste acústico real continua pendente; CI não comprova precisão musical.


## 13/12/2026 — Novo contador TESTE REAL (T1–T4)
- A certificação acústica histórica permanece **5/9**. Marcos 6/9, 7/9, 8/9 e 9/9 ficam **CERTIFICAÇÃO PAUSADA**, não concluídos e não recontados.
- Novo contador operacional independente: **TESTE REAL — 4 etapas**. T1: Ao Vivo inicia Gemini ao carregar um novo link, com progresso/status visível, chave local e teste Gemini, instalador para teste do usuário. T2: uma fonte com confiança alta pode projetar automaticamente com aviso Revisar; duas fontes concordantes indicam Pronta; opção de desligar; jamais substituir tempos aprovados. T3: automação de Próxima música e Pedidos, busca de referência vocal via YouTube Data API oficial dentro da cota gratuita e modelo multimodal atual com vídeo. T4: leitura de legenda/destaque, âncoras de back vocal e acompanhamento instrumental ao vivo pelo comparador existente, incluindo 12 tons e detecção de cortes.
- T1 implementação: LoadVideoAsync agenda o fluxo Gemini após concluir o carregamento de uma faixa nova no Ao Vivo, somente quando há chave DPAPI local. A rotina existente já publica fases de progresso e preserva cues aprovados quando a validação independente não confirma. A chave e o teste Gemini existentes permanecem locais; nenhuma credencial foi adicionada ao repositório.
- Baseline T1: #3991 / run 49126955715, SHA 68f0d17ba2361982d0f92259c9798fd1f3fe9379, SUCCESS; build Windows, instalador, ZIP portátil, FlaUI, sync Windows/Ubuntu, cloud e Playwright passaram. Artefato instalador Lyravoxen-Principal-Installer-Windows-x64 id 16681816889; validade até 2027-03-13.
- Backup pré-T1: backup/pre-real-test-T1-20261213, apontando para SHA 68f0d17ba2361982d0f92259c9798fd1f3fe9379.
- T1 só pode ser marcado concluído após CI terminal verde no SHA T1 e teste real do usuário com chave Gemini configurada localmente. T2–T4 ainda não implementados nesta etapa. Testes sintéticos/build não são prova de precisão acústica.
- Proteções: somente feature/ai-sync-original-left; não alterar main, Equipe, Android/APK/DeX, layout, player ou cues aprovados. Recursos gratuitos; chave nunca no GitHub. Um build por etapa; sem concorrência na branch.
- Próxima ação: conferir CI da etapa T1 e, se verde, avançar T2 sem alterar cues aprovados; T3/T4 seguem em sequência.


## T1 — interface de progresso e teste operacional — 13/12/2026
- Build #3992 / run 49129061366: SUCCESS em 7/7 jobs; Installer Windows x64 id 16681799832, Portable id 16682503381 e Windows x64 id 16681814895 (expiram 13/03/2027).
- UI Principal agora exibe texto da etapa Gemini e barra indeterminada durante a análise; estados Pronta/Revisar/cancelado/falha encerram a barra. Botão IA tem nome de controle estável para automação UI.
- O diálogo Gemini já inclui salvar local, testar chave por listagem de modelos + chamada generateContent, limpar e DPAPI CurrentUser. A chave permanece local; teste real depende da chave do usuário e rede no PC.
- T1 pronto para teste após build verde e artefato instalado. Não declarar validação runtime Gemini nem sincronismo real antes do teste físico.


## T2 — projeção provisória de alta confiança — 13/12/2026
- Implementada política independente: candidato de uma fonte só é projetado em estado Revisar quando tem ao menos duas linhas válidas e todas com confiança reportada ≥ 0,85. O aviso permanece visível e os cues continuam NeedsReview=true; não é aprovação nem evidência acústica.
- Proteção fail-safe: se existir qualquer cue já aprovado ou manual, nenhum candidato Gemini substitui a linha do tempo atual; candidato é arquivado para comparação.
- Testes offline adicionados para alta confiança, baixa confiança, cobertura mínima, tempos aprovados e tempos manuais. Build #3993 (7c8f381) foi SUCCESS, 5/5 jobs; instalador #3993 disponível.
- T2 ainda requer teste funcional no PC com música nova, sem tempos prévios, para confirmar projeção e revisão na interface.


## T2 — correção de integração de teste — 13/12/2026
- Build #3994 identificou erro de harness, não da regra: o projeto OfflineTests não vinculava Models/LyricCue.cs, necessário para compilar GeminiCandidateProjectionPolicy. O job Windows de sincronização e o Ubuntu passaram; Cloud Worker falhou na compilação do harness. Corrigido o include explícito para executar os testes de política na próxima CI.
- Sem mudança no comportamento de produção neste reparo. Aguardando CI verde antes de iniciar T3.


## T3 — seleção do modelo de vídeo — 13/12/2026
- O seletor Gemini deixou de usar o primeiro modelo Flash retornado pela API. Agora prioriza modelos estáveis multimodais atuais, com gemini-3.8-flash primeiro, e exclui variantes image-only, Live, TTS e transcrição no fallback.
- Testes offline cobrem preferência pela versão atual, fallback e rejeição de variantes incompatíveis. A API de modelos ainda só confirma generateContent; compatibilidade real de vídeo é confirmada pela chamada de vídeo no uso real.
- O fluxo Próxima música/Pedidos já converge para LoadVideoAsync ao iniciar a faixa preparada, disparando a mesma preparação automática do Ao Vivo. A busca ampliada via YouTube Data API oficial ainda depende de chave YouTube separada e permanece pendente; não reutilizar nem publicar a chave Gemini.


## Checkpoint de avanço — 13/12/2026 — T1/T2/T3/T4
- T1: código de execução automática ao carregar vídeo, progresso visual e diálogo de chave Gemini com DPAPI/teste de conexão. Build #3993 SUCCESS. Teste operacional com chave real ainda depende do computador do usuário.
- T2: regra de projeção provisória para música nova: no mínimo duas linhas, confiança reportada ≥0,85 em todas, estado NeedsReview=true; aprovação manual exigida. Cues já aprovados/manuais são protegidos e nunca substituídos pelo candidato. Testes unitários adicionados. Build #3995 SUCCESS; jobs Windows/Ubuntu, Cloud Worker, Playwright, build e smoke UI FlaUI SUCCESS.
- T3: seleção de modelo prioriza gemini-3.8-flash e fallback estável, evitando modelos image-only/Live/TTS/transcribe. Testes unitários adicionados. Próxima música e pedido preparado convergem para LoadVideoAsync e disparam o mesmo caminho automático quando a faixa passa a tocar. Busca ampliada via YouTube Data API oficial ainda não está integrada: requer chave própria, armazenamento local DPAPI e limite diário; nunca usar chave Gemini como chave YouTube.
- Build #3996 para commit ca800945: jobs de testes Windows/Ubuntu, Cloud Worker e Playwright SUCCESS; build Windows SUCCESS e artefatos publicados: Installer id 16685286997, Portable id 16685223340, Windows x64 id 16684728662. Smoke UI FlaUI ainda em execução neste checkpoint.
- T4 — auditoria honesta: existem serviços de alinhamento vocal→instrumental e avaliação acústica, mas o orquestrador incremental declara explicitamente shadow-only e não altera cues nem projeta. O mapper exige pares de âncoras com proveniência confiável/assinada; não há ainda trust anchor de produção provisionado nem corpus de gravações autorizadas anotadas para aceitação real. Também não foi localizada integração de transposição de áudio para 12 tons nem detecção de cortes em execução ao vivo. Não ativar promoção automática nem declarar T4 concluída sem esses pré-requisitos e testes físicos.
- Mantidos main, layout Equipe e Android/APK/DeX intocados. Histórico de certificação antiga permanece 5/9; T1–T4 são trilha paralela de validação e não alteram a contagem antiga.


## Atualização final de CI — 13/12/2026
- Build #3996 / run 49135626899 / commit ca800945ed7917d78feb2140526bc6139047395b: SUCCESS em todos os jobs, incluindo smoke UI Principal/FlaUI. Artefatos válidos até 13/03/2027: Installer id 16685286997; Portable id 16685223340; Windows x64 id 16684728662.
- Observação crítica para T3: a documentação oficial do Gemini informa suporte a apenas um URL do YouTube por solicitação, então o método atual que envia dois URLs de YouTube em um único GenerateContent precisa ser dividido em duas análises (referência vocal e playback) antes de considerar o fluxo confiável. Fonte: https://docs.cloud.google.com/gemini/platform/models/capabilities/video-understanding
- A API oficial YouTube Data API tem cota padrão de 100 chamadas search.list/dia; proposta conservadora para o Lyravoxen: limite local de 20 buscas/dia e chave YouTube separada, armazenada por DPAPI. Fonte: https://developers.google.com/youtube/data/determine_quota_cost
- Commit atual da documentação: db6f7462f0af2b24b5bd6e41707bd7ee5670fa02. Nenhuma alteração em main, Equipe ou Android.


## CONTINUIDADE — T3 Gemini single-video requests — 13/12/2026
- Implementação em andamento na Principal (feature/ai-sync-original-left), commit de código/testes 6fd871522e87ddb16c5f713cafca4393cb777776.
- Corrigido o contrato da API de vídeo: GeminiLyricsService agora analisa a referência cantada e o playback em duas solicitações GenerateContent independentes, cada uma com exatamente um URL do YouTube. A análise da referência fornece apenas guia estrutural; o modelo precisa localizar novamente os tempos no vídeo instrumental. Os tempos da referência não são copiados.
- Adicionada GeminiSingleVideoRequestPolicy, que valida URL HTTPS de YouTube, prompt não vazio e constrói parts com uma única origem de vídeo. Testes offline cobrem exatamente uma origem por requisição, prompt vazio e host não YouTube.
- O parser agora valida índice dentro da letra fornecida, texto normalizado correspondente à linha indexada, tempos finitos e ordem crescente. Resultado permanece candidato e depende da validação independente já existente; a confiança informada pelo modelo não é calibração acústica.
- Build #4001 / run 49137296120, commit 6fd8715: PENDING/aguardando runner no momento do checkpoint. Execução intermediária #3997 / run 49137249187 (commit c918503) estava em andamento; jobs Playwright, Sync Engine Windows/Ubuntu e cloud-worker SUCCESS, offline tests e inferência real Qwen3 passaram; etapa de build nativo do adblock ainda em execução. #3997 não contém a policy adicionada posteriormente e não valida o commit final.
- Não declarar T3 integralmente concluído: a busca oficial YouTube Data API com chave própria DPAPI e limite local de 20 buscas/dia ainda não foi implementada. T4 continua bloqueado por corpus autorizado, proveniência confiável e validação acústica/humana. Nenhuma alteração em main, Equipe ou Android/APK/DeX.


## CONTINUIDADE — YouTube Data API v3 e busca de referência cantada — 13/12/2026
- Build #4001 / run 49137296120 / commit de código 6fd871522e87ddb16c5f713cafca4393cb777776: SUCCESS 7/7, incluindo FlaUI Principal, Playwright, Cloud Worker, Sync Engine Windows/Ubuntu, build e Problem-Solver. Artefatos: Installer 16686925689; Windows x64 16686581264; Portable 16685759285. Expiração 13/03/2027.
- Próxima implementação T3 em andamento: YouTubeDataApiSearchService chama o endpoint oficial youtube/v3/search, região BR e idioma pt, filtra títulos sem karaoke/instrumental/playback e exige correspondência do título/intérprete. Retorna candidatos públicos com URL canônica.
- Chave YouTube separada da Gemini, armazenada por DPAPI em LocalAppData. Contador persistente por dia UTC, limite local 20 chamadas search.list/dia, bloqueio antes da 21ª chamada; estado corrompido bloqueia a pesquisa (fail-closed). Nenhuma chave ou segredo no repositório.
- FindSungReferenceAsync prioriza biblioteca local; se não houver correspondência e existir chave YouTube, consulta a API oficial e usa o primeiro candidato elegível. O fluxo Gemini agora aceita candidato online sem cues locais, mas exige que a análise isolada do vídeo cantado encontre pelo menos duas linhas antes de analisar o playback; falha sem aplicar tempos.
- Testes offline adicionados para limite 20/21, reset UTC, filtragem de karaoke/instrumental/artista, endpoint oficial, URL canônica, persistência após reinício e bloqueio de nova chamada após limite.
- Commit atual desta implementação: 72de51097a7866d2615b4f760cdc9fd8b0327b78. Build #4011 / run 49138746118 está PENDING; #4002 / run 49138496989 ainda executa etapa de build nativo em commit intermediário d693fd7; commits intermediários posteriores foram cancelados pela sequência de pushes. Não declarar a implementação nova validada até #4011 terminal SUCCESS.
- T3 ainda requer teste real com chave YouTube do usuário e vídeos públicos adequados. A seleção automatizada não garante que o resultado seja a versão correta; Gemini precisa validar conteúdo cantado. T4 continua sem corpus autorizado/âncoras confiáveis/aceite acústico humano. Histórico 5/9 permanece inalterado.


## RESULTADO FINAL — YouTube Data API v3 — 13/12/2026
- Build #4013 / run 49139143740 / código 5a1c7a9d313a3533c7f189d2e7cb0bd0603615c1: SUCCESS 7/7. Passaram Playwright, Sync Engine Windows/Ubuntu, Cloud Worker (incluindo help_coverage.py), build Windows, Desktop UI smoke test Principal/FlaUI e Problem-Solver checkpoint.
- Os testes YT-1/YT-2/YT-3 passaram: cota local 20/21 e reset UTC; filtragem de karaoke/instrumental/playback e artista; chamada HTTP simulada ao endpoint oficial; URL canônica; contador persistente após reinício; bloqueio da 21ª chamada sem tráfego de rede.
- Build principal, teste de linha do tempo, verificação dos três artefatos e smoke test visual concluídos com sucesso. Artefatos publicados: Installer 16687285509; Portable 16686662800; Windows x64 16686579322. Expiração 13/03/2027.
- A tela Configurar Gemini agora mantém campos separados para Gemini API e YouTube Data API v3. As duas chaves são protegidas por DPAPI no perfil do usuário; nenhuma é versionada. Os botões Salvar chave YouTube e Limpar chave YouTube estão documentados em MainWindow.Help.cs.
- Integração: a busca usa região BR/idioma pt, verifica título/intérprete e descarta resultados identificados como karaoke, instrumental ou playback. Biblioteca local tem prioridade; se não houver referência, a busca oficial oferece um candidato. O vídeo candidato precisa passar pela análise Gemini e fornecer ao menos duas linhas cantadas antes de qualquer análise do playback.
- Limite local: 20 chamadas search.list por dia UTC, contador persistente em LocalAppData; estado corrompido bloqueia a busca. O limite não substitui as cotas e restrições da própria Google Cloud.
- Próximo teste real obrigatório: usuário inserir sua chave YouTube Data API v3 e a chave Gemini separadamente, carregar uma música/playback público com letra conhecida, observar seleção da referência cantada e conferir os tempos no Windows. CI não prova sincronização acústica humana.
- T4 ainda não certificado: falta corpus de gravações autorizadas, âncora de confiança de produção e validação acústica/humana; transposição em 12 tons e detecção de cortes ao vivo seguem pendentes. Histórico 5/9 não foi alterado. Nenhuma mudança em main, Equipe ou Android/APK/DeX.


## ATUALIZAÇÃO DO CHECKPOINT — build #4013 concluído — 13/12/2026
- Run 49139143740 / commit de código 5a1c7a9d313a3533c7f189d2e7cb0bd0603615c1 finalizou SUCCESS 7/7. O job build e a verificação dos três artefatos foram SUCCESS; FlaUI Principal também SUCCESS.
- Artefatos finais: Installer 16687285509; Portable 16686662800; Windows x64 16686579322. Expiram em 13/03/2027.
- A falha intermediária #4011 foi cobertura da Ajuda para dois botões novos; corrigida em MainWindow.Help.cs e confirmada no #4013. A falha intermediária #4012 repetiu a mesma cobertura antes dessa atualização; não representa o commit final.
- O build #4013 valida a integração YouTube Data API v3 e a chave DPAPI em compilação/CI, mas não valida com chave real do usuário nem confirma sincronização acústica em gravação real. Próxima ação: teste manual Windows com as duas chaves separadas e vídeo público cantado + playback autorizado.


---

## 13/12/2026 — Configuração guiada da YouTube Data API

- Commit de produto: `81dfdb7c0d795353946a447889b105a2e94572c0`; documentação complementar: `docs/YOUTUBE_API_SETUP_UI_CHECKPOINT_2026-12-13.md`.
- Janela Configurar Gemini passa a oferecer **ⓘ Criar chave YouTube** (Google Cloud → Credenciais) e **Ativar YouTube API** (YouTube Data API v3). Campo separado de chave YouTube já existia; agora há atalhos diretos. Os botões abrem páginas oficiais no navegador, sem autenticar nem criar chave automaticamente.
- DPAPI CurrentUser significa credencial local ao perfil Windows/computador. Para outro PC (ex.: igreja), cadastrar a chave nesse próprio Lyravoxen; não copiar o arquivo DPAPI.
- Captura do usuário confirma YouTube Data API v3 como **Ativado** no projeto Google Cloud selecionado; ainda falta criar a credencial API Key.
- A resposta HTTP 401 na URL REST de artefato GitHub indica falta de autenticação para baixar via API; usar a página Actions autenticada → execução #4013 → Artifacts → portable.
- CI do novo commit ainda não confirmado; aguardar execução terminal antes de distribuir novo Portable.
- Preservados main, Equipe e Android/APK/DeX. Estado funcional acústico permanece 5/9; nenhuma validação real foi concluída por este ajuste de configuração.


## DIRETRIZ DE PRODUTO — conta Google e YouTube API integrada — 13/12/2026
- Solicitação do usuário registrada em `docs/PRODUCT_VISION_GOOGLE_ACCOUNT_YOUTUBE_API_INTEGRATION_2026-12-13.md` (commit `6ddbf9b6183e4e8a11b7fa643c0ca6659a1c5d0b`).
- Objetivo: configuração permanente dentro do aplicativo; usuário comum não deve precisar criar manualmente uma chave no Google Cloud sempre que instalar o Lyravoxen.
- Direção proposta: backend central do Lyravoxen como padrão (segredo mantido apenas no servidor, nunca embutido no cliente), autenticação/identidade do usuário, rate limit e gestão de cotas; chave própria opcional para avançados; Gemini permanece independente.
- UX desejada: área na aba do navegador YouTube com conexão/estado da conta, estado da API, testar conexão, configurar serviço e opção de chave própria; login Google não gera nem habilita API automaticamente.
- Multi-PC: no modo chave própria, cadastrar em cada perfil Windows via DPAPI; no modo central, autenticar no serviço sem copiar segredo. Validar termos/cotas Google, segurança, abuso, revogação e custos antes de produção.
- Separação obrigatória: isto é visão/diretriz registrada, NÃO implementação concluída. #4013 continua sendo a última build SUCCESS conhecida; #4014 (commit `81dfdb7`) terminou FAILURE, portanto não distribuir artefato dessa execução. Para teste imediato, usar Portable do #4013, sabendo que ele não contém atalhos adicionados no commit #4014 nem a futura experiência centralizada.
- Restrições preservadas: apenas `feature/ai-sync-original-left`; não alterar `main`, Equipe ou Android/APK/DeX. Sincronização acústica real permanece 5/9, pendente de validação humana.


## INVESTIGAÇÃO E CORREÇÃO — Gemini/YouTube API — 13/12/2026
- Branch exclusiva: `feature/ai-sync-original-left`. Head atual: `13fc9d3d0e68464a07bdcff752fe056c7c42133b`.
- Evidência do teste real do usuário: Gemini UI mostrou `The given key was not present in the dictionary.` com chave recém-criada e visível no AI Studio sob projeto `Default Gemini Project`, nível gratuito. A mensagem, isoladamente, não prova chave inválida.
- Causa provável localizada no código: `TestGeminiConnectionAsync` acessava sem validação `candidates[0].content.parts[0].text`; respostas legítimas sem candidates/text (ex.: bloqueio/feedback/erro estruturado) lançavam exceção em vez de exibir diagnóstico.
- Correção commit `fa98579a1b891acc7167a815e6fbc1f00d75f0cc`: leitura defensiva da resposta Gemini; apresenta erro detalhado do endpoint, trata ausência de candidates/content/parts e JSON inválido sem KeyNotFoundException.
- Correção commit `61074f3d6e5d21dd04f0192795be92aba5f8c9a8`: teste independente YouTube Data API v3 usando `videos.list` (custo de cota do Google de 1 unidade), sem consumir o limite local de 20 buscas/dia.
- Correção commit `13fc9d3d0e68464a07bdcff752fe056c7c42133b`: botão `Testar YouTube` adicionado à janela de credenciais; teste verifica resposta da API e expõe mensagem de erro do Google.
- CI: Windows build #4015 (commit `fa98579`) estava em execução; #4016 (commit `61074f3`) foi cancelada pelo enfileiramento; Windows build #4017 (commit `13fc9d3`) estava pendente no último registro. Não distribuir Portable até #4017 concluir com sucesso e os artefatos serem verificados.
- Não apagar/desinstalar o aplicativo atual antes do novo Portable; chaves DPAPI são locais ao usuário Windows e a reinstalação/remoção de dados locais pode afetar a persistência. Não solicitar ao usuário que compartilhe chaves.
- Próximo passo: verificar CI #4017, corrigir falhas se houver; em sucesso, verificar artefatos e entregar Portable. Testes manuais exigidos: botão Testar Gemini com chave do projeto Default Gemini Project; botão Testar YouTube; persistência após reiniciar; depois busca real de referência. Teste de API bem-sucedido não comprova alinhamento acústico.
- Visual: nenhuma alteração intencional no XAML/layout/identidade Principal; somente lógica de diagnóstico e controles na janela existente de credenciais. Confirmar screenshot após novo Portable.
- Não alterar `main`, Equipe, Android/APK/DeX. Marco de sincronização acústica real continua 5/9 até validação humana com áudio autorizado.


## ENTREGA WINDOWS — builds #4018 e #4019 — 13/12/2026
- CI #4018: SUCCESS. Head `8fab96893703117efc1ac2ff03497e39b2a342f8`.
- CI #4019: SUCCESS. Head `6e34e10ccc9fb7978b179c09db4d6eaa3545013e`. Todos os jobs passaram: Sync engine Ubuntu/Windows, cloud-worker-tests, Playwright, build Windows, Desktop UI smoke test (Principal/FlaUI), problem-solver checkpoint/triage.
- Build Windows confirmou: Build, assets/AI worker payload, pacote Portable ZIP, instalador Inno Setup, upload e verificação dos três artefatos.
- Artefatos do run #4019 (expiram 13/03/2027): `Lyravoxen-Principal-Windows-x64-portable` (ZIP 88.4 MB, artifact ID 16691528518); `Lyravoxen-Principal-Installer-Windows-x64` (ZIP 62.8 MB, artifact ID 16691568485); `Lyravoxen-Principal-Windows-x64` (ZIP 88.4 MB, artifact ID 16691259202).
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/49150174788
- Próximo passo do usuário: baixar Portable ZIP em Artifacts, extrair em pasta nova e testar sem remover a versão antiga. O instalador é alternativa; não é necessário apagar dados locais.
- Gemini: chave API é criada uma vez e armazenada DPAPI local; não é necessário recriar a chave a cada uso. Free tier, quando elegível e usando modelo/limites gratuitos, não exige compra de tokens. Ao atingir quota 429, aguardar reset; não ativar faturamento. Se API responder 403 "free tier unavailable", a elegibilidade do projeto/conta está bloqueada e criar novas chaves no mesmo projeto não resolve; manter Gemini opcional e priorizar caminhos locais/offline e provedores realmente gratuitos. Não garantir acesso gratuito para todos os projetos/contas.
- Código atualizado no commit #4019: teste Gemini com diagnóstico defensivo tanto no botão de conexão quanto na análise de vídeo; YouTube Data API test separado.
- Testes CI não substituem validação manual das chaves reais nem sincronização acústica com gravação autorizada. Não declarar sincronização acústica validada sem teste de áudio real.
- Escopo preservado: branch exclusiva `feature/ai-sync-original-left`; não alterar `main`, Equipe, Android/APK/DeX.
