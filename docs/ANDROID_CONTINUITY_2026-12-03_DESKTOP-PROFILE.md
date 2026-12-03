# Continuidade Android — perfil adaptativo — 03/12/2026

## Escopo
- Repositório: jabesguitar/Lyravoxen
- Branch: `feature/android-foundation`
- Parent: `5bb9a64c8e25b6f81dedbcc87d653e3e75c2a5af`
- Somente Android/documentação. Sem alterações Windows/PC, sem main e sem merge.

## Mudanças propostas neste commit
- Adicionado `DesktopLayoutTier`: COMPACT, EXPANDED, LARGE.
- `DesktopLayoutProfile.tier(widthDp,heightDp)` classifica dimensões em dp, com fallback seguro para valores inválidos.
- Mantida a função `isCompact` para chamadas atuais.
- Adicionadas políticas puras para largura de rail (0/208/232dp), gutters (8/12/20dp) e limite de conteúdo (1800dp).
- Não há nova dependência AndroidX, API de plataforma nem alteração de minSdk 23.
- Atualizada a matriz de paridade, distinguindo política criada de aplicação visual ainda pendente.

## Testes adicionados
- 4:3 e 16:9, displays lógicos menores, 720p/1080p e ultrawide.
- Limite exato 900x540dp.
- Métricas zero, NaN e infinito.
- Largura recomendada de navegação, gutters e largura máxima.
- Resultado CI: pendente até execução do workflow.

## Próxima etapa
1. Aplicar dimensões do perfil nos containers do telefone e da Presentation compartilhada, sem duplicar regras do MainPanel.
2. Instrumentar reconfiguração de tamanho/densidade e verificar que o desktop retém estado.
3. Completar testes de teclado, mouse/hover/scroll e fluxo Pedidos.
4. Auditar quais ações são 100% locais Android e quais ainda dependem do serviço Windows.
5. Homologação física por SKU/cabo/dock continua separada de CI/emulador.

## Limites fixos
MinSdk 23 como prioridade; sem Windows/PC, main ou merge. DisplayLink Direct apenas depois de autorização Synaptics por escrito sobre runtime de produção, redistribuição e custo.
