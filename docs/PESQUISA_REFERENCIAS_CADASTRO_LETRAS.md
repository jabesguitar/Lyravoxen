> **Protocolo obrigatório:** antes de qualquer trabalho, leia [AGENTS.md](../AGENTS.md), [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md), [histórico](HISTORICO_CADASTRO_LETRAS.md) e [escopo](ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md). Registre o próximo passo no GitHub antes de implementar.

# Pesquisa comparativa — reconstrução do Cadastro de Letras

**Data:** 28/11/2026  
**Estado:** pesquisa documental concluída; implementação visual ainda não iniciada.

## Objetivo

Comparar fluxos reais de criação, edição, organização, sincronização e projeção de letras em FreeShow, OpenLP, ProPresenter, EasyWorship, WorshipTools Presenter, CCLI SongSelect, Letras.mus.br e Holyrics. O objetivo é extrair padrões de interação adequados ao Lyravoxen, não copiar interfaces, marcas, conteúdo ou código de terceiros.

## Comparação

### FreeShow

- Repositório oficial público ChurchApps/FreeShow, licença GPL-3.0.
- Quick Lyrics oferece um único campo de texto, permite metadados por linhas como Title=, Author=, CCLI=, Copyright=; identifica grupos com marcadores [Verse], [Chorus] etc.; pode tentar classificar grupos automaticamente; tem opção para limitar linhas por slide.
- A visualização permite Grid, Simple, List e Lyrics. A edição usa texto e slides, com divisão/junção.
- O FAQ documenta que CCLI descontinuou a API para novas integrações, então o fluxo é copiar do SongSelect e colar no Quick Lyrics.
- **Lição para Lyravoxen:** uma entrada simples e estruturada por texto é melhor que dezenas de controles ou cadastro manual de cada frase.
- **Limite:** GPL-3.0; não reutilizar código sem resolver formalmente compatibilidade de licença. Como o Lyravoxen não tem arquivo LICENSE na raiz, não presumir compatibilidade.
- Fontes: https://github.com/ChurchApps/FreeShow ; https://freeshow.app/docs/show ; https://freeshow.app/docs/show-type ; https://freeshow.app/docs/editing ; https://freeshow.app/docs/views ; https://freeshow.app/docs/faq

### OpenLP

- Projeto aberto com licença GPL-3.0-or-later; repositório oficial: https://gitlab.com/openlp/openlp
- O editor separa letra em grupos/versos nomeados por códigos como V1, V2, C1; a ordem de exibição fica em campo distinto, por exemplo V1 C1 V2 C1 V3 C1. Assim, refrões podem reaparecer na execução sem duplicar o texto original.
- A música guarda autores, tópicos, livro, tema, informações de copyright, número CCLI e comentários.
- Importa formatos de vários programas de apresentação, inclusive OpenLyrics, SongSelect, EasyWorship e ProPresenter.
- **Lição:** manter biblioteca de blocos separada da sequência de execução e preservar metadados e direitos.
- **Limite:** o editor tradicional tem muitos campos; usar o modelo conceitual, não reproduzir sua densidade.
- Fontes: https://manual.openlp.org/songs.html ; https://manual.openlp.org/introduction.html ; https://openlp.org/blog/2019/05/01/openlp-now-licensed-under-gpl-version-3.html ; https://gitlab.com/openlp/openlp

### ProPresenter

- Produto comercial; não foi identificado repositório oficial de código open source.
- Reflow Editor mostra texto em linhas no painel esquerdo e miniaturas de slides no painel direito. A pessoa edita o texto linear e confere imediatamente a composição dos slides.
- Grupos/arranjos permitem reorganizar ou repetir partes. A integração SongSelect permite pesquisar por título, autor, palavra ou CCLI, pré-visualizar e importar; os metadados de uso/licença podem compor relatórios CCLI.
- **Lição:** edição textual e prévia de cartões no mesmo contexto; arranjos independentes do texto; importação com prévia e origem/direitos.
- Fontes: https://support.renewedvision.com/hc/en-us/articles/34513457866899-How-to-Use-Reflow-Editor-in-ProPresenter ; https://support.renewedvision.com/hc/en-us/articles/360041815033-SongSelect-and-ProPresenter ; https://www.renewedvision.com/propresenter/media-and-slides

### EasyWorship

