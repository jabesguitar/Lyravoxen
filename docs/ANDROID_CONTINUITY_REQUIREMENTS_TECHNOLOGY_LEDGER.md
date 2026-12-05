# Lyravoxen Android — registro mestre de requisitos, ideias e tecnologias

Última consolidação: 05/12/2026. Este documento preserva requisitos do usuário, decisões, propostas ainda não aprovadas, tecnologias avaliadas e limites de validação. Não substitui os registros cronológicos em `MEMORIA_CONTINUA.md` nem o estado compacto em `RETOMADA_ATUAL.md`.

## 1. Escopo e regras de projeto

- Repositório: `jabesguitar/Lyravoxen`.
- Linha de trabalho Android: `feature/android-foundation`; lotes exploratórios podem usar branches draft isoladas e PRs draft.
- Escopo atual: APK Android. Não alterar a aplicação Windows/Desktop nem `main`; não fazer merge sem autorização explícita.
- Compatibilidade mínima desejada: minSdk 23, aparelhos modestos e modernos, sem exigir root, Shizuku, APIs pagas ou serviços pagos.
- Distribuição: APK leve e compatível com o maior número possível de dispositivos. Builds validados devem registrar tamanho, SHA-256 e ABIs.
- Manter continuidade: consultar os documentos de retomada antes de implementar; preservar todos os comandos, ideias, decisões, resultados e pendências. Não repetir trabalho já validado.
- Sugestões do assistente não são decisões aprovadas até confirmação explícita do usuário.
- Cada conversa tem meta solicitada de pelo menos +5,00 pontos percentuais funcionais reais. Só contabilizar trabalho com peso definido previamente, implementação completa e critérios/testes aprovados. CI verde, documentação, branch, protótipo ou planejamento isoladamente não geram pontos.

## 2. Requisitos funcionais e de experiência apresentados pelo usuário

### Aplicativo e interface
- Aplicativo Android próprio, com identidade premium, moderna, limpa, profissional e fácil de usar.
- Layout Android-first, não uma cópia visual do desktop Windows; tipografia legível, controles adequados ao toque, sem fontes minúsculas ou rolagem desnecessária.
- Temas claro/escuro, navegação clara, botões modernos e estados de atividade visíveis.
- Deve funcionar em aparelhos de entrada e antigos, incluindo exemplos citados: Moto G32, Xiaomi Note 13, Moto G9 Play, Moto G7 Play e Samsung antigo de 2018.
- Perfis automáticos de desempenho LITE/BALANCED/PREMIUM conforme recursos/capacidades, sem degradar a integridade dos recursos essenciais.

### Áudio, músicas e fila
- Preservar um único serviço de áudio local, MediaSession e ExoPlayer/Media3; evitar players concorrentes e duplicação de estado.
- Preservar fila, controles, reprodução local/offline, retomada e comandos de áudio.
- Próxima Música deve permitir preparar, enfileirar, reordenar, remover e carregar músicas; pré-carregar conteúdo sem interromper a música atual.
- Preservar metadados exatamente como o usuário digitou: título, autor, intérprete e URL. Não substituir metadados manuais pelo título do vídeo do YouTube.

### Letras e sincronização
- Campo para link do YouTube, pesquisa interna, histórico e abas quando aplicável.
- Reconhecimento/obtenção de letras e sincronização por versos/blocos; pré-visualização antecipada para acompanhar o cantor.
- Editor manual e automático; estrutura de estrofes/refrão e ajuste de linhas visíveis.
- Fontes e integrações de letras foram discutidas como possibilidades (por exemplo Cifra Club, letra.com e Harpa Cristã); verificar termos/licenças e não presumir APIs gratuitas ou autorização de scraping.
- A direção do usuário é evitar APIs pagas: preferir processamento local e tecnologias livres quando tecnicamente viável. Não declarar reconhecimento automático completo sem validação real.

### Projeção e desktop Android independente
- O modo desktop deve ser uma experiência Android independente, não depender de Windows, Holyrics ou Rollerix para funcionar.
- Exibir interface completa em monitor/TV quando Android e hardware expuserem um display secundário; manter estado coerente com o telefone.
- Compatibilidade desejada com HDMI, VGA, USB-C, Ethernet, teclado e mouse, conforme o adaptador e o modelo do telefone.
- Não inferir vídeo por USB-C: confirmar DP Alt Mode na especificação do modelo/variante e em teste físico.
- Presentation é fallback de compatibilidade; windowing/desktop mode moderno pode ser usado quando o Android/OEM oferecer suporte.
- DisplayLink Presenter é espelhamento e não deve ser anunciado como desktop independente.
- DisplayLink Direct 2.1.0 foi pesquisado como rota potencial sem root/ARM64/USB Host; integração não está autorizada: licença pública conhecida limita uso a configuração/teste e direitos de runtime/redistribuição/custo de produção não foram confirmados por escrito. Não integrar nem distribuir até esclarecer licença.
- MHL/SlimPort/MyDP dependem de hardware; não podem ser inferidos apenas por software.

