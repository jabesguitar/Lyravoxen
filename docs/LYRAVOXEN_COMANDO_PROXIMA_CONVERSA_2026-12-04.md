# COMANDO DE RETOMADA — LYRAVOXEN ANDROID / DESKTOP DeX — 04/12/2026

Copie para a próxima conversa:

> CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX A PARTIR DO HEAD REAL DE feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md, docs/ANDROID_IO_MAIN_THREAD_AUDIT_2026-12-03.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_GUARDIAN_TECHNICAL_ROADMAP_2026-12-04.md e docs/LYRAVOXEN_CHECKPOINT_2026-12-04_THERMAL_GUARD.md. Primeiro feche build #255/run 47239595317 para commit 776d6443b4609d568e43059d9978a5885ad3affa: confirmar conclusão, XMLs e APK artifact. Depois obter CI para commits Thermal Guardian até 194d96289fb5a1a397fd9b143063c83d32855748; #255 não valida esses commits. ThermalGuardHysteresis: entra em status >=MODERATE imediatamente, sai só após 30s NONE/LIGHT, reaquecimento reinicia cooldown, estado desconhecido mantém guarda. Harness local Kotlin 1.9.0 passou 10 assertions, mas CI Android/JUnit ainda pendente. Próximas etapas: DataStore migration auditada; Freeze Guardian com JankStats/Perfetto/Macrobenchmark; Memory Guardian; ExternalDesktopActivity API26+ com Presentation fallback API23–25; Media3 continuidade; Adaptive Rendering; USB/rede/recovery; profiling e homologação física. Preservar minSdk23, áudio/MediaSession, fila, letras/sync, Bíblia, Pedidos/ACKs e Biblioteca Offline. Somente feature/android-foundation; não tocar main/Windows; não fazer merge; sem root/Shizuku/serviços pagos. Não reconstruir, avançar autonomamente e atualizar Markdown. Pausar apenas por risco factual, perda de dados, segurança/privacidade, licença ou decisão irreversível.

## Referências
- #255: https://github.com/jabesguitar/Lyravoxen/actions/runs/47239595317
- #254: https://github.com/jabesguitar/Lyravoxen/actions/runs/47212056124
- Branch: https://github.com/jabesguitar/Lyravoxen/tree/feature/android-foundation


## Atualização de retomada — JankStats

Após o Thermal Guardian foram adicionados:
- androidx.metrics:metrics-performance:1.0.0;
- FrameHealthMonitor + FrameHealthCounters integrados ao lifecycle da MainActivity;
- métricas agregadas: total frames, jank, frozen >=700ms e max duration;
- callback por frame sem I/O, logs ou retenção do FrameData;
- testes JUnit para agregação, duração negativa e reset;
- commits 0eddd7e, 74022ad, f2be385, bb7836c.
Harness local com stubs/Kotlin 1.9.0 passou 6 assertions; Android CI ainda pendente. O callback pode ocorrer na main thread em API23, manter O(1). Monitor atual cobre apenas Window da MainActivity, não Presentation externa.

Na próxima conversa, primeiro fechar #255 (run 47239595317 para 776d644) e depois obter CI para HEAD com Thermal Guardian + JankStats. #255 não valida os commits posteriores. Em seguida continuar DataStore audit/migration, thermal headroom OEM thresholds, Memory Guardian, ExternalDesktopActivity API26+ e Presentation fallback, Media3, Adaptive Rendering, USB/rede/recovery e profiling. Consulte docs/ANDROID_GUARDIAN_TECHNICAL_ROADMAP_2026-12-04.md e docs/LYRAVOXEN_CHECKPOINT_2026-12-04_THERMAL_GUARD.md.


## Atualização — PIN remoto no Android Keystore

RemoteControlPinVault foi adicionado com AES/GCM, Android Keystore, migração de `pc_pin` legado, Mutex e I/O assíncrono. MainActivity removeu read/write plaintext, usa load assíncrono e debounce 600ms. Testes instrumentados round-trip/migração/clear/concorrência. Commits: a3432a8, d60498b, 066d557, cff2b8b, 76f80d6, 0c88c06, 1e5a376, 82ec01c. CI ainda pendente. Ver docs/ANDROID_SECURITY_AUDIT_2026-12-04.md: transporte GET query/HTTP continua risco e requer servidor Windows, fora do escopo atual.


## Fechamento Build #255 — 04/12/2026
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47239595317
- Commit testado: `776d6443b4609d568e43059d9978a5885ad3affa` na branch `feature/android-foundation`.
- Estado final consultado: `completed / success`; job Build Android APK ID `144727453447`, conclusão success.
- XML unitários: 50 testes, 0 failures, 0 errors, 0 skipped.
- XML instrumentados: 17 testes, 0 failures, 0 errors, 0 skipped; exit code 0.
- APK artifact ID `15790687453`; ZIP 15.780.599 bytes; APK extraído 16.411.410 bytes; SHA-256 `5c1e2c290de83cc915189ec3c22d02038dea2466f37537c2c635c5e0654b3acb`.
- Reports artifact ID `15790527592`; ZIP 81.953 bytes.
- Artifacts com expiração informada em 18/12/2026.
- APK: https://github.com/jabesguitar/Lyravoxen/actions/runs/47239595317/artifacts/15790687453
- Reports: https://github.com/jabesguitar/Lyravoxen/actions/runs/47239595317/artifacts/15790527592
- Esse build valida apenas o SHA `776d644`; não valida Thermal Guardian, JankStats ou RemoteControlPinVault que foram adicionados depois.
