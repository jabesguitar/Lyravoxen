# F5–F8 — Plano de fechamento e testes reais

Atualizado em 09/12/2026. Este documento prepara a próxima rodada sem declarar homologação que ainda não ocorreu.

## Mapeamento operacional

### F5 — Operação offline, online e híbrida
**Objetivo:** garantir disponibilidade offline e transição online/offline sem perder faixa, posição, letra, cues ou estado de reprodução.

Evidências automatizadas já existentes no HEAD de referência:
- `OfflineMediaService`: importação local e download HTTP(S) restrito, validação de MP3/WAV, tamanho, extensão, conteúdo e SHA-256; rejeita YouTube como URL de arquivo direto e bloqueia destinos privados.
- `OfflineExpiryPolicy` e testes de armazenamento/atualização transacional: contratos de expiração, integridade, staging, rollback e rejeição de runtime/manifest incompatível.
- Testes de integridade de payload/manifest e inferência Qwen3 Chat offline no Windows CI (não confundir Qwen Chat com ASR cantado).
- O roteiro histórico `docs/ROTEIRO_TESTES_FAILOVER_OFFLINE.md` define teste de queda e retorno de rede com cópia offline reconhecida.

**Aceite automatizado complementar:** importação MP3/WAV válido; rejeição de conteúdo/extensão divergente; arquivo acima do limite; cancelamento/timeout; hash estável e deduplicação; falha de rede sem corromper arquivo; expiração e exclusão; staging/rollback; identidade da faixa preservada.

**Aceite físico obrigatório:** reproduzir online, desligar rede durante a faixa, confirmar troca para cópia local no segundo aproximado e manutenção da letra; restaurar rede e confirmar retorno ao YouTube somente após confirmação de reprodução/posição; repetir sem cues e com correspondência ambígua para garantir que o app não inventa sincronismo nem escolhe arquivo errado.

Estado: parcial. CI de contratos/serviços existe; queda e restauração reais de rede ainda dependem de execução no PC.

### F6 — Player, biblioteca, timeline, projeção e controle remoto
**Objetivo:** provar que o pipeline mantém estado consistente e não regressa funcionalidades existentes.

Evidências automatizadas já existentes:
- `tests/Lyravoxen.TimelineTests/Program.cs`: relógio de palavra/frase, seek para trás, tempos inválidos, agrupamento de cues, quatro linhas, limites de blocos, seções e repetições, correspondência de letra ao vivo e pedidos.
- `tests/js/phone.test.mjs`: teste Playwright da página de controle remoto móvel.
- `tests/Lyravoxen.OfflineTests/Program.cs`: validações de biblioteca offline, identidade/hash, previews e contratos de alinhamento/shadow.
- CI também executa teste de timeline e de página remota.

**Aceite automatizado complementar:** não regressão da timeline ao alternar fonte; seek para frente/para trás; cues ausentes não geram texto/timestamps; preservar IDs e metadados da biblioteca; remote PIN incorreto recusado, PIN correto aceita comando permitido, rate limit aplicado; desconexão do cliente encerra fluxo; erros do remoto não derrubam o player.

**Aceite físico obrigatório:** tocar faixa e projetar no monitor principal/secundário; testar 1/2/4 linhas, troca de seção e repetição; controlar pelo celular na mesma rede; validar PIN, comandos, fila e estado; confirmar Holyrics recebe projeção correta e não fica tela em branco. Não alterar XAML, geometria, player ou projeção para executar esta rodada.

Estado: parcial. Testes unitários/browser e CI são evidência de contrato, não substituem validação com player, telas e Holyrics reais.

### F7 — Validação musical real PT-BR
**Objetivo:** medir sincronismo em gravações autorizadas, não em fixtures sintéticas.

Pré-requisitos:
1. Corpus de pelo menos três gravações distintas, em PT-BR, com autorização/termos de uso e letra exata versionada.
2. SHA-256 do áudio e da letra, identidade da gravação, origem, autorização e versão de engine/modelo.
3. Duas anotações humanas independentes por gravação e adjudicação de divergências, sem usar a saída da engine como ground truth.
4. Execuções repetidas por engine; registrar WER/CER, precisão/cobertura lexical, mediana/P95/máximo do erro temporal, drift por seção, falhas, duração, CPU/RAM e versão/hash do runtime.
5. Separar canto solo, backing vocal, melisma, pickup, instrumental, repetição de refrão e gravação ao vivo; não misturar versões diferentes da mesma música.

**Aceite:** relatório reproduzível por gravação e por engine; nenhum resultado promovido automaticamente; abstenção/NeedsReview quando faltar evidência. Testes sintéticos F4 não contam como corpus real.

Estado: pendente de áudio autorizado, anotações humanas e execução física.

### F8 — Homologação e release
**Objetivo:** fechar evidência técnica e operacional para as duas variantes.

Checklist:
- CI terminal SUCCESS na Equipe e Principal, com SHA de cada branch.
- Três artefatos por variante (Windows x64, portable, installer), IDs e SHA-256 conferidos.
- Instalação limpa e upgrade testados; inicialização, encerramento, logs e rollback verificados.
- Matriz de hardware: Intel i5, Xeon e CPU sem AVX/AVX2 quando disponível; registrar CPU, RAM, OS e capabilities detectadas. GPU é opcional, CPU permanece baseline.
- F5 e F6 executados com evidência; F7 relatório independente PT-BR anexado.
- Regressão visual: Equipe mantém botões à direita; Principal mantém botões à esquerda. Nenhum merge em main nesta etapa.
- Limitações conhecidas, licenças, hashes de dependências/modelos e instruções de recuperação publicados.
- Aprovação final do usuário após ver os resultados.

Estado: pendente. O assistente pode preparar checklists, auditorias, testes automatizados e documentação; instalação em computadores do usuário, áudio real, redes locais, projetores e Holyrics exigem execução física.

## Sequência segura
1. Aguardar os runs #3162 e #3163 chegarem a estado terminal; não fazer push funcional enquanto build estiver ativo (concurrency cancela runs da mesma branch).
2. Em seguida implementar F5 automatizado complementar em serviços/testes isolados, validar Equipe e portar seletivamente para Principal.
3. Implementar F6 automatizado complementar sem alterar layout, player, projeção ou controle remoto em produção; validar as duas variantes.
4. Preparar pacote de coleta e relatório F7 e roteiro executável F8; executar as partes físicas com o usuário.
5. Atualizar score acústico apenas após holdout independente e teste real; manter 92/100 até lá.

## Proteções
Não tocar `main`, Android, XAML/layout, player, projeção, timeline/cues ativas, sincronismo manual, fallback, biblioteca ou remoto sem escopo específico aprovado. Não inventar hashes, dados de corpus, logs, testes físicos ou percentuais.
