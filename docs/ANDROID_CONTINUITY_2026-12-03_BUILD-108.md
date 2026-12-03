# Continuidade Android — build #108 e evolução do desktop externo

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Escopo: somente Android; Windows e `main` preservados.

## Resultado da build #108 — APROVADA

- Run: [47025030684](https://github.com/jabesguitar/Lyravoxen/actions/runs/47025030684)
- Commit compilado: `8d12c9c6876132a1a111686939af4183989f9bdc`
- Resultado final: sucesso.
- Etapas concluídas: recursos/Kotlin + JUnit, geração `:app:assembleDebug`, upload de APK.
- Artefato: `Lyravoxen-Android-APK-debug`
- Artifact ID: `15679949063`
- Tamanho: 12.784.875 bytes
- SHA-256: `4118bb082d51baada9a089e9b10894b2f5745831c51514ae5275e8c0b8b5d30b`
- Expira em: 17/12/2026.
- URL da execução: https://github.com/jabesguitar/Lyravoxen/actions/runs/47025030684

A causa raiz das falhas #106/#107 foi corrigida: o diagnóstico não usa mais a propriedade inexistente `Display.realSize`; usa `Display.Mode` e `DisplayMetrics`. A aprovação #108 confirma compilação, testes automatizados existentes, montagem e upload do APK. Não confirma vídeo físico HDMI/DP nem DisplayLink.

## Alterações posteriores em validação

### Commit `355cdb7` — recuperação do ciclo de vida Presentation
- Implementado `Presentation.onStop()` no desktop externo.
- Se o Android encerrar a Presentation por perda de elegibilidade/foco/estado, o controlador limpa a referência obsoleta e tenta recuperar a apresentação.
- Fechamento manual continua respeitado; não deve ocorrer reabertura automática após o usuário ocultar o desktop.
- Run #109: ID `47025432589`; em andamento na última consulta.

### Commit `e9c12ec` — escolha de display na ordem do Android
- Alterado o seletor para usar o primeiro display válido e ligado retornado por `DISPLAY_CATEGORY_PRESENTATION`.
- Motivo: a API Android fornece a categoria em ordem de preferência do sistema; selecionar simplesmente a maior resolução pode escolher o monitor errado em docks com múltiplos displays.
- Run #110: ID `47025478135`; cancelado antes da execução por substituição de execução pendente no grupo de concorrência antigo.

### Commits `01edb39`, `991cfc0`, `1c0fb81` — políticas testáveis
- Extraídas políticas puras para escolha do display e recuperação da Presentation.
- Criado `ExternalDisplayPolicyTest.kt` com testes para:
  - preservar ordem de preferência do Android;
  - ignorar displays inválidos/desligados;
  - não selecionar quando não há display elegível;
  - recuperar após encerramento inesperado;
  - não reabrir após fechamento manual ou parada do controlador.
- Run #111 (ID `47025529585`) foi cancelado enquanto pendente, antes da inclusão completa das políticas/testes.
- Run #112 (ID `47025534842`) estava pendente para o commit `991cfc0`.
- Run #113 (ID `47025539209`) estava pendente para o commit `1c0fb81`.

## Ajuste do pipeline

A configuração anterior `cancel-in-progress: false` impedia cancelar o job que já estava executando, mas o GitHub mantém apenas uma execução pendente por grupo de concorrência. Assim, commits rápidos ainda podiam substituir uma execução pendente anterior.

No commit `809bc74`, o grupo passou a usar `github.run_id`, tornando cada execução independente e deixando o GitHub gerenciar a fila de runners. Isso evita cancelamento por colisão de grupo entre commits. O run disparado por essa alteração deve ser consultado no Actions (esperado #114, confirmar número real).

## Pesquisa tecnológica registrada

Arquivo: [ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md](ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md)

Conclusões:
- DP Alt Mode é o caminho físico prioritário quando confirmado para modelo/variante.
- Android 16 QPR3 connected display oferece ambiente desktop nativo em aparelhos compatíveis; não é universal nem API Samsung.
- DisplayLink Presenter é rota de espelhamento com OTG/hardware genuíno, não desktop independente do Lyravoxen.
- DisplayLink Direct é tecnicamente interessante, mas SDK proprietário e integração Android USB não-rooted ainda não está suportada na documentação consultada; não integrar sem suporte/licença.
- MHL/SlimPort/MyDP apenas para modelos específicos confirmados.
- Rede/TV Box/Miracast continuam contingência.

## Estado funcional e limites

- O controlador já enumera displays de apresentação, cria uma Presentation própria, atualiza conteúdo, reage a eventos add/remove/change e integra áudio/atalhos.
- O diagnóstico coleta dados de dispositivo, USB e displays; não pode provar DP Alt Mode pelo software.
- A interface desktop é uma base funcional em evolução, não paridade completa com a versão Windows.
- Ainda não há homologação física em telefones, docks, cabos, monitores ou DisplayLink.
- CI verde prova apenas as etapas automatizadas executadas no pipeline.

## Próximas etapas

1. Confirmar #109 e as builds pendentes da seleção/políticas.
2. Confirmar build do HEAD atual após ajuste de concorrência.
3. Auditar foco e navegação real de teclado/mouse no ComposeView externo.
4. Criar testes unitários para estado do desktop e hot-plug por políticas puras.
5. Melhorar diagnóstico USB com identificação indicativa de dispositivos DisplayLink por VID/PID, sem declarar saída de vídeo por isso.
6. Separar matriz de compatibilidade por modelo/variante, com documentação oficial e evidência de teste físico.
7. Completar e testar cada módulo Android (áudio/fila, letras, Bíblia, offline, controle remoto).
8. Preparar plano de validação física para DP Alt Mode, docks com PD, 4:3/16:9, 720p/1080p, densidade, desconexão/reconexão, mouse, teclado e áudio.

## Regra de retomada

Ler este arquivo, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/ANDROID_IMPLEMENTATION_LOG.md` e `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`. Consultar Actions/HEAD antes de qualquer nova alteração. Não repetir etapas aprovadas e não tocar em Windows/`main`.



## Correção de pesquisa tecnológica — 03/12/2026

A conclusão antiga deste registro de que DisplayLink Direct Android USB não-rooted não estava disponível ficou desatualizada. A release 2.1.0 (16/11/2026) agora documenta explicitamente suporte não-rooted via `UsbManager`, JNI e libusb, além de um sample Android. Consulte a correção atual em `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`. A rota agora é candidata prioritária para protótipo independente via adaptador DisplayLink, condicionada a confirmação de licença/custo e teste físico. O core permanece proprietário/fechado; não embutir sem validação dos termos.
