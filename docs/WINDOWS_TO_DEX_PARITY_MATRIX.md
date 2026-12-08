# WINDOWS → ANDROID DEX — MATRIZ DE PARIDADE FUNCIONAL

**Estado:** inventário inicial, não é certificação de paridade total. Atualizado em 07/12/2026. Revisar sempre que houver commit funcional em src/Lyravoxen.Desktop.

## Regra obrigatória
Toda funcionalidade, fluxo, correção ou melhoria adicionada/alterada na versão Windows deve ser avaliada para Android DeX e portada funcionalmente quando aplicável. Adaptar para Kotlin/Compose, ciclo de vida Android, displays externos, toque, mouse e teclado; não copiar cegamente a interface WPF. Preservar o shell DeX Android próprio e não usar layout Windows antigo. Nenhuma alteração Windows é autorizada por esta matriz.

## Inventário inicial

| Windows — evidência | Android — evidência localizada | Estado prudente | Pendência/validação |
|---|---|---|---|
| Holyrics: HolyricsSettingsWindow.cs, Integration/HolyricsClient.cs | Nenhum cliente Android Holyrics correspondente localizado | Não mapeado / provável ausência | Auditar protocolo e fluxos; implementar após contrato e testes Android |
| Bíblia: BibleReaderService.cs, MainWindow.BibleKeys.cs, MainWindow.QuickBible.cs | BibleRepository.kt | Parcial | Comparar catálogo, busca, navegação, projeção e offline |
| Voz Bíblia: VoiceBibleCommandInterpreter.cs, VoiceBibleReferenceParser.cs, WindowsSpeechReferenceRecognizer.cs, MainWindow.Voice.cs | Nenhum recognizer/command interpreter Android equivalente localizado | Não implementado / não verificado | Portar parsing/comandos com reconhecimento gratuito/local; testar fala e ruído |
| Microfone/transcrição: MicrophoneReferenceService.cs, LiveAudioTranscriptionService.cs, WhisperDiagnostics.cs | Nenhum pipeline Android equivalente localizado | Não implementado / não verificado | Definir captura, permissões, lifecycle, engine local gratuito e limites de hardware |
| Prévia/associação de letras: LyricsPreviewService.cs, MainWindow.LinkLyrics.cs | LyricTimingPolicy.kt, AndroidLibraryStore.kt e fluxo de letras existente | Parcial / fluxo completo não verificado | Comparar busca, prévia, fonte, metadados e atualização da letra |
| Vagalume: VagalumeLyricsService.cs | Nenhum serviço Vagalume Android localizado | Não implementado / não verificado | Avaliar compatibilidade/licença e alternativa gratuita |
| TapSync: TapSyncPlanner.cs, MainWindow.TapSync.cs | LyricTimingPolicy.kt | Parcial | Verificar UI de toque, gravação de cues, edição e sincronização end-to-end |
| Próximas letras/músicas: MainWindow.NextLyrics.cs | PreparedNextSongStore.kt, LocalAudioQueueControls.kt, AudioQueueStore.kt | Parcial | Comparar fila, busca YouTube, pré-carregamento, projeção e persistência |
| Pedidos: CloudRequestClient.cs, SongRequestStore.cs, OfflineRequestForm.cs, MainWindow.Requests.cs | CloudRequests.kt, OfflineRequestStore.kt, RequestTokenVault.kt, RequestCommandAckPolicy.kt | Parcial | Validar formulário, moderação, token, offline, notificações e fluxo ponta a ponta |
| WhatsApp: WhatsAppSettings.cs | Nenhuma integração WhatsApp Android equivalente localizada | Não implementado / não verificado | Mapear compartilhamento e pedidos sem API paga; validar UX/privacidade |
| Controle remoto/ao vivo/fila: RemoteControlServer.cs, MainWindow.Remote.cs, MainWindow.RemoteLive.cs, MainWindow.RemoteQueue.cs | RemoteControlClient.kt, RemoteControlPinVault.kt, WebDesktopReceiver.kt e policies | Parcial / arquitetura diferente | Comparar comandos, autenticação, TLS, lifecycle, acknowledgements e segurança |
| Backup: BackupService.cs, MainWindow.Backup.cs | LibraryBackupCodec.kt, LibraryBackupControlsInstrumentedTest.kt | Parcial | Concluir SAF export/import e merge atômico; áudio permanece referência; nunca exportar credenciais |
| Pastas de biblioteca: Models/LibraryFolder.cs | LibraryFolderPolicy.kt, AndroidLibraryStore.kt | Parcial / validar UX | Confirmar criação/edição/filtros/ordenação e round-trip instrumentado |
| Ajuda/diagnóstico: MainWindow.Help.cs, MainWindow.Diagnostics.cs | DesktopCapabilityReport.kt, DesktopCapabilityReportReader.kt e diagnósticos Android | Parcial | Comparar conteúdo, exportação e ações de suporte |
| Shell/desktop externo: MainWindow.xaml, ProjectionWindow.xaml | ExternalDesktopActivity.kt, ExternalDesktopController.kt, DesktopShellPolicy.kt e gestores de display | Shell Android próprio implementado; paridade funcional parcial | Validar fluxos, hotplug, múltiplos displays, mouse/teclado e homologação física |
| Identificador MyA | Literal não localizado na auditoria anterior | Pendente de definição | Solicitar nome/fluxo exato; não inferir significado |

