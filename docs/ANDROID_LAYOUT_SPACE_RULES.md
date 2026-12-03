# Lyravoxen Android/DeX — regras obrigatórias de espaço e pré-visualização

Data: 2026-12-02
Branch: `feature/android-foundation`

Este documento complementa `ANDROID_PARITY_PLAN.md` e registra as últimas orientações confirmadas pelo usuário.

## Decisões confirmadas

1. A semelhança visual com a primeira imagem conceitual não é obrigatória. A referência principal é a disposição funcional real do Lyravoxen Windows.
2. Não sacrificar espaço de trabalho para acomodar cabeçalhos, margens, cartões decorativos ou painéis sem utilidade operacional.
3. As telas de prévia devem ser uma área padrão, dimensionada para mostrar o máximo possível do conteúdo simultaneamente. O conteúdo não pode ficar cortado por cartões pequenos ou por rolagem desnecessária.
4. O projeto Android/DeX deve portar o comportamento do projeto funcional do GitHub; a adaptação visual não pode ser confundida com reescrita simplificada das funcionalidades.

## Cadastro de Letras — prioridade máxima de área

- A região destinada aos blocos/cartões de letras é a área principal do editor.
- Em tela larga/DeX, manter três colunas visíveis de cartões.
- Reduzir espaços vazios, margens, cabeçalhos altos e controles superdimensionados antes de reduzir a área dos blocos.
- Manter os controles de metadados, criar blocos, sincronização automática/manual, revisão e salvar na ordem lógica correspondente ao Windows.
- A prévia do bloco atual e do próximo deve permanecer legível e suficientemente grande.
- Em telefone estreito, reorganizar responsivamente sem apagar controles nem alterar a sequência de trabalho; priorizar a área de cartões e permitir que ferramentas secundárias recolham sem ocupar espaço permanente.

## Próxima Música — prioridade máxima de navegação

- A área de navegação/pesquisa é uma região principal e deve permanecer ampla.
- Não repetir o problema de espaço vazio excessivo na navegação.
- Em DeX/tela larga, o navegador ocupa a maior parte da largura útil; fila e ações ficam em painel lateral compacto.
- Em telefone, preservar a mesma ordem de navegação e oferecer painel de fila recolhível/alternável; não reduzir a área de pesquisa a um campo estreito.
- A prévia da música e da letra encontrada deve exibir o máximo de informação útil, incluindo título, intérprete, correspondência, estado de sincronização e trecho inicial.

## Telas de prévia — padrão de operador

- A prévia do telão deve ter proporção configurável (incluindo 16:9 e 4:3), com ajuste para caber na área disponível.
- Mostrar o máximo possível do slide/frase, respeitando fonte e margens reais de projeção.
- Não usar miniaturas como substituto da prévia principal.
- Separar claramente prévia do operador e saída efetiva do projetor.
- Permitir alternar prévia atual/próxima sem perder a área principal de trabalho.
- Em telas pequenas, a prévia pode ser recolhida temporariamente, mas precisa continuar acessível com uma ação rápida e sem perder estado.

## Regra de uso de espaço

A ordem de otimização é:
1. reduzir decoração, espaçamentos supérfluos e altura de cabeçalhos;
2. compactar botões secundários preservando área de toque adequada;
3. mover ferramentas secundárias para painéis recolhíveis;
4. só então adaptar o número de colunas em telas fisicamente estreitas.

Nunca reduzir primeiro a área de navegação da aba Próxima Música ou a área dos blocos da aba Cadastro de Letras.

## Critérios de aceite visual

- DeX: três colunas de blocos visíveis no Cadastro de Letras, sem grandes vazios.
- DeX: área de navegação da Próxima Música é a maior região central da tela.
- DeX: prévia principal mostra o slide completo, com proporção correta e leitura confortável.
- Celular básico: controles continuam acessíveis; conteúdo principal mantém prioridade; sem efeitos visuais pesados.
- Mudança de orientação/tamanho: layout adapta-se sem perder música, texto digitado, tempos marcados, fila ou referência bíblica.
- Comparação lado a lado com a tela Windows correspondente antes de aprovar cada aba.

## Estado

Requisitos confirmados e registrados. Isto não declara as telas Android implementadas nem altera o código Windows. A implementação deve começar pela estrutura adaptativa e ser validada por build e testes em aparelho real.
