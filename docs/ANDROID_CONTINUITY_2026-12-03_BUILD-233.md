# Continuidade Lyravoxen Android / Desktop DeX — checkpoint #233

Data: 03/12/2026
Repo: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation
HEAD de código após esta etapa: cec1dd2cf130e8541aced9f5823ff386acdec16e

## Restrições preservadas

Não alterar main, não fazer merge, não tocar Windows/PC/workflows Windows, minSdk 23, sem root/Shizuku. Distinguir código implementado, CI, emulador e homologação física.

## Objetivo

Desktop Android autônomo do Lyravoxen, com workspace externo e teclado/mouse. O telefone deve continuar disponível para chamadas, WhatsApp e outros aplicativos enquanto o desktop permanece no monitor. Sem dependência obrigatória de Windows ou Holyrics.

## Histórico #209–#233

- #209: compilação principal passou; 42/42 unitários; 9/11 instrumentados.
- #225: 45/45 unitários; 13/15 instrumentados; ACK 3/3, Worker 1/1, Keystore 3/3.
- #230: 45/45 unitários; 14/15 instrumentados; lifecycle, Worker, Keystore e ACK passaram; fixture SAF foi a falha restante.
- #231: provider mudou para bytes em memória e pipe PFD.
- #232: teste passou a configurar fixture via IPC.
- #233: run 47174246023, commit 6d108d820c3d3847a464b0648d53510fb93fd451. Compilação principal passou, emulador iniciou, 15 testes começaram. Um teste falhou porque o APK de instrumentação não tinha kotlin.jvm.internal.Intrinsics. assembleDebug e upload APK foram ignorados. Reports artifact 15760861561.

## Correção e energia

- 03d3a4e5a0638d33ca8510098b08c99977e7ceff: Kotlin stdlib explicitamente incluída no androidTest.
- 80091ce0366e065a84f284f6a98b65bac089d7b1: política NORMAL / BATTERY_SAVER / THERMAL_GUARD.
- 5adc5003f0c9f73bcd37792d7b0d0a0db7e7f277: monitor de bateria, Battery Saver e thermal status API29+.
- 6898d7a2d1c1a2a9f50bf360e6d2ea5f57a2f6e4: testes unitários da política.
- cec1dd2cf130e8541aced9f5823ff386acdec16e: integração do monitor à Activity e polling adaptativo de Pedidos.

Política: 20 s normal, 60 s economia (Battery Saver ou bateria <=20% sem carregar), 90 s proteção térmica (thermal status >= MODERATE). O run #234 (47176017977) foi iniciado no commit 03d3a4e, antes das mudanças de energia. A consulta não encontrou workflow para os commits posteriores; HEAD atual ainda precisa CI próprio.

## Requisito telefone-livre: lacuna identificada

ExternalDesktopController fecha Presentation em Activity.ON_STOP. Portanto, a implementação atual não garante que o desktop permaneça ativo quando o usuário troca para outro app no telefone. Priorizar Connected Display/Desktop Windowing do Android 16 QPR3 e Activity/task no display externo quando suportados; manter Presentation como fallback e validar lifecycle por fabricante. Não remover guardas às cegas.

## Próximas ações

1. Conferir HEAD real e #234; executar CI no HEAD cec1dd2.
2. Confirmar 45 unitários, 15 instrumentados, XMLs e APK; corrigir apenas falhas comprovadas.
3. Revisar monitor e testes API23–28 / API29+.
4. Integrar Automático/Economia/Normal à UI e aplicar redução real de efeitos e trabalho secundário.
5. Implementar desktop externo independente da Activity do telefone, com multitarefa real.
6. Completar teclado, mouse/trackpad, foco, atalhos, hot-plug, resolução/densidade, rotação, sleep/wake e múltiplos monitores.
7. Portar paridade nativa: fila/Próxima/auto-advance, letras/sync, Bíblia, biblioteca, Pedidos e integração Holyrics opcional.
8. Medir consumo/temperatura em aparelhos reais, sem inventar percentuais.

## Riscos da transição

Mudanças de Display, densityDpi, resolução, orientação e tamanho de janela podem recriar Activity. Connected Displays Android 16 QPR3 depende de aparelho/firmware compatível. Presentation não equivale a uma tarefa Android independente. Teclado/mouse exigem foco, hover, atalhos, IME e teclas multimídia. USB-C não garante DP Alt Mode; USB Host não cria vídeo. DisplayLink exige chipset e Presenter de terceiro. RAM/GPU limitadas, 4K, WebView, áudio, brilho e rede simultâneos elevam consumo.

## Comando para o próximo chat

CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX EXATAMENTE DO HEAD REAL DA BRANCH feature/android-foundation. NÃO RECOMECE E NÃO PEÇA PARA EU REPETIR O CONTEXTO.

Repo: jabesguitar/Lyravoxen
Branch: feature/android-foundation
HEAD documental: cec1dd2cf130e8541aced9f5823ff386acdec16e

Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_POWER_THERMAL_STRATEGY.md e este checkpoint. Confira o HEAD e #234 (run 47176017977); obtenha CI para o HEAD atual com Kotlin stdlib no androidTest e a política energética. Valide SAF, APK e XMLs. Priorize depois o desktop externo independente enquanto o telefone pode executar chamadas, WhatsApp e outros apps. Preserve main, Windows/PC e workflows Windows; não faça merge; mantenha minSdk23; sem root/Shizuku. Diferencie CI, emulador e homologação física. Atualize os Markdown a cada avanço.


## Atualização CI #238 — 03/12/2026
- Run: 47176187225 (https://github.com/jabesguitar/Lyravoxen/actions/runs/47176187225), commit de código cec1dd2cf130e8541aced9f5823ff386acdec16e.
- Compilação Kotlin/layout e setup do emulador SUCCESS. connectedDebugAndroidTest em andamento na última consulta. APK e artifacts ainda pendentes.
- Este é o primeiro run consultado que inclui a camada energética completa; aguardar XML, resultado de todos os 15 instrumentados e geração do APK.