## Evidência e limites
- Inventário Windows: 53 arquivos C#/XAML em src/Lyravoxen.Desktop na árvore auditada.
- Android contém módulos de DeX, BibleRepository, AndroidLibraryStore, requests/offline, remote control, backup codec, PhoneBox, audio queue e lyric timing.
- PR #9 branch feature/integrated-bible-microphone-holyrics foi observada anteriormente aberta/draft; última atualização visível 24/11/2026. Não foram identificados commits Windows posteriores nas branches examinadas, mas isso não exclui alterações locais/não enviadas ou branches não auditadas.
- Esta matriz é inventário inicial, não aprovação do usuário nem métrica DeX de 100 pontos. Proposta de matriz DeX ponderada permanece DRAFT/NOT APPROVED; não calcular percentual DeX.

## Critério de atualização
Para cada novo commit Windows: registrar arquivo/feature, comportamento alterado, equivalente Android, gap, prioridade, branch/PR Android, testes unitários/instrumentados, CI/APK e eventual homologação física. Status só passa a paridade validada após testes do fluxo funcional, não pela mera existência de arquivo/classe.

---
## Regra vinculante do usuário — atualização contínua Windows → DeX (08/12/2026)

Toda atualização funcional feita na versão Windows depois da criação do DeX deve ser auditada e portada para Android quando aplicável, incluindo correções, novos serviços, modelos, fluxos, tecnologias e recursos como MyA. Registrar cada SHA Windows, arquivos, comportamento, gap Android, branch/PR, testes, CI, APK e homologação. Esta regra não autoriza alterar Windows.

Ao reutilizar conceitos visuais do Windows, usar exclusivamente o layout Windows novo. Nunca usar o layout antigo. O shell Android/DesktopWorkspace/DeX já preparado deve permanecer quando for a melhor solução; não copiar geometria WPF cegamente. Considerar as duas variantes novas Windows: Principal/Original (navegação esquerda) e Equipe (navegação direita), mantendo equivalência funcional.

### Nova diferença identificada — J23 (08/12/2026)

| Windows — evidência | Android — evidência | Estado | Próxima ação |
|---|---|---|---|
| Commit 36ce1a22a0532e1944239c4afc31b1ba969c0edb, branch feature/ai-sync-equipe-right: WordCue.SectionId, OccurrenceId, Layer; comparador usa chave section+occurrence+layer+token e rejeita identidade incompleta; evita cruzar refrões repetidos e backing/lead | Android possui apenas LyricTimingPolicy.kt em nível de bloco; não localizados WordCue, validator ou vocal alignment comparator | Gap confirmado | Lote SYNC-J23: portar modelo, validador, comparador diagnóstico e testes; fallback por token quando não houver metadados; exigir revisão humana; sem alterar Windows |

