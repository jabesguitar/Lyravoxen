# STATUS — atualização 12/12/2026 — extração temporal cancelável validada

## CI validada
- CI #3884 / run `49005055283` / SHA `7c8778617490b781667a2513410569726366f36c`: SUCCESS 6/6, incluindo Sync Windows/Ubuntu, Cloud Worker, Playwright, Build Windows/artefatos e FlaUI Principal.
- HEAD de código: `7c8778617490b781667a2513410569726366f36c`.

## Mudança aprovada
- `LocalAudioFingerprintService.ExtractTemporalChromaFrames` recebe CancellationToken opcional; verifica cancelamento na entrada, por buffer e durante o loop de frames.
- UI Principal encaminha token à extração vocal e instrumental e ao hashing SHA-256 incremental assíncrono antes/depois da extração.
- Teste de token pré-cancelado incluído na suíte existente `AudioExtractionTests` do projeto PlaybackReferenceMapper.Tests, que já referencia o serviço e NAudio.
- #3883 teve falha de harness por teste no OfflineTests sem linked source; #3884 valida o teste reposicionado e Cloud Worker passou.

## Limites
- Decoder NAudio é síncrono por chamada de buffer; token é observado entre leituras/frames. Não alegar interrupção interna durante uma chamada de codec.
- Trust anchor/manifesto independente de produção continuam ausentes; mVocalToolkit trusted composition ainda não está conectado à UI.
- Score acústico permanece 92/100. Sem corpus PT-BR autorizado, dupla anotação, adjudicação e holdout, não declarar sincronismo real.
- Somente Principal; Equipe congelada; main, Android/APK/DeX, player, scheduler, timeline/cues ativas e projeção intocados.

## Próxima ação
- Auditar o custo máximo de uma chamada de decoder e os demais loops de processamento temporal, acrescentando checkpoints de cancelamento somente onde há trabalho longo sem observação, sem duplicar extrator/harness.

---

