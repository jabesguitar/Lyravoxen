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
