# Proposta de reorganização do Controle Remoto — 01/12/2026

**Status:** PRÉVIA APRESENTADA — aguardando aprovação do usuário.  
**Nenhum código do controle remoto foi alterado nesta etapa.**

## Base protegida
- Repositório: `jabesguitar/Lyravoxen`.
- Branch de trabalho: `feature/lyrics-structure-fast-sync`.
- HEAD analisado: `016f8dda61b6a7679a89fea8f45312d1eb99d163`.
- CI de referência: Windows build #1453 SUCCESS — https://github.com/jabesguitar/Lyravoxen/actions/runs/46776093266.
- Backup pré-layout: `backup/pre-remote-control-layout-2026-12-01-016f8dda`.
- Artefatos da base #1453: portátil ID `15553319272`, pacote Windows x64 ID `15553977464`, instalador ID `15554022628`.

## Solicitação do usuário
1. Reduzir o cabeçalho do controle; retirar a linha secundária “CONTROLE REMOTO” e deixar somente a marca Lyravoxen pequena/em relevo.
2. Manter Bíblia, Ao Vivo, Letras e Ajuda em uma única barra horizontal no topo de TODAS as abas.
3. QR dos pedidos online apenas na aba Bíblia.
4. Evitar rolagem longa da página principal: usar subabas internas para as funções secundárias.
5. Bíblia: preservar o layout atual e acrescentar uma prévia do conteúdo atual/selecionado que será projetado.
6. Ao Vivo: a tela inicial deve ficar até os controles principais de player; abaixo, funções secundárias em subabas; diminuir botões grandes.
7. Letras: a tela “Preparar” deve conter pesquisa, fontes externas, área de colagem e gerar blocos; demais controles em subabas.
8. Nos cartões de projeção, exibir apenas número do bloco e letra. Remover da visualização móvel “Parte/Verso/ocorrência” e metadados de tempo, revisão/baixa confiança. Dados internos de sincronização continuam preservados.
9. Ajuda está aprovada; manter conteúdo, adaptando somente a navegação comum e, se necessário, explicar a nova localização das funções.
10. Remover botões apenas se comprovadamente inutilizados; não alterar comandos que já funcionam.

## Auditoria do código atual
Arquivo principal da página móvel: `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`.
- Cabeçalho atual ocupa altura com marca e subtítulo “CONTROLE REMOTO”.
- Quatro botões de abas principais existem, mas a regra CSS `.tabs` usa três colunas; por isso Ajuda cai para a segunda linha.
- O botão QR está fora dos contêineres de abas e por isso aparece em todas.
- Bíblia, Ao Vivo, Letras e Ajuda são blocos separados; Ao Vivo e Letras acumulam muitas seções verticais.
- A página de letras monta cartões com `item.section + item.text` e acrescenta `item.time + item.status`; essa é a origem dos rótulos e status que poluem a projeção no celular.
- O JSON de letras já fornece `index`, `section`, `text`, `time`, `status`, `marked` e `selected`. A visualização pode ocultar campos sem apagar os dados.
- `BuildLiveJson()` informa estado musical, próxima música, pedidos, fila e áudio, mas atualmente não inclui campos da prévia bíblica.
- A interface WPF já possui `BiblePreviewReferenceText`, `BiblePreviewVerseText`, `BiblePreviewVersionText` e `BibleProjectionStateText`; estes podem alimentar um objeto `biblePreview` adicionado ao JSON existente, sem criar um novo comando de projeção.
- Auditoria estática: 68 botões HTML; todos têm `onclick` ou `id` para ligação JavaScript. Não foi encontrado botão comprovadamente sem ação. A proposta move/reorganiza; não remove ações por suposição.

## Prévia visual proposta
Seis telas de prévia foram geradas nesta conversa:
- Bíblia: pesquisa, QR exclusivo da aba, projeção/limpeza, navegação de versículo/capítulo e prévia ampliada.
- Ao Vivo: “No telão agora”, anterior/próxima frase, limpar telão e player; subabas Próxima, Pedidos, Fila, Biblioteca e Mais.
- Letras — Preparar: LRCLIB, busca externa, colagem e gerar blocos.
- Letras — Blocos: grade 2×2, quatro cartões por página; cada cartão contém somente número e texto da letra; paginação e Sair da projeção.
- Letras — Sincronizar: automático/manual, marcar início, salvar/descartar, repetir e mover.
- Ajuda: conteúdo atual preservado, com cabeçalho e barra principais compartilhados.

## Plano de implementação (somente após aprovação)
### Navegação comum
- Reduzir o cabeçalho, mantendo marca, selo Rede Local e alternância de tema.
- Corrigir a grade de navegação para quatro colunas e validar em largura estreita.
- Mover o botão QR para dentro de `p-bible`; manter `showQr()` e endpoint `/qr.png`.
- Preservar o rodapé de status/próxima música/pedidos em formato compacto e fixo.

### Bíblia
- Manter controles e comandos atuais (`ref`, `clear`, `prev`, `next`, `chprev`, `chnext`).
- Acrescentar no `livejson` um objeto `biblePreview` com referência, texto de prévia, versão/fonte e estado de seleção/projeção; atualizar a tela ao consultar o estado.
- Identificar claramente prévia local versus saída Holyrics; não prometer que a tradução local é idêntica à versão instalada no Holyrics.

