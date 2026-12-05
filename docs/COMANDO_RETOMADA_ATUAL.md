CONTINUE LYRAVOXEN ANDROID DO CHECKPOINT REAL DO GITHUB. NÃO RECOMECE E NÃO REPITA TRABALHO CONCLUÍDO.

REPO: https://github.com/jabesguitar/Lyravoxen
BRANCH: feature/android-foundation
ESCOPO: somente APK Android. Não alterar main, não fazer merge, não trabalhar Windows/PC.

PRIMEIRO:
1. Ler docs/ANDROID_CHECKPOINT_ATUAL.md e este comando.
2. Ler RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md e docs/ANDROID_USER_REQUIREMENTS_MASTER.md.
3. Consultar HEAD e Actions. O checkpoint foi atualizado no commit documental 7505ad22060e754bf99abe62344be8e4a202e055.
4. Não enviar código enquanto qualquer CI Android estiver ativa.

ESTADO:
- Global oficial 59,75%.
- Crédito desta conversa 0,00 p.p. até pacote funcional integralmente validado; meta mínima +5,00 p.p. reais. Não inventar, arredondar ou contar plano, documentação, commit, CI parcial/cancelada ou APK ausente.
- #437 aprovada: SHA 9a12ade710e89c0f5585eda660916b5553b65ec7; 172 unitários + 68 instrumentados = 240/240; APK 17.715.672 bytes; SHA256 2c0fffb05c59efde0ce539da4d6cbacf70ca7cbd2a60ca56b4e525fede2be76f.
- #438 aprovada: https://github.com/jabesguitar/Lyravoxen/actions/runs/47528324754; SHA a2b87a3e51ca87e9d8866a18194b4743696bd2f9; 174/174 unitários + 68/68 instrumentados = 242/242; zero falhas/erros/skipped. APK 17.715.667 bytes, SHA256 d2014c79cd81e6a2fe46824ea359313607a3a93df0b780a2163f22e6212e6a09. APK artifact 15936511998; reports 15936467254.
- #439 SHA d22dfb6d00a0c84b714a066b022bb7e086a6c014 CANCELADA por concorrência durante compilação. Não conta.
- CI #440, SHA 9af9332a15699777b976c37425112c872bb1eff2: https://github.com/jabesguitar/Lyravoxen/actions/runs/47530210032. Na última consulta IN_PROGRESS, passo 1 Compile Android layout and Kotlin sources ativo; instrumentação e APK pendentes. Verifique imediatamente resultado. Não novo código até encerrar.

P2-06 SNAPSHOT:
- Commit d22dfb6: saveSong() captura snapshot imutável de SavedSong antes de scope.launch, incluindo ID, título, intérprete, URL, letra, timestamp, URIs áudio, autor, cues, lead offset e pasta. Os três callsites não exibem sucesso imediato. Teste unitário do snapshot A preserva os dados mesmo após troca para B.
- Commit corretivo 9af9332: removeu variável duplicada generationAtStart e tratamento explícito de falha no carregamento inicial da biblioteca, sem convertê-la em lista vazia.
- Pendente auditar/liberar isSavingSong = false em finally para todas as exceções; se precisar corrigir, somente após #440 encerrar.
- P2-06 permanece sem crédito até CI integral verde, testes de troca de draft/persistência e APK do mesmo SHA.
- Áudio: localAudioUris é fila global Media3 e também persistido como SavedSong.audioUris. NÃO limpar nem separar sem decisão confirmada do usuário; pode parar player/fila. Proposta de separar associação individual de áudio continua aguardando aprovação.

PRÓXIMO LOTE DUPLO P2-05A (codec JSON v1 já existe, cinco testes unitários; não recriar):
A) AndroidLibraryStore:
- readAllStrict usado em all/save/delete/mergeBackup;
- sem fallback emptyList em caminhos de mutação;
- validar root array, objetos, IDs não vazios/duplicados, timestamps e cues;
- em corrupção, abortar e preservar string JSON byte a byte;
- exportBackup/mergeBackup com Mutex, Dispatchers.IO, commit verificado e resultado added/updated/unchanged;
- empate de timestamp mantém a versão local, adicionar teste explícito.
B) SAF:
- CreateDocument(application/json) e OpenDocument();
- ContentResolver em Dispatchers.IO;
- validar arquivo inteiro antes de qualquer mutação;
- feedback para sucesso, falha e cancelamento;
- informar áudio como referência URI, não como bytes;
- instrumentar corrupção local/backup inválido, sem mutação e preservação byte a byte, timestamp igual/mais novo, export/import/cancelamento e round-trip de metadados/cues/pastas/URIs.
Depois, lote separado: endurecer PreparedNextSongStore.readAll/enqueue/remove/move contra corrupção e mapNotNull silencioso.

REGRAS DE VELOCIDADE:
- Trabalhar em dois lotes relacionados por ciclo, concentrando implementação e validação, reduzindo esperas, pesquisas repetidas e testes redundantes.
- Não retirar testes de integridade nem relaxar assertions.
- Lote é implementado e validado antes de receber crédito.
- Meta mínima +5,00 p.p. reais por conversa; manter crédito atual 0,00 até gates integrais.
- Não iniciar commit de código com CI ativa: cancel-in-progress.
- Atualizar checkpoint, comando, histórico, roadmap, build index, paridade, plano de testes, requisitos e métrica no GitHub após gates reais, sempre confirmando commit.
- Não dizer que salvou no GitHub sem confirmar SHA.

TECNOLOGIAS/REQUISITOS PERMANENTES:
Kotlin, Jetpack Compose/Material3, JDK17, minSdk23, Android SDK/Gradle, APIs gratuitas/local-first, sem root/Shizuku. APK leve e aparelhos antigos; ABIs arm64-v8a, armeabi-v7a, x86, x86_64 quando suportadas. Preservar Media3/MediaSession existente, letra/cues, metadados manuais, pastas, fila, offline, Pedidos/ACK, Device Guardian, Freeze Guardian, desktop Android independente/multi-display e receptor Web local. USB-C/HDMI/VGA/USB/Ethernet dependem de suporte físico. DisplayLink Direct não aprovado sem confirmar licença/custo.

