## 04/12/2026 — Build #283 aprovada: monitor de frames da Presentation validado

- Run #283 / 47247869781 / SHA a309404e7e50a7ae0d32d99c4c20390ece1ac295: SUCCESS.
- Relatórios XML inspecionados: 59 testes unitários + 24 instrumentados = **83/83**, zero falhas, zero erros, zero ignorados.
- O teste `ExternalDesktopControllerInstrumentedTest.presentationFollowsSecondaryDisplayAndHostLifecycle` passou (6,247 s), incluindo as novas assertions: monitor de frames inicia quando Presentation abre, snapshot é finalizado ao encerrar e tracker não permanece ativo após dismiss.
- APK artifact 15798450042, ZIP 16.695.179 bytes, APK interno 17.387.637 bytes, SHA-256 b3537e371175a2174737b4943e0036567fbfb7b2fe8aec34cb117fefc05029d2.
- Relatórios artifact 15798560062, ZIP 108.200 bytes, digest e52aba91a66e88085d7097a0dc212c76c98a9118f90010225bb73a0e5799ae2a.
- Runs #281, #282 e #283 aprovadas nos seus SHAs individuais; #283 é a evidência direta do ciclo de vida do tracker externo. Artefatos expiram em 18/12/2026.
- D8/R8 emitiu avisos de Kotlin metadata; builds #281–#283 concluíram com SUCCESS. Mantida pendência P0-09 para teste comparativo de compatibilidade, não classificada como falha funcional.
- Próxima tarefa de código: iniciar a arquitetura Activity externa API26+ e Presentation fallback API23–25 conforme `docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md`. Não remover fallback atual.
- O monitor de frames da Presentation está CI-validado, mas isso não torna o DeX independente do lifecycle da MainActivity. Essa independência permanece pendente.

---

## 04/12/2026 — Builds #281 e #282 aprovadas; #283 em validação

- #281 / run 47247848170 / SHA 7fa4354: SUCCESS. 59 testes unitários + 24 instrumentados = 83/83; zero falhas/erros/ignorados. APK artifact 15795127530, APK interno 17.387.643 bytes, SHA-256 5d75f1d7e5e2673eae3f712ce10ce95d619f2ed09f5f1ddcf228d9c148efef39. Reports artifact 15795067755.
- #282 / run 47247860034 / SHA 89e920f: SUCCESS. 59 unitários + 24 instrumentados = 83/83; zero falhas/erros/ignorados. APK artifact 15796830046, APK interno 17.387.637 bytes, SHA-256 32b5b5fee69cd7ed063d10f2a4eabd8aae99eda03b02a6d9a2b687b41bb3ea89. Reports artifact 15797065063.
- #281 valida compilação e suíte completa com monitor JankStats na Presentation; #282 valida compilação do probe interno de lifecycle. A confirmação instrumentada explícita de start/stop está no commit a309404 e depende de #283.
- #283 / run 47247869781 / SHA a309404 segue in_progress na última consulta; aguardar XML, APK e resultado final.
- Avisos D8/R8 sobre parsing/rewriting Kotlin metadata persistiram em logs dos dois runs, mas ambos finalizaram SUCCESS. Manter issue P0-09 de compatibilidade/limpeza de toolchain; não tratar aviso como falha fatal nem ignorar risco.
- Próxima etapa após #283: Activity própria no display secundário API26+, Presentation fallback API23–25, conforme docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md.

---

# Auditoria de compatibilidade Kotlin / D8 / R8

**Data:** 03/12/2026  
**Branch:** `feature/android-foundation`  
**Estado:** aviso de toolchain em observação; não é falha de build comprovada.

## Toolchain observada no código
- Android Gradle Plugin: `9.1.1` em `android/build.gradle.kts`.
- Kotlin Compose plugin: `2.5.0`.
- Gradle usado pelo workflow: `9.3.1`.
- Logs do D8 mostram R8 `9.1.31`.

## Evidência nos Actions
- Build #269 / run 47241884724 terminou SUCCESS no commit 76f80d67, apesar de milhares de avisos D8 sobre parsing/rewriting de Kotlin metadata, com mensagem de que a versão Kotlin é mais nova que a versão para a qual o R8 foi criado. O log contém aproximadamente 2.449 linhas de aviso D8.
- Build #273 / run 47242741694 (commit 66bb72e) chegou à fase de dexBuilderDebug e mostrou os mesmos avisos; run ainda estava in_progress na última consulta.
- Portanto, esses avisos não são por si só prova de falha: #269 gerou APK e reports com sucesso. Acompanhar o resultado do #273.

