undefined

## Próxima correção registrada — Playwright #1110
O teste falhou porque tentou clicar em Mover para cima enquanto o primeiro bloco estava selecionado; a UI desabilita corretamente essa ação. Ajustar somente `tests/js/phone.test.mjs`: selecionar a segunda ocorrência antes de mover para cima e fazer o mock atualizar `selected` após mover.