PRÓXIMA AÇÃO IMEDIATA:
1. Consultar #440 e baixar XMLs/APK do mesmo SHA; validar contagens, hash, manifest e ABIs.
2. Auditar finally no snapshot; corrigir somente se necessário e após run encerrar.
3. Executar Lote P2-05A em duas tarefas, com testes focados e CI integral.
4. Preservar a decisão pendente de áudio; não mexer na fila global sem autorização.
5. Buscar +5 p.p. reais, mas se os pesos validados não permitirem, registrar exatamente o saldo faltante, sem fabricar percentual.
6. Atualizar os documentos e terminar com novo comando de retomada completo.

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


## Comando de retomada atualizado — 05/12/2026

CONTINUE LYRAVOXEN ANDROID. Repositório jabesguitar/Lyravoxen; branch feature/android-foundation.

Primeiro confira HEAD real e Actions. CI #444 (run 47534524271) terminou SUCCESS no SHA fa40a46907dcad17cc8b4f3aba686f3607bfbfdb: 179 unitários + 78 instrumentados = 257/257; APK interno 17.732.050 bytes; SHA-256 ce63dfb0b0bec7e57402af6ba3b97e9603811b2fe6856d05e78850251db601a8.

O lote Guardian está integrado no commit 42aaaa6a2426a210a0531881eea0a6e491a4617a. Confira se existe CI associada ao SHA. Se não existir, não inventar execução; use o workflow autorizado para validar o SHA atual sem empilhar commits.

Lote A: ProcessExitDiagnostics deve propagar CancellationException; erros comuns usam fallback vazio; consulta permanece em Dispatchers.IO e limitada.
Lote B: ThermalHeadroomPolicy usa thresholds OEM API35; fallback SEVERE 1.0 se ausente; listener API36 isolado em ThermalHeadroomRegistration; thermalPredictionStatus no snapshot; histerese 30s preservada. Manter minSdk23.

Testar cancelamento, fallback, thresholds exatos/parciais/inválidos, NaN/Inf/negativo, previsão/cooldown e start/stop/restart. Rodar toda a suíte, auditar XMLs, APK do mesmo SHA, manifest, ABIs, tamanho e SHA-256. #444 usou API35; não declarar API36 testado sem runner API36.

Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. para +5,00. P2-05B (+2,50 propostos) aguarda aprovação explícita; não implementar antes da autorização. Não inventar pesos ou progresso.

Executar em grupos de dois lotes. CI ativa significa preparar próximo lote sem push concorrente; depois auditar e avançar. Preservar assertions, não alterar main/Windows, não interromper Media3/MediaSession única, minSdk23, aparelhos modestos, sem APIs pagas/root/Shizuku. Atualizar documentos e deixar novo comando integral ao final.


## Retomada após CI #445 — 05/12/2026

HEAD de código corrigido: 68e69510cef231c56919236535dcf4da5fdd669e.

CI #445 / run 47535542970 falhou apenas em ThermalHeadroomPolicyTest: cooldown começou aos 50ms, mas teste exigia saída aos 100ms. Corrigido sem remover assertion: permanece ativo aos 149ms e libera aos 150ms. A compilação do SHA #445 passou; 187/188 unitários passaram; sem instrumentação/APK.

Também foi incluído fallback seguro se o listener API36 opcional não estiver disponível e um workflow isolado API36 com concurrency group próprio. Verifique a CI principal e o workflow API36 associados ao SHA 68e69510. Não envie código enquanto qualquer um estiver ativo. Depois audite todos os XMLs, APK e SHA do mesmo commit.

Manter global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50. P2-05B (+2,50 propostos) aguarda aprovação explícita; não implementar sem autorização. Não inventar progresso.


## CIs simultâneas para retomar

- SHA de código: 68e69510cef231c56919236535dcf4da5fdd669e.
- CI #446 APK completo: https://github.com/jabesguitar/Lyravoxen/actions/runs/47536014715
- API36 Thermal Guardian: https://github.com/jabesguitar/Lyravoxen/actions/runs/47536014906
- Ambas estavam IN_PROGRESS na etapa de compilação. Não enviar código nem cancelar. Enquanto aguardam, continuar revisão do P2-11 e matriz P2-05B; após concluir, auditar cada run/artifact e avançar.


## Atualização de retomada — 05/12/2026

- #446 run 47536014715 SUCCESS: SHA `68e69510cef231c56919236535dcf4da5fdd669e`, 188 unit + 81 instrumentados API35 = 269/269. APK 17.732.041 bytes, SHA-256 `7b8c54d813c808ca8649f07a12f76b854e0aea89264b45cbbe60997f0e76a928`, quatro ABIs.
- API36 #1 run 47536014906 SUCCESS: 4/4 instrumentados Android 16/API36. Não afirmar cobertura de hardware OEM físico.
- PR draft #15: `https://github.com/jabesguitar/Lyravoxen/pull/15`; branch `draft/android-p2-11-diagnostics-export-2026-12-05`; head `b96fec81ca5e1fc5ccb7334ed1ce0dee72744f82`; CI PR #47536818016 estava IN_PROGRESS. Não atualizar essa branch até o run encerrar. Não mesclar sem revisão/consentimento.
- HEAD documental da feature antes deste registro: `64a15e7f92cd110f42026ca83243f0ee9f902267`.
- Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. P2-05B aguarda aprovação explícita; P2-11 sem peso/crédito.


## Estado atualizado após auditoria de fila — HEAD documental `e4f8561a6124fa2d03f36d20a0a1669e78020b93`

- CI #446 e API36 #1 finalizadas SUCCESS e auditadas.
- PR #15 P2-11 está em validação no run #47536818016. Não enviar novo commit à branch draft até o run terminar; não mesclar automaticamente.
- PreparedNextSongStore já possui validação estrita e 4/4 testes instrumentados aprovados na #446. Não repetir esse lote.
- Próxima ação: aguardar #47536818016; ler XMLs, conferir total, falhas, APK, hash e ABIs. Depois completar a matriz SAF real antes de propor merge.
- Manter métrica: global 62,25%, conversa +2,50 p.p., faltam +2,50 p.p. P2-05B sem autorização; P2-11 sem peso/crédito.


