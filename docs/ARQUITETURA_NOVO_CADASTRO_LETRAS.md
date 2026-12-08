> **Protocolo obrigatório:** leia [AGENTS.md](../AGENTS.md), [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md), [histórico](HISTORICO_CADASTRO_LETRAS.md) e [escopo](ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md) antes de trabalhar. Registre o próximo passo no GitHub antes de implementar.

# Arquitetura do novo Cadastro de Letras

**Estado:** plano técnico registrado antes da reconstrução da interface.  
**Autorização:** reconstruir somente a aba Cadastro de Letras; atualizar a área Letras do controle móvel e a Ajuda; preservar todas as outras áreas.

## 1. Auditoria do código atual

### Núcleo preservável
- `LyricsEditorDraft` mantém snapshot isolado de título, autor, intérprete, texto-fonte, cues, seções, ordem e ajustes temporais.
- `CommitTo` grava o snapshot em `LibraryVideo` apenas no fluxo explícito Salvar.
- Cancelar edição restaura o estado persistido e recalcula a projeção ativa sem comandos Play/Pause/Stop/Seek.
- `LyricsStructureAnalyzer` separa blocos-fonte de ocorrências na sequência. Repetições textuais podem compartilhar um bloco sem duplicar a letra.
- Importação OpenLyrics, LRC, SRT, TXT e OpenSong tem testes; OpenSong V2/C1/B1/P1/I1/T1 foi corrigido e validado no CI #1103.

### Problemas comprovados
1. Pesquisa, metadados, texto, importação/exportação, sequência, timeline, marcação e reconhecimento disputam atenção na mesma tela.
2. A lista é plana (um item por slide/cartão) e não deixa clara a hierarquia seção → ocorrência → slides.
3. `MoveSelectedLyricsCard` move apenas um cartão; uma estrofe com vários slides pode ser desmembrada.
4. Repetição já cria ocorrência ligada ao bloco-fonte, mas isso não é evidente na UI.
5. Remote Letras tem estado, Auto/Manual, anterior/próximo, lista, projeção por toque e colagem; porém, ao alterar draft, o celular informa que salvar/descartar deve ocorrer no PC.
6. `RegisterHelp` descreve a interface anterior.
7. Identificação de estrofes é heurística: marcadores/repetições são pistas, blocos incertos precisam de revisão; Whisper é incremental durante playback, não forced alignment completo.

## 2. Experiência desktop proposta

Fluxo progressivo em três etapas:

### A. Encontrar / Importar
- Título, autor/compositor e intérprete independentes.
- Busca por título/intérprete com prévia antes de aplicar.
- Colagem de letra completa como entrada simples.
- Importação de arquivos e fontes externas; exportação e ferramentas menos comuns ficam recolhidas.
- Preservar fonte, copyright, CCLI e autoria quando presentes.
- SongSelect permanece no fluxo oficial do assinante; não automatizar login nem contornar APIs/licenças.

### B. Organizar
- Letra-fonte íntegra e editável, separada da ordem de execução.
- Parser sugere verso, coro, ponte, intro/final e repetições; partes ambíguas são sinalizadas para revisão.
- Mostrar grupos/ocorrências; slides de uma ocorrência permanecem juntos.
- Reordenar a **ocorrência inteira**, não um cartão isolado.
- Repetir cria nova ocorrência ligada ao mesmo bloco-fonte.
- Ações principais: organizar, repetir e mover; ferramentas avançadas recolhidas.

### C. Sincronizar / Projetar
- Prévia ampla do slide atual e do próximo.
- Modos Automático e Manual explícitos.
- Manual: selecionar/projetar bloco, marcar início e navegar.
- Automático: cues salvos ou Whisper incremental local, quando aplicável.
- Timeline e ajuste de ritmo em painel avançado com prévia, aplicar e cancelar.
- Estado legível: sincronizado, sem tempo ou precisa revisar.

**Persistência:** barra inferior permanente com estado do rascunho, Salvar cadastro e Cancelar edição. Somente Salvar confirma na biblioteca. Edição não pausa, reinicia ou reposiciona o player.

## 3. Controle remoto — apenas Letras

- Mostrar música atual, metadados resumidos, estado do rascunho, prévia atual/próxima e sequência agrupada.
- Manter Auto/Manual, anterior/próximo, projeção por toque e comandos de marcação.
- Permitir colar/substituir letra da música atual.
- Adicionar Salvar cadastro e Descartar rascunho no telefone, com confirmação no descarte.
- Acrescentar repetir/mover ocorrência se couber na operação móvel.
- Busca detalhada, importação de arquivos e edição longa permanecem no desktop.
- Alterar somente `p-lyrics` e `renderLyricsState`; não tocar Bíblia, Ao vivo geral, Próxima Música, Pedidos ou restante do Remote.

