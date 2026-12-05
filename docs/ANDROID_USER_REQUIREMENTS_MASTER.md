

## Atualização de execução — CI #432 — 05/12/2026

- Código submetido: `2c6628f3d063f0e53be1df7c36cc68a2d1cda82c`.
- A tarefa `1 - Compile Android layout and Kotlin sources` terminou SUCCESS. Ela executa `:app:processDebugResources`, `:app:compileDebugKotlin` e `:app:testDebugUnitTest`; portanto compilação principal e tarefa unitária passaram. Contagem exata de unitários aguarda o relatório final.
- A etapa `1b - Run Android instrumentation tests on a secondary-display emulator` está em andamento na última consulta. APK e upload ainda pendentes.
- Não iniciar novo push de código enquanto #432 estiver em execução; isso cancela o run pela regra de concorrência. Atualizações documentais não alteram os paths do workflow.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47519519150.


---
## CHECKPOINT ADICIONAL — 05/12/2026 — resultado #431 e #432

### CI #431 — resultado final verificado
- Run `47518560988`, código SHA `c995b34a4294296c733aac605b351c61e8d80ed8`: compilação principal SUCCESS; compilação AndroidTest SUCCESS; 165 testes unitários (31 suítes), 0 falhas/erros/ignorados; instrumentados 63/65, 2 falhas; APK skipped.
- Artifact de relatórios `15931624564`, SHA-256 do ZIP `a5f958b38d9aee461b0d028a5fa600124613556530e98f57c91fc9616956d795`.
- Falha 1: `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands`: `prepared-next-move-down-0` não estava exibido. Causa: o nó está dentro de LazyColumn que fica dentro de Column verticalScroll; rolar somente o nó filho não torna o cartão pai visível.
- Falha 2: `ExternalDesktopControllerInstrumentedTest.externalDesktopFollowsSecondaryDisplayAndHostLifecycle`: sessão ativa migrou de display 2 para display 3 (`activeDisplay=3, frameMonitoring=true, expectedDisplay=2`). O controlador pode abrir outra tela elegível quando uma tela é removida; o teste anterior exigia fechamento absoluto e classificava a migração legítima como falha. A asserção final continua exigindo encerramento depois que todas as telas simuladas são removidas.
- Contagem instrumentada: 63 PASS / 2 FAIL, 0 skipped. Não houve APK, não houve aprovação funcional integral.

### Correções enviadas para #432
- Commit `2c6628f3d063f0e53be1df7c36cc68a2d1cda82c`.
- Fila: teste agora chama `performScrollTo()` no cabeçalho `FILA LOCAL DE PRÓXIMAS MÚSICAS • 2` para mover a coluna externa; depois faz scroll no botão, exige `assertIsDisplayed()`, `assertIsEnabled()`, `performClick()` e mantém `assertEquals(Pair(0,1), moved)`. Não relaxar callback.
- Desktop externo: helper `sessionIsClosedOrMigrated` aceita somente (a) sessão completamente fechada, sem frame monitoring; ou (b) sessão transferida para outro display diferente do removido, válido, ligado e com frame monitoring ativo. Não aceita reter o display removido. Depois de remover todos os overlays, a sessão ainda precisa fechar completamente.
- **CI #432** run `47519519150`, SHA `2c6628f3d063f0e53be1df7c36cc68a2d1cda82c`: iniciada; na última consulta estava no início do setup JDK 17. Acompanhar: https://github.com/jabesguitar/Lyravoxen/actions/runs/47519519150. Não fazer push de código enquanto estiver em execução para não cancelar.

### P2-05A backup — estado
- Codec JSON versão 1, política de áudio `uri-references-only`, cinco testes unitários verdes em #430/#431. Ainda sem integração SAF/store e sem crédito.
- Próximos passos continuam: merge atômico no AndroidLibraryStore; CreateDocument/OpenDocument; leitura/escrita em Dispatchers.IO; mensagem de áudio como referência; testes instrumentados e APK.

