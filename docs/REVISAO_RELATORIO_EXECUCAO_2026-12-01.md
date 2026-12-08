> Antes de continuar, leia `AGENTS.md` e siga o protocolo de continuidade obrigatório deste repositório.

# Revisão do relatório de execução — 01/12/2026

**Fonte examinada:** relatório fornecido pelo usuário em `Texto colado(10).txt`, mais três capturas de tela anexadas na mesma mensagem.  
**Versão informada no relatório:** compilada em 01/12/2026 às 04:45.  
**Ambiente:** Windows 10 (build 19045), 64 bits, 4 núcleos, sem AVX2.  
**Branch auditada:** `feature/lyrics-structure-fast-sync`.  
**HEAD auditado:** `c77cc57dfe026043be18845a98c531752167e873`.

## Resultado geral

Não há no trecho de relatório fornecido evidência de encerramento inesperado do Lyravoxen, exceção fatal não tratada ou falha de inicialização. O aplicativo iniciou repetidamente, ativou o controle remoto na porta 5280, criou backups, consultou 20 versões bíblicas do Holyrics e conseguiu projetar diversas referências.

Há, porém, ocorrências reais a investigar na integração com Holyrics e uma ausência de sincronização na faixa que estava selecionada ao gerar o relatório. As capturas também mostram um aviso de versão de letra diferente e uma dica de interface muito estreita; esta última não deve ser confundida com defeito confirmado do editor.

## Checklist de ocorrências

### 1. Timeout na integração Holyrics — confirmado
- Evidência: relatório, linha 15: requisição cancelada ao atingir `HttpClient.Timeout` de 8 segundos.
- Código auditado: `src/Lyravoxen/Integration/HolyricsClient.cs` configura o cliente HTTP com timeout de 8 segundos e `ShowBibleVerseAsync` consulta/limpa apresentações rápidas antes de enviar `ShowVerse`.
- Interpretação: a chamada ao Holyrics não respondeu dentro do limite configurado naquela tentativa. A projeção voltou a funcionar depois, portanto não foi uma indisponibilidade contínua.
- Próximo teste: repetir a navegação bíblica observando se o Holyrics está ocupado e registrar se o timeout ocorre ao consultar, fechar ou projetar.

### 2. Resposta “Holyrics: No presentation available” — confirmada
- Evidência: relatório, linhas 196 e 270–271.
- Há projeções bem-sucedidas antes e depois dessas ocorrências; por isso a integração não estava totalmente indisponível.
- Código auditado: `ShowBibleVerseAsync` usa `ShowVerse` com `quick_presentation=true`, após limpar apresentações rápidas antigas.
- Interpretação: o Holyrics recusou algumas tentativas por não haver apresentação disponível naquele instante. O relatório sozinho não determina se a causa foi estado interno do Holyrics, corrida durante a limpeza ou disponibilidade da apresentação.
- Próximo teste: repetir com Holyrics aberto e pronto para apresentar, comparar com o cenário sem apresentação aberta e guardar o log do Holyrics no mesmo horário.

### 3. Consultas repetidas de capítulos bíblicos — observadas; causa ainda não comprovada
- Evidência: sequências de “Carregando” para o mesmo capítulo em intervalos muito curtos, por exemplo Gênesis 10, Salmos 25, Lucas 10, 1 Crônicas 1, 1 Timóteo 1, Mateus 28 e Lucas 15.
- Algumas consultas duplicadas podem ser consequência de seleção sincronizada entre listas, prévia e projeção; o relatório não prova que geraram conteúdo errado.
- Próximo teste: instrumentar os eventos de seleção/carregamento com identificador de solicitação e verificar se uma ação do usuário gera mais de uma chamada efetiva. Não alterar a navegação antes de confirmar.

### 4. Faixa atual sem cues sincronizadas — confirmado no instante do relatório
- Evidência: linhas 308–315: `Frases temporizadas carregadas: 0`, posição 00:00, player state 5, reprodução pretendida `False`, sonda do YouTube OK e nenhuma cópia offline correspondente.
- Interpretação: no momento da geração do relatório, a faixa `- Videoletra — Tua presença` estava carregada, mas não havia reprodução pretendida nem cues temporizadas. O estado 5 do player YouTube é compatível com vídeo em estado “cued”/preparado, não com reprodução efetiva.
- A sonda do YouTube estava OK; portanto não há evidência de falha de conexão naquele instante.
- Existem 11 arquivos locais válidos, mas nenhum foi identificado como cópia correspondente a essa faixa. Isso não significa que os 11 arquivos estejam inválidos.
- Próximo teste: confirmar se existe ficha sincronizada para o VideoId exato de “Tua presença”; se não existir, conferir se há uma única ficha inequívoca por título/intérprete e se há arquivo offline correspondente.

