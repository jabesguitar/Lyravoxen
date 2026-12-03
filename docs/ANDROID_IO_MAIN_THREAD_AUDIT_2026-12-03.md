# Lyravoxen Android — auditoria de I/O e persistência fora da main thread

**Data:** 03/12/2026  
**Branch:** `feature/android-foundation`  
**Base funcional anterior:** build #243, commit `f3db4a1`  
**Estado desta etapa:** implementação enviada; GitHub Actions dos commits `3820b25` a `4333549` em execução na última consulta. Não declarar aprovada antes dos resultados finais.

## 1. Objetivo

Eliminar I/O e parse JSON síncronos das rotas de biblioteca musical e pedidos remotos, sem alterar o formato persistido, sem perder pedidos e sem afetar áudio, MediaSession, fila, letras, ACKs ou Biblioteca Offline.

## 2. Alterações implementadas

### AndroidLibraryStore.kt
- API pública `all()`, `save()`, `delete()` convertida para `suspend`.
- Leitura, parse JSON e gravação executados em `Dispatchers.IO`.
- Mutex serializa as operações de leitura-modificação-gravação.
- `SharedPreferences` e chave `songs` preservadas.
- Schema JSON mantido, incluindo id, title, artist, url, lyrics, updatedAt e audioUris.
- Escrita usa `commit()` dentro de IO para garantir conclusão observável antes da próxima mutação protegida.

### CloudRequests.kt — CloudRequestStore
- `all()`, `cloudVersion()`, `setCloudVersion()`, `merge()` e `remove()` convertidos para `suspend`.
- I/O e parse JSON executados em `Dispatchers.IO`.
- Mutex serializa mutações sobre pending, seen_cloud_ids, seen_urls e cloud_version.
- Dedupe de IDs e URLs, retenção do histórico recente e formato JSON preservados.
- ACK não foi alterado: este store não deve confirmar pedido remoto; manter a política ACK existente.

### MainActivity.kt
- Estados iniciais de biblioteca e pedidos começam vazios e carregam via `LaunchedEffect`.
- Salvamento, exclusão e remoção de pedido são executados em coroutines.
- UI é atualizada após a operação terminar e apresenta erro sem descartar o estado anterior.
- Call sites síncronos antigos foram removidos nas três composições MainPanel.

### Novo teste
`android/app/src/androidTest/java/com/lyravoxen/android/data/AsyncPersistenceInstrumentedTest.kt`
- 24 gravações concorrentes de músicas e verificação de integridade.
- Exclusão individual sem apagar as demais.
- Confirmação do schema JSON persistido.
- Merge e dedupe de pedido recebido.
- Persistência de cloud version e remoção do pedido.

## 3. Commits desta etapa

- `3820b25` — mover persistência da biblioteca para IO.
- `ab1e72f` — tornar persistência de pedidos assíncrona.
- `a573573` — importar Mutex.withLock.
- `5b5a7c4` — carregar biblioteca/pedidos de forma assíncrona na UI.
- `bc7f413` — encaminhar todos os deletes da biblioteca pelo repositório IO.
- `4333549` — adicionar testes instrumentados de persistência concorrente.

## 4. Pendências encontradas na auditoria

- `RequestTokenVault.load/save/clear/hasLegacyPlaintext` ainda executam sincronamente. A criptografia AES/GCM e acesso ao Android Keystore devem migrar para API suspensa/IO, com migração do token legado preservando a regra: nunca apagar plaintext antes de confirmar ciphertext.
- `OfflineRequestStore` tem métodos de arquivo síncronos, mas os call sites de salvar/importar/remover/purgar examinados estão envolvidos em `Dispatchers.IO`. Confirmar todos os caminhos e evitar double-dispatch desnecessário.
- Leituras de preferências pequenas em composição (tema, URL, TTL e flags) ainda devem ser avaliadas; não presumir que cada getter é o gargalo principal. Preferir DataStore para preferências após mapear migração compatível.
- `ExternalDesktopController` ainda vincula Presentation ao lifecycle da Activity hospedeira e fecha em ON_STOP. Não remover essa proteção até construir e testar Activity/task separada em display secundário.
- `AndroidPowerMonitor`/ `DevicePowerPolicy` ainda não possuem histerese completa.

