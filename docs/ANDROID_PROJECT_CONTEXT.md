# ATUALIZAÇÃO DE STATUS — 04/12/2026

Este bloco é a fonte atual para corrigir estados antigos registrados mais abaixo. O restante do documento preserva a auditoria histórica e os requisitos originais; quando houver contradição de status, prevalecem os commits/CI mais recentes e este resumo.

## Evidência mais recente
- Build #280 / run 47246454914 / SHA 80b282c: SUCCESS.
- 59 testes unitários + 24 instrumentados = 83/83, zero falhas, erros ou ignorados.
- APK artifact 15793573924; reports artifact 15794737890; SHA-256 APK f05a0633b20c4753e0a3e92626037d53e05e696f35ae18f3f0652993c069f658.
- DataStore 1.2.1 e migração das sete preferências simples na MainActivity foram validados no #280. PIN/token permanecem nos cofres Android Keystore; minSdk23.
- Pedidos/offline já avançaram além dos estados antigos: existe OfflineRequestStore com download direto de áudio permitido, importação MP3/WAV pela SAF, TTL 7/14/30, limpeza automática e preservação da inbox em falhas. Ainda requer validação de jornadas reais e integração/associação com fila Media3.
- RemoteControlPinVault e RequestTokenVault foram implementados para proteção local por Keystore; não confundir proteção em repouso com transporte seguro. O cliente remoto ainda usa o contrato do servidor Windows e há pendência de HTTP/GET com PIN, que não será corrigida alterando Windows nesta branch.
- Presentation interativa com o MainPanel compartilhado existe e tem testes instrumentados em display overlay. Ainda fecha em Activity.ON_STOP; não é desktop independente do lifecycle do telefone.
- JankStats monitora janela do telefone; monitor específico da Presentation foi adicionado nos commits 7fa4354/89e920f/a309404. Runs #281/#282/#283 estavam em andamento na última consulta.
- Nenhum aparelho/cabo/dock/monitor foi homologado fisicamente.

## Classificação atual de paridade
- Implementado no código e validado em CI: várias partes de player/MediaSession, armazenamento offline, Pedidos, cofres Keystore, Presentation/lifecycle, DataStore, policies de layout/teclado e Guardian parcial. A validação vale apenas para os SHAs/runs respectivos.
- Parcial: letras/sincronização temporal, fila nativa, Bíblia offline completa, Pedidos/ACKs/Worker e servidor LAN, integração Holyrics direta, diagnóstico/logs.
- Pendente de portabilidade: importação WhatsApp, formulário HTML offline/QR, backup/restore, pastas/cues/timeline avançada, voz e reconhecimento local de música/letras.
- Pendente de homologação: DP Alt Mode/HDMI/DP/VGA, teclado/mouse físico, áudio longo, PD, hot-plug, sleep/wake, temperatura e desempenho em aparelhos de entrada.

Roteiro de conclusão com critérios P0–P3: [docs/ANDROID_COMPLETION_ROADMAP.md](ANDROID_COMPLETION_ROADMAP.md).

---

# Lyravoxen Android — contexto integral e plano de continuidade