### 5. Possível extração incorreta de metadados do pedido — suspeita, não confirmada
- Evidência: linha 279 registra o nome `- Videoletra — Tua presença`; a linha 309 repete a mesma composição como faixa atual.
- O prefixo `- Videoletra` parece poder ser parte do título do vídeo, e não o título real da música. Se for metadado extraído do título do YouTube, pode prejudicar a busca de letra e o casamento com a Biblioteca.
- O relatório não contém o URL/VideoId nem o título/canal original do YouTube; por isso não é possível afirmar qual campo foi interpretado incorretamente.
- Próximo teste: comparar o título e o canal originais do vídeo com os campos Título/Intérprete preenchidos pelo Lyravoxen antes de corrigir o parser.

### 6. Versão bíblica local diferente da versão enviada ao Holyrics — comportamento identificado, não erro comprovado
- Evidência: linhas 17–19, 65–71 e demais entradas indicam prévia local `Almeida 1911 histórica` e saída `Almeida Revista e Corrigida (ARC) — Holyrics`.
- A interface e os logs distinguem as duas versões. O texto da prévia local pode, portanto, não ser idêntico ao texto projetado pela ARC instalada no Holyrics.
- Não alterar isso como defeito sem decisão explícita sobre qual versão deve ser a fonte visual da prévia.

### 7. Captura do Cadastro de letras — aparência de dica flutuante estreita; confirmar antes de alterar
- Evidência: captura `image(20261201-040416).png` mostra uma caixa estreita com o texto de ajuda sobre o rascunho, ao lado dos botões Cancelar/Salvar.
- O XAML contém ToolTips nos textos do rodapé (`Rascunho não salvo...` e `ManualSyncProgressText`). A captura pode mostrar um ToolTip aberto e comprimido, e não necessariamente o painel de edição ou a largura real da coluna.
- Próximo teste: mover o cursor para fora da área, aguardar o ToolTip desaparecer e tirar outra captura. Só então decidir se há problema real de dimensionamento do painel.
- Não alterar a estrutura da aba nem o layout aprovado antes dessa confirmação.

### 8. Validação de referência bíblica — comportamento correto observado
- Evidência: captura `image(20261201-040128).png` mostra `1 Timóteo`, capítulo `100` e a mensagem `Capítulo inválido. Digite de 1 a 6.`
- A validação está correta; não registrar como bug.

### 9. Versão do Windows e AVX2 — observação de compatibilidade
- O computador tem 4 núcleos e não informa suporte AVX2.
- Isso não impediu a inicialização, o controle remoto nem as projeções bíblicas observadas.
- Pode afetar desempenho/compatibilidade do motor Whisper nativo. O relatório não mostra teste do Whisper nem erro de reconhecimento; não classificar como falha comprovada.

## Validação da compilação e artefatos