- Produto comercial; não foi identificado repositório oficial open source.
- Song Editor permite título, rótulo de slide (Verse 1, Chorus, Intro) e texto. Ctrl+Enter divide o texto em novo slide. Há modo Words (texto) e Slides (cartões).
- Distingue editar a cópia usada na programação atual de gravar permanentemente na biblioteca de músicas.
- **Lição:** distinguir edição temporária da apresentação e atualização permanente da biblioteca; usar atalho simples para dividir blocos.
- Fontes: https://support.easyworship.com/support/solutions/articles/24000020402-adding-and-editing-songs ; https://help.easyworship.com/EditaSong.html ; https://help.easyworship.com/AddaSong.html

### WorshipTools Presenter

- O Presenter desktop é oferecido no plano gratuito; recursos de Remote móvel, Stage Display e múltiplas saídas estão sujeitos a planos pagos. Não foi identificado repositório oficial de código com licença open source.
- A documentação cobre edição de slides, ajustes de quebras de linha, cue lists, arranjos, sincronização online/offline e importação de SongSelect conforme plano.
- **Lição:** desktop e controle móvel podem ter profundidades diferentes; o celular deve privilegiar ações de execução, seleção e projeção; apresentações precisam continuar operáveis offline.
- Fontes: https://www.worshiptools.com/pt-br/presenter ; https://www.worshiptools.com/pt-br/pricing ; https://www.worshiptools.com/en-us/docs/218-editing-song-slides ; https://www.worshiptools.com/en-us/docs/103-line-breaks ; https://www.worshiptools.com/en-us/docs/24-custom-arrangement

### CCLI SongSelect

- Serviço de pesquisa e conteúdo licenciado, não um editor open source.
- A pesquisa/importação depende da conta e da licença correspondente. Produtos de apresentação preservam número CCLI, título, autor, editora, ano e copyright.
- **Lição:** prévia antes de importar e metadados de direitos preservados. Não contornar autenticação, licenciamento ou indisponibilidade da API.
- Fontes: https://songselect.ccli.com/about/songselect ; https://support.renewedvision.com/hc/en-us/articles/360041815033-SongSelect-and-ProPresenter

### Letras.mus.br

- Site de letras e catálogo, não editor open source.
- Os termos atribuem responsabilidades de direitos autorais e proíbem métodos de prospecção/extração automatizada de dados.
- **Lição:** referência de descoberta manual, não fonte para scraping ou captura automática sem autorização.
- Fonte: https://www.ouvirmusica.com.br/aviso-legal/

### Holyrics

- Software divulgado como gratuito; não foi localizado repositório oficial acompanhado de licença open source, então deve ser tratado como proprietário até evidência em contrário.
- Recursos documentados: biblioteca de músicas, busca por título ou trecho, grupos, descrição dos slides como verso/coro/ponte, ordem de slides sem duplicar texto, histórico de projeção, comentários que aparecem só no retorno e informação de copyright.
- O controle móvel permite navegar repertório, visualizar notas/histórico e iniciar/apoiar a apresentação.
- **Lição:** é a referência mais próxima do cenário real Lyravoxen + Holyrics: letra original separada da sequência, repetição por referência, comentário de retorno e controle móvel.
- Fontes: https://holyrics.com.br/tips/features.html ; https://holyrics.com.br/app.php ; https://holyrics.com.br/tutorial.php ; https://holyrics.com.br/

### Pesquisa pelo termo “Lyravox”

A busca exata encontrou a marca Lyravox de equipamentos de áudio e um app Lyravox Remote para controle de sistemas de som, sem relação aparente com letras ou apresentação. A interpretação mais provável é que o usuário estivesse se referindo ao próprio Lyravoxen. Não é tratado como referência separada.

## Síntese — padrões que valem adaptar

| Necessidade | Referências | Princípio |
|---|---|---|
| Entrada rápida | FreeShow, EasyWorship | Um campo de texto/importação com detecção de grupos |
| Estrutura de blocos | OpenLP, Holyrics | Versos, refrão e ponte com identificadores claros |
| Repetições | OpenLP, ProPresenter, Holyrics | Sequência referencia blocos; não duplica o texto original |
| Edição e prévia | ProPresenter Reflow, EasyWorship | Texto linear e cartões/miniaturas no mesmo contexto |
| Salvamento seguro | EasyWorship | Rascunho da apresentação separado da biblioteca permanente |
| Direitos e autoria | OpenLP, SongSelect, ProPresenter | Título, autor, intérprete, CCLI, copyright e fonte separados |
| Controle móvel | Holyrics, FreeShow, WorshipTools | Ações de operação rápidas; edição profunda no desktop |
| Offline | WorshipTools, Holyrics | Preparação local antes do culto; não depender de rede no palco |