## 5. Validação obrigatória

Para o commit final desta sequência:
1. Kotlin/layout compile verde.
2. Instrumentação em emulador secundário verde.
3. Novos testes de AsyncPersistenceInstrumentedTest presentes nos XMLs.
4. Zero falhas, erros e testes ignorados inesperados.
5. APK debug gerado e artifact publicado.
6. Inspecionar relatórios XML e logs antes de declarar aprovação.

Build verde em emulador não equivale a homologação em Moto G32, Xiaomi Note 13, Moto G9 Play, Moto G7 Play ou Samsung antigo. Testes físicos de áudio contínuo e desktop externo continuam pendentes.

## 6. Próxima ordem

1. Fechar CI desta refatoração e corrigir falhas se houver.
2. Refatorar RequestTokenVault para suspend + IO e testar migração/keystore.
3. Revisar I/O da Biblioteca Offline e preferências.
4. Instrumentar ANR/Jank/Perfetto e criar Macrobenchmark para abertura, navegação, Pedidos e Biblioteca.
5. Planejar Activity/task independente no display externo, com Presentation fallback e detecção de capacidade.
6. Completar histerese térmica, memória, ARR, rede/USB e recuperação.

## 7. Restrições permanentes

- Somente `feature/android-foundation`.
- minSdk 23.
- Sem root, Shizuku ou serviços pagos.
- Não alterar `main`, não alterar Windows e não fazer merge.
- Preservar áudio, MediaSession, fila, letras/sincronização, Pedidos, ACKs, Biblioteca Offline e estado do desktop.


## 8. Complemento — Android Keystore fora da main thread

Após a auditoria complementar, `RequestTokenVault` também foi convertido para API suspensa:
- `load()`, `save()`, `clear()` e `hasLegacyPlaintext()` usam `Dispatchers.IO`.
- A migração do token legado chama a rotina interna de gravação dentro do mesmo contexto IO.
- O token legado só é removido quando o ciphertext foi confirmado por `commit()`.
- `MainActivity` carrega o token e o estado de migração em `LaunchedEffect`.
- O botão de salvar configuração executa Keystore/AES-GCM em coroutine e só atualiza o estado após sucesso.
- `RequestTokenVaultInstrumentedTest` foi atualizado para exercitar a API suspensa via `runBlocking`.

Commits: `debc5b0` (vault IO), `c5be4de` (MainActivity), `1a1bb87` (testes).

## 9. Desktop externo — pesquisa complementar

Foi criado `docs/LYRAVOXEN_EXTERNAL_DISPLAY_RESEARCH_2026-12-03.md`. A recomendação é Activity externa nativa + ActivityOptions em API26+, detecção de feature/capacidade e Presentation fallback em API23–25. XDesk e DroidDesk foram avaliados como referências GPL-3.0, sem copiar código; MagicDesk/Dextop/DexDroid dependem de runtime privilegiado em partes relevantes e não atendem ao requisito de não usar Shizuku/root. A arquitetura deve continuar baseada em APIs públicas, Media3 MediaSessionService e estado compartilhado não visual.


## 10. OfflineRequestStore — construção sem I/O

A auditoria encontrou criação de diretório via `mkdirs()` no inicializador de `OfflineRequestStore`, executado quando o objeto é lembrado pela composição. A criação foi removida do construtor; a pasta é criada no caminho de gravação, já executado em `Dispatchers.IO`. Leitura/importação/salvamento/remoção/purga permanecem nos caminhos IO identificados. Commit: `944a2d5`.


## 11. Correção de compilação — build #253 / #254

O build #253 (run 47211676249, commit 944a2d5) falhou em compileDebugKotlin porque a substituição automatizada gravou os caracteres literais `\\n` no comentário da declaração `root`, comentando a propriedade e gerando erros derivados de referências File/root. Corrigido em `75d0ba7`: comentário e declaração agora estão em linhas separadas e a propriedade `root` foi verificada novamente no HEAD. Build #254 / run 47212056124 valida essa correção; estado pendente até CI completo.
