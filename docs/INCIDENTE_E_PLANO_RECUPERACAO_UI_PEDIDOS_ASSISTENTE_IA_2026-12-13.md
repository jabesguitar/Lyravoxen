# INCIDENTE CRÍTICO E PLANO DE RECUPERAÇÃO — UI PRINCIPAL, ASSISTENTE IA E PEDIDOS
Data: 13/12/2026
Branch exclusiva: `feature/ai-sync-original-left`
Status: incidente registrado; diagnóstico inicial; correções ainda NÃO implementadas.

## 1. Objetivo imediato
Recuperar as regressões introduzidas durante a evolução da área de IA sem reiniciar o projeto, sem descartar funcionalidades já construídas e sem alterar telas que continuam funcionando. O repositório GitHub continua sendo a fonte de verdade. Este documento é o registro de retomada para a próxima conversa.

**Ordem prioritária do usuário:** não mexer no que está funcionando. Preservar o layout/área de trabalho que já foi aprovado. Não fazer reconstrução geral nem recomeçar do zero. Corrigir somente regressões comprovadas e implementar o Estúdio IA aprovado, sem substituir telas existentes.

## 2. Evidências recebidas do usuário em 13/12/2026
### 2.1 Capturas do aplicativo Windows
O usuário enviou capturas de Ao Vivo, Cadastro de Letras, Próxima Música, Bíblia, Biblioteca Offline e Assistente IA.
- Ao Vivo, Cadastro de Letras, Próxima Música, Bíblia e Biblioteca Offline exibiram conteúdo e abriram nas capturas.
- A área útil, a distribuição geral dos painéis e as proporções das telas foram consideradas boas pelo usuário e devem ser preservadas.
- O usuário relatou que os botões/abas laterais e a apresentação da logomarca/identidade visual não estão como eram antes.
- Ao selecionar **Assistente IA**, a área central aparece vazia/sem conteúdo funcional. O usuário esclareceu que essa aba deveria ser um ambiente com várias IAs/ferramentas, não uma página vazia.
- A regressão da aba lateral/instabilidade visual surgiu durante as alterações relacionadas à implementação da área de IA, segundo relato do usuário. Tratar isso como hipótese temporal importante e rastrear a introdução da regressão no histórico Git; não assumir causa sem comparação de commits.
- Não reconstruir as demais telas que aparecem funcionando.

### 2.2 Vídeo da aba Pedidos
O usuário anexou o vídeo `WhatsApp Video 2026-12-13 at 16.31.05.mp4` nesta conversa. Ele relata oscilação/tremulação na aba/janela Pedidos. O vídeo deve ser tratado como evidência de reprodução visual; não afirmar que foi arquivado no GitHub (não foi anexado ao repositório).

### 2.3 Relatório técnico do aplicativo
O usuário anexou `Texto colado(20261213-192635).txt`, relatório gerado em 13/12/2026 16:26:04. Achados literais:
- Windows 10 build 19045, x64, 4 núcleos, AVX2 indisponível.
- 00:06:15 e novamente às 15:19:28, 16:23:32: falha ao carregar configuração Holyrics; `System.Text.Json.JsonException`, primeiro byte `0x01`, em `HolyricsClient.Load()`, linha 413. O log registra repetição do erro. Investigar formato/criptografia/leitura do arquivo antes de alterar ou sobrescrever configurações. Não apagar dados nem exigir novo cadastro sem plano seguro de recuperação.
- 00:06:35: Whisper nativo falhou ao carregar biblioteca; o relatório diz que a DLL existe, mas o Windows recusou carregá-la. AVX2 indisponível. Verificar dependências/runtime/variante CPU e fallback; não presumir que AVX2 seja a única causa.
- Diagnóstico indica catálogo LRCLIB OK, sonda YouTube OK, modelo de voz já baixado, 1 microfone dedicado e 1 monitor.
- Na amostra das 00:06:36: faixa `Sangue cor de purpura Voz da Verdade — Silas Analla`, estado player 5, reprodução pretendida False, posição 00:00, 0 frases temporizadas, sem failover, sem cópia offline correspondente.
- Às 15:16:07: pedidos pela internet: 4 músicas de 3 mensagens. Identificação de metadados registrada para `Eu Cuido de Ti — Canção e Louvor` e `LEIA A BÍBLIA — 3PALAVRINHAS`.
- Às 16:26:04: nenhuma faixa carregada no snapshot final.
- O relatório completo permanece no anexo da conversa; este resumo não substitui o arquivo original.

