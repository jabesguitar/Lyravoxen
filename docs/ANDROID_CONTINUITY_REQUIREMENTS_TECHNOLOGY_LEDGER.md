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
