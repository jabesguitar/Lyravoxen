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



# CHECKPOINT — 12/12/2026 — CI #3910 e Turbo-Lyrics #27 concluídos

## Branch e escopo
- Branch autorizada e atual: `feature/ai-sync-original-left` (Principal).
- HEAD validado: `70efe63a8b062a6a1efc126fe7e8795bc63a438d`.
- Não alterar `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX, layouts, player, scheduler, timeline ativa ou projeção.
- Railway/OpenHands continua suspenso por falta de token/quota. Automação ChatGPT de engenharia permanece horária.

## CI terminal
- #3906 SUCCESS — run `49024497409`, SHA `69ec9db77bb8f0c4b17666877364f0559209574a`.
- #3907 SUCCESS — run `49025219297`, SHA `357ff488b3d1bb6105b68d477ec6c921f9e6b804`.
- #3908 SUCCESS 6/6 — run `49026001068`, SHA `36b5529e4f24fb0b56c5483347af87ec633d413c`.
- #3909 SUCCESS 6/6 — run `49026038883`, SHA `8ff02a8f497b370c4327691bce799bffc956d446`.
- #3910 SUCCESS 6/6 — run `49027144073`, SHA `70efe63a8b062a6a1efc126fe7e8795bc63a438d`.
- Turbo-Lyrics Windows CPU Compatibility #27 SUCCESS — run `49027143823`, mesmo SHA.

## Trabalho publicado em #3910
- 14C.4.3: 14 casos determinísticos de fronteira do artefato JSON passaram em Windows e Ubuntu (JSON vazio/null/array/truncado, campos/candidatos ausentes, tipos errados, IDs duplicados, timestamps inválidos e candidato excedente com IDs únicos).
- 14C.4.4: composição host-side compartilha snapshot consistente de trust anchors/revogações entre manifesto mVocal e evidência acústica; teste ECDSA com chave pública do host e descarte do provider no Dispose passaram.
- Turbo-Lyrics: parser agora bloqueia scores CTC individuais e agregados fora de [0,1]; regressões para score negativo, score >1 e média >1 passaram.
- Chat local: histórico aceita somente papéis user/assistant, remove null/vazio/oversized e limita contexto às últimas 12 mensagens; testes contra injeção system/developer passaram.
- Inferência real local: `LOCAL_CHAT_INFERENCE_OK: LYRAVOXEN.`
- Turbo-Lyrics #27: carregamento do checkpoint PT-BR em Windows CPU, FFmpeg WAV decode e controle negativo de silêncio rejeitado passaram.
- Build Windows, motor nativo Rust, artefatos app/ZIP/instalador e smoke FlaUI Principal passaram.

## Próxima sequência
1. 14C.4.5 — auditar call path UI/mapper: manter UNSIGNED/NeedsReview sem trust externo e provar que nenhum mapper/cue/projeção é aplicado sem evidência assinada.
2. 14B — fechar a extração/associação acústica independente vocal→instrumental e métricas por ocorrência.
3. 14A — provisionamento legítimo de trust anchor/signer externo; sem gerar chaves de produção.
4. 14E — corpus PT-BR autorizado, dupla anotação, adjudicação e holdout.
5. 14D — benchmark físico em Intel i5 e Xeon.
6. 14F — aceite ponta a ponta em playback/seek/restart/projeção/Holyrics.
7. IA integrada ao app — tornar Projetos persistente para jobs ComfyUI imagem/vídeo, com estados, logs, artefatos, retry e cancelamento seguro de jobs pendentes; preservar layout.
8. Continuar Qwen3/WhisperX/ASR e testes funcionais no Principal.

## Limites de evidência
- Score acústico oficial permanece 92/100; não houve nova medição acústica PT-BR adjudicada.
- Candidate-only/NeedsReview; nenhum sincronismo real foi promovido.
- CI verde, inferência Qwen3, carregamento do modelo CTC e fixtures sintéticas não substituem gravações cantadas autorizadas, signer externo, hardware físico e teste Holyrics real.
