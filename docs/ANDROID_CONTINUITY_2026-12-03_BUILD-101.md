# Lyravoxen Android — Registro de continuidade
Data: 03/12/2026 (UTC do GitHub; sessão local iniciada em 02/12/2026)
Branch: `feature/android-foundation`
Repositório: https://github.com/jabesguitar/Lyravoxen

## Ponto de partida confirmado
- HEAD da branch: `f42fff3767c55e22430cc2f269b78c2b763852a7`.
- Commit: **Use display-specific Context for Presentation density and ComposeView**.
- GitHub Actions Android APK build #101, run ID `47022361130`: **success**.
- Job `143966968403`: Kotlin/recursos/testes unitários, assembleDebug e upload concluídos com sucesso.
- Artefato: consultar a listagem de artefatos do run #101 no GitHub Actions; não inferir ID/URL a partir do run.
- O commit #101 altera somente `android/app/src/main/java/com/lyravoxen/android/data/ExternalDesktopController.kt`: cria Context específico do Display para Presentation e usa esse Context no ComposeView, corrigindo a fonte de densidade/recursos da tela externa.
- Isso prova compilação/testes do CI, não conexão HDMI/DisplayLink real.

## Instruções estáveis do usuário
1. Prioridade máxima: **desktop físico próprio do Lyravoxen, experiência semelhante ao DeX**, sem depender de Samsung DeX ou de desktop proprietário.
2. USB-C DP Alt Mode + dock HDMI/VGA/USB/PD é a rota principal quando o telefone realmente suporta vídeo nativo.
3. DisplayLink USB Graphics genuíno + Presenter oficial + USB Host/OTG é rota física alternativa importante para aparelhos sem DP Alt Mode. Não confundir hub HDMI comum com DisplayLink.
4. MHL/SlimPort/MyDP apenas para aparelhos legados com suporte expresso.
5. Rede local/TV Box é fallback, nunca prioridade.
6. Cobrir o máximo de marcas/modelos Android; compatibilidade deve ser por modelo/variante e recursos provados, não só pela marca ou pelo conector.
7. Não alterar Windows, não fazer merge para `main`, não mexer em branches Windows. Continuar exclusivamente nesta branch.
8. Não declarar função pronta apenas por existir interface. Não afirmar compatibilidade física sem teste.
9. O usuário prefere uma única rodada integrada de testes físicos depois de acumular o máximo de implementação; pedir intervenção apenas para bloqueios/decisões realmente necessárias.
10. Em cada marco/build, atualizar este registro, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e `docs/ANDROID_IMPLEMENTATION_LOG.md`.

## Arquitetura que já existe nesta branch (inspecionada no HEAD #101)
- Compose adaptativo em `MainActivity.kt`, break point principal de 600dp, cinco áreas: Ao vivo, Letras, Próxima, Bíblia e Ajuda.
- `ExternalDesktopController.kt`: DisplayManager + Presentation, lista displays Presentation, escolhe maior modo ativo, hot-plug, recriação/reconexão, desktop com rail, topo, workspace e taskbar; atalhos F1–F5, PageUp/PageDown, Ctrl+setas e teclas de mídia.
- `DesktopLayoutProfile.kt` e testes para proporções/densidades compactas.
- `LocalAudioService.kt`: Media3 ExoPlayer + MediaSessionService para áudio local em segundo plano.
- `AudioQueueStore.kt`: persistência/serialização de URIs da fila; testes unitários.
- Importação de arquivos via SAF/OpenMultipleDocuments e permissões persistentes de leitura; fila e metadados guardados em SharedPreferences.
- `AndroidLibraryStore.kt`: catálogo local de títulos, intérpretes, links, letras e URIs associados.
- `RemoteControlClient.kt`: comandos HTTP/PIN para o servidor Windows existente; depende de PC ativo e rede local.
- `BibleRepository.kt`: catálogo/consulta Midvash com cache local de livros/capítulos.
- `WebDesktopReceiver.kt`: receptor web local, rota de rede complementar.
- `MainActivity.kt` integra chamadas de player, seleção de arquivos, fila, biblioteca, comandos remotos, Bíblia e sincronização visual com Presentation.
- `android/app/build.gradle.kts`: compileSdk 35, minSdk 23, targetSdk 35; Compose BOM 2024.12.01, Media3 1.5.1, Kotlin/Java 17.
- Manifest declara INTERNET, ACCESS_NETWORK_STATE, permissões de foreground media playback e Service Media3.
- Testes presentes: `AudioQueueStoreTest.kt`, `DesktopLayoutProfileTest.kt`.

