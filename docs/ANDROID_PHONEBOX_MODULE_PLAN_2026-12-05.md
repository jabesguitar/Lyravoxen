# Lyravoxen Android — PhoneBox Module
Date: 2026-12-05
Status: module direction requested by user; recommended as an optional feature within Android Desktop/DeX, not a separate heavyweight app. Implementation has not started.

## Product definition
PhoneBox is the phone's optional local resource hub for Lyravoxen Desktop Space. It centralizes the phone's own storage, user-selected external storage, media/files and peripheral capabilities, so the phone can replace some accessories and reduce dependence on hubs where hardware and Android expose the required APIs.

It is NOT a way to manufacture storage capacity. Available space is limited by the handset's physical storage and any supported microSD, USB OTG flash drive/SSD, or document provider. USB-C alone does not prove OTG power, video output or DisplayPort Alt Mode.

## Recommendation
Build it as an optional module inside the existing Lyravoxen app and DesktopWorkspace, reusing the existing offline library, request storage, Media3 session, diagnostics and peripheral center. Do not create a separate APK, second media player, second workspace, mandatory daemon, Linux runtime or cloud account.

The default experience should be useful with internal phone storage only. Add expanded storage sources only when the user selects a compatible provider or volume. Keep advanced options out of the Lite default UI.

## Core modes
1. **PhoneBox Lite (default)** — internal managed storage, file/media access through Android pickers, offline copies, quota, clear status and share-to-Desktop actions. Small footprint, no background service or continuous scanning.
2. **PhoneBox Desktop** — the same managed files exposed inside the Lyravoxen Desktop Space and its own app surfaces; transfer/import/export by explicit user action, metadata and URI-backed references, previews as needed.
3. **PhoneBox Expanded (optional)** — user-selected SD/USB storage, Android document providers (including available network/cloud providers if installed), and later secure local-network exchange. Only show a source when it is actually available and permissioned.

## What belongs in the initial version
- Storage dashboard: app-managed use, quota, free device storage estimate, cache size and connected external volumes.
- User-set limit for PhoneBox-managed offline/cache storage; suggest an automatic budget derived from free space and the existing Lite/Balanced/Performance policy. Never consume all free space.
- One managed folder/catalog for Lyravoxen data: offline audio, user-imported audio, documents, images, backups and temporary cache are clearly separated.
- File actions: import, export, open, share to Lyravoxen workspace, move to a user-selected folder and delete app-managed copies.
- Existing 7/14/30-day offline retention policy remains authoritative for eligible cached request copies; do not create a competing expiry system.
- Storage status states: INTERNAL, SD/USB CONNECTED, PROVIDER AVAILABLE, DISCONNECTED, PERMISSION REVOKED, LOW SPACE, READ ONLY, UNKNOWN.
- Explicit Protect this file / pin action that keeps a user-managed copy from cache cleanup, with clear space warnings.
- Reuse existing ActivityResult/SAF picker flow and Storage/Power diagnostics. Do not scan file system automatically on app startup.

## Storage architecture and privacy
- Keep essential metadata/database/settings inside reliable app-private internal storage. Critical operation must not depend on a removable volume.
- Large user files may live in a user-selected directory via Storage Access Framework (SAF). Store the content URI and persisted read/write URI grant where permitted; re-check permissions on resume/reconnect.
- Support ACTION_OPEN_DOCUMENT, ACTION_CREATE_DOCUMENT and ACTION_OPEN_DOCUMENT_TREE where appropriate; do not assume root access to the entire SD card or USB device.
- Use DocumentsContract/ContentResolver rather than hard-coded /sdcard, /storage/... or vendor-specific paths.
- Prefer URI-backed references to duplicating large media. Copy only when the user explicitly imports into managed storage, requests offline availability, or needs an app-owned copy.
- No MANAGE_EXTERNAL_STORAGE / all-files access permission for the base feature. Avoid broad storage grants; request only the access the user chooses. For media, use relevant Android media APIs/pickers.
- App-specific external directories can disappear when removable storage is removed and are removed on uninstall. A user-selected SAF location is preferable for archives the user expects to keep independently of uninstall. Backups must remain exportable.
- Never auto-delete original files in SD/USB/document providers. Cleanup only app-owned cache/temporary copies; keep existing offline TTL behavior and user protections.
- Never upload or share files automatically. Any future LAN sharing requires explicit pairing, short-lived token, local-only binding, encryption/authentication, revocation and visible session status.

