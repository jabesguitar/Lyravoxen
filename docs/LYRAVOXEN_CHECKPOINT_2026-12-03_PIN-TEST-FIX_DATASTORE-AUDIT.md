## HEAD atual e gate #276

- HEAD documental antes desta atualização: 5c077c1fa4efcada76f6ee77bc9644e24b5a47fc.
- Último commit de código: df2d97fa797840f8db41db303228238377b2ccc6.
- #276 / run 47244688745 valida DataStore 1.2.1; estava in_progress, sem steps/logs expostos.
- Não migrar MainActivity até #276 verde.

---

## DataStore API 23 — correção de versão e CI #276

- #274 (a674758f) e #275 (b8d9c1de) falharam em processDebugMainManifest: DataStore 1.3.0 exige minSdk24.
- Documentação oficial consultada: 1.2.1 é estável; 1.3.0-rc01 é release candidate. Alterada dependency para 1.2.1 no commit df2d97fa; minSdk23 preservado.
- #276 / run 47244688745 testa df2d97fa com 1.2.1; in_progress na última consulta, ainda sem steps/logs expostos.
- Repository + migration allow-list + testes instrumentados permanecem; MainActivity não migrada até CI verde.

---

# CORREÇÃO DE VERSÃO DATASTORE — API 23 PRESERVADA

- Builds #274 / run 47244282326 (SHA a674758f) e #275 / run 47244309186 (SHA b8d9c1de) falharam em `:app:processDebugMainManifest`.
- Erro: `androidx.datastore:datastore-core-android:1.3.0` declara `minSdkVersion 24`, incompatível com minSdk 23 do Lyravoxen.
- Não usar `tools:overrideLibrary` e não elevar minSdk. A documentação oficial mostra DataStore 1.2.1 como estável e 1.3.0-rc01 como release candidate; 1.2.1 é a versão a testar.
- Dependência alterada de `datastore-preferences:1.3.0` para `datastore-preferences:1.2.1`.
- Repository e testes da fase 1 permanecem; próximo CI deve validar manifest, compile, migração instrumentada, testes e APK em API 23.
- Fonte oficial: https://developer.android.com/jetpack/androidx/releases/datastore

---

## Build #273 — resultado final

- Run 47242741694 / SHA 66bb72e: SUCCESS.
- 59/59 unitários + 21/21 instrumentados, zero falhas/erros/ignorados.
- APK artifact 15793595617; reports 15792881374.
- APK 16.444.562 bytes; SHA-256 c6117fa16ba652475c6c3298c2cd7f86d2442dfc0b72799e62b6bebe3bb32b2f.
- Teste concorrente do PIN passou.

## DataStore fase 1 — estado
- Código criado no commit a674758f (dependency 1.3.0, repository, migration allow-list, instrumented tests).
- Import Flow.first corrigido no commit b8d9c1de.
- #274 testa a674758f (intermediário); #275 testa b8d9c1de (SHA atual) e estava in_progress.
- MainActivity ainda usa SharedPreferences; integrar somente após #275 verde.

---

## Progresso parcial #273

- SHA 66bb72e: compileDebugKotlin, testDebugUnitTest e compileDebugAndroidTestKotlin passaram; Gradle registrou BUILD SUCCESSFUL na fase de compile/unitários.
- Dexing/testes instrumentados ainda em andamento na última consulta. D8 metadata warnings repetidos como no #269; mensagem adb daemon port 5037 apareceu inicialmente, mas workflow seguiu.
- Ainda sem resultado final, XML de instrumentados ou APK. Aguardar conclusão antes de aprovar.

---

## Avisos D8/R8 observados no build #273

- #273 / commit 66bb72e chegou a dexBuilderDebug e registrou avisos repetidos sobre Kotlin metadata mais recente que a versão R8.
- #269 também teve aproximadamente 2.449 avisos D8 e concluiu SUCCESS com APK. Portanto, warning não é falha fatal por si só.
- Toolchain: AGP 9.1.1, Kotlin Compose 2.5.0, Gradle 9.3.1, R8 9.1.31.
- A tabela Android consultada lista Kotlin até 2.4 (R8 mínimo 9.1.29 para 2.4); não lista 2.5.0. Não alterar toolchain só pelo aviso.
- Auditoria: `docs/ANDROID_KOTLIN_D8_R8_COMPATIBILITY_AUDIT_2026-12-03.md`. Aguardar o resultado do #273 e distinguir warning de falha fatal.

