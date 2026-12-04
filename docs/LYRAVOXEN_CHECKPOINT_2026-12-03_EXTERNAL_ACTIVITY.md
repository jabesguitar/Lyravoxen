# CHECKPOINT — Lyravoxen Android / Activity externa independente
Data local: 03/12/2026
Branch: feature/android-foundation
Código HEAD antes deste checkpoint: 7b412a62ca3a43ae3ae26dfeb64186007cc838e3

## CI
- #284 SUCCESS: 83/83; APK 15800930347; reports 15800235399.
- #285 SUCCESS: 88/88; APK 15799830562; reports 15799760928.
- #300: Kotlin compile SUCCESS; instrumentação em execução na última consulta.
- #301: in_progress.
- #302: in_progress no SHA 7b412a62ca3a43ae3ae26dfeb64186007cc838e3.
- Falhas em SHAs intermediários foram corrigidas em commits posteriores; aguardar o resultado do HEAD #302.

## Código
- Activity externa não exportada, taskAffinity exclusiva, resizeable.
- ActivityOptions.setLaunchDisplayId API26+ e preflight API29+ por ActivityManager instance.
- Presentation fallback mantida.
- StateFlow process-scoped para snapshot e controle de display.
- MediaController conecta à LocalAudioService existente; não cria segundo ExoPlayer/MediaSession.
- JankStats/FrameHealthMonitor, hot-plug, fechamento manual, teclado e navegação Pedidos.
- DesktopWorkspace externo ainda é snapshot-based; migrar MainPanel avançado para arquitetura compartilhada é pendência.
- Nenhuma homologação física.

## Próxima ação
Fechar #302; ler logs/relatórios/APK; corrigir causa real se falhar; validar o fallback; depois migrar o painel completo e preparar testes em dispositivo físico.

## Progresso
40% concluído / 60% restante, mantido até CI verde do HEAD #302.