## Limitações / riscos que ainda não foram comprovados ou finalizados
- O desktop usa `Presentation`, portanto precisa que o Android exponha um display secundário reconhecido pelo sistema. DP Alt Mode e DisplayLink têm requisitos físicos que o software não pode criar.
- Não há evidência de teste em aparelho físico ou dock real; matriz de fabricantes permanece documental/provisória.
- DisplayLink Presenter pode trabalhar como espelhamento; não assumir que sempre expõe conteúdo independente de Presentation.
- USB Host, carregamento PD, resolução e latência variam por telefone/dock.
- `MainActivity.kt` é muito extenso e concentra estado/UI/integrações; avaliar extração gradual sem regressões.
- A busca da aba Próxima, reprodução YouTube e comandos da UI ainda precisam ser verificados em detalhe; a compilação não comprova a operação de cada fluxo.
- Persistência via SharedPreferences para biblioteca/cache pode crescer demais; avaliar Room/arquivos numa etapa futura com migração, não fazer migração destrutiva.
- Verificar ciclo de vida do MediaController/MediaSession, reconstituição da fila após reinício, falhas de URIs revogadas, eventos de foco de áudio, notificação/media controls em versões Android recentes.
- Verificar segurança de cleartext HTTP e PIN remoto; manter HTTP local somente com razão e documentar limites. Não logar PIN nem credenciais.
- Auditar requisitos atuais de targetSdk 35, permissões e políticas das versões Android suportadas.
- MinSdk 23 é a meta de instalação atual; não reduzir para Android 5 sem auditoria de bibliotecas e testes.
- Build debug não é release assinada.

## Próximas etapas de engenharia — ordem sugerida
1. Auditar e fortalecer desktop externo: ciclo de vida, callbacks, foco/entrada teclado e mouse, display removido, troca de resolução/orientação, reinicialização Presentation, estado de áudio e Bíblia/letras consistente.
2. Criar diagnóstico visível e copiável: aparelho/Android, USB Host, acessórios USB detectados, display IDs/categorias/estado/modos/densidade, resolução lógica/física, rota detectada e limitações — sem prometer DP Alt Mode por heurística não confiável.
3. Realizar testes unitários puros para seleção de display/perfis, fila, stanzas/cues e estado compartilhado; ampliar o workflow para lint/testes disponíveis sem depender de hardware.
4. Separar camada de estado/serviços de `MainActivity.kt` em módulos testáveis; pequenas mudanças, sem redesign visual não solicitado.
5. Completar fluxo de áudio local: importação persistente, associação música↔faixas, fila e recuperação, metadados, notificação e controles do desktop externo.
6. Auditar Próxima Música/YouTube: uso permitido do player oficial, busca e transições, sem extrair áudio nem remover anúncios da plataforma.
7. Completar letras/sincronização local e compartilhada: parser de estrofes, editor, estado de bloco, preview e integração remota; distinguir claramente modo standalone do modo assistido por PC.
8. Bíblia: seleção de versão/livro/capítulo, parsing de referência, cache, offline real para capítulos baixados e informação de licença/fonte.
9. Biblioteca offline: persistência robusta, import/export e integridade de URIs; não prometer baixar mídia de URL que não seja arquivo direto/legalmente acessível.
10. Diagnóstico e matriz de compatibilidade por modelo exato; pesquisa documental oficial por fabricante e certificação. Não usar marca/conector como prova.
11. Testar em aparelhos físicos/docks quando usuário tiver disponibilidade; uma única rodada integrada conforme preferência do usuário.
12. Só preparar release assinada e discutir distribuição após critérios funcionais, compatibilidade e validação integrados.