## Patch enfileirado para P2-11

Revisão estática detectou snapshot de frames potencialmente defasado. Correção está pronta em branch separada `draft/android-p2-11-live-frame-snapshot-fix`, commit `b773b8d33c904ba8ed52c2717815eb5212f42c6f`. Ela captura FrameHealthMonitor.snapshot() no momento do export, não de estado salvo no último onStop. A CI #47536818016 do PR #15 estava ativa; aguardar conclusão antes de atualizar head do PR.


## Correções P2-11 adicionais preparadas

Branch `draft/android-p2-11-live-frame-snapshot-fix`, HEAD `d1daaf77034322e3a879dd3097768914757436a5`. Inclui captura de FrameHealthMonitor.snapshot() no instante do export e `AndroidSupportDiagnosticsWriter` com Dispatchers.IO e testes de UTF-8/close, stream nulo, erro do provider e CancellationException. PR #15 CI #47536818016 ainda estava ativa no head antigo; aguardar antes de atualizar PR.


Atualização branch de correção P2-11: HEAD `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`. Além do writer em IO e frame snapshot ao exportar, contém teste instrumentado real de gravação/leitura via ContentResolver + MediaStore.Downloads (API29+). CI PR #47536818016 ainda valida head antigo; aguardar e então atualizar PR #15 e executar CI novamente.


## Run PR #15 — acompanhamento obrigatório

Run `47536818016` continua `in_progress`; instrumentação API35 iniciou `2026-12-05T15:35:46Z`. Não cancelar. Não mover head do PR #15 até concluir. Última branch de correção preparada: `draft/android-p2-11-live-frame-snapshot-fix`, SHA `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`; após conclusão, atualizar PR #15 para esse head e rodar CI novamente.


# COMANDO DE RETOMADA PARA NOVO CHAT — 05/12/2026

CONTINUE LYRAVOXEN ANDROID A PARTIR DO ESTADO REAL DO GITHUB. NÃO RECOMECE, NÃO REPITA TRABALHO VALIDADO E NÃO CANCELE NENHUMA CI.

REPOSITÓRIO: https://github.com/jabesguitar/Lyravoxen  
BRANCH PRINCIPAL: `feature/android-foundation`  
HEAD DOCUMENTAL ATUAL: `6db9f812a32099d5cb5a47eb2143012b22ea024d`  
ÚLTIMO SHA DE CÓDIGO VALIDADO: `68e69510cef231c56919236535dcf4da5fdd669e`

## PRIMEIRO, CONSULTAR
1. Ler este arquivo, `docs/ANDROID_CHECKPOINT_ATUAL.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md`, `docs/ANDROID_BUILD_INDEX.md`, `docs/ANDROID_COMPLETION_ROADMAP.md`, `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md` e `docs/ANDROID_USER_REQUIREMENTS_MASTER.md`.
2. Consultar branch HEAD, PR #15 e Actions atuais. Não confiar apenas nos estados escritos aqui.
3. Confirmar se o run `47536818016` terminou. Na última consulta estava IN_PROGRESS no job de instrumentação API35 iniciado em `2026-12-05T15:35:46Z`. Não cancelar, não fechar e não fazer push no head do PR enquanto estiver ativo.

## RESULTADOS JÁ CONFIRMADOS
- CI #446 / run `47536014715` SUCCESS no SHA `68e69510cef231c56919236535dcf4da5fdd669e`: 188 unitários + 81 instrumentados API35 = 269/269; zero falhas/erros/skipped.
- APK artifact `15939930819`: APK interno 17.732.041 bytes, SHA-256 `7b8c54d813c808ca8649f07a12f76b854e0aea89264b45cbbe60997f0e76a928`; ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Reports API35 artifact `15939821199`.
- API36 #1 / run `47536014906` SUCCESS: 4/4 instrumentados Android 16/API36; reports artifact `15939573418`. Não afirmar cobertura de hardware OEM físico além do que o teste provou.
- `PreparedNextSongStore` já tem leitura estrita e 4/4 testes instrumentados aprovados na #446; não recriar.

## PRÓXIMO LOTE P2-11 EM FILA
- PR draft #15: https://github.com/jabesguitar/Lyravoxen/pull/15
- Branch PR original: `draft/android-p2-11-diagnostics-export-2026-12-05`, head `b96fec81ca5e1fc5ccb7334ed1ce0dee72744f82`.
- Correções posteriores prontas na branch `draft/android-p2-11-live-frame-snapshot-fix`, head `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`: snapshot de frames no instante do export; writer SAF isolado em Dispatchers.IO; testes unitários de UTF-8/fechamento, stream nulo, falha do provider e cancelamento; teste instrumentado com URI real MediaStore/ContentResolver.
- Depois que #47536818016 terminar, auditar seus XMLs e APK. Então avançar a branch do PR #15 para o head `678d19c...` (fast-forward descendente do head original), deixando o PR rodar novamente. Não mesclar até a segunda CI passar e a matriz SAF estar coberta.
- Testes SAF restantes: cancelamento do seletor, destino sem output stream, erro durante escrita, arquivo JSON íntegro, inspeção do conteúdo exportado. Verificar que nenhum dado privado está no JSON.

## REGRAS FIXAS
- Se qualquer CI estiver ativa, preservar sua execução. Trabalhar em outra branch independente, preparar testes e documentação; só atualizar a branch do CI depois de encerrar.
- Não retirar testes/assertions nem enfraquecer critérios. Não declarar sucesso sem XMLs e artefatos auditados.
- Não misturar desktop Windows; escopo desta branch é APK Android, minSdk 23, JDK17, Kotlin, Compose/Material3, sem root/Shizuku/APIs pagas. Preservar Media3/MediaSession e dados existentes.
- Sugestões não são aprovadas sem confirmação. P2-05B (ZIP portátil com bytes reais de áudio, peso proposto +2,50 p.p.) aguarda autorização explícita; não implementar nem contabilizar antes dela.
- P2-11 é proposta em PR draft, sem peso pré-registrado e sem crédito; não mesclar sem revisão/consentimento.

