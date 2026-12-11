# Lyravoxen — plano de conclusão acelerado (meta 5–6 horas)

> Protocolo obrigatório: leia AGENTS.md antes de qualquer execução ou alteração.

## Objetivo
Concluir a entrega funcional mínima usando os componentes existentes. Não reconstruir, não ampliar escopo e não repetir testes verdes. A meta de 5–6 horas é a janela-alvo solicitada pelo usuário.

## Estado comprovado
- #3613 SUCCESS 6/6; build Windows, OfflineTests, Qwen3 offline inference, Rust/native AdBlock, FlaUI Principal.
- Artefatos Principal: x64 16482218623, portable 16482528140, installer 16483922615.
- #3614 falhou somente na assertion de aspas do CSV; o teste de PID/CPU/memória do worker passou. Correção de uma linha no commit a728784; #3615 valida a correção.

## Reuso obrigatório
- Engines já presentes: WhisperX, mVocalToolkit, Whisper.NET, Qwen3-ASR, FFmpeg, librosa/chroma/DTW e vocal separation.
- Testes já disponíveis: OfflineTests, sync Windows/Ubuntu, Cloud Worker, Playwright, FlaUI.
- Usar runners GitHub Actions windows-latest e ubuntu-24.04 como VMs para build/teste automatizado. Não alegar que substituem Intel i5/Xeon físicos ou teste real de projeção.
- A amostragem periódica da árvore de processos já existe em tools/whisperx-aligner/run_validation_batch.py (psutil, descendentes, RSS máximo observado, CPU amostrada, intervalo e sampling_error_count; histórico dos Lotes 61–63). Reutilizar esse runner; não criar outro coletor em C# nem repetir esse trabalho.

## Sequência e timebox
1. 0:00–0:30 — concluir #3615, verificar três artefatos e não repetir 14D se verde.
2. 0:30–2:00 — integrar 14F.1 ao caller/worker real já existente; PID, provenance e saída do alinhador, sem novo motor.
3. 2:00–3:00 — smoke integrado com arquivos de teste autorizados já disponíveis; validar áudio→alinhamento vocal→mapa instrumental. Fixtures sintéticas não substituem áudio real.
4. 3:00–4:00 — CI consolidada nas variantes Principal e Equipe; corrigir somente falhas reais.
5. 4:00–5:30 — verificar Principal/Equipe instalável e portable, FlaUI e Playwright; gerar os quatro pacotes exigidos.
6. 5:30–6:00 — resumo de aceite, hashes, artefatos e lista curta de validações físicas externas.

## Corte de escopo
Não adicionar engines, modelos, frameworks, benchmarks especulativos ou redesign. Não repetir testes verdes. Não relaxar thresholds, licenças, hash/proveniência, fail-closed ou consentimento. Não alterar main, não fazer merge, preservar os dois layouts, não alterar Android/APK/DeX, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback.

## Skills e agentes
Perfis citados no histórico: audio-sync-evaluation, device-farm-testing, ci-failure-triage e tool-and-model-audit. Não aparecem como skills instaladas nesta sessão; usar como checklists, sem afirmar que um agente externo foi executado. O arquivo docs/ACCELERATED_TESTING_AI_SKILLS_ROADMAP.md não foi encontrado no branch.

## Dependências externas
Trust anchor legítimo do fornecedor, corpus privado autorizado e aceite em hardware/projeção só são exigidos para os critérios de produção correspondentes. Não inventar evidência nem bloquear a build candidate por falta de insumo externo; marcar claramente NOT VALIDATED e separar do que já foi concluído.