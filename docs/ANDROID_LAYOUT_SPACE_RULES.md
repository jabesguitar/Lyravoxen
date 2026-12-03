# Lyravoxen Android/DeX — regras obrigatórias de espaço e pré-visualização

Data: 2026-12-02
Branch: `feature/android-foundation`

Este documento complementa `ANDROID_PARITY_PLAN.md` e registra as orientações confirmadas pelo usuário.

## Decisões confirmadas

1. A referência principal é a disposição funcional real do Lyravoxen Windows, não a imagem conceitual.
2. Não sacrificar espaço de trabalho para cabeçalhos, margens, cartões decorativos ou painéis sem utilidade operacional.
3. As prévias devem mostrar o máximo possível do conteúdo simultaneamente, sem cortes ou rolagem desnecessária.
4. A edição Android/DeX deve portar o comportamento do projeto funcional do GitHub, não apenas reproduzir telas simplificadas.

## Cadastro de Letras → aba Blocos — requisito visual exato

O usuário esclareceu que está falando especificamente da aba **Blocos**, dentro de **Letras/Cadastrar Letras**, e não de cartões pequenos de resumo.

- Reproduzir o espaço amplo que já existe na versão Windows para formar e visualizar os blocos.
- Em modo DeX/tela larga, manter **três colunas de blocos**.
- Preservar uma área de trabalho grande tanto na horizontal quanto na vertical.
- Os blocos precisam ter área suficiente para exibir várias linhas da letra e permitir que o operador enxergue o conteúdo de cada bloco antes de enviá-lo à projeção.
- A finalidade central é facilitar a **projeção manual**: o operador deve conseguir localizar visualmente a estrofe/refrão/bloco correto e acioná-lo rapidamente durante o evento.
- Não reduzir os blocos a miniaturas, chips ou cartões estreitos.
- Não substituir o painel amplo por uma lista vertical compacta.
- Não usar o espaço dos blocos para ampliar cabeçalhos, metadados, decoração ou controles secundários.
- Preservar os comandos e a lógica de criação, organização, marcação, edição e envio dos blocos conforme a versão Windows.
- Em celular estreito, adaptar responsivamente para permitir leitura e toque, mas manter a mesma ordem e lógica; em DeX, recuperar a composição ampla de três colunas.

## Próxima Música — prioridade máxima de navegação

- A área de navegação/pesquisa é uma região principal e deve permanecer ampla.
- Não repetir o problema de espaço vazio excessivo na navegação.
- Em DeX/tela larga, o navegador ocupa a maior parte da largura útil; fila e ações ficam em painel lateral sem roubar a área principal.
- Em telefone, preservar a mesma ordem de navegação e oferecer painel de fila recolhível/alternável; não reduzir a área de pesquisa a um campo estreito.
- A prévia da música e da letra encontrada deve exibir o máximo de informação útil, incluindo título, intérprete, correspondência, estado de sincronização e trecho inicial.

## Telas de prévia — padrão de operador

- A prévia do telão deve ter proporção configurável (incluindo 16:9 e 4:3), com ajuste para caber na área disponível.
- Mostrar o slide/frase completo, respeitando fonte e margens reais de projeção.
- Não usar miniaturas como substituto da prévia principal.
- Separar claramente prévia do operador e saída efetiva do projetor.
- Permitir alternar prévia atual/próxima sem perder a área principal de trabalho.
- Em telas pequenas, a prévia pode ser recolhida temporariamente, mas precisa continuar acessível com ação rápida e sem perder estado.

## Regra de uso de espaço

A ordem de otimização é:
1. reduzir decoração, espaçamentos supérfluos e altura de cabeçalhos;
2. compactar controles secundários sem prejudicar área de toque;
3. mover ferramentas secundárias para painéis recolhíveis;
4. só então adaptar o número de colunas em telas fisicamente estreitas.

Nunca reduzir primeiro a área ampla da aba Blocos ou a área de navegação da aba Próxima Música.

## Critérios de aceite visual

- DeX: aba Blocos mostra três colunas de blocos grandes, com boa área horizontal e vertical e várias linhas de letra visíveis por bloco.
- DeX: operador consegue identificar e acionar manualmente o bloco correto para projeção sem abrir cada bloco individualmente.
- DeX: área de navegação da Próxima Música é a maior região central da tela.
- DeX: prévia principal mostra o slide completo, com proporção correta e leitura confortável.
- Celular básico: controles acessíveis, conteúdo principal prioritário e poucos efeitos visuais pesados.
- Mudança de orientação/tamanho: layout adapta-se sem perder música, texto digitado, tempos marcados, fila ou referência bíblica.
- Comparação lado a lado com a tela Windows correspondente antes de aprovar cada aba.

## Estado

Requisitos confirmados e registrados. Isto não declara as telas Android implementadas nem altera o código Windows. A implementação deve ser validada por build e testes em aparelho real.
