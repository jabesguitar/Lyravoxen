# Modelo funcional do Cadastro de Letras — revisão 29/11/2026

## Solicitações do usuário
- Modos Automático e Manual.
- Automático usa tempos salvos e inicia reconhecimento incremental quando há texto mas faltam tempos.
- Manual permite pesquisar/importar a letra, selecionar blocos e projetar imediatamente.
- Controle remoto precisa de aba Letras.
- Navegação Anterior/Próximo sem barreiras.
- Editor simples, visualmente claro, com Cancelar edição e Salvar cadastro separados.

## Referências de design pesquisadas
O OpenLP e o LiveChurch foram usados como referências conceituais para seleção de versos/slides, navegação contínua e separação entre prévia e projeção. O Lyravoxen mantém sua arquitetura WPF, os cues, LRCLIB gratuito, Whisper local e sincronização com o controle remoto.

## Modelo aplicado
### Editor
- Pesquisa e ações essenciais no topo.
- Texto-fonte recolhido por padrão.
- Cartões em lista vertical e largura total.
- Estado visual de alterações não salvas.
- Ações distintas: Salvar cadastro (commit) e Cancelar edição (descartar/restaurar).

### Automático
1. Se os cues salvos estiverem completos, acompanhar o tempo da música.
2. Se houver texto-fonte, mas faltarem tempos, iniciar Whisper incremental durante o playback.
3. Sem texto-fonte, solicitar pesquisa/importação/colagem da letra primeiro.

### Manual
1. Exibir cartões em sequência.
2. Clique no cartão projeta o bloco.
3. Anterior/Próximo percorrem a sequência em ciclo.
4. A música não deve ser reiniciada ao projetar um cartão.

### Remoto
- Terceira aba Letras.
- Exibição da música, modo, estado, prévia e cartões.
- Toque num cartão projeta; anterior/próximo circulam; Auto/Manual sincronizam o modo com o PC.
- Pesquisa integral do LRCLIB pelo telefone continua como melhoria futura; esta etapa exibe e projeta os blocos da música atual e reutiliza o fluxo de colar letra já existente.

### Offline nos pedidos
O botão Offline no celular usa o importador existente do desktop, com validade e confirmação; não cria segundo baixador.

## Limitações conhecidas
- Whisper continua incremental, não forced alignment prévio da gravação inteira.
- Quando não há texto, é preciso primeiro encontrar ou colar a letra.
- O failover e retorno online necessitam teste em rede real.
- O layout aplicado ainda aguarda avaliação de usabilidade do usuário; não é uma decisão estética final aprovada.