### Biblioteca offline e Pedidos
- Biblioteca offline deve salvar arquivos locais, suportar MP3/WAV e permitir reprodução sem internet; com internet, usar modo online quando apropriado.
- Expiração configurável discutida: 7, 14 ou 30 dias, com remoção automática depois do prazo.
- Em Pedidos, botão de download offline deve salvar o arquivo na biblioteca, não apenas abrir o link.
- Quando a URL não for áudio direto, avaliar fluxo seguro de importação/seleção de arquivo local; não fingir que qualquer URL é mídia baixável.
- Preservar dados existentes, evitar exclusão de arquivos não gerenciados e validar conteúdo com tamanho/hash quando aplicável.

### Integrações e controles
- Preservar áreas Ao vivo, Letras, Próxima, Bíblia, Ajuda, Pedidos, Biblioteca Offline, controles remotos, ACKs e integração de projeção já existentes.
- A integração com Holyrics pode continuar como compatibilidade específica; o desktop Android independente não pode depender dela.
- Receptor local por navegador de Smart TV/TV Box é alternativa de rede, com chave temporária; explicar limites e evitar exposição desnecessária.
- Requisitos antigos de moderação de pedidos/IP/MAC devem ser tratados como funcionalidades de segurança separadas, nunca exportar esses dados em relatórios de suporte.

## 3. Tecnologias e arquitetura registradas

### Base Android
- Kotlin, Jetpack Compose e Material 3 para interface Android.
- Gradle e GitHub Actions para compilação/testes; JDK 17 no workflow atual.
- minSdk 23 como piso de compatibilidade.
- Android Activity/Presentation e APIs de display para saída externa, com fallback compatível.
- Storage Access Framework (SAF), ActivityResultContracts.CreateDocument e ContentResolver para arquivos escolhidos pelo usuário.
- Coroutines/Dispatchers.IO para consultas e escrita de arquivos sem bloquear UI; CancellationException deve ser propagada.
- WorkManager/rotinas agendadas apenas quando adequadas à expiração/limpeza offline, sem polling contínuo.
- Media3/ExoPlayer + MediaSession e serviço de áudio único.
- SHA-256 e validação de tamanho/bytes para integridade de mídia/backup.
- Nenhuma dependência de root/Shizuku ou serviço/API paga.

### Monitoramento e estabilidade já trabalhados
- DevicePowerPolicy e perfil de desempenho; monitor de bateria/energia.
- ThermalHeadroomPolicy: thresholds OEM com fallback seguro; API35 para thresholds e API36 para listener opcional; listener não pode derrubar o monitor base se OEM não suportar.
- Histerese térmica existente de 30s; evitar polling frequente.
- ProcessExitDiagnostics: ApplicationExitInfo em API30+, limitado, em IO e sem traces/descriptions sensíveis.
- FrameHealthMonitor: capturar dados reais da janela; se monitor não iniciar, relatar unavailable em vez de zeros falsamente apresentados como medição.
- AndroidDisplayDiagnostics: capacidade observada, não promessa de compatibilidade física.
- AndroidSupportDiagnostics: JSON com allow-list de campos técnicos, sem letras, conteúdo de pedidos, PIN, tokens, endereços de rede, URIs/arquivos ou identificadores USB/build.
- AndroidSupportDiagnosticsWriter: escrita UTF-8 por OutputStream em Dispatchers.IO, falhas/cancelamento propagados.
- Testes instrumentados de ContentResolver/MediaStore para escrita e leitura de JSON integral.

## 4. Decisões, propostas e itens não aprovados