## Storage sizing and low-end-device policy
- Do not ship large bundled media, Linux images or giant asset packs in the APK.
- Default quota should be automatic and conservative, based on available space and existing Lite/Performance policy; user can raise/lower it. Never present a fixed storage capacity as guaranteed.
- Query available bytes safely (e.g. StatFs; use newer StorageManager allocation APIs only behind API guards). Re-check before long copies and handle no-space errors without corrupting existing content.
- Stream large imports/exports; never read entire video/audio into RAM. Calculate hashes incrementally for optional duplicate detection. Avoid indexing full external volumes unless the user selects them.
- Use temp-write/verify/finalize patterns where provider supports it; if storage is removed or full, preserve existing copy and report incomplete transfer for retry.
- Lite mode: no polling, no thumbnail prefetch for all files, paginated list, bounded thumbnails, no constant background sync. Stop work on pause/low power/thermal/memory pressure.
- Show actual free space and quota; do not label phone as large storage if device reports little capacity.

## PhoneBox and peripheral center
PhoneBox is the resource container; the Peripheral Center is the input/output control plane. Avoid duplicate settings:
- Touchpad/keyboard virtual controller stays under Peripheral Center and can be launched from PhoneBox quick actions.
- Physical keyboard/mouse/gamepad remain automatically discovered with manual source choices AUTO / PHYSICAL / PHONE / MIXED.
- Audio route selection stays in DEX-AUDIO-1 and uses Android media routing / existing Media3 player; PhoneBox only shows selected output/status. setCommunicationDevice is not a generic music route.
- Microphone/camera use requires runtime permission and clear activation state; never activate implicitly.
- Sensors/haptics/battery/thermal stay optional and event-driven; no always-on gyro stream.
- USB OTG/SD volume is a storage source only where the OS actually exposes a provider or host access. Do not promise every handset supports USB host or SSD power.

## Future optional integrations
- Android document providers (including Drive-like or network providers installed by the user) through SAF only; no first-party paid storage dependency.
- Local network transfer between paired phone/Desktop clients, off by default.
- SMB/WebDAV access only after separate threat-model, open-source/license review and authentication tests; not a first-release requirement.
- Linux image/VM/container storage is not part of PhoneBox Lite and stays a separate experimental project.

## Acceptance tests
1. Install/run with internal storage only and no storage permission; library and Desktop still work.
2. Quota at 0/low/full and storage fills during streaming import; existing files remain intact, UI gives retry/cleanup choices.
3. User grants selected SAF directory; create/read/write/list; persisted grant works after process restart; revoked grant returns clear state without crash.
4. USB/SD provider appears only when connected; remove while copying; copy stops safely, source marked disconnected, retry resumes or restarts without corruption.
5. Uninstall/reinstall expectations are documented: private files removed, user-owned SAF archives remain in provider; backup can be exported/imported.
6. Large audio/video transfer streams with bounded memory; no whole-file byte array; incremental checksum.
7. Expiry removes only eligible app-managed cache files, never protected/pinned files or originals.
8. Low-space device runs Lite with no preload; no background scan/service; battery and memory policy respected.
9. Media3 player/session identity unchanged; no duplicate player.
10. Sharing a file uses explicit Android picker/intent with content URI grants, not raw file paths or open network server.
11. Security: URI permissions least privilege; no broad all-files permission; no automatic LAN listener; no cloud account or upload.

## Execution lots
- PBOX-0 — product/architecture and storage budget policy (this document).
- PBOX-1 — storage model/status/quota and internal-only dashboard; integrate into current Help/PhoneBox UI without second file manager.
- PBOX-2 — SAF tree/document providers and persisted grants; tests for revocation/removable storage.
- PBOX-3 — content catalog, streaming copy, integrity/duplicate detection and expiry integration with OfflineLibrary.
- PBOX-4 — DesktopWorkspace file actions and explicit handoff/share.
- PBOX-5 — optional USB/SD source status and reconnection; hardware tests.
- PBOX-6 — optional secure local transfer; only after security/licensing review.
- PBOX-Linux remains isolated and not coupled to PhoneBox.