### Métrica — não alterar antes de #432
- Progresso global aceito: 58,25%.
- Crédito nesta conversa: +4,50 p.p. anteriores, ainda faltam +0,50 p.p. para atingir a meta mínima de +5,00 p.p.
- P1-05 +1,50, P2-06 +1,00, P2-05A +1,50 continuam 0,00 creditados até gates completos e APK. #431 não conta como gate verde.

### Próxima ação
1. Acompanhar #432 e ler XMLs completos; se verde, baixar APK, confirmar tamanho/hash e validar 65/65 ou o total atualizado.
2. Se fila falhar novamente, inspecionar semantics tree e hierarquia scrollável, sem retirar assertions.
3. Se teste externo falhar, verificar se a falha é sessão órfã no display removido ou migração para display válido; distinguir claramente os dois casos.
4. Depois de gate verde, avaliar crédito P1-05/P2-06 e continuar P2-05A.
# Lyravoxen Android — requisitos e ideias-mestre do usuário

Este documento consolida requisitos explícitos e decisões do usuário para impedir perda de contexto entre conversas. Não transforma sugestões do assistente em decisões aprovadas. O estado de implementação é separado do desejo do produto.

## 1. Escopo e limites obrigatórios

- Produto desta trilha: **APK Android gratuito** do Lyravoxen. O usuário esclareceu que esta continuação não deve voltar a trabalhar no desktop Windows.
- Repositório `jabesguitar/Lyravoxen`, branch `feature/android-foundation`. Não alterar `main`, não fazer merge, não tocar nos projetos/workflows Windows.
- Kotlin + Jetpack Compose/Material3; JDK 17; minSdk 23 sem elevação. Sem root, sem Shizuku, sem APIs pagas ou serviços pagos.
- Preservar todo o trabalho anterior: áudio Media3/MediaSession, fila, letras, pedidos/ACKs, biblioteca offline, controle remoto, projeção e sessão multi-display.
- Toda conversa deve começar consultando GitHub/HEAD/Actions e arquivos de continuidade; toda conversa termina com novo comando pronto para colar em outro chat.
- Meta de +5,00 p.p. reais por conversa. Crédito exige implementação, commit, testes/build aprovados e artefato quando aplicável. Não contar planos, testes cancelados ou código sem validação.

## 2. Experiência e compatibilidade

- Interface Android nativa/adaptativa, não uma cópia da interface desktop: fontes legíveis, navegação clara, cartões e cantos arredondados, botões modernos, tema claro/escuro, ícone visível ao instalar APK.
- APK leve para aparelhos econômicos/antigos e atuais. Dispositivos de referência citados: Moto G7 Play, Moto G9 Play, Moto G32, Xiaomi Redmi Note 13 e Samsung antigo. Compatibilidade deve ser comprovada por testes reais; emulador não equivale a aparelho físico.
- Modo desktop tipo DeX independente do Samsung DeX e do Windows, com saída externa USB-C e adaptadores HDMI/VGA/USB/Ethernet quando suportados pelo aparelho e Android.
- Ao usar monitor/TV, o celular deve continuar utilizável e, quando o Android/hardware permitir, áudio e sessão devem permanecer ativos mesmo com outras atividades no telefone.
- Arquitetura própria com Android Presentation/multi-display; documentar matriz de compatibilidade e limitações de cada aparelho/adaptador.

## 3. Letras, áudio e sincronização

- Cadastro e biblioteca locais de letras; sincronizar letra com áudio/vídeo, blocos/estrofes e marcação manual; prévia antecipada para o operador; controle de quantidade de linhas e proporção de projeção são requisitos de produto a preservar.
- Preservar exatamente título, autor/compositor e intérprete digitados pelo usuário. Não substituir metadados manuais pelo título do vídeo YouTube.
- Importar/selecionar áudio MP3/WAV e outros formatos Android compatíveis; guardar em biblioteca do app em vez de abrir externamente quando a ação for download/importação.
- Player Media3, sessão persistente, fila de áudio, repetição, avanço automático e controles de sessão; não quebrar reprodução quando o telefone muda de atividade ou a tela externa é usada.
- Reconhecimento/extração de letras e sincronização automática gratuita/local-first é uma meta; validar fontes, direitos autorais, disponibilidade e viabilidade técnica antes de afirmar que já existe.

