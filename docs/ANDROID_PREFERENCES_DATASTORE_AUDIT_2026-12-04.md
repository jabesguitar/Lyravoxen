## Atualização 04/12/2026 — integração da MainActivity enviada; CI #280 pendente

- Build #276 / run 47244688745 terminou SUCCESS no SHA df2d97fa797840f8db41db303228238377b2ccc6, validando DataStore 1.2.1 com minSdk23 e gerando APK/relatórios. Não valida as alterações posteriores da MainActivity.
- MainActivity migrou as sete preferências simples para AndroidSettingsRepository. A tela aguarda a primeira emissão do Flow (produceState) e só libera o workspace após hidratação/migração; gravações usam APIs suspend em coroutines. Busca final não encontrou SharedPreferences direto no arquivo.
- Commits: f58d70e, b369a9d, c13c9d9 e 80b282c2c404c7b668fa6401dd3c67a40d2cf30a.
- Build #280 / run 47246454914 testa 80b282c e estava in_progress; sem artifacts na última consulta. Resultado não aprovado até SUCCESS e inspeção dos XMLs/APK.
- O inventário e allow-list não mudaram: somente light, pc_address, offline_request_ttl_days, requests_url, requests_auto, local_audio_uris e local_audio_name. PIN/token e ciphertexts permanecem nos cofres Keystore; SAF, stores JSON e Media3 permanecem separados.
- Próxima ação: fechar #280; se verde, validar persistência pós-restart e preservar grants SAF em teste; se falhar, corrigir somente a causa observada.

---

# Auditoria de preferências Android e plano seguro de DataStore

**Data da auditoria:** 03/12/2026  
**Branch consultada:** `feature/android-foundation`  
**HEAD documental consultado:** `80633513a45e9f02b3a43aae00ce00e9c06448e4`  
**Último commit de código identificado:** `82ec01c62de8381028100c0368403157d047d1ae`  
**Estado:** auditoria concluída; fase 1 implementada (repository + migração allow-list + testes instrumentados); versão 1.3.0 rejeitada pelo minSdk 24; dependência corrigida para 1.2.1, CI pendente; integração MainActivity ainda pendente.

## 1. Inventário confirmado em MainActivity

O arquivo `android/app/src/main/java/com/lyravoxen/android/MainActivity.kt` usa SharedPreferences `lyravoxen_settings` diretamente durante a composição. Chaves simples identificadas:

| Chave | Tipo | Default/comportamento | Uso |
|---|---|---|---|
| `light` | Boolean | `false` | tema claro/escuro |
| `pc_address` | String | `""` | endereço do computador para controle remoto |
| `offline_request_ttl_days` | Int | `14`; aceita 7, 14 ou 30; valor fora da lista volta a 14 | expiração da biblioteca offline de pedidos |
| `requests_url` | String | `CloudRequestsClient.DEFAULT_BASE_URL` | URL do serviço de pedidos |
| `requests_auto` | Boolean | `true` | sincronização automática de pedidos |
| `local_audio_uris` | String | `""` | URIs persistidas da fila/seleção de áudio local |
| `local_audio_name` | String | `""` | rótulo da seleção/coleção local |

Leituras síncronas observadas em inicializadores `remember`; gravações via `apply()` em callbacks e fluxos da tela. O codelab Android explica que a API síncrona de SharedPreferences pode realizar I/O em disco e que `apply()` pode causar espera de fsync na main thread. A migração deve retirar leituras e gravações do caminho de composição.

## 2. Chaves que NÃO podem ser migradas para Preferences DataStore

O mesmo arquivo `lyravoxen_settings` contém credenciais administradas pelos cofres Android Keystore:

- `pc_pin` (legado em texto simples; tratado por `RemoteControlPinVault`)
- `pc_pin_enc_v1` (ciphertext do RemoteControlPinVault)
- `requests_token` (legado em texto simples; tratado por `RequestTokenVault`)
- `requests_token_enc_v1` (ciphertext do RequestTokenVault)

A migração DataStore deve usar `keysToMigrate` explícito contendo SOMENTE as sete preferências simples da tabela. **Nunca usar migração automática de todas as chaves**, para não mover ciphertext/credenciais para DataStore nem interferir nas rotinas de migração/limpeza dos cofres. Os cofres permanecem responsáveis por essas quatro chaves e pelo Android Keystore.

## 3. Outros armazenamentos — manter separados