## Android documentation references
- Storage Access Framework: https://developer.android.com/training/data-storage/shared/documents-files
- App-specific storage and free-space management: https://developer.android.com/training/data-storage/app-specific
- Storage overview and storage-location tradeoffs: https://developer.android.com/training/data-storage
- Android 11 scoped-storage restrictions: https://developer.android.com/about/versions/11/privacy/storage


## Implementation checkpoint — 2026-12-05
- PBOX-1 policy: PR24, CI run 47561639538 SUCCESS on SHA 19c6a81445549f1ed8e0537d86c6b61adc365440; 208 unit + 98 instrumented tests, zero failures/errors/skips; debug APK uploaded and SHA-256 verified. Conservative quota policy implemented.
- PBOX-1B internal dashboard: PR26, current SHA bff794d715cf2a86560700cec3d09f1fc1594a3b; run 47562102996 in progress after earlier scope-placement correction. Reader uses StatFs on filesDir, displays total/free/reserve/recommended Lite quota; not an app-owned usage measurement.
- PBOX-2 SAF: PR27, SHA c4e4a0ff9358cba9d1f7924cb40c523a9aba16e0; user-selected OpenDocumentTree URI and persisted grant state, run 47562161893 in progress. No file copying yet.
- PBOX-3A stream core: PR28, SHA 3ba8dbab745ddda023313c6dcf664b1ad639647a; fixed 64 KiB buffer, SHA-256, size cap and cancellation, run 47562232694 in progress.
- PBOX-3B catalog policy: PR29, SHA da2a5bebdcabb5f8788c7360380ba754aa014ee5; hash/size duplicate matching and expiry eligibility for unpinned app-managed copies only, run 47562311447 in progress.
- PBOX-3 persistent catalog, copy transaction/readback and actual OfflineLibrary TTL integration remain incomplete. No cleanup worker added. Originals/provider references are protected by policy, but end-to-end cleanup is not yet implemented.


## Auditoria de lotes CI concluídos — 05/12/2026

### APKs e relatórios conferidos manualmente
- PR25 DEX-APP-1A, SHA 4e4f159a4ca4145dd5da76f5dc247ed458c88a57, run 47561992204 #546 SUCCESS: 203 unit + 99 instrumentados = 302, 0 falhas/erros/ignorados. APK artifact 15951156502, ZIP SHA256 3297e02464eaccd2be49bb7c7911b2f10077a78cdb3837e0956366da65c655b3, APK SHA256 29c08526921508d0d75218d6c32ad0047ac6409938bf475d2370ff242f8daa4e.
- PR26 PBOX-1B, SHA bff794d715cf2a86560700cec3d09f1fc1594a3b, run 47562102996 #547 SUCCESS: 208 unit + 99 instrumentados = 307, 0 falhas/erros/ignorados. APK artifact 15951301289, ZIP SHA256 afa5099445b3f6d1ee725b59b26f751278e7fa64615899aae5250064ac2110a7, APK SHA256 d71f06c38c1c41c6218e4b1c1aebc996cf46d4fbace40493cc3ba106425ed6d0.
- PR27 PBOX-2 SAF, SHA c4e4a0ff9358cba9d1f7924cb40c523a9aba16e0, run 47562161893 #548 SUCCESS: 212 unit + 100 instrumentados = 312, 0 falhas/erros/ignorados. APK artifact 15950642351, ZIP SHA256 64d097f01e1d928f64ce1a7fb3e17ce4833b16e9bc59d4f80166d9021d1cfb81, APK SHA256 8b1bcdf28ef6920987779d2e4ed6bd08241f370d36652b162885237be2f26589.
- PR28 PBOX-3A stream + SHA256, SHA 3ba8dbab745ddda023313c6dcf664b1ad639647a, run 47562232694 #549 SUCCESS: 217 unit + 100 instrumentados = 317, 0 falhas/erros/ignorados. APK artifact 15950661765, ZIP SHA256 d5768ec8ee2cb06527184c55857996a02820a230cb6c9ab94e78538066bce208, APK SHA256 43c8c8132e100c5e51f47836aefc64673d237c549bea749aedb820a51770f62e.
- PR29 PBOX-3B dedup/expiry policy, SHA da2a5bebdcabb5f8788c7360380ba754aa014ee5, run 47562311447 #550 SUCCESS: 223 unit + 100 instrumentados = 323, 0 falhas/erros/ignorados. APK artifact 15950198565, ZIP SHA256 2f07f2000be82eaafd9a78a2b2c01aeba084fff47045249dc68653cb03ee1f31, APK SHA256 c8f2e7896b1f9bed3a2a792800f14879afad495e23bb7a3e536548fe0319e164.

