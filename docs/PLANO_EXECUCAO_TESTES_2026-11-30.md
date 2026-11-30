# Plano de execução e testes — etapa funcional (30/11/2026)

**Base exata:** `15d2d6d5564ec6fb60e2148a9989a3ac9d239989`  
**Backup criado antes do código:** `backup/pre-execution-2026-11-30-15d2d6d`  
**Branch de trabalho:** `feature/lyrics-structure-fast-sync`  
**Pedido do usuário:** executar sem parar, dividir testes por etapa, pesquisar/comparar referências, entregar algo funcional e eficiente; preservar o que já funciona. Autorização explícita para reconstruir livremente as interfaces Bíblia e Cadastro de Letras.

## Etapas e critérios
1. **Persistência e Ao Vivo:** reproduzir cadastro manual; confirmar texto/metadados/ordem/cues ao reabrir mesmo VideoId; mapear todos os chamadores de confirmação de rascunho; manter drafts isolados por VideoId e impedir modal no caminho de troca/execução ao vivo. Testes de regressão primeiro.
2. **Pedidos:** testar ponta a ponta pedido → preparar próxima → tocar → cues pelo VideoId; preservar fila, player e pedido.
3. **Bíblia:** pesquisa incremental por prefixo/abreviação e referência, placas responsivas para livros/capítulos/versículos, prévia identificada e seleção de intervalo; preservar parser, serviço e integração Holyrics.
4. **Estúdio:** grade responsiva com mais cartões visíveis (2–4 conforme largura), sidebar compacta, menos rolagem, ações primárias óbvias; preservar parser, ordem, repetição, marcação, projeção e persistência.
5. **Controle remoto e Ajuda:** refletir apenas as mudanças funcionais necessárias, sem alterar áreas não relacionadas.
6. **Validação final:** testes focados, mobile/Playwright, Help coverage, C# static, Worker/formulário, WPF build, timeline, pacote portable, Windows x64 e instalador; revisar diff contra backup.

## Restrições
Não alterar áudio/player/transporte/roteamento, WebView/YouTube, Biblioteca Offline, histórico, Worker/formulário/modelo JSON/fila de Pedidos, temas ou integração compartilhada Holyrics, salvo falha comprovada e patch mínimo. Não mesclar em main. Não marcar teste manual como concluído sem executar no PC/projetor.

## Registro de decisão
- **Aprovado pelo usuário:** redesenho amplo da Bíblia e do Cadastro de Letras; execução e testes divididos; preservar funcionamento existente.
- **Proposta técnica:** grade 2–4 colunas responsiva, sidebar recolhível, pesquisa incremental; validar contra resolução real e testes.
- **Pendente:** teste físico com projetor/Holyrics e hardware/AVX2 do computador do usuário.


## Resultado da primeira rodada (CI #1292)
- [x] Backup pré-código confirmado.
- [x] Round-trip de cadastro e arquivo permanente por VideoId passou.
- [x] Busca incremental bíblica: sa, Sl 23, 1 Co 13:4-7, Jo 3:16 e Jó 1:1 passou após corrigir ambiguidade Jo/Jó.
- [x] Estúdio responsivo com WrapPanel implementado; WPF build passou.
- [x] Controle remoto/mobile: testes Playwright passaram; a Bíblia usa o helper compartilhado; protocolo não foi reescrito.
- [x] Help coverage, C# static, offline media, Worker, formulário e timeline passaram.
- [x] Portable ZIP, Windows x64 e instalador publicados.
- [ ] Teste manual de execução do portable no PC afetado.
- [ ] Teste visual das duas telas em monitor real.
- [ ] Teste real Pedido → próxima → tocar → cues → Holyrics.

**Resultado:** CI #1292 SUCCESS — https://github.com/jabesguitar/Lyravoxen/actions/runs/46354921225. Artefatos: Windows x64 15348445933; portable 15347986813; instalador 15347608037.

**Falha encontrada e corrigida:** primeiro teste do prefixo `Jo` retornou Jó por colisão após normalização sem acentos. A busca agora prioriza abreviações explícitas e trata `Jó` acentuado de forma específica. A rodada #1292 passou os testes atualizados.


## Confirmação final de documentação/branch — CI #1294
- [x] Continuidade, Help coverage, C# static, offline media, Worker, formulário e Playwright mobile passaram.
- [x] Build Windows, native engine, WPF, timeline, portable ZIP e instalador passaram.
- [x] Artefatos publicados: Windows x64 15348547155; portable 15347778955; instalador 15348043290.
- CI #1294 SUCCESS: https://github.com/jabesguitar/Lyravoxen/actions/runs/46355620052.
- Código funcional validado permanece no commit #1292 6e3cc8233d15bff32949b859618f4506cd7785c5; #1294 revalidou o estado final da branch após documentação.