## MÉTRICA REAL
- Global: 62,25%.
- Crédito funcional desta conversa: +2,50 p.p. já aceitos (P2-06 +1,00; P2-05A +1,50).
- Piso solicitado: +5,00 p.p. reais; faltam +2,50 p.p. Não fabricar percentual, não creditar Guardian, docs, commits, CI parcial ou pacote sem peso pré-registrado e gates completos.

## AO FINAL DO PRÓXIMO CICLO
Auditar todas as execuções e artefatos, atualizar `docs/ANDROID_CHECKPOINT_ATUAL.md`, `docs/ANDROID_BUILD_INDEX.md`, `docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md`, `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`, `docs/ANDROID_COMPLETION_ROADMAP.md`, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md`. Confirmar HEAD real e entregar novo comando de retomada completo.


## Atualização de continuidade — PR #15 (05/12/2026)

- Run #447 / 47536818016 SUCCESS no SHA b96fec81...: 190 unit + 82 instrumentados API35 = 272/272, zero failures/errors/skipped. APK artifact 15939647794, interno 17.748.436 bytes, SHA-256 2e0322888662cf6b70ef417d9a361e1848ed1df438637e93a2c6511709243905; reports artifact 15939813060.
- PR #15 avançou para SHA 678d19c24d5fc116b0c1b2ca3442df60426c5c6e. Run #448 / 47537861565 em andamento na instrumentação API35; aguardar.
- Branch de hardening seguinte: `draft/android-p2-11-privacy-hardening`, head `10dcd01ff932f175874a3394d68627350495076a`; substitui reasonLabel por mapeamento reasonCode e sanitiza/bounds labels. Aplicar após #448 terminar e revalidar.


## Próximo fluxo P0-03 já auditado

Branch isolada `draft/android-p0-03-appscope-command-owner-audit`, commit `24766dd41b2fcb664a60be2b45cb25ef7f044736`. Ver `docs/ANDROID_P0_03_APPSCOPE_COMMAND_OWNER_AUDIT.md`. Bloqueador: comandos externos ainda dependem do LaunchedEffect/handlers da MainActivity e estado Compose local. Próximo fluxo após P2-11: criar AppGraph e DesktopCommandCoordinator process-scoped sem Activity, migrar comandos por domínio, preservar única MediaSession, ACK at-least-once e readiness estrita. Não integrar enquanto P2-11 CI estiver ativa; sem peso/crédito pré-registrado.


## Estado mais recente — CI #448 e #449

- #448 / 47537861565 SUCCESS, SHA 678d19c24d5fc116b0c1b2ca3442df60426c5c6e: 194 unit +83 instrumentados API35 =277/277. APK 17.748.435 bytes, SHA-256 87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6. Artifacts APK 15939549853 e reports 15940047651.
- PR #15 head atual f03651e30f27f1408bdae9ce6d61086df3ff497a; CI #449 / run 47538735229 em andamento. Aguardar e auditar XML/APK/hash.
- Branch seguinte P0-03 app-scoped command owner: `draft/android-p0-03-appscope-command-owner-audit`, commit `24766dd41b2fcb664a60be2b45cb25ef7f044736`. Ver documento de auditoria; não misturar com P2-11.
- P2-11 sem peso/crédito pré-registrado; global 62,25%; conversa +2,50 p.p.; faltam +2,50 p.p.

- Confirmação do Manifest: `android/app/src/main/AndroidManifest.xml` não declara `android:name` em `<application>` e não foi encontrada classe Application customizada na árvore atual. O próximo AppGraph provavelmente exigirá `LyravoxenApplication : Application` e registro no Manifest; confirmar novamente todos os source sets/flavors antes de implementar. Inicialização deve ser idempotente e sem Activity/UI/SAF/player.

- Auditoria P0-03 refinada: dependências criadas via `remember` em MainActivity incluem CloudRequestStore, PreparedNextSongStore, OfflineRequestStore, CloudRequestsClient, BibleRepository, RemoteControlClient/Executor, readiness/consumer e vaults. Handlers a extrair: open/prepare/add/save Request, play/remove/refresh Offline, load Bible books/chapter/version e sendRemote. Readiness atual depende de leitura estrita de requests/offline e carregamento settings/PIN. Documento isolado atualizado até `471b1881456e28a0f357d7134bea50da0502dd27`.

- Revisão de handlers P0-03: openRequest é efeito ACTION_VIEW e deve virar evento de navegação consumido por Activity; prepare/add queue dependem de address/PIN Compose e devem usar settings/vault sem expor PIN em DesktopUiState; play/remove offline dependem do MediaController da MainActivity e devem usar gateway process-scoped para a mesma LocalAudioService/MediaSession; Bíblia pode migrar como repository de domínio. Detalhes em P0-03 audit branch, commit `482e66a7c1facdddac027068016477b3f7de743b`.

- Atualização incremental #449 / run 47538735229: checkout, JDK17, SDK/emulador, Gradle, compilação Kotlin/Compose e testDebugUnitTest terminaram SUCCESS. Etapa instrumentada API35 está em execução; APK e reports pendentes. Não declarar gate integral até conclusão e XMLs.


## Atualização mais recente — #449/#450

- #449 / 47538735229 SUCCESS no SHA f03651e30f27f1408bdae9ce6d61086df3ff497a: 195 unit +83 instrumentados API35 =278/278; APK 17.748.434 bytes, SHA-256 0ab653b9db89d8f1cb61f209de4f5f0563bea18c9083f4bcb6c12b41286ee7f9; artifacts APK 15940477629, reports 15941200792.
- PR #15 head atual d4d7d02e39db28d552750c76ac626907f5c52594; CI #450 / run 47539562744 IN_PROGRESS. Aguardar e auditar XMLs, APK, hash e ABIs.
- #450 adiciona redaction de URL/IPv4 nos campos textuais do diagnóstico, mantendo Unicode/enum/source hardening.
- Próxima frente P0-03: branch draft/android-p0-03-appscope-command-owner-audit, commit 7ec25a7a73dbffecd0b5396d9aa6c0076c60beb8; documentação detalha AppGraph/Coordinator e handlers. Não misturar com P2-11.

- Revisão de privacidade adicional preparada em branch `draft/android-p2-11-privacy-hardening`: o botão de cópia antigo copiava JSON bruto com build ID, nome/serial USB e nome de display. Foi substituído por **Copiar diagnóstico seguro**, que usa o mesmo `AndroidSupportDiagnostics` allow-list e leitura limitada de ProcessExitDiagnostics que a exportação SAF. Commit `8a3d584691c2b2408cb6243101bb0feeda41574a`. Não atualizar PR #15 enquanto CI #450 estiver ativa; aplicar após conclusão e rodar CI nova.

- Teste instrumentado de UI preparado em branch privacy-hardening: `AndroidSupportDiagnosticsUiInstrumentedTest` abre Ajuda, aciona Copiar diagnóstico seguro, lê clipboard do Android e exige schemaVersion/privacy sem buildId/deviceName/serialNumber/PRIVATE/URL. Commit `8cbec4b3ee3329b75f904a4f7aa9d7f984b5eb5f` (branch head após docs `bb03a5f38895cf2504c98a1702922b1bf401a2d3`). Ainda não executado; aguardar CI #450 e integrar em próxima execução.


## Atualização de retomada — #450/#451

- #450 / 47539562744 SUCCESS no SHA d4d7d02e39db28d552750c76ac626907f5c52594: 195 unit +83 instrumentados API35 =278/278. APK 17.748.429 bytes; SHA-256 99039eaf74e52fbdcafe994af264fbab437047517b5cab042d3822294398cee8; artifacts APK 15940797761, reports 15940747909.
- PR #15 head bb03a5f38895cf2504c98a1702922b1bf401a2d3; CI #451 /47540358905 em execução com teste instrumentado de clipboard UI. Não atualizar branch até concluir.
- Próxima frente P0-03: `draft/android-p0-03-appscope-command-owner-audit`; último commit auditado `9ada28300c2ae267cf72e135a773bc760656dc2f`. Ver documento para AppGraph/Coordinator e limitações API23–25.

- Atualização incremental #451 / run 47540358905: checkout, JDK17, Android SDK, Gradle, compilação Kotlin/Compose e unitários passaram; etapa instrumentada API35 está em andamento. APK/relatórios pendentes. Não atualizar head do PR enquanto essa execução estiver ativa.

- CI #451 / run `47540358905` FAILED at `:app:compileDebugAndroidTestKotlin`; 195 unit tests passed, instrumented tests did not start, APK skipped. Exact cause: unresolved import `androidx.compose.ui.test.waitUntil`; this is a ComposeTestRule method, not top-level. No assertions removed. Fix prepared in privacy branch commit `9fce4e2ea33eacaf7909a1a0b657560cc70fc2c5`, removing only invalid import; PR head still old until next CI is launched. Next action after audit: update PR #15 to privacy branch latest and run #452.



## COMANDO OPERACIONAL ADICIONAL — FILA PARALELA, SEM PARAR POR CI

NÃO PARE O TRABALHO SÓ PORQUE UMA CI, BUILD OU BRANCH ESTÁ EM EXECUÇÃO. CI NÃO É UM BLOQUEIO PARA A CONVERSA. Preserve o run ativo e continue em paralelo: crie/retome uma branch independente, avance um lote sem dependência do primeiro, prepare código/testes/documentação e deixe a próxima tarefa pronta. Não cancele, não substitua e não apague execução anterior. Os workflows Android usam concurrency group exclusivo por `github.run_id` com `cancel-in-progress: false`, impedindo que novo push cancele um run ativo. Cada run valida o SHA que o iniciou; não atribua resultado de um SHA a outro. Se houver conflito real ou dependência entre lotes, isole o trabalho e continue em outro componente. Só aguarde quando a ação seguinte depender tecnicamente do resultado; enquanto isso, produza trabalho independente. Ao final, registre SHAs, runs, resultados, artefatos, decisões, pendências e comando para o próximo chat.

Estado atual: PR #15 run #47542067340 QUEUED após correção do import Compose waitUntil; feature SHA `fc229d3f9142bc656ce821b221bc4b06bd371bbc`, com build #47541989216 e API36 #47541989252 em andamento na última consulta. P2-11 run #47537861565 aprovado: 194/194 unitários +83/83 instrumentados, APK SHA `87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6`.



## RETOMADA ATUAL — EXECUÇÃO PARALELA SEM BLOQUEIO (05/12/2026)

Comece lendo `docs/ANDROID_CONTINUITY_REQUIREMENTS_TECHNOLOGY_LEDGER.md`, `docs/ANDROID_USER_REQUIREMENTS_MASTER.md`, este comando, `docs/ANDROID_CHECKPOINT_ATUAL.md`, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md`. Não descarte ideias antigas; diferencie decisão do usuário de proposta do assistente.