### Lotes ainda em validação
- PR30 DEX-PLATFORM-0b per-display launch preflight, HEAD 4cca419c480bfbdf35338cc03e12a168ac9b34bd, run 47562683907 #555 em andamento; versões anteriores c392 (#552) e df1509 (#554) também foram iniciadas. Somente o SHA mais novo poderá validar o HEAD atual.
- PR31 DEX-APP-1B recent apps, HEAD 392fb7c7d99c98c03f157255a6df6c642ca305a3, run 47562895138 #556 em andamento.
- PR32 PBOX-3C catálogo atômico, HEAD aaa08838923bb983fe7d93605bb6c5c84c760d9b, run 47563087616 #558 em andamento.
- PR29 docs-only HEAD atual contém correções de continuidade; o run #550 valida o SHA de código da PR29 antes da atualização documental, sem alterações Kotlin depois dele.

### Métrica
O Android geral permanece com seu número histórico de 62,25%; ele não é uma métrica DeX. DeX continua oficialmente NÃO CLASSIFICADO porque a matriz de pesos é proposta e DEX-PLATFORM-0b ainda aguarda o preflight público por display no PR30. Não declarar 70% nem atribuir os 8 pontos propostos antes da CI do SHA 4cca419c.


## Validação confirmada após conclusão dos runs — 05/12/2026

### Lotes concluídos com APK + relatórios inspecionados
- PR25 DEX-APP-1A — run #546 / 47561992204 SUCCESS; SHA 4e4f159a4ca4145dd5da76f5dc247ed458c88a57; 203 unit + 99 instrumentados = 302; APK SHA256 29c08526921508d0d75218d6c32ad0047ac6409938bf475d2370ff242f8daa4e.
- PR26 PBOX-1B — run #547 / 47562102996 SUCCESS; SHA bff794d715cf2a86560700cec3d09f1fc1594a3b; 208 + 99 = 307; APK SHA256 d71f06c38c1c41c6218e4b1c1aebc996cf46d4fbace40493cc3ba106425ed6d0.
- PR27 PBOX-2 — run #548 / 47562161893 SUCCESS; SHA c4e4a0ff9358cba9d1f7924cb40c523a9aba16e0; 212 + 100 = 312; APK SHA256 8b1bcdf28ef6920987779d2e4ed6bd08241f370d36652b162885237be2f26589.
- PR28 PBOX-3A — run #549 / 47562232694 SUCCESS; SHA 3ba8dbab745ddda023313c6dcf664b1ad639647a; 217 + 100 = 317; APK SHA256 43c8c8132e100c5e51f47836aefc64673d237c549bea749aedb820a51770f62e.
- PR29 PBOX-3B — run #550 / 47562311447 SUCCESS; SHA da2a5bebdcabb5f8788c7360380ba754aa014ee5; 223 + 100 = 323; APK SHA256 c8f2e7896b1f9bed3a2a792800f14879afad495e23bb7a3e536548fe0319e164.
- PR30 DEX-PLATFORM-0b preflight — run #555 / 47562683907 SUCCESS; SHA 4cca419c480bfbdf35338cc03e12a168ac9b34bd; 199 + 98 = 297; APK SHA256 57f1da8343f7e887b4f1d5a9ac150abb897db126b71a59b670d1de2b9557b72b. Report JSON inclui resultado por display; API <26 UNSUPPORTED, API 26–28 UNKNOWN, API 29+ usa ActivityManager público. Secondary HOME continua UNKNOWN.

Todos os resultados acima têm 0 falhas, 0 erros e 0 testes ignorados. Os APKs e relatórios foram baixados dos artefatos correspondentes e os hashes dos APKs extraídos foram calculados localmente.