- Decisão do usuário: APK Android como escopo atual; não tocar Windows/Desktop; manter minSdk 23 e compatibilidade ampla.
- Decisão do usuário: não remover testes/assertions para fazer CI passar; preservar funções/dados existentes.
- Decisão do usuário: continuar em lotes e registrar cada etapa no GitHub.
- Proposta pendente de autorização: P2-05B, backup ZIP portátil contendo bytes reais de áudio, com peso sugerido +2,50 p.p.; não implementar nem creditar até aprovação explícita.
- P2-11 exportação de diagnóstico seguro: está em PR draft #15, sem peso funcional pré-registrado e sem crédito. Não mesclar sem aprovação.
- PR draft #16 propõe remover padrões IPv6/MAC do texto do relatório; está em validação isolada, sem merge automático.
- DisplayLink Direct 2.1.0: pesquisa técnica, não tecnologia aprovada para produção.
- Reconhecimento de letras por modelos locais/open source: direção desejada; implementação e compatibilidade precisam ser comprovadas.

## 5. Regras de validação e integridade

1. Cada execução de CI valida apenas seu próprio SHA. Nunca atribuir resultado de um commit a outro.
2. Exigir compilação, testes unitários, testes instrumentados, logs/XMLs e APK do mesmo SHA quando workflow o produz.
3. Registrar contagens reais de testes, failures/errors/skips, artefatos, tamanho, SHA-256 e ABIs.
4. CI/emulador não equivale a teste físico de HDMI/USB-C/DisplayLink, nem valida todos os OEMs.
5. Não remover, pular ou enfraquecer assertions para obter sucesso.
6. Preservar metadados e dados do usuário; migrações precisam de compatibilidade e rollback.
7. Não fazer merge ou publicar releases sem autorização explícita.

## 6. Política de execução paralela — ordem permanente do usuário

- A existência de CI, build, branch ou PR em execução NÃO é motivo para parar o trabalho, encerrar a conversa ou aguardar passivamente.
- Preservar integralmente a execução já iniciada. Enquanto ela roda, trabalhar em lote independente em outra branch: auditar código, pesquisar, implementar, escrever testes, preparar documentação e deixar a próxima ação pronta.
- Não cancelar, substituir, apagar ou sobrescrever runs anteriores.
- Workflows Android configurados com concurrency group único por `github.run_id` e `cancel-in-progress: false`; isso evita que novo push cancele um run ativo.
- Se houver dependência técnica real, avançar em componentes independentes e deixar o passo dependente preparado; retomar a integração assim que o resultado necessário estiver disponível.
- Não confundir “não editar a mesma branch por segurança de integração” com “parar o trabalho”: usar branch isolada é a solução para continuar em paralelo.
- Não declarar sucesso antes dos resultados. Não declarar progresso percentual fictício.
- Ao atingir o limite da conversa, registrar estado, progresso, commits, testes, tecnologias, decisões, pendências e comando integral de retomada para o próximo chat.

## 7. Estado validado e em execução — 05/12/2026

- Global registrado: 62,25%; crédito funcional da conversa atual +2,50 p.p.; faltam +2,50 p.p. para o piso solicitado de +5,00 p.p. Não há crédito P2-11/P2-05B nesta métrica.
- P2-11 run #47537861565, SHA `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`: SUCCESS, 194/194 unitários +83/83 instrumentados API35, zero falhas/erros/skips. APK 17.748.435 bytes, SHA-256 `87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6`, ABIs arm64-v8a, armeabi-v7a, x86, x86_64.
- CI #47540358905 falhou por import Compose waitUntil inexistente; correção sem remoção de teste em commit `051aa896bc7acd16f332e073b5c31c4a8507c3fc`.
- PR #15 run #47542067340 está IN_PROGRESS no SHA `051aa896bc7acd16f332e073b5c31c4a8507c3fc`.
- PR #16, branch `draft/android-p2-11-network-identifier-redaction`, commit `57a8c39caaafeb4a959d1f621656a22efbe10eec`, run #47542367475 IN_PROGRESS: redaction IPv6/MAC com teste.
- Feature branch workflow policy commit `fc229d3f9142bc656ce821b221bc4b06bd371bbc`; run Android APK #47541989216 e API36 #47541989252 IN_PROGRESS.
- HEAD documental feature branch ao último checkpoint: `762e225374c1af6253fdad5bcaa1eb110c241b98`.



## Atualização de estado validado e fila paralela — 05/12/2026

P2-11 PR #15 / run #47542067340 passou 195/195 unitários +84/84 instrumentados API35; UI clipboard seguro 1/1 e SAF MediaStore/ContentResolver real. APK 17.748.432 bytes, SHA-256 `932702c189b5c310f6f7c15a060249b43433d310299953d7bd2e9ad3381d6e23`, quatro ABIs. P2-11 continua sem peso/crédito.

