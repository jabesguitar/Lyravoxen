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


## ATUALIZAÇÃO DE ENGENHARIA — lote Pedidos R1 — 13/12/2026
- Alteração de código commit `8d17413fc438db3299987e191481dfaced68d3ba`: `MainWindow.Requests.cs` agora calcula uma impressão digital do estado visível dos pedidos/workspaces/bloqueios/configuração. Se um refresh for disparado sem mudança nos dados apresentados, a janela mantém a árvore visual WPF existente e não executa `Children.Clear()`/recriação. O fingerprint final é recalculado depois que os cartões/workspaces são criados, evitando rebuild espúrio na primeira atualização seguinte.
- Commit complementar `72e189f1f5920cf3669a487dbf0a4a29b8a32bf7`: corrige o momento de persistir o fingerprint após criação dos cartões/workspaces.
- Objetivo desta entrega: eliminar reconstruções idênticas que provocavam flicker em refreshs repetidos. **Ainda não é uma atualização incremental por cartão**; quando os dados apresentados mudam, o método atual ainda reconstrói o painel inteiro. Próxima etapa é diff incremental por ID, preservando cartões/controles em mudanças parciais.
- CI Windows build run `49154303515` associado ao commit `72e189f` foi localizado como PENDING no último check. Nenhum job/artifact estava listado naquele instante. Não declarar compilação concluída nem distribuir build até SUCCESS e verificação de artefatos.
- As regressões de navegação/logo e o host vazio do Estúdio IA ainda não foram corrigidos. Não alterar outras telas enquanto isso.


### Correção complementar do lote Pedidos R1 — 13/12/2026
- Commit `5732dcb0031b5c46d64212c828ec94fb4dab49c5`: corrige a captura do fingerprint após o painel ser renderizado; o valor salvo agora inclui workspaces/cartões criados durante a renderização, evitando uma reconstrução desnecessária no refresh seguinte.
- CI do commit `8d17413`: run `49154260016`; testes Ubuntu, Windows, Cloud Worker e Playwright SUCCESS; job de build Windows ainda IN_PROGRESS no último polling.
- CI do HEAD `5732dcb`: run `49154506415`, status PENDING no último polling. Nenhum artefato disponível ainda. Não distribuir build anterior como se incluísse o commit mais recente.
- A reconciliação incremental por cartão, restauração visual de navegação/logo e implementação do Estúdio IA seguem pendentes. Não marcar o incidente como resolvido.


### Lote R1 — reconciliação de cartões por identidade — 13/12/2026
- Commit `ff4837dc2e5ebb5f333dff796071a6db8a101dda`: extrai a criação do cartão para `BuildRequestCard`, calcula fingerprint por pedido (inclui campos do pedido e estado do workspace/candidatas/estrofes) e mantém cache por ID. Pedidos sem alteração reutilizam a mesma instância WPF; somente o cartão cujo fingerprint mudou é reconstruído. Cartões removidos limpam cache e workspace. O cache é limpo ao fechar a janela.
- A proteção global de refresh idêntico permanece. A lista ordenada reanexa cartões existentes, mantendo o estado interno de inputs/expansores em cartões não alterados.
- CI associado: run `49155774269`, observado IN_PROGRESS; aguardar resultado completo antes de promover esta entrega.
- Fila de execução e critérios de liberação manual pré-registrados em `docs/FILA_DE_EXECUCAO_ENGENHARIA_PRINCIPAL_2026-12-13.md`.


## R4 — restauração da navegação e identidade visual Principal
- Commit de engenharia: `f5b150b6466f11e917ed2437b87410f1cd551436` (filho do T4 com compatibilidade de IDs preservada).
- A aba lateral Assistente IA agora inicializa o workspace sob demanda ao ser selecionada; o título recebe AutomationId para smoke test. Isso corrige o caminho em que a aba podia abrir vazia.
- A navegação reserva uma faixa inferior de 52 px para identidade visual; o logotipo original foi alinhado ao botão de tema, o playback bar foi elevado e o status de progresso Gemini ficou compacto. O arquivo do logotipo não foi substituído.
- FlaUI agora seleciona a aba Assistente IA, aguarda o workspace e verifica a separação entre a navegação e a faixa inferior.
- T4 primeira tentativa: run `49159740670` falhou somente no teste legado de identidade de âncoras lead após a adição do sufixo; correção em `e5cfe7e1748f22922b98649eb100eed2ad8efd26` restaura IDs antigos para lead e mantém sufixos backing/adlib. Nova tentativa T4: run `49159960305` em execução.
- Windows CPU model-load: run `49159740644` SUCCESS. Isso valida o runner Windows hospedado, não substitui teste no processador do usuário sem AVX2.
- R3: run `49158724155` SUCCESS. T2: run `49157816807` teve todos os gates de produto/build/smoke SUCCESS; falhou apenas o job opcional de avanço automático por HTTP 403 do GITHUB_TOKEN. Esse job foi removido; a sequência permanece pré-registrada na issue [#168](https://github.com/jabesguitar/Lyravoxen/issues/168) e o avanço da branch é feito pelo conector após cada run validado.
- **Gate manual:** não solicitar testes manuais até R4 compilar, publicar os três artefatos e passar no FlaUI. O roteiro está em `docs/ROTEIRO_TESTES_MANUAIS_PRINCIPAL_APOS_T4_2026-12-13.md`.
