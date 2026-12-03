# RETOMADA ATUAL — Lyravoxen Android / Desktop DeX

Atualizado em 03/12/2026, após os commits de correção que compõem a execução Android APK build #230.

## Repositório e ponto exato

- Repositório: https://github.com/jabesguitar/Lyravoxen
- Branch exclusiva: `feature/android-foundation`
- HEAD confirmado: `767248f78e4e01c9864f44725a50a323a1d6fe27`
- Árvore Git: `14c5f9d310f7293bba182ecee2048eeca12361e6`
- Última execução: [Android APK build #230](https://github.com/jabesguitar/Lyravoxen/actions/runs/47171055581)
- Commit testado em #230: `767248f78e4e01c9864f44725a50a323a1d6fe27`
- Estado da última consulta: compilação principal e testes unitários passaram; etapa instrumentada em andamento; APK ainda não gerado.

## Regras invioláveis

1. Não alterar `main`.
2. Não fazer merge.
3. Não alterar Windows/PC, projetos desktop ou workflows Windows.
4. Trabalhar somente em `feature/android-foundation`.
5. Manter `minSdk 23`.
6. Não exigir root nem Shizuku.
7. Desktop Android deve funcionar sem computador Windows; PC é opcional.
8. Separar testes unitários, instrumentação em emulador e homologação física.
9. Antes de corrigir, ler logs/XML do run mais recente e alterar somente a causa comprovada.
10. Registrar commits, builds, artefatos, testes, falhas e próximos passos neste arquivo, em `MEMORIA_CONTINUA.md` e nos documentos Android.

## Auditoria do ponto de partida

### Build #209 — commit SAF original

- Run: `47166127254`
- Commit: `f88de1e13d045ad3d6a18aff55785279a5b89fea`
- Compilação principal: passou.
- Testes unitários: 42/42 passaram.
- Instrumentados: 9/11 passaram.
- Falhas: provider SAF de teste não exportado e teste de lifecycle que tentava alcançar CREATED por ActivityScenario.
- Não houve APK porque a instrumentação falhou.
- O XML real foi baixado e conferido; não presumir resultados.

### Execuções corretivas e evidências

| Build | Run | Resultado / causa |
|---|---|---|
| #212 | 47168470637 | Falhou em duas verificações: DocumentsProvider exigia MANAGE_DOCUMENTS e retorno do ActivityScenario não alcançou RESUMED |
| #214 | 47168684678 | Provider genérico removeu a exigência de MANAGE_DOCUMENTS; persistiram lifecycle e diretório cache da fixture |
| #217 | 47168951214 | Falha de compilação por import ausente de RequestCommandAckPolicy; import incluído em 5b5f353 |
| #218 | 47169183649 | Verificar relatório/logs do run; código posterior manteve a correção do ACK |
| #222 | 47169316581 | Build e testes unitários passaram; duas falhas instrumentadas antigas; worker de limpeza passou |
| #225 | 47169465463 | XML conferido: 45/45 unitários; 13/15 instrumentados; Worker 1/1; Keystore 3/3; ACK 3/3; Biblioteca Offline 9/10; Desktop 0/1 |
| #227 | 47169521639 | Repetiu as duas falhas antigas de lifecycle e diretório da fixture; 15 instrumentados executados |
| #228 | 47170049910 | Falha em compileDebugAndroidTestKotlin: chamada insegura a taskInfo.id nullable |
| #229 | 47170207184 | Mesma falha UNSAFE_CALL na fixture de lifecycle; correção adicionada em 767248f |
| #230 | 47171055581 | HEAD atual; compilação principal e testes unitários passaram; instrumentação ainda não concluída na última consulta |

Artefatos importantes:
- #209 relatório XML: artifact `15756328623`.
- #225 relatório XML: artifact `15759127007`, baixado e inspecionado.
- #227 relatório XML: artifact `15758826326`.
- #225 confirmou 45 testes unitários e 15 instrumentados; duas falhas eram exclusivamente lifecycle e fixture SAF.
- Nenhuma dessas execuções com instrumentação falha publicou APK homologável.

## Alterações implementadas após #209

### Provider de teste e importação offline

- Provider de teste foi alterado de DocumentsProvider para ContentProvider genérico, exportado e com grantUriPermissions.
- Motivo: DocumentsProvider exige permissão de sistema MANAGE_DOCUMENTS; um app de teste comum não deve tentar contornar essa permissão.
- O fixture mantém o contrato real de ContentResolver usado depois que o usuário escolhe um documento: getType, OpenableColumns.DISPLAY_NAME e openFile.
- A fixture de áudio é criada no cache do pacote de instrumentação; mkdirs() foi adicionado antes de gravar o MP3.
- O código de produção de importação SAF não foi relaxado.

### Desktop e Presentation

- Teste de lifecycle passou a mover a tarefa para background.
- Para retorno, captura ActivityManager.AppTask e chama moveToFront() na mesma tarefa.
- O acesso a taskInfo foi corrigido para nullable-safe em commit `767248f`.
- Nenhuma lógica do ExternalDesktopController de produção foi alterada nesta correção.
- A validação continua sendo em emulador com display simulado, não é homologação física de DeX.

### ACK dos Pedidos

- Windows /api pode responder HTTP 200 mesmo quando o handler recusa um comando.
- Android agora só remove pedido de setnext quando recebe exatamente o ACK positivo correspondente ao videoId.
- Respostas desconhecidas, recusas, falhas e IDs diferentes mantêm o pedido.
- 3 testes unitários de ACK passaram no XML #225.
- Nenhum arquivo Windows foi modificado.

### Biblioteca Offline / WorkManager

- Dependências: `androidx.work:work-runtime-ktx:2.11.2` e `work-testing:2.11.2`.
- Compatibilidade mínima declarada API 23.
- Worker executa purgeExpired() em Dispatchers.IO, sem rede e sem UI.
- Agendamento periódico único de 24 horas com ExistingPeriodicWorkPolicy.KEEP.
- A limpeza ao abrir a biblioteca continua existindo.
- Em falha de armazenamento, worker retorna retry; arquivos e índice continuam sob controle do OfflineRequestStore.
- Teste instrumentado do Worker passou 1/1 em #225.

### Segurança de credenciais

- `RequestTokenVault` usa Android Keystore AES/GCM/NoPadding, IV de 12 bytes e tag de 128 bits.
- A chave é não exportável e vinculada ao app; AAD vincula pacote e chave de preferência.
- Migração lê a preferência antiga requests_token, grava ciphertext com commit e só então remove plaintext.
- Se migração falhar, a preferência antiga é mantida e a interface avisa que a senha ainda não foi protegida.
- Token deixou de ser persistido com rememberSaveable.
- Testes instrumentados de save/round-trip, migração e clear passaram 3/3 em #225.

## Estado de testes confirmado

- Testes unitários atuais: 45/45 passaram em #225.
- Instrumentados atuais: 15 esperados.
- #225: 13/15 passaram; as duas falhas foram:
  1. ExternalDesktopControllerInstrumentedTest — retorno de ActivityScenario não atingiu RESUMED.
  2. OfflineRequestStoreInstrumentedTest — diretório de cache do provider não existia.
- Correções dessas duas causas estão nos commits 9cf3642, cd58824 e 767248f.
- #230 precisa confirmar se as correções eliminaram as falhas.
- Não afirmar APK aprovado até #230 concluir connectedDebugAndroidTest, assembleDebug e upload.

## Aviso de toolchain

Os logs de D8/R8 mostram warnings não fatais ao reescrever metadata Kotlin 2.5.0 com R8 9.1.31 (AGP 9.1.1). O build continuou, mas a compatibilidade de metadata deve ser investigada antes de release/minificação. Não alterar AGP/Gradle sem uma matriz de teste isolada; avaliar AGP 9.2.x + Gradle 9.4.1 em etapa própria.

## Desktop Android independente

- MainActivity declara `resizeableActivity=true` e `screenOrientation=unspecified`.
- Android 16 QPR3 oferece connected-display desktop windowing em dispositivos compatíveis; o sistema fornece janelas redimensionáveis e input de mouse/teclado.
- Presentation/DisplayManager permanece responsável pela saída de letras/projeção em monitor secundário; não deve ser confundido com o desktop windowing do sistema.
- Android 17 acrescenta per-display desktop windowing em displays elegíveis; não usar APIs ocultas.
- Ainda pendente: homologação física em Samsung DeX/Android compatível, cabo/dock, monitor e periféricos reais.

## Próxima sequência obrigatória

1. Consultar conclusão e logs da #230: https://github.com/jabesguitar/Lyravoxen/actions/runs/47171055581
2. Se falhar, baixar XML e logs; corrigir exclusivamente a causa demonstrada.
3. Se passar, confirmar os 45 unitários e 15 instrumentados, conferir artifact APK, nome, tamanho, manifest/minSdk e SHA-256.
4. Fazer instalação e smoke test no emulador; marcar como validação de emulador, não física.
5. Adicionar teste do agendamento periódico único WorkManager e teste compatibilidade API 23 em ambiente apropriado.
6. Continuar ACK/reconexão, fila Media3, próxima música e biblioteca offline.
7. Completar teclado, mouse/trackpad, foco, atalhos, hot-plug, rotação, sleep/wake e múltiplos monitores.
8. Fazer homologação física DeX quando houver dispositivo/cabo/dock/monitor reais.
9. Auditar licenças e minSdk antes de adotar novas bibliotecas; priorizar AndroidX/Jetpack/Media3.

## Comando para iniciar a próxima conversa

CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX EXATAMENTE DO HEAD REAL DA BRANCH feature/android-foundation. NÃO RECOMECE, NÃO PEÇA EXPLICAÇÃO E NÃO REPITA ETAPAS CONCLUÍDAS.

Repositório: jabesguitar/Lyravoxen
Branch: feature/android-foundation
HEAD registrado: 767248f78e4e01c9864f44725a50a323a1d6fe27
Primeira ação: consultar o HEAD/árvore/commits, ler RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e os documentos Android indicados; verificar a execução #230 (run 47171055581), logs, XMLs, APK e artifacts. Se #230 ainda estiver ativa, aguardar conclusão. Corrigir somente falhas comprovadas.

Preservar todas as regras: não tocar main, Windows/PC ou workflows Windows; não fazer merge; manter minSdk23; sem root/Shizuku; diferenciar emulador de homologação física; registrar toda alteração e resultado. Depois da #230, continuar a fila de prioridades descrita em RETOMADA_ATUAL.md e neste documento.