Workflow no-cancel passou em #47541989216 (269/269, APK SHA `f50759d01c94f52a98e0b8de0da76ed794f3f3e6115b5a71edd0ac1221ed90c1`) e API36 #47541989252 (4/4). PR #16 testa redaction IPv6/MAC (run #47542367475).

P0-03A PR draft #17 adiciona LyravoxenApplication e LyravoxenAppGraph process-scoped; move stores, vaults, repositories, readiness/consumer wrapper e RemoteControlCommandExecutor para o grafo. Testes instrumentados verificam identidade estável e recriação de MainActivity. O loop de consumo/handlers ainda está na Activity; P0-03 não concluído. Runs #47542965994, #47543117160 e #47543145556 são execuções distintas no mesmo branch, não cancelar nenhuma; cada SHA precisa de auditoria individual.



## P0-03 — atualização de continuidade (05/12/2026)

P0-03A: PR #17, SHA `4b4e8c041326c460db2ba7cc69d791e96488e91e`, CI #47543145556 SUCCESS, 188 unitários +83 instrumentados API35 =271/271; AppGraph instrumentation 2/2 inclui ActivityScenario.recreate e identidade estável do grafo/stores. APK 17.748.453 bytes, SHA-256 `8bf60c39c19d03b0c9884ea669a46b2bc425f1ee9039c78df1a16b15d3551ce8`, quatro ABIs.

P0-03B: PR #18, branch `draft/android-p0-03-command-coordinator`, head `3f31d5e3c1d68b59fbedb906bb0eb69b44c11ef4`, run #47544149826 IN_PROGRESS. Consumidor do bus foi movido para coordinator de processo; Activity recebe pending command e responde com Job; readiness é renovada por sessão e impede handler com snapshots Compose vazios após Activity recreation. Ainda não moveu operações de domínio para fora da Activity; não declarar P0-03 completo. P0-03A/B sem peso/crédito funcional pré-registrado.



## 8. Regra permanente reforçada pelo usuário — continuidade sem bloqueio (05/12/2026)

O usuário corrigiu explicitamente qualquer interpretação anterior de “não enviar código enquanto qualquer CI Android estiver ativa”. Essa regra ampla está REVOGADA por ser excessivamente bloqueadora. A instrução correta é:

1. CI, build, PR ou branch ativa nunca é motivo para parar a conversa ou o trabalho.
2. Preservar integralmente cada execução e SHA. Não cancelar, sobrescrever, fechar, substituir ou invalidar runs anteriores.
3. Enquanto um run trabalha na branch A, continuar imediatamente em branch B independente: revisar outras features, implementar outro lote, adicionar testes, documentar decisões, preparar commits e deixar o próximo PR pronto.
4. Se a próxima tarefa depender do resultado de A, preparar antecipadamente tudo que não depende dela e deixar apenas a etapa dependente em fila; quando A terminar, retomar sem reiniciar.
5. Evitar apenas push concorrente na mesma branch/PR que altere o SHA em teste. Isso não impede trabalho em branches diferentes.
6. Workflows Android devem usar concurrency isolada por run (preferencialmente github.run_id) e cancel-in-progress=false; não usar grupo compartilhado por branch que cancele execução anterior.
7. Manter fila explícita com ordem, dependências, branch, PR, SHA, run(s), status, próximos passos e critérios de aceitação.
8. No fim do limite de cada conversa, atualizar a memória GitHub e emitir comando de retomada completo; nunca terminar apenas dizendo “aguarde a CI”.

### Formulação operacional compacta para todo novo chat

“Não pare o projeto por causa de CI/branch ativa. Preserve runs existentes sem cancelá-las ou alterá-las. Continue em paralelo em outra branch independente, prepare código, testes, documentação e próximos lotes. Não faça push concorrente no mesmo head em validação. Use fila de execução com dependências e retome a etapa bloqueada assim que o resultado chegar. Ao final, registre tudo no GitHub e deixe comando para o próximo chat.”

## 9. Estado adicional auditado nesta conversa — 05/12/2026