## 4. Arquivos previstos

**Desktop:** `MainWindow.xaml` somente na seção `ManualSyncTab`; `MainWindow.LyricsEditor.cs`; `Models/LyricsStructureAnalyzer.cs` e helper puro de sequência se necessário; serviços de importação/catálogo somente mediante necessidade comprovada.

**Remote:** `MainWindow.Remote.cs` rotas Letras; `MainWindow.RemoteLive.cs` estado/save/discard/repeat/move; `Services/RemoteControlServer.cs` somente `p-lyrics` e `renderLyricsState`; `tests/js/phone.test.mjs`.

**Help/testes:** `MainWindow.Help.cs` somente `RegisterHelp`; `tests/Lyravoxen.TimelineTests/Program.cs`; `tests/help_coverage.py` e `tests/continuity_guard.py`.

## 5. Áreas protegidas

Não alterar:
- `NextMusicTab`, `MainWindow.NextMusic.cs`, busca/navegador/preparação da Próxima Música.
- Player geral, streaming, failover/rede e comandos Play/Pause/Stop/Seek.
- Biblioteca Offline, Pedidos, Bíblia, temas, navegação global, marca/ícone, projeção compartilhada e integração Holyrics compartilhada.
- Áreas do Remote fora de `p-lyrics`.

Comparar diff antes/depois de cada commit. Se uma dependência exigir mudança externa, registrar justificativa e isolar o menor diff antes.

## 6. Testes de aceite

1. Operador entende o fluxo sem treinamento e sem dezenas de botões visíveis.
2. Busca/colagem/importação preservam texto original e metadados.
3. Partes incertas são marcadas para revisão.
4. Repetir aponta para o mesmo bloco; mover ocorrência move todos seus slides juntos.
5. Save/Cancel preservam snapshot e não comandam o player.
6. Auto/Manual e projeção são previsíveis no desktop e celular.
7. Remote Letras conclui ciclo básico de draft e projeção.
8. Help corresponde aos rótulos e fluxos reais.
9. Build Windows, timeline, Help coverage, mobile Playwright, portable ZIP e installer passam.
10. Diff prova que Próxima Música e outras áreas protegidas não foram alteradas.
11. Roteiro de teste real com projetor/Holyrics acompanha a entrega.

## 7. Autoria e decisões

- **Pedido do usuário:** reconstruir só Cadastro de Letras, estudar referências, atualizar Remote Letras e Ajuda, preservar o restante e registrar antes de agir.
- **Direção técnica do agente:** três etapas, reordenação por ocorrência inteira e controles móveis de salvar/descartar. É uma proposta de implementação derivada da autorização, não uma citação literal do pedido.
- **Fora do escopo:** qualquer mudança em Próxima Música e áreas protegidas.

## Atualização de arquitetura — bancada única após feedback de 29/11/2026

**Estado:** segunda remodelagem visual implementada na branch, validação automatizada pendente no CI.

### Motivo da revisão
O usuário rejeitou a primeira versão de três etapas: apesar de mais organizada no código, a tela ainda exigia navegar por sub-abas e procurar as ações. A captura real mostrou uma entrada de texto ampla, sequência fora do contexto imediato e metadados Autor/Compositor adicionais que o usuário não queria na busca.

### Nova composição
- Uma única bancada: identificação/pesquisa no topo; letra original à esquerda; sequência, prévia e projeção à direita; salvamento sempre visível.
- Busca principal usa Título + Intérprete, preservando a pesquisa LRCLIB, prévia e importação de texto ou letra temporizada.
- Ações avançadas (fontes externas, arquivos, Whisper, ajuste fino, sync) continuam disponíveis em expansores recolhidos; não foram removidas.
- Autor/Compositor não aparece como campo no Ao Vivo nem no Estúdio. O MusicComposerBox e LyricsComposerNameBox permanecem ocultos para manter compatibilidade com modelos, histórico e metadados recebidos/importados.
- O Remote Letras mostra Título e Intérprete e agora também permite marcar o início do bloco selecionado enquanto há música tocando.
- Ajuda foi atualizada para explicar a bancada única, a busca com dois campos, navegação, projeção, marcação remota e salvamento.

### Pendências de validação
- CI Windows completo, Test cue timeline, Help coverage, C# static, Worker e mobile Playwright.
- Verificar o clique em bloco, teclas, modo Auto/Manual, marcação no telefone, save/discard e preservação do transporte da música.
- Teste manual de palco com mídia real e Holyrics permanece pendente do usuário; não é substituído por Playwright.