## 3. Diagnóstico inicial do código — evidências, não conclusões finais
Branch examinada: `feature/ai-sync-original-left`.
### 3.1 Janela Pedidos — provável origem da tremulação
Arquivo: `src/Lyravoxen.Desktop/MainWindow.Requests.cs`.
- `Requests_Click` cria a janela e mantém referências a `_requestsWindow`, `_requestsScrollViewer`, `_requestsPanel`.
- `RefreshRequestsWindow()` agenda atualização e chama `RebuildRequestsWindowContent()`.
- `RebuildRequestsWindowContent()` começa com `_requestsPanel.Children.Clear()` e reconstrói toda a interface/cartões.
- Essa reconstrução destrutiva pode explicar piscadas, perda momentânea de controles/foco e sensação de tremulação quando o refresh é disparado. Confirmar reproduzindo o vídeo e rastreando a frequência/gatilhos de refresh.
- Correção pretendida: atualização incremental/diff por ID do pedido, preservando cartões e controles existentes, estado expandido, foco, seleção, posição de rolagem e campos editáveis. Atualizar somente cartões cujo conteúdo mudou; adicionar/remover somente os necessários. Evitar `Children.Clear()` no caminho normal de refresh. Não remover recursos da aba.
- Preservar integralmente funcionalidades atuais de Pedidos: internet, rede local, WhatsApp/colar/importar conversa, QR/link, bloqueio de IP, identificação de metadados, busca/preparação de letras, baixar offline, preparar próxima, abrir link e descartar.

### 3.2 Assistente IA / Estúdio IA — conteúdo ausente
Arquivo: `src/Lyravoxen/MainWindow.xaml` (confirmar caminho exato no projeto; caminho anteriormente consultado foi `src/Lyravoxen.Desktop/MainWindow.xaml`).
- A inspeção anterior localizou `AiWorkspaceTab` e `AiWorkspaceHost` no XAML. O host aparenta estar sem conteúdo declarado.
- Há integração separada de preparação automática em `src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs`, com coordenador `AiPreparationCoordinator`; isso não equivale ao Estúdio IA visual.
- **Não concluir ainda** que o host vazio é a causa completa: rastrear todos os arquivos, inicialização, eventos de seleção, criação dinâmica de conteúdo, feature flags e exceções de carregamento. Verificar se o conteúdo é inserido em runtime e por que não aparece na instalação do usuário.
- Requisito aprovado existente em `docs/AI_RELIABILITY_AND_STUDIO_ROADMAP.md`: workspace independente, área central grande de pesquisa/conversa/visualização; navegação para IA Musical, Pesquisa Inteligente, Imagens, Vídeos/Animação, Projetos/Histórico e Motores/Modelos/Atualizações; prompt, referências, fila, progresso, prévia e exportação. Pesquisa e ferramentas devem executar ações reais; não apresentar mock/simulação como recurso funcional.
- Gemini e YouTube foram conectados com sucesso pelo usuário na janela de credenciais: YouTube Data API v3 confirmou a chave; Gemini confirmou conexão e disponibilidade do modelo `gemini-3.8-flash`. Isso confirma conexão/modelo, não comprova geração real, análise musical ou sincronização acústica.

### 3.3 Navegação lateral, botões e logomarca
- O usuário afirma que a barra lateral e a logo eram diferentes e funcionavam bem antes das mudanças da área IA.
- Capturas atuais mostram o menu lateral e o conteúdo das outras telas; o usuário aprovou o espaço/proporções, mas não a apresentação dos botões/abas laterais e da logomarca.
- Não escolher visual novo por gosto do desenvolvedor. Encontrar a última versão aprovada no histórico Git, comparar XAML, assets, estilos, dimensões, cabeçalhos e navegação antes/depois da introdução do Estúdio IA.
- Identificar commits que tocaram em `MainWindow.xaml`, estilos globais, `TabControl`, `TabItem`, assets/logo e código de navegação. Produzir tabela de regressões com commit de origem e evidência.
- Restaurar seletivamente os estilos/recursos originais aprovados, mantendo dimensões e distribuição de painéis atuais que o usuário aprovou. Não fazer checkout completo de branch antiga nem reverter alterações de produto não relacionadas.