---

## Build #265 — mesma falha térmica pré-correção

- Run 47241656472 / commit 4ababb95 falhou por `Const val has type IntRange` em DevicePowerPolicy.kt:79.
- Mesma causa de #257; já corrigida em 194d9628 e validada por #259 SUCCESS. Não reabrir correção.

---

## Build #262 — debounce do PIN aprovado

- Run 47241631544 / commit 0c88c065: SUCCESS.
- XMLs inspecionados: 59 unitários + 20 instrumentados; zero falhas/erros/ignorados.
- APK artifact 15791483991; reports 15791734291.
- Valida persistência com debounce; concorrência foi adicionada depois, corrigida em 66bb72e e aguarda #273.

---

## Build #263 — integração FrameHealthMonitor validada

- Run 47241634092 / commit f2be3857: SUCCESS.
- XMLs inspecionados: 56 unitários + 17 instrumentados, zero falhas/erros/ignorados.
- APK artifact 15791724204; reports 15791528650.
- Valida monitor de frames integrado ao lifecycle da MainActivity. Monitor da janela externa Presentation continua pendente.

---

## Atualização posterior — PIN vault serializado

- #268/run 47241857183 / commit cff2b8b5: SUCCESS; 59 unitários + 20 instrumentados, zero falhas/erros/ignorados; APK 15791519289; reports 15791329667.
- #269/run 47241884724 / commit 76f80d67: SUCCESS; 59 unitários + 20 instrumentados, zero falhas/erros/ignorados; APK 15792686351; reports 15792376196. Mutex e serialização do RemoteControlPinVault validados até esse SHA.
- Correção de contagem: #259 tem 56 unitários + 17 instrumentados (73 no total), não 52 unitários.
- #271 falhou na chamada async sem receiver; #273 para a correção 66bb72e ainda em andamento.

---

## Atualização de CI — após análise dos XMLs

- #259 / run 47241403491 / `194d9628`: SUCCESS, 52 unitários + 17 instrumentados; zero falhas/erros/ignorados. APK 15790724697; reports 15790999509.
- #260 / run 47241501149 / `bb7836c4`: SUCCESS, 59 unitários + 17 instrumentados; zero falhas/erros/ignorados. Inclui 3 testes FrameHealthCounters. APK 15790639720; reports 15791729379.
- #271 / run 47241968430 / `82ec01c6`: FAILURE, chamada `async` sem receiver na linha 74 de RemoteControlPinVaultInstrumentedTest.
- Correção final em `66bb72ee5a13b4e080110109e2d1c78926b24434`.
- #273 / run 47242741694 testa exatamente `66bb72e` e estava `in_progress` na última consulta. Esse é o gate principal da próxima sessão.

---

## Atualização posterior do CI

- #264/run 47241643230 (commit 0eddd7e) SUCCESS: JankStats dependency build; APK 15792130957; reports 15792300592. Valida apenas a dependência.
- #266/run 47241704092 (commit a3432a8) SUCCESS: Keystore vault base; APK 15791423854; reports 15791528703. Não valida as integrações/testes posteriores.
- #270/run 47241926351 (commit 1e5a376) FAILURE: `compileDebugAndroidTestKotlin`, `Unresolved reference async`; reports artifact 15791768973, sem APK.
- Correção da chamada async enviada no commit 66bb72e; CI para esse SHA ainda não localizado.
- #271 (82ec01c), #272 (d60498b), #259 (194d9628), #263 (f2be3857) e outros runs continuavam em andamento na última consulta.

---

# LYRAVOXEN — CHECKPOINT DE CONTINUIDADE: CI, PIN VAULT E DATASTORE

## Estado do repositório
- Repositório: https://github.com/jabesguitar/Lyravoxen
- Branch autorizada: `feature/android-foundation`
- HEAD documental no momento do checkpoint: `198785fc4f27c17ff17fbf2b5c9e78c5003b5ab7`
- Último commit de código: `66bb72ee5a13b4e080110109e2d1c78926b24434`
- Nenhuma alteração em `main`, Windows ou merge.