Não pare porque existe CI/branch ativa. Preserve os runs atuais e continue outro lote em branch independente. Não aguarde passivamente. Workflows foram alterados no commit `fc229d3f9142bc656ce821b221bc4b06bd371bbc`: concurrency group usa `github.run_id` e `cancel-in-progress: false`, impedindo cancelamento de run ativo por push posterior.

Runs em andamento na última consulta:
- APK feature: #47541989216, SHA fc229d3f9142bc656ce821b221bc4b06bd371bbc.
- API36 feature: #47541989252, mesmo SHA.
- PR #15 P2-11: #47542067340, SHA 051aa896bc7acd16f332e073b5c31c4a8507c3fc.
- PR #16 IPv6/MAC: #47542367475, SHA 57a8c39caaafeb4a959d1f621656a22efbe10eec.

PR #15: https://github.com/jabesguitar/Lyravoxen/pull/15
PR #16 stacked draft: https://github.com/jabesguitar/Lyravoxen/pull/16
PR #16 adiciona redaction de IPv6/MAC e teste de regressão; não mesclar automaticamente. Auditar todos os runs por SHA, XML, logs, artefatos, APK/hash/ABIs. Continuar preparando trabalho independente enquanto eles executam.

HEAD documental feature branch: `b5dfdea707066529c120b1f780b765f96a0f1cf4`. Último código/workflow feature testado pelos runs #419: `fc229d3f9142bc656ce821b221bc4b06bd371bbc`.



