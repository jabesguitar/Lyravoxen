# Lyravoxen — fila operacional de conclusão (12/12/2026)

Branch autorizada: `feature/ai-sync-original-left` (Principal).
Fonte de verdade: GitHub. Não reiniciar o projeto.

## Regras de execução
- Um lote de código por SHA publicado; só avançar a referência da branch depois de o workflow desse SHA chegar a estado terminal.
- Não cancelar nem substituir validação ativa. O workflow `Windows build` serializa por branch (`cancel-in-progress: false`) e executa em paralelo os jobs independentes: Cloud Worker, Playwright, Sync Engine Ubuntu e Windows. O build Windows depende desses jobs e o smoke FlaUI roda no pipeline.
- Não publicar vários commits em sequência durante uma execução ativa: o grupo de concorrência do GitHub mantém apenas um run pendente por grupo; novos pushes podem substituir o pendente. Preparar objetos Git filhos sem mover a branch e publicar apenas o próximo quando liberado.
- Reutilizar resultados verdes no mesmo SHA; não repetir testes sem alteração relevante, falha ou necessidade de evidência nova.
- Build/CI/teste sintético não provam sincronismo acústico real. Nunca aumentar score acústico sem gravações autorizadas e adjudicação.
- Não alterar `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX, layouts/XAML, player, projeção ou sincronismo manual nesta frente.
- Railway/OpenHands permanece suspenso por falta de token/quota.

## Fila já preparada e próxima execução

### 14C.4 — hardening de confiança e artefato acústico
1. **14C.4.1 — concluído e validado:** commit `69ec9db77bb8f0c4b17666877364f0559209574a`; CI #3906 SUCCESS.
2. **14C.4.2 — concluído e validado:** commit `357ff488b3d1bb6105b68d477ec6c921f9e6b804`; CI #3907 SUCCESS (Ubuntu/Windows Sync, Cloud Worker, Playwright, Windows build e Desktop UI smoke Principal).
3. **14C.4.3 — publicado; validação em andamento:** testes de JSON vazio/null/array/truncado, propriedades/candidatos ausentes, tipo errado, IDs duplicados e eventos omitidos/extras. #3908 SUCCESS 6/6; #3909 executa refinamentos adicionais e os mesmos gates.
4. **14C.4.4 — preparado, ainda não publicado:** a composição passa a compartilhar o snapshot exato de trust anchors e revogações entre manifesto mVocal e evidência acústica; testes cobrem assinatura ECDSA com a chave pública do host e descarte do provider no Dispose. Não cria chaves de produção.
5. **14C.4.5 — próximo lote:** diagnóstico de fluxo do AI Studio/Preparação. Sem trust externo manter UNSIGNED/NeedsReview; provar que nenhum mapper/cue/projeção é aplicado sem validação. Corrigir somente o call path comprovadamente defeituoso.

### 14B/14C — sincronismo vocal → instrumental
6. Fechar call path de produção do adapter mVocalToolkit e trust provider já existentes; health/catálogo PT-BR, submit/poll/cancel/timeout e validação de identidade/hash/modelo.
7. Implementar/fechar extração e associação de eventos acústicos independentes nos arquivos vocal e playback; integrar o artefato canônico e mapper sem transformar candidatos em aprovação.
8. Instrumentar harness de avaliação: onset/offset, cobertura, omissões/extras, P50/P95/máximo, drift e diagnóstico por seção/ocorrência.
9. Executar corpus PT-BR autorizado: pelo menos três pares vocal/instrumental, letra literal, duas anotações independentes, adjudicação e holdout. Sem corpus, registrar bloqueio externo; não simular aceite.

### 14A/14E — confiança e dados de validação
10. Fechar provisionamento verificável de trust anchors/manifesto e rotação/revogação com origem legítima do host; manter deny-all sem confiança válida.
11. Validar manifesto/schema, proveniência, hash de áudio, assinatura, identidade de modelo e integridade dos artefatos; testes negativos para replay, adulteração, expiração e chave desconhecida.

### 14D/14F — aceite de produto
12. Benchmark físico em Intel i5 e Xeon: latência, memória, CPU, estabilidade e sincronismo; CI hospedada não substitui hardware.
13. Aceite Principal ponta a ponta: playback, pause/seek/restart, troca de faixa, cues, projeção e Holyrics, com evidência de gravação autorizada.
14. Só após Principal aprovada, portagem seletiva para Equipe alterando exclusivamente sidebar/tabs/icons/buttons; comparar parity sem misturar layouts.

### IA integrada ao aplicativo — frente separada, sem misturar com 14B–14F
15. Auditar e fechar o runtime local Qwen3/offline: manifesto, integridade/hash, carregamento, cancelamento, limites de CPU/memória e fallback.
16. Auditar pipeline WhisperX/ASR e worker remoto: identidade do modelo, PT-BR, payload, timeout/cancelamento, resultados e fallback offline.
17. Integrar os resultados ao AI Studio/Preparação com estado explícito (offline/online, modelo carregado, diagnóstico, erro); sem habilitar caminhos não confiáveis.
18. Executar testes funcionais de uso real e regressões Windows no Principal; preservar o layout e separar evidência sintética da evidência de uso real.
19. **FIO-1 — preparado:** sanear o histórico do chat local, aceitando somente papéis user/assistant, removendo registros nulos/vazios/acima de 12.000 caracteres e limitando o contexto às últimas 12 mensagens; testes cobrem injeção system/developer e limite de histórico.
20. **B1 Turbo-Lyrics — preparado:** bloquear scores CTC individuais e agregados fora do intervalo normalizado [0,1], com regressões para score negativo, score >1 e mean_score >1. A mudança em `TurboLyricsAlignmentParser.cs` dispara também o workflow independente `Turbo-Lyrics Windows CPU Compatibility` em paralelo com Windows build.

## Política de paralelismo
- Permitido em um mesmo workflow: jobs independentes Cloud Worker, Playwright, Sync Ubuntu e Sync Windows; build aguarda os gates; FlaUI smoke permanece no pipeline.
- Permitido em workflows distintos somente quando não disputarem a mesma branch/artefatos e houver capacidade/limite de concorrência confirmado. A alteração em `TurboLyricsAlignmentParser.cs` ativa o workflow de compatibilidade CPU, com grupo de concorrência próprio; ele pode rodar junto ao `Windows build`.
- Não criar workflows redundantes para repetir testes idênticos no mesmo SHA.
- Não iniciar benchmark físico sem host/hardware disponível; preparar harness e registrar a dependência.

## Estado no momento desta fila
- Base publicada: `8ff02a8f497b370c4327691bce799bffc956d446`.
- CI #3908: SUCCESS 6/6, incluindo inferência real local Qwen3, build/artefatos Windows e FlaUI Principal.
- CI #3909: Sync Windows/Ubuntu, Cloud Worker e Playwright SUCCESS; build Windows/instalador e FlaUI em execução.
- Próxima referência preparada, não publicada: commit consolidado `d300306c656beb78239a246d1db1a55ef34581ca` (10 alterações preparadas em um único commit, aguardando #3909 terminal). Inclui 14C.4.4, refinamento 14C.4.3, proteção de score Turbo-Lyrics e saneamento do histórico Qwen3.
- Score acústico oficial continua 92/100 até nova medição autorizada e adjudicada.
