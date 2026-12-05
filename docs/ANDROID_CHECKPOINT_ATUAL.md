# Lyravoxen Android — checkpoint atual
Data: 05/12/2026
Branch: `feature/android-foundation`
HEAD documental confirmado antes desta atualização: `9af9332a15699777b976c37425112c872bb1eff2`

## Escopo e regras
- Somente APK Android nesta branch. Não alterar `main`, não fazer merge e não trabalhar na versão Windows/PC.
- Kotlin, Jetpack Compose/Material 3, JDK 17, minSdk 23. Sem root, Shizuku ou APIs pagas.
- Priorizar aparelhos antigos e leves; manter ABIs arm64-v8a, armeabi-v7a, x86 e x86_64 quando suportadas.
- Executar em lotes duplos relacionados, implementação e validação separadas. Reduzir espera, pesquisas repetidas e testes redundantes, mas nunca retirar testes de integridade ou enfraquecer assertions.
- Não enviar código enquanto CI Android estiver ativa: workflow `.github/workflows/android-build.yml` usa `cancel-in-progress: true`.
- Meta operacional: pelo menos +5,00 p.p. reais por conversa. Não contar plano, documentação, commits isolados, CI incompleta, cancelada ou sem APK.
- Sugestões arquiteturais não são consideradas aprovadas até confirmação do usuário.

## Progresso
- Global oficial: **59,75%**.
- Crédito funcional desta conversa: **0,00 p.p.** até gate completo.
- Piso desta conversa: +5,00 p.p. reais, sem arredondamento ou antecipação.
- P2-06 potencial +1,00 p.p.; P2-05A potencial +1,50 p.p.; ainda sem crédito.

## CI #437 — aprovada
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47527424315
SHA: `9a12ade710e89c0f5585eda660916b5553b65ec7`
- 172/172 unitários + 68/68 instrumentados = 240/240.
- APK extraído 17.715.672 bytes; SHA-256 `2c0fffb05c59efde0ce539da4d6cbacf70ca7cbd2a60ca56b4e525fede2be76f`.
- Artifact APK 15936066592; reports 15936226159.

## CI #438 — aprovada
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47528324754
SHA: `a2b87a3e51ca87e9d8866a18194b4743696bd2f9`
- 174/174 unitários (32 arquivos/suítes) + 68/68 instrumentados = 242/242; zero falhas, erros ou ignorados.
- APK extraído 17.715.667 bytes; SHA-256 `d2014c79cd81e6a2fe46824ea359313607a3a93df0b780a2163f22e6212e6a09`.
- ZIP artifact digest SHA-256 `ccf24a80ba9b5ce15cb494c31d2ff36002ad5ad23b1b284c63e336341839a78f`.
- APK artifact 15936511998; reports artifact 15936467254.
- Cobriu reserva síncrona de ID, bloqueio de saves simultâneos, geração de rascunho contra callbacks obsoletos e limpeza da pasta ao carregar prepared song.
- P2-06 ainda não creditado: snapshot de SavedSong ainda era construído dentro da coroutine; também havia mensagem de sucesso falsa em três callsites. Esses pontos foram endereçados em commits seguintes, ainda aguardando CI.

## P2-06 — snapshot imutável e feedback real
Commit inicial: `d22dfb6d00a0c84b714a066b022bb7e086a6c014`
- `saveSong()` passou a capturar SavedSong imutável de todos os campos antes de `scope.launch`: ID, título, intérprete, URL, letra, timestamp, URIs de áudio, autor, cues, lead offset e pasta.
- Grava exatamente o snapshot, sem ler estado Compose alterável dentro da coroutine.
- Removidas mensagens de sucesso imediatas dos três callsites.
- Criado teste unitário de snapshot de rascunho A preservando todos os campos mesmo após existir rascunho B.
Commit corretivo: `9af9332a15699777b976c37425112c872bb1eff2`
- Removida declaração duplicada de `generationAtStart`.
- Carga inicial da biblioteca agora trata falha de `store.all()` com mensagem explícita em vez de deixar erro mascarado como biblioteca vazia.
- CI #439 (run 47530162791, SHA d22dfb6...) cancelada pela política de concorrência antes de compilar; **não conta**.
- CI #440 (run 47530210032, SHA 9af9332...) estava IN_PROGRESS na última consulta; etapa de compilação principal ativa, unit tests/instrumentação/APK pendentes. Nenhum outro código deve ser enviado até #440 encerrar.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47530210032
- Observação de auditoria: garantir `isSavingSong = false` em bloco `finally`, inclusive em falha inesperada, antes de fechar P2-06. Se precisar corrigir depois de #440, enviar um novo commit e aguardar CI própria.

## Risco de áudio — não alterar sem decisão
`localAudioUris` é simultaneamente a fila global do Media3 (persistida em settings e ligada à MediaSession/ExoPlayer existente) e o valor gravado em `SavedSong.audioUris`. `startNewSong()` não limpa a fila atualmente; limpar esse estado cegamente pode pausar/limpar o player por causa do LaunchedEffect que interpreta fila vazia. A separação entre fila global e áudio associado individualmente a cada música continua como proposta pendente, não aprovada. Não apagar arquivos físicos nem interromper a reprodução. Testes necessários após decisão: salvar música A com áudio A; nova música B sem associação A; prepared song sem herdar A; reabrir A restaurando URIs A.

## P2-05A — backup/restore, próximo lote duplo
Já existe `LibraryBackupCodec.kt`, JSON v1, política `uri-references-only`, cinco testes unitários. Não recriar codec.
Tarefa A — AndroidLibraryStore:
- Implementar `readAllStrict()`; usar em `all/save/delete/mergeBackup`.
- Não usar fallback `getOrDefault(emptyList())` em leitura/mutação; validar root ARRAY, objetos, IDs não vazios/duplicados, timestamps e cues.
- Se corrompido, falhar sem mutação e preservar JSON original byte a byte.
- `exportBackup()`, `mergeBackup(json)`, mutex, Dispatchers.IO e commit verificado.
- Resultado do merge deve informar added/updated/unchanged.
- Empate de timestamp: versão local vence; adicionar teste explícito.
Tarefa B — SAF:
- ActivityResultContracts.CreateDocument("application/json") e OpenDocument().
- ContentResolver em Dispatchers.IO; validar o arquivo inteiro antes de mutação.
- Feedback de sucesso/falha/cancelamento; explicar que mídia é somente referência URI, não conteúdo binário.
- Instrumentados: JSON inválido, store corrompido, save/delete/import sem mutação e bytes preservados, merge com timestamp novo/igual, export/import/cancelamento, metadados/cues/folders/URIs.
- Codec existente e seus testes devem ser estendidos, não recriados.
Depois do P2-05A, em lote separado: endurecer `PreparedNextSongStore.readAll()` e mutações enqueue/remove/move contra corrupção e mapNotNull silencioso.

## Outros pacotes funcionais pendentes
- P1-04 player/fila local: +2,25 p.p. pré-registrados; auditar restauração da fila, posição, repeat, auto-advance, adição, remoção e reordenação, sem criar outro MediaSession/ExoPlayer.
- P1-03 sincronização temporal de letras: +2,25 p.p. pré-registrados; validar cues por bloco, antecipação, paused/seek, rewind e persistência.
- Não creditar até todos os gates e APK do mesmo SHA.

## Tecnologias e requisitos permanentes
Manter Media3/MediaSession existentes, letras/cues, metadados manuais, pastas, fila, biblioteca offline, Pedidos/ACK, Device Guardian, Freeze Guardian, desktop Android independente/multi-display e receptor Web local. USB-C/HDMI/VGA/USB/Ethernet dependem do aparelho/adaptador real. DisplayLink Direct não aprovado sem confirmar licença/custo. Sem serviços pagos.

## Próxima ação
1. Acompanhar CI #440 até resultado final; extrair XMLs, contar testes e verificar APK e ABIs do SHA 9af9332.
2. Se falhar, corrigir causa real sem retirar assertions; garantir `finally` para liberar trava save.
3. Somente após CI encerrada, iniciar Lote 2 P2-05A (store estrito + teste de empate) e SAF/UI.
4. Atualizar os documentos de continuidade após gates reais, com commit confirmado e SHA branch conferido.


## Auditoria de continuidade — 05/12/2026 (sessão em andamento)

