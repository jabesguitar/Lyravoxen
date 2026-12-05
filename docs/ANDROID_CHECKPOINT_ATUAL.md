# Lyravoxen Android — checkpoint atual
Data: 05/12/2026
Branch: `feature/android-foundation`
HEAD de código/documentação no momento deste registro: `9a12ade710e89c0f5585eda660916b5553b65ec7`

## Regras permanentes de continuidade
- Trabalhar exclusivamente no APK Android nesta branch. Não alterar `main`, não fazer merge e não retomar o projeto Windows/PC.
- Preservar Kotlin, Jetpack Compose/Material 3, JDK 17, minSdk 23, APIs gratuitas e processamento local-first. Sem root e sem Shizuku.
- Priorizar compatibilidade e leveza em aparelhos antigos; manter ABI arm64-v8a, armeabi-v7a, x86 e x86_64 quando as dependências permitirem.
- Executar o trabalho em lotes duplos: duas tarefas relacionadas, implementação e validação separadas e resultados registrados por tarefa.
- Não enviar código enquanto a CI estiver ativa: o workflow `.github/workflows/android-build.yml` usa cancel-in-progress. Commits documentais são permitidos apenas porque os caminhos docs não disparam o build Android.
- Não creditar progresso por plano, commit isolado, build parcial, CI cancelada, testes incompletos ou APK ausente. O avanço percentual deve corresponder a entregas implementadas, testadas e verificadas.
- Não declarar atualização no GitHub sem confirmar commit e branch.

## Progresso oficial e crédito
- Progresso global aceito: **59,75%**.
- Crédito acumulado nesta conversa: **+6,00 pontos percentuais reais** (meta mínima exigida: +5,00 p.p.; meta cumprida).
- O incremento de +1,50 p.p. nesta conversa veio da aprovação integral do pacote P1-05 na CI #435.
- P2-06 ainda não está creditado. Potencial: +1,00 p.p., condicionado à CI integral verde, instrumentação e APK.
- P2-05A backup/restore ainda não está creditado. Potencial: +1,50 p.p., condicionado à implementação segura, testes e APK.
- Não alterar o global 59,75% até existir um novo pacote funcional aceito.

## CI #435 — P1-05 aprovado
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47522971285
SHA testado: `8fb263225ab13ddbdd81bfe591d6b79596be2a48`
- 165/165 unitários + 65/65 instrumentados = 230/230 PASS.
- Corrigida a rolagem aninhada da fila Próxima sem remover assertions: trazer primeiro `prepared-next-list` ao viewport externo, depois rolar a LazyColumn interna.
- P1-05 fila local aprovada: +1,50 p.p.
- APK artifact ID: `15934850109`; ZIP SHA-256 `a8f94bc36d2db6efdd2cffcdcd25422eea84dce2104e1e7aef77825182d53f46`.
- APK interno: 17.699.274 bytes; SHA-256 `b78b84206ddb8785190682e2c43eb8d8c8a423108c33afa3b36ecfbca1b6a0ec`.
- Relatórios artifact ID `15934895099`; SHA-256 `8211cd0cc0e6725145f2fb5094f41c79e9ba0865d45bf25c2d4e1961f96ec227`.

## CI #436 — identidade de edição validada
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47524083268
SHA testado: `983cb7062a8ad25e85ec0b7793704ae3bb5140d3`
- 169/169 unitários + 66/66 instrumentados = 235/235 PASS.
- A política `SavedSongIdentityPolicy` mantém o ID ao editar música existente, inclusive sem URL, e permite criar ID novo para uma música nova.
- A ação “Nova música” limpa o ID de edição.
- Instrumentado confirmou edição de música local sem URL mantendo um único registro e atualizando a pasta.
- APK artifact ID `15934662853`; ZIP 17.008.979 bytes; ZIP SHA-256 `3dce9c86cd20e80a720f1663f00c11af16e4a2beef290dfa04cae4841f0e8ce1`.
- APK extraído: 17.715.663 bytes; SHA-256 `7051799fd858a9686e3856f3c7f0f87e78873a32944923425fef3433f85a7ef7`.
- APK ZIP válido, AndroidManifest presente, 7 arquivos DEX e bibliotecas nativas para arm64-v8a, armeabi-v7a, x86 e x86_64.
- Ainda não creditar P2-06: a auditoria encontrou dois estados faltantes, agora corrigidos no commit submetido à #437.