### Ao Vivo
- Tela principal: prévia atual, frases anterior/próxima, limpar telão, voltar ao automático quando aplicável, seek relativo `-10 s/+10 s`, volume `-/Mudo/+`, pausar/continuar e encerrar.
- Subabas internas: `Próxima`, `Pedidos`, `Fila`, `Biblioteca`, `Mais`.
- Mover para subabas, sem alterar comandos existentes: URL do YouTube, próxima música, verificar/confirmar/rejeitar letra, tocar próxima/avanço automático, fila, pedidos/preparar/offline, busca/últimas músicas, áudio do PC, marcação por toque/estimativa e ferramentas auxiliares.
- Listas longas devem usar paginação/recorte interno, sem alongar a página principal.

### Letras
- Subabas: `Preparar`, `Blocos`, `Sincronizar`.
- Preparar: manter LRCLIB, fontes externas, caixa de colagem e gerar blocos.
- Blocos: mostrar quatro cartões por página (2×2), com número e texto apenas; ocultar no cartão mobile etiqueta de seção/ocorrência, tempo e confiança/status. Não apagar `section`, `time`, `status`, cues nem metadados do C#/JSON.
- Ao tocar num cartão, continuar enviando o índice original para `lyricsproject`, não o índice visual da página.
- Manter Sair da projeção, Anterior/Próximo e paginação.
- Sincronizar: automático/manual, marcar início, salvar/descartar, repetir, mover acima/abaixo. Respeitar o bloqueio `synchronized` já existente: letra sincronizada salva continua somente projeção.
- Não modificar APIs/comandos remotos: `lyricsstate`, `lyricsbuild`, `lyricssearch`, `lyricsuse`, `lyricspaste`, `lyricsproject`, `lyricsclear`, `lyricsmark`, `lyricsstep`, `lyricsmode`, `lyricssave`, `lyricsdiscard`, `lyricsrepeat`, `lyricsmove`.

### Ajuda e aparência
- Preservar os tópicos e orientações atuais. Ajustar somente localização/menção das subabas, se necessário.
- Preservar paleta navy/ciano, cartões arredondados, tipografia e modo claro/escuro.
- A página principal não deve alongar verticalmente. A grade de letras usa paginação para evitar rolagem dos cartões.

## Testes previstos
- Playwright: quatro abas principais permanecem em uma única linha em larguras mobile relevantes.
- QR aparece na Bíblia e não aparece em Ao Vivo, Letras ou Ajuda.
- Subabas alternam conteúdo sem duplicar controles nem perder seleção.
- Bíblia atualiza a prévia a partir do JSON e identifica a fonte/versão local corretamente.
- Ao Vivo: cada controle ainda envia o comando original; player e projeção mantêm o comportamento existente.
- Letras: cards não exibem seção, ocorrência, tempo ou status; somente número e texto. Paginação apresenta quatro cartões e envia o índice global correto para `lyricsproject`.
- Letras: automático/manual, marcar, salvar, descartar, repetir/mover, sair da projeção continuam chamando os comandos esperados.
- Faixa sincronizada salva mantém edição/busca bloqueadas e projeção ativa.
- Ajuda mantém o conteúdo atual.
- Rodar `phone.test.mjs`, Worker/forms, Help coverage, C# static, build WPF, timeline e gerar Portable/instalador. Não mesclar em `main`.

## Estado e próxima ação
- [x] Prints do usuário analisados.
- [x] Código da página, comandos remotos, JSON e testes Playwright auditados.
- [x] Confirmada a causa da quebra de linha da Ajuda (CSS 3 colunas para 4 botões).
- [x] Confirmado QR global fora das abas e ausência de botão comprovadamente inerte.
- [x] Prévia visual de seis telas produzida.
- [x] Backup pré-layout criado.
- [ ] **Aguardando aprovação do usuário da prévia e do plano.**
- [ ] Implementar somente após aprovação, seguindo a prévia aprovada.
- [ ] Rodar testes/CI e atualizar memória/retomada com resultado.
- [ ] Teste manual do usuário no celular, mantendo áudio, projeção, fila e Holyrics intocados.

**Não começar a implementação até o usuário aprovar a prévia.**

## PRÉVIA FINAL REFINADA — 01/12/2026

- **Cabeçalho:** mostrar apenas “Lyravoxen”; remover o subtítulo “CONTROLE REMOTO”; preservar o selo “REDE LOCAL”.
- **Bíblia:** reduzir levemente a área geral; manter pesquisa, seletores de livro/capítulo/versículo, Projetar, Limpar telão e prévia. Botões Versículo anterior/próximo lado a lado na primeira linha; Capítulo anterior/próximo lado a lado abaixo.
- **Ao Vivo:** aumentar “No telão agora”; compactar e aproximar os botões, mantendo frase anterior/próxima, limpar telão, seek ±10 s, pausar/continuar e volume; funções secundárias em “Mais opções”.
- **Letras e Ajuda:** permanecem conforme a proposta anterior, sem novas alterações.
- **Mockup estático final:** `/mnt/data/a_high_detail_ui_mockup_two_modern_black_android.png`.
- A imagem é uma prévia estática, não captura nem implementação do aplicativo.
- Nenhum código do controle remoto foi alterado. A implementação aguarda aprovação explícita do usuário.
- **Próxima ação:** após aprovação, implementar somente o layout aprovado em `RemoteControlServer.cs`, preservando os contratos de comandos/JSON, player, áudio, projeção, sincronização, fila, pedidos, PIN e integração Holyrics. Atualizar Help se a localização das funções mudar e rodar os testes/CI antes de gerar Portable/instalador.

---

## 02/12/2026 — Aprovação explícita e pré-registro da implementação