## ESTADO REAL MAIS RECENTE — 05/12/2026

PR #15 / run #47542067340 está APROVADO: SHA 051aa896bc7acd16f332e073b5c31c4a8507c3fc, 195 unitários +84 instrumentados API35 =279/279; UI clipboard test 1/1 e SAF real 2/2; APK 17.748.432 bytes, SHA-256 932702c189b5c310f6f7c15a060249b43433d310299953d7bd2e9ad3381d6e23, quatro ABIs.

Feature workflows da política de não cancelamento também passaram: #47541989216 (269/269 e APK SHA f50759d01c94f52a98e0b8de0da76ed794f3f3e6115b5a71edd0ac1221ed90c1) e API36 #47541989252 (4/4 instrumentados).

Continuar sem parar:
- PR #16 run #47542367475, SHA 57a8c39caaafeb4a959d1f621656a22efbe10eec, redaction IPv6/MAC.
- PR #17 P0-03A AppGraph, branch draft/android-p0-03-appgraph-process-scope, head 4b4e8c041326c460db2ba7cc69d791e96488e91e; runs #47542965994 (5b146...), #47543117160 (24fab...), #47543145556 (4b4e...) estavam IN_PROGRESS. Preservar todos; auditar o SHA mais recente e manter os anteriores como evidência.
- Feature branch docs HEAD anterior: 023a3bd53a59cc0a5d22dd7666003a96fbafd98b. Consultar HEAD real antes de continuar.



# COMANDO PARA NOVO CHAT — ESTADO ATUAL (05/12/2026)

CONTINUE LYRAVOXEN ANDROID SEM RECOMEÇAR. PRESERVE TODA A MEMÓRIA DESDE O INÍCIO.

## Ler antes de alterar
1. `docs/ANDROID_CONTINUITY_REQUIREMENTS_TECHNOLOGY_LEDGER.md` — ledger consolidado de requisitos, ideias e tecnologias desde o início.
2. `docs/ANDROID_USER_REQUIREMENTS_MASTER.md`
3. `MEMORIA_CONTINUA.md` — cronologia integral.
4. `RETOMADA_ATUAL.md`
5. `docs/ANDROID_CHECKPOINT_ATUAL.md`
6. `docs/ANDROID_BUILD_INDEX.md`
7. `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`
8. `docs/ANDROID_COMPLETION_ROADMAP.md`
9. `docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md`

## Regra permanente de execução paralela
CI/branch ativa NÃO é motivo para parar a conversa. Nunca esperar passivamente: preservar o run em andamento e trabalhar em lote independente em branch separada, preparar implementação/testes/docs e deixar a próxima tarefa pronta. Não cancelar, substituir ou apagar runs anteriores. Workflows Android usam concurrency key com github.run_id e cancel-in-progress false. Cada execução valida SHA imutável; auditar cada SHA separadamente. Só há espera quando a próxima operação depende tecnicamente do resultado; durante esse tempo, avançar trabalho independente. Nunca misturar resultado de um SHA em outro.

## Estado atual e próximos passos
- Feature branch: `feature/android-foundation`; HEAD documental `6b32ab44e6c646f0953f9511f1cfeb594a77d228`.
- CI feature #47541989216 SUCCESS: 188/188 unitários +81/81 instrumentados API35 =269/269; APK 17.732.042 bytes, SHA `f50759d01c94f52a98e0b8de0da76ed794f3f3e6115b5a71edd0ac1221ed90c1`, quatro ABIs.
- API36 #47541989252 SUCCESS: 4/4 instrumentados Android 16/API36.
- PR #15 P2-11: https://github.com/jabesguitar/Lyravoxen/pull/15 — run #47542067340 SUCCESS: 195/195 +84/84 =279/279; UI clipboard 1/1, SAF real 2/2; APK 17.748.432 bytes, SHA `932702c189b5c310f6f7c15a060249b43433d310299953d7bd2e9ad3381d6e23`.
- PR #16 stacked draft IPv6/MAC: https://github.com/jabesguitar/Lyravoxen/pull/16; branch `draft/android-p2-11-network-identifier-redaction`; SHA `57a8c39caaafeb4a959d1f621656a22efbe10eec`; run #47542367475.
- PR #17 P0-03A AppGraph: https://github.com/jabesguitar/Lyravoxen/pull/17; branch `draft/android-p0-03-appgraph-process-scope`; latest SHA `4b4e8c041326c460db2ba7cc69d791e96488e91e`. Includes LyravoxenApplication/AppGraph, shared stores/vaults/repositories/executor/readiness and tests for Application identity + MainActivity recreation. Runs #47542965994, #47543117160, #47543145556 are distinct concurrent runs. Preserve and audit all; newest SHA is 4b4e...
- P0-03 ainda não completo: command loop/handlers continuam em MainActivity. Próximo lote: separar domínio e UI effects, depois migrar consumer para process CoroutineScope, sem Activity/lambdas/PIN/Intent no graph. Preservar Media3/MediaSession única. API23–25 Presentation não sobrevive host destruction; API26+ Activity externa depende de feature/display elegível.

## Métrica
Global 62,25%; crédito funcional desta conversa +2,50 p.p.; faltam +2,50 p.p. para o piso de +5,00 p.p. P2-11/P0-03 e CI/infra sem peso/crédito. P2-05B ZIP com áudio real (+2,50 p.p. propostos) aguarda autorização explícita; não implementar sem aprovação. Não fabricar percentual.