## Correção P2-06 submetida à CI #437
Commit: `9a12ade710e89c0f5585eda660916b5553b65ec7`
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47527424315
No momento do registro, #437 estava IN_PROGRESS. Não enviar outro commit de código até encerrar.
Quatro arquivos alterados atomicamente:
1. `MainActivity.kt`: `loadPreparedNextSong()` limpa `editingSavedSongId` antes de preencher uma música da fila.
2. `MainActivity.kt`: excluir a música atualmente em edição encerra o formulário com `startNewSong()`; excluir outra música preserva a edição em andamento. Falha ao recarregar a lista após exclusão é informada sem reabrir a edição excluída.
3. `SavedSongIdentityPolicy.kt`: políticas para transição após carregar item preparado e após exclusão.
4. Testes unitários: três cenários — fila limpa identidade, exclusão da música ativa limpa identidade, exclusão de outra música mantém identidade.
5. Testes instrumentados: carregar música preparada depois de abrir uma música existente salva como novo registro sem sobrescrever a anterior; excluir música ativa e salvar nova cria novo ID, sem ressuscitar a removida.
CI #437 precisa confirmar compilação, unitários, instrumentados e APK do mesmo SHA antes de creditar P2-06.

## Próximas tarefas, em ordem

### Lote duplo seguinte: P2-05A — backup/restore
Base já existente:
- `LibraryBackupCodec.kt`, JSON versão 1 e cinco testes unitários.
- Codec preserva IDs, título, intérprete, autor, URL, letra, tempos de sincronização, lead offset, pasta e referências URI de áudio.
- Merge por ID: itens importados exclusivos entram; timestamp mais novo vence; empate preserva versão local.
- Áudio é referenciado por URI, não incorporado como blob; avisar usuário de possível necessidade de religar arquivos em outro aparelho.

Tarefa A — integridade/merge do store:
- Integrar `exportBackup()` e `mergeBackup(json)` em `AndroidLibraryStore`, com Mutex e Dispatchers.IO.
- `all()`, `save()`, `delete()` e `mergeBackup()` devem usar leitura estrita para não sobrescrever dados corrompidos.
- Remover fallback `getOrDefault(emptyList())` em qualquer caminho de mutação.
- JSON local corrompido deve abortar operação e preservar string original byte a byte.
- SharedPreferences commit precisa ser verificado; falha não pode ser tratada como sucesso.
- Testar JSON inválido, IDs em branco/duplicados, estrutura malformada, timestamp igual (local vence), timestamp mais novo, import merge e preservação bruta após erro.
- Import inválido ou store local corrompido não pode causar mutação parcial.

Tarefa B — SAF/UI:
- Exportar com `ActivityResultContracts.CreateDocument("application/json")`.
- Importar com `ActivityResultContracts.OpenDocument()`.
- Ler/escrever via ContentResolver em Dispatchers.IO.
- Validar JSON completo antes de qualquer mutação.
- Feedback claro de sucesso, cancelamento e falha; explicar que áudio é exportado como referência URI, não como conteúdo.
- Instrumentados devem cobrir export, import, merge, cancelamento e arquivo inválido.

### Endurecimento futuro separado
- `PreparedNextSongStore.readAll()` também usa fallback permissivo `emptyList()`; endurecer mutações enqueue/remove/move para não apagar fila corrompida. Fazer em lote separado, sem misturar com P2-05A.

