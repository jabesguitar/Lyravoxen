# Continuidade Android — build #109 e robustez da tela externa

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Escopo: somente Android. Windows e `main` não foram alterados.

## Resultado da build #109 — APROVADA

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47025432589
- Run ID: `47025432589`
- Commit: `355cdb79087ea34c33a8b4c342fd3acd67e6b324`
- Resultado: success.
- Kotlin/recursos + testes JUnit: sucesso.
- `:app:assembleDebug`: sucesso.
- Upload: sucesso.
- Artifact: `Lyravoxen-Android-APK-debug`
- Artifact ID: `15680343771`
- Tamanho: 12.785.630 bytes
- SHA-256: `ce61154d7d33e07177cd05b20ab34af3fdda5eb55af0e5f7afb75544ad1da0aa`
- Expira: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47025432589/artifacts/15680343771

### Implementação incluída
- `DesktopPresentation.onStop()` notifica o controlador.
- Se o Android encerrar a janela por mudança de estado/eligibilidade, o controlador limpa referência antiga e tenta recuperar a Presentation.
- Se o usuário fechar manualmente, `manuallyHidden` impede reabertura automática.
- A build confirma compilação/testes/empacotamento, não reconexão física em HDMI ou DisplayLink.

## Mudanças posteriores no HEAD (validação em andamento)

### Seleção de monitor e políticas
- `e9c12ec`: escolhe o primeiro display elegível na ordem de preferência do Android, conforme contrato oficial de `DisplayManager.getDisplays(category)`.
- `01edb39`, `991cfc0`, `1c0fb81`: extraem políticas puras para seleção e recuperação e adicionam JUnit para ordem, display inválido/desligado, ausência de display, recuperação inesperada e fechamento manual.
- Builds #110 e #111 canceladas antes de completar a validação; #112 cancelada quando ainda pendente. Não são falhas de código.

### Pipeline
- `809bc74`: grupo de concorrência agora usa `github.run_id`. A configuração por branch/ref permitia somente uma execução pendente por grupo e novos pushes podiam substituir validações pendentes.
- Run #114 (ID `47025561328`) valida essa mudança.

### Entrada por teclado
- `a86d95c`: ComposeView da Presentation fica focalizável e solicita foco inicial para melhorar navegação por teclado físico.
- Run #115 (ID `47025667986`) em validação.

### Contexto correto de Presentation e desktop Android
- `b538483`: Presentation recebe contexto de aplicação e usa `ComposeView(this@DesktopPresentation)`, aproveitando o contexto de janela/display criado internamente pelo Android para recursos/densidade corretos.
- O seletor passa a excluir o display que já hospeda a Activity. Em Android 11+ usa `Context.display`; em versões anteriores usa `WindowManager.defaultDisplay` como fallback.
- Adicionado teste para nunca selecionar o mesmo display que já hospeda a Activity.
- Objetivo: funcionar também quando o Lyravoxen for executado dentro da sessão desktop do Android 16, evitando tentar abrir uma Presentation sobre a própria janela.
- Run #116 (ID `47025738711`) em validação.

### Diagnóstico USB DisplayLink
- `2c04833`: relatório identifica dispositivos USB potencialmente DisplayLink por VID `0x17E9` ou nome do fabricante/produto. O relatório avisa expressamente que a identificação é apenas indicativa e não comprova driver ativo nem vídeo.
- Corrigida proteção para não dividir por densidade zero ao calcular dp.
- Criados testes para VID/nome e dispositivos USB não relacionados.
- Run #117 (ID `47025857342`) em validação.

## Pesquisa tecnológica

Consultar `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`:
- USB-C DP Alt Mode é a rota física principal, quando o modelo/variante oferece vídeo.
- Android 16 QPR3 connected display é complementar em dispositivos compatíveis; a Activity precisa ser adaptável a janelas e monitores.
- DisplayLink Presenter é espelhamento; não deve ser confundido com desktop independente.
- DisplayLink Direct SDK tem core proprietário e suporte Android USB não-rooted ainda indisponível na documentação consultada.
- MHL/SlimPort/MyDP apenas para aparelhos legados explicitamente compatíveis.
- Rede/Miracast/TV Box ficam como contingência.

## Estado confirmado e limites

- Build #108 e #109 aprovadas.
- Controlador Presentation implementa criação, atualização, eventos de display e recuperação de `onStop()`.
- Diagnóstico de hardware coleta modelo, versão, USB Host, dispositivos USB e displays; a classificação de DisplayLink é apenas indicativa.
- A seleção de display e recuperação possuem políticas JUnit no HEAD, mas aguardam build final do HEAD.
- Teclado/mouse ainda exigem validação física. F1–F5, PageUp/PageDown, Ctrl+setas e teclas multimídia já existem; o foco inicial foi melhorado.
- Não há homologação física em qualquer modelo, cabo, dock, monitor ou DisplayLink.
- O projeto Android ainda não tem paridade funcional total com Windows; não declarar concluído.

## Próximas ações

1. Confirmar resultados de #113, #114, #115, #116 e #117; obter logs se qualquer compilação/teste falhar.
2. Gerar e aprovar APK do HEAD mais recente após a correção de contexto/seleção e testes USB.
3. Auditar navegação por mouse/teclado, foco, scroll e clique direito no desktop Compose.
4. Testar ciclo de vida/hot-plug em emulador ou harness quando possível; hardware real continua necessário para validar transporte de vídeo.
5. Preparar matriz de compatibilidade por modelo/variante com fontes oficiais, distinguindo documentado, detectado e testado fisicamente.
6. Evoluir áudio/fila, letras/sincronização, Bíblia e offline, sempre preservando funções que já passaram.
7. Manter Windows e `main` intocados.

## Retomada

Ler este arquivo, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/ANDROID_IMPLEMENTATION_LOG.md` e `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`. Consultar branch HEAD e Actions antes de alterar arquivos.



## Correção de pesquisa — DisplayLink Direct 2.1.0

A avaliação anterior sobre falta de suporte Android USB não-rooted foi supersedida pela documentação oficial da versão 2.1.0 publicada em 16/11/2026. A versão atual suporta app Android de produção sem root usando `UsbManager`/JNI/libusb e envio direto de frames ao adaptador DisplayLink. Isso cria uma rota real para desktop próprio sem DP Alt Mode, mas requer ARM64, USB Host/OTG, hardware DisplayLink genuíno, implementação de render/input e confirmação da licença proprietária antes de distribuir os binários. Ver `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md` e `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`.
