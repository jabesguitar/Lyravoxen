# STATUS — Lyravoxen

## Checkpoint atual — 12/12/2026 — Windows build #3916

- Branch autorizada: `feature/ai-sync-original-left` (Principal). `main` intocada; Equipe congelada; Android/APK/DeX fora do escopo.
- Último commit de código validado: `ff781b297ddb8033c095057148d8102dd3dbe26c` — guard de fronteira de confiança da UI.
- GitHub Actions #3916 / run `49031174517`: **COMPLETED / SUCCESS — 6/6 jobs**.
- Gates: Cloud Worker/Offline (continuity, Help, C# lint, parity, assets, WhisperX, Qwen3-ASR, Worker e guard de confiança); Sync Engine Windows; Sync Engine Ubuntu; Playwright (formulário e controle remoto mobile); Build Windows (Offline, Qwen3 local, Rust AdBlock, cue timeline, Portable ZIP, Installer e verificação dos três artefatos); Desktop UI Smoke Principal/FlaUI.
- #3915 validou `CanPromoteToTimeline=false` para candidato unsigned; #3916 acrescentou guard estático provando que a UI não chama mapper nem cria trust composition/provider sem provisionamento host confiável. A UI declara timeline, cues ativas e projeção intactas.
- 14C.4.5 encerrado. Não repetir #3915/#3916 sem alteração relevante.
- Próxima ação: 14B.1 — contrato versionado de ground truth PT-BR para pares de eventos vocal→instrumental. Reutilizar producer/mapper/manifest validator/hash existentes; auditoria de call sites antes de implementar. Próximos: 14B.2 extração acústica independente; 14B.3 matcher e métricas; 14B.4 corpus autorizado e adjudicado.
- Bloqueios ainda externos: 14A trust anchor/signer legítimo host-provisioned; 14E corpus autorizado + duas anotações/adjudicação/holdout; 14D benchmark físico Intel i5/Xeon; 14F playback/seek/restart/projeção/Holyrics. Score acústico oficial permanece **92/100**, sem nova medição.
- Estratégia anti-repetição/paralelismo: executar jobs independentes do workflow existente em paralelo; durante run ativo adiantar somente leitura/análise e documentação; publicar próximo SHA somente após terminal; docs-only não disparam build; não duplicar workflow ou suíte verde.
- Agentes comprovadamente ativos nesta sessão: GitHub MCP + GitHub Actions. CodeRabbit instalado, sem review deste SHA observada; Codex local relatado instalado mas login/workspace não confirmados aqui. Railway/OpenHands suspenso por orientação do usuário e quota/token indisponível.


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


# CHECKPOINT — 12/12/2026 — FIO-2 Projetos IA e cancelamento seguro validados

## Branch e escopo
- Branch autorizada: `feature/ai-sync-original-left` (Principal).
- HEAD validado: `d95a88241f0af6f809a43430ec0de4815c26f7d0`.
- Sem alterações em `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX, layouts, player, scheduler, timeline ativa ou projeção.
- Railway/OpenHands continua suspenso por falta de token/quota. Automação ChatGPT de engenharia permanece horária.

## CI e workflows terminais
- #3910 SUCCESS 6/6 — run `49027144073`, SHA `70efe63a8b062a6a1efc126fe7e8795bc63a438d`.
- Turbo-Lyrics Windows CPU Compatibility #27 SUCCESS — run `49027143823`; modelo CTC PT-BR em CPU, FFmpeg WAV decode e silêncio rejeitado.
- #3911 falhou apenas no gate Help coverage por quatro rótulos de Projetos sem documentação; corrigido em `MainWindow.Help.cs`.
- #3912 SUCCESS 6/6 em árvore documental intermediária, mas não contabilizado para validar FIO-2 porque sua árvore não continha o lote completo.
- #3913 SUCCESS 6/6 — run `49029254007`, SHA `89b87d3d25494554c52264d89368904d13c3c10f`; contém FIO-2 e Help coverage.
- #3914 SUCCESS 6/6 — run `49030104495`, SHA `d95a88241f0af6f809a43430ec0de4815c26f7d0`; confirmação fail-closed de cancelamento.
- #3906–#3909 também SUCCESS conforme checkpoints anteriores.

## FIO-2 — aba Projetos do Estúdio IA
- Jobs ComfyUI de imagem/vídeo persistidos atomicamente em arquivo local limitado.
- Histórico inclui tipo, motor, modelo, prompt, ID externo, estado, logs, caminhos de artefatos e timestamps.
- Aba Projetos permite atualizar estado, visualizar detalhes/logs, repetir jobs terminais, recuperar artefatos e cancelar apenas jobs pendentes.
- Nunca interrompe globalmente job em execução.
- Cancelamento só é confirmado quando o histórico ComfyUI reporta explicitamente `cancelled`; estado Unknown não é sucesso.
- Logs #3913/#3914: persistência, transições, retry, pending/running/completed/cancelled, race de cancelamento e IDs seguros passaram.
- Help coverage documenta Atualizar histórico, Cancelar pendente, Recuperar arquivos e Repetir tarefa.
- Qwen3 local passou novamente: `LOCAL_CHAT_INFERENCE_OK: LYRAVOXEN.`
- Build Windows, Rust, app/ZIP/instalador e FlaUI Principal passaram.

## Próximas ações
1. **FIO-3 — validação prática ComfyUI:** teste local com instância ComfyUI e modelo real, incluindo gerar imagem/vídeo, atualizar, recuperar arquivos, retry e cancelamento pendente; registrar evidências sem simular resultado.
2. **14C.4.5 — diagnóstico UI/mapper:** garantir UNSIGNED/NeedsReview sem trust externo e ausência de aplicação de mapper/cue/projeção sem evidência assinada.
3. **14B — alinhamento acústico:** fechar extração e associação independente vocal→instrumental e métricas por ocorrência.
4. **14A — trust anchor/signer externo** provisionado legitimamente, sem gerar chaves de produção.
5. **14E — corpus PT-BR autorizado**, dupla anotação, adjudicação e holdout.
6. **14D — benchmark físico** Intel i5 e Xeon.
7. **14F — aceite ponta a ponta** playback/seek/restart/projeção/Holyrics.
8. Continuar motores IA no app (WhisperX/ASR/ComfyUI) sem alterar layouts.

## Limites de evidência
- Score acústico oficial permanece 92/100; sem nova medição acústica PT-BR adjudicada.
- CI/fixtures/mapper e carregamento de modelos não provam sincronismo real em canto.
- FIO-2 está validado por testes e build, mas geração real exige teste com ComfyUI/modelos instalados no computador do usuário.
- Dependências externas de gravações autorizadas, signer/trust anchors, hardware físico e aceite Holyrics permanecem explícitas.
