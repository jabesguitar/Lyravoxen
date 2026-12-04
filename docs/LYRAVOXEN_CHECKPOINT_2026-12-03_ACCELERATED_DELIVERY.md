# CHECKPOINT — ENTREGA ACELERADA / P0-03

**Data local:** 03/12/2026
**Branch:** feature/android-foundation
**HEAD documental antes da reconciliação final:** 0bfc6bd6287e799b254ff3d5b84481e9f2276f2e
**Commit de atualização do estado:** b80dc2eaea809ff0a0dbad0d20cdca68365f2d56
**Último código Android:** 1ebc16dc364b73598bae701283ff720afce1d62b

## Estado de CI
- #284 / run 47249672957 / SHA a41b6bf: in_progress.
- #285 / run 47249677675 / SHA 1ebc16d: in_progress.
- #284: checkout, Android SDK e Gradle concluídos; compilação Kotlin/Compose em andamento. #285 ainda configurando Gradle.
- Jobs não expuseram logs completos nem artefatos na última consulta.
- Última base verde: #283 / run 47247869781 / SHA a309404e; 83/83 testes, APK artifact 15798450042 e reports 15798560062.

## Estado técnico
A política ExternalDisplayLaunchPolicy e cinco testes unitários foram adicionados, mas ainda aguardam CI e integração. O controller atual ainda usa Presentation e fecha em Activity.ON_STOP. Não existe Activity externa independente implementada. Não criar segunda sessão/player de áudio.

## Pesquisa e decisão
- AOSP CTS MultiDisplayActivityLaunchTests como referência de teste de Activity em display secundário.
- ActivityOptions.setLaunchDisplayId API26+; preflight isActivityStartAllowedOnDisplay API29+.
- Android Performance Samples (Apache-2.0) como referência para JankStats/Macrobenchmark/Perfetto.
- Media3 MediaSessionService permanece dono único do áudio; a UI externa conecta por MediaController.
- android-desk/scrcpy e MagicDesk não são dependências adequadas para APK comum com minSdk 23.
- HDMI/DP Alt Mode exige suporte físico; software não cria saída de vídeo inexistente.

## Ordem acelerada
1. Fechar #284/#285 e inspecionar logs, XML e APK.
2. Integrar política ao controller.
3. Criar sessão process-scoped StateFlow + eventos tipados.
4. Implementar ExternalDesktopActivity API26+; Presentation fallback API23–25 e em recusas OEM.
5. Testar lifecycle, display público, hot-plug, idempotência, áudio único e MainActivity em background.
6. Depois P0, concluir os fluxos P1 indispensáveis para a primeira versão candidata.

## Progresso
40% concluído / 60% restante — última estimativa validada. P0 50%, P1 45%, P2 23%, P3 0%. Não recalculado: #284/#285 pendentes e nenhuma homologação física.

```text
Global 40% concluído | 60% restante
P0 Estabilidade       50%  [█████-----]
P1 Fluxos essenciais  45%  [████▌-----]
P2 Paridade ampliada  23%  [██▎-------]
P3 Homologação física  0%  [----------]
```

## Próxima conversa
Ler RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md, docs/ANDROID_ACCELERATED_DELIVERY.md e este checkpoint. Confirmar HEAD e Actions atuais. Continuar do resultado real de #284/#285; não repetir, não alterar main/Windows e não fazer merge.

## Evidência adicional — toolchain
Logs dos jobs #284/#285 exibem avisos D8/R8 9.1.31 ao reescrever Kotlin metadata 2.5.0. Sem erro fatal confirmado nos trechos; runs ainda in_progress. Após CI, comparar compatibilidade oficial e executar teste controlado de versões. Não alterar toolchain durante os runs.
