# Continuidade Android — builds #113 a #118 e descoberta DisplayLink Direct

Data: 03/12/2026  
Branch: `feature/android-foundation`.

## Builds concluídas

| Build | Run ID | Commit | Resultado | APK / observação |
|---|---|---|---|---|
| #113 | `47025539209` | `1c0fb8105d01adbbe3a6c4a946651f05694b924c` | Sucesso | Artifact `15681137077`, 12.787.042 bytes, SHA-256 `51e4d48c40e53ccc898c8dab089190aaff61e02d518c61cc72947c0bd015491c` |
| #114 | `47025561328` | `809bc744f6e59eb9fbd859517a8b18c9070cfc84` | Sucesso | Artifact `15681462621`, 12.787.036 bytes, SHA-256 `90f88ab7d4fb80147a69e629e1d8c9d0691a0d9cfa7c43572dc2078cea8967e8`; workflow agora usa grupo único por run_id |
| #115 | `47025667986` | `a86d95c65dd772dbb44cd6ff4a29cab6193fa17b` | Sucesso | Artifact `15681965172`, 12.787.150 bytes, SHA-256 `fe291cd728dc2eb257cb6cb94f302c163530a118a55cd290f19ce2b1e595c5e6`; ComposeView solicita foco inicial |

Todos os três passaram por compilação Kotlin/recursos + JUnit, assembleDebug e upload. Artefatos expiram em 17/12/2026.

## Builds com falha

- #116, run `47025738711`, commit `b5384834b069ef58f15a5f70000a041869313107`: falha Kotlin porque `DesktopPresentation` foi passado diretamente ao `ComposeView`, mas não é `Context`.
- #117, run `47025857342`, commit `2c048339b8f1d36f7c0676b3b26b0691bf629a77`: repetiu a mesma incompatibilidade, pois incluía o código ainda incorreto.
- Correção enviada em `ef4a1b39c14909f41f5c10873fd01bf8aa01c249`: usar `getContext()` da Dialog/Presentation.
- Build #118, run `47025980823`: compilação Kotlin/recursos + JUnit já passou; assembleDebug estava em andamento na última consulta. Aguardando upload e resultado final.

## Mudanças validadas

- #113: políticas puras de seleção de monitor e recuperação da Presentation com testes JUnit.
- #114: pipeline deixa de usar grupo de concorrência por branch/ref, evitando substituir execução pendente.
- #115: ComposeView externo é focalizável e solicita foco inicial.
- #118 (a confirmar): contexto da Presentation é passado ao ComposeView por `getContext()`; também inclui seleção que evita o display que já hospeda a Activity e diagnóstico USB DisplayLink indicativo com testes.

## Descoberta tecnológica crítica — DisplayLink Direct 2.1.0

A pesquisa atual da Synaptics (release 2.1.0, 16/11/2026) confirma Android USB sem root:
- `UsbManager` pede permissão, `openDevice()` entrega file descriptor, JNI chama `dlsdk_usb_attach_device()`.
- SDK envia frame buffers diretamente a monitores DisplayLink, sem precisar que Android registre o monitor como display do sistema.
- Suporta Android ARM64 (`arm64-v8a`), API21+, libusb >=1.0.27 e múltiplos monitores.
- Requer adaptador DisplayLink genuíno e USB Host/OTG; USB 3.2 Gen1 é recomendado para maior resolução/banda.
- Para o Lyravoxen, a UI e a entrada mouse/teclado precisam ser renderizadas/roteadas pela própria aplicação; o SDK não cria automaticamente um Android Display com cursor/teclado integrado.
- Core proprietário/fechado. O contrato permite redistribuição object-code sob condições para chips Synaptics, mas limita finalidade e uso. Não embutir no APK sem confirmação escrita de licença, distribuição em produção e eventual custo.

Documentos:
- `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`
- `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`
- `docs/DISPLAYLINK_DIRECT_LICENSE_REVIEW.md`

## Próximas ações

1. Confirmar #118 (APK + artifact).
2. Continuar testes automatizados do desktop nativo/Presentation.
3. Decidir sobre DisplayLink Direct somente após confirmação de licença/custo; protótipo planejado em etapas: frame sólido, UI estática, letras dinâmicas, input.
4. Manter DP Alt Mode + Presentation como rota principal para hardware com vídeo nativo.
5. Não confundir DisplayLink Presenter/SMI InstantView (espelhamento) com DisplayLink Direct (envio direto de frames).
6. Sem homologação física ainda; nenhuma marca/modelo está certificado pelo Lyravoxen.


## Atualização final #118 — 03/12/2026

A build #118 foi concluída com sucesso. Artefato `15681382171`, tamanho 12.788.741 bytes, SHA-256 `879db1ae8b71849d26e7e02dc9fdac81e95ac94fd06a7ee55787f93c4a315731`; [baixar APK](https://github.com/jabesguitar/Lyravoxen/actions/runs/47025980823/artifacts/15681382171). Registro individual: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-118.md`.