Ver docs/ANDROID_CONTINUITY_CHECKPOINT_2026-12-08_PBOX-6W_SYNC-J23.md para o checkpoint completo.


---

## Atualização de paridade IA — J19/J20/J21/J22/J23 — 08/12/2026

| Lote Windows | Evidência/contrato Windows | Estado Android | Trabalho pendente |
|---|---|---|---|
| J19 | AtomicRuntimePromotion preserva backup completo/incompleto e manifesto órfão em falha | Não existe runtime de engine IA Android; PhoneBox staging leases são outro domínio | Criar promoção atômica de modelos/runtimes Android com recuperação e rollback sem apagar backup válido |
| J20 | AsyncSemaphoreLease, RuntimeModelPathGuard, prevenção de traversal/reparse points e lease em Prepare/Align | Sem executor/registry IA equivalente no Android | Portar lease cancelável, path confinement app-private/SAF e limites de processo/recursos |
| J21/J22 corpus | BenchmarkCorpusManifest schema 2: 3 áudios distintos, paths distintos/confinados, consentimento/direitos, SHA-256 de áudio e letra | Sem manifest validator Android | Portar validador com SAF, URI permissions, hashes streaming, direitos e não upload de mídia |
| J22 aceite local | Proposta de fluxo UI para 3 gravações x2 rodadas, anotações independentes e adjudicação local | Não implementado | Criar fluxo local com exportação de evidências sem incluir mídia no GitHub |
| J23 | Windows commit 36ce1a22a0532e1944239c4afc31b1ba969c0edb: identidade seção/ocorrência/camada | PR #145, branch feature/android-sync-j23-occurrence-parity, CI #914 em andamento | Fechar CI e auditar XML/APK; depois integrar a identidade à pipeline Android real |

A pesquisa técnica e as decisões de licença/compatibilidade estão em docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md. O recurso MyA ainda não foi localizado por literal e permanece pendente de identificação na origem Windows.



## Atualização adicional — AI-02 / PR #146 / CI #915 (08/12/2026)

- PR #146: https://github.com/jabesguitar/Lyravoxen/pull/146
- Branch: feature/android-ai-corpus-integrity-j21; HEAD: f8e2338a89f1aa4c7941aa9373df58b337c12317; base: PR #145 / SYNC-J23.
- Run Android #915 / ID 48095756929: QUEUED na última consulta; não declarar build/teste até estado terminal.
- Implementados contrato BenchmarkCorpusManifest schema 2, validador local de exatamente três gravações pt-BR, consentimento/direitos, caminhos e documentos distintos, SHA-256 streaming de áudio, hash de letra, UTF-8 estrito e limite de 4 MiB para arquivo de letra.
- SafCorpusDocumentResolver percorre a árvore SAF segmento por segmento, sem concatenar caminhos arbitrários; a UI de seleção/permissão persistente ainda não foi implementada.
- Testes com fake resolver cobrem corpus válido, hash duplicado, caminho repetido/traversal, hash divergente, consentimento/direitos ausentes, áudio vazio, UTF-8 inválido e schema/idioma incorretos.
- CI #914 / run 48094839798 da PR #145 continua IN_PROGRESS na última consulta; os dois runs validam SHAs diferentes e não devem ser confundidos.
- Novo roadmap completo: docs/ANDROID_AI_ENGINE_PARITY_ROADMAP.md. Pesquisa: docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md.
- Próximos pacotes depois dos gates: AI-03 runtime/modelo seguro (J17-J20), AI-04/05 ASR + forced alignment local, AI-06 coordinator/cache/modos, AI-07 fingerprint, AI-08 integração produto e AI-09 aceite físico/acústico.