- `lyravoxen_library`: `AndroidLibraryStore`, JSON de músicas/letras; operações já executadas em `Dispatchers.IO` com Mutex e commit verificável. Não é preferência simples.
- `lyravoxen_cloud_requests`: `CloudRequestStore`, dados JSON/estado de pedidos e ACKs; manter o fluxo serializado em I/O. Não migrar para DataStore.
- `OfflineRequestStore`: biblioteca offline baseada em arquivos/URIs e SAF; não migrar conteúdo nem permissões para DataStore.
- `LocalAudioService`/Media3: estado de reprodução e sessão não deve ser deslocado para preferências pequenas.

## 4. Plano de migração recomendado

1. Usar `androidx.datastore:datastore-preferences:1.2.1`, versão estável indicada na documentação oficial. A tentativa com 1.3.0 falhou porque `datastore-core-android:1.3.0` declara minSdk 24. Não elevar minSdk 23 e não usar `tools:overrideLibrary`.
2. Criar um único DataStore por processo, via extensão de Context/repository, sem múltiplas instâncias para o mesmo arquivo.
3. Configurar `SharedPreferencesMigration(context, "lyravoxen_settings", keysToMigrate = setOf(...))` com as sete chaves listadas. Não incluir as quatro chaves de credenciais.
4. Aguardar a migração completar antes de emitir preferências à UI. DataStore executa migrações antes de `data` emitir e antes de `edit` gravar.
5. Criar um modelo de settings com os mesmos defaults e validações atuais. Manter `offline_request_ttl_days` limitado a 7/14/30 e default 14.
6. Trocar os inicializadores síncronos por Flow/StateFlow coletado pela UI e gravar com `DataStore.edit` dentro de coroutine. Não bloquear a main thread.
7. Preservar literalmente `local_audio_uris` e `local_audio_name`; não revogar nem recriar permissões persistentes SAF durante a migração.
8. Só retirar acessos antigos a SharedPreferences depois que os testes de migração/upgrade confirmarem os dados no DataStore. A limpeza de chaves migradas deve ser responsabilidade da migração oficial após commit bem-sucedido, sem remoção manual antecipada.

## 5. Testes obrigatórios antes de aprovar

- Migração de cada uma das sete chaves com tipo e valor exatos.
- Defaults para cada chave ausente.
- TTL 7/14/30 e normalização de valor inválido.
- Garantir que `pc_pin`, `pc_pin_enc_v1`, `requests_token` e `requests_token_enc_v1` não são copiados nem removidos pelo DataStore.
- Garantir que a migração não altera os dados de `lyravoxen_library`, `lyravoxen_cloud_requests`, arquivos offline nem permissões SAF.
- Reabrir/recriar o repository e verificar persistência após restart.
- Escritas concorrentes e atualização de uma chave sem sobrescrever as demais.
- Falha/interrupção de migração: dados de origem devem continuar recuperáveis; não apagar manualmente SharedPreferences.
- Instrumentação em API 23 e API moderna; teste em emulador não substitui homologação física.

## 6. Fontes oficiais consultadas

- Preferences DataStore / codelab: https://developer.android.com/codelabs/android-preferences-datastore
- Versões DataStore (1.2.1 estável; 1.3.0-rc01 como release candidate na consulta): https://developer.android.com/jetpack/androidx/releases/datastore
- SharedPreferencesMigration API: https://developer.android.com/reference/androidx/datastore/migrations/SharedPreferencesMigration
- DataMigration API (idempotência e repetição segura): https://developer.android.com/reference/androidx/datastore/core/DataMigration
- DataStore architecture e corrupção: https://developer.android.com/topic/libraries/architecture/datastore

A documentação oficial indica 1.2.1 como versão estável e 1.3.0-rc01 como release candidate. O build #275 confirmou que a linha 1.3.0 eleva minSdk do core Android para 24. A documentação especifica que migrações podem ser chamadas mais de uma vez e devem ser idempotentes; SharedPreferencesMigration permite restringir explicitamente as chaves. O codelab alerta para I/O/fsync de SharedPreferences na main thread.

## 7. Próxima ação

Antes de implementar DataStore, obter CI Android para o código atual após o build #255. A execução #269 observada testa apenas `76f80d67`; o último commit de código da branch é `82ec01c`, que adicionou/corrigiu o teste de concorrência do RemoteControlPinVault. Não considerar #269 como validação do último código até executar CI no SHA atual e inspecionar resultados JUnit, instrumentados e APK.