- Branch observada no início desta auditoria: `feature/android-foundation`, HEAD `39c6623139b443977c365ccca0bfec4676179eb9`. A CI #440 continua executando o SHA de código `9af9332a15699777b976c37425112c872bb1eff2`, run https://github.com/jabesguitar/Lyravoxen/actions/runs/47530210032. Compile Kotlin/Compose SUCCESS; setup do emulador/KVM SUCCESS; instrumentação em display secundário IN_PROGRESS; geração e upload do APK e relatórios ainda pendentes. Não enviar código Android enquanto esta execução estiver ativa, pois concurrency cancel-in-progress pode cancelar a CI.
- Auditoria real de `AndroidLibraryStore.kt`: `readAll()` ainda usa `runCatching { ... }.getOrDefault(emptyList())`; tanto `save()` quanto `delete()` usam essa leitura permissiva antes de gravar. Risco confirmado: JSON corrompido pode parecer biblioteca vazia e ser sobrescrito. A implementação seguinte deve usar leitura estrita em `all/save/delete/mergeBackup`, validar raiz ARRAY, objetos, IDs não vazios/únicos, timestamps e cues, e abortar sem mutar/preservar o texto JSON original byte a byte.
- `LibraryBackupCodec.kt` já existe (JSON v1; schema `lyravoxen-library-backup`; audioPolicy `uri-references-only`), preservando metadados manuais, autor, intérprete, letra, cues, lead offset, pastas e URIs. Não recriar. Já existem cinco testes unitários. Acrescentar teste explícito de empate de timestamp: local vence. O merge existente já substitui apenas quando importado.updatedAt > local.updatedAt.
- `AndroidLibraryStoreInstrumentedTest.kt` possui testes de metadados, leitura de registros legados, edição sem duplicação, prepared song e exclusão. Ampliar para corrupção local/backup inválido, ausência de mutação e preservação byte a byte, merge com data maior/igual, export/import/cancelamento e round-trip de metadados/cues/pastas/URIs.
- SAF: `MainActivity.kt` já importa `ActivityResultContracts` e usa `OpenDocument`/launchers; implementar `CreateDocument("application/json")` e `OpenDocument()` para backup, I/O via `ContentResolver` em `Dispatchers.IO`, validação integral antes de mutação e feedback de sucesso/falha/cancelamento. Explicar que áudio é exportado como referência URI, não bytes.
- Auditoria P2-06: em `saveSong()`, `isSavingSong = false` permanece depois de `result.onSuccess/onFailure`, sem `finally`. Corrigir para liberação garantida após a CI #440 terminar e validar no CI seguinte.
- `PreparedNextSongStore.readAll()` também mascara corrupção com `getOrDefault(emptyList())` e `mapNotNull`; manter como lote separado depois do P2-05A, protegendo enqueue/remove/move e preservando JSON corrompido.
- Contabilidade permanece global 59,75%; crédito funcional desta conversa 0,00 p.p.; meta +5,00 p.p. reais. Esta auditoria/documentação não recebe crédito. Não contar até todos os testes integrais e APK do mesmo SHA estarem confirmados.
- Decisão pendente sem autorização: separar fila global Media3 de áudio associado à música individual. Não limpar `localAudioUris`, não alterar `startNewSong()`, não parar/limpar player ou apagar arquivos sem confirmação do usuário.



## CI #440 aprovada / P2-06 e P2-05A lote A enviados — 05/12/2026

- CI #440 / run 47530210032 / SHA 9af9332a15699777b976c37425112c872bb1eff2: SUCCESS integral. 175/175 unitários (32 XMLs) + 68/68 instrumentados (16 suítes) = 243/243; zero failures/errors/skipped. APK artifact 15937645759; ZIP 17.014.209 bytes, SHA-256 ZIP 6a00ae0e953ad01dff487ff60d2f046c5cd37a5dae520513f178a16ef4483571; APK interno 17.715.664 bytes, SHA-256 3b89ca6b11725f6b2883edb9e4dead33f5436d99271cd07ac62c93ba18988c0f; ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Reports artifact 15937142175, ZIP SHA-256 415862072cfb2949a4381efdb5986832e739fa584350709101ddd9fd2a57a0a8.
- Commit funcional enviado: 625fa37bd68c64973f73faff887a314eb620792d. saveSong() agora libera a trava em finally. AndroidLibraryStore agora usa leitura estrita; corrupção bloqueia all/save/delete/export/merge sem alterar o JSON original. Implementados exportBackup/mergeBackup, mutex/IO, resultado added/updated/unchanged e merge que preserva local no empate. Testes unitários e instrumentados adicionados.
- CI #441 / run 47531373655 / SHA 625fa37bd68c64973f73faff887a314eb620792d: IN_PROGRESS na última consulta; compile em andamento. Não enviar código Android até a conclusão.
- Lote SAF preparado, não integrado: blob MainActivity c1252fc3a87f5f67fcd8159e7b60302e3c299d68 baseado no HEAD testado; CreateDocument/OpenDocument, ContentResolver em IO, feedback de cancelamento/erro/sucesso e botões em Letras. Depois da #441, conferir aplicabilidade ao HEAD e integrar com instrumentação.
- Contabilidade permanece 59,75% global; P2-06 e P2-05A lote A não creditados até CI #441 integral + APK/hash do mesmo SHA. Meta desta conversa: +5,00 p.p. reais; documentação e commits não contam.



## Checkpoint operacional consolidado — 05/12/2026 — CI #440–#443

### Progresso e contabilidade
- Global oficial após aceite P2-06: **60,75%**.
- Crédito funcional desta conversa: **+1,00 p.p.** (P2-06).
- Meta obrigatória desta conversa: **+5,00 p.p. reais**; faltam **+4,00 p.p.**.
- P1-03 (+2,25) e P1-04 (+2,25) já foram aprovados/creditados na CI #421; P1-05 (+1,50) foi aprovado/creditado na CI #435. Não recontar.
- P2-06 (+1,00) aprovado na CI #441.
- P2-05A (+1,50) continua sem crédito até validar integralmente backup JSON/SAF, testes, APK e SHA do mesmo commit.
- P2-05B (+2,50) é proposta separada de backup portátil com bytes de áudio incorporados, registrada em docs/ANDROID_BACKUP_MEDIA_ARCHIVE_PROPOSAL.md; aguarda aprovação explícita do usuário, não implementar nem creditar antes disso. Se aprovado e validado, P2-06 + P2-05A + P2-05B totalizam +5,00 p.p. nesta conversa.

### CIs e APKs confirmados
- CI #440 / run 47530210032 / SHA 9af9332a15699777b976c37425112c872bb1eff2: SUCCESS; 175/175 unitários + 68/68 instrumentados = 243/243; zero falhas/erros/ignorados. APK interno 17.715.664 bytes; SHA-256 3b89ca6b11725f6b2883edb9e4dead33f5436d99271cd07ac62c93ba18988c0f. ABIs arm64-v8a, armeabi-v7a, x86, x86_64. APK artifact 15937645759; reports artifact 15937142175.
- CI #441 / run 47531373655 / SHA 625fa37bd68c64973f73faff887a314eb620792d: SUCCESS; 176/176 unitários + 71/71 instrumentados = 247/247; zero falhas/erros/ignorados. APK interno 17.715.668 bytes; SHA-256 44c6cbdc066f942fc32c1dff2124e1b1141c09f526e8c868ee39483704c5fd56. APK artifact 15937237928; reports artifact 15937576945.
- CI #442 / run 47532169385 / SHA b9e37cce295377367f165db3241caef5823e0395: FAILURE somente por três métodos novos em PreparedNextSongStoreInstrumentedTest retornarem Boolean em vez de Unit/void (JUnit InvalidTestClassError). 176/176 unitários passaram; instrumentação reportou 72 testes com 1 falha de inicialização de classe; os outros testes passaram. APK não foi gerado. Reports artifact 15937672944; ZIP SHA-256 be10ff12698dcd5984910487e6d670aaac786c22961592d7a63e961a9edbd8f7.
- Correção no commit ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab: acrescentado Unit como retorno final nos três métodos; nenhuma assertion removida. O mesmo commit integra SAF, endurecimento da fila, validação estrita de tipos no codec, teste dos controles de backup e documento de proposta P2-05B.
- CI #443 / run 47533063797 / SHA ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab: IN_PROGRESS na última consulta; setup do SDK/Gradle concluído e compile Kotlin/Compose em execução. Não enviar outro código enquanto ativa.

### Implementado no lote atual
- P2-06: snapshot SavedSong capturado antes da coroutine; trava liberada em finally; feedback de sucesso/falha somente após resultado real; identidade estável ao editar e ao carregar música preparada; carga inicial da biblioteca reporta erro.
- P2-05A Lote A: AndroidLibraryStore.readAllStrict; corrupção bloqueia all/save/delete/export/merge e preserva o JSON original; exportBackup/mergeBackup sob Mutex e Dispatchers.IO; commit verificado; contadores added/updated/unchanged; empate de timestamp mantém local.
- P2-05A Lote B: CreateDocument/OpenDocument, ContentResolver em Dispatchers.IO, feedback de cancelamento/sucesso/erro, aviso de áudio URI-only e controles visuais em Letras. Import valida o documento antes de mutar.
- Endurecimento adicional: PreparedNextSongStore agora rejeita JSON/objetos/IDs duplicados inválidos; enqueue/remove/move não descartam corrupção; registros legados sem createdAt continuam válidos como 0; falha de leitura da fila não impede inicialização das demais áreas.
- LibraryBackupCodec v1 valida tipo de schema/version/exportedAt/audioPolicy, IDs, timestamps, cues e tipos dos campos opcionais antes de retornar qualquer registro.
- Não há APK #442 porque a CI falhou; o código atual só poderá receber crédito após #443 ou uma correção subsequente integral.

