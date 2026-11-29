undefined

## 28/11/2026 — Registro prévio: corrigir cenário de limite no teste mobile Letras
- CI #1110 passou continuidade, offline media, Help coverage, C# static, Worker e formulário; falhou em `phone.test.mjs` no clique `#b-lyrics-up` porque o primeiro bloco estava selecionado e o botão corretamente desabilitado.
- Intenção: alterar somente `tests/js/phone.test.mjs`. O teste selecionará o segundo bloco antes de mover para cima e o mock atualizará `selected` após `lyricsmove`, para validar limite superior/inferior com comportamento realista. Nenhuma UI, rota, outra área do controle ou aba desktop será alterada.