### Ainda em andamento
- PR31 DEX-APP-1B recents: run #556 / 47562895138, SHA 392fb7c7d99c98c03f157255a6df6c642ca305a3.
- PR32 PBOX-3C catálogo atômico: run #558 / 47563087616 valida SHA aaa08838923bb983fe7d93605bb6c5c84c760d9b; atualização documental HEAD 8f22dca856e2c4de5052fd8e152fd28427b91d37 em run #559 / 47563303030.
- PR33 DEX-APP-1C favoritos: run #560 / 47563461667, SHA f2332aa4f2825d146eb19016c542ae6ef5996a84.

### Métrica honesta
DEX-PLATFORM-0b agora cumpre o lote de 8 pontos na matriz DeX proposta, após PR30 SUCCESS. Isso é 8/100 pontos propostos, não 70%. O progresso oficial DeX permanece não classificado até aprovação do denominador. O 62,25% Android geral continua isolado e não é reutilizado. Não houve homologação física de OEM, USB-C/HDMI, DeX-like behavior, multi-window ou third-party app windows.

### PhoneBox
PBOX-1, PBOX-1B, PBOX-2, PBOX-3A e PBOX-3B passaram CI integral e geraram APK. PBOX-3C aguarda CI. Catálogo e política não autorizam ainda exclusão automática; falta integração end-to-end do copy transaction com TTL da OfflineLibrary. PBOX-4, PBOX-5 e PBOX-6 permanecem pendentes.


## Evidência final adicional — PR31/PR32 (05/12/2026)
- PR31 DEX-APP-1B recent apps: run #556 / 47562895138 SUCCESS no SHA 392fb7c7d99c98c03f157255a6df6c642ca305a3; 207 unitários + 100 instrumentados = 307, zero falhas/erros/ignorados. APK artifact 15950688606; ZIP SHA256 e0b6088c36556e6b2033d03653a1e9c58db42d063d3f47cbc6a37c450aedd4e3; APK SHA256 e95f07d3eb33112e36f6786327b2e562410d79b03a27914d3dc4db9e5fbe042d.
- PR32 PBOX-3C catálogo atômico: run #558 / 47563087616 SUCCESS no SHA aaa08838923bb983fe7d93605bb6c5c84c760d9b; 223 unitários + 104 instrumentados = 327, zero falhas/erros/ignorados. APK artifact 15950783434; ZIP SHA256 19aedc6fea6b10a026ee597d598388ed1b952472f6bb5ec564dca2e2e6ece06d; APK SHA256 1f604b201c3e8131ce58422dd0b6dcf3dd485526a12de8da77aaa8ce7e395f84.
- PR32 HEAD documental atual é feac74cb0482327c3f8fdfba0fff96ebbc1af0a1; commits posteriores ao SHA aaa088 são apenas docs. Run #562 valida atualização de documentação; não altera o APK/código já validado.
- PR33 DEX-APP-1C: run #560 falhou em um teste de ordenação de favorito recém-adicionado. Correção publicada em SHA 793aefcb34d02543391db0895ecde3d1b72a087e; run #563 em andamento. Não creditar PR33 ainda.

Resumo dos lotes agora CI-validados: PR23, PR24, PR25, PR26, PR27, PR28, PR29, PR30, PR31 e PR32. PR33 segue pendente. Todos os 10 lotes concluídos tiveram APK e relatórios inspecionados; nenhuma PR foi mesclada.


## Atualização de continuidade — rodada de expansão DeX + PhoneBox (05/12/2026, checkpoint posterior)