## Proposta do agente — ainda não aprovada como layout

Fluxo sugerido: **Encontrar/Importar → Organizar → Sincronizar/Conferir → Salvar**.

A experiência poderia ter quatro áreas reconhecíveis: identificação da música e obtenção da letra; texto original preservado; blocos e ordem de execução independentes; ensaio/projeção com prévia e controles de tempo. A sequência usaria referências aos blocos para permitir refrões repetidos sem duplicar a letra. O celular receberia apenas os controles apropriados para a operação, e não uma cópia completa do editor desktop.

Esta proposta não está aprovada como design final. A próxima fase deve auditar handlers, modelo, estado de rascunho, remote e Help antes de decidir a implementação.

## Reutilização e direitos

- Não copiar código GPL de FreeShow/OpenLP sem compatibilidade de licença aprovada; a licença do Lyravoxen não está declarada na raiz.
- Não copiar código, gráficos, nomes de controles, conteúdo ou ativos de produtos proprietários.
- Não fazer scraping de Letras.mus.br nem importar letras protegidas sem autorização/licença.
- SongSelect deve ser usado pelo fluxo autorizado do titular da conta/licença.

## Auditoria técnica anterior à reconstrução

### Build #1099 e #1100

- O job auxiliar passou em ambos.
- A compilação Windows WPF e o publish passaram em #1099/#1100.
- O teste da timeline falhou nos dois builds no teste OpenSong em Program.cs:656.
- A causa no importador está em LyricsInterchangeService.ImportOpenSongDocument: o marcador [V1] vira o rótulo genérico [v1], pois o parser reconhece apenas a letra isolada "v" e números isolados. O marcador [C] funciona.
- O próximo patch será restrito a dois arquivos: src/Lyravoxen.Desktop/Services/LyricsInterchangeService.cs e tests/Lyravoxen.TimelineTests/Program.cs. Normalizar prefixo + número (V1, C1, B1, P1, I1, T1), mantendo os casos sem número, e acrescentar testes.

## Estado da etapa

- Pesquisa comparativa: concluída.
- Protocolo obrigatório de agentes e guard de continuidade no CI: concluído e testado no #1100.
- Correção OpenSong: planejada e registrada; código ainda não alterado.
- Redesenho da interface: não iniciado.
- Auditoria integral do editor/controle/Help: pendente.

## Atualização comparativa — 29/11/2026: Quelea e atalhos operacionais

### Quelea — sequência e operação pelo teclado
- O manual oficial explica que a sequência de uma música é separada do texto armazenado: as seções ficam disponíveis à esquerda e a ordem escolhida à direita. A pessoa pode inserir por arrastar/soltar ou duplo clique, mover por arrastar ou setas e retirar seções. A apresentação usa essa sequência na prévia e no painel ao vivo.
- O manual de atalhos também documenta teclas de setas para navegar entre seções/slides/itens e Espaço para enviar o item selecionado ao painel ao vivo.
- O repositório oficial identifica a licença GNU GPL v3 (GPL-3.0). O Lyravoxen não declara licença própria na raiz; portanto, a referência é comportamental, não uma fonte de código a incorporar.
- Fontes: https://quelea-projection.github.io/docs/Song_sequences.html ; https://quelea-projection.github.io/docs/Shortcuts_and_other_things_that_are_good_to_know.html ; https://github.com/quelea-projection/Quelea/blob/master/LICENSE

### Revalidação das outras referências
- FreeShow Quick Lyrics: o manual atual explica que seções entre colchetes viram grupos; Auto assign groups pode inferir as seções quando os cabeçalhos não existem; Max lines per slide divide blocos grandes. O editor também usa linhas em branco para separar slides e [Group name] para nomear grupos. Fontes: https://freeshow.app/docs/show ; https://freeshow.app/docs/editing
- OpenLP: a documentação atual mantém a separação entre seções V1/C1 e ordem de exibição, com exemplos de repetição de refrão sem duplicar o texto. Fonte: https://manual.openlp.org/songs.html
- ProPresenter Reflow: a documentação atual confirma dividir slides com Option + Return, combinar com Delete e ajustar quebras de linha enquanto confere a prévia. Fonte: https://support.renewedvision.com/hc/en-us/articles/34513457866899-How-to-Use-Reflow-Editor-in-ProPresenter

