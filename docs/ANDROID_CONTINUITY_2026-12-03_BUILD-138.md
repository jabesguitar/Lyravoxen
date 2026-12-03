# Continuidade Android — build #138 aprovada

Data: 03/12/2026
Branch: `feature/android-foundation`
Commit de código: `8f1310485ab1fad5eb71ab1a0c067d6244daed33`
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47030423301

## Resultado
Setup, checkout, JDK 17, Android SDK, Gradle, processamento de recursos/Kotlin, `testDebugUnitTest`, `assembleDebug`, upload APK e upload relatórios JUnit: todos concluídos com sucesso.

## APK
- Artifact ID: `15681959569`
- Nome: `Lyravoxen-Android-APK-debug`
- Tamanho: 12.816.770 bytes
- SHA-256: `e5d3205bfac2069b57a7aea8f95ec98df66e28c14c039bd95c7a7a71b1438cc5`
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47030423301/artifacts/15681959569
- Expira: 17/12/2026.

## Relatórios JUnit
- Artifact ID: `15682448798`
- Tamanho: 17.548 bytes
- SHA-256: `abbc251d2f19251ad46bb22488cc9b0ca68716281c351fc1838a99624df67f84`
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47030423301/artifacts/15682448798
- XML inspecionado: 25 testes, 0 falhas, 0 erros, 0 ignorados.

| Classe | Testes | Resultado |
|---|---:|---|
| AudioQueueStoreTest | 5 | Passou |
| DesktopKeyPolicyTest | 3 | Passou |
| DesktopLayoutProfileTest | 4 | Passou |
| DisplayCompatibilityClaimsTest | 4 | Passou |
| ExternalDisplayPolicyTest | 6 | Passou |
| UsbDisplayAdapterClassifierTest | 3 | Passou |
| **Total** | **25** | **25/25** |

## Alteração da build
Workflow publica HTML/XML JUnit em artefato separado com `if: always()`. Mudança de CI, sem alteração funcional Android no commit #138.

## Funcionalidade cumulativa
Workspace externo completo e interativo; estado Compose compartilhado; Presentation com lifecycle/saved-state próprios e guardas; layout responsivo; atalhos; diagnóstico USB/display; USB Host opcional; distinção Presenter/Direct e gate de licença.

## Limites
Testes são JUnit JVM, não instrumentação Android nem teste físico. Nenhuma homologação de cabo, monitor, dock, PD, mouse, teclado, áudio, hot-plug ou sleep/wake foi concluída. Direct SDK não integrado. APK debug, não release assinada.

## Próxima ação
Testes instrumentados de Presentation/foco/hot-plug/múltiplos displays; auditoria da funcionalidade real de cada módulo no monitor; homologação DP Alt Mode por SKU; Direct SDK somente com licença escrita; manter Windows e `main` intocados.
