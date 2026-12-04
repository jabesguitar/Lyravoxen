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