- **Decisão do usuário:** a prévia refinada do controle remoto está aprovada; implementar conforme ela. O usuário pediu conferir a execução #1462 e continuar do estado atual, sem reiniciar o trabalho.
- **Auditoria #1462:** workflow run `46799814584`, commit `473771e`; falha na etapa `Check project continuity protocol` porque `RETOMADA_ATUAL.md` não continha o marcador `Objetivo ativo`. As etapas seguintes foram ignoradas e o job `build` ficou `skipped`. Não houve compilação Windows nesta execução.
- **Arquivos do commit #1462:** somente este histórico temático foi alterado; `RemoteControlServer.cs` permaneceu com a interface antiga.
- **Evidência da interface ainda não implementada no HEAD-base:** cabeçalho ainda mostra “CONTROLE REMOTO”; quatro abas usam CSS de três colunas; QR global fora de `p-bible`; Bíblia sem cartão de prévia; Ao Vivo e Letras continuam em sequência vertical; cartões incluem seção/ocorrência, tempo e estado.
- **Backup antes do código:** criada a branch `backup/pre-remote-layout-implementation-2026-12-02-473771e`, sobre o HEAD-base `473771e`.
- **Escopo aprovado:** cabeçalho compacto; quatro abas numa linha; QR exclusivo da Bíblia; prévia bíblica; Bíblia compacta com versículo anterior/próximo e capítulo anterior/próximo em linhas separadas; Ao Vivo com área atual maior e subabas para Próxima/Pedidos/Fila/Biblioteca/Mais; Letras com Preparar/Blocos/Sincronizar; cartões somente com número e texto; Ajuda com a navegação atualizada.
- **Preservação:** não remover botões por suposição. Manter semântica dos comandos, player, áudio, volume, seek, projeção, sincronização, Pedidos, fila, biblioteca, PIN, Holyrics e contratos JSON/API. Ocultar section/time/status apenas na camada visual; não apagar metadados internos.
- **Arquivos planejados:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, campos mínimos da prévia bíblica no produtor do JSON se necessário, `tests/js/phone.test.mjs`, Ajuda móvel e os registros de continuidade.
- **Próxima ação:** implementar, executar testes mobile/Worker/Help/C#/Windows, revisar logs e diff, gerar artefatos somente após CI verde. Teste manual no telefone permanece pendente.

## 02/12/2026 — Pré-registro: integração das subabas e testes móveis
- **Nova intenção desta etapa:** corrigir o acesso transversal do painel de colagem e alinhar os testes existentes à nova localização dos controles, sem mudar os comandos.
- **Risco encontrado na revisão:** `pastepanel` está dentro de `live-more`, mas pode ser aberto pela ação “Criar letra” em `live-next`; mover o painel para fora das subabas, ainda dentro de `p-live`, para que permaneça visível em qualquer subaba.
- **Paginação:** evitar que o polling de estado force a página de volta à página do bloco selecionado; só reposicionar automaticamente quando o índice selecionado ficar fora da página atualmente visível.
- **Testes previstos:** adaptar `tests/js/phone.test.mjs` para abrir explicitamente as subabas Pedidos, Próxima, Biblioteca, Mais e Preparar/Blocos/Sincronizar antes de interagir; atualizar a asserção de ordem DOM para a nova estrutura.
- **Arquivos planejados:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, `tests/js/phone.test.mjs`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e `docs/HISTORICO_CONTROLE_REMOTO_LAYOUT_2026-12-01.md`.
- **Preservação:** nenhum endpoint, comando, contrato JSON, player, áudio, projeção, Holyrics, fila, biblioteca ou lógica de sincronização será alterado nesta correção.
- **Etapa:** identificada na revisão de código, ainda não implementada nem testada.
- **Próxima ação:** corrigir o painel global de colagem e a paginação; adaptar `phone.test.mjs` para navegar nas subabas; executar Playwright e CI. Não declarar sucesso antes dos resultados reais.

