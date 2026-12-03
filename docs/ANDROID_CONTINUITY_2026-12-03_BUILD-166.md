# Continuidade Android — Build #166 — 03/12/2026

## Repositório e escopo
- Repo: https://github.com/jabesguitar/Lyravoxen
- Branch: feature/android-foundation
- Commit: 2334ee1e7da3e4f5780af1ebc4a24c3e97b04d39
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47145048035
- Não alterar Windows/PC, main ou merge.

## Alteração
- Aplicado perfil adaptativo ao shell externo Presentation em MainActivity.kt.
- Rail lateral usa navigationRailWidthDp; gutters e espaçamento usam contentGutterDp; largura máxima usa maxContentWidthDp.
- Retirados valores rígidos do container externo: 215dp rail, padding 12/10dp, largura máxima 1800dp.
- Compact mantém navegação horizontal por chips; Expanded/Large usam rail responsivo.
- MainPanel e callbacks originais permanecem compartilhados; Pedidos, player, Bíblia e controle remoto não foram reescritos.
- Sem dependências novas e sem alteração do minSdk 23.

## CI
- Run #166: checkout passou; setup Android SDK em andamento na última consulta; compile, unit tests, instrumentação, APK e artefatos pendentes.
- Run #165 (47143785154) ainda in_progress em connectedDebugAndroidTest, sem conclusão ou artefatos.
- Não declarar aprovação até o Actions terminar.

## Próximas etapas
1. Diagnosticar #165 e validar #166; evitar rerun redundante sem conhecer a causa.
2. Se #166 verde, validar APK e testar dimensões compact/expanded/large em hardware real.
3. Melhorar navegação/área de trabalho sem scroll excessivo e preservar fontes legíveis.
4. Adicionar testes de foco/Tab/Enter, mouse/scroll, mudança de tamanho e hot-plug.
5. Priorizar paridade Android local: fila Media3, auto-advance, Pedidos offline com TTL, Keystore e recuperação de rede.
6. Planejar matriz física por dispositivo, cabo e dock; CI não prova DP Alt Mode/DisplayLink.

## Comando para próximo chat
CONTINUE LYRAVOXEN ANDROID / DESKTOP DeX A PARTIR DO GITHUB. Repositório jabesguitar/Lyravoxen, branch feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md e este registro. Consulte HEAD e GitHub Actions. Build #164 foi aprovado (37 testes). Build #165 run 47143785154 estava em connectedDebugAndroidTest sem conclusão; não presumir resultado. Build #166 commit 2334ee1e7da3e4f5780af1ebc4a24c3e97b04d39 aplica DesktopLayoutProfile ao shell externo Presentation: rail/gutter/max content responsivos; MainPanel e callbacks preservados; verificar CI run 47145048035. Próxima prioridade: terminar validação, aprimorar UX desktop com teclado/mouse e depois portabilidade local Android de fila Media3/auto-advance e Pedidos offline com TTL. Preserve minSdk 23 sempre que viável. Pesquise projetos open-source e respeite licenças. NÃO alterar Windows/PC, NÃO alterar main, NÃO fazer merge. Registrar todas as mudanças, testes, falhas, soluções e próximo passo nos Markdown. Distinguir CI/emulador de homologação física. Não repetir trabalho concluído.


## Auditoria aprofundada da aba Pedidos — 03/12/2026
- CloudRequestStore atualmente persiste inbox pendente e IDs/URLs vistos em SharedPreferences; SongRequest não possui metadados de arquivo local, validade ou status de download.
- RequestsScreen oferece sincronizar/abrir/preparar/adicionar fila/copiar/remover; não existe ação de download offline nem TTL configurável.
- prepareRequestAsNext remove o pedido da inbox quando o comando remoto retorna sucesso. Para a futura função offline, preservar regra segura: não remover/arquivar pedido até confirmar a cópia local ou confirmação de preparo conforme opção do usuário; evitar perda de pedido em queda de rede.
- AndroidLibraryStore guarda metadados de música/lyrics e URIs, mas não é armazenamento de bytes de download nem gerenciador de expiração.
- Próxima implementação proposta: novo OfflineRequestStore separado, usando SAF/ContentResolver para bytes e URI persistida, metadados receivedAt/savedAt/expiresAt/sourceUrl/status, opções TTL 7/14/30 dias, limpeza apenas de cópias expiradas, mantendo a inbox original independente. Download somente para URLs diretas permitidas e arquivo verificado; YouTube deve permanecer como link/preparação online, não fingir que baixou áudio.
- Antes de codificar, desenhar tratamento de duplicidade, permissões SAF revogadas, falta de espaço, rede interrompida e rollback sem remover o pedido original.


### Atualização do Build #166 — compilação aprovada, instrumentação ativa (03/12/2026)
- Run 47145048035: checkout, JDK, SDK, Gradle e etapa compileDebugKotlin/testDebugUnitTest concluíram success.
- KVM/TCG setup concluído success.
- connectedDebugAndroidTest em andamento; assembleDebug e upload de APK/relatórios aguardam.
- Nenhum artefato #166 listado na última consulta. Resultado global ainda in_progress.
