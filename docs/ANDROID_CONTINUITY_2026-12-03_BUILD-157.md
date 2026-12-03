# Continuidade — Build #157 — Callback de rede e teste de display

Data: 03/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47135800105
Commit: ac26b87fd7d64970730aa6f5e17de28397ce0a5f
Branch: feature/android-foundation

## Correções
- DisposableEffect agora observa mudanças de requestAuto, requestUrl e requestToken, evitando callback de rede com configuração antiga.
- Estado de desconexão é atualizado por coroutine no escopo principal.
- AppOp system_alert_window agora é aplicado ao packageName do targetContext, não ao package de instrumentação.
- Comandos shell do teste consomem a saída até EOF antes de fechar o descritor.

## Validação
- Run #157 ainda estava na etapa connectedDebugAndroidTest quando o registro foi criado.
- O workflow ainda usava a configuração de aceleração anterior; a validação de boot correta está em #158.

## Próximas etapas
1. Confirmar instrumentação via #158.
2. Testar reconexão de rede e inbox persistente.
3. Continuar download offline, validade 7/14/30 dias e fallback MP3/WAV.