- PR #15 P2-11 primeira execução #47537861565 SUCCESS no SHA 678d19c24d5fc116b0c1b2ca83243f0ee9f902267: XMLs conferidos, 194 unitários +83 instrumentados API35 =277/277, zero failures/errors/skipped. APK artifact #15939549853: 17.748.435 bytes, SHA-256 87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6, ABIs arm64-v8a, armeabi-v7a, x86, x86_64.
- PR #15 novo head d62d073256e0274107034c2f6fc8b2211da9ae19 falhou na run #47544668982 apenas em AndroidSupportDiagnosticsUiInstrumentedTest: tag workspace-help estava apenas no NavigationDrawer (layout largo), mas em celular a navegação é FilterChip. 83/84 instrumentados concluíram; 1 falha. Correção aplicada sem remover assertions: tag também nos FilterChips compactos, commit aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac. PR #15 head atualizado para esse SHA; run #47546190506 IN_PROGRESS na última consulta.
- PR #18 P0-03B: run #47544997754 SUCCESS no SHA 02489f7cb6ba559b35f866a046a212eb1b2e743d. XMLs: 190 unitários +83 instrumentados =273/273, zero failures/errors/skipped. APK artifact #15943417194: 17.748.448 bytes, SHA-256 eaf5d3949f0a5c7c1b268b69ff1e1ce4836c39864d51204896378e60dc187d90; quatro ABIs.
- PR #19 P0-03C, branch draft/android-p0-03-command-error-boundary, SHA c4974a4aec33a500d31960efc03a06f0d895bdab, run #47546388367 IN_PROGRESS na última consulta. O lote limita recuperação a Exception (não captura Error fatal) e adiciona teste de reentrega após falha da operação de UI.
- Feature branch HEAD observado: 7ff45bd97921d3e71c4f49a72cb7f6d3ac795c6f. Métrica global não foi alterada nesta atualização; P2-11/P0-03C sem peso funcional pré-registrado não geram crédito.



## Estado mais recente conferido — filas paralelas e plano P0-03D (05/12/2026)

- Feature HEAD após atualizações de memória e plano: c9f3f7e0c57f49b263a0a839fe8d9f29035ec4a4.
- PR #15 P2-11 head aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac; run #47546190506 IN_PROGRESS no job de instrumentação API35 na última consulta.
- PR #19 P0-03C head c4974a4aec33a500d31960efc03a06f0d895bdab; run #47546388367 IN_PROGRESS no job de instrumentação API35 na última consulta.
- PR #18 P0-03B run #47544997754 SUCCESS: XMLs 190 unitários +83 instrumentados=273/273; APK 17.748.448 bytes SHA-256 eaf5d3949f0a5c7c1b268b69ff1e1ce4836c39864d51204896378e60dc187d90; quatro ABIs.
- PR #15 run #47537861565 SUCCESS: 194+83=277/277; APK 17.748.435 bytes SHA-256 87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6; quatro ABIs.
- PR #15 run #47544668982 falhou 1/84 instrumentados por tag ausente no FilterChip compacto; correção aff57d3 foi enviada e está em validação.
- Plano P0-03D criado em docs/ANDROID_P0_03D_PROCESS_COMMAND_HANDLER_PLAN.md. É proposta não aprovada, para extração gradual de handlers process-scoped e separação entre comandos de domínio e eventos de UI. Não implementar até confirmação do usuário.
- Regra operacional vigente: nunca parar por CI/branch ativa; preservar runs e trabalhar em branches independentes; evitar apenas push concorrente no mesmo head em validação.



## Diagnóstico da causa da paralisação percebida — como CI realmente é interrompida

A pausa anterior vinha de uma regra operacional excessivamente conservadora, não de uma incapacidade técnica de continuar trabalhando. Havia dois riscos diferentes que foram confundidos:

1. **Cancelamento automático do GitHub Actions:** workflows antigos usavam concurrency group compartilhado por branch/ref com cancel-in-progress=true. Um novo push/execução no mesmo grupo podia cancelar a execução anterior. Por isso se criou a regra antiga de não enviar código enquanto CI estivesse ativa.
2. **Resultado associado ao SHA antigo:** mesmo quando não há cancelamento, se o head da branch/PR muda, o run que já está rodando continua testando o SHA que fez checkout. O resultado continua válido para aquele SHA, mas não certifica o commit mais novo. Isso exige mapear run → SHA, não parar todo o projeto.
3. **Limitação de contexto da conversa:** o limite de contexto/tokens pode exigir encerrar uma conversa e abrir outra com comando de retomada. Isso não cancela CI no GitHub; a execução continua no servidor e pode ser consultada na próxima conversa.
4. **Ação manual ou falha externa:** um run só é interrompido por cancelamento manual, cancelamento automático de concurrency, timeout/limite do workflow, falha do runner ou configuração do repositório. Encerrar uma resposta do ChatGPT não é, por si só, uma ação de cancelamento no GitHub.