## 4. Próxima música e YouTube

- Campo para link/pesquisa YouTube, busca e pré-visualização internas, histórico e fila local; adicionar, carregar em Letras, reordenar e remover sem depender de computador conectado.
- Pastas/playlists de louvores para organizar conjuntos de músicas.
- O usuário mencionou busca em múltiplas abas e limite diário de 15–20 links. Tratar como requisito de planejamento, sujeito a termos, cotas e limites técnicos.
- Usuário deseja player/browser sem anúncios. Não prometer remoção de anúncios do player oficial, não baixar nem extrair áudio de YouTube, não contornar restrições da plataforma. O player incorporado oficial deve ser descrito corretamente.

## 5. Pedidos e biblioteca offline

- Site de pedidos já usado pelo projeto: `https://lyravoxen-pedidos.ferkt319.workers.dev/`. Manter fluxo de pedidos, sincronização e ACKs.
- Botão para salvar pedido recebido na biblioteca offline do app; funcionar em eventos mesmo sem internet após baixar/importar.
- Expiração configurável 7, 14 ou 30 dias, limpeza automática após vencimento.
- Se URL for áudio direto, baixar com validação; se não for, permitir importar MP3/WAV local como alternativa. Não tratar links YouTube/streaming como arquivo baixável.
- Quando houver internet, usar reprodução online; sem internet, usar cópia local quando existir.
- Segurança e privacidade: não expor tokens/PINs; não exportar credenciais no backup.

## 6. Backup e restauração

- Backup da biblioteca em JSON versionado via Android Storage Access Framework (SAF), com exportação e importação.
- Preservar músicas, IDs, título, intérprete, autor, URL, letra, timestamps, cues de sincronização, antecipação e pasta.
- Validar backup inteiro antes de mutar biblioteca; rejeitar versão/schema/IDs duplicados/timing inválido; merge por ID sem apagar biblioteca local; manter registro local quando empate ou timestamp local mais novo.
- Arquivos de áudio não são embutidos: exportar apenas referências URI e avisar que outro aparelho pode exigir selecionar/importar os arquivos novamente.

## 7. Guardiões de desempenho e estabilidade

- O usuário aprovou Device Guardian e Freeze Guardian para proteger aparelho, áudio e desktop externo de congelamentos.
- Monitorar memória, carga, térmica, energia, taxa de quadros e estabilidade; reduzir carga quando necessário sem encerrar indevidamente a sessão de áudio/tela externa.
- Preservar StrictMode de debug e operações de disco/rede em Dispatchers.IO; evitar trabalho pesado na main thread.

## 8. Identidade visual

- Visual premium, moderno, leve, cantos arredondados, ícones claros, botões com acento neon discreto, modo claro/escuro.
- Ícone do aplicativo deve aparecer corretamente na instalação do APK.
- Layout externo deve aproveitar monitor sem sacrificar legibilidade nem bloquear o uso do telefone.

## 9. Estado de implementação conhecido em 05/12/2026

### Validado integralmente
- CI #421: 158 unitários + 64 instrumentados = 222/222; APK artifact `15915189174`, SHA-256 `736bd84e4166742aeaa065fa539927df4ccfa63282ecbc17e69493dde5183b03`.
- P1-03 e P1-04: +4,50 p.p. aceitos no progresso oficial de 58,25%.

### Implementado, mas gate completo ainda pendente
- Fila local Próxima e teste de UI para enqueue/load/move/remove. Callback de mover falhou em #423/#426; #431 testa seletor semântico e clique real após corrigir imports.
- Pastas/playlists em `SavedSong.folder`, filtro Todas/Sem pasta/pasta e compatibilidade com dados antigos. Crédito P2-06 ainda pendente de CI integral + APK.
- Codec de backup JSON v1, com cinco testes unitários verdes em #430. Falta integrar SAF e merge no armazenamento Android. Crédito P2-05A ainda 0,00.

