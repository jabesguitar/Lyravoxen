# LOG CRONOLÓGICO DE CONTINUIDADE — LYRAVOXEN
## 2026-12-11 — Recuperação pós Windows build #3615

### Fatos verificados
- GitHub Actions run: 48706888085
- Workflow: Windows build (#3615)
- Resultado: completed / success
- Branch do run: feature/ai-sync-original-left
- Commit: a728784abf1a078f903dc6621b5fd5470f0fcd97
- Mensagem: test(benchmark): fix CSV quote assertion for worker export
- Único arquivo modificado no commit: tests/Lyravoxen.OfflineTests/Program.cs
- Ajuste da asserção de CSV para esperar o campo citado "fixture,engine".
- Início/fim: 03:35:08Z–03:41:58Z (00:35:08–00:41:58 em America/Maceio)
- Duração observada do workflow: 6 min 50 s.

### Interpretação técnica
O sucesso confirma que o workflow Windows build para esse commit terminou sem falha. O diff identificado corrige expectativa de serialização CSV em teste de benchmark/worker. Não confirma alinhamento acústico real, transferência vocal-instrumental ponta a ponta ou validação por gravações reais.

### Ações nesta retomada
- Criado docs/RETOMADA_NOTURNA_2026-12-11.md com estado, contexto, restrições e prompt para próxima conversa.
- Criado docs/COMANDO_ACELERACAO_CONTINUA_NOTURNA.md com fila serial, janela solicitada de 01:30–11:00 America/Maceio, estimativas provisórias e regras de segurança.
- Criado este arquivo de log cronológico.
- Branch usada para registrar os documentos: feature/ai-sync-original-left.
- Commits documentais: a registrar após confirmação sequencial de cada gravação (ver histórico Git).

### Estimativas de execução
Apenas esta duração foi observada nesta entrada: Windows build #3615 durou 6m50s de acordo com os timestamps do workflow. Não extrapolar esse único valor para todas as execuções. Faixas de planejamento no comando de aceleração são hipóteses; coletar amostras adicionais e classificar por tipo de teste antes de gerar médias/medianas.

### Estado operacional
- OpenHands backend Connected: não verificado.
- Scheduler noturno 01:30–11:00: não verificado; não declarar ativo.
- Nova automação importada/ativada: não verificado.
- Automação antiga desativada: não verificado.
- Sincronismo acústico real: não declarado validado.
- Próxima atividade: autenticar o backend no Railway/OpenHands manualmente, confirmar Connected, depois executar preflight da fila e reconciliar estado dos lotes 14A–14E com commits/documentos reais.

### Restrições reafirmadas
Nunca alterar main, nunca fazer merge para main, manter as branches de layout independentes, não aceitar mocks ou CI como evidência de sync acústico, proteger segredos e registrar todos os resultados com SHA/links.


### Complemento após inspeção dos jobs do run #3615
Jobs consultados via GitHub Actions e todos concluídos com success:
1. Sync engine tests (ubuntu-24.04) — incluiu etapa "Test chroma alignment, reference mapping and WAV extraction".
2. Remote Control and public form (Playwright) — testes do formulário público e página remota mobile.
3. Sync engine tests (windows-latest) — incluiu etapa "Test chroma alignment, reference mapping and WAV extraction".
4. cloud-worker-tests — testes de mídia offline, cobertura Help, verificações estáticas, paridade de tecnologia IA, assets/payload worker, diagnósticos WhisperX, guards Qwen3-ASR e extração/teste Cloudflare Worker.
5. build — testes transacionais offline Windows, inferência real offline Qwen3, build nativo, cue timeline, empacotamento e verificação de artefatos.
6. Desktop UI smoke test (Principal / FlaUI) — verificação da janela WPF Principal publicada.

Resultado: 6 de 6 jobs com conclusão success. A execução durou 410 segundos (6min50s), calculados dos timestamps do workflow. Isso demonstra cobertura automatizada ampla, mas as etapas nomeadas "chroma alignment" e "reference mapping" ainda precisam ser interpretadas conforme os próprios logs/datasets; sem inspeção do conteúdo dos testes e sem gravações reais autorizadas, não declarar validação acústica ponta a ponta.


## 2026-12-13 — Execução #3935, intake PT-BR e build Principal aprovado

- Branch exclusiva: `feature/ai-sync-original-left`.
- Commit final: `bddefd1dc440fa323df374dcae84bca218cb1659`.
- Windows build #3935 / run `49043966998`: SUCCESS 6/6 jobs, incluindo OfflineTests Cloud/Windows, Sync Engine Windows/Ubuntu, Playwright, Build Principal e FlaUI.
- Correções durante a sequência: #3933 identificou teste de duplicidade mal construído; #3934 validou o fixture corrigido e revelou uma asserção de concorrência N7 sensível a tempo fixo; #3935 tornou o teste determinístico com barreira assíncrona e passou em Linux/Windows. Nenhuma regra fail-closed/shadow-only foi removida.
- Novo intake: `tools/whisperx-aligner/validate_corpus_intake.py` e `tests/corpus_intake_tests.py`, executados no workflow. Valida SHA-256 físico, WAV PCM, letras, metadados de permissão, anotadores distintos, CSV word-level com section/occurrence/layer, timestamps e holdout. Não constitui corpus real nem validação acústica.
- Artefatos Principal: x64 `16646895325`, portable `16646735776`, instalador `16646442276`.
- Contador fixo: 5/9 concluídas. 6/9 continua bloqueada por ausência de três pares PT-BR autorizados e anotados; 7/9 aguarda medição/holdout; 8/9 aguarda hardware físico i5/Xeon; 9/9 aguarda aceite Principal/Holyrics. Score acústico 92/100, sem aumento.
- CI: https://github.com/jabesguitar/Lyravoxen/actions/runs/49043966998


## 2026-12-13 — #3939 strict corpus intake e build Principal

- HEAD de código: `999ee5da75de90d1c87e9faee82f09cbe9ffd37f`, branch `feature/ai-sync-original-left`.
- Windows build #3939 / run `49045647190`: SUCCESS 6/6, incluindo Cloud Worker/OfflineTests, Playwright, Sync Windows, Sync Ubuntu, Build Windows Principal e FlaUI.
- Artefatos: x64 `16646573385`, portable `16647430919`, instalador `16646768584`.
- Auditoria identificou e fechou parsing CSV permissivo: agora header deve corresponder exatamente a `word,start,end,section_id,occurrence_id,layer`, sem nomes repetidos; cada linha precisa ter exatamente seis colunas; csv.reader strict rejeita aspas malformadas. Testes negativos de header duplicado, colunas extra/ausentes e aspas passaram.
- O intake também valida datas de autorização expiradas/invalidas, recording_id único, múltiplos casos por split e independência de anotadores apenas dentro de cada recording. #3936 e #3938 foram rodadas corretivas com falhas nos próprios testes/fixtures; #3939 validou a correção final.
- Contador permanece 5/9; execução 6 bloqueada por corpus PT-BR autorizado real; 7 holdout/calibração; 8 benchmark físico i5/Xeon; 9 aceite Principal/Holyrics. Score acústico 92/100.
- CI: https://github.com/jabesguitar/Lyravoxen/actions/runs/49045647190