### Tecnologias e decisões preservadas
- Kotlin, Jetpack Compose, Material 3, JDK 17, minSdk 23; APIs Android públicas; SAF ActivityResultContracts; ContentResolver; Dispatchers.IO; Mutex; SharedPreferences com commit verificado; JSON v1; SHA-256 para proposta ZIP; Media3/MediaSession/ExoPlayer únicos.
- Sem APIs pagas, root, Shizuku ou serviços externos.
- Backup P2-05A contém metadados e referências URI, não bytes de áudio.
- Separação entre fila global Media3 e áudio individual SavedSong continua pendente de aprovação. Não limpar localAudioUris, não alterar startNewSong(), não parar player nem apagar arquivos sem autorização.
- Hardware HDMI/USB-C/VGA/Ethernet depende de suporte real do aparelho/adaptador; emulador não prova compatibilidade física.

### Próximas ações
1. Aguardar CI #443. Se SUCCESS, baixar artifacts, contar todos XMLs, conferir APK/manifest/ABIs/tamanho/SHA do mesmo SHA.
2. Se #443 falhar, diagnosticar relatório real e corrigir sem retirar assertions; nova CI integral.
3. Só após gate integral, creditar P2-05A +1,50 p.p. e atualizar global para 62,25% (crédito desta conversa +2,50).
4. Perguntar ao usuário se aprova P2-05B: arquivo ZIP portátil com manifesto + áudio real, deduplicação por SHA-256, SAF, staging/rollback e restauração de URIs locais; peso proposto +2,50 p.p., ainda 0,00.
5. Manter o objetivo de +5,00 p.p. nesta conversa; não inventar pesos nem recontar pacotes históricos.



## CI #443 SUCCESS — P2-05A aceito — 05/12/2026

