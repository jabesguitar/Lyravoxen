# STATUS — Lyravoxen

## Checkpoint atual — 12/12/2026 — Windows build #3905

- Branch autorizada: `feature/ai-sync-original-left` (Principal-first). `main` intocada; Equipe congelada; Android/APK/DeX fora do escopo.
- Último commit de código validado neste checkpoint: `a4773b50b7a9b7743e3f01bbeb141423491a643f` — `fix(audio): enforce temporal frame budget before allocation`.
- GitHub Actions #3905 / run `49020898227`: **COMPLETED / SUCCESS — 6/6 jobs**.
- Jobs aprovados: Cloud Worker/Offline + Help/static/parity/assets/WhisperX/Qwen3/Worker; Sync Engine Ubuntu; Sync Engine Windows; Playwright Remote Control/form; Build Windows (offline tests, Qwen3 local inference, Rust AdBlock, cue timeline, Portable ZIP + Installer e três artefatos); Desktop UI smoke Principal/FlaUI.
- A etapa #3905 fecha o gate de orçamento temporal antes da alocação; não é evidência de sincronismo acústico PT-BR real.
- Próximo trabalho é a integração/verificação do caminho real vocal de referência → playback instrumental, não uma nova série de builds sem critério.
- Score acústico oficial permanece **92/100** (registro legado, sem nova medição). O resultado continua candidate-only/NeedsReview até confiança externa legítima e evidência acústica adjudicada.

## Fila finita de fechamento funcional

1. **14B / anchor producer:** confirmar a geração/extração real de âncoras acústicas independentes e o caminho de execução do adapter existente; não duplicar matcher, mapper ou serviço. Rejeitar/abster em ausência, ambiguidade ou proveniência inconsistente.
2. **14A / confiança de produção:** provisionamento legítimo de trust anchor e signer externo independente pelo host/fornecedor. Até lá, manter deny-all/NeedsReview; chave efêmera de teste não conta.
3. **14E / corpus e ground truth:** incorporar somente gravações PT-BR autorizadas com vocal + instrumental correspondentes, letra literal, direitos/consentimento, duas anotações independentes, adjudicação e holdout por música/intérprete.
4. **14D / hardware real:** medir em Intel i5 e Xeon físicos; usar sampler já existente (não duplicar). CI hospedada não substitui CPU física.
5. **14F / aceite ponta a ponta:** somente após 14A/14B/14D/14E: tocar, seek/restart, troca de música, projeção Principal e Holyrics; aceite humano com evidências reproduzíveis.

**Definição de encerramento:** todos os cinco critérios acima com evidência e decisão explícita. Não abrir novo lote de teste por hábito; cada novo teste precisa fechar uma linha desta fila ou corrigir regressão observada. Não declarar percentuais de conclusão sem métrica verificável.

## Auxiliares e paralelismo

- Ativos nesta sessão: GitHub MCP + GitHub Actions; jobs da CI executam em paralelo/independentes conforme workflow.
- Automação ChatGPT `Lyravoxen Continuous Engineering`: habilitada, recorrência horária; execução limitada por janela. Reutilizar, não duplicar; nunca alegar que a conversa interativa continua trabalhando após parar.
- CodeRabbit: GitHub App registrada como instalada; nenhuma revisão desta alteração foi observada.
- Codex local: usuário confirmou instalação no Windows, mas autenticação e workspace ainda não foram observados nesta sessão.
- Railway/OpenHands: **suspenso por orientação do usuário e quota/token indisponível**. Não iniciar, reativar, recuperar tarefas nem gastar créditos. A reserva fica para eventual projeto futuro sob decisão do usuário.
- Claude Code, Copilot coding agent, Antigravity, BrowserStack, Sauce Labs e Device Run: não há sessão/credencial confirmada neste turno; não afirmar execução.
- Não há dispositivos remotos nem hardware i5/Xeon físicos disponíveis pelo conjunto atual de ferramentas.

## Proteções

- Não alterar `main`, Equipe, Android/APK/DeX, layout/XAML, player, scheduler, timeline/cues ativos ou projeção sem lote específico e necessidade demonstrada.
- Não repetir gates verdes sem mudança; se CI futura falhar, corrigir causa raiz e relançar apenas a validação necessária.
- Build, fixtures sintéticos, static checks, adapters simulados e CI verde não provam sincronismo acústico real.

---

---

# STATUS — 12/12/2026 — proteção integral do orçamento DP

## CI consolidada
- CI #3889 / run `49009008866` / SHA `daaeedc`: SUCCESS 6/6.
- CI #3890 / run `49010772441` / SHA `63a56fdbcd2e61ac3a04e579036fb4d3b73e4992`: SUCCESS 6/6, incluindo Build Windows/artefatos e FlaUI Principal.
- Base de código validada antes desta atualização: `63a56fdbcd2e61ac3a04e579036fb4d3b73e4992`.

## Correções nesta sequência
- Orçamento DP agora conta a matriz efetivamente alocada `(n + 1) × (m + 1)`, não apenas `n × (m + 1)`.
- Teste de fronteira verifica orçamento insuficiente (49) versus tamanho exato (50) para matriz 5×10.
- `MatchTemporal` passa a recusar sequências acima de MaxReferenceFrames/MaxPlaybackFrames antes de validar ou copiar.
- Validação e cópia dos frames temporais observam CancellationToken.
- Testes reforçam integridade/monotonicidade do path reconstruído, recusa sem enumeração e cancelamento no meio da validação.

## Próxima ação
- Validar esta atualização na próxima CI automática da branch Principal; corrigir somente falhas observadas.
- Após CI verde, continuar auditoria do fluxo de evidência acústica real e limites de extração, sem duplicar engines/adapters.

## Limites
- Score acústico oficial: 92/100; sincronismo acústico real PT-BR ainda não validado.
- Candidate-only/NeedsReview; sem promoção automática de mapa, cues ou projeção.
- Trust anchor/manifesto independente de produção continuam ausentes.
- Principal-only; Equipe congelada; main, Android/APK/DeX, UI visual, player, scheduler, timeline ativa e projeção intocados.