### Novos lotes com CI + APK + relatórios inspecionados
- PR33 DEX-APP-1C favoritos — SHA 793aefcb34d02543391db0895ecde3d1b72a087e; run #563 / 47563745611 SUCCESS; 208 unitários + 100 instrumentados = 308; zero falhas/erros/ignorados; APK SHA-256 6af628e69049e3f77f957cd9edf2f2c519d22c424c0903e35208de57d9c869a5.
- PR34 PBOX-3D OfflineLibrary → PhoneBox catalog — SHA 1228c6b86b08581a44bc8dc8e0948d656f6d9425; run #567 / 47565266238 SUCCESS; 224 + 106 = 330; APK SHA-256 847b27bfcc674316ab68e5b9d473daa023f88d3b85cdb57d8f9a4acfc665007e.
- PR35 DEX-INPUT-1A — SHA 317f9edf66791dce12990767b863469d1e9d2512; run #573 / 47566327816 SUCCESS; 214 + 101 = 315; APK SHA-256 2ac16e7dc3fd280e62ebfda43a4b6c81077ab1a1fc2b39daa92a8ce36d7212b2. Implementa modos AUTO/PHYSICAL/PHONE/MIXED, inventário físico lifecycle-bound, touchpad de navegação e texto IME restrito ao Lyravoxen.
- PR37 PBOX-4A DesktopWorkspace — SHA f6ade308147e9f13d02c4e98753ed09a44bc2827; run #570 / 47566057305 SUCCESS; 224 + 107 = 331; APK SHA-256 7aebcca1e8acecb66edeffb0ff91a4956ffec00c4c99a64fbc60f001863c6d6e.
- PR38 PBOX-5A reconexão SAF/hotplug — SHA a4c7c953347cdb4c4d34a5c95041a9989eed550d; run #574 / 47566485026 SUCCESS; 225 + 108 = 333; APK SHA-256 e8dd449f0f9977b6413399ff6b5dd83e2737c122a7b96cf0e9133962572c873c.

Os cinco runs acima tiveram zero falhas, erros ou testes ignorados. Artefatos e APKs foram baixados; hashes foram calculados sobre os APKs extraídos.

### PRs abertas e validação pendente
- PR36 DEX-AUDIO-1A — branch feature/android-dex-audio1-route-inventory, HEAD 4d12b3f60fdee94220b1c877fb2d937cdc613ea6; ainda sem run CI associado na última consulta. Não creditar.
- PR39 PBOX-6A pairing seguro — branch feature/android-phonebox-pbox6-secure-pairing, HEAD ed14976a94dbc325168d484ad685e3e072ec6d35; run #577 / 47566870726 em instrumentação. Não creditar antes do APK/relatório do SHA atual.
- PR40 DEX-INPUT-1B ponteiro do celular — branch feature/android-dex-input1b-phone-pointer, HEAD 54c58832579d6ea0a0a7cf693022ae899dfd431e; run #576 / 47566816999 em instrumentação. Não creditar antes do APK/relatório.
- PR41 PBOX-5B exportação SAF — branch feature/android-phonebox-pbox5b-saf-export, HEAD 38584325fb196de24f2010d8ceb6c5e15e5a6543; run #582 / 47567243064 em instrumentação. Run #578 falhou antes em dependência indevida de PhoneBoxSharePolicy; corrigido removendo a dependência e definindo limite local de exportação. A nova execução precisa validar o HEAD atual.
- PR42 DEX-APP-1D fallback explícito para abrir app no celular — branch feature/android-dex-app1-phone-fallback, HEAD 68f11250731d6e2e952e980af41b678ffe46f47e; sem CI associado na última consulta. Não creditar.

### Escopo funcional entregue nesta rodada
- PBOX-3D: catálogo PhoneBox espelha snapshots verificados da OfflineLibrary; OfflineRequestStore continua autoridade de TTL e exclusão.
- PBOX-4A: PhoneBox aparece no DesktopWorkspace canônico como painel de cota, espaço, integridade e status SAF.
- PBOX-5A: observação de reconexão sem polling, com estados distintos PERMISSION_REVOKED e TEMPORARILY_UNAVAILABLE.
- PBOX-5B: exportação streaming para árvore SAF, SHA-256, limite de bytes, rollback do destino se falhar e origem interna preservada; botão adicionado à Biblioteca Offline.
- PBOX-6A: token de pareamento efêmero, expiração, nonce anti-replay e política de conteúdo; ainda não existe servidor de rede nem transferência de bytes.
- DEX-INPUT-1A/1B: controle por gestos/teclado IME e ponteiro limitado ao DesktopWorkspace; não injeta eventos em apps terceiros.
- DEX-AUDIO-1A: inventário público de saídas e handoff para configurações do Android; não presume rota selecionada nem força roteamento.
- DEX-APP-1D: fallback explícito para display principal após bloqueio no display externo; aguarda CI.

### Métrica e meta de 70%
A métrica oficial DeX continua NÃO CLASSIFICADA até o denominador/pesos serem formalmente aprovados. O 62,25% do Android geral não é reutilizado. Os 8 pontos de DEX-PLATFORM-0b continuam sendo 8/100 da matriz proposta, não 70%. Os novos lotes com CI aprovada demonstram avanço de implementação, mas não homologam comportamento OEM, apps de terceiros, USB-C/HDMI, áudio Bluetooth/USB/HDMI ou janelas multi-app em aparelhos físicos. Não declarar 70% sem scorecard aprovado e evidência por critério.