## Funcionalidades e tecnologias que devem permanecer no escopo geral
- Android APK leve, compatível com aparelhos de entrada e antigos; sem APIs pagas.
- Editor de letras, blocos/estrofes, sincronização manual e cues, prévia/projeção, metadados manuais preservados sem substituição pelo título do YouTube.
- Pesquisa/link YouTube, fila local Próxima, playlists/pastas, biblioteca offline com validade programável, importação MP3/WAV e Media3.
- Pedidos/ACK, sincronização e proteção de credenciais; Device Guardian e Freeze Guardian.
- Modo desktop independente no monitor secundário, layout DeX-like, múltiplas telas e controles por teclado/mouse. USB-C/HDMI/VGA/USB/Ethernet dependem de suporte real do aparelho/adaptador; DisplayLink Direct permanece não aprovado até confirmar SDK/licença/custo. Não afirmar compatibilidade universal sem teste físico.
- Receptor Web em rede local como alternativa quando o Android não expõe vídeo externo.
- Preservar o histórico completo de ideias e decisões nos documentos legados listados abaixo; este checkpoint é o estado compacto mais recente, não substitui o histórico.

## Documentos históricos e de requisitos
- `RETOMADA_ATUAL.md`
- `MEMORIA_CONTINUA.md`
- `docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md`
- `docs/ANDROID_COMPLETION_ROADMAP.md`
- `docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md`
- `docs/ANDROID_BUILD_INDEX.md`
- `docs/ANDROID_FEATURE_PARITY.md`
- `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`
- `docs/ANDROID_USER_REQUIREMENTS_MASTER.md`

O comando compacto atualizado para iniciar a próxima conversa está em `docs/COMANDO_RETOMADA_ATUAL.md`.


## Auditoria complementar P2-06 — associação indevida de áudio

Durante a revisão do fluxo, foi identificado um risco adicional ainda não corrigido: `startNewSong()` limpa os metadados/letra e o ID de edição, mas não limpa necessariamente `localAudioUris` e estados relacionados. `loadPreparedNextSong()` também não redefine a associação de áudio local. Como `saveSong()` persiste `localAudioUris` em `SavedSong.audioUris`, uma música nova ou carregada da fila pode herdar arquivos de áudio da música anterior. Antes de creditar P2-06, decidir e implementar a política correta de associação: ao iniciar novo cadastro ou carregar item preparado, limpar associação da música anterior e atualizar estado/persistência de fila/posição sem interromper indevidamente áudio se a arquitetura exigir separação. Cobrir instrumentadamente: carregar música salva com áudio A, iniciar música nova e salvar B sem áudio A; carregar item preparado após A e salvar sem herdar URI; carregar música salva continua restaurando seus próprios URIs. Não alterar a fila global sem avaliar o vínculo atual com Media3.


## Auditoria complementar P2-06 — cliques repetidos em Salvar

Risco ainda pendente de validação: `saveSong()` calcula ID local com `System.currentTimeMillis()` antes de iniciar a coroutine e só atribui `editingSavedSongId` após a gravação. Dois toques rápidos em “Salvar no aparelho” para música local sem URL podem gerar IDs diferentes e duplicar registros. Antes de aceitar P2-06, avaliar reserva síncrona do ID e trava `savingSong` para impedir salvamentos concorrentes; garantir que completar um save antigo não restaure ID de edição depois de o usuário clicar “Nova música” ou carregar outra música. Testar duplo toque para música local, retry após falha e troca para nova música durante save pendente. Não bloquear outros fluxos sem necessidade.