- GitHub Actions Windows build #1418: **SUCCESS** no HEAD `c77cc57dfe026043be18845a98c531752167e873`.
- Jobs `cloud-worker-tests` e `build`: ambos concluídos com sucesso.
- Artefatos publicados e não expirados na consulta:
  - Portable: [Lyravoxen-Windows-x64-portable](https://github.com/jabesguitar/Lyravoxen/actions/runs/46577533212/artifacts/15453467199)
  - Windows x64: [Lyravoxen-Windows-x64](https://github.com/jabesguitar/Lyravoxen/actions/runs/46577533212/artifacts/15453482455)
  - Instalador: [Lyravoxen-Installer-Windows-x64](https://github.com/jabesguitar/Lyravoxen/actions/runs/46577533212/artifacts/15453577053)
- A CI comprova build e verificações automatizadas, não substitui teste manual de Holyrics, YouTube, sincronização real ou comportamento da interface no PC.

## Limite desta revisão

Nenhum arquivo de código foi alterado nesta revisão. Foram analisados o relatório, as capturas e os trechos correspondentes do código-fonte. Não declarar resolvidos os itens 1–5 sem reprodução e teste específico.

## Próxima ação recomendada

Priorizar:
1. Reproduzir e diagnosticar o timeout e “No presentation available” no Holyrics.
2. Conferir o VideoId e a ficha sincronizada da faixa “Tua presença”.
3. Confirmar os metadados originais do vídeo “Videoletra — Tua presença”.
4. Repetir a captura do Cadastro de letras sem ToolTip aberto.
5. Investigar as consultas bíblicas duplicadas somente após instrumentar os eventos.

Preservar as funções aprovadas e fazer backup antes de qualquer correção de código.


## 01/12/2026 — Nova captura: erro ao tocar pedido preparado
- Captura `image(20261201-045451.png)`: `Index was outside the bounds of the array` ao tocar próxima. A interface mostrava 69 frases preparadas por `UseCatalogLyrics_Click`; isso era sugestão de catálogo ainda não salva, não prova de sincronização salva.
- Implementado fluxo de autoplay para Tocar a próxima, correspondência única Biblioteca+arquivo permanente, metadados da ficha salva prevalecendo, isolamento de falhas secundárias do editor/histórico e logging completo de etapa/stack trace.
- Adicionada caixa Conferir/editar; sincronização salva fica marcada/desabilitada até conferência explícita. Ajuda atualizada.
- Backup `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d` preservado.
- CI #1425 SUCCESS: https://github.com/jabesguitar/Lyravoxen/actions/runs/46581842309. A origem exata do IndexOutOfRange ainda depende de reprodução no PC se voltar a ocorrer.
- Teste manual com pedido real ainda pendente.

## 01/12/2026 — Correção definitiva do carregamento automático de letras sincronizadas
- **Evidência nas novas capturas:** ao preparar pedidos e tocar a próxima, a interface exibia `Letra sincronizada no catálogo: ...`, mas o player informava `YouTube tocando. Nenhuma letra sincronizada foi carregada.` e a prévia permanecia em `Aguardando a próxima frase...`.
- **Causa confirmada no código:** `LoadVideoAsync` só convertia resultados `LyricsAvailability.Library` em cues de reprodução. Resultados `LyricsAvailability.Synced` do LRCLIB eram exibidos como sugestão (`UseCatalogLyricsButton`) e não eram copiados para `_currentVideo.Cues` / `_cues`, que é a lista consumida pelo temporizador de projeção. Na carga direta de YouTube, o caminho de carregamento também não chamava o resolvedor do catálogo; a verificação posterior apenas mostrava o resultado.
- **Correção:** o carregamento compartilhado consulta a prévia já preparada para Pedidos/Próxima ou consulta biblioteca/catálogo para link direto. Uma sincronização de catálogo só é aplicada automaticamente se vier temporizada (2+ cues), com título identificado e intérprete/versão confirmados (`ArtistMatches`). Os cues entram no mesmo `_cues` que o timer usa para projetar; não é necessário buscar, confirmar ou importar manualmente outra vez.
- **Todos os caminhos:** Pedidos → Preparar próxima → Tocar a próxima; Próxima música → Preparar → Tocar a próxima; Carregar YouTube diretamente. O controle remoto usa a mesma rotina `LoadVideoAsync` ao mandar tocar uma faixa; o texto de retorno da verificação remota também foi ajustado para indicar quando a sincronização já será aplicada automaticamente.
- **Proteção contra letra errada:** correspondência ambígua, letra sem tempos ou catálogo sem confirmação do intérprete não é aplicada automaticamente. Nesses casos a sugestão continua disponível para conferência. Quando a sincronização do catálogo é carregada, o controle aparece como `Usar sincronização do catálogo`, marcado e protegido; `Conferir / editar esta sincronização` abre o rascunho. Desmarcar para suspender exige entrar na conferência. Salvar cadastro grava explicitamente a revisão; a ficha original não é substituída apenas por carregar o vídeo.
- **Metadados:** intérprete e título existentes não são sobrescritos. Metadados sugeridos do catálogo só preenchem campos vazios.
- **Projeção:** os cues são entregues ao motor antes do player iniciar quando a consulta está pronta; se a busca termina depois do início do vídeo, a mesma rotina adota os cues e alinha a frase à posição atual. Falhas no painel de edição são isoladas e não devem bloquear o motor de projeção.
- **Ajuda:** `MainWindow.Help.cs` atualizada para documentar o comportamento em Carregar YouTube, Pedidos, Próxima música e controle móvel.
- **Regressão:** `tests/csharp_lint.py` agora exige que Carregar YouTube consulte o catálogo, que a prévia preparada entre no motor de cues, que o resultado LRCLIB confirmado seja aplicado e que a UI diferencie catálogo de ficha salva.
- **Backup imediatamente anterior a esta correção:** `backup/pre-auto-catalog-playback-sync-2026-12-01-5fb36e3` (commit `5fb36e3dba70859408a8f0607e4be2485a118bca`). Backup anterior também preservado: `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d` (commit `d057b0df050dd988e9fc206022a834cbd3d9b202`).
- **Commits desta rodada:** implementação principal `c614b755ef8f9d91b431183bee7b89212c67b343`; ajuda `0603e1d48adccdaba79fbc34ef23ac453fdf4010`; isolamento das falhas de UI e retorno do controle remoto `dd96cfa11c056436344348ff83ff55b12a6a49e7`.
- **CI final #1430:** SUCCESS — run `46685071079`, commit `4aa3ce2b470cafbc2e3647899c7ae122eb6e63e7`. Jobs `cloud-worker-tests` e `build` SUCCESS. Continuidade, testes offline, cobertura da Ajuda, C# estático, Worker, formulário público, controle móvel, compilação WPF, motor nativo, timeline, portable, Windows x64 e instalador passaram. A falha intermediária #1427 foi apenas o teste de texto da Ajuda; corrigida e validada em #1430.
- **Artefatos #1430 publicados e verificados como não expirados:** Portable ID `15507168825`; Windows x64 ID `15509490138`; Instalador ID `15510030202`. Links: [Portable](https://github.com/jabesguitar/Lyravoxen/actions/runs/46685071079/artifacts/15507168825), [Windows x64](https://github.com/jabesguitar/Lyravoxen/actions/runs/46685071079/artifacts/15509490138), [Instalador](https://github.com/jabesguitar/Lyravoxen/actions/runs/46685071079/artifacts/15510030202).
- **Teste real pendente:** a CI não reproduz a conta/sessão real do YouTube nem o conteúdo dos pedidos do usuário. Após a compilação final, validar uma faixa sincronizada em Pedidos, uma em Próxima música e uma pelo botão Carregar YouTube. O teste é apenas para confirmar a integração no PC; a correção do caminho de código não depende de ação manual de buscar/confirmar letra.
- **Escopo protegido:** não redesenhar Bíblia, Holyrics, biblioteca offline, formulários, layout global ou outras abas. Não alterar a página do controle remoto além da mensagem de status, pois ela já aciona o mesmo caminho de reprodução.
- **Etapa atual:** implementação e CI #1430 concluídas; a versão portátil está publicada. Falta somente o teste operacional no PC com uma faixa de Pedidos, uma da Próxima música e um link direto. Não é necessário buscar ou confirmar a letra manualmente; o teste serve para verificar a projeção real.

## Adendo — cronologia das capturas versus CI #1431 (01/12/2026)
- As capturas anexadas mostram 12:36 e 12:38; o relatório foi gerado às 12:43:42 e identifica a versão local como compilada às 05:28.
- A alteração funcional de sincronização automática entrou na CI #1430, iniciada às 12:56:10 e concluída às 13:01:03. A #1431 terminou às 13:06:40 no commit documental `5ba7990`, recompilando o código aprovado.
- O relatório antigo registra zero frases temporizadas na faixa Calmaria. Isso confirma a falha na versão antiga; não testa a #1430/#1431.
- A auditoria do código atual confirma os caminhos de Pedidos, Próxima música e Carregar YouTube para o carregamento comum, com filtros de correspondência e cues temporizados. A Ajuda PC/celular já cobre o comportamento.
- **Pendente:** executar Portable #1431 (artefato `15509735916`) nos três caminhos. CI não substitui execução real do YouTube, pedidos e saída de projeção.
- As artes/vídeos das capturas não parecem corresponder aos nomes editados, mas não há URL/VideoId para confirmar. É um alerta para verificar no teste, não uma causa provada.
- Nenhuma alteração de código ocorreu nesta auditoria.
