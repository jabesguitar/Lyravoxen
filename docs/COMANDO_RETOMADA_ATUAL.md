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