## Comparação com a documentação oficial
A tabela oficial Android de compatibilidade Kotlin/AGP/D8/R8 consultada lista Kotlin até 2.4. Para Kotlin 2.4, o mínimo informado é AGP 8.5.2+ e R8 9.1.29. O projeto usa R8 9.1.31, acima desse mínimo, mas a tabela não lista Kotlin 2.5.0. Não afirmar suporte oficial a Kotlin 2.5.0 com base nessa tabela.

Fonte: https://developer.android.com/build/kotlin-support

## Decisão técnica provisória
- Não trocar Kotlin/AGP/R8 apenas por causa do aviso, porque #269 completou com sucesso e o warning não é fatal naquele run.
- Não adicionar override manual de R8 nem desabilitar D8/R8.
- Acompanhar #273 e futuros builds; inspecionar se o APK é gerado e se testes instrumentados passam.
- Se houver falha real no dexing/APK, comparar versões oficiais e escolher uma combinação documentada (Kotlin suportado + AGP/R8 compatíveis), com commit isolado e CI completo.
- Verificar também se o warning afeta metadados usados por reflection/serialization antes de qualquer decisão de downgrade.

## Próxima ação
Aguardar o resultado final do #273. Separar warnings D8 de erros fatais. Não iniciar uma migração de toolchain enquanto o build ainda estiver em andamento e sem diagnóstico final.


## 04/12/2026 — repetição dos avisos em #281/#282 (sem falha confirmada ainda)

- Builds #281 (run 47247848170, SHA 7fa4354) e #282 (run 47247860034, SHA 89e920f) compilaram Kotlin e passaram `testDebugUnitTest` (Gradle registrou `BUILD SUCCESSFUL in 1m 32s` na primeira etapa).
- Durante `:app:dexBuilderDebug`, D8/R8 9.1.31 voltou a emitir avisos de parsing/rewriting de Kotlin metadata com classes geradas pelo Kotlin 2.5.0. Na amostra de log de cada run foram contados 168 avisos de parsing e 170 classes mencionadas. Mensagem inclui `Unexpected error during rewriting of Kotlin metadata` e `Should never be called`.
- Isso não foi classificado como falha fatal nesta consulta: #280, com mesma toolchain, concluiu SUCCESS e gerou APK. Contudo, a etapa de dexing ainda não havia encerrado nos logs disponíveis de #281/#282; runs permaneciam in_progress e sem artefatos. #283 ainda não tinha logs disponíveis.
- Próximo: aguardar resultado completo; comparar APK/artifacts e instrumentados. Manter issue de compatibilidade aberta até obter build limpa/versões oficiais alinhadas. Não trocar Kotlin/AGP/R8 isoladamente sem matriz oficial e CI comparativo.



## Atualização de pesquisa oficial — Kotlin 2.5.0 / AGP 9.1.1

- Kotlin 2.5.0 foi publicado em 02/12/2026. Release notes: https://kotlinlang.org/docs/whatsnew25.html.
- A tabela oficial Android de compatibilidade D8/R8, consultada em 04/12/2026, lista Kotlin 2.4 com AGP 8.5.2+ e R8 9.1.29, mas ainda não lista Kotlin 2.5.0: https://developer.android.com/build/kotlin-support.
- O projeto usa AGP 9.1.1, plugin Compose/KGP 2.5.0 e stdlib 2.5.0; o D8 do runner identifica-se como R8_9.1.31. A versão R8 é superior ao mínimo oficial de Kotlin 2.4, mas não existe nesta tabela uma declaração de compatibilidade Kotlin 2.5.0.
- Kotlin 2.5.0 recomenda migrar para o Kotlin embutido do AGP 9.0+ em vez de aplicar o plugin legado `kotlin-android`; o projeto já não aplica `org.jetbrains.kotlin.android`, apenas o Compose compiler plugin.
- Decisão provisória: não fazer downgrade ou upgrade de toolchain sem teste comparativo. Primeiro fechar #283. Depois criar um branch/commit experimental Android-only com Kotlin 2.4.21 + Compose plugin + stdlib alinhados, mantendo AGP/Gradle atuais, comparar warnings D8, testes e APK. Se warnings desaparecerem sem regressão, avaliar adoção; se não, reverter. Não tocar main/Windows.
- Alternativa futura: AGP 9.3 exige Gradle 9.5.0; essa combinação também é mudança maior e só deve ser testada em etapa isolada. Release notes: https://developer.android.com/build/releases/agp-9-3-0-release-notes.

