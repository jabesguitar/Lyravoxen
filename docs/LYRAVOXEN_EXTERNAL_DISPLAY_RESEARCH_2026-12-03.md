# Lyravoxen — pesquisa de desktop Android e displays externos

**Data:** 03/12/2026  
**Branch:** `feature/android-foundation`  
**Objetivo:** desktop do Lyravoxen em monitor externo, com o telefone disponível para outras tarefas, sem root/Shizuku e sem serviços pagos.

## 1. Diagnóstico do código atual

- `AndroidManifest.xml` declara somente `MainActivity` e `LocalAudioService`; ainda não há Activity própria do desktop externo.
- `ExternalDesktopController` usa `Presentation` e registra observador do lifecycle da Activity hospedeira.
- O evento `ON_STOP` chama `dismissPresentation()`. Logo, a Presentation não é independente do ciclo de vida da tela do telefone.
- `LocalAudioService` já mantém ExoPlayer e MediaSession dentro de Media3 `MediaSessionService`, separando playback da tela Compose.
- O estado de apresentação é um snapshot de dados; não se deve compartilhar View, ComposeView, Window ou Presentation entre displays.

## 2. APIs Android oficiais — caminho recomendado

### Connected displays / Activity em display secundário
- `ActivityOptions.setLaunchDisplayId(displayId)` está disponível desde API 26.
- Verificar `PackageManager.FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS`, validade/estado do display e restrições de lançamento.
- Usar uma Activity própria para desktop, com instância/tarefa compatível com múltiplas instâncias e resize.
- Manter `MainActivity` no display do telefone; iniciar a Activity externa com `ActivityOptions` no display externo, quando o dispositivo autorizar.
- API 23–25: não existe `setLaunchDisplayId`; manter Presentation como fallback.
- Não usar APIs ocultas, reflexão, permissões de sistema ou manipulação de WindowManager privilegiado.

Documentação:
- https://developer.android.com/develop/adaptive-apps/guides/support-connected-displays
- https://developer.android.com/reference/android/app/ActivityOptions#setLaunchDisplayId(int)
- https://source.android.com/docs/core/display/multi_display/activity-launch

### Desktop windowing
O AOSP documenta desktop windowing como comportamento do sistema/OEM, condicionado a capacidades e configuração do dispositivo. Não é algo que um APK comum possa habilitar globalmente em qualquer aparelho. O app deve detectar suporte e oferecer seu próprio workspace externo sem alegar que criou modo desktop do sistema.

- https://source.android.com/docs/core/display/desktop-windowing
- https://source.android.com/docs/core/display/multi-window

## 3. Projetos open source avaliados

### XDesk — https://github.com/n2ray/xdesk
- Projeto sem root, focado em levar apps Android ou sessão desktop para display externo/wireless.
- Útil para estudar seleção de display, experiência phone-as-touchpad e gestão de workspace.
- Baseado em Termux:X11 e fluxo próprio; não é dependência direta do Lyravoxen.
- Licença indicada no GitHub: GPL-3.0. Antes de copiar código, fazer revisão de licença e compatibilidade com distribuição do APK.

### DroidDesk — https://github.com/orailnoor/DroidDesk
- Desktop Linux no Android usando Termux, Termux:X11 e proot.
- Útil como referência de UX e adaptação de apps a monitor, mas não resolve por si só o desktop nativo Compose do Lyravoxen.
- Licença indicada: GPL-3.0; dependências e obrigações devem ser avaliadas antes de incorporar código.

### MagicDesk — https://github.com/mekhontsev/magicdesk
- Workstation Android com múltiplos displays, apps nativos e Linux.
- O próprio projeto documenta que seu modo gerenciado requer Android 15+ e serviço privilegiado/integração Shizuku/root. Portanto, não atende ao requisito de runtime sem Shizuku/root para o Lyravoxen.
- Pode servir como referência de arquitetura e matriz de capacidades, não como dependência.

### Dextop — https://github.com/NarYuki/Dextop
- Explora virtual displays e workspace desktop.
- Versões atuais incluem runtime privilegiado para controle de apps/janelas. Não atende ao requisito de não depender de Shizuku/root em toda a sua funcionalidade.
- Não incorporar runtime privilegiado.

### DexDroid — https://github.com/PhiLong-Ho/DexDroid
- Requer Android 11+, saída de vídeo e Shizuku. Excluído como dependência do produto por requisito explícito do usuário.

## 4. Arquitetura recomendada para Lyravoxen

1. Criar `ExternalDesktopActivity` sem dependência de View da MainActivity.
2. Tornar `DesktopSnapshot` ou um ViewModel/repository compartilhado a fonte única de estado.
3. Iniciar Activity externa com displayId usando ActivityOptions em API 26+ e somente após checagem de feature/segurança.
4. Usar launch mode e flags que permitam instância própria, validando comportamento por OEM; evitar criar múltiplas Activities duplicadas.
5. Separar lifecycle da Activity externa, MainActivity e MediaSessionService.
6. Manter Presentation para API23–25 e aparelhos em que o lançamento de Activity secundária não seja permitido.
7. Se a Activity externa parar, não encerrar áudio, fila ou estado salvo; reabrir de modo idempotente após hot-plug.
8. Persistir snapshot essencial e reconectar sem duplicar Player, MediaSession, callbacks ou observers.