## Build aprovado de referência
- #255 / run 47239595317 / commit `776d6443b4609d568e43059d9978a5885ad3affa`
- 50/50 testes unitários, 17/17 instrumentados, zero falhas/erros/ignorados.
- APK artifact 15790687453; relatórios 15790527592.
- SHA-256 APK: `5c1e2c290de83cc915189ec3c22d02038dea2466f37537c2c635c5e0654b3acb`.
- #255 não valida mudanças posteriores.

## Falhas de CI diagnosticadas
1. #257 / run 47241345697 / commit 27d824c: `DevicePowerPolicy.kt:79` tentou declarar `IntRange` como `const val`. Corrigido em `194d9628` para `val`. Run #259 (commit 194d9628) estava em andamento na última consulta.
2. #261 / run 47241588781 / commit 74022ad: MainActivity referenciou `FrameHealthMonitor` antes de a classe ser adicionada. Classe adicionada em `f2be3857`. Run #263 (commit f2be3857) estava em andamento na última consulta.

Outros runs observados em andamento: #256, #258–#260, #262, #264–#272. Consultar status final por run/SHA antes de declarar aprovação. #269 testa 76f80d; #270 testa 1e5a376; #271 testa 82ec01c; #272 testa d60498b.

## Correção de teste feita nesta sessão
- Arquivo: `android/app/src/androidTest/java/com/lyravoxen/android/data/RemoteControlPinVaultInstrumentedTest.kt`.
- A segunda chamada `kotlinx.coroutines.async(...)` não tinha receiver e foi reproduzida como erro Kotlin `unresolved reference: async`.
- Corrigida para `async(Dispatchers.IO)`, com o receiver implícito de `runBlocking`.
- Commit: `66bb72ee5a13b4e080110109e2d1c78926b24434`.
- Um snippet local com as duas chamadas corrigidas compilou e executou com kotlinc instalado no ambiente. Isso não substitui Gradle/Android CI.
- Não foi encontrado run Actions associado ao commit 66bb72e. A integração GitHub disponível nesta sessão não expõe ação workflow_dispatch.

## Auditoria DataStore concluída — implementação ainda não iniciada
Documento: `docs/ANDROID_PREFERENCES_DATASTORE_AUDIT_2026-12-04.md`.

Sete chaves simples em `lyravoxen_settings`:
- `light` Boolean false
- `pc_address` String ""
- `offline_request_ttl_days` Int 14; apenas 7/14/30 aceitos
- `requests_url` String CloudRequestsClient.DEFAULT_BASE_URL
- `requests_auto` Boolean true
- `local_audio_uris` String serializada por AudioQueueStore.encode
- `local_audio_name` String

Excluir da migração DataStore: `pc_pin`, `pc_pin_enc_v1`, `requests_token`, `requests_token_enc_v1`; permanecem nos cofres Android Keystore. Manter `lyravoxen_library`, `lyravoxen_cloud_requests`, OfflineRequestStore/SAF e Media3 separados. Preservar URIs e grants SAF.

A documentação AndroidX consultada indica `androidx.datastore:datastore-preferences:1.3.0` como versão estável atual. Implementar com migração explícita de apenas sete chaves, Flow para UI, `DataStore.edit`, defaults atuais e testes de upgrade. Não usar migração de todas as chaves.

## Próxima ação obrigatória
1. Abrir https://github.com/jabesguitar/Lyravoxen/actions/workflows/android-build.yml
2. Actions → Android APK build → Run workflow → branch `feature/android-foundation`.
3. Isso precisa validar o SHA atual (66bb72e ou HEAD de código mais novo). Revisar compile, JUnit, instrumentação, APK e reports.
4. Antes disso, revisar conclusão dos runs #259–#272 e corrigir apenas falhas reais.
5. Só depois de CI verde começar a implementação Preferences DataStore.
6. Depois: Thermal Headroom API30+/OEM thresholds API35, Memory Guardian, ExternalDesktopActivity API26+ com Presentation fallback API23–25, monitor JankStats por janela externa, Media3 stress e homologação física.

## Regras permanentes
- minSdk 23; sem root, Shizuku ou serviços pagos.
- Não alterar `main`, Windows ou workflows Windows; não fazer merge.
- Preservar áudio/MediaSession, fila, letras/sync, Bíblia, Pedidos/ACKs e Biblioteca Offline.
- Não declarar teste aprovado sem CI correspondente.
