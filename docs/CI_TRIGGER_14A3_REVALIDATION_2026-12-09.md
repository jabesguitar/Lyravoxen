> Protocolo obrigatório: ler e cumprir [AGENTS.md](../AGENTS.md) antes de qualquer alteração.

# Revalidação após correção de escopo 14A.3

Este arquivo existe somente para disparar uma CI limpa no HEAD corrente, após o workflow anterior ter sido cancelado por push concorrente.

- A CI #3273 / run 48305478796 teve cloud-worker-tests SUCCESS e build CANCELLED. Não houve artefatos.
- A mudança funcional atual preserva WhisperXRuntimeAttestationValidator (14A.1). O método legado IsValidOfflineManifest e PrepareAsync não foram alterados.
- A política de trust provider tentada em 14A.2 foi retirada porque não havia raiz externa verificável nem consumidor operacional.
- O wrapper opt-in 14A.3 também foi retirado por ainda não ter integração ponta a ponta. 14A.3 permanece pendente.
- Nenhuma alteração em engine ativa, player, cues, projeção, sync manual, fallback, layouts, Android ou main.
- Este documento não significa aprovação do lote; a execução Windows/CI deste SHA deve concluir SUCCESS.
