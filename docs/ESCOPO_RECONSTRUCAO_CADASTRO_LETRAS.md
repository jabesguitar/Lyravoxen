## FECHAMENTO DA ETAPA — Estúdio de Letras, proteção Ao Vivo e Bíblia (29/11/2026)

**Resultado do CI: aprovado.** Workflow [Windows build #1255](https://github.com/jabesguitar/Lyravoxen/actions/runs/46340662456), commit final `444baad3c1bea6d884239fc42705b0efb01174ad`, conclusão `success`. O workflow concluiu ambos os jobs: `cloud-worker-tests` e `build`.

### O que foi implementado nesta etapa
- Rascunhos do Estúdio voltam a ser carregados somente para a chave exata do vídeo/arquivo. Foi removida a exceção aproximada por título/intérprete (`AreSameRecording`) que podia manter o draft anterior aberto numa gravação diferente.
- Removido o método legado `ConfirmDiscardLyricsEditorChanges` que continha o texto do modal da captura. **Auditoria importante:** no HEAD examinado antes da alteração não existia nenhum chamador desse método nos arquivos `MainWindow*.cs`; logo, não afirmar que essa rotina era o caminho ativo da captura no código analisado. O teste no aplicativo instalado deve confirmar que o modal não aparece mais.
- Criada proteção `CurrentVideoHasSavedSynchronization()`, baseada em cues válidas do vídeo atual e em recuperação por VideoId exato na Biblioteca/arquivo permanente. Quando há sincronização salva, edição, busca/importação, correção de nomes, reconstrução, marcação de tempos, reordenação, salvar e cancelar edição ficam protegidos. O Ao Vivo continua usando as cues salvas.
- Palco do Estúdio aumentado: coluna principal mais larga, grade em duas colunas, cartões mais altos e texto maior. Preservados seleção/projeção de um clique e atalhos existentes F6/F7/F8/F9, setas, Espaço e Ctrl+S; foram mantidos os comandos existentes de sair/limpar a projeção.
- Central Bíblica reorganizada: livros em placas, capítulos/versículos maiores, instrução de pesquisa parcial e área de prévia ampliada. A busca por prefixo (`sa` → Salmos) já existia e foi preservada. A prévia local e a saída Holyrics são distintas; não rotular a versão local como ARC SBB 2009.
- Controle remoto recebe o estado `synchronized`: numa faixa com sync salva, o celular desativa pesquisa, colagem, edição, marcação, reordenação e salvar/descartar; mantém cartões clicáveis para projetar e botão para sair/limpar projeção.
- Ajuda atualizada para explicar o fluxo de sincronização salva e o modo somente projeção do celular.
- Teste de regressão do controle remoto adicionado. O primeiro run #1253 acusou uma asserção falsa porque o mock registra cada comando em dois arrays; a expectativa foi corrigida para verificar existência do comando, e o run final #1255 passou.

### Validação automática concluída
- Protocolo de continuidade, cobertura da Ajuda, verificações estáticas de C#, testes do serviço offline, Worker Cloudflare, formulário público de Pedidos e página de controle remoto: sucesso.
- Compilação Windows/WPF: sucesso.
- Testes da timeline de cues: sucesso.
- ZIP portátil, build Windows e instalador Windows: gerados e enviados com sucesso.
- Artefatos do run #1255:
  - `Lyravoxen-Installer-Windows-x64` — ID `15342595709` (61.859.117 bytes).
  - `Lyravoxen-Windows-x64-portable` — ID `15341912223` (86.723.759 bytes).
  - `Lyravoxen-Windows-x64` — ID `15341418107` (86.729.720 bytes).
- Comparação com a base `479d5b0`: 16 commits à frente; 11 arquivos alterados nesta branch. A branch de backup `backup/pre-live-bible-studio-2026-11-29-479d5b0` continua apontando para a base de segurança.

### Pedidos: decisão e situação
Nenhuma mudança foi feita na lista, JSON, fila ou painel de Pedidos. A inspeção confirmou que `PrepareNextForRemote` já procura letra sincronizada na Biblioteca e no arquivo permanente pelo VideoId exato, e o carregamento da faixa recupera as cues salvas. Mantida essa implementação para evitar regressão. **Ainda é necessário testar fisicamente um pedido real que já tenha sincronização salva e confirmar que, ao preparar/tocar como próxima, a letra rola automaticamente sem busca manual.** Não declarar esse teste real concluído pelo simples fato de o código possuir o caminho.

### Testes manuais que continuam pendentes
1. No PC, abrir uma música com letra sincronizada salva, trocar por outra gravação de nome parecido e confirmar que nunca aparece o rascunho antigo nem diálogo de confirmação; voltar à primeira e verificar cues originais.
2. Preparar um pedido real com sincronização salva por VideoId e tocar como próxima; conferir que a letra acompanha automaticamente a música sem abrir Cadastro.
3. No projetor/Holyrics real, conferir um clique nos cartões, F6/F7/F8/F9, saída/limpeza, e confirmar que nenhum comando de edição altera a música em execução.
4. Na Bíblia, digitar `sa`, conferir seleção de Salmos, escolher capítulo/versículo e confirmar que a prévia local aparece no PC e que a saída Holyrics é identificada separadamente.
5. Conferir o tamanho dos cartões e a usabilidade da sidebar em resolução/tamanho da janela usados no computador da igreja; validar no telefone o modo somente projeção.
6. Confirmar o comportamento do áudio/saída externa durante o culto. Áudio/player/roteamento não foram alterados nesta etapa, mas o hardware real não foi testado pelo CI.

### Proteção do projeto / próxima etapa
- Branch de trabalho: `feature/lyrics-structure-fast-sync`.
- Base funcional/backup: `479d5b0` e branch `backup/pre-live-bible-studio-2026-11-29-479d5b0`.
- CI final: [run #1255 SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46340662456).
- Não houve merge em `main`; aguardar testes manuais e autorização do usuário.
- Próxima ação: baixar/instalar o artefato de teste, executar a lista acima e registrar resultados reais, erros e evidências antes de qualquer nova alteração.

---

## 13. Autorização adicional — Ao Vivo, preparação de Pedidos e Central Bíblica (29/11/2026)

### Pedido do usuário
- Uma letra sincronizada já salva deve ser usada automaticamente ao tocar uma música; o editor não deve exigir confirmação nem abrir alerta que bloqueie o Ao Vivo.
- Um rascunho não pode interferir em outras abas/fluxos nem ser salvo/descartado sem autorização. A edição manual só deve ser necessária quando não existir letra sincronizada salva.
- Ao preparar um pedido como próxima, cues sincronizadas existentes devem ser associadas automaticamente à faixa pelo VideoId, sem pesquisa manual.
- Bíblia: pesquisa por prefixo parcial (ex.: “sa” abre Salmos), escolha imediata de capítulo e versículo abaixo/na mesma superfície, placas visuais de navegação e prévia do texto realmente disponível no PC. Quando a saída for Holyrics ARC, a prévia local deve identificar explicitamente a tradução local e nunca se apresentar como o texto ARC SBB 2009.
- Estúdio: reconstruir a experiência visual a partir da referência FreeShow, com cartões grandes preenchendo quase toda a área útil, sidebar para pesquisa/edição/transição, seleção de um clique que projeta imediatamente, ação visível de limpar/sair da projeção e atalhos. A área Letras do controle remoto recebe equivalentes práticos.
- Atualizar Ajuda. Proteger o que já funciona.

### Decisões aprovadas
- O fluxo Ao Vivo e a sessão de edição são conceitos separados. Uma alteração de rascunho não pode bloquear a reprodução nem ser aplicada à tela ao vivo.
- A recuperação automática usa apenas correspondência exata por VideoId (ou identidade local específica já existente); não casar uma gravação de YouTube por título aproximado.
- Dados sincronizados já salvos têm precedência sobre resultado remoto/rascunho. Não sobrescrever cues existentes pelo caminho automático.
- Preparação de Pedidos deve preservar a lista e a fila, usando o método existente de preparação; modificar a área Pedidos somente se teste de integração revelar que o caminho atual não traz as cues por ID.
- Não alterar player, serviço de áudio, roteamento, YouTube/WebView geral, Biblioteca Offline, Histórico, fila/JSON/modelo de Pedidos, outras abas nem integração Holyrics compartilhada sem autorização adicional.
- Não mesclar a branch em `main`.

### Sugestões ainda não aprovadas como implementação
- Grade responsiva com quatro colunas quando houver largura e menos colunas em janelas estreitas.
- Painel lateral contextual com pesquisa, editor e botões de transição em grupos compactos.
- Seletor bíblico central com campo de busca, livros e placas de capítulos/versículos numa única janela sem depender de modal que impeça voltar ao conteúdo.
- Atalhos sugeridos: setas para navegar, Enter para projetar, Esc/limpar para remover da tela e Ctrl+S para salvar; validar colisões com atalhos existentes antes de atribuir.

### Arquivos permitidos e critérios
- ManualSyncTab/estúdio: `MainWindow.xaml`, `MainWindow.LyricsEditor.cs`, Remote área Letras, Help cadastro e testes próprios.
- Bíblia: `MainWindow.xaml` (BibleWorkspaceTab), `MainWindow.QuickBible.cs`, `MainWindow.xaml.cs` (preview/search handlers necessários), Help Bíblia, testes de parser/fluxo.
- Pedidos: `MainWindow.NextLyrics.cs`/`MainWindow.Requests.cs` apenas se houver falha reproduzível de associação automática por VideoId; nenhuma alteração à lista/pedidos JSON.
- Exigir CI Windows, timeline, mobile, Help coverage, inspeção do diff, artefatos e lista honesta de testes manuais restantes.

---

> **Protocolo obrigatório de continuidade:** antes de investigar, editar ou responder sobre este projeto, leia primeiro [`AGENTS.md`](../AGENTS.md) (na raiz, use `AGENTS.md`), [`MEMORIA_CONTINUA.md`](../MEMORIA_CONTINUA.md), [`RETOMADA_ATUAL.md`](../RETOMADA_ATUAL.md), [`docs/HISTORICO_CADASTRO_LETRAS.md`](HISTORICO_CADASTRO_LETRAS.md) e o escopo atual. Registre a intenção e o estado no GitHub antes de iniciar mudanças. Preserve todo o histórico.

# Escopo de reconstrução — Cadastro de Letras do Lyravoxen

**Estado:** autorizado para pesquisa e planejamento; implementação da nova experiência ainda não iniciada.  
**Branch de trabalho:** `feature/lyrics-structure-fast-sync`.  
**Ordem de prioridade:** registrar → auditar estado/CI → pesquisar referências/licenças → desenhar fluxo → implementar apenas o escopo autorizado → validar controle e Ajuda → testar → entregar.

## 1. Pedido do usuário (fonte primária)

O usuário afirma que a aba atual de Cadastro de Letras é complexa, difícil de entender e disfuncional. Pediu para começar do zero **a aba**, inspirando-se em:
- FreeShow;
- OpenLP;
- ProPresenter;
- EasyWorship;
- WorshipTools Presenter;
- CCLI SongSelect;
- Letras.mus.br;
- Holyrics.

Também determinou:
- documentar tudo em Markdown no GitHub antes de qualquer avanço relevante;
- instruir agentes a lerem os arquivos de histórico/retomada antes de agir;
- implementar no controle remoto tudo que for novidade relevante ao operador;
- atualizar a Ajuda a cada mudança;
- não mexer no que já funciona, limitando a mudança ao comando/aba autorizado;
- entregar uma versão pronta e testada, não somente uma proposta visual.

A frase final sobre “aba próxima música” é interpretada em conjunto com a proibição explícita de mexer em partes não autorizadas: a aba **Próxima Música fica protegida e intocada**. O resultado deve ser uma versão Windows pronta para instalação e teste na área Cadastro de Letras.

## 2. Decisões do usuário já aprovadas

1. Reconstruir por completo a experiência de Cadastro de Letras, sem preservar o layout atual apenas por compatibilidade visual.
2. Isolar mudanças da aba e dos componentes diretamente ligados a ela.
3. Preservar as outras abas e funcionalidades aprovadas.
4. Atualizar área Letras do controle remoto e Ajuda sempre que houver função/fluxo pertinente novo.
5. Usar aplicativos de referência para estudar fluxos, não para copiar aparência/código de forma indiscriminada.
6. Histórico e estado do projeto devem ser registrados antes de implementação.

## 3. Sugestões do agente — ainda não aprovadas

Serão pesquisadas e apresentadas como opções, não como decisões:
- fluxo guiado em etapas: **Encontrar letra → Organizar → Sincronizar → Revisar/Salvar**;
- modo operador simplificado para uso durante apresentações;
- separar biblioteca/texto original, estrutura de blocos e ordem de execução;
- automação de identificação de estrofes/refrão sem destruir o texto original;
- ações avançadas em painel contextual em vez de dezenas de botões;
- tela do telefone com seleção/projeção de blocos e edição essencial, sem tentar duplicar toda a estação desktop;
- reconhecimento de voz local incremental e marcação manual como modos alternativos, conforme limitações existentes.

## 4. Perguntas técnicas obrigatórias da pesquisa

Para cada referência, documentar:
- finalidade principal e fluxo comum de trabalho;
- como adiciona/importa/pesquisa letra;
- como organiza slides/estrofes/refrões/repetições;
- como sincroniza letra com mídia e como projeta;
- uso por operador em tempo real;
- experiência móvel/remota, se houver;
- status de open source e licença do código;
- o que é padrão reaproveitável (ideia) e o que não pode ser copiado.

Prioridade para evidência:
1. repositório oficial e licença;
2. documentação oficial/manual;
3. demonstrações oficiais do fornecedor;
4. fontes secundárias apenas para complementar.

## 5. Limites técnicos do Lyravoxen conhecidos antes da nova auditoria

- Aplicativo desktop WPF/.NET 8 para Windows, com projeção compartilhada com Holyrics.
- O cadastro atual possui rascunho e salvamento explícito, modelos de estrutura, importação/exportação OpenLyrics/OpenSong/LRC/SRT/TXT/JSON, catálogo LRCLIB, fontes externas, marcação manual, reconhecimento incremental Whisper, prévia/timeline e sincronização cloud parcial.
- A sincronização cloud atual está limitada a cadastros associados a vídeos YouTube; fichas MP3/WAV exclusivamente locais ainda não sincronizam.
- O controle remoto já tem uma área Letras básica; deve ser auditada e evoluída sem tocar em outras áreas.
- A Ajuda vive em `src/Lyravoxen.Desktop/MainWindow.Help.cs` e já possui cobertura automatizada.
- O layout XAML anterior foi reorganizado em novembro, mas o usuário declarou que a experiência continua inadequada. Considerar a tentativa anterior como rejeitada para o design final; preservar seus commits no histórico, não apagá-los.

## 6. Escopo autorizado de arquivos

Pode alterar, desde que diretamente necessário:
- `src/Lyravoxen.Desktop/MainWindow.xaml`: somente a seção `ManualSyncTab` (Cadastro de Letras);
- `MainWindow.LyricsEditor.cs` e outros partials/serviços/modelos usados exclusivamente pelo Cadastro de Letras;
- `MainWindow.RemoteLive.cs` e os arquivos de UI mobile, somente na área/endpoint Letras;
- `MainWindow.Help.cs`, somente a seção de ajuda Cadastro de Letras;
- testes dedicados à estrutura/importação/editor/controle Letras;
- workflows/scripts mínimos para validar protocolo e testes;
- documentos de continuidade, auditoria e guia do Cadastro de Letras.

Protegidos — não alterar sem autorização específica:
- aba **Próxima Música** e arquivos/handlers próprios dela;
- player e transporte geral (play/pause/stop/seek), streaming e detecção de rede, salvo se uma dependência direta da nova aba for comprovada e isolada;
- Biblioteca Offline, Pedidos, navegação global, Bíblia, temas, branding, projeção geral e integração Holyrics compartilhada;
- demais abas e áreas do controle remoto.

Antes de cada commit de implementação, registrar no histórico a lista exata dos arquivos pretendidos e a justificativa. Depois, comparar o diff para detectar qualquer invasão do escopo protegido.

## 7. Critérios de aceite

- Um operador novo consegue entender o fluxo sem treinamento extenso.
- A ação principal está evidente e não há duplicidade de botões.
- Pesquisa e importação funcionam e não pausam/ reiniciam a música desnecessariamente.
- Título, autor/compositor e intérprete permanecem fiéis ao que foi informado/importado.
- Versos, refrões e repetições ficam organizados sem duplicar o texto-fonte.
- Projeção manual de um bloco é previsível; modo automático tem indicação clara do estado e das limitações.
- Ajustar tempo é não destrutivo, não trava e não pausa o áudio; alterações persistem somente ao salvar.
- Cancelar descarta rascunho conforme estado salvo.
- A área Letras remota possui equivalentes úteis para as ações novas adequadas ao telefone.
- A Ajuda descreve exatamente a experiência atual.
- Testes de importação/exportação, estrutura, rascunho, sincronização e remote passam.
- Workflow Windows gera pacote, portátil e instalador.
- Diff não altera Próxima Música nem outras áreas protegidas.

## 8. Estado da etapa

- **Concluído:** protocolo de continuidade documentado em `AGENTS.md` e `.github/copilot-instructions.md`, com verificação CI.
- **Concluído:** erro real do CI #1099/#1100 localizado; causa OpenSong [V1] identificada.
- **Concluído:** pesquisa comparativa e classificação de licenças registrada em docs/PESQUISA_REFERENCIAS_CADASTRO_LETRAS.md.
- **Em andamento:** correção do importador OpenSong e testes nos dois arquivos previamente delimitados.
- **Pendente:** auditoria integral do editor/controle/Help; arquitetura e nova implementação; testes e build final.


## 9. Pesquisa comparativa e próximo patch

A análise das referências está em docs/PESQUISA_REFERENCIAS_CADASTRO_LETRAS.md. FreeShow e OpenLP têm código open source com GPL; o Lyravoxen não declara licença de código na raiz. Portanto, a orientação é adaptar padrões de interação e não copiar código até haver análise de compatibilidade. O próximo patch técnico está limitado ao importador OpenSong e ao teste do parser. Nenhuma interface será modificada nesse patch.


## 10. Arquitetura técnica após CI #1103

Plano completo em docs/ARQUITETURA_NOVO_CADASTRO_LETRAS.md. Fluxo proposto em três etapas; unidade de sequência é a ocorrência inteira; Remote Letras recebe operações de draft adequadas ao telefone; RegisterHelp será reescrita. A implementação ainda não começou. NextMusicTab e demais áreas continuam protegidas.

## 11. Atualização de escopo após nova rejeição — 29/11/2026
- A tela de três etapas foi rejeitada pelo usuário como ainda difícil. O desenho de referência anterior não é aprovado como interface final.
- Nova direção executável: bancada de uma página com letra-fonte, sequência, prévia e controles de projeção simultâneos; ferramentas avançadas recolhidas, não removidas.
- Somente Título e Intérprete ficam visíveis como campos de identificação/pesquisa. Autor/Compositor é preservado como metadado interno oculto para não apagar conteúdo já salvo/importado.
- A área Letras remota passa a permitir marcar o início do bloco selecionado durante a reprodução, além de selecionar/projetar, navegar, repetir/mover e salvar/descartar.
- O backup foi criado antes da remodelagem: backup/pre-cadastro-rebuild-2026-11-29 no SHA b0b1d25582753c13bac8ff884c1e50014fe6a7d0.
- A implementação e os testes automatizados estão em andamento; só o CI verde e os testes manuais futuros podem confirmar a entrega. Todas as áreas protegidas da seção 6 permanecem fora do diff.

## 12. Atualização explícita de autorização do usuário — 29/11/2026
- O layout anterior foi rejeitado novamente; reconstruir visualmente apenas a aba Cadastro de Letras como grade grande de cards e painel lateral, mantendo serviços/modelos/dados.
- Seleção projeta imediatamente; botão de sair/limpar projeção e teclas de atalho explícitas.
- O usuário autorizou especificamente (a) remover o modal que bloqueia troca/tocar próxima por rascunho, preservando drafts por VideoId sem salvar/descarte automático; (b) usar automaticamente cues sincronizadas já salvas ao preparar pedido/próxima; e (c) ajustar pesquisa/preview da Bíblia conforme o pedido.
- Central Bíblica: localizar livro por prefixo, mostrar placas de capítulo/versículo, exibir texto de prévia real e identificar a tradução usada na prévia local quando a projeção final é Holyrics.
- **Proteção reforçada:** não alterar player/áudio/roteamento, transporte geral, YouTube/WebView, Biblioteca Offline, Pedidos além do comportamento de preparar próxima solicitado, temas, integração compartilhada Holyrics, demais abas/serviços ou áreas não citadas. Não mesclar em main.
- O layout atual do Cadastro está formalmente rejeitado e não deve ser recolocado como interface padrão.


## Nova autorização separada — Pedidos: prévia e sincronização (30/11/2026)
- O usuário autorizou busca/prévia/associação de letras para pedidos sem sincronização, dentro do próprio cartão Pedidos, sem sair da área nem modificar a lista principal. A escolha de versão é manual; se só houver texto, oferecer sincronização por toque com a música daquele pedido.
- **Arquivos autorizados:** MainWindow.Requests.cs (controles nos cartões dinâmicos), LyricsPreviewService.cs (candidatos), MainWindow.NextLyrics.cs (resumo/precheck do arquivo permanente), MainWindow.Help.cs (LiveHelp/Pedidos), testes de serviço/timeline e continuidade. PermanentLyricsArchive já existe e não precisa ser modificado.
- **Persistência autorizada:** guardar apenas a ficha de letra no arquivo permanente pela chave youtube:VideoId. Não adicionar LibraryVideo a _library, não modificar _history, SongRequestStore/pedidos.json, nem fila.
- **Marcação:** só quando _currentVideo.VideoId coincidir com o ID do pedido; ler o segundo atual observado e não emitir comandos ao player. Sem pausa, seek, troca de áudio, volume, roteamento ou projeção manual durante marcação. Preparar como próxima é uma ação separada; pedido continua na lista e nenhuma próxima existente é substituída.
- **Proteção:** não modificar MainWindow.xaml, NextMusicTab, áudio/player/roteamento, biblioteca/lista principal, histórico, Worker/formulário, modelo SongRequest/JSON, Bíblia, Estúdio, Remote mobile, RemoteControlServer ou integração compartilhada Holyrics. A UI fica em um Expander dentro dos cartões já existentes da janela Pedidos; ações antigas permanecem.
- **Ajuda:** atualizar apenas LiveHelp/Pedidos. A busca usa LRCLIB público com User-Agent/rate limit; sem scraping e sem cópia de código externo.


## Resultado da autorização Pedidos — 30/11/2026
- Escopo concluído nos arquivos autorizados. Painel dinâmico adicionado apenas aos cartões existentes de Pedidos; busca de múltiplos candidatos, preview e colagem manual; gravação por ID exato em PermanentLyricsArchive; texto-only e TapSyncPlanner; summary/Precheck e Help.
- Diff final: 11 arquivos. Arquivos protegidos da autorização anterior e desta etapa continuam fora do diff: XAML geral, MainWindow.xaml.cs, serviço/player de áudio, biblioteca/lista principal, histórico, pedidos JSON/modelo, Worker/formulário, Bíblia, Estúdio, Remote mobile/server, NextMusicTab e integração compartilhada Holyrics.
- CI #1237 SUCCESS: offline service, Help coverage, C# static, Worker 54/54, Playwright 143/143, WPF Build, native engine, timeline e três artefatos Windows publicados.
- Pendência: execução manual real no computador (LRCLIB disponível, versão correta, marcação de estrofes e projetor/Holyrics). A sincronização por estrofe é aproximada e precisa de revisão.


## 30/11/2026 — Implementação concluída: prévia e sincronização de letras dentro de Pedidos
- **Estado:** implementado e validado por CI completo. Código final: [5ef1292](https://github.com/jabesguitar/Lyravoxen/commit/5ef1292436fe723408b5f3e50754f20610db851f). CI #1237: [SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46336568751), ambos os jobs verdes.
- **Painel por pedido:** cada cartão tem Expander “Buscar ou preparar letra”, título/intérprete editáveis, busca LRCLIB, lista de candidatos com prévia e identificação separada de SINCRONIZADA ou SOMENTE TEXTO, além de colagem manual.
- **Associação sincronizada:** salva letra e cues no arquivo permanente usando o ID exato do YouTube. Não insere faixa em _library, não grava _history, não altera SongRequestStore/pedidos.json/fila nem remove pedido. O resumo RequestLyricsLine/Precheck reconhece biblioteca e arquivo permanente.
- **Proteção de versão:** candidatos sem correspondência clara do intérprete pedem confirmação; uma sincronização já existente na Biblioteca ou no arquivo permanente não é substituída pelas ações novas. Texto existente só é substituído com confirmação.
- **Texto-only:** pode ser salvo sem tempos; o cartão restaura essa etapa ao reabrir. Preparar como próxima é ação independente que mantém o pedido e não troca uma próxima diferente já preparada. A marcação é habilitada somente quando o mesmo VideoId está tocando; marca início de cada estrofe, desfaz a última e conclui via TapSyncPlanner. Tempos intermediários são estimados e sinalizados para revisão. Ao concluir, cues são persistidas no arquivo permanente e copiadas para a timeline em memória da faixa atual; a projeção volta ao modo automático.
- **Catálogo responsável:** busca serializada com _lyricsGate, User-Agent do projeto, até 4 consultas/20 resultados, 750 ms entre consultas e uma tentativa limitada que respeita Retry-After para resposta 429. Nenhum scraping ou código externo foi copiado.
- **Ajuda:** LiveHelp/Pedidos explica o novo painel e os estados. Controle remoto/mobile permaneceu intocado porque este recurso pertence à janela desktop Pedidos.
- **Testes CI #1237:** offline media SUCCESS; Help coverage SUCCESS; C# static SUCCESS; Worker 54/54; formulário de pedidos SUCCESS; Playwright mobile 143/143; native engine SUCCESS; WPF Build SUCCESS; cue timeline SUCCESS; ZIP portátil, Windows x64 e instalador publicados. Nenhum job falhou.
- **Artefatos publicados:** Windows x64 (15341135100), ZIP portátil (15340756328), instalador (15340711334). Disponíveis em Actions > Artifacts no link do CI.
- **Diff revisado:** 11 arquivos, somente documentos, MainWindow.Requests.cs, MainWindow.NextLyrics.cs, LyricsPreviewService.cs, MainWindow.Help.cs e testes. MainWindow.xaml, Biblioteca/lista principal, histórico, modelo SongRequest/pedidos.json, Worker/formulário, player/serviço de áudio/roteamento, NextMusicTab, Bíblia, Estúdio, RemoteControlServer/mobile e integração compartilhada Holyrics ficaram fora do diff.
- **Limitações e pendências manuais:** o CI usa resultados sintéticos e não prova a disponibilidade real do LRCLIB na rede do operador. Confirmar no PC uma busca, uma associação LRC, um texto-only com marcações e a reprodução/projeção do vídeo correto; revisar os tempos aproximados. Links não-YouTube não têm ID exato para esta associação. Não foi realizado teste físico do projetor/Holyrics nesta sessão.

## NOVO INCIDENTE — erro ao iniciar o pacote portátil Windows #1255 (30/11/2026)

### Relato do usuário / evidência
- **Relato do usuário:** baixou o pacote portátil de Windows, extraiu/abriu e, ao executar, aparece uma janela de aviso do Lyravoxen.
- **Captura recebida:** 30/11/2026, aproximadamente 23:46 (relógio do Windows na imagem). A mensagem visível é: `Ocorreu um erro inesperado, mas o programa continua aberto. Exception has been thrown by the target of an invocation.` O aviso orienta usar 📋 Relatório. Ao fundo aparece a tela compacta de inicialização/splash, não a interface principal claramente carregada.
- **Fato confirmado:** essa frase é apenas a mensagem externa de uma `TargetInvocationException`; não revela a causa original. O `App.xaml.cs` registra `args.Exception` completo em `AppLog.Error("Erro inesperado", args.Exception)`. `Exception.ToString()` preserva InnerException e stack trace no arquivo de log.
- **Local do log no PC:** `%LOCALAPPDATA%\Lyravoxen\logs\lyravoxen-20261130.log` (ou o arquivo de data mais recente). A pasta é criada pelo AppLog quando o aplicativo inicia. O botão 📋 Relatório só fica acessível se a janela principal tiver aberto; se continuar apenas no splash, buscar o arquivo pelo caminho acima usando Win+R/Explorador.
- **Inspeção do artefato #1255:** o arquivo baixado do artifact ID `15341912223` foi aberto e a ZIP interna `Lyravoxen-Windows-x64-portable.zip` foi inspecionada. Foram confirmados `Lyravoxen.exe`, `Lyravoxen.dll`, `Lyravoxen.deps.json`, `Lyravoxen.runtimeconfig.json`, assemblies .NET/WPF, assemblies .NET WebView2, `WebView2Loader.dll` e `lyravoxen_adblock.dll`. Isso confirma que os arquivos principais estão presentes no pacote; não confirma a disponibilidade do WebView2 Runtime compartilhado do Windows nem a causa da exceção.
- **Workflow base:** [Windows build #1255 SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46340662456), commit de código `444baad3c1bea6d884239fc42705b0efb01174ad`. A aprovação automatizada não detecta dependências ou dados específicos do PC do usuário.
- **Backup criado antes de investigar:** branch `backup/portable-startup-failure-2026-11-30-444baad`, baseada exatamente no commit `444baad`. Backup anterior `backup/pre-live-bible-studio-2026-11-29-479d5b0` permanece intacto.
 
### Diagnóstico técnico preservado (sem hipótese tratada como causa)
- O handler de exceção global está em `src/Lyravoxen.Desktop/App.xaml.cs`, linhas 95–102; grava a exceção completa e mostra somente `args.Exception.Message`.
- O relatório usa `AppLog.BuildReport()`, que lê os dois logs mais recentes, até 300 linhas, e adiciona diagnóstico de reprodução.
- A criação da janela começa pelo `StartupUri="MainWindow.xaml"`. O construtor `MainWindow()` chama `InitializeComponent()`, inicializa componentes e lê as configurações/biblioteca local antes da interface abrir. A falha pode estar na construção XAML, em inicializador, em arquivo de dados/configuração do PC ou numa dependência; só o InnerException/stack trace identifica.
- O WebView2 foi identificado como dependência instalada no PC: o ZIP contém os assemblies de integração e o loader, mas não empacota o runtime Evergreen compartilhado do Windows. É uma possibilidade a verificar no relatório, não causa confirmada.
- Não há evidência suficiente para culpar o redesign do Estúdio/Bíblia, as cues, o motor nativo, nem o WebView2. Não fazer correção aleatória.

### Próxima ação obrigatória antes de alterar código
1. Obter o log `%LOCALAPPDATA%\Lyravoxen\logs\lyravoxen-20261130.log` do computador afetado, de preferência anexado como arquivo ou colado integralmente. Se a interface abrir depois de clicar OK, usar 📋 Relatório e colar Ctrl+V; caso contrário, abrir a pasta acima, abrir o log mais recente no Bloco de Notas e copiar as últimas linhas, incluindo a entrada `Erro inesperado`.
2. Identificar a InnerException, stack trace e primeiro frame do Lyravoxen. Separar erro de inicialização de ambiente do Windows, dados antigos em AppData ou regressão de código.
3. Reproduzir e criar correção mínima na branch de trabalho, mantendo as duas branches de backup. Acrescentar teste/diagnóstico que valide o cenário.
4. Rodar CI completo e gerar novo pacote portátil/instalador; só então pedir novo teste físico.

### Estado desta investigação
- [x] Captura examinada e mensagem exata identificada.
- [x] Código do handler global e local de gravação do log confirmados.
- [x] ZIP portátil #1255 inspecionado: executável e dependências distribuídas estão presentes.
- [x] Backup `backup/portable-startup-failure-2026-11-30-444baad` criado.
- [ ] Receber log de erro/InnerException do PC.
- [ ] Confirmar se a interface principal abre após fechar o aviso e se WebView2 Runtime está instalado.
- [ ] Corrigir causa real, testar e gerar pacote corrigido.
- **Nenhum código do aplicativo foi alterado nesta investigação até receber a evidência do log.**

---

## ADENDO — causa exata e correção do bloqueio no portable (30/11/2026)

### Evidência enviada pelo usuário
- Arquivo de diagnóstico recebido: `lyravoxen-20261130.log`.
- O log registra repetidamente `System.Reflection.TargetInvocationException` com `System.NullReferenceException` interna.
- Primeiro frame da aplicação: `Lyravoxen.MainWindow.LyricsProjectionMode_Checked(...)` em `MainWindow.LyricsEditor.cs:578`.
- A cadeia mostra que isso acontece durante `MainWindow.InitializeComponent()`, enquanto o WPF carrega `MainWindow.xaml`, antes do construtor avançar para a inicialização do editor.
- Acesso que causou a exceção: `ManualLyricsBox.Text` dentro de `LyricsProjectionMode_Checked`.
- Causa confirmada: `AutoLyricsProjectionToggle` tinha `IsChecked="True"` declarado diretamente no XAML. A mudança da propriedade dispara o evento `Checked` ainda durante a construção da árvore XAML, antes do elemento `ManualLyricsBox` (declarado mais abaixo) existir. Não é falha do WebView2 Runtime nem falta de DLL no ZIP.
- Arquivo do usuário foi anexado à conversa como log de diagnóstico (30/11/2026).

### Correção aplicada na branch
- Commit `78320b78d2307d74f3bc3aed8a4fea15a9b99dec` em `MainWindow.LyricsEditor.cs`: campo `_lyricsProjectionUiReady`; só fica `true` no fim de `InitializeLyricsEditor()`, após `InitializeComponent()` ter construído os controles; eventos `LyricsProjectionMode_Checked` e `LyricsProjectionMode_Unchecked` agora retornam enquanto a UI não estiver pronta ou durante a sincronização programática do toggle.
- Commit `082122cf307309e5fa00c33175b12f5cddfe1ca5` em `MainWindow.xaml`: removido `IsChecked="True"` do `AutoLyricsProjectionToggle`. O valor inicial automático passa a ser aplicado por `SyncLyricsProjectionModeControl()` depois que os elementos existem, protegido por `_updatingLyricsProjectionToggle`.
- Commit `cb8c923019ceb23598ca342697b698d5f0c57036` em `tests/csharp_lint.py`: regressão estática verifica declaração/atribuição de pronto, guard nos dois eventos, ausência de `IsChecked="True"` e ordem `InitializeComponent()` antes de `InitializeLyricsEditor()`.
- O C# static check passou no workflow #1266; protocolo de continuidade, testes offline, Help coverage, Worker, formulário de Pedidos e controle remoto também passaram.
- CI #1266: [Windows build](https://github.com/jabesguitar/Lyravoxen/actions/runs/46346820364), commit `cb8c923`. O job Linux terminou SUCCESS e o job Windows começou; a última leitura vista estava em `Build native adblock engine` (em andamento), ainda antes de `dotnet publish`, testes de timeline e empacotamento.
- **Não há novo portátil corrigido disponível ainda.** O ZIP anterior #1255 é o que falha e não deve ser reutilizado.
- Backups continuam preservados: `backup/portable-startup-failure-2026-11-30-444baad` (base #1255) e `backup/pre-live-bible-studio-2026-11-29-479d5b0`.

### Próximo passo
- Concluir o build Windows do commit corrigido; se falhar, corrigir o erro do CI antes de liberar.
- Após sucesso completo, conferir os artefatos #1266 (ou run subsequente do mesmo HEAD), obter o ZIP portátil e só então instruir o usuário a testar.
- Ao abrir, confirmar que a interface principal aparece sem a exceção. A CI compila o WPF, mas a execução física na máquina do usuário continua necessária.

---
