# RETOMADA URGENTE — LYRAVOXEN — 13/12/2026
Branch única: `feature/ai-sync-original-left`
Documento completo: [INCIDENTE_E_PLANO_RECUPERACAO_UI_PEDIDOS_ASSISTENTE_IA_2026-12-13.md](docs/INCIDENTE_E_PLANO_RECUPERACAO_UI_PEDIDOS_ASSISTENTE_IA_2026-12-13.md)

## Ordem do usuário
Não recomeçar o projeto. Não mexer no que funciona. Preservar a área útil/proporções atuais aprovadas. Recuperar regressões de navegação lateral, logo e aba Pedidos; implementar o Estúdio IA que está vazio. O usuário está atrasado e exige execução objetiva, sem repetir etapas nem pedir novamente testes já realizados.

## Evidências 13/12
- Capturas: Ao Vivo, Cadastro de Letras, Próxima Música, Bíblia e Biblioteca Offline abrem; preservar essas telas.
- Assistente IA selecionada fica com área central vazia. Era para ser um workspace com várias IAs.
- Usuário relata botões/abas laterais e logomarca diferentes da versão anterior aprovada.
- Vídeo anexado na conversa: `WhatsApp Video 2026-12-13 at 16.31.05.mp4`; relata tremulação/oscilação na janela Pedidos.
- Relatório anexado: `Texto colado(20261213-192635).txt`. Holyrics.Load falha com JsonException no byte 0x01; Whisper nativo não carrega, CPU sem AVX2; catálogo LRCLIB e sonda YouTube OK; 4 músicas em 3 mensagens de pedidos às 15:16; uma amostra de playback com 0 frases temporizadas.

## Achado de código já localizado
- `src/Lyravoxen.Desktop/MainWindow.Requests.cs`: `RefreshRequestsWindow()` chama `RebuildRequestsWindowContent()`; esta executa `_requestsPanel.Children.Clear()` e reconstrói a interface inteira. Forte suspeita para tremulação; confirmar no histórico/vídeo e corrigir com atualização incremental por ID, preservando foco, scroll, expansão e campos.
- `src/Lyravoxen.Desktop/MainWindow.xaml`: `AiWorkspaceTab` / `AiWorkspaceHost` localizados. O host aparenta vazio no XAML; ainda rastrear preenchimento dinâmico, ciclo de vida, eventos, feature flags e exceções antes de concluir causa.
- `src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs`: coordenador de preparação de letras; não é a implementação visual do Estúdio IA.
- Requisitos aprovados em `docs/AI_RELIABILITY_AND_STUDIO_ROADMAP.md`.

## Próxima ação obrigatória
1. Registrar SHA base da branch e examinar histórico Git para localizar primeiro commit que alterou XAML, estilos, assets/logo e refresh Pedidos.
2. Corrigir Pedidos por atualização incremental sem apagar/recriar cartões.
3. Restaurar seletivamente botões laterais/logo aprovados a partir de evidência Git, sem checkout geral e sem mudar proporções.
4. Corrigir carregamento do Estúdio IA e implementar workspace real por módulos.
5. Investigar Holyrics/Whisper em trilhas separadas.
6. CI e validação visual/funcional; não declarar correção só porque compilou.

## Proibições e preservação
- Não alterar `main`, não fazer merge.
- Não alterar `feature/ai-sync-equipe-right`, layout Equipe ou Android/APK/DeX.
- Não reconstruir o projeto do zero, não refazer telas estáveis, não trocar a logo por outra sem aprovação.
- Não apagar configuração/dados; backup antes de migração.
- Não chamar mocks/testes estáticos/CI de sincronização acústica real.

## Última build e testes de API
- Windows #4019, código `6e34e10ccc9fb7978b179c09db4d6eaa3545013e`, SUCCESS; run `49150174788`.
- Usuário confirmou visualmente YouTube Data API v3 e conexão Gemini/modelo `gemini-3.8-flash`. Isso não comprova geração real nem sincronização.
- #4019 não inclui as correções futuras deste incidente.