## 5. Matriz de testes necessária

- Monitor conectado antes de iniciar o app.
- Conectar/desconectar USB-C/HDMI com app aberto.
- Abrir WhatsApp e outros apps no telefone mantendo desktop externo ativo.
- Chamada recebida e retorno ao app.
- Tela do telefone apagada/ligada.
- Monitor em sleep/wake e troca de resolução/orientação.
- Teclado/mouse USB e Bluetooth.
- Áudio Media3 por 30+ minutos enquanto navega no telefone.
- Perda/reconexão do display e Activity recreation.
- API 23–25 (fallback), API 26–28, API29–35 e versões mais recentes.
- Aparelhos reais com/sem DP Alt Mode; HDMI USB-C não é universal.

## 6. Decisão técnica

**Caminho principal:** Activity externa nativa + ActivityOptions + estado compartilhado não visual, API26+, com fallback Presentation.  
**Áudio:** preservar Media3 MediaSessionService independente.  
**Sem root/Shizuku:** obrigatório.  
**Não prometer:** desktop windowing de sistema, vídeo USB-C ou multi-resume em aparelhos sem suporte de firmware/hardware.  
**Não copiar diretamente:** XDesk/DroidDesk/MagicDesk/Dextop antes de revisar licença, runtime e dependências.



## Atualização — Build #254 aprovado e auditoria pós-CI (03/12/2026)

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47212056124 — build #254 — `completed / success`.
- Commit de código validado: `75d0ba7be33f867f6f7857552d58c6bda1165b3f`; checkout do job confirmou a branch `feature/android-foundation` e exatamente esse SHA.
- Job Build Android APK ID `144631745452`: compile Kotlin/layout, emulador secondary-display, instrumentação, assembleDebug e uploads concluídos.
- XMLs inspecionados diretamente no artifact de relatórios: 50/50 unitários e 17/17 instrumentados; zero failures, errors ou skipped. Os 17 instrumentados incluem AsyncPersistenceInstrumentedTest (2), ExternalDesktopController (1), OfflineRequestCleanupWorker (1), OfflineRequestStore (10) e RequestTokenVault (3).
- Testes novos de persistência confirmam concorrência de gravações, schema preservado, dedupe/cloudVersion; os testes offline cobrem integridade, recuperação de índice, confinamento de paths e TTL; Keystore cobre migração e ausência de plaintext.
- APK artifact: `Lyravoxen-Android-APK-debug`, ID `15777249784`, ZIP 15.780.234 bytes. APK interno extraído: 16.411.414 bytes; SHA-256 `2643c704260df56a70e1417e56ed1da82719216ee9e45a6bee00dfa6be662977`. Reports artifact: ID `15779835043`, ZIP 104.107 bytes. Ambos com retenção informada até 17/12/2026.
- Aprovação válida para CI/emulador. Não equivale a release assinado, inspeção de instalação em aparelhos físicos ou homologação DeX real.
- O log tem avisos não bloqueantes: setup-java@v4 deprecated e actions ainda direcionadas a Node 20 sendo executadas com Node 24. Registrar como manutenção futura do workflow Android; não alterar workflow nesta etapa.
- Nenhuma alteração de código após `75d0ba7` foi feita nesta continuação; nenhuma alteração em main/Windows e nenhum merge.


## 7. Estado confirmado após build #254 e lacuna de implementação

O HEAD validado ainda declara somente MainActivity e LocalAudioService no AndroidManifest.xml. ExternalDesktopController é Presentation baseada em ComposeView, observa lifecycle da Activity hospedeira e fecha a apresentação em ON_STOP. Isso continua sendo o bloqueio arquitetural principal para o requisito de manter o monitor ativo enquanto o usuário usa outros apps no telefone.

Próximo desenho de implementação, sem código privilegiado:
- ExternalDesktopActivity própria, exported=false, resizeableActivity=true e launchMode cuidadosamente definido para evitar instâncias duplicadas.
- API26+: verificar PackageManager.FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS, displayId válido/ativo e ActivityOptions.setLaunchDisplayId; tratar SecurityException/ActivityNotFoundException e OEMs que não permitam launch.
- API23–25 ou dispositivos sem capacidade: Presentation atual como fallback, com status honesto de limitação de lifecycle.
- Estado compartilhado por repository/StateFlow ou ViewModel apropriado; nunca compartilhar ComposeView/View/Window entre displays.
- Player continua exclusivamente no LocalAudioService MediaSessionService; ambas Activities usam MediaController. Hot-plug deve ser idempotente e não reiniciar a fila.
- Instrumentação: ActivityScenario separado, display secundário, host phone ON_STOP enquanto desktop Activity permanece, retorno do telefone, remoção/reconexão, sem duplicar Activity/MediaSession. Emulador é gate inicial; OEM real obrigatório.

Não implementar o launch antes de inventariar estado/callbacks hoje acoplados à MainActivity; mover apenas a fonte de estado, sem reescrever a interface nem quebrar funcionalidades.