### Última CI em execução
- #431, run `47518560988`, commit `c995b34a4294296c733aac605b351c61e8d80ed8`. Compilação principal e compilação AndroidTest aprovadas; instrumentação em andamento na última consulta. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47518560988.

## 10. Propostas do assistente que não são decisões do usuário

- Qualquer escolha de biblioteca, algoritmo, formato adicional, estratégia de sincronização, provider ou implementação além dos itens explicitamente aprovados deve ser registrada como proposta até o usuário confirmar.
- Não marcar uma proposta como aprovada só porque foi codificada ou discutida.

## 11. Registros relacionados

- `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `HISTORICO_LYRAVOXEN_8.md`.
- `docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md`, `docs/ANDROID_COMPLETION_ROADMAP.md`, `docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md`, `docs/ANDROID_BUILD_INDEX.md`, `docs/ANDROID_FEATURE_PARITY.md`, `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`.
- Arquitetura e pesquisas: `docs/ANDROID_ARCHITECTURE.md`, `docs/ANDROID_ARCHITECTURE_OPEN_SOURCE_RESEARCH_2026-12-04.md`, `docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md`, `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`, `docs/ANDROID_DEX_TEST_CHECKLIST.md`, `docs/ANDROID_POWER_THERMAL_STRATEGY.md`, `docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md`.
- Continuidade detalhada: todos os arquivos `docs/ANDROID_CONTINUITY_*` e `docs/LYRAVOXEN_CHECKPOINT_*` devem ser preservados; não apagar histórico antigo.


## Complemento de requisitos históricos do usuário — 05/12/2026

- Sincronização de letras: usuário pediu reconhecimento de músicas por link YouTube, antecipação/preview antes da voz, controle de quantidade de linhas (1–10; uso típico de 3–5), proporção de projeção 4:3 e sincronização por blocos/estrofes.
- Fontes de letras consideradas pelo usuário: Cifra Club, letra.com e Harpa Cristã. Em uma revisão de UI, o usuário pediu remover botões/atalhos dessas fontes da interface; isso não apaga a ideia de ingestão/importação de letras por fontes compatíveis, mas qualquer integração deve respeitar direitos, termos e disponibilidade.
- YouTube: busca interna, mais de uma aba, histórico e limite diário planejado de 15–20 links; player oficial incorporado, sem baixar/extrair áudio. Desejo de reduzir/remover anúncios foi expresso, mas não prometer bloqueio de anúncios do YouTube nem contornar controles do serviço.
- Biblioteca e pedidos: guardar MP3/WAV offline; botão de download offline na aba Pedidos; importar arquivo local quando a URL recebida não for áudio direto; baixar para armazenamento do app (não abrir o arquivo por engano); reprodução online quando possível e cópia local quando offline; expiração 7/14/30 dias com remoção automática.
- Compartilhamento do site de pedidos: tutorial simples para WhatsApp, link curto, nome de divulgação “Pedidos AD Comunidade Rafael” e QR code foram pedidos como materiais de apoio.
- Moderação de pedidos: o usuário cogitou registrar IP/MAC para bloquear/desbloquear solicitações. Tratar como requisito ainda não implementado; Android moderno restringe acesso a MAC e a coleta de identificadores exige minimização, transparência e revisão de privacidade. Preferir controle por token/limite de taxa no serviço, sem rastreamento oculto.
- Dados manuais: autor, intérprete e título devem permanecer exatamente como digitados; não substituir pelo título do vídeo.
- Projeção: integração com Holyrics/Rollerix foi discutida historicamente, mas a meta Android atual é um modo externo próprio e independente; não modificar o app Windows nesta branch.


## Execução #432 — status objetivo — 05/12/2026
A fila local está implementada na experiência, mas a prova instrumentada ainda falha ao localizar o botão mover dentro de LazyColumn interna. Não considerar fila validada até novo teste verde e APK. Modo desktop externo passou no teste de lifecycle multi-display #432. Requisitos históricos anteriores permanecem preservados.


## Regra operacional de continuidade — lotes duplos — 05/12/2026

O usuário solicitou que o trabalho avance em **lotes duplos** sempre que for tecnicamente seguro: duas tarefas relacionadas por lote, implementação e validação de cada uma, estado individual de concluído/pendente e atualização documental agrupada. Isso é uma regra de fluxo de trabalho, não uma aprovação automática de propostas técnicas. Não fazer push de código enquanto uma CI da mesma branch estiver ativa, pois o workflow cancela a execução anterior. Usar o intervalo para auditoria somente leitura.


## Atualização de validação — CI #434 / correção #435 — 05/12/2026

CI #434 run 47522225981: 165/165 unitários passaram; 64/65 instrumentados passaram; falha única em `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands`, botão `prepared-next-move-down-0` não exibido. Total 229/230 pass. Relatório artifact ID `15933008958`, 426390 bytes, SHA-256 `dbfdb0b0a0a4e4db448393bc6708b0ee6707547c881adeff1fa36f1733f673d4`. APK oficial não gerado/publicado. Correção #435 commit `8fb263225ab13ddbdd81bfe591d6b79596be2a48`: teste agora chama `performScrollTo()` e `assertIsDisplayed()` na lista interna para revelar a lista dentro do scroll externo antes de rolar seus itens; assertions de ações preservadas. CI #435 run `47522971285` estava em execução; verificar resultado. Não marcar fila como validada até todos os testes e APK passarem. Progresso oficial 58,25%; crédito histórico +4,50 p.p.; faltam +0,50 p.p. reais para meta mínima +5,00.


## Regra ampliada de integridade da biblioteca — 05/12/2026

A proteção contra JSON local corrompido deve cobrir **todas as mutações**, não apenas importação: `save()`, `delete()` e `mergeBackup()` devem usar leitura estrita e abortar diante de parse inválido, IDs duplicados ou estrutura inconsistente. A leitura permissiva que devolve `emptyList()` não pode ser caminho de escrita. A UI deve apresentar erro visível sem alegar biblioteca vazia nem apagar o conteúdo. Testes instrumentados devem confirmar que salvar, excluir e importar backup com biblioteca corrompida falham e preservam a string persistida byte a byte. `all()` deve propagar o erro ou retornar estado explícito de falha para a interface, nunca esconder corrupção como lista vazia.


## Gate #435 — P1-05 validado; P2-06 ainda bloqueado — 05/12/2026

CI #435 run `47522971285` SUCCESS no SHA `8fb263225ab13ddbdd81bfe591d6b79596be2a48`. Testes: 165 unitários + 65 instrumentados = **230/230 PASS**, zero falhas/erros/ignorados. APK artifact ID `15934850109`; APK 17.699.274 bytes, SHA-256 `b78b84206ddb8785190682e2c43eb8d8c8a423108c33afa3b36ecfbca1b6a0ec`. Reports artifact ID `15934895099`; SHA-256 `8211cd0cc0e6725145f2fb5094f41c79e9ba0865d45bf25c2d4e1961f96ec227`.

P1-05 fila local passa gate de UI e persistência: enfileirar, carregar, mover, remover, manter metadados manuais e ordem. Crédito aceito +1,50 p.p.; progresso global 59,75%; ganho nesta conversa +6,00 p.p., mínimo de +5,00 cumprido. P2-06 não creditar ainda: edição de música local sem URL pode criar novo ID e duplicar. Corrigir estado `editingSavedSongId`, botão Nova música e testes de edição com e sem URL. P2-05A backup permanece pendente: integração segura store/SAF. Endurecimento futuro também para leitura permissiva de `PreparedNextSongStore`.




## Continuidade 05/12/2026 — CI #437 e CI #438
CI #437 SUCCESS (run 47527424315, SHA 9a12ade710e89c0f5585eda660916b5553b65ec7): 172 unitários + 68 instrumentados = 240/240. APK 17.715.672 bytes, SHA-256 2c0fffb05c59efde0ce539da4d6cbacf70ca7cbd2a60ca56b4e525fede2be76f. Artefato ID 15936066592; relatórios ID 15936226159.
CI #438 (run 47528324754, SHA a2b87a3e51ca87e9d8866a18194b4743696bd2f9) valida reserva síncrona de ID, trava de save concorrente, geração do rascunho para descartar callbacks obsoletos e limpeza de pasta ao carregar item preparado. No momento do registro, QUEUED; aguardar antes de novo código.
Risco de áudio ainda não resolvido: localAudioUris é usado como fila Media3 e também como SavedSong.audioUris; evitar herança entre músicas sem apagar fila global/arquivos ou interromper reprodução sem decisão arquitetural.
P2-05A: LibraryBackupCodec JSON v1 e cinco testes existem; AndroidLibraryStore.readAll ainda usa fallback emptyList permissivo. Próximo lote deve implementar readAllStrict, exportBackup/mergeBackup, preservação byte a byte do JSON corrompido e SAF CreateDocument/OpenDocument com testes completos. Empate de timestamp preserva local. PreparedNextSongStore permissivo fica em lote separado.
Global oficial 59,75%; crédito desta conversa 0,00 p.p. até novo pacote funcional aprovado. Meta mínima desta conversa +5,00 p.p. reais; não creditar planejamento, documentação ou CI parcial.
Checkpoint compacto e comando de retomada atuais: docs/ANDROID_CHECKPOINT_ATUAL.md e docs/COMANDO_RETOMADA_ATUAL.md.



## Continuidade 05/12/2026 — CI #440–#443 / progresso funcional

- Global oficial 60,75%; crédito desta conversa +1,00 p.p. por P2-06 aceito na CI #441. Meta +5,00 p.p.; faltam +4,00 p.p.
- CI #440 SUCCESS: 175 unitários + 68 instrumentados = 243/243; APK SHA-256 3b89ca6b11725f6b2883edb9e4dead33f5436d99271cd07ac62c93ba18988c0f.
- CI #441 SUCCESS: 176 unitários + 71 instrumentados = 247/247; APK SHA-256 44c6cbdc066f942fc32c1dff2124e1b1141c09f526e8c868ee39483704c5fd56. P2-06 (+1,00) aprovado.
- CI #442 FAILURE: 176/176 unitários verdes; instrumentação teve 1 falha de inicialização em PreparedNextSongStoreInstrumentedTest porque três métodos retornavam Boolean, não Unit/void. Nenhuma assertion funcional falhou; APK skipped. Reports artifact 15937672944.
- Commit ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab corrige os três retornos sem retirar testes, integra SAF CreateDocument/OpenDocument, validação estrita do codec JSON, UI de backup, testes e endurecimento da fila local.
- CI #443 / run 47533063797 / SHA ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab: IN_PROGRESS na última consulta; compile em andamento. Não enviar código Android enquanto ativa.
- P2-05A +1,50 p.p. continua 0,00 até CI integral + APK do mesmo SHA. PreparedNextSongStore strict-read é endurecimento de integridade adicional, sem peso independente.
- P1-03 e P1-04 já foram creditados em #421 (+2,25 cada); P1-05 já creditado em #435 (+1,50). Não recontar.
- Proposta P2-05B está registrada em docs/ANDROID_BACKUP_MEDIA_ARCHIVE_PROPOSAL.md: ZIP portátil com manifesto e bytes reais de áudio, SHA-256, deduplicação, SAF, staging/rollback e remapeamento de URIs. Peso proposto +2,50, aguarda aprovação do usuário, ainda 0,00. Não implementar antes da aprovação.
- Tecnologias mantidas: Kotlin, Compose/Material 3, JDK17, minSdk23, Media3/MediaSession única, SAF, ContentResolver/Dispatchers.IO, Mutex, SharedPreferences commit verificado, JSON v1; sem APIs pagas/root/Shizuku.
- Decisão pendente: separar fila global Media3 do áudio individual SavedSong. Não limpar localAudioUris nem interromper player sem autorização.
- Próxima ação: concluir #443, auditar XMLs e APK/hash; se falhar, corrigir causa sem reduzir assertions. Se passar, creditar P2-05A +1,50 e global 62,25%; depois solicitar confirmação de P2-05B para completar a meta de +5,00 p.p. sem recontar pacotes.



## Fechamento CI #443 — 05/12/2026

- CI #443 / run 47533063797 / SHA ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab SUCCESS: 177 unitários + 76 instrumentados = 253/253, zero failures/errors/skipped.
- APK interno 17.732.048 bytes; SHA-256 27da09d6c30a7f0ed88edb824074cae27ad747df34cb500110cdfe7d97ba3fa9. APK artifact 15938154594; reports 15938955224.
- P2-05A +1,50 p.p. aprovado; P2-06 +1,00 p.p. aprovado. Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 para a meta mínima.
- P1-03/P1-04/P1-05 são históricos já creditados (#421/#435), não recontar.
- P2-05B continua proposta não aprovada, +2,50 p.p. propostos, 0,00 creditado. Só iniciar implementação após confirmação do usuário. Objetivo: ZIP portátil com manifesto, bytes de áudio, hash SHA-256, deduplicação, SAF, staging/rollback, validação zip-slip e remapeamento de URIs para armazenamento privado.
- Próximo comando: pedir confirmação para P2-05B; se autorizado, executar em dois lotes, sem APIs pagas/root/Shizuku, preservando Media3/MediaSession única, validar testes completos e APK do mesmo SHA.


## Continuidade técnica — Guardian / 05-12-2026

CI #444 validou o SHA fa40a469 com 179 unitários + 78 instrumentados = 257/257 e APK interno de 17.732.050 bytes (SHA-256 ce63dfb0b0bec7e57402af6ba3b97e9603811b2fe6856d05e78850251db601a8). O commit 42aaaa6a integra o próximo lote Guardian: cancelamento cooperativo de ProcessExitDiagnostics, thresholds térmicos OEM API35, listener API36 isolado, status previsto e testes. A validação do novo SHA ainda é obrigatória. O runner #444 foi API35; não comprova execução do listener API36. Progresso global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. para a meta mínima. P2-05B permanece aguardando aprovação explícita.


## Atualização técnica — 05/12/2026

- AndroidPowerMonitor com classificação por headroom e fallback API36 validado em CI #446 e API36 #1. Preservar minSdk23 e monitor base.
- Exportação de diagnóstico P2-11 preparada em PR draft #15, com allow-list e SAF; não aprovada para merge nem contabilizada.
- Relatório seguro exclui conteúdo do usuário, credenciais, rede, URIs e identificadores brutos; sem telemetria/upload automático.
- CI #446: 269/269 e APK validado; API36: 4/4. SHA APK 7b8c54d813c808ca8649f07a12f76b854e0aea89264b45cbbe60997f0e76a928.


## Requisito DeX — independência da Activity principal (05/12/2026)

Auditoria identificou que ExternalDesktopActivity já consome DesktopRepository e controla a sessão única via MediaController, mas comandos de Pedidos/Offline/Bíblia/remote ainda são processados por handlers no LaunchedEffect da MainActivity. Para cumprir independência real, mover ownership para AppGraph/DesktopCommandCoordinator de processo, sem Activity/Compose state. Plano e matriz em `docs/ANDROID_P0_03_APPSCOPE_COMMAND_OWNER_AUDIT.md` na branch `draft/android-p0-03-appscope-command-owner-audit`. Não declarar DeX completo até teste de destruição/recriação da MainActivity, comandos por domínio e homologação física.

- Limite de plataforma P0-03 documentado: API26+ pode manter ExternalDesktopActivity independente se FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e display elegível; API23–25 usa Presentation vinculada ao host e não deve ser descrita como sobrevivente à destruição da MainActivity. Em aparelhos sem display secundário, fallback seguro de telefone. Não inferir DP Alt Mode/HDMI/VGA/DisplayLink por USB-C. Auditoria atualizada até `9ada28300c2ae267cf72e135a773bc760656dc2f`.



## Regra operacional permanente — continuidade sem bloqueio por CI

O usuário exige continuidade ativa, sem interromper o trabalho por existir CI/branch em execução. A execução anterior deve continuar intacta; em paralelo, preparar outro lote independente, em branch separada, com análise, implementação, testes e documentação. Não esperar passivamente. Ao terminar cada run, auditar resultado do SHA exato e registrar. Não cancelar workflows, não sobrescrever resultados e não confundir runs concorrentes. Workflows Android configurados para concurrency key com github.run_id e cancel-in-progress false. Não misturar branches ou integrar código sem validação e aprovação quando aplicável.


## Índice de continuidade integral

O ledger consolidado de requisitos, ideias, tecnologias, decisões aprovadas versus propostas, critérios de validação e política de execução paralela está em `docs/ANDROID_CONTINUITY_REQUIREMENTS_TECHNOLOGY_LEDGER.md`. Manter este índice sincronizado com `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md`.



## Continuidade — progresso P2-11 e P0-03 (05/12/2026)

P2-11 PR #15 validou 279/279 testes, incluindo UI clipboard seguro e SAF MediaStore real; APK SHA 932702c189b5c310f6f7c15a060249b43433d310299953d7bd2e9ad3381d6e23. PR #16 acrescenta redaction IPv6/MAC em branch stacked, CI ainda em andamento.

P0-03A PR draft #17 prepara AppGraph/Application process-scoped e migra instâncias de stores, vaults, repositories e serializadores de comando. Não é o coordinator completo: consumer loop/handlers ainda na Activity. Não declarar desktop independente concluído e não mesclar sem autorização.


# REGRA SUPERSEDENTE — NÃO PARAR POR CI/BRANCH ATIVA (05/12/2026)

As instruções históricas anteriores que mandavam aguardar CI, não empilhar lotes ou não enviar código enquanto uma execução estivesse ativa foram preservadas como histórico, mas estão SUPERSEDIDAS pela orientação mais recente do usuário. A regra vigente é:

- Não parar o projeto nem a conversa por CI/build/branch ativa.
- Preservar a execução original e seu SHA; não cancelar, sobrescrever nem atualizar o head em teste.
- Continuar imediatamente em outra branch independente, preparando e implementando trabalho que não dependa do resultado ativo.
- Manter fila de lotes com dependências, branches, PRs, SHAs, runs, critérios e próxima ação.
- Não fazer push concorrente na mesma branch/head em validação; isso é proteção de integridade, não motivo para parar.
- Quando um resultado necessário chegar, auditar e retomar a integração sem reiniciar o trabalho.
- Concurrency deve ser por run_id e cancel-in-progress=false.
- Ao limite da conversa, atualizar registros GitHub e entregar comando de retomada completo.

Esta regra substitui todas as linhas antigas que interpretavam CI ativa como bloqueio global de produção. A cronologia antiga não deve ser apagada.



## Por que uma CI era interpretada como motivo de parada — correção definitiva

A causa era o risco de concurrency antiga (grupo compartilhado por branch + cancel-in-progress=true), que podia cancelar o run anterior quando novo commit era enviado. Havia também o risco de o run antigo validar SHA anterior, sem validar o novo head. Isso não impede trabalho em paralelo. Os workflows atuais foram inspecionados: android-build.yml e android-api36-thermal.yml usam github.run_id no grupo e cancel-in-progress=false. Portanto, novo run não cancela o anterior. O run antigo permanece válido para seu SHA; commits novos são validados por runs próprios. Limite de tokens do chat exige apenas comando de retomada e não cancela CI do GitHub.