## Pré-registro da correção dos testes de subabas — 02/12/2026
- Workflow testado: https://github.com/jabesguitar/Lyravoxen/actions/runs/46803909271, commit `a0063dab0e830558cd1b669ca6028825351910fc`.
- Resultados: continuidade, offline media, Help coverage, C# static checks, Worker tests e formulário público passaram. Playwright móvel executou 159 verificações e reportou 5 falhas; a build Windows foi `skipped` por depender do job móvel.
- Falhas exatas: `sem próxima: orienta a escolher um pedido` (teste verifica `nextempty` enquanto Pedidos está selecionado); `painel de pedidos começa recolhido` e `painel de pedidos pode ser expandido`, `painel da biblioteca começa recolhido` e `painel da biblioteca pode ser expandido` (os testes repetiram essas verificações depois de os painéis terem sido abertos em verificações anteriores).
- Diagnóstico: expectativas de visibilidade/estado persistido dos testes não acompanharam as novas subabas; não há evidência nestas falhas de defeito nos comandos de pedidos/biblioteca ou de falha de compilação.
- Correção planejada, somente em `tests/js/phone.test.mjs`: alternar para Próxima antes de verificar a mensagem sem música preparada e retornar a Pedidos para selecionar; forçar `details.open=false` antes de verificar que Pedidos/Biblioteca começam recolhidos e podem ser expandidos. Nenhum arquivo de produção, comando, contrato ou comportamento do app será alterado nesta correção.
- Próxima ação: executar a suíte Playwright novamente; se passar, aguardar a CI completa e validar build Windows. Se aparecer falha funcional real, registrar antes de alterar produção.
## Pré-registro — ajuste final da Bíblia no Controle Remoto + análise do relatório (02/12/2026)
- **Estado inicial preservado:** CI #46804201844 concluída com sucesso no commit `a40040ac8273d14651ebb37cda3d0d15a399c570`; passaram o job cloud-worker-tests (incluindo Playwright da página móvel) e a build Windows (build, pacote Portable ZIP e instalador).
- **Backup pré-correção:** `backup/pre-bible-mobile-navigation-2026-12-02-a40040a`.
- **Solicitação nova do usuário:** a navegação/exploração de capítulos na aba Bíblia do controle remoto não funcionou no teste; diminuir controles, acrescentar opção direta para informar o número do capítulo, aumentar bastante a prévia e posicionar o QR de pedidos entre a prévia e os botões. Verificar os comandos do controle e atualizar Ajuda se necessário. As outras abas do controle foram consideradas visualmente boas pelo usuário; manter os comportamentos já testados.
- **Evidência do relatório anexado:** às 10:01–10:03 a aplicação repetiu `Escolha um versículo (ou digite a referência) antes de projetar.`. Em `MainWindow.RemoteLive.cs`, `ChangeBibleChapterForRemoteAsync` chama `ChangeBibleChapterAsync` e logo tenta projetar; em `MainWindow.BibleKeys.cs`, `ChangeBibleChapterAsync` recarrega o capítulo sem passar `selectVerseStart`, e em `MainWindow.xaml.cs` a projeção exige `VerseStart`. Portanto, a troca de capítulo pode deixar a seleção vazia e falhar ao projetar. Corrigir para carregar/selecionar o versículo 1 antes de projetar.
- **Evidência visual:** a prévia móvel estava pequena, QR aparecia depois de todos os controles e o painel informava texto indisponível/sem seleção enquanto o PC registrava catálogo local carregado. O preview precisa crescer e receber os dados de estado atual em polling; se capítulo novo não tiver seleção, o fluxo remoto deve escolher versículo 1.
- **Alteração planejada na Bíblia móvel:** mostrar capítulo atual e contador; adicionar campo numérico compacto `Ir para capítulo`; reduzir altura/padding dos controles; aumentar o texto de prévia (alvo aproximado 250–300 px em tela móvel); mover QR para logo abaixo da prévia e antes dos botões; manter a busca de referência e os botões Versículo/Capítulo existentes.
- **Fluxo de seleção:** ao enviar referência somente com livro+capítulo, selecionar/projetar o versículo 1; ao informar referência completa como `João 10:2` (aceitar também `João 10.2` conforme parser existente), projetar o versículo indicado; ao navegar capítulo anterior/próximo ou escolher número, carregar e projetar o versículo 1. Em limites do livro, mostrar estado claro e não projetar capítulo inválido.
- **Ajuda:** acrescentar instrução do novo campo e do comportamento do versículo inicial; preservar demais tópicos e as abas Ajuda existentes.
- **Preservação:** somente HTML/CSS/JS da Bíblia móvel, produtor do JSON de navegação, roteamento de comando remoto e testes relacionados. Não alterar engine/player/áudio, fila, pedidos, biblioteca, sincronização de letras, Holyrics API, endpoints existentes nem outros painéis aprovados.
- **Análise separada do relatório:** erros WPF antigos `TextElement.FontSize = 0` ocorreram às 21:03:39, 21:03:43 e 21:06:25; não se repetem nas inicializações posteriores registradas a partir de 21:22 e 09:54. Manter como observação histórica, não expandir escopo sem nova evidência.
- **Verificação exigida:** Playwright deve testar quatro abas na linha, preview/QR/ordem dos controles, envio `ref` para capítulo completo e capítulo-only, novo comando de navegação por número e botões `chprev`/`chnext`; C# deve compilar; executar CI Worker + Playwright + build Windows e inspecionar log. Teste físico no celular/integração Holyrics permanece pendente para o usuário.
- **Próxima ação:** implementar o fluxo de seleção de versículo ao trocar capítulo e o seletor numérico, atualizar Help, ampliar preview/realocar QR, ajustar testes, registrar resultados e rodar CI completa.
## Implementação da correção final da Bíblia móvel — 02/12/2026 (código gravado; CI pendente)
- **Baseline verde preservado:** build #46804201844 no commit `a40040ac8273d14651ebb37cda3d0d15a399c570`; backup `backup/pre-bible-mobile-navigation-2026-12-02-a40040a`.
- **Causa confirmada:** `ChangeBibleChapterForRemoteAsync` delegava para `ChangeBibleChapterAsync`, que atualizava o capítulo sem `selectVerseStart`; em seguida tentava `ProjectBibleSelectionAsync`, que exige `VerseStart`. Isso produzia exatamente o status repetido no relatório: “Escolha um versículo (ou digite a referência) antes de projetar.”
- **Correção C#:** nova navegação remota calcula o capítulo alvo (incluindo cruzar para último capítulo do livro anterior/primeiro do livro seguinte), limpa filtro antigo, seleciona livro/capítulo, aguarda catálogo local, carrega explicitamente versículo 1 e projeta. A referência do versículo 1 fica preservada para projeção Holyrics mesmo quando a cópia local não está disponível.
- **Novo comando:** `biblechapter` recebe o número digitado no controle, valida o limite do livro atualmente selecionado no PC, seleciona o capítulo e projeta versículo 1. `ref` remoto agora tem opção para selecionar/projetar o versículo 1 quando recebe somente livro+capítulo; referências com versículo continuam selecionando o versículo informado.
- **JSON:** `livejson` passou a expor `bibleNavigation.book`, `chapter` e `chapterCount`, além de `biblePreview` já existente.
- **Layout móvel:** prévia expandida para cerca de 245–260 px mínimos em telas pequenas; QR movido para imediatamente abaixo da prévia e antes dos comandos; botões da Bíblia compactados; adicionado campo numérico “Ir para capítulo”; informação do livro/capítulo atual é atualizada via polling. A Ajuda móvel explica essa navegação.
- **Arquivos/commits:** `MainWindow.xaml.cs` (`235ee1e`), `MainWindow.RemoteLive.cs` (`539c682`), `MainWindow.Remote.cs` (`c315d9c`), `MainWindow.NextLyrics.cs` (`05593cf`), `Services/RemoteControlServer.cs` (`fbf3958`), `tests/js/phone.test.mjs` (`4c742d2`, `29b4d6a`).
- **Correção de caminho:** um rascunho temporário de `MainWindow.Remote.cs` foi gravado fora de `Lyravoxen.Desktop`; arquivo removido no commit `bc77d25` e roteamento reaplicado ao caminho correto no commit `c315d9c`. O caminho incorreto não deve permanecer na branch.
- **Testes adicionados:** Playwright confere tamanho da prévia, posição QR/prévia/botões, exibição do livro/capítulo, seleção direta por número e referência `João 10.2`; verificações estáticas confirmam que o código C# carrega versículo 1 antes de projetar e que o comando está roteado.
- **Status:** código e testes atualizados, mas Playwright/Worker e build Windows desta nova alteração ainda não foram executados. A build #46804201844 é o baseline anterior, não valida esta etapa.
- **Relatório separado:** exceção antiga `TextElement.FontSize = 0` ocorreu às 21:03:39, 21:03:43 e 21:06:25; não reapareceu nas inicializações subsequentes visíveis às 21:22 e 09:54. Não expandir a correção de Bíblia para esse ponto sem nova ocorrência.
- **Próxima ação:** conferir o diff contra o backup, executar Playwright/Worker e build Windows; corrigir regressões reais; registrar resultados; aguardar teste físico do usuário no celular e verificação de projeção com Holyrics.
## Pré-registro consolidado — refinamento do Ao Vivo e da grade de Letras móvel (02/12/2026)
- **Pedido do usuário:** encerrar a etapa anterior e reunir numa ação a correção da Bíblia móvel já em andamento com dois ajustes finos novos: (1) retirar o botão “Limpar telão” da linha isolada no topo do Ao Vivo e posicioná-lo depois de “Encerrar”, na mesma linha de “Pausar / continuar”; (2) preencher a área de blocos de Letras em três colunas, sem o espaço lateral vazio, reduzindo a rolagem e mantendo a leitura/projeção dos cartões.
- **Etapa anterior incluída nesta mesma rodada:** corrigir navegação de capítulo na Bíblia do controle remoto, com seleção/projeção do versículo 1; campo para informar capítulo; prévia ampliada; QR entre prévia e controles; atualizar Ajuda. Código já gravado em commits anteriores desta branch, mas CI ainda estava em andamento/pendente para o HEAD.
- **Decisão autorizada pelo usuário nesta mensagem:** ajuste estritamente visual de posição do botão Limpar telão na área Ao Vivo. Isto é uma exceção pontual à proteção de outras áreas do app: não mudar o comando, confirmação, estado do player, projeção, modo automático ou comportamento de pausa/encerramento.
- **Grade de Letras:** CSS atual usa 2 colunas e paginação de 4 blocos. Proposta aprovada nesta implementação: 3 colunas com até 6 cartões por página (duas linhas completas), mantendo `item.index` como índice global e mantendo a projeção pelo comando `lyricsproject` sem alteração. Os campos de seção, ocorrência, tempo e estado continuam fora dos cartões.
- **Ajuda:** atualizar Ajuda do controle móvel para esclarecer a posição de Limpar telão e a grade de três colunas/seis cartões por página; sem alterar o restante da Ajuda.
- **Arquivos planejados:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, `tests/js/phone.test.mjs`, `src/Lyravoxen.Desktop/MainWindow.Help.cs` (somente se a revisão identificar instrução desatualizada no help do Windows), `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e `docs/HISTORICO_CONTROLE_REMOTO_LAYOUT_2026-12-01.md`.
- **Preservação obrigatória:** manter os comandos remotos existentes `clearlive`, `endlive`, `lyricsproject`, navegação/paginação por índice global, Player, áudio/volume/seek, sincronização de letras, Bíblia/fluxo novo, pedidos, fila, biblioteca, PIN, QR e endpoints. Não alterar XAML geral, engine de projeção, Holyrics API compartilhada ou abas fora das duas pequenas áreas autorizadas.
- **Backup antes do código:** branch `backup/pre-live-lyrics-remote-finetune-2026-12-02-a618c8f`, baseada no HEAD anterior `a618c8f1ca5dcc6e2b79a816bd6ce4e16a5ba2fd`.
- **Testes planejados:** Playwright verifica posição e ordem Pause → Encerrar → Limpar, ausência da linha isolada para Limpar, preservação dos mesmos comandos/confirm; grade com exatamente três colunas em largura móvel, seis cartões na primeira página e continuação na segunda, projetando com índice global correto; regressões da Bíblia (prévia/QR/campo capítulo/navegação), Ajuda, formulário, Worker, C# e build Windows.
- **Status do pré-registro:** gravar esta intenção nos três arquivos de continuidade antes de editar código. Não considerar qualquer item testado até o CI do commit final concluir.
## Implementação consolidada — Bíblia, Ao Vivo e grade de Letras no controle móvel (02/12/2026)
- **Escopo executado em uma só rodada conforme pedido do usuário:** fechar a correção anterior da Bíblia móvel e combinar dois ajustes finos adicionais; sem refazer as demais abas já aprovadas.
- **Bíblia (etapa incluída):** novo seletor numérico de capítulo, seleção/projeção do versículo 1 ao trocar capítulo, prévia ampliada, QR abaixo da prévia e antes dos botões. Referências completas continuam projetando o versículo indicado. Estado do livro/capítulo chega pelo JSON já utilizado pelo controle.
- **Ao Vivo — solicitação nova do usuário:** removido o botão Limpar telão da linha isolada. Ações exibidas juntas e nesta ordem: Pausar / continuar → Encerrar → Limpar telão. O botão Limpar conserva a confirmação e o comando `clearlive`; Encerrar conserva confirmação e `endlive`; Pausar/continuar conserva `toggle`. “Voltar ao automático” continua aparecendo apenas quando o modo manual está ativo, sem alterar seu comando `auto`.
- **Letras — solicitação nova do usuário:** grade móvel alterada de 2 para 3 colunas; paginação mudou de 4 para 6 cartões por página (duas linhas completas). Cada cartão continua apresentando somente número e texto. Índice original `item.index` continua sendo enviado pelo `lyricsproject`, inclusive em páginas posteriores.
- **Ajuda:** texto da Ajuda móvel atualizado para explicar a linha única de controles do Ao Vivo e a grade de três colunas/seis cartões por página. A Ajuda do Windows não foi modificada porque o ajuste solicitado é exclusivamente na página do controle móvel.
- **Arquivos/commits de código e teste:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs` — commit `2da109aeefec60c038dc8054e1fcc5b8139aa6f1`; `tests/js/phone.test.mjs` — commits `844ccccb489dd9f225737a84349a1972d0a2a573` e `6faad14ece88351cde33a0034f85e6fa79973e3d`.
- **Testes adicionados:** verificam ordem/contagem/parent das três ações Ao Vivo, callbacks originais e confirmação; grade com três colunas no viewport móvel; seis cartões na primeira página e o sétimo na segunda; preservação do índice global `6` ao projetar o sétimo cartão. Mantidas as verificações anteriores da Bíblia, QR, campo de capítulo, referências completas e Ajuda.
- **Falha intermediária diagnosticada:** workflow #46891578069 parou antes dos testes de tela por `ReferenceError: remoteLiveSource is not defined`. O arquivo C# `MainWindow.RemoteLive.cs` estava declarado como `remoteBibleSource`, mas as asserções consultavam `remoteLiveSource`. A declaração foi renomeada no commit `6faad14`; não era defeito do código de navegação bíblica.
- **Preservação:** sem alteração dos endpoints existentes, comandos `toggle`, `endlive`, `clearlive`, `lyricsproject`, player, áudio, sincronização, fila, Pedidos, Biblioteca, Holyrics ou dados de tempo/status internos. Nenhum merge em `main`.
- **Backup:** `backup/pre-live-lyrics-remote-finetune-2026-12-02-a618c8f` aponta para o estado anterior aos dois ajustes finos.
- **Status:** implementação e testes gravados; CI final consolidada ainda pendente. Runs intermediários anteriores foram interrompidos/substituídos por commits posteriores; não tratá-los como validação do estado final.
- **Próxima ação:** executar Playwright da página móvel, Worker/forms/Help/static checks e build Windows completa no commit consolidado; corrigir qualquer falha real pelo log; confirmar a geração dos artefatos. Teste físico no celular e projeção real no Holyrics continuam dependendo da instalação e teste do usuário.
## Resultado da primeira CI consolidada e correção pontual da prévia — 02/12/2026
- Workflow final da rodada: [#46892758271](https://github.com/jabesguitar/Lyravoxen/actions/runs/46892758271), commit `213bda926021212d908cc49b24484c29d15987a6`.
- Passaram: protocolo de continuidade, testes do serviço offline, Help coverage, C# static checks, Worker Cloudflare, instalação do Chromium e formulário público (25 verificações).
- Playwright móvel executou 181 verificações: **180 ok, 1 falha**. A falha foi a única asserção `a prévia da Bíblia ficou bem maior (96 px)`. Não houve falha nas asserções novas da ordem dos três botões do Ao Vivo, na grade de três colunas/seis cartões ou no índice global de projeção.
- Diagnóstico CSS: o elemento da prévia bíblica conserva as classes `slide mini bible-preview-text`. A regra `.slide.mini` é mais específica do que `.bible-preview-text`, portanto a altura mínima antiga de 96 px prevalece. Corrigir com seletor ID `#biblePreviewText` para que o tamanho ampliado seja aplicado também em navegador móvel.
- Correção planejada: somente CSS de `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, definindo `min-height`/`max-height` do `#biblePreviewText` a 260/340 px no geral e 245/320 px em viewport de até 390 px. Preservar HTML, comandos, estado de seleção, posição do QR, botões Ao Vivo, grade e paginação.
- Nenhuma alteração adicional de teste é necessária porque a própria asserção de geometria detectou corretamente o conflito de especificidade.
- Build Windows ficou `skipped` por depender do Playwright móvel. Não existe artefato final desta rodada ainda.
- Próxima ação: aplicar a regra CSS específica, conferir a ordem da cascata, submeter CI e verificar Playwright móvel + build Windows antes de concluir.
## Marco de validação — Playwright verde; build Windows em andamento (02/12/2026)
- Workflow: [#46893186313](https://github.com/jabesguitar/Lyravoxen/actions/runs/46893186313), HEAD `2d4a304fe3eace2c84ad4a7e68b44d22ded6b4ff`.
- Correção CSS da prévia: `#biblePreviewText` agora define altura mínima 260 px em geral e 245 px em viewport móvel até 390 px; seletor ID tem especificidade suficiente para vencer a regra antiga `.slide.mini`.
- **cloud-worker-tests concluído com sucesso:** continuidade, offline service, Help coverage, C# static checks, Worker, Chromium, formulário público e Playwright móvel, tudo `success`. A asserção anterior de 96 px foi resolvida; agora a prévia satisfaz a medida mínima, e os testes do Ao Vivo/Letras continuam verdes.
- **build Windows:** job `build` em execução. Já passaram `Generate application icon`, `Generate compact Windows splash`, `Setup .NET`, `Restore` e `Setup Rust toolchain`. O passo corrente é `Build native adblock engine`; ainda não houve confirmação do WPF `Build`, timeline, ZIP ou instalador.
- **Status real:** controle remoto e testes móveis aprovados; compilação e artefatos Windows ainda não concluídos. Não liberar artefato final até o job `build` concluir `success` e disponibilizar os uploads.
- **Próxima ação de retomada:** consultar run #46893186313, continuar pelo passo `Build native adblock engine`, verificar build WPF, native bundle, uBlock Origin Lite, teste cue timeline, ZIP portátil e instalador. Em caso de falha, ler o log exato e corrigir antes de concluir.
## FECHAMENTO FINAL — CI #46893913120 concluída com sucesso (02/12/2026)
- **Execução final:** https://github.com/jabesguitar/Lyravoxen/actions/runs/46893913120 — commit validado `96b523f98042053b61a2a42b8d8f46ea889a48a6`; conclusão `success`.
- **Job cloud-worker-tests:** sucesso. Incluiu protocolo de continuidade, serviço offline, Help coverage, C# static checks, Cloudflare Worker, formulário público (25 testes) e Playwright móvel (Bíblia, QR, seletor de capítulo, botões Ao Vivo, grade 3 colunas/6 cartões e índices de projeção).
- **Job build Windows:** sucesso. Passaram Setup .NET, Restore, Rust toolchain, build do motor nativo, build WPF, bundle nativo, inclusão do uBlock Origin Lite para Edge, teste da cue timeline, pacote ZIP, build do instalador Inno Setup e upload dos três artefatos.
- **Artefatos gerados e publicados (não expirados):** `Lyravoxen-Installer-Windows-x64` — ID `15611576879`, 61.873.254 bytes; `Lyravoxen-Windows-x64-portable` — ID `15610137352`, 86.772.640 bytes; `Lyravoxen-Windows-x64` — ID `15609887755`, 86.780.033 bytes.
- **Resultado consolidado:** correção funcional de navegação bíblica incluída; prévia bíblica aumentada e QR reposicionado; Ao Vivo com Pausar/continuar, Encerrar e Limpar telão juntos; Letras com 3 colunas e até 6 cartões por página; comandos/índices globais preservados. Todos os testes automáticos e a build Windows passaram.
- **Limite da validação:** Playwright valida a página móvel em navegador automatizado. Ainda cabe ao usuário instalar o artefato no PC/telefone e testar a navegação bíblica conectada ao catálogo real, projeção Holyrics, áudio e os botões em uso real.
- **Backup mantido:** `backup/pre-live-lyrics-remote-finetune-2026-12-02-a618c8f`. Nenhum merge em `main` foi realizado.
- **Próxima etapa:** testes manuais do usuário. Registrar qualquer falha concreta antes de alterar novamente o código.
## Pré-registro — seletores Bíblia no celular + grade de três blocos no Estúdio (02/12/2026)
- **Baseline:** branch `feature/lyrics-structure-fast-sync`, HEAD base `c27fa8a3d43f1b9fe04405f4097aa146a70eb541`; CI #46893913120 e #46895122852 concluídas com sucesso para a versão anterior. O pré-registro correspondente já foi acrescentado a `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md` antes desta gravação.
- **Backup confirmado:** `backup/pre-bible-selectors-and-three-column-editor-2026-12-02-c27fa8a`, exatamente no commit `c27fa8a3d43f1b9fe04405f4097aa146a70eb541`.
- **Pedido do usuário:** unir numa só compilação (1) na aba Bíblia do controle remoto, campo de pesquisa seguido de três seletores funcionais — Bíblia/Livro, Capítulo, Versículo —, botões de ação, QR de pedidos e prévia do telão no final; prévia de tamanho intermediário e tela compacta sem rolagem. Seleção manual não projeta por si; o botão Projetar confirma. (2) no Estúdio de Letras desktop, preencher a faixa vazia à direita vista na imagem, exibindo três cartões por linha e cartões um pouco mais baixos/compactos para reduzir rolagem.
- **Fonte da Bíblia:** a seleção de saída é a do PC (`BibleSourceBox`): se estiver selecionada uma fonte Holyrics, a projeção remota reutiliza essa saída. Atenção: a prévia textual local pode ser uma tradução diferente carregada pelo `BibleReaderService`; indicar separadamente a fonte de saída e a fonte da prévia, sem prometer que os textos sejam idênticos. O controle remoto não deve trocar a versão de saída do computador.
- **Ordem visual aprovada para a Bíblia:** pesquisa → Livro/Bíblia + Capítulo + Versículo → botões Projetar/Limpar/anterior-próximo de versículo/anterior-próximo de capítulo → QR → prévia do telão. Alvo de prévia em torno de 155–175 px em telas de 360–390 px, com paddings e margens compactos.
- **Comandos não-projetantes planejados:** `biblebook` seleciona livro, `biblechapterselect` seleciona capítulo/carrega versículos e `bibleverse` seleciona versículo/atualiza prévia. O comando existente `project` continua sendo a confirmação de saída. Preservar os comandos já existentes `ref`, `biblechapter`, `prev`, `next`, `chprev`, `chnext` e `clear`.
- **Estúdio desktop:** `LyricsLineCardsList` usa `WrapPanel ItemWidth=272 ItemHeight=170`; o painel central comporta somente duas colunas, gerando uma faixa escura vazia à direita. Ajustar exclusivamente o `ItemsPanel`/template visual para três colunas compactas (largura aproximada 244 px, altura 150 px), reduzindo margin/padding e largura interna do texto sem mudar dados, estrutura, tempo, eventos, seleção, ordenação, sincronização, salvamento ou projeção.
- **Arquivos autorizados:** `RemoteControlServer.cs`, `MainWindow.NextLyrics.cs` (JSON de navegação/fonte), `MainWindow.Remote.cs`, `MainWindow.RemoteLive.cs`, `MainWindow.xaml` (somente o `ItemsPanel` e template visual de `LyricsLineCardsList`), `tests/js/phone.test.mjs`, `tests/csharp_lint.py` e os três registros de continuidade. Não alterar `MainWindow.xaml.cs`, `MainWindow.QuickBible.cs`, player/áudio, serviços de projeção, Pedidos, Biblioteca, fila, temas ou subabas Ao Vivo/Letras do controle.
- **Testes requeridos:** Playwright para opções dos 66 livros, encadeamento livro→capítulo→versículo, seleção sem projeção, confirmação exclusiva ao tocar Projetar, ações anteriores ainda preservadas, QR entre controles e prévia, altura intermediária, fonte PC versus prévia local, e conjunto compacto no viewport móvel. C# static/lint para roteamento sem projeção. Teste estático da grade e build WPF para garantir que três cartões caibam por linha. Help coverage precisa refletir a nova ordem.
- **Status no momento do pré-registro:** backup e registros operacionais confirmados; código ainda não alterado para esta etapa; CI e artefatos desta revisão ainda não executados.
- **Próxima ação:** implementar os dois ajustes numa única rodada, atualizar apenas a Ajuda da Bíblia móvel, revisar diff contra o backup e rodar testes automáticos + build Windows/ZIP/instalador. Teste físico no PC/Holyrics continua pendente.

## 02/12/2026 — Grade do Estúdio implementada; CI pendente
- `LyricsLineCardsList` agora usa WrapPanel 244×150 e margens/padding menores para caber três cartões por linha na largura útil. O cartão mostra somente “Bloco N” e o texto da letra.
- Dados internos de seção, ocorrência, tempo, confiança, revisão e estado continuam preservados na classe `LyricsEditorCard`; apenas a apresentação foi simplificada. Eventos, ordem dos controles, clique/projeção e sincronização não foram alterados.
- Verificador estático atualizado para as novas dimensões e largura interna. Build/CI ainda pendentes.


## FECHAMENTO — Implementação e CI #1522 aprovadas (02/12/2026)
- **Commit de código validado:** `00070a46cd64902da81e6fc3e5e80aaaaa659bca` na branch `feature/lyrics-structure-fast-sync`.
- **Workflow:** [#1522 — success](https://github.com/jabesguitar/Lyravoxen/actions/runs/46926044802). Jobs `cloud-worker-tests` e `build` concluídos com sucesso.
- **Validações:** protocolo de continuidade, serviço offline, Help coverage, C# static checks, Cloudflare Worker, formulário público (25 verificações), Playwright móvel (incluindo seletores bíblicos, ausência de projeção automática, ordem/altura da prévia e QR), build WPF, engine nativa, bundle, uBlock Origin Lite, cue timeline, ZIP e instalador.
- **Correção intermediária identificada:** o primeiro build falhou por falta de `using Lyravoxen.Models;` em `MainWindow.Remote.cs`; corrigido no commit acima. A rodada final compilou e empacotou com sucesso.
- **Artefatos gerados (não expirados):** `Lyravoxen-Windows-x64-portable` ID `15632495688` (86.777.135 bytes); `Lyravoxen-Windows-x64` ID `15632440648` (86.783.901 bytes); `Lyravoxen-Installer-Windows-x64` ID `15632221052` (61.881.779 bytes).
- **Escopo concluído:** Estúdio desktop com grade compacta 244×150 e três colunas; cartões exibem apenas “Bloco N” e letra, mantendo metadados internos e lógica de sincronização. Bíblia móvel com seletores Livro/Capítulo/Versículo que atualizam seleção/prévia sem projetar; botão Projetar confirma. QR reposicionado entre ações e prévia, sem alterar tamanho/classe; prévia intermediária em 155–175 px.
- **Preservação:** sem alteração da ordem dos controles da aba Cadastro de Letras, nem dos comandos antigos de busca/navegação/projeção, player/áudio, fila, pedidos, biblioteca, sincronização ou integração Holyrics.
- **Limite da validação:** Playwright e build Windows passaram. Falta teste físico no computador/celular do usuário, inclusive seleção de livro/capítulo/versículo com catálogo real e projeção no Holyrics. Nenhum merge em `main` foi realizado.
- **Próxima ação:** baixar o instalador ou ZIP do run #1522, instalar/testar e relatar qualquer diferença visual ou funcional concreta. Não refazer etapas automáticas já aprovadas sem evidência de regressão.