### Consequência para o Lyravoxen
- A entrada da letra deve ser livre e central: colar ou editar o texto uma única vez.
- O grupo/seção deve ser distinto da ocorrência na ordem de execução; uma repetição aponta para a mesma definição.
- A sequência e a prévia precisam ficar visíveis ao mesmo tempo para evitar troca constante entre etapas.
- Os atalhos devem refletir a operação no palco: setas navegam, Enter projeta e Espaço marca o início quando a lista do editor está focada. No Remote, a seleção precisa expor uma ação explícita de marcar o bloco atual.
- Não importar código GPL-3.0/GPL-3.0-or-later para o repositório Lyravoxen sem resolver previamente compatibilidade e obrigações de distribuição.

## Rechecagem aplicada à falha de cartões vazios — 29/11/2026
- **FreeShow Quick Lyrics/Edit:** texto colado, cabeçalhos de grupo entre colchetes, linhas vazias separam slides; os grupos podem ser atribuídos automaticamente. Inspiração aplicada: gerar cartões automaticamente depois da edição/colagem e manter ação manual de regeneração. <https://freeshow.app/docs/show> · <https://freeshow.app/docs/editing>
- **Quelea:** texto/fonte e sequência de apresentação são entidades separadas; seções são adicionadas/reordenadas por drag/drop, duplo clique ou setas; Espaço envia o item ao vivo. Inspiração aplicada: `LyricsCardSequenceBuilder` produz cartões da sequência sem duplicar a definição de seção. <https://quelea-projection.github.io/docs/Song_sequences.html> · <https://quelea-projection.github.io/docs/Shortcuts_and_other_things_that_are_good_to_know.html>
- **OpenLP:** seções V1/C1 e ordem de verso são separadas; uma ordem salva não deve ocultar partes que não foram listadas. Inspiração aplicada: o builder recupera seções ausentes em ordem parcial/desatualizada. <https://manual.openlp.org/songs.html>
- **EasyWorship:** edição Words/Slides mantém a distinção texto-fonte/slide e divisão explícita por atalho. <https://support.easyworship.com/support/solutions/articles/24000020402-adding-and-editing-songs>
- **ProPresenter Reflow:** editar, dividir, juntar e conferir quebras com prévia. <https://support.renewedvision.com/hc/en-us/articles/34513457866899-How-to-Use-Reflow-Editor-in-ProPresenter>
- Esses produtos confirmam que o fluxo desejado já é uma prática real de software de projeção. O Lyravoxen aproveitou padrões, não copiou código. A licença GPL-3.0 de Quelea/FreeShow não foi importada.


## 30/11/2026 — Comparação aplicada à rodada funcional #1292

- **FreeShow:** documentação confirma edição/organização de slides e apresentações com sequência editável. Padrão aplicado: grade responsiva de cartões, maior densidade e separação entre sequência e ferramentas. <https://freeshow.app/docs/show> · <https://freeshow.app/docs/editing>
- **OpenLP:** documentação de músicas e versos reforça que letra-fonte, versos e ordem de apresentação são conceitos distintos. Padrão preservado: manter seções e ordem de execução sem destruir o texto-fonte. <https://manual.openlp.org/songs.html>
- **EasyWorship:** documentação de Words/Slides confirma edição do texto e divisão em slides separados. Padrão aplicado: cartões de projeção sem alterar a letra original. <https://support.easyworship.com/support/solutions/articles/24000020402-adding-and-editing-songs>
- **ProPresenter:** Reflow Editor oferece edição, divisão/junção e prévia de quebras. Padrão de interação usado como referência para manter edição e prévia lado a lado. <https://support.renewedvision.com/hc/en-us/articles/34513457866899-How-to-Use-Reflow-Editor-in-ProPresenter>
- **Decisão de arquitetura:** não copiar código nem importar dependências pesadas; o Lyravoxen mantém o parser, modelos e serviços locais e recebeu somente o layout responsivo e a busca de prefixos compartilhada/testável.
- **Implementação validada:** CI #1292 SUCCESS, WPF build, timeline, C# static e Playwright mobile aprovados. O teste manual de visualização no monitor/projetor ainda é necessário.
