# Continuidade Android — build #120 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `5903ebfd8ff0faafd769ac2f8f42fe51bee2a170`

## Resultado

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47026840870
- Run ID: `47026840870`
- Build: #120
- Resultado: success.
- Kotlin/recursos + JUnit: sucesso.
- assembleDebug: sucesso.
- Upload: sucesso.
- Artefato: `Lyravoxen-Android-APK-debug`
- Artifact ID: `15681562626`
- Tamanho: 12.806.025 bytes
- SHA-256: `08df808ef21877d96da346e8eeec779233da7686b832b106517ffb499faded50`
- Expira em: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47026840870/artifacts/15681562626

## Mudança principal

A Presentation externa deixou de usar somente o painel-resumo e passou a renderizar a interface completa existente do Lyravoxen, com o mesmo estado Compose da Activity principal.

Funções disponíveis na tela externa:
- Navegação Ao vivo, Letras, Próxima, Bíblia e Ajuda.
- Edição/cadastro/seleção de letras e blocos.
- Pesquisa e área Próxima.
- Bíblia e navegação de capítulos.
- Biblioteca, fila e controles de áudio.
- Controle remoto LAN.
- Tema claro/escuro.
- Botão para fechar/reabrir a área de trabalho externa.

A interface do monitor lê e altera os mesmos estados usados no telefone; o telefone pode continuar controlando a área externa. A navegação F1–F5 e PageUp/PageDown permanece suportada.

## Limites conhecidos

- #120 não inclui ainda o fornecimento explícito de `ViewTreeLifecycleOwner` e `ViewTreeSavedStateRegistryOwner` ao ComposeView da Presentation. A documentação Compose exige esses owners em hierarquias de View; por isso foi enviado o commit `1e173201` para tratar o ciclo de vida no #121.
- Não houve teste físico em HDMI/DP, docks, mouse, teclado, WebView, áudio ou hot-plug.
- CI verde comprova compilação/testes/empacotamento, não a experiência real no monitor.

## Próxima etapa

1. Validar #121 (owners lifecycle/saved state no ComposeView).
2. Validar #122 (política de atalhos teclado + JUnit).
3. Testar UI completa no monitor físico quando houver hardware.
4. Avaliar DisplayLink Direct 2.1.0 somente após esclarecer licença/custo de distribuição.
