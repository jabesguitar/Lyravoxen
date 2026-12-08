# Transcrição integral — áudio WhatsApp de 28/11/2026

Duração: 01:57.493. Idioma: pt-BR. Transcrição exportada do Descript com timecodes.

[00:00:00] É outra coisa, ooo, a parte de cadastrar letras, ela ficou muito difícil, muitos botões. A parte de pesquisa ficou ok, tá pegando. A parte de, é, blocos tá difícil. Eu-- a ideia era que aqueles blocos ali, é, você clicasse nele e ele projetasse. Não tá assim. É, também usar nas teclas para mudar, é, de bloco, né?

[00:00:39] Também eu fui ca-- tentar usar os recursos que foram implementados novos e eu senti muita dificuldade. Trav-- uma música que tava boa, fui tentar fazer um, um movimento de algum se-- de um segundo, travou, não passou mais pra próxima, pelo contrário, travou e salvou, o que não deveria ser feito, salvar só se eu aplicar no botão salvar, ele automaticamente salvou, quando cê vai passar a música de novo, ele para no mesmo local que ele travou, que ele não passou nem pra frente nem pra trás, ele travou e isso gerou dificuldade.

[00:01:18] É, a pesquisa ficou legal, como eu falei, os, os blocos deveriam ser funcionais, você clica nele, ele projeta na tela. Também eu queria que tivesse uma opção de, é, desmarcar o automático nessa, nessa parte de letra, né? De, de cadastro de letras, desmarcar o automático do, do programa que tá projetando automaticamente o, o, o, o RollLyrics e colocar bu-- manual, aí onde entraria a parte dos blocos, clicando ele projetando, clicando ele projetando.

## Requisitos extraídos
- Simplificar o Cadastro de Letras, reduzindo a quantidade de botões.
- Preservar a pesquisa de letras: o usuário disse expressamente que está funcionando.
- Clicar em um bloco deve projetar aquele bloco.
- Permitir mudar de bloco pelo teclado.
- Criar modo manual para desativar a projeção/avanço automático; no modo manual, clicar no bloco projeta-o.
- Corrigir travamento ao mover/ajustar aproximadamente um segundo.
- Não salvar a alteração desse ajuste automaticamente; somente o botão Salvar deve persistir.

## Propostas ainda não aprovadas
- Setas ↑/↓ para selecionar bloco anterior/próximo; Enter/Espaço para projetar.
- O termo “RollLyrics” pode ser referência ao recurso de projeção automática; confirmar no código antes de renomear/remover qualquer componente.

## Pendências de implementação
Inspecionar handlers atuais de bloco, projeção, teclado, ajuste temporal e salvamento; criar testes de regressão; implementar em etapas e salvar checkpoints.