### Proteção atualmente verificada no repositório

Os workflows .github/workflows/android-build.yml e android-api36-thermal.yml foram consultados na branch feature/android-foundation. Ambos usam grupo com github.run_id e cancel-in-progress=false. Isso isola execuções e preserva runs anteriores. A partir desta configuração, não há razão para suspender trabalho em branches independentes.

### Regra prática definitiva

- Não parar: continuar em branch independente enquanto qualquer CI está ativa.
- Não cancelar: nunca usar ação de cancelamento sobre run existente.
- Não invalidar: não sobrescrever o SHA que está sendo testado; se precisar mudar a mesma linha de trabalho, criar commit/branch seguinte e manter o run antigo associado ao SHA original.
- Não confundir: CI ativa não é bloqueio global. No máximo, existe dependência de resultado para uma integração específica.
- Ao concluir cada conversa, deixar IDs de runs e SHAs para retomada; o GitHub mantém as execuções independentemente do chat.



## P2-11 reteste final do layout compacto — SUCCESS (05/12/2026)

PR #15 run #47546190506 SUCCESS no SHA aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac. XMLs auditados: 196/196 unitários +84/84 instrumentados API35 =280/280, zero failures/errors/skipped. A correção da tag workspace-help no FilterChip compacto validou o teste UI sem remover assertions. SAF ContentResolver/MediaStore test também está incluído no conjunto instrumentado.

APK artifact #15944650047: ZIP 17.049.689 bytes, APK interno 17.748.429 bytes, SHA-256 2b824c39e70f4aa70ea9c908a64fa6443cdedfa6405a3b511f43dd0b827026d0. ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Reports artifact #15944026247. PR #15 continua draft e não deve ser mesclado sem aprovação explícita do escopo. P2-11 não tem peso funcional pré-registrado; crédito continua zero.



## P0-03C — falha identificada, teste atualizado para coordinator process-scoped (05/12/2026)

- PR #19 run #47546388367 falhou somente na instrumentação: 191/191 unitários passaram; 82/83 instrumentados passaram; 1 falhou em DesktopWorkspaceInteractionInstrumentedTest.offlineSaveCommandSurvivesUntilTheProcessConsumerStarts.
- Causa: teste legado chamava ExternalDesktopActionBus.receive() diretamente, mas P0-03B já atribuiu o consumo ao DesktopCommandCoordinator process-scoped. Além disso, o teste usava runTest/timeout virtual, enquanto o coordinator usa Dispatchers.Default real.
- Correção em SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f: teste observa pendingCommands do coordinator real, marca requests readiness, usa timeout real, valida comando e responde para ACK. Não removeu assertions nem cobertura.
- PR #19 atualizado para SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f; nova CI #47547228903 QUEUED na última consulta.
- O código catch Throwable -> Exception permanece; CancellationException propaga e Error fatal não é absorvido.
- PR #19 continua draft. Nenhum crédito funcional atribuído.



## Fila atualizada após correção do P0-03C — 05/12/2026

- PR #15 P2-11 concluído tecnicamente no SHA aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac; run #47546190506 SUCCESS, 196 unit +84 instrumentados=280/280, APK 17.748.429 bytes, SHA 2b824c39e70f4aa70ea9c908a64fa6443cdedfa6405a3b511f43dd0b827026d0, quatro ABIs. PR permanece draft aguardando aprovação do escopo; sem peso/crédito.
- PR #19 P0-03C run anterior #47546388367 falhou em 1 instrumentado (191 unit +82/83 instrumentados). Falha e causa estão registradas; fix no SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f.
- Nova CI PR #19 #47547228903 agora IN_PROGRESS, inicialmente na compilação Kotlin/Compose/unitários; aguardar resultado sem parar as outras frentes.
- O teste atualizado agora observa o DesktopCommandCoordinator process-scoped, em vez de competir diretamente pelo ExternalDesktopActionBus; timeout é real e o ACK continua explicitamente verificado.
- PR #19 segue draft; não mesclar sem CI integral verde, auditoria de XMLs/APK e revisão do escopo.


## Fila central de execução
Antes de escolher o próximo lote, consultar docs/ANDROID_EXECUTION_QUEUE.md. Esse arquivo é a visão compacta de PRs, branches, SHAs, runs, status, dependências, aprovações pendentes e próxima ação. A fila nunca significa aguardar passivamente: preservar runs e avançar em branches independentes.


## Fechamento P0-03C e inventário P0-03D — 05/12/2026