Atualizado em: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva Android: `feature/android-foundation`
Último HEAD documental conhecido: `6615251d92ee695a6115a40ddbbda8345daf0b2c`
Último código Android validado: `8f1310485ab1fad5eb71ab1a0c067d6244daed33` (build #138).

## 1. Objetivo e regras inegociáveis

O objetivo é um **desktop físico próprio do Lyravoxen Android**, com experiência comparável à ideia do Samsung DeX, mas sem depender de DeX, Smart Connect ou desktop proprietário do fabricante. Prioridade: monitor físico via HDMI/DisplayPort/VGA através de cabo, dock ou adaptador, com teclado, mouse, energia e rede quando o hardware permitir. Receptor LAN/TV Box é contingência, não substituto do desktop físico.

Regras permanentes:
1. Trabalhar somente em `feature/android-foundation`.
2. **Não alterar a versão Windows/PC que está funcionando**: não tocar em projetos, arquivos, lógica, integrações ou workflows Windows.
3. Não alterar `main`, não fazer merge e não publicar release sem autorização explícita.
4. Alterações futuras devem ser Android-only. Se houver código compartilhado, isolar ou parar para autorização; não mudar comportamento do PC.
5. Não refatorar/remover funções existentes sem necessidade comprovada.
6. Não declarar vídeo por USB-C/USB Host/USB 3.x ou por marca. A evidência é por modelo/variante/firmware.
7. Diferenciar: implementado no código, CI aprovado, documentado pelo fabricante, detectado no aparelho e testado fisicamente.
8. Registrar toda alteração, pesquisa, teste, falha, correção, decisão, build, artefato e próxima ação em Markdown no GitHub.
9. A cada etapa/build atualizar `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/ANDROID_IMPLEMENTATION_LOG.md`, `docs/ANDROID_BUILD_INDEX.md` e criar registro `docs/ANDROID_CONTINUITY_YYYY-MM-DD_BUILD-N.md`.
10. Prosseguir autonomamente até bloqueio real/decisão do usuário; não parar para atualizações triviais.

## 2. Estado executivo confirmado

**Build #138 aprovada.**
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47030423301
- Run ID: `47030423301`; commit de código: `8f1310485ab1fad5eb71ab1a0c067d6244daed33`.
- Compilação recursos/Kotlin, JUnit, APK debug, upload APK e upload de relatórios: sucesso.
- APK artifact `15681959569`, 12.816.770 bytes.
- SHA-256: `e5d3205bfac2069b57a7aea8f95ec98df66e28c14c039bd95c7a7a71b1438cc5`.
- APK: https://github.com/jabesguitar/Lyravoxen/actions/runs/47030423301/artifacts/15681959569
- Relatórios JUnit artifact `15682448798`, SHA-256 `abbc251d2f19251ad46bb22488cc9b0ca68716281c351fc1838a99624df67f84`.
- Relatórios: https://github.com/jabesguitar/Lyravoxen/actions/runs/47030423301/artifacts/15682448798
- Resultado inspecionado dos XML: **25 testes, 0 falhas, 0 erros, 0 ignorados**, seis classes. Artefatos expiram em 17/12/2026.
- Commits posteriores são documentais; código Android permanece o mesmo do #138. HEAD documental conhecido: `e324c0fd2324ca7de135b3877b4a32c02d7ce36a`.

## 3. Implementado no Android

### Interface e desktop
- Kotlin, Jetpack Compose e Material 3.
- Áreas Ao vivo, Letras, Próxima, Bíblia e Ajuda; temas claro/escuro.
- Interface adaptativa telefone/monitor.
- Workspace externo completo e interativo, não apenas dashboard: navegação, letras, Próxima, Bíblia, Ajuda, biblioteca, áudio e controle remoto.
- Estado Compose compartilhado entre telefone e monitor.
- Em tela larga: navegação lateral; em compacta: abas superiores; largura máxima da área principal em ultrawide.
- Breakpoint considera largura e altura lógicas em dp, densidade e área disponível.

### Presentation e lifecycle
Arquivos: `ExternalDesktopController.kt`, `ExternalDisplayPolicies.kt`, `DesktopLayoutProfile.kt`, `DesktopKeyPolicy.kt`.
- DisplayManager identifica displays Presentation.
- Escolhe primeiro display válido/ligado na ordem de preferência Android e evita o display que hospeda a Activity.
- Presentation usa ComposeView com contexto/configuração do monitor.
- LifecycleOwner e SavedStateRegistryOwner próprios, LifecycleRegistry e SavedStateRegistryController.
- Controller observa lifecycle da Activity; não reabre quando host está parado.
- Recuperação de parada inesperada/remoção/reconexão e respeito a fechamento manual.
- Guardas para não duplicar ON_STOP/ON_DESTROY nem salvar depois de DESTROYED.

### Teclado e mídia
- F1 Ao vivo; F2 Letras; F3 Próxima; F4 Bíblia; F5 Ajuda.
- Page Up/Down: bloco anterior/próximo.
- Ctrl + setas esquerda/direita: navegação entre blocos.
- Play/Pause, Anterior, Próxima: controles de áudio.
- Política de atalhos tem JUnit; hardware físico ainda precisa validar foco, Tab/Enter, clique direito, trackpad e teclas reais.

### Áudio e biblioteca
Arquivos: `LocalAudioService.kt`, `AudioQueueStore.kt`, `AndroidLibraryStore.kt`.
- Media3/ExoPlayer e MediaSession para áudio local/background.
- Importação via Storage Access Framework e persistência de permissões URI.
- Fila persistida, normalizada, deduplicada e mantendo ordem.
- Associação de URIs de áudio a músicas salvas.
- Biblioteca local de títulos, intérpretes, links, letras e URIs.
- Pendências: permissões URI em aparelhos reais, reinicialização, foco/interrupções, Bluetooth/HDMI e reprodução offline prolongada.

### Bíblia
Arquivo: `BibleRepository.kt`.
- Consulta de livros/capítulos, cache local de capítulos consultados, interface de leitura.
- Primeira consulta pode exigir internet dependendo da fonte.
- Confirmar licença/direitos antes de empacotar traduções.

### Rede e controle
Arquivos: `RemoteControlClient.kt`, `WebDesktopReceiver.kt`, `ExternalProjectionController.kt`.
- Cliente remoto Android comunica com serviço Windows existente na rede local; essas ações dependem do PC/servidor.
- Receptor Web LAN permite abrir apresentação em navegador de Smart TV/TV Box.
- Rede é fallback; não cria HDMI nem substitui desktop físico.

### Diagnóstico e compatibilidade
Arquivos: `AndroidDisplayDiagnostics.kt`, `UsbDisplayAdapterClassifier.kt`, `DisplayCompatibilityClaims.kt`.
- JSON copiável: fabricante/modelo/Android/SDK, USB Host/dispositivos USB, displays/estado/resolução/densidade/refresh/rotação.
- Classificador VID/nome é indício, não prova driver/vídeo.
- USB Host não é evidência de DP Alt Mode.
- Manifest marca USB Host como opcional para não impedir instalação em aparelhos que usam DP Alt Mode nativo.

## 4. Tecnologias de saída pesquisadas

1. **USB-C DP Alt Mode — caminho principal.** Cabo/dock HDMI/DP compatível, Presentation quando Android expõe display. Modelo exato precisa suportar DP Alt Mode.
2. **Android 16 QPR3 connected display — complemento.** Sessão desktop do sistema em aparelhos/versões/OEM compatíveis; não universal.
3. **DisplayLink Presenter — espelhamento.** Adaptador genuíno + USB Host/OTG + app/driver; não é desktop independente.
4. **DisplayLink Direct 2.1.0 — maior potencial para aparelhos sem DP.** Documentação descreve Android sem root, ARM64, API base 21+, libusb >=1.0.27, UsbManager/JNI e envio direto de buffers. Exige renderer/framebuffer Lyravoxen e integração própria de entrada mouse/teclado/cursor. Core proprietário/fechado; licença pública limita uso a configuração/teste e deixa ambíguos runtime/redistribuição em APK público e custos. Diagnóstico marca `production_rights_unconfirmed`. **Não integrar binários até confirmação escrita da Synaptics.**
5. **MHL/SlimPort/MyDP:** apenas em modelos legados com suporte expresso.
6. **Miracast/rede/TV Box:** contingência.

Detalhes e fontes: `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md` e `docs/DISPLAYLINK_DIRECT_LICENSE_REVIEW.md`.

## 5. Compatibilidade por modelo

Ver `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`. Pesquisa contém:
- Samsung DeX cabeado e exclusões específicas.
- Motorola Smart Connect Wired Display separado de wireless/Miracast.
- Xiaomi 15 com vídeo cabeado documentado; vários Xiaomi/Redmi/POCO consultados sem DP Alt Mode.
- Pixel 8 e posteriores com saída cabeada documentada, sem garantia de desktop multiwindow.
Documentação do fabricante não equivale a teste físico do Lyravoxen.

## 6. CI e testes

Workflow `.github/workflows/android-build.yml`:
- Gradle sem paralelismo e no máximo dois workers após HTTP 429 no Maven Central.
- Etapas: recursos/Kotlin/JUnit, assembleDebug, upload APK e upload separado de relatórios JUnit.
- Artefatos retidos por 14 dias; APK debug não é release assinada.

Build #138:
- APK artifact `15681959569`, 12.816.770 bytes, SHA-256 `e5d3205bfac2069b57a7aea8f95ec98df66e28c14c039bd95c7a7a71b1438cc5`.
- Test reports artifact `15682448798`.
- 25/25 testes passaram:
| Classe | Testes | Cobertura |
|---|---:|---|
| AudioQueueStoreTest | 5 | normalização, ordem, matching, deduplicação, vazios |
| DesktopKeyPolicyTest | 3 | F1–F5, media keys, PageUp/Down, Ctrl+setas |
| DesktopLayoutProfileTest | 4 | 4:3/16:9, dp compacto, breakpoint, ultrawide |
| DisplayCompatibilityClaimsTest | 4 | evidência DP/USB Host/DisplayLink/legado |
| ExternalDisplayPolicyTest | 6 | seleção, exclusão host, recovery, lifecycle, fechamento manual |
| UsbDisplayAdapterClassifierTest | 3 | identificação indicativa e falsos positivos |

Histórico recente:
- #121–#128: falhas de integração AndroidX/lifecycle/escopo Compose, corrigidas posteriormente.
- #129: HTTP 429 Maven Central (infraestrutura, sem erro Kotlin confirmado).
- #130–#138: todas concluídas com sucesso.
- #132 limitou workers; #133 atualizou Ajuda; #134 unificou breakpoints; #135 protegeu transições lifecycle; #136 USB Host opcional; #137 esclareceu licença Direct; #138 publicou relatórios JUnit.
Índice: `docs/ANDROID_BUILD_INDEX.md`.

## 7. Pendências e próximas etapas

### Desktop robusto
- Testes instrumentados Android de lifecycle, hot-plug, múltiplos displays, display removido, sleep/wake, rotação e troca de resolução.
- Foco Compose, teclado, mouse, clique direito, scroll, drag, trackpad e cursor.
- Diagnóstico de display sem categoria Presentation; seletor de monitor se necessário.
- Garantir ausência de janela fantasma/reabertura em loop/perda de estado.

### Transporte físico
- Homologar DP Alt Mode em aparelhos por SKU/firmware.
- Testar docks HDMI/DP/VGA, USB-A, PD e periféricos.
- 720p/1080p, 4:3, 16:9, ultrawide, densidade e refresh.
- Presenter como espelhamento.
- Direct SDK somente com autorização escrita.

### Integração funcional
- Auditar cada módulo no monitor e diferenciar operação local Android de operação que depende do PC.
- Sincronização de letras e atualização ao vivo na Presentation.
- Áudio/foco/MediaSession/interrupções/HDMI/Bluetooth/fila/URIs.
- Bíblia, cache, conteúdo e licenças.
- Pesquisa/navegação Próxima e comportamento offline.
- Testar biblioteca e permissões persistentes.

### Desempenho/distribuição
- CPU, RAM, bateria, temperatura e latência em aparelhos modestos.
- Instalação, ícone, atualização, orientação, acessibilidade e densidades.
- Release assinada somente após aprovação da estratégia de assinatura/chave.

Plano físico: `docs/ANDROID_DESKTOP_HARDWARE_TEST_PLAN.md` (20 cenários HW e 8 cenários Direct; pendentes/bloqueados).

## 8. Proteção do Windows/PC

Os commits #132–#138 tocaram somente Android, workflow Android e Markdown. Nenhuma alteração intencional em código/workflow Windows, nem em `main`. Não fazer cherry-pick/merge para Windows. Mudanças futuras devem ficar isoladas em Android.

## 9. Arquivos de referência

- `RETOMADA_ATUAL.md`: estado atual e comando de retomada.
- `MEMORIA_CONTINUA.md`: cronologia geral.
- `docs/ANDROID_PROJECT_CONTEXT.md`: contexto integral (este arquivo).
- `docs/ANDROID_IMPLEMENTATION_LOG.md`: diário técnico.
- `docs/ANDROID_BUILD_INDEX.md`: índice de builds/artefatos.
- `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`: pesquisa tecnológica.
- `docs/DISPLAYLINK_DIRECT_LICENSE_REVIEW.md`: gate jurídico.
- `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`: matriz por SKU.
- `docs/ANDROID_DESKTOP_HARDWARE_TEST_PLAN.md`: testes físicos.
- `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-138.md`: registro #138.

## 10. Comando para uma conversa NOVA

Copie e cole:

```text
CONTINUE O PROJETO LYRAVOXEN ANDROID DESKTOP A PARTIR DO ESTADO REAL DO GITHUB. Leia integralmente RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_IMPLEMENTATION_LOG.md e docs/ANDROID_BUILD_INDEX.md na branch feature/android-foundation. Consulte HEAD e último GitHub Actions antes de agir. Continue exatamente da próxima etapa pendente, sem repetir trabalho concluído. Prioridade máxima: desktop físico independente do Lyravoxen, estilo DeX, sem depender do DeX do fabricante. Faça o máximo possível de implementação, pesquisa, testes e compilações. REGRA ABSOLUTA: não altere a versão Windows/PC que funciona, não altere main e não faça merge; trabalhe apenas em feature/android-foundation e arquivos Android/documentação/workflow Android. Registre TODA alteração, teste, falha, correção, decisão, resultado e pendência em Markdown no GitHub, atualizando RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md e um registro de continuidade por build. Diferencie código implementado, CI aprovado, compatibilidade documentada e teste físico real. Não alegue vídeo por USB-C/USB Host sem evidência do modelo exato. Não integre DisplayLink Direct sem autorização escrita Synaptics para runtime, redistribuição e custo. Só pare por bloqueio real ou decisão que dependa de mim.
```

## 11. Checklist de cada etapa
- [ ] Consultar HEAD e workflow antes de editar.
- [ ] Confirmar arquivos tocados Android-only.
- [ ] Alterações pequenas e justificadas.
- [ ] Rodar JUnit e compilação antes do APK.
- [ ] Investigar logs reais ao falhar.
- [ ] Confirmar APK, tamanho, SHA-256, expiração.
- [ ] Inspecionar relatórios e registrar contagem.
- [ ] Criar registro por build e atualizar índice.
- [ ] Atualizar diário, memória e retomada.
- [ ] Não afirmar teste físico sem evidência.
- [ ] Não tocar Windows/PC nem `main`.


## Atualização 03/12/2026 — política de retenção de Presentation

A decisão de conservar uma Presentation foi isolada em `PresentationConnectionPolicy.shouldKeep`. A sessão só permanece aberta quando o display atual continua válido, ligado e ainda é o display preferido pelo Android. A regra foi extraída sem alterar o fluxo externo do controller e coberta por quatro testes JUnit (display mantido, mudança de preferência, display inválido/desligado e IDs ausentes). Build #139 aguarda CI; nenhuma validação física foi realizada.


## 03/12/2026 — pesquisa Android Connected Displays e entrada desktop

- Google confirma Android 16 QPR3 connected display em aparelhos suportados, com sessão desktop, janelas livres/maximizadas e compatibilidade de teclado/mouse. É recurso do sistema/OEM em modelos selecionados; não é requisito para o workspace próprio via Presentation e não garante DP Alt Mode em aparelhos arbitrários.
- Diretrizes oficiais recomendam não presumir Display/configuração fixos, reconsultar métricas, adaptar densidade e preservar estado em mudança de display.
- Diretrizes Compose pedem testes de teclado completo (Tab/setas/Enter), foco explícito para composables customizados, clique direito/context menu, hover, scroll e drag-and-drop.
- AOSP recomenda display secundário simulado como etapa de validação multi-display antes do hardware físico. Esse teste não prova saída de vídeo por USB-C/HDMI.
- Fontes: https://developer.android.com/develop/adaptive-apps/guides/support-connected-displays ; https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays ; https://source.android.com/docs/core/display/multi_display/testing-dev-environment ; https://developer.android.com/develop/ui/compose/touch-input/input-compatibility-on-large-screens
- Plano SIM-001–SIM-005 incluído em `docs/ANDROID_DESKTOP_HARDWARE_TEST_PLAN.md`.


## Atualização 03/12/2026 — desktop keyboard workflow

A política `DesktopKeyPolicy` agora mapeia Ctrl+1..5 para as cinco áreas do workspace. F1..F5, Page Up/Down, Ctrl+setas e teclas de mídia permanecem. Teclas numéricas sem Ctrl não são capturadas, preservando digitação em campos. Testes unitários cobrem o mapeamento e a não interceptação de números comuns. Build #140 aguarda CI; teclado físico ainda não foi homologado.


## 03/12/2026 — descoberta MediaRouter e vídeo USB-C

- Documentação oficial de `Presentation` recomenda MediaRouter como mecanismo para obter o display preferido e reagir a `onRoutePresentationDisplayChanged`; o display recomendado pode mudar sem troca de rota.
- Avaliar MediaRouter como fonte preferencial, mantendo DisplayManager como fallback. Não substituir controller antes de testes em display simulado, HDMI cabeado e rota sem apresentação.
- AndroidX MediaRouter 1.9.0 estável exige minSdk 24; projeto atual é minSdk 23. Preservar API 23 por ora e avaliar API framework legada com cautela, ou aceitar mudança de minSdk só após decisão técnica fundamentada.
- USB Host não cria sinal DisplayPort. DP Alt Mode/USB4 depende de suporte elétrico/hardware no aparelho e no caminho de conexão; evidência e homologação precisam ser separadas.
- Pesquisa completa e fontes oficiais em `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`.


## 03/12/2026 — Build #141: modernização coordenada do toolchain Android

- Base: `fcdd14336c09ac896bfcdae19d2873e656dc70cd`.
- Alterações coordenadas: AGP `8.7.3 → 8.13.2`; Kotlin + Compose compiler `2.0.21 → 2.3.0`; Gradle CI `8.9 → 8.13`; compileSdk `35 → 36`; Compose BOM `2024.12.01 → 2026.11.01`.
- Mantidos minSdk `23` e targetSdk `35` para preservar cobertura de aparelhos e evitar mudanças de comportamento de runtime durante a migração de build.
- Motivo: a combinação anterior usava Kotlin 2.0.21 fora da faixa de compatibilidade plenamente suportada com Gradle 8.9/AGP 8.7.3; a nova combinação segue a matriz Kotlin 2.3.0/AGP 8.13.x/Gradle 8.13 e o suporte oficial a API 36.
- Não adicionadas dependências de runtime nem APIs proprietárias. Nenhum código Windows/PC alterado.
- Build #141: CI pendente.
- Risco monitorado: mudanças de resolução de dependências/Compose BOM e possíveis incompatibilidades de compilação; rollback disponível pelo commit anterior sem afetar o build #139 aprovado.


## Build #140 — resultado final

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47125295023 — sucesso.
- Commit: `092c7b0967ea994525194d88714d629c1a5b6b0d`.
- APK artifact `15730384556`, ZIP 12.817.195 bytes; APK interno 13.381.131 bytes; SHA-256 do APK `2ba6e705c0c1a5cee6ca5d09522d173717e1ffde0bb29f3501f3cc66952b8f75`.
- Relatórios artifact `15730449393`, SHA-256 ZIP `42c799013cf154d59769f293591893f787df177d1c0db82bf77383e750ff7901`.
- XML inspecionados: 30 testes, 0 falhas, 0 erros, 0 ignorados, sete classes.


## Build #141 — falha identificada e correção preparada

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47125821011 — falhou na configuração Kotlin antes da compilação de fontes.
- Erro exato: `Using 'jvmTarget: String' is an error. Please migrate to the compilerOptions DSL`, em `android/app/build.gradle.kts:25`.
- Causa: Kotlin 2.3 descontinuou a configuração antiga `kotlinOptions.jvmTarget`.
- Correção commitada em `55f178c80b9b439bf3bd11920b02d93c499accdb`: substituída por `kotlin { compilerOptions { jvmTarget.set(JvmTarget.JVM_17) } }`.
- Build #142 será a validação da correção. Não declarar migração aprovada até CI completo.


## Etapa corrente — build #142
- Corrigido erro do Kotlin 2.3: configuração antiga `kotlinOptions.jvmTarget` substituída pela DSL `compilerOptions.jvmTarget = JVM_17`.
- Commit da correção: `55f178c80b9b439bf3bd11920b02d93c499accdb`.
- Build #142 aguarda GitHub Actions.
- Build #140 permanece como APK estável aprovado (30/0/0/0).
- Próxima ação: confirmar compilação, JUnit, assembleDebug e artefatos #142; corrigir novos erros com logs reais.


## 03/12/2026 — Build #142: correção da DSL Kotlin JVM target

- Base de código: `55f178c80b9b439bf3bd11920b02d93c499accdb`.
- Correção: substituir `kotlinOptions { jvmTarget = "17" }` (erro fatal com Kotlin 2.3) pela DSL `kotlin.compilerOptions.jvmTarget = JvmTarget.JVM_17`.
- Nenhuma mudança de comportamento do app; Java/Kotlin continuam em JVM 17.
- CI #142 em andamento na última consulta: https://github.com/jabesguitar/Lyravoxen/actions/runs/47126177784.
- Build #140 estável: 30 testes, 0 falhas, APK e relatórios publicados.
- Build #141 falhou apenas na configuração do DSL antigo; correção já commitada para #142.
- Próximo: confirmar compilação Kotlin, testes, assembleDebug e upload; se surgir outro erro, tratar pelo log real.


## 03/12/2026 — Build #142: falha AAR metadata; #143: alinhamento completo

- Build #142 falhou em `:app:checkDebugAarMetadata` após a correção da DSL Kotlin. Foram 26 avisos/erros de metadados: Compose Material3 1.5.0, Compose UI/Foundation 1.13.0 e androidx.core 1.19.0 exigem compileSdk 37 e AGP 9.1.0 ou superior; o build estava em compileSdk 36/AGP 8.13.2.
- Evidência: log do run https://github.com/jabesguitar/Lyravoxen/actions/runs/47126177784.
- Correção de matriz commitada para build #143: AGP 9.1.1, Gradle 9.3.1, Kotlin/Compose compiler 2.5.0, compileSdk 37, Compose BOM 2026.11.01.
- Migrado para Kotlin integrado do AGP 9: removido plugin `org.jetbrains.kotlin.android` do root e módulo; mantido `org.jetbrains.kotlin.plugin.compose` alinhado ao Kotlin 2.5.0.
- minSdk 23 e targetSdk 35 mantidos para separar toolchain/API compile de mudanças de runtime.
- CI #143 pendente; registro `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-143.md`.


## 03/12/2026 — Build #143/#144: Kotlin integrado AGP 9

- Auditoria pós-commit #143 identificou que id("org.jetbrains.kotlin.android") ainda permanecia no módulo android/app/build.gradle.kts, apesar do Kotlin integrado do AGP 9.1.1. O plugin antigo conflita com a extensão Kotlin já registrada pelo AGP.
- Correção commitada em #144: removida a aplicação do plugin org.jetbrains.kotlin.android do módulo. O plugin Compose 2.5.0 permanece, e AGP 9.1.1 fornece Kotlin integrado.
- Build #143 estava em execução sobre o commit anterior; resultado final deve ser registrado separadamente. Build #144 valida a remoção do plugin legado.
- Nenhum código de runtime foi alterado. minSdk 23 e targetSdk 35 mantidos.


## 03/12/2026 — Builds #143–#145: Kotlin integrado e preservação minSdk 23

- #143 falhou por plugin org.jetbrains.kotlin.android ainda aplicado em conjunto com Kotlin integrado AGP9; #144 removeu o plugin legado do módulo.
- #144 avançou até Manifest merge e falhou porque Compose Material3 ripple 1.5.0 declara minSdk 24. Não usar tools:overrideLibrary nem elevar minSdk silenciosamente.
- #145 altera somente Compose BOM para 2026.09.00, cuja linha estável inclui Material3 1.4.0/Compose 1.12.1, mantendo minSdk 23. AGP9.1.1, Gradle9.3.1, Kotlin2.5.0, compileSdk37, targetSdk35 e Kotlin integrado permanecem.
- Motivo: preservar instalação em Android 6.0 enquanto mantém toolchain moderno; validação do BOM e das dependências fica a cargo do CI #145.
- CI #145 pendente; APK não aprovado até build completo.


## Build #145 — homologação CI aprovada (03/12/2026)

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47127482665 — sucesso em todas as etapas: compile resources/Kotlin, JUnit, assembleDebug e upload dos artefatos.
- Commit: `2d8f10a7bdd10edb368b706d2dd1e65d4a794028`.
- APK artifact `15732982212`; ZIP 14.821.947 bytes; APK interno 15.431.731 bytes; SHA-256 `157ea1b30329622073ee99e3713158543a1de4d6e7b7a5404d402387eadaad46`.
- JUnit artifact `15733057022`; sete classes, 30 testes, 0 falhas, 0 erros, 0 ignorados.
- Toolchain validada: AGP 9.1.1 / Gradle 9.3.1 / Kotlin 2.5.0 integrado / Compose compiler plugin 2.5.0 / compileSdk 37 / Compose BOM 2026.09.00 / minSdk 23 / targetSdk 35.
- Classificação: CI e testes unitários aprovados. Não representa homologação física de DP Alt Mode, HDMI, docks, PD, hot-plug ou compatibilidade por SKU.

## Build #146 — atualização Media3 1.11.1

- Atualização isolada de `media3-exoplayer` e `media3-session` de 1.5.1 para 1.11.1, versão estável oficial publicada em 10/09/2026.
- Referência: https://developer.android.com/jetpack/androidx/releases/media3.
- Mantidos minSdk 23, targetSdk 35 e restante do toolchain.
- CI #146 ainda pendente; atualizar resultado após execução.


## Build #147 — instrumentação Android multi-display

- Adicionado AndroidJUnitRunner e AndroidX Test estáveis: core 1.7.0, ext.junit 1.3.0 e runner 1.7.0, compatíveis com minSdk 23.
- Criado host Activity mínimo exclusivo de androidTest.
- Teste instrumentado cria display overlay simulado, inicia ExternalDesktopController, verifica Presentation ativa, fechamento em ON_STOP, recuperação em ON_START e fechamento após remoção do display.
- Workflow executa connectedDebugAndroidTest em emulador API 35 e inclui os relatórios instrumentados no artefato de testes.
- Teste de display simulado valida o ciclo Android/Presentation; não substitui homologação física DP Alt Mode/HDMI nem valida compatibilidade por SKU.
- CI #147 pendente; resultado não presumido.


## Build #148 — reforço do ambiente instrumentado

- Reaplicada a suíte de instrumentação multi-display após a etapa documental #147.
- Teste agora habilita explicitamente o AppOp \`android:system_alert_window\` para o pacote de instrumentação antes de criar o overlay display, seguindo o padrão observado nos testes CTS/AOSP.
- Manifesto de androidTest define tema também no nível da aplicação, para que o Context de Presentation tenha tema consistente.
- Alteração restrita ao harness de teste; lógica de produção do desktop permanece igual.
- Build #148 pendente; confirmar connectedDebugAndroidTest e APK antes de declarar homologação.


## Build #146 — Media3 1.11.1 aprovado (03/12/2026)

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47129676404 — success.
- Commit de código: \`d82a23d8882a856d9f18f5d2cef9ae2b45c25e4a\`.
- Atualização de \`media3-exoplayer\` e \`media3-session\` para 1.11.1 compilou e gerou APK sem regressão de compilação.
- APK artifact \`15734203070\`; ZIP 15.061.606 bytes; APK interno 15.683.829 bytes; SHA-256 \`4598b39e60a939f5f6989847dd00248fa3a8671f4997582a324ab2f7d5739b47\`.
- JUnit artifact \`15733753507\`; 30 testes, 0 falhas, 0 erros, 0 ignorados.
- minSdk 23 / targetSdk 35 preservados.
- Classificação: build e testes unitários aprovados; sem teste físico de player/saída HDMI nesta etapa.


## 03/12/2026 — Paridade original e aba Pedidos Android

- Auditoria da branch \`main\` identificou os módulos originais de pedidos: MainWindow.Requests, CloudRequestClient, CloudWorker, OfflineRequestForm, SongRequestStore, WhatsAppSettings e RemoteControlServer.
- A auditoria também listou os demais módulos de biblioteca, Bíblia, letras, player/fila, backup, áudio, voz, projeção/Holyrics e diagnóstico na matriz \`docs/ANDROID_FEATURE_PARITY.md\`.
- Implementado cliente Android para o Worker Cloudflare original, parser do payload #LYRA e texto simples, inbox persistente local, deduplicação por ID/URL, polling de 20 s e retentativa exponencial até 5 min.
- Criada a aba Pedidos com configuração do endpoint/token, teste de conexão, atualização manual, estado de sincronização, lista persistente e ações abrir/copiar/descartar/preparar próxima/adicionar à fila remota.
- Adicionados atalhos F6/Ctrl+6 para Pedidos na área desktop externa.
- A ação preparar próxima/fila usa o computador Windows conectado via PIN; reprodução e fila totalmente nativas Android permanecem pendentes.
- O Worker original tem TTL de 12 h; se o app ficar offline por mais tempo antes de baixar um pedido, o pedido pode expirar no serviço. Aumentar TTL requer publicar Worker atualizado.
- Token é armazenado em preferências privadas do app, ainda sem camada adicional Android Keystore; hardening pendente.
- Builds #150 (cliente e testes) e #151 (aba UI) em validação; não declarar aprovados antes de CI completo.


## 03/12/2026 — Builds #147/#149 e correção do emulador

- #147 e #149 compilaram fontes e testes unitários, mas falharam antes de executar androidTest porque o emulador foi iniciado com \`-accel off\`.
- Log inequívoco: \`Software CPU emulation (-accel off) is not supported. A hardware CPU accelerator is required\`; o dispositivo \`emulator-5554\` nunca apareceu no ADB e o runner terminou em \`Timeout waiting for emulator to boot\`.
- Portanto, não é uma falha de código do Presentation nem uma falha assertiva do teste; é configuração do runner. Ainda não há resultado de teste instrumentado.
- Correção aplicada no workflow: \`disable-linux-hardware-acceleration: false\`, para permitir KVM/hardware acceleration no runner Ubuntu. Novo CI será a evidência desta correção.
- #150/#151 em validação: cliente Android de Pedidos e integração da nova aba. Resultados pendentes.


## 03/12/2026 — Diagnóstico e correção da primeira integração Pedidos

- Builds #150, #151, #152 e #153 chegaram à compilação Kotlin, mas o JUnit falhou em dois testes novos da classe CloudRequestsTest: o parser #LYRA retornava apenas uma mensagem em vez de duas e a mensagem com URL incompleta https:// era preservada como texto cru.
- Causa identificada no ambiente JVM: o parser usa org.json, mas os testes locais não tinham a implementação JVM de org.json no classpath. Também faltava distinguir um prefixo de URL incompleto de uma mensagem livre sem link.
- Correção #154: adicionada dependência de teste org.json:json:20240303 e o parser passou a não criar placeholder de texto cru quando a mensagem contém prefixo HTTP/HTTPS inválido.
- Resultado #154 observado: compilação Kotlin e testDebugUnitTest concluíram com sucesso; connectedDebugAndroidTest ainda em execução no emulador API 35.
- Correção #155: limite de 1.000 URLs no histórico de deduplicação e validação explícita de endereço HTTPS/token ao salvar configuração.
- Correção #156: adicionado ConnectivityManager.NetworkCallback para disparar sincronização imediatamente quando uma rede com INTERNET fica disponível; #156 passou por compilação e JUnit, com instrumentação em andamento.
- #147/#149 falharam no boot do emulador por -accel off, não por falha da Presentation. Workflow ajustado para aceleração de hardware.
- Pendência de revisão: NetworkCallback deve observar valores atualizados de URL/token/auto-sync e só alterar estado Compose na coroutine principal; ajustar chaves/rememberUpdatedState antes de considerar reconexão homologada.


## Requisitos adicionais definidos pelo usuário — Pedidos e biblioteca offline

Estes itens são requisitos do usuário e não devem ser confundidos com funcionalidades que já estejam no código original atual:

- A aba Pedidos deve oferecer uma ação para baixar/salvar offline o conteúdo ou referência do pedido na biblioteca do aparelho para uso em eventos.
- A biblioteca offline deve permitir prazo configurável de 7, 14 ou 30 dias e apagar automaticamente itens vencidos.
- Se o link recebido não for um arquivo de áudio direto, deve existir fluxo para importar/associar um MP3/WAV local como alternativa.
- A fila de pedidos já baixada deve continuar acessível sem internet; ao voltar a rede, o app deve retomar a sincronização automaticamente.
- A implementação Android atual ainda não tem o botão de download offline ligado à biblioteca nem a expiração automática. Esses itens permanecem pendentes e serão integrados sem apagar o pedido antes de a cópia offline estar confirmada.


## 03/12/2026 — Build #158: correção definitiva do emulador CI

- A configuração anterior tentou usar disable-linux-hardware-acceleration, que não é o nome de input aceito por reactivecircus/android-emulator-runner. O input oficial é disable-linux-hw-accel.
- A ação detecta KVM verificando acesso de leitura/escrita a /dev/kvm. No runner hospedado, o dispositivo pode existir sem permissão para o usuário do runner; nesse caso a ação escolhe -accel off.
- O Android Emulator 37.3.10 rejeita TCG/software emulation sem a variável ANDROID_I_WANT_MY_TCG=yes.
- Build #158 adiciona a regra udev oficial para permitir acesso ao KVM; se o dispositivo não existir ou continuar inacessível, define ANDROID_I_WANT_MY_TCG=yes no GITHUB_ENV.
- A ação passa a usar disable-linux-hw-accel: auto e emulator-boot-timeout: 600. Esta é a primeira execução que valida a configuração correta; não declarar homologação instrumentada até connectedDebugAndroidTest terminar.
- Runs #154–#157 ainda estavam na etapa de emulador com a configuração anterior e não devem ser tratados como resultado conclusivo.
- Referências oficiais: https://github.com/ReactiveCircus/android-emulator-runner; diagnóstico do erro 37.3.10: https://app.semanticdiff.com/gh/pytorch/executorch/commit/a73bcb5ada28292a72e29517aeb83bd0b2396296.


## 03/12/2026 — #158 e #159: emulator CI

- #158 provou que o runner pode iniciar o Android Emulator 37.3.10 com TCG: KVM/TCG step passou, boot confirmado em ~30 s, e relatório JUnit teve 36 testes aprovados (0 falhas/erros/ignorados).
- #158 falhou antes do connectedDebugAndroidTest porque o script da action executou cd android e gradle em processos separados; o Gradle foi executado na raiz e não encontrou settings.gradle.
- #159 corrige o problema com working-directory: android diretamente na action e um único comando Gradle.
- #159 em execução; não declarar homologação Presentation até testes instrumentados passarem.


## 03/12/2026 — Primeiro teste instrumentado executado

- #159: emulator API35 bootou e connectedDebugAndroidTest executou pela primeira vez. JUnit unitário: 36 testes aprovados. Instrumented: 1 teste falhou na inicialização da Activity auxiliar por incompatibilidade entre targetContext e pacote de instrumentação.
- O erro exato foi "Intent in process com.lyravoxen resolved to different process com.lyravoxen.android.test". A Presentation de produção ainda não foi exercitada porque o teste falhou antes de iniciar o controller.
- #160 corrigiu o teste para criar Intent com instrumentation.context e aplicar AppOp ao pacote de instrumentação. A lógica de produção não foi alterada.
- Relatório de teste #159: artifact 15740546652. D8 mostrou warnings de Kotlin metadata/R8, mas não causou a falha.
- Próxima validação: #160 precisa passar no ciclo completo de Presentation (abrir, host stop/resume, remover display).


### Continuidade Android — 04/12/2026

Escopo permanece Android APK único, minSdk23, sem desktop Windows/PC, sem alterar main ou fazer merge. CI #344 demonstrou compilação Kotlin e setup SDK/Gradle/KVM aprovados; instrumentação falhou por bug no teste PackageInfo GET_ACTIVITIES, corrigido em 4470d19. CI #345 em execução; 42% permanece referência até validação completa. Próximo lote: detecção de teclado/mouse/trackpad e UX de foco/hover/clique/scroll, preservando DesktopKeyPolicy, áudio, MediaSession, letras, projeção, fila e ACKs.

### Estado de código — 04/12/2026

#345 aprovado integralmente: 132/132 e APK único debug (17.469.631 bytes, SHA 7a50f1ff5ce53e0bb4802934384c844bf46f5a284500bf868f47ba898f743b63). Commit 6bb3164 implementa monitor de periféricos InputManager ligado ao lifecycle da ExternalDesktopActivity; commit 2d3f470 corrige compatibilidade SOURCE_TOUCHPAD API23+. #347 pendente. Escopo Android-only, minSdk23, sem main/merge/Windows. Progresso global ainda 42%, aguarda gates funcionais e revisão ponderada.