## Regra de atualização por compilação
Para cada novo build, acrescentar ao início deste registro ou criar outro arquivo em `docs/` com: data, branch, SHA, run number/ID, resultado por job/step, artifact ID/nome, arquivos tocados, testes, comportamento validado, limites, regressões/erros, pendências e próxima ação. Atualizar os três registros de continuidade e linkar o arquivo da build mais recente. Nunca registrar como físico/testado aquilo que o CI apenas compilou.

## Como retomar em novo chat
“Continue o projeto Lyravoxen Android lendo primeiro `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-101.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e `docs/ANDROID_IMPLEMENTATION_LOG.md`. Consulte o HEAD e o Actions mais recente da branch `feature/android-foundation`; preserve `main` e Windows; execute a próxima etapa priorizando desktop físico DeX próprio, sem paliativos como foco.”


## Etapa subsequente — diagnóstico estruturado e guardrails de compatibilidade (03/12/2026)

### Implementado após build #101
- Criado `AndroidDisplayDiagnostics.kt`, que emite JSON estruturado com fabricante/modelo/Android/API, recurso USB Host declarado, dispositivos USB enumerados e displays (ID, nome, estado, categoria Presentation, resolução física/lógica, densidade, refresh rate e rotação).
- `HelpScreen` usa o diagnóstico estruturado para atualizar/copiar relatório; a tela mantém avisos explícitos de que USB Host não prova DP Alt Mode nem suporte DisplayLink.
- Criado `DisplayCompatibilityClaims.kt` com regras de evidência para impedir declarações automáticas falsas: DP Alt Mode só é marcado com confirmação específica; DisplayLink exige USB Host, adaptador verificado e display observado; padrões legados exigem confirmação de modelo exato.
- Criado `DisplayCompatibilityClaimsTest.kt` com testes unitários dessas regras.
- A mudança é focada no diagnóstico da rota física desktop, não altera a arquitetura Windows e não depende de TV Box.

### CI após os commits
- Foram disparados vários workflows seguidos pelo push individual dos arquivos; execuções #102, #103 e #104 foram canceladas quando novos commits chegaram, não por falha de compilação.
- Execução mais recente observada: #105, run ID `47023475393`, commit `0be6cb6edc0489daee65106b0f446414b70632d5`, ainda em andamento na última consulta; job `143970637273` estava na configuração do Android SDK, sem resultado final. Não declarar APK aprovado para esta etapa até consultar novamente.
- Último commit de código posterior ao #105: `29311e6600fc53ebb1a7d5b3d2c8141c9766a3b8` (integra relatório estruturado na Ajuda). Confirmar se há execução posterior #106 ou se a #105 foi cancelada/substituída; compilar o HEAD atual.

### Pendências imediatas
1. Consultar Actions após commit `29311e6`; validar o workflow que corresponde ao HEAD atual.
2. Se o build falhar, obter logs e corrigir apenas os erros comprovados.
3. Auditar os eventos reais do mouse e teclado no Presentation: a classe trata PageUp/PageDown, Ctrl+setas, F1–F5 e teclas de mídia; verificar foco inicial, Tab/Enter/Esc e perda/ganho de foco. A compatibilidade precisa de validação em hardware físico.
4. Melhorar a sincronização de snapshot e callbacks do desktop; assegurar que as cinco seções apresentem conteúdo funcional (não só rótulo).
5. Evoluir diagnóstico para incluir estado de conexão USB/permissões quando aplicável, sem inferir DP Alt Mode.
6. Prosseguir nos módulos locais: fila/áudio Media3, biblioteca, letras e cues, Bíblia/cache offline.


## Correção de compilação registrada — 03/12/2026

- Logs #107 confirmaram causa raiz em `AndroidDisplayDiagnostics.kt`: `display.realSize` não é uma propriedade Kotlin válida nesse contexto, com falhas derivadas de inferência e `x/y` não resolvidos.
- Commit corretivo: `8d12c9c6876132a1a111686939af4183989f9bdc`. Agora as dimensões usam `display.mode.physicalWidth/physicalHeight` e fallback de `DisplayMetrics.widthPixels/heightPixels`.
- A build corretiva ainda deve ser confirmada no Actions; build #101 permanece a última aprovação comprovada até a conclusão da nova execução.
- Workflow Android usa agora `cancel-in-progress: false` para manter os jobs ativos e enfileirar novos pushes.