- CI #443 / run 47533063797 / SHA ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab: SUCCESS integral.
- Relatórios auditados diretamente: 177/177 testes unitários (32 suítes) + 76/76 instrumentados (17 suítes) = **253/253**, zero failures/errors/skipped.
- APK artifact 15938154594; ZIP 17.030.585 bytes; ZIP SHA-256 08689a8d2680e1918aedc625a84a1978a952f0240a4532bddb1267214d3025b0. APK interno 17.732.048 bytes; SHA-256 27da09d6c30a7f0ed88edb824074cae27ad747df34cb500110cdfe7d97ba3fa9. Manifest presente; ABIs arm64-v8a, armeabi-v7a, x86 e x86_64. Reports artifact 15938955224; ZIP 504.954 bytes; SHA-256 b756a7c88a246d4ec56e73b15281f83786fddd128a2398d778ec613e442c65f8.
- P2-05A aprovado: leitura estrita da biblioteca, preservação byte a byte em corrupção, exportBackup/mergeBackup, validação estrita do JSON v1, merge por timestamp com local vencendo empate, SAF CreateDocument/OpenDocument, ContentResolver em IO, feedback de cancelamento/sucesso/erro, aviso URI-only e UI de backup. Testes de armazenamento, corrupção, merge, tipos inválidos e despacho dos botões passaram.
- CI #442 / run 47532169385 falhou apenas na inicialização de PreparedNextSongStoreInstrumentedTest por três métodos retornarem Boolean em vez de Unit; correção aplicada no commit ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab sem remover assertions. CI #443 confirmou a correção.
- P2-06 +1,00 p.p. (CI #441) e P2-05A +1,50 p.p. (CI #443) aprovados. Global oficial **62,25%**; crédito funcional desta conversa **+2,50 p.p.**; meta +5,00; faltam +2,50.
- P1-03/P1-04 já creditados em #421 e P1-05 em #435; não recontar.
- Proposta P2-05B registrada em docs/ANDROID_BACKUP_MEDIA_ARCHIVE_PROPOSAL.md: backup ZIP portátil com manifesto + bytes de áudio, SHA-256, deduplicação, SAF, staging/rollback e remapeamento de URIs. Peso proposto +2,50 p.p.; aguarda aprovação explícita do usuário; crédito 0,00 e nenhuma implementação iniciada.
- Próxima etapa: solicitar confirmação do usuário para P2-05B; se aprovada, implementar em dois lotes (formato/streaming e restauração/transação), validar ZIP seguro, integridade, rollback, cancelamento, mídia restaurada reproduzível pelo Media3 e APK do mesmo SHA.
- Global permanece 62,25% até novo pacote aprovado e integralmente validado. Não inventar progresso.


## PROTOCOLO OBRIGATÓRIO DE EXECUÇÃO CONTÍNUA EM LOTES — 05/12/2026

**Objetivo:** impedir que uma CI ativa seja confundida com motivo para encerrar ou suspender o desenvolvimento. A meta é manter execução contínua, em lotes de dois pacotes relacionados, sem retrocesso e sem cancelar validações.

### Regra principal: CI ativa não significa parar
1. Ao iniciar/retomar, consultar HEAD real da branch, workflow ativo, jobs, etapas e artifacts. Não confiar apenas em registros históricos.
2. Se houver CI ativa com `cancel-in-progress: true`, NÃO enviar outro commit de código para a mesma branch até essa execução terminar. Isso evita cancelar a validação em andamento.
3. Enquanto a CI executa, continuar trabalhando na mesma conversa: analisar resultados anteriores, revisar arquivos adjacentes, preparar a implementação do próximo lote em rascunho isolado, preparar testes unitários/instrumentados, critérios de aceitação, comandos de validação e lista exata de arquivos. Não ficar repetindo consultas idênticas nem enviar mensagens de progresso sem conteúdo.
4. Preparar o próximo lote sem mover a branch ativa. Quando possível, manter patch/rascunho fora da referência da branch; não criar commit concorrente na branch ativa. Após a CI terminar, buscar novamente o HEAD e integrar o rascunho sobre o SHA efetivamente validado.
5. Assim que a CI concluir, ler conclusão e logs, baixar relatórios, contar testes e conferir APK/manifest/ABIs/tamanho/SHA. Se sucesso, creditar somente o pacote validado e enviar o próximo lote preparado. Se falha, identificar causa, corrigir sem retirar assertions nem reduzir cobertura e disparar nova CI; depois continuar o lote seguinte.
6. Não terminar o ciclo apenas porque uma CI começou, porque uma consulta retornou `in_progress`, ou porque um lote foi commitado. Continuar com trabalho independente e preparar o próximo envio. Se a execução ainda estiver ativa no fim do turno, deixar o próximo lote e sua matriz de testes documentados, com comando de retomada que ordene continuar automaticamente a partir do estado real.
7. Não alegar execução em background depois do encerramento do turno. A continuidade ocorre dentro de cada sessão ativa e é retomada pelo comando integral no chat seguinte.

### Pipeline de dois lotes
- **Lote A:** implementar pacote funcional e seus testes.
- **Gate A:** CI completa; auditar XMLs, APK e SHA do mesmo commit.
- **Enquanto Gate A executa:** preparar Lote B, incluindo testes e critérios, sem atualizar a branch que cancelaria A.
- **Lote B:** após Gate A concluir, integrar sobre o HEAD mais recente e enviar.
- **Gate B:** repetir validação integral; corrigir falhas e continuar.
- Em caso de falha de A, não descartar B: preservar o rascunho, ajustar dependências e continuar após a correção.
- Manter fila explícita: pronto para preparar / preparado aguardando CI / enviado / CI ativa / aprovado / falhou e corrigir.

### Protocolo de polling e economia de tempo
- Consultar a execução ativa e seus jobs em conjunto; evitar chamadas repetidas sem mudança.
- Enquanto o emulador/instrumentação executa, fazer revisão estática, preparar testes de regressão e auditar APIs/compatibilidade dos próximos arquivos.
- Fazer nova consulta quando houver tempo razoável para mudança de etapa ou quando o trabalho paralelo estiver pronto; não usar loops de consultas frenéticas.
- Ao terminar, verificar artifacts e relatórios antes de decidir o próximo envio.
- Se houver limitação real da ferramenta ou do tempo da sessão, registrar exatamente o bloqueio e deixar a retomada executável; nunca transformar uma espera técnica em encerramento voluntário.

### Regras de qualidade que não podem ser relaxadas
- Não remover testes, assertions, cenários de regressão nem validações para obter CI verde.
- Não creditar planejamento, documentação, commits, CI incompleta/cancelada ou APK de SHA diferente.
- Não inventar percentuais. Meta mínima de +5,00 pontos percentuais reais por conversa; contabilizar apenas pacotes completos e aprovados.
- Atualizar checkpoint, memória cronológica, métrica, roadmap, build index e comando integral após cada pacote importante.
- Não pedir ao usuário que repita dados já registrados. Solicitar confirmação somente para decisões realmente pendentes ou irreversíveis.
- Não alterar `main`, não fazer merge e trabalhar somente em `feature/android-foundation`.
- Preservar Kotlin, Jetpack Compose, Material 3, JDK 17, minSdk 23, Media3/MediaSession única, compatibilidade com aparelhos modestos, APIs gratuitas/local-first, sem root ou Shizuku.
- Não fazer alterações que possam parar a reprodução ou limpar `localAudioUris` enquanto a decisão sobre separar fila global e áudio por música estiver pendente.

### Próxima fila já definida
1. P2-05B: proposta de backup portátil ZIP com mídia real, ainda aguardando aprovação explícita. Não implementar antes de aprovada.
2. Enquanto a aprovação não chega, preparar a matriz de aceitação de P2-05B sem alterar código: round-trip de uma/múltiplas faixas, deduplicação por SHA-256, URI sem permissão, ZIP truncado, hash incorreto, zip-slip, caminhos absolutos, entradas duplicadas, versão desconhecida, IDs duplicados, cancelamento durante export/import, falta de espaço, rollback, remapeamento para URI privada e reprodução Media3.
3. Após autorização, executar exportação/streaming (Lote A) e restauração/transação (Lote B), cada um com testes unitários e instrumentados. Durante a CI do Lote A, preparar a restauração em rascunho; não enviar código até o gate A terminar.
4. Se P2-05B não for aprovado, não ficar parado: selecionar o próximo pacote Android já autorizado no roadmap, preparar seus dois lotes e executar sem ultrapassar decisões pendentes.

### Instrução direta ao próximo chat
Não responder apenas com diagnóstico, planejamento ou pedido para o usuário repetir o comando. Começar verificando GitHub e Actions; continuar a execução em lotes. CI ativa = preparar próximo lote e testes, aguardar conclusão, auditar, então enviar o próximo commit. Nunca cancelar uma CI verde-em-potencial por push concorrente. Manter progresso real e deixar novo comando integral no final.


## Checkpoint real — 05/12/2026 — CI #444 e próximo lote Guardian

- CI #444 / run 47534524271 terminou SUCCESS no SHA fa40a46907dcad17cc8b4f3aba686f3607bfbfdb.
- 33 XMLs unitários = 179/179; 1 XML instrumentado = 78/78; total 257/257, zero failures/errors/skipped.
- APK artifact 15939286646; ZIP 17.033.114 bytes; digest dc6ab33549207aba8b0cf3b36dbb9007e02bb06b03e8b66502125bb86274d092. APK interno 17.732.050 bytes; SHA-256 ce63dfb0b0bec7e57402af6ba3b97e9603811b2fe6856d05e78850251db601a8. Manifest presente; ABIs arm64-v8a, armeabi-v7a, x86 e x86_64.
- Reports artifact 15938818052; ZIP 381.672 bytes; SHA-256 b5175319fbe9d8d1d40b0366eee2fa1c8d25aae21c6c15079f82fe1b3c131101.
- Emulador #444: API 35, Google APIs, x86_64, perfil Pixel 6. #444 não valida alterações posteriores ao SHA fa40a469.
- Próximo pacote integrado no SHA 42aaaa6a: correção de cancelamento cooperativo em ProcessExitDiagnostics; ThermalHeadroomPolicy com thresholds OEM API35 e fallback SEVERE 1.0 quando ausente; listener API36 isolado em ThermalHeadroomRegistration; thermalPredictionStatus no snapshot; histerese de 30s; novos testes unitários/instrumentados.
- Nenhuma assertion anterior foi removida. Revisão estática corrigiu imports de assertions e isolou símbolos API36 para preservar minSdk23.
- Teste API36 é condicionado e ainda exige runner API36 para execução efetiva; não declarar essa cobertura com base no runner API35 de #444.
- Progresso global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. Guardian não tem peso pré-registrado e recebe 0,00 p.p. P2-05B (+2,50 p.p. propostos) aguarda aprovação explícita.


## CI #445 — falha de teste e correção #446 — 05/12/2026

- CI #445 / run 47535542970 / SHA 42aaaa6a2426a210a0531881eea0a6e491a4617a terminou FAILURE em testDebugUnitTest. Compilação Kotlin/Compose passou; 188 unitários, 187 passaram, 1 falhou; instrumentação e APK ficaram skipped.
- Única falha: ThermalHeadroomPolicyTest.predictionEntersImmediatelyAndUsesExistingCooldownToRecover, linha 47. O teste iniciou resfriamento aos 50ms, mas esperava saída aos 100ms; só haviam transcorrido 50ms do cooldown configurado de 100ms. A implementação não foi relaxada.
- Correção commit 68e69510cef231c56919236535dcf4da5fdd669e: mantém proteção aos 149ms e exige saída somente aos 150ms; assertion adicional preservada. Também degrada opcionalmente se o listener API36 não estiver disponível, sem derrubar monitor de bateria/status.
- Adicionado workflow separado .github/workflows/android-api36-thermal.yml com grupo de concorrência independente, para executar AndroidPowerMonitorInstrumentedTest em API36 sem cancelar a CI principal. O teste do listener é condicionado a API36; runner API35 não conta como cobertura efetiva.
- Artifact #445 reports 15939461651, ZIP 84.668 bytes, SHA-256 24e75068abe7aef9b4fddaf58d9a3db4c769941d5ec6f9f42a9db66941490c4c. Não houve APK.
- Novo SHA de código: 68e69510cef231c56919236535dcf4da5fdd669e. Consultar Actions para confirmar CI principal e workflow API36; não enviar outro código enquanto estiverem ativos.
- Progresso permanece 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50. #445 não credita funcionalidade. Guardian permanece 0,00 p.p. sem peso pré-registrado.


## CI #446 + API36 #1 — estado simultâneo — 05/12/2026

- Commit validado em execução: 68e69510cef231c56919236535dcf4da5fdd669e.
- CI principal #446 / run 47536014715: IN_PROGRESS; setup concluído, etapa compile Kotlin/unitários em execução na última consulta.
- Workflow independente API36 / run 47536014906: IN_PROGRESS; setup concluído, etapa compile Android/unitários em execução na última consulta.
- Os workflows usam concurrency groups diferentes. Nenhum push de código deve ocorrer enquanto ambos estiverem ativos. Atualizações apenas documentais não alteram os paths de disparo.
- A API36 deve executar AndroidPowerMonitorInstrumentedTest; a CI principal deve completar unitários, instrumentação API35, APK e relatórios.


## Atualização de checkpoint — CI #446 e API36 #1 aprovadas (05/12/2026)

- Código validado: `68e69510cef231c56919236535dcf4da5fdd669e`.
- CI #446 run 47536014715 SUCCESS: 188/188 unitários + 81/81 instrumentados API35 = 269/269; zero falhas/erros/skipped. https://github.com/jabesguitar/Lyravoxen/actions/runs/47536014715
- APK artifact 15939930819: ZIP 17.036.674 bytes, SHA-256 `96b17e0242f4906a596955249e1dd2169cc21dc5e1e557ea5d49261be053546a`; APK interno 17.732.041 bytes, SHA-256 `7b8c54d813c808ca8649f07a12f76b854e0aea89264b45cbbe60997f0e76a928`. ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Reports 15939821199.
- API36 #1 run 47536014906 SUCCESS: 4/4 instrumentados Android 16/API36; reports artifact 15939573418. Comprova execução da suíte API36, não todos os eventos térmicos em hardware OEM físico. https://github.com/jabesguitar/Lyravoxen/actions/runs/47536014906
- Correção de cooldown: guard permanece ativo aos 149ms e libera aos 150ms; assertions preservadas. Falha do listener headroom API36 opcional não derruba monitor base.
- HEAD documental antes deste registro: `64a15e7f92cd110f42026ca83243f0ee9f902267`; código testado é `68e69510...`.
- Próximo lote P2-11 isolado no PR draft #15, branch `draft/android-p2-11-diagnostics-export-2026-12-05`, head `b96fec81ca5e1fc5ccb7334ed1ce0dee72744f82`; run PR #47536818016 estava IN_PROGRESS. Não tocar na branch draft enquanto esse run estiver ativo e não mesclar sem revisão/consentimento.
- Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. para o mínimo +5,00. Guardian sem crédito adicional; P2-11 sem peso/crédito; P2-05B aguarda aprovação explícita.


## Auditoria adicional — PreparedNextSongStore (05/12/2026)

- A revisão do SHA validado `68e69510cef231c56919236535dcf4da5fdd669e` mostrou que o lote antes listado como pendente já está implementado em `PreparedNextSongStore.kt`: leitura JSON estrita, validação de raiz/registros/IDs duplicados/URL/timestamp, aborta all/enqueue/remove/move em corrupção e gravação com commit verificado.
- A suíte `PreparedNextSongStoreInstrumentedTest` executou na CI #446: 4/4 aprovados — persistência/metadados/ordem, corrupção bloqueando todas as mutações com bytes originais preservados, IDs duplicados/raiz malformada e compatibilidade legada sem createdAt.
- Não repetir implementação. Registrar como tecnicamente coberto pelo SHA #446. Nenhum peso individual foi pré-registrado para este pacote; não atribuir crédito retroativo sem revisão formal da métrica.


## Revisão adicional do PR #15 — captura de frames em tempo real

- A revisão estática do PR #15 identificou que a primeira versão passava para HelpScreen um snapshot armazenado em onStop; se o usuário exportar sem uma transição de lifecycle, o valor pode estar ausente ou defasado.
- Correção preparada isoladamente em `draft/android-p2-11-live-frame-snapshot-fix`, commit `b773b8d33c904ba8ed52c2717815eb5212f42c6f`: HelpScreen recebe provider e chama `FrameHealthMonitor.snapshot()` no instante do export. Não atualizar PR #15 enquanto sua CI #47536818016 estiver ativa.
- Após #47536818016 terminar, atualizar o head do PR #15 com esse commit, executar novamente CI completa e auditar SAF. Não integrar à feature antes de validação.


## P2-11 — segunda revisão em fila (05/12/2026)

- A branch de correção `draft/android-p2-11-live-frame-snapshot-fix` avançou até `d1daaf77034322e3a879dd3097768914757436a5`.
- Além do provider de frames no instante do export (`b773b8d33c904ba8ed52c2717815eb5212f42c6f`), extraiu escrita SAF para `AndroidSupportDiagnosticsWriter` em `Dispatchers.IO`, com testes unitários de UTF-8/fechamento, stream nulo, erro do provedor e propagação de cancelamento (`c5513e52ba9cc78ee441b2b06965c35a724de192`).
- PR #15 ainda está executando CI #47536818016 sobre o head anterior; aguardar conclusão antes de atualizar a branch/PR. Nenhuma integração na feature.


## P2-11 — teste ContentResolver real preparado (05/12/2026)

A branch isolada `draft/android-p2-11-live-frame-snapshot-fix` avançou até `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`. Foi adicionado teste instrumentado que grava e relê JSON por URI real de `MediaStore.Downloads`/ContentResolver em API29+, verificando bytes/conteúdo integral. Ainda aguarda execução no CI após atualização do PR #15; não alegar teste aprovado antes do XML.


## Observação operacional — CI PR #15 (05/12/2026)

- Run `47536818016` permanece `in_progress`; job `Build Android APK`, etapa de instrumentação API35 iniciada às `2026-12-05T15:35:46Z`, sem conclusão registrada na última consulta.
- Não cancelar nem atualizar a branch head do PR enquanto a execução estiver ativa. Logs ainda não estavam disponíveis pelo endpoint de download; continuar monitorando e trabalhar somente em branches isoladas.
- Patch mais recente enfileirado: branch `draft/android-p2-11-live-frame-snapshot-fix`, head `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`, incluindo writer SAF isolado e teste MediaStore real. Ainda não foi testado pelo CI.


## Fechamento documental da sessão — 05/12/2026

- HEAD documental atual após publicar o comando integral de retomada: `2fee33b15bfc92c7c32d8a063fa6f18584310488`.
- PR #15 run `47536818016` permanece IN_PROGRESS na instrumentação API35 (última consulta); não cancelar nem atualizar o head do PR.
- Próxima branch preparada para P2-11: `draft/android-p2-11-live-frame-snapshot-fix` HEAD `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`.


## P2-11 — CI #447 / run 47536818016 aprovada e CI #448 em execução (05/12/2026)

- Run #447: `47536818016`, SUCCESS, SHA `b96fec81ca5e1fc5ccb7334ed1ce0dee72744f82`. Etapas concluídas: compile Kotlin/Compose, unitários, instrumentação API35, geração APK e upload de relatórios.
- Relatórios artifact `15939813060` (455.611 bytes, digest SHA-256 `99926219b699a709cb5dc696a5f784e59348bc331addf87e9820220150859bba`). XMLs auditados: 190 unitários, 82 instrumentados API35; todos com failures=0, errors=0, skipped=0 (272/272).
- APK artifact `15939647794` (ZIP 17.045.954 bytes, digest `992a74be040dcb0688dd22477fb13ff3407ea127d0229107f18043ad2078cd77`). APK interno 17.748.436 bytes, SHA-256 `2e0322888662cf6b70ef417d9a361e1848ed1df438637e93a2c6511709243905`. Manifest presente; ABIs arm64-v8a, armeabi-v7a, x86, x86_64.
- Esse run valida o head original do PR; não cobre correções posteriores.
- Head PR atualizado para `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`; CI #448 / run `47537861565` disparada e em execução na instrumentação API35 após compilação.
- Enquanto #448 roda, pacote adicional de hardening preparado em branch isolada `draft/android-p2-11-privacy-hardening`, atual HEAD `10dcd01ff932f175874a3394d68627350495076a`. Ele substitui reasonLabel arbitrário por enum derivado de reasonCode e limita/limpa campos textuais do relatório. Ainda não integrar até #448 terminar.
- P2-11 sem peso pré-registrado e sem crédito funcional; PR draft não deve ser mesclado sem revisão e autorização explícita.


## Próximo fluxo preparado — P0-03 independência da Activity externa (05/12/2026)

- Auditoria isolada em `draft/android-p0-03-appscope-command-owner-audit`, commit `24766dd41b2fcb664a60be2b45cb25ef7f044736`.
- Confirmações: DesktopRepository e StateFlow process-scoped já existem; ExternalDesktopActivity usa MediaController da única LocalAudioService/MediaSession; bus já tem comandos para Pedidos, Offline, Bíblia e remoto.
- Bloqueador identificado: consumidor/handlers ainda vivem no LaunchedEffect da MainActivity e consultam estados Compose locais. STOPPED não equivale a destruída; se MainActivity for destruída, processamento externo não está comprovadamente independente.
- Próximo caminho: AppGraph de processo com applicationContext + DesktopCommandCoordinator independente de Activity; migrar handlers por domínio, manter readiness estrita/ACK/at-least-once e SAF pickers nas Activities. Matriz completa no documento isolado.
- Este é preparação técnica sem implementação, peso ou crédito; manter P2-11 como PR corrente e não misturar escopos.


## P2-11 — CI #448 aprovada; hardening adicional #449 em execução (05/12/2026)

- CI #447 / run 47536818016 / SHA b96fec81ca5e1fc5ccb7334ed1ce0dee72744f82 SUCCESS: 190 unitários +82 instrumentados API35 =272/272; APK interno 17.748.436 bytes, SHA-256 2e0322888662cf6b70ef417d9a361e1848ed1df438637e93a2c6511709243905.
- CI #448 / run 47537861565 / SHA 678d19c24d5fc116b0c1b2ca3442df60426c5c6e SUCCESS: 194 unitários +83 instrumentados API35 =277/277; zero failures/errors/skipped. Incluiu writer SAF em Dispatchers.IO, testes de falhas/cancelamento e gravação/leitura real ContentResolver/MediaStore. APK interno 17.748.435 bytes, SHA-256 `87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6`; ABIs quatro.
- Artifacts #448: reports `15940047651`, ZIP 379.392 bytes, digest `96b83e489ed114ef99760313bdd6b3676a93df9d0f41c6cfc931f2a34727598d`; APK `15939549853`, ZIP 17.047.612 bytes, digest `cd98551c927f78f8c515bf856256570a5ae7e3f756f21f6436b91bca3a8e4dfd`.
- PR #15 atualizado para SHA `f03651e30f27f1408bdae9ce6d61086df3ff497a`; CI #449 / run `47538735229` em execução. Inclui mapeamento reasonCode estável, sanitização de Unicode invisível, bounds de texto e disponibilidade/origem explícita das métricas de frames.
- Próximo fluxo P0-03 app-scoped command owner continua auditado em branch isolada `draft/android-p0-03-appscope-command-owner-audit`, commit `24766dd41b2fcb664a60be2b45cb25ef7f044736`. Não misturar no PR #15.
- P2-11 continua sem peso pré-registrado/crédito; aguardar #449 e revisão/consentimento antes de merge.

- Confirmação do Manifest: `android/app/src/main/AndroidManifest.xml` não declara `android:name` em `<application>` e não foi encontrada classe Application customizada na árvore atual. O próximo AppGraph provavelmente exigirá `LyravoxenApplication : Application` e registro no Manifest; confirmar novamente todos os source sets/flavors antes de implementar. Inicialização deve ser idempotente e sem Activity/UI/SAF/player.

- Auditoria P0-03 refinada: dependências criadas via `remember` em MainActivity incluem CloudRequestStore, PreparedNextSongStore, OfflineRequestStore, CloudRequestsClient, BibleRepository, RemoteControlClient/Executor, readiness/consumer e vaults. Handlers a extrair: open/prepare/add/save Request, play/remove/refresh Offline, load Bible books/chapter/version e sendRemote. Readiness atual depende de leitura estrita de requests/offline e carregamento settings/PIN. Documento isolado atualizado até `471b1881456e28a0f357d7134bea50da0502dd27`.

- Revisão de handlers P0-03: openRequest é efeito ACTION_VIEW e deve virar evento de navegação consumido por Activity; prepare/add queue dependem de address/PIN Compose e devem usar settings/vault sem expor PIN em DesktopUiState; play/remove offline dependem do MediaController da MainActivity e devem usar gateway process-scoped para a mesma LocalAudioService/MediaSession; Bíblia pode migrar como repository de domínio. Detalhes em P0-03 audit branch, commit `482e66a7c1facdddac027068016477b3f7de743b`.

- Atualização incremental #449 / run 47538735229: checkout, JDK17, SDK/emulador, Gradle, compilação Kotlin/Compose e testDebugUnitTest terminaram SUCCESS. Etapa instrumentada API35 está em execução; APK e reports pendentes. Não declarar gate integral até conclusão e XMLs.

- Tecnologias recomendadas para P0-03: Application + grafo manual (sem DI novo), CoroutineScope(SupervisorJob()+Dispatchers.Default) de processo, StateFlow para estado e SharedFlow/canal para efeitos de UI, MediaController com SessionToken(applicationContext) para a sessão única, stores/Keystore existentes; não usar WorkManager para comando interativo, nem prometer exactly-once/process-death sem persistência adicional. Documento P0-03 audit atualizado até `7ec25a7a73dbffecd0b5396d9aa6c0076c60beb8`.


## P2-11 — CI #449 aprovada; #450 valida redaction URL/IP (05/12/2026)

- CI #449 / run `47538735229` / SHA `f03651e30f27f1408bdae9ce6d61086df3ff497a` SUCCESS. XMLs: 195 unitários +83 instrumentados API35 =278/278, zero failures/errors/skipped, 37 XMLs auditados.
- APK interno 17.748.434 bytes, SHA-256 `0ab653b9db89d8f1cb61f209de4f5f0563bea18c9083f4bcb6c12b41286ee7f9`. Manifest presente; ABIs arm64-v8a, armeabi-v7a, x86, x86_64.
- Artifact APK `15940477629`, ZIP 17.047.773 bytes, SHA-256 `eebfe5aef8ffd80b5b711e60af455ca24b3c4ad77e57142dee6184225ad7f0bb`; reports `15941200792`, ZIP 405.670 bytes, SHA-256 `4aa2b132a9b3decf78d8e3ba9780f47521b9a04b899bf47d53cc3d986c828cd4`.
- PR #15 atualizado para SHA `d4d7d02e39db28d552750c76ac626907f5c52594`; CI #450 / run `47539562744` em andamento.
- #450 inclui remoção de padrões URL HTTP(S)/IPv4 e Unicode invisível em campos de diagnóstico, reasonCode enum estável, limites textuais e fonte/availability explícita do frame snapshot. Aguardar CI integral e auditar novo APK.
- P2-11 sem peso/crédito pré-registrado; não mesclar PR draft sem revisão/consentimento.

- Checklist de homologação manual SAF/privacy preparado em `docs/ANDROID_P2_11_MANUAL_QA.md` na branch P2-11 privacy-hardening (commit `bea0b357fa550bb5e3886267ae0ef4508c22416f`). Não foi executado em hardware físico; pendente instalação, salvar/cancelar no picker, testar provider alternativo e inspecionar JSON. CI API35 não substitui esta homologação.

- Auditoria de cobertura P0-03: ExternalDesktopActionBusTest já tem cinco testes (release/reentrega, claim exclusivo, ACK após Job, falha sem ACK e cancelamento com reentrega). Não duplicar; estender com coordinator idempotente, destruição MainActivity com Activity externa ativa e owner Application único. Documento audit branch atualizado até `e078f26cb4b35120c9c3f3eb23dd64b7810a38ff`.

- Revisão de privacidade adicional preparada em branch `draft/android-p2-11-privacy-hardening`: o botão de cópia antigo copiava JSON bruto com build ID, nome/serial USB e nome de display. Foi substituído por **Copiar diagnóstico seguro**, que usa o mesmo `AndroidSupportDiagnostics` allow-list e leitura limitada de ProcessExitDiagnostics que a exportação SAF. Commit `8a3d584691c2b2408cb6243101bb0feeda41574a`. Não atualizar PR #15 enquanto CI #450 estiver ativa; aplicar após conclusão e rodar CI nova.

- Limite de plataforma P0-03 documentado: API26+ pode manter ExternalDesktopActivity independente se FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e display elegível; API23–25 usa Presentation vinculada ao host e não deve ser descrita como sobrevivente à destruição da MainActivity. Em aparelhos sem display secundário, fallback seguro de telefone. Não inferir DP Alt Mode/HDMI/VGA/DisplayLink por USB-C. Auditoria atualizada até `9ada28300c2ae267cf72e135a773bc760656dc2f`.

- Teste instrumentado de UI preparado em branch privacy-hardening: `AndroidSupportDiagnosticsUiInstrumentedTest` abre Ajuda, aciona Copiar diagnóstico seguro, lê clipboard do Android e exige schemaVersion/privacy sem buildId/deviceName/serialNumber/PRIVATE/URL. Commit `8cbec4b3ee3329b75f904a4f7aa9d7f984b5eb5f` (branch head após docs `bb03a5f38895cf2504c98a1702922b1bf401a2d3`). Ainda não executado; aguardar CI #450 e integrar em próxima execução.


## P2-11 — CI #450 aprovada; #451 valida cópia segura (05/12/2026)

- CI #450 / run `47539562744` / SHA `d4d7d02e39db28d552750c76ac626907f5c52594` SUCCESS: 195 unitários +83 instrumentados API35 =278/278; zero failures/errors/skipped; 37 XMLs.
- APK interno 17.748.429 bytes, SHA-256 `99039eaf74e52fbdcafe994af264fbab437047517b5cab042d3822294398cee8`; Manifest presente, ABIs arm64-v8a, armeabi-v7a, x86, x86_64.
- Artifacts: APK `15940797761`, ZIP 17.048.078 bytes, digest `9f1b7075d675065e78c1bb3d4ad7e6119cf16ca0284f0fe0a15e707285c0dd80`; reports `15940747909`, ZIP 407.717 bytes, digest `f46663f1005ca176d55a2999581cb34ea6dc1392cf18f9bd365fcafd237f29ea`.
- PR #15 atualizado para `bb03a5f38895cf2504c98a1702922b1bf401a2d3`; CI #451 / run `47540358905` em execução. Inclui UI test que copia diagnóstico seguro e valida clipboard Android, sem campos brutos.
- #451 ainda não validado; aguardar XMLs, APK e hash.

- Gap de teste P0-03 detalhado: ExternalDesktopControllerInstrumentedTest cobre host background e continuidade/migração/fechamento, mas não finalização/destruição da MainActivity enquanto ExternalDesktopActivity permanece. Próximo teste deve finalizar MainActivity com display ativo, enviar comando pelo bus e confirmar consumo/ACK sem Activity principal; Presentation API23–25 deve fechar com segurança. Audit branch atualizado até `043ad399cc7f7fbb5e2edef2d5bd8a7ada3c9a3e`.

- UI test de cópia segura ganhou guard de prontidão: espera o botão estar habilitado antes do clique para não correr contra o LaunchedEffect de refresh inicial. Commit `02c9d87f2fb876f7282da091a53e8403e116a152` na branch privacy-hardening; ainda não validado por CI.

- Atualização incremental #451 / run 47540358905: checkout, JDK17, Android SDK, Gradle, compilação Kotlin/Compose e unitários passaram; etapa instrumentada API35 está em andamento. APK/relatórios pendentes. Não atualizar head do PR enquanto essa execução estiver ativa.

- Estabilidade do teste de clipboard: MainActivity agora tem tags `workspace-${tab.name.lowercase()}` nos FilterChips do telefone e `support-copy-safe` no botão; UI test usa tags em vez de textos localizados e rola até Ajuda. Commits preparados na branch privacy-hardening até `be2332dd78781deceda618b7b304fee9feeece62`; aguardam integração/CI após #451.

- CI #451 / run `47540358905` FAILED at `:app:compileDebugAndroidTestKotlin`; 195 unit tests passed, instrumented tests did not start, APK skipped. Exact cause: unresolved import `androidx.compose.ui.test.waitUntil`; this is a ComposeTestRule method, not top-level. No assertions removed. Fix prepared in privacy branch commit `9fce4e2ea33eacaf7909a1a0b657560cc70fc2c5`, removing only invalid import; PR head still old until next CI is launched. Next action after audit: update PR #15 to privacy branch latest and run #452.



## Atualização contínua — P2-11, CI e política sem cancelamento (05/12/2026)

P2-11 run #47537861565, SHA `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`: SUCCESS; 194/194 unitários e 83/83 instrumentados API35, zero falhas/erros/skips. AndroidSupportDiagnosticsInstrumentedTest 2/2, incluindo escrita/leitura JSON por URI real MediaStore/ContentResolver. APK artifact #15939549853: 17.748.435 bytes, SHA-256 `87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6`, ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Reports artifact #15940047651, digest `96b83e489ed114ef99760313bdd6b3676a93df9d0f41c6cfc931f2a34727598d`.

Run #47540358905 no SHA `bb03a5f38895cf2504c98a1702922b1bf401a2d3` falhou em compilação AndroidTest por import inexistente `androidx.compose.ui.test.waitUntil`. Corrigido sem remover teste/assertion no commit `051aa896bc7acd16f332e073b5c31c4a8507c3fc`; CI PR #15 #47542067340 estava QUEUED na última consulta.

Política CI: commit `fc229d3f9142bc656ce821b221bc4b06bd371bbc` mudou workflows para concurrency key com github.run_id e cancel-in-progress false. Build #47541989216 e API36 #47541989252 foram iniciados em paralelo e estavam IN_PROGRESS. Continuar trabalhando em lote independente, sem aguardar passivamente.



## Novo checkpoint — ledger integral e fila paralela (05/12/2026)

Ledger mestre criado em `docs/ANDROID_CONTINUITY_REQUIREMENTS_TECHNOLOGY_LEDGER.md`; inclui requisitos desde o início, tecnologias, distinção entre decisões e propostas, critérios e política de execução paralela. Atualizado índice em `docs/ANDROID_USER_REQUIREMENTS_MASTER.md`.

O usuário reiterou: não interromper progresso por CI ou branch ativa; preservar a execução existente e avançar em paralelo em branch independente. Workflows agora usam run_id e cancel-in-progress false (commit fc229d3...).

Runs #47541989216 (APK feature), #47541989252 (API36), #47542067340 (PR15) e #47542367475 (PR16) estavam IN_PROGRESS na última consulta. PR16 é um stacked draft que testa remoção de IPv6/MAC de labels de diagnóstico. Não fazer merge.



## Validações adicionais aprovadas — 05/12/2026

### PR #15 / P2-11
- Run #47542067340 SUCCESS no SHA `051aa896bc7acd16f332e073b5c31c4a8507c3fc`.
- Unitários 195/195; instrumentados API35 84/84; total 279/279, zero failures/errors/skips.
- `AndroidSupportDiagnosticsUiInstrumentedTest` 1/1: abriu Ajuda, copiou relatório seguro e verificou clipboard sem buildId/deviceName/serialNumber/PRIVATE/URL.
- `AndroidSupportDiagnosticsInstrumentedTest` 2/2, incluindo escrita/leitura JSON por URI real MediaStore/ContentResolver.
- APK artifact #15941414712: 17.748.432 bytes, SHA-256 `932702c189b5c310f6f7c15a060249b43433d310299953d7bd2e9ad3381d6e23`; quatro ABIs. Reports #15941514183.

### Workflow de não cancelamento
- Build feature #47541989216 SUCCESS no SHA `fc229d3f9142bc656ce821b221bc4b06bd371bbc`: 188/188 unitários +81/81 instrumentados API35 =269/269; APK 17.732.042 bytes, SHA-256 `f50759d01c94f52a98e0b8de0da76ed794f3f3e6115b5a71edd0ac1221ed90c1`, quatro ABIs.
- API36 #47541989252 SUCCESS: 4/4 instrumentados em Android 16/API36; reports artifact #15942227281.
- Isso confirma que ambos workflows terminaram verdes após a mudança de concurrency.

### Lotes ainda em execução
- PR #16 IPv6/MAC: run #47542367475, SHA `57a8c39caaafeb4a959d1f621656a22efbe10eec`.
- PR #17 P0-03A AppGraph: runs #47542965994 (SHA 5b146...), #47543117160 (SHA 24fab...), #47543145556 (SHA 4b4e...). Os três estavam IN_PROGRESS na última consulta, em paralelo e sem cancelamento.
- PR #17 atual head: `4b4e8c041326c460db2ba7cc69d791e96488e91e`. Não mesclar automaticamente.



## PR #16 — hardening IPv6/MAC aprovado (05/12/2026)

Run #47542367475 SUCCESS no SHA `57a8c39caaafeb4a959d1f621656a22efbe10eec`: 196/196 unitários +84/84 instrumentados API35 =280/280, zero failures/errors/skips. `AndroidSupportDiagnosticsTest.removesIpv6AndMacAddressesFromEveryExportedTextLabel` passou, além dos testes existentes de URL/IPv4/U+202E/allow-list. APK artifact #15942118892: 17.748.435 bytes, SHA-256 `1747e7f33e477df2c19e47456c4fe712067c9071a44752fb268aaf0b6418d0bd`; quatro ABIs. Reports artifact #15941619487. PR #16 continua draft stacked sobre #15; não mesclar automaticamente.



## Acompanhamento da fila paralela — 05/12/2026

- PR #16 run #47542367475 SUCCESS: 196 unitários +84 instrumentados API35 =280/280; IPv6/MAC redaction passou; APK SHA-256 `1747e7f33e477df2c19e47456c4fe712067c9071a44752fb268aaf0b6418d0bd`, 17.748.435 bytes, quatro ABIs.
- PR #15 foi fast-forward para o mesmo head validado do PR #16 (`57a8c39caaafeb4a959d1f621656a22efbe10eec`); novo run #47543679587 IN_PROGRESS. Run #420 anterior continua evidência do head 051aa; não confundir SHA.
- PR #17 P0-03A: run #47543117160 falhou ao compilar AndroidTest porque o primeiro teste usava `androidx.test.rule.ActivityTestRule`, dependência ausente. Nenhuma assertion removida. Correção no head atual `4b4e8c041326c460db2ba7cc69d791e96488e91e`: teste usa `androidx.test.core.app.ActivityScenario`, já disponível no projeto. Run #47543145556 valida esse SHA e segue IN_PROGRESS. Run #47542965994 no SHA inicial 5b146... também segue IN_PROGRESS.
- A política de concurrency exclusiva por run_id permite que as execuções permaneçam paralelas; não cancelar nem descartar os resultados dos SHAs anteriores.



## P0-03A AppGraph — primeira CI integral aprovada (05/12/2026)

PR #17 run #47543145556 SUCCESS no SHA `4b4e8c041326c460db2ba7cc69d791e96488e91e`: 188/188 unitários +83/83 instrumentados API35 =271/271, zero falhas/erros/skips. `LyravoxenAppGraphInstrumentedTest` 2/2 passou: graph/dependências estáveis e MainActivity recriada via ActivityScenario manteve a mesma instância de AppGraph e AndroidLibraryStore. APK artifact #15943145551: 17.748.453 bytes, SHA-256 `8bf60c39c19d03b0c9884ea669a46b2bc425f1ee9039c78df1a16b15d3551ce8`, quatro ABIs. Reports #15942558187.

Run #47542965994 no SHA inicial 5b146... também SUCCESS, 188+82=270/270, APK SHA `e950acd802b06041ccd8f7111d5abc6a7d7ef4bdf3dc07f9f286183c93d020b6`. Run #47543117160 falhou apenas pela dependência ActivityTestRule inexistente; o head mais novo corrigiu usando ActivityScenario e passou.

PR #18 P0-03B / run #47544149826 está IN_PROGRESS no head `3f31d5e3c1d68b59fbedb906bb0eb69b44c11ef4`: coordinator process-scoped e readiness por sessão. PR #15 run #47543679587 também IN_PROGRESS no SHA 57a8c39... .



## Novos diagnósticos de CI e correções enfileiradas (05/12/2026)

- PR #15 run #47543679587 falhou na instrumentação: `AndroidSupportDiagnosticsUiInstrumentedTest` aguardou 10s pelo botão via texto e expirou antes de encontrá-lo; 84 testes iniciaram, 1 falhou, 0 skips. A mesma suíte havia passado no #47542067340. Corrigido sem remover teste: commit `d62d073256e0274107034c2f6fc8b2211da9ae19` adiciona tags semânticas estáveis `workspace-help` e `support-copy-safe`, espera o botão ficar habilitado até 30s e clica por testTag. Run #47544668982 está IN_PROGRESS nesse SHA.
- PR #18 run #47544149826 falhou na compilação dos testes por ausência de `kotlinx-coroutines-test`; o projeto não possui essa dependência. Corrigido sem adicionar dependência paga/extra: commit `45da1b2e7520619893490bb893d26ef2b3410ebc` reescreve testes com coroutines-core (`runBlocking`, `Dispatchers.Unconfined`, `CompletableDeferred`, `Job`, `withTimeout`). Commit `601dead5dc871ce8687654b9c07a7ea7e98b54ce` acrescenta teste de reentrega após cancelamento do Job. Runs #47544444827 e #47544480623 estão IN_PROGRESS em SHAs distintos; preservar ambos.



## Continuidade sem bloqueio — correção de regra e filas paralelas (05/12/2026)

A regra anterior que dizia “não enviar código enquanto qualquer CI Android estiver ativa” foi revogada. O usuário não quer paralisação: preservar runs existentes e trabalhar em outra branch independente, sem push concorrente no mesmo head que está em validação. Aguardar apenas dependências técnicas reais, preparando antecipadamente todo o trabalho independente. Registrar fila com branch/PR/SHA/run e critérios; nunca cancelar runs.

- Feature HEAD: 7ff45bd97921d3e71c4f49a72cb7f6d3ac795c6f.
- PR #15 P2-11 run #47546190506 IN_PROGRESS no SHA aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac. Fix adiciona testTag ao FilterChip compacto após falha do run #47544668982; nenhum teste removido.
- PR #19 P0-03C run #47546388367 IN_PROGRESS no SHA c4974a4aec33a500d31960efc03a06f0d895bdab, lote independente: catches Exception em vez de Throwable e teste de reentrega após falha de operação UI.
- PR #18 P0-03B run #47544997754 SUCCESS: 190 unit +83 instrumentados=273/273; APK SHA eaf5d3949f0a5c7c1b268b69ff1e1ce4836c39864d51204896378e60dc187d90, 4 ABIs.
- PR #15 run #47537861565 SUCCESS no SHA 678d19c: 194+83=277/277; APK SHA 87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6.
- Global e crédito funcional não foram alterados; os pacotes sem peso pré-registrado não geram pontos.



## Estado mais recente conferido — filas paralelas e plano P0-03D (05/12/2026)

- Feature HEAD após atualizações de memória e plano: c9f3f7e0c57f49b263a0a839fe8d9f29035ec4a4.
- PR #15 P2-11 head aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac; run #47546190506 IN_PROGRESS no job de instrumentação API35 na última consulta.
- PR #19 P0-03C head c4974a4aec33a500d31960efc03a06f0d895bdab; run #47546388367 IN_PROGRESS no job de instrumentação API35 na última consulta.
- PR #18 P0-03B run #47544997754 SUCCESS: XMLs 190 unitários +83 instrumentados=273/273; APK 17.748.448 bytes SHA-256 eaf5d3949f0a5c7c1b268b69ff1e1ce4836c39864d51204896378e60dc187d90; quatro ABIs.
- PR #15 run #47537861565 SUCCESS: 194+83=277/277; APK 17.748.435 bytes SHA-256 87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6; quatro ABIs.
- PR #15 run #47544668982 falhou 1/84 instrumentados por tag ausente no FilterChip compacto; correção aff57d3 foi enviada e está em validação.
- Plano P0-03D criado em docs/ANDROID_P0_03D_PROCESS_COMMAND_HANDLER_PLAN.md. É proposta não aprovada, para extração gradual de handlers process-scoped e separação entre comandos de domínio e eventos de UI. Não implementar até confirmação do usuário.
- Regra operacional vigente: nunca parar por CI/branch ativa; preservar runs e trabalhar em branches independentes; evitar apenas push concorrente no mesmo head em validação.



## Por que uma CI era interpretada como motivo de parada — correção definitiva

A causa era o risco de concurrency antiga (grupo compartilhado por branch + cancel-in-progress=true), que podia cancelar o run anterior quando novo commit era enviado. Havia também o risco de o run antigo validar SHA anterior, sem validar o novo head. Isso não impede trabalho em paralelo. Os workflows atuais foram inspecionados: android-build.yml e android-api36-thermal.yml usam github.run_id no grupo e cancel-in-progress=false. Portanto, novo run não cancela o anterior. O run antigo permanece válido para seu SHA; commits novos são validados por runs próprios. Limite de tokens do chat exige apenas comando de retomada e não cancela CI do GitHub.



## P2-11 reteste final do layout compacto — SUCCESS (05/12/2026)

PR #15 run #47546190506 SUCCESS no SHA aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac. XMLs auditados: 196/196 unitários +84/84 instrumentados API35 =280/280, zero failures/errors/skipped. A correção da tag workspace-help no FilterChip compacto validou o teste UI sem remover assertions. SAF ContentResolver/MediaStore test também está incluído no conjunto instrumentado.

APK artifact #15944650047: ZIP 17.049.689 bytes, APK interno 17.748.429 bytes, SHA-256 2b824c39e70f4aa70ea9c908a64fa6443cdedfa6405a3b511f43dd0b827026d0. ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Reports artifact #15944026247. PR #15 continua draft e não deve ser mesclado sem aprovação explícita do escopo. P2-11 não tem peso funcional pré-registrado; crédito continua zero.



## P0-03C — falha identificada, teste atualizado para coordinator process-scoped (05/12/2026)

- PR #19 run #47546388367 falhou somente na instrumentação: 191/191 unitários passaram; 82/83 instrumentados passaram; 1 falhou em DesktopWorkspaceInteractionInstrumentedTest.offlineSaveCommandSurvivesUntilTheProcessConsumerStarts.
- Causa: teste legado chamava ExternalDesktopActionBus.receive() diretamente, mas P0-03B já atribuiu o consumo ao DesktopCommandCoordinator process-scoped. Além disso, o teste usava runTest/timeout virtual, enquanto o coordinator usa Dispatchers.Default real.
- Correção em SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f: teste observa pendingCommands do coordinator real, marca requests readiness, usa timeout real, valida comando e responde para ACK. Não removeu assertions nem cobertura.
- PR #19 atualizado para SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f; nova CI #47547228903 QUEUED na última consulta.
- O código catch Throwable -> Exception permanece; CancellationException propaga e Error fatal não é absorvido.
- PR #19 continua draft. Nenhum crédito funcional atribuído.



## Fila atualizada após correção do P0-03C — 05/12/2026

- PR #15 P2-11 concluído tecnicamente no SHA aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac; run #47546190506 SUCCESS, 196 unit +84 instrumentados=280/280, APK 17.748.429 bytes, SHA 2b824c39e70f4aa70ea9c908a64fa6443cdedfa6405a3b511f43dd0b827026d0, quatro ABIs. PR permanece draft aguardando aprovação do escopo; sem peso/crédito.
- PR #19 P0-03C run anterior #47546388367 falhou em 1 instrumentado (191 unit +82/83 instrumentados). Falha e causa estão registradas; fix no SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f.
- Nova CI PR #19 #47547228903 agora IN_PROGRESS, inicialmente na compilação Kotlin/Compose/unitários; aguardar resultado sem parar as outras frentes.
- O teste atualizado agora observa o DesktopCommandCoordinator process-scoped, em vez de competir diretamente pelo ExternalDesktopActionBus; timeout é real e o ACK continua explicitamente verificado.
- PR #19 segue draft; não mesclar sem CI integral verde, auditoria de XMLs/APK e revisão do escopo.


## Checkpoint atualizado — P0-03C SUCCESS — 05/12/2026

PR #19 / SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f / run #47547228903 SUCCESS. XMLs: 191 unitários +83 instrumentados API35=274/274, zero falhas/erros/skips. APK interno 17.748.451 bytes, SHA-256 adce3873e46cff5de3a488c36e3dd92b79c88d72e8254270bc44b4445e859bfb, quatro ABIs; artifacts #15944717623 e #15944252607. PR #15 e #18 também SUCCESS (280/280 e 273/273). Todas PRs permanecem draft. P0-03D continua não aprovada; P2-05B aguarda aprovação. Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. Não creditar hardening sem peso. Ver docs/ANDROID_CONTINUITY_SESSION_2026-12-05_P0-03C.md.

## Checkpoint operacional corrigido — 05/12/2026

PR #19 P0-03C run #47547228903 SUCCESS no SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f: 191 unit +83 instrumentados=274/274, APK 17.748.451 bytes, SHA-256 adce3873e46cff5de3a488c36e3dd92b79c88d72e8254270bc44b4445e859bfb. PR #15 #47546190506 SUCCESS 280/280; PR #18 #47544997754 SUCCESS 273/273; PR #17 #47543145556 SUCCESS 271/271. PRs continuam draft. P1-03/P1-04/P1-05/P2-06/P2-05A já aceitos historicamente; não recontar. Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. P0-03D Lote A possui desenho de testes mas não está autorizado para código; P2-05B aguarda aprovação.