## CI #437 concluída — 05/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47527424315
SHA: `9a12ade710e89c0f5585eda660916b5553b65ec7`
SUCCESS: 172/172 unitários + 68/68 instrumentados = 240/240, sem falhas/erros/ignorados.
APK artifact ID 15936066592; ZIP 17.011.880 bytes; SHA-256 `cfab9e6448157cd36f2f79575c8dad862699414ffc47aeff328f5e4a91142713`.
APK extraído 17.715.672 bytes; SHA-256 `2c0fffb05c59efde0ce539da4d6cbacf70ca7cbd2a60ca56b4e525fede2be76f`; ZIP válido, manifest, 7 DEX, ABIs arm64-v8a/armeabi-v7a/x86/x86_64.
Reports artifact ID 15936226159; SHA-256 `e3a54668266912be1f17bcd7e6aeb8e6e4ee35ee340ad089b640e873ac6292f8`.
P2-06 não creditado ainda: salvamento repetido, troca de rascunho e integridade de áudio precisam ser tratados.

## CI #438 — correção adicional submetida
Commit `a2b87a3e51ca87e9d8866a18194b4743696bd2f9`.
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47528324754
Status no registro: QUEUED. Não enviar código até terminar.
Alterações: reserva síncrona de ID antes da coroutine; bloqueio de save concorrente; geração de rascunho impede callback obsoleto de restaurar ID depois de iniciar/carregar outro rascunho; carregar item preparado limpa libraryFolder; dois testes unitários da política de geração.

## Risco de áudio ainda pendente
`localAudioUris` é usado como fila/player Media3 e também é gravado em `SavedSong.audioUris`. `startNewSong()` e `loadPreparedNextSong()` ainda não limpam explicitamente a associação, podendo herdar áudio anterior. Não limpar cegamente: pode parar player e apagar fila global. Separar fila global e URIs vinculadas à música ou obter decisão explícita. Testar música salva com áudio A, música nova B sem herdar A, música preparada sem herdar A e restauração da música A. Nunca apagar arquivos físicos.

## P2-05A — auditoria e próximo lote duplo
`LibraryBackupCodec.kt` já tem JSON v1 e cinco testes; preserva IDs, metadados, letra, cues, pasta e URIs (referências, não blobs). Falta empate de timestamp (local vence).
`AndroidLibraryStore.readAll()` usa fallback permissivo `getOrDefault(emptyList())`: JSON local corrompido pode parecer biblioteca vazia e ser sobrescrito. Implementar `readAllStrict()` para all/save/delete/merge; preservar raw JSON byte a byte em falha; validar root, objetos, IDs, timestamps e cues; adicionar exportBackup/mergeBackup com Mutex/IO, resultado added/updated/unchanged e commit verificado. UI/startup precisa mostrar erro em vez de lista vazia.
Depois, SAF CreateDocument(application/json) e OpenDocument, ContentResolver em IO, validar tudo antes da mutação, feedback e aviso de URI-only. Testar import inválido, local corrompido, ausência de mutação, empate local vence, imported mais novo, metadados/URIs e fluxos SAF.
Endurecer PreparedNextSongStore em lote separado: readAll usa fallback emptyList e mapNotNull silencioso.
 
## Progresso
Global oficial 59,75%. Crédito desta conversa 0,00 p.p. até validação de novo pacote funcional. Meta desta conversa: +5,00 p.p. reais; não contar plano/commit/build parcial.


## Auditoria de snapshot de salvamento — pendência adicional
No commit CI #438, `saveSong()` ainda constrói `SavedSong(... title, artist, url, lyrics, author, cues, folder ...)` dentro da coroutine. Se o usuário trocar o rascunho antes da coroutine ler os estados Compose, o save iniciado para a música A pode capturar os dados da música B sob o ID reservado de A. Antes de aceitar P2-06, construir um snapshot imutável completo de `SavedSong` sincronamente antes de iniciar a coroutine; gravar exatamente esse snapshot. Também remover dos três callsites a mensagem de sucesso atribuída imediatamente após `saveSong()`, pois ela mascara falhas e a trava de save. Testar que troca de rascunho durante save não mistura título/letra/autor/pasta/URI entre registros. Não fazer código até CI #438 terminar.