### 3.4 Holyrics e Whisper
- Holyrics: investigar por que `HolyricsClient.Load()` tenta desserializar como JSON conteúdo cujo primeiro byte é 0x01. Verificar o método de gravação, DPAPI/criptografia, migração e leitura; manter compatibilidade com arquivos antigos; implementar backup e recuperação sem perda de host/porta/token. Nunca logar token/segredo.
- Whisper: testar matriz de arquitetura x64, dependências transitivas/runtime VC++, variante de CPU compatível sem AVX2 e fallback gerenciado/alternativo. A presença da DLL não prova carregamento. Não bloquear o restante do app se Whisper falhar.
- São frentes distintas da regressão de UI; não usar esses erros como justificativa para redesenhar telas.

## 4. Restrições obrigatórias
1. Trabalhar somente em `feature/ai-sync-original-left`.
2. Não alterar `main`; não fazer merge.
3. Não alterar `feature/ai-sync-equipe-right`, layout Equipe, Android/APK/DeX.
4. Não fazer reescrita geral nem reiniciar o projeto.
5. Não alterar telas que continuam funcionando, exceto correção pontual necessária e comprovada.
6. Preservar área de trabalho, proporções e distribuição aprovadas pelo usuário.
7. Preservar recursos da aba Pedidos e dados locais.
8. Não substituir logomarca por uma nova sem aprovação.
9. Não declarar recursos funcionais com base em placeholders, mocks, testes estáticos ou compilação.
10. Não declarar sincronização acústica validada sem gravações autorizadas e conferência humana independente.
11. Não apagar arquivos/configurações do usuário. Antes de migração de configuração, backup e caminho de reversão.
12. Toda mudança deve ter escopo pequeno, commits claros, CI e registro em documentação.

## 5. Plano de execução — sem reiniciar o projeto
### Fase 0 — proteger e localizar a regressão (primeiro)
- Confirmar HEAD da branch e registrar SHA base.
- Examinar histórico Git/commits anteriores à regressão; identificar última versão comprovadamente boa da navegação, logo e janela Pedidos.
- Comparar diffs dos arquivos XAML, estilos, assets e handlers. Não usar branch de backup inteira como substituição.
- Criar baseline visual/testes de navegação para as seis abas.
- Não alterar código até localizar os commits/linhas que causaram a regressão.

### Fase 1 — corrigir Pedidos
- Criar teste/reprodução para atualização repetida com vários pedidos e expansão de cartões.
- Implementar atualização incremental sem apagar e recriar todo o painel.
- Garantir que o refresh preserve rolagem, foco, campos, estado expandido e identidade dos cartões.
- Validar recebimento em nuvem, atualização manual/automática, importação WhatsApp e ações existentes.
- Usar o vídeo anexado na conversa como evidência; solicitar nova gravação ao usuário somente se a reprodução automatizada e o vídeo não forem suficientes.

### Fase 2 — restaurar navegação e identidade
- Restaurar apenas os estilos e assets originais comprovados pelo histórico.
- Corrigir largura/altura/corte de rótulos e ícones com as dimensões de tela observadas.
- Manter o espaço central/painéis aprovados.
- Comparar capturas antes/depois e testar troca repetida entre Ao Vivo, Cadastro, Próxima Música, Bíblia, Biblioteca Offline e Assistente IA.

### Fase 3 — completar Estúdio IA
- Corrigir o ciclo de vida do host e o carregamento de conteúdo.
- Implementar navegação e módulos previstos no documento de requisitos, em etapas pequenas.
- Integrar primeiro capacidades existentes e comprovadas (Gemini quando geração funcionar, YouTube search, preparação de letras, histórico/projetos); declarar explicitamente o que depende de motores externos/locais ainda não instalados.
- Mostrar estados reais: disponível, requer configuração, em fila, processando, concluído, falhou/não suportado. Progresso real; cancelamento quando possível.
- Não criar botões sem ação nem resultados falsos.
- Não misturar botão IA do Ao Vivo (verificador da sessão de playback) com a aba Estúdio IA (workspace de várias ferramentas).

### Fase 4 — corrigir persistência Holyrics e compatibilidade Whisper
- Fazer backup automatizado e teste de migração/reversão da configuração Holyrics.
- Corrigir formato/criptografia com testes de arquivo legado e atual.
- Testar Whisper em CPU sem AVX2; fallback não pode bloquear o app.

