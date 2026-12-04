## Atualização 04/12/2026 — integração da MainActivity enviada; CI #280 pendente

- Build #276 / run 47244688745 terminou SUCCESS no SHA df2d97fa797840f8db41db303228238377b2ccc6, validando DataStore 1.2.1 com minSdk23 e gerando APK/relatórios. Não valida as alterações posteriores da MainActivity.
- MainActivity migrou as sete preferências simples para AndroidSettingsRepository. A tela aguarda a primeira emissão do Flow (produceState) e só libera o workspace após hidratação/migração; gravações usam APIs suspend em coroutines. Busca final não encontrou SharedPreferences direto no arquivo.
- Commits: f58d70e, b369a9d, c13c9d9 e 80b282c2c404c7b668fa6401dd3c67a40d2cf30a.
- Build #280 / run 47246454914 testa 80b282c e estava in_progress; sem artifacts na última consulta. Resultado não aprovado até SUCCESS e inspeção dos XMLs/APK.
- O inventário e allow-list não mudaram: somente light, pc_address, offline_request_ttl_days, requests_url, requests_auto, local_audio_uris e local_audio_name. PIN/token e ciphertexts permanecem nos cofres Keystore; SAF, stores JSON e Media3 permanecem separados.
- Próxima ação: fechar #280; se verde, validar persistência pós-restart e preservar grants SAF em teste; se falhar, corrigir somente a causa observada.

---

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

ATUALIZAÇÃO DE CI:
- #264/run 47241643230 SUCCESS para dependência JankStats (APK 15792130957; reports 15792300592).
- #266/run 47241704092 SUCCESS para base do RemoteControlPinVault/Keystore (APK 15791423854; reports 15791528703).
- #270/run 47241926351 FAILURE no compileDebugAndroidTestKotlin: Unresolved reference async. Corrigido em 66bb72ee5a13b4e080110109e2d1c78926b24434, mas sem CI para esse SHA.
- #257 e #261 falharam em commits anteriores por causas posteriormente corrigidas; confirmar #259/#263.
- #271 e #272 estavam em andamento na última consulta.

Retome verificando os estados finais de todos esses runs e obtenha CI para 66bb72e antes de DataStore.

---

CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX DO ESTADO REAL DO GITHUB.

Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: feature/android-foundation.

Leia primeiro RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_PREFERENCES_DATASTORE_AUDIT_2026-12-04.md e docs/LYRAVOXEN_CHECKPOINT_2026-12-03_PIN-TEST-FIX_DATASTORE-AUDIT.md. Depois confirme o HEAD remoto e o último commit de código.

Estado no checkpoint:
- Último build verde comprovado: #255 / run 47239595317, apenas para commit 776d6443b4609d568e43059d9978a5885ad3affa; 50/50 unitários e 17/17 instrumentados.
- #257 falhou por IntRange como const val em DevicePowerPolicy.kt; corrigido no commit 194d9628. #261 falhou porque MainActivity usava FrameHealthMonitor antes de a classe existir; adicionada em f2be3857. Runs #259 e #263, que testam essas correções, estavam em andamento na última consulta.
- O teste concorrente RemoteControlPinVault tinha uma segunda chamada kotlinx.coroutines.async sem receiver. Corrigido para async(Dispatchers.IO) no commit 66bb72ee5a13b4e080110109e2d1c78926b24434. Ainda falta CI oficial para esse commit.
- Existem vários runs #256 e #258–#272; consultar cada status final. Não assumir sucesso com base em runs in_progress.
- A integração não expõe workflow_dispatch. Se ainda não existir run para o SHA atual, solicitar que o usuário execute manualmente Actions → Android APK build → Run workflow → feature/android-foundation, pelo link https://github.com/jabesguitar/Lyravoxen/actions/workflows/android-build.yml.

Auditoria DataStore já feita: migrar somente light, pc_address, offline_request_ttl_days, requests_url, requests_auto, local_audio_uris e local_audio_name. Excluir pc_pin, pc_pin_enc_v1, requests_token e requests_token_enc_v1 (Android Keystore). Manter stores JSON, Offline/SAF e Media3 separados. Ver documento de auditoria; versão estável AndroidX consultada 1.3.0. Não iniciar DataStore até validar o código atual por CI.

Avance sem reconstruir o projeto. Preserve minSdk23, áudio/MediaSession, fila, letras/sync, Bíblia, Pedidos/ACKs e Biblioteca Offline. Não alterar main, Windows nem fazer merge. Não declarar código aprovado sem compile, unitários, instrumentados e APK. Atualize os arquivos de continuidade no GitHub a cada etapa.