PR #19 SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f, run #47547228903 SUCCESS: 191 unit +83 instrumentados API35=274/274; zero failures/errors/skips. APK 17.748.451 bytes, SHA-256 adce3873e46cff5de3a488c36e3dd92b79c88d72e8254270bc44b4445e859bfb; quatro ABIs. Coordinator process-scoped está validado; MainActivity ainda contém handlers de Requests/Offline/Bíblia/Remote Control. Inventário com dependências/risco de ACK/idempotência em docs/ANDROID_P0_03D_HANDLER_INVENTORY_AUDIT.md. P0-03D continua proposta não aprovada; P2-05B aguarda autorização. Tecnologias preservadas: Kotlin, Compose/Material3, JDK17, minSdk23, Application + grafo manual, SupervisorJob/Dispatchers.Default, StateFlow/SharedFlow, Media3/MediaSession única, APIs públicas/gratuitas, sem root/Shizuku/DI novo.

## Próximo lote preparado — P0-03D Lote A (sem implementação) — 05/12/2026

Fonte auditada: MainActivity do PR #19 SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f e OfflineRequestStore na branch feature/android-foundation. RefreshOfflineLibrary hoje executa purgeExpired + allStrict em Dispatchers.IO e atualiza Compose state; bootstrap também faz purge + allStrict antes de marcar offline-ready. O primeiro serviço process-scoped candidato deve usar Application graph manual, CoroutineScope process-scoped, StateFlow de snapshot imutável, Mutex para serializar bootstrap/refresh, único OfflineRequestStore e ACK após conclusão. purgeExpired grava e relê catálogo antes de apagar bytes; preservar esta garantia. Desenho completo de testes em docs/ANDROID_P0_03D_LOT_A_OFFLINE_REFRESH_TEST_DESIGN.md. P0-03D não aprovado: não criar código até autorização.


## Implementação em andamento — P0-03D Lote A — 05/12/2026

Nova classe `OfflineLibraryRefreshService`: processScope do Application graph, Mutex, StateFlow imutável e Dispatchers.IO. O refresh executa `OfflineRequestStore.refreshStrict()`, que mantém purgeExpired + allStrict sob o lock existente. A Activity aguarda o snapshot e aplica-o antes de markOfflineReady; handler de RefreshOfflineLibrary propaga falha para o coordinator não ACKar falsamente. O waiter da Activity pode ser cancelado sem cancelar a operação filha do processScope. Testes instrumentados de cancelamento do waiter, catálogo corrompido, concorrência, snapshot e Activity recreation. PR #20 head `ee9c0136351a5e1313af8019d528c2bbef1c4ba2`, CI #47549603262 em andamento. Próximo plano Lote B: Save/Import Offline process-scoped, documento de testes publicado; ainda sem código.



## Lote A P0-03D validado — 05/12/2026

Tecnologias e decisões validadas: Kotlin, CoroutineScope/SupervisorJob process-scoped, Mutex, StateFlow, Dispatchers.IO, WorkManager, Application Graph manual, Media3 existente preservado sem novo Player/MediaSession. Worker compartilha OfflineLibraryRefreshService; refreshResult fornece contagem de expirados e snapshot. Readiness e ACK protegidos; falha não confirma sucesso; waiter cancelado não cancela operação de processo. Testes API35 88 instrumentados +191 unitários, 279/279. APK SHA-256 dc8c5c7af2d38da15bf9868147b78acff6a4b832135b65bebf7e3e671caa8770. Próxima tecnologia a avaliar no Lote B: SAF OpenDocument + grant persistível, ContentResolver streaming, persistência e recuperação. Não usar API paga/root/Shizuku.



## Checkpoint de continuidade — 2026-12-05

### Registro — P0-03D A validado, B/C/D e prévia DeX

**Confirmado no GitHub:** PR #20 draft, head c4896501dc31ddde515871a852c3291b59e9a819, CI #47551640067 SUCCESS 279/279, APK 17.748.456 bytes, SHA-256 dc8c5c7af2d38da15bf9868147b78acff6a4b832135b65bebf7e3e671caa8770, ABIs arm64-v8a/armeabi-v7a/x86/x86_64. Lote A validado tecnicamente sem merge.

**Próximo B (plano, não implementação aprovada):** SaveRequestOffline/ImportRequestOffline process-scoped, streaming HTTPS limitado, redirects seguros, MIME sniff, SHA-256, TTL 7/14/30, persistência atômica, recuperação, idempotência, preservação de metadados/pedido original, SAF grant persistível com falha explícita, StateFlow snapshot, único OfflineRequestStore. Usuário ainda precisa autorizar início do código, conforme gate no desenho.

