# RETOMADA PRIORITÁRIA

## Objetivo ativo
Reconstruir somente a aba Cadastro de Letras, atualizar somente a área Letras do controle remoto e a seção RegisterHelp da Ajuda. Próxima Música e demais áreas não autorizadas permanecem protegidas.

## Próxima ação
Corrigir os marcadores do protocolo de continuidade, validar CI #1113; depois retomar Playwright mobile e build Windows para a nova aba.

undefined

## Próxima correção registrada — Playwright #1110
O teste falhou porque tentou clicar em Mover para cima enquanto o primeiro bloco estava selecionado; a UI desabilita corretamente essa ação. Ajustar somente `tests/js/phone.test.mjs`: selecionar a segunda ocorrência antes de mover para cima e fazer o mock atualizar `selected` após mover.