## Regras de escopo
APK Android, minSdk 23, JDK17, Kotlin/Compose/Material3, sem APIs pagas/root/Shizuku. Não tocar Windows/Desktop ou main, não fazer merge sem aprovação. Preservar LocalAudioService/MediaSession/ExoPlayer, áudio/fila/letras/cues/Bíblia/Projeção/Pedidos/ACKs/Biblioteca Offline/metadados manuais. Não remover tests/assertions.



## PR #16 atualizado — CI concluída

PR #16 / run #47542367475 SUCCESS no SHA `57a8c39caaafeb4a959d1f621656a22efbe10eec`: 196/196 unitários +84/84 instrumentados =280/280; teste IPv6/MAC aprovado. APK 17.748.435 bytes, SHA-256 `1747e7f33e477df2c19e47456c4fe712067c9071a44752fb268aaf0b6418d0bd`, quatro ABIs. Artifact APK 15942118892; reports 15941619487. PR #16 continua draft stacked, não mesclar automaticamente.



## Última atualização da fila — PR #15/#17

PR #15 foi fast-forward para SHA `57a8c39caaafeb4a959d1f621656a22efbe10eec`, já validado pelo PR #16 run #47542367475 (280/280; APK SHA 1747e7f33e477df2c19e47456c4fe712067c9071a44752fb268aaf0b6418d0bd). Novo run PR #15 #47543679587 está IN_PROGRESS.

PR #17 run #47543117160 falhou por dependência ausente `androidx.test.rule.ActivityTestRule`; correção usa `androidx.test.core.app.ActivityScenario` no head `4b4e8c041326c460db2ba7cc69d791e96488e91e`, validado pelo run #47543145556 (IN_PROGRESS). Run #47542965994 no SHA inicial 5b146... também permanece ativo. Não cancelar nenhum; auditar todos por SHA.



## P0-03A validado / P0-03B em execução

PR #17 run #47543145556 SUCCESS no SHA `4b4e8c041326c460db2ba7cc69d791e96488e91e`: 188 unitários +83 instrumentados =271/271; AppGraph instrumented 2/2, incluindo ActivityScenario.recreate. APK 17.748.453 bytes, SHA-256 `8bf60c39c19d03b0c9884ea669a46b2bc425f1ee9039c78df1a16b15d3551ce8`, quatro ABIs.

PR #18 P0-03B / run #47544149826 está IN_PROGRESS no SHA `3f31d5e3c1d68b59fbedb906bb0eb69b44c11ef4`; validar consumer process-scoped, ACK por Job e readiness por sessão. PR #15 P2-11 / run #47543679587 está IN_PROGRESS no SHA 57a8c39... . Não parar; continuar preparando trabalho independente.



## Correções mais recentes em validação

PR #15 UI test falhou no run #47543679587 por timeout de 10s procurando botão via texto. Fix commit `d62d073256e0274107034c2f6fc8b2211da9ae19`: testTags semânticos workspace-help/support-copy-safe e espera de botão habilitado até 30s. Run #47544668982 IN_PROGRESS.

PR #18 run #47544149826 falhou porque coroutines-test não existe no projeto. Fix commit `45da1b2e7520619893490bb893d26ef2b3410ebc` usa apenas coroutines-core; commit `601dead5dc871ce8687654b9c07a7ea7e98b54ce` adiciona teste de reentrega após cancelamento. Runs #47544444827 e #47544480623 IN_PROGRESS. Auditar cada SHA; preservar todos os runs.



# ADENDO OBRIGATÓRIO — EXECUÇÃO PARALELA SEM PARALISAÇÃO (05/12/2026)

A instrução antiga “não enviar código enquanto qualquer CI Android estiver ativa” está REVOGADA. Não interprete CI/branch ativa como motivo para parar. Preserve cada run e SHA; não cancele, sobrescreva ou substitua execuções. Enquanto um run estiver ativo na branch A, continue em branch B independente, com auditoria, implementação, testes e documentação. Não faça push concorrente na mesma branch/head que está sendo testada. Se houver dependência real, prepare tudo o que não depende dela e deixe a etapa dependente em fila; assim que o run terminar, retome-a. Use concurrency isolada por run_id e cancel-in-progress=false. Ao final de cada conversa, atualize os registros GitHub e gere comando de retomada integral.

## Estado verificado no último ciclo
- Feature HEAD: 7ff45bd97921d3e71c4f49a72cb7f6d3ac795c6f.
- PR #15 P2-11 head aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac, run #47546190506 IN_PROGRESS.
- PR #19 P0-03C head c4974a4aec33a500d31960efc03a06f0d895bdab, run #47546388367 IN_PROGRESS.
- PR #15 run anterior #47537861565 SUCCESS no SHA 678d19c: 194 unit +83 instrumentados=277/277; APK 17.748.435 bytes SHA 87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6, 4 ABIs.
- PR #15 run #47544668982 falhou 1/84 instrumentados por testTag ausente no FilterChip compacto; corrigido no SHA aff57d3 sem remover teste.
- PR #18 P0-03B run #47544997754 SUCCESS no SHA 02489f7: 190 unit +83 instrumentados=273/273; APK 17.748.448 bytes SHA eaf5d3949f0a5c7c1b268b69ff1e1ce4836c39864d51204896378e60dc187d90, 4 ABIs.
- PR #19 P0-03C adiciona retry em falha da operação UI e limita catch a Exception para não engolir Error fatal.

## Próximas ações em fila
1. Acompanhar #47546190506 e #47546388367 sem interromper nenhum. Auditar XML, logs, APK e SHA de cada um.
2. Em paralelo, preparar a próxima etapa independente do P0-03: revisão de ciclo de vida/ACK e migração gradual dos handlers de domínio para camada process-scoped, preservando UI e dados.
3. Para P2-11, se #47546190506 falhar, corrigir a árvore semântica/visibilidade do FilterChip sem remover assertions; se passar, verificar SAF, relatório e APK.
4. Continuar atualizando o ledger mestre, cronologia, checkpoint, métrica, roadmap e plano de testes. Não creditar CI/documentação/PR sem peso funcional aprovado e gates completos.