**C/D (propostas já documentadas):** C RemoveOfflineCopy; D PlayOfflineCopy. Não criar ExoPlayer/MediaSession adicionais; gateway deve controlar a única LocalAudioService/MediaSession existente. Não converter streams do YouTube em downloads offline.

**Prévia de desktop DeX:** mockup com ondas suavizadas azul-claro/verde-água, dock, navegação de funções e área de projeção. Direção de design pendente de aprovação do usuário. Não representa funcionalidade implementada. Preservar limites: API26+ Activity em display secundário elegível; API23–25 Presentation ligada ao host; suporte de saída vídeo depende do hardware e do adaptador.


## DeX visual direction e auditoria read-only do Lote B — 05/12/2026

- Documento criado: `docs/ANDROID_DEX_WORKSPACE_VISUAL_DIRECTION_2026-12-05.md` (commit d4b6d283abad52a36189fc3d248b4b48151b5738). A primeira prévia azul-claro/verde-água foi aprovada pelo usuário como referência-base; não descartar. Três alternativas apresentadas: Azul profundo/Titanium, Cristal/Aqua e Aurora/Rose. Escolha final pendente.
- As imagens PNG geradas nesta conversa permanecem no histórico, mas não foram commitadas como binários no Git. Não declarar que os PNGs já estão em docs/assets. O documento acima preserva as decisões e as paletas.
- Auditoria read-only do Lote B: `LyravoxenAppGraph` possui uma única propriedade lazy `offlineRequestStore` e `offlineLibraryRefreshService` que reutiliza o store e `processScope`. O service do Lote A já tem Mutex, StateFlow e IO dispatcher.
- `MainActivity.saveRequestOffline` e `importRequestOffline` ainda chamam o store diretamente em `Dispatchers.IO` e publicam listas locais; precisam migrar para mutações do serviço process-scoped no Lote B.
- SAF: `OpenDocument()` chama `takePersistableUriPermission` dentro de `runCatching` e ignora a falha, tanto no picker de pedido quanto no picker de áudio. O plano B já identifica isso. Tratar explicitamente o grant ou copiar imediatamente enquanto a permissão temporária ainda estiver válida; não deixar operação process-scoped depender de URI sem grant.
- `saveDirectAudio`/ `importAudio` já implementam streaming limitado, SHA-256, fsync, sniff de conteúdo, rename, readback do catálogo e preservação de cópia anterior em falha. `openConnection` limita redirects e revalida HTTPS a cada salto. Preservar esses contratos e expandir testes; não reescrever o store desnecessariamente.
- Nenhum código do Lote B foi alterado nesta etapa; gate de autorização explícita permanece conforme o plano. Não declarar teste novo nem avanço de CI.


### Auditoria de implementação do Lote B — 05/12/2026

- Plano B aprofundado em `docs/ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md` (commit `89b330b1543c09920e054c4b791e59a20252bd17`). Nenhum código B foi alterado.
- Confirmado no SHA verde c489650: AppGraph possui exatamente um OfflineRequestStore e serviço A que reutiliza esse store/processScope; serviço tem Mutex + StateFlow + IO, mas atualmente só expõe refresh. MainActivity ainda executa Save/Import no scope da Activity e atualiza listas locais. B deve migrar ambas para o serviço existente.
- Risco SAF source-backed: picker OpenDocument ignora falha de takePersistableUriPermission via runCatching antes de entregar URI. B deve exigir grant persistível confirmado ou capturar InputStream imediatamente, sem reter Activity.
- Novos cenários a acrescentar: .part órfão após process death; MIME audio/* com payload inválido/extensão desconhecida; Save/Import cancelados pelo waiter UI mas concluídos no processo; corridas por requestId; pós-commit/readback falho; redirects maliciosos e streams truncados/sem Content-Length.
- Cobertura já existente foi inventariada: integridade SHA/tamanho, backup/catálogo corrompido, falhas de commit mantendo áudio, purge/remove idempotentes, path externo e ContentResolver test provider. Preservar todas as assertions.
- Próxima etapa permanece aguardando autorização explícita para código B. DeX: documento visual `docs/ANDROID_DEX_WORKSPACE_VISUAL_DIRECTION_2026-12-05.md`; três alternativas e primeira direção aprovada como referência-base, seleção final pendente. PNGs não foram commitados; não afirmar que assets binários estão no repositório.