### Fase 5 — validação e entrega
- Compilar e rodar CI completo na branch exclusiva.
- Testar instalação Portable limpa sem remover a instalação antiga nem dados.
- Testar as seis abas, janela Pedidos com refresh repetido, logo, navegação, credenciais Gemini/YouTube, persistência e integração Holyrics.
- Testes de UI automatizados devem verificar conteúdo não vazio e ausência de regressão; capturas visuais comparáveis.
- Só marcar fase como concluída com evidência. CI verde sozinho não prova qualidade visual ou comportamento real.
- Entregar Portable/instalador e lista explícita do que foi corrigido, testado e ainda pendente.

## 6. Critérios de aceite bloqueantes
- A aba Pedidos não pisca/recria toda a interface ao atualizar; nenhum pedido, edição, expansão, foco ou posição de rolagem é perdido.
- Botões laterais, rótulos e logo recuperam a identidade visual anterior aprovada; proporções do espaço central permanecem como o usuário aprovou.
- Assistente IA não fica vazia; módulos exibidos têm função real ou estado honesto de indisponibilidade/configuração.
- Ao Vivo, Cadastro de Letras, Próxima Música, Bíblia e Biblioteca Offline continuam abrindo e funcionando como antes.
- Configuração Holyrics sobrevive reinício sem perder credenciais e sem JsonException.
- App abre em CPU sem AVX2; Whisper falhar não bloqueia o restante.
- Nenhuma alteração em main/Equipe/Android.
- Sem evidência real, não avançar métricas funcionais nem declarar sincronização acústica concluída.

## 7. Estado atual e próximo passo exato
- Última build distribuída/testada pelo usuário: Windows #4019, commit de código `6e34e10ccc9fb7978b179c09db4d6eaa3545013e`, CI SUCCESS 6/6; artefatos no run `49150174788`. Essa build validou correções Gemini/YouTube, não as correções de layout/Pedidos/Estúdio IA.
- Usuário confirmou conexão YouTube e Gemini na interface. Ainda falta teste de geração real de texto.
- O usuário relatou que a aba Assistente IA fica vazia e que navegação/logo regrediram; enviou capturas e vídeo de Pedidos.
- Relatório técnico de 13/12 contém erro Holyrics 0x01, falha Whisper sem AVX2 e estados de pedidos/reprodução descritos acima.
- **Próxima ação da próxima sessão:** continuar desta investigação, sem pedir ao usuário para repetir testes; localizar o primeiro commit que introduziu as regressões via histórico Git, registrar SHA base e fazer o primeiro lote completo focado na janela Pedidos (refresh incremental) somente após confirmar a causa. Em paralelo, mapear os diffs de XAML/assets que alteraram a navegação/logo. Não começar pelo redesign do Estúdio IA nem tocar em telas estáveis.
- Nenhuma correção descrita neste documento deve ser considerada implementada ainda. Este arquivo é um plano de recuperação, não uma declaração de entrega.


## 8. Execução iniciada — lote Pedidos R1 — 13/12/2026
- Commit `8d17413fc438db3299987e191481dfaced68d3ba`: adiciona impressão digital determinística do estado exibido (pedidos, status/candidatas de preparação por pedido, bloqueios e configurações de recebimento). Refresh sem alteração visível retorna sem limpar/recriar a árvore WPF. Isso evita rebuilds repetidos disparados por eventos de status/refresh sem mudança.
- Commit `72e189f1f5920cf3669a487dbf0a4a29b8a32bf7`: assegura que o fingerprint persistido reflita o estado após os cartões e workspaces terem sido criados.
- Limitação declarada: mudança de dados visíveis ainda aciona o rebuild geral existente. Não considerar resolvida toda a tremulação nem aceitar como correção final; falta reconciliação incremental por ID de cartão e validação visual com o vídeo.
- CI Windows build: run `49154303515`, associado a `72e189f`, observado como PENDING; ainda sem jobs/artifacts visíveis no último polling. Aguardar SUCCESS e baixar/validar artefatos antes de orientar teste do usuário.
- Nenhuma mudança foi feita em `main`, Equipe ou Android/APK/DeX.
- Próximo lote completo: converter a renderização de Pedidos para reconciliação incremental por ID, manter instâncias de cartão e inputs durante mudanças em outros pedidos; acrescentar testes de refresh repetido, inserção/remoção/atualização e preservação de scroll/foco/expansão. Em seguida atacar regressão da barra lateral/logo e implementar conteúdo real do Estúdio IA, cada etapa com CI e comparação visual.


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
