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