### Próximas ações prioritárias
1. Concluir runs #577, #576 e #582 e obter run para PR36/PR42.
2. Corrigir qualquer falha sem retirar assertions; baixar APK/relatórios e calcular SHA do APK.
3. PBOX-5B: testar exportação com SAF provider real em SD/USB e validar rollback/duplicata.
4. PBOX-6B: somente depois, implementar transporte local criptografado autenticado, limites e consentimento explícito; não abrir HTTP simples.
5. DEX-INPUT-1C: hit-testing de conteúdo interno e integração de teclado com mais campos Lyravoxen.
6. DEX-WINDOWS-2, DEX-SHELL-3, DEX-MULTI-4 e homologação física continuam pendentes.

Nenhuma PR foi mesclada automaticamente. PR21, PR22, PR23 e PR24–PR42 permanecem preservadas.

## Validação adicional confirmada — runs #576, #577 e #582 (05/12/2026)

- PR39 PBOX-6A pairing seguro: run #577 / 47566870726 SUCCESS no SHA de código ed14976a94dbc325168d484ad685e3e072ec6d35; 226 unitários + 110 instrumentados = 336; zero falhas/erros/ignorados; APK SHA-256 723b106a0c2bfca47c47b3f1014f49c620a45a61d9979b4717b89699cbff9dc0. HEAD documental posterior eba9bc88faf7ba74c02dadd5d93548bda8553b84 contém somente atualização de documentação.
- PR40 DEX-INPUT-1B ponteiro: run #576 / 47566816999 SUCCESS no SHA 54c58832579d6ea0a0a7cf693022ae899dfd431e; 216 unitários + 102 instrumentados = 318; zero falhas/erros/ignorados; APK SHA-256 3ec4cf1f898ed4152a757a63b50cfa55fe4f8c58c8437244bfefc3784a359cd8.
- PR41 PBOX-5B exportação SAF: run #582 / 47567243064 SUCCESS no SHA 38584325fb196de24f2010d8ceb6c5e15e5a6543; 225 unitários + 110 instrumentados = 335; zero falhas/erros/ignorados; APK SHA-256 b32cf80a6206667329a2a8e34494832c21ec2c73658d88df89fa5fb308db493e.

Os três relatórios e APKs foram baixados dos artefatos e inspecionados; hashes calculados localmente.

### PRs ainda sem CI/execução associada
- PR36 DEX-AUDIO-1A, HEAD 4d12b3f60fdee94220b1c877fb2d937cdc613ea6: sem run associado; não creditar.
- PR42 DEX-APP-1D fallback, HEAD bbf3b64d0323755df39325f1af3b304da63ecd58: sem run associado; não creditar.
- PR43 DEX-WINDOWS-2A, HEAD 679ff910db071e2e34d1f21df23049a60009612d: sem run associado; não creditar.
- PR44 PBOX-6B AES-GCM frames, HEAD b31996f9c196298f4bbb154b9c3d5cd8cd00c605: sem run associado; não creditar.

### Estado dos lotes funcionais
PBOX-5B agora possui botão de exportação na Biblioteca Offline, streaming para SAF com SHA-256, tamanho limitado, rollback de destino em falha e preservação da origem. Não há exclusão automática em SD/USB.
PBOX-6A + PBOX-6B oferecem token efêmero, nonce anti-replay e codec AES-GCM; não há servidor LAN nem transmissão de arquivos ativa.
DEX-INPUT-1A/1B passou CI e oferece modos, gestos, texto IME e ponteiro limitado à navegação do DesktopWorkspace.
DEX-AUDIO-1A e DEX-WINDOWS-2A aguardam CI. Nenhum desses diagnósticos comprova roteamento real ou janela livre OEM.

### Métrica
O total de lotes CI-validados aumentou, mas não equivale ao percentual de compatibilidade DeX. A métrica DeX permanece NÃO CLASSIFICADA até aprovar denominador e pesos; os 62,25% Android geral não são reutilizados. Nenhum valor de 70% será declarado sem critério aprovado e evidência. Homologação física ainda pendente.