## Estado mais recente conferido — filas paralelas e plano P0-03D (05/12/2026)

- Feature HEAD após atualizações de memória e plano: c9f3f7e0c57f49b263a0a839fe8d9f29035ec4a4.
- PR #15 P2-11 head aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac; run #47546190506 IN_PROGRESS no job de instrumentação API35 na última consulta.
- PR #19 P0-03C head c4974a4aec33a500d31960efc03a06f0d895bdab; run #47546388367 IN_PROGRESS no job de instrumentação API35 na última consulta.
- PR #18 P0-03B run #47544997754 SUCCESS: XMLs 190 unitários +83 instrumentados=273/273; APK 17.748.448 bytes SHA-256 eaf5d3949f0a5c7c1b268b69ff1e1ce4836c39864d51204896378e60dc187d90; quatro ABIs.
- PR #15 run #47537861565 SUCCESS: 194+83=277/277; APK 17.748.435 bytes SHA-256 87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6; quatro ABIs.
- PR #15 run #47544668982 falhou 1/84 instrumentados por tag ausente no FilterChip compacto; correção aff57d3 foi enviada e está em validação.
- Plano P0-03D criado em docs/ANDROID_P0_03D_PROCESS_COMMAND_HANDLER_PLAN.md. É proposta não aprovada, para extração gradual de handlers process-scoped e separação entre comandos de domínio e eventos de UI. Não implementar até confirmação do usuário.
- Regra operacional vigente: nunca parar por CI/branch ativa; preservar runs e trabalhar em branches independentes; evitar apenas push concorrente no mesmo head em validação.



## Diagnóstico da causa da paralisação percebida — como CI realmente é interrompida

A pausa anterior vinha de uma regra operacional excessivamente conservadora, não de uma incapacidade técnica de continuar trabalhando. Havia dois riscos diferentes que foram confundidos:

1. **Cancelamento automático do GitHub Actions:** workflows antigos usavam concurrency group compartilhado por branch/ref com cancel-in-progress=true. Um novo push/execução no mesmo grupo podia cancelar a execução anterior. Por isso se criou a regra antiga de não enviar código enquanto CI estivesse ativa.
2. **Resultado associado ao SHA antigo:** mesmo quando não há cancelamento, se o head da branch/PR muda, o run que já está rodando continua testando o SHA que fez checkout. O resultado continua válido para aquele SHA, mas não certifica o commit mais novo. Isso exige mapear run → SHA, não parar todo o projeto.
3. **Limitação de contexto da conversa:** o limite de contexto/tokens pode exigir encerrar uma conversa e abrir outra com comando de retomada. Isso não cancela CI no GitHub; a execução continua no servidor e pode ser consultada na próxima conversa.
4. **Ação manual ou falha externa:** um run só é interrompido por cancelamento manual, cancelamento automático de concurrency, timeout/limite do workflow, falha do runner ou configuração do repositório. Encerrar uma resposta do ChatGPT não é, por si só, uma ação de cancelamento no GitHub.

### Proteção atualmente verificada no repositório

Os workflows .github/workflows/android-build.yml e android-api36-thermal.yml foram consultados na branch feature/android-foundation. Ambos usam grupo com github.run_id e cancel-in-progress=false. Isso isola execuções e preserva runs anteriores. A partir desta configuração, não há razão para suspender trabalho em branches independentes.

### Regra prática definitiva

- Não parar: continuar em branch independente enquanto qualquer CI está ativa.
- Não cancelar: nunca usar ação de cancelamento sobre run existente.
- Não invalidar: não sobrescrever o SHA que está sendo testado; se precisar mudar a mesma linha de trabalho, criar commit/branch seguinte e manter o run antigo associado ao SHA original.
- Não confundir: CI ativa não é bloqueio global. No máximo, existe dependência de resultado para uma integração específica.
- Ao concluir cada conversa, deixar IDs de runs e SHAs para retomada; o GitHub mantém as execuções independentemente do chat.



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


## Fila central de execução
Antes de escolher o próximo lote, consultar docs/ANDROID_EXECUTION_QUEUE.md. Esse arquivo é a visão compacta de PRs, branches, SHAs, runs, status, dependências, aprovações pendentes e próxima ação. A fila nunca significa aguardar passivamente: preservar runs e avançar em branches independentes.


## ADENDO VIGENTE — 05/12/2026 — P0-03C já terminou

A atualização anterior de status de PR #19 está superada: run #47547228903 terminou SUCCESS no SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f. 191 unit +83 instrumentados API35=274/274; zero failures/errors/skipped. APK 17.748.451 bytes; SHA-256 adce3873e46cff5de3a488c36e3dd92b79c88d72e8254270bc44b4445e859bfb; quatro ABIs. Artifacts #15944717623/#15944252607. PR #15 run #47546190506 SUCCESS 280/280; PR #18 #47544997754 SUCCESS 273/273. Não mesclar PRs. Métrica global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. para +5,00. P0-03D é proposta não aprovada; P2-05B aguarda aprovação. Leia docs/ANDROID_CONTINUITY_SESSION_2026-12-05_P0-03C.md para o comando integral e docs/ANDROID_P0_03D_HANDLER_INVENTORY_AUDIT.md para a preparação source-backed.

## ADENDO DE RETOMADA — backlog auditado — 05/12/2026

P0-03C run #47547228903 SUCCESS 274/274, APK SHA-256 adce3873e46cff5de3a488c36e3dd92b79c88d72e8254270bc44b4445e859bfb. P1-03/P1-04 já foram aceitos na CI #421 (+2,25 p.p. cada), assim como P1-05/P2-06/P2-05A; não reimplementar nem recontar. Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. para +5,00. Próximo candidato P0-03D Lote A RefreshOfflineLibrary, com desenho em docs/ANDROID_P0_03D_LOT_A_OFFLINE_REFRESH_TEST_DESIGN.md; segue NÃO APROVADO para implementação. P2-05B segue aguardando autorização. Consulte docs/ANDROID_CONTINUITY_SESSION_2026-12-05_P0-03C.md para o comando integral atualizado.