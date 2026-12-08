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



## Resultado terminal — SYNC-J23 / PR #145 / CI #914 — 08/12/2026

- Run #914 / ID `48094839798`: COMPLETED / SUCCESS; SHA `fe267a4cdce225dedf28fd2e61080be521e8a02f`.
- XMLs auditados diretamente do artifact `16185035298`: 64 XML unitários =379 testes; 1 XML instrumentado =126 testes; total 505/505, 0 failures, 0 errors, 0 skipped.
- APK artifact `16183114354`: ZIP 17.349.584 bytes; APK interno 18.060.679 bytes; SHA-256 APK `d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475`; SHA-256 ZIP `71946f52c61c24a2910e85c560c0f0c1791d9f67af4dc50df5c32332cfc79e8b`.
- Reports ZIP SHA-256 `ff6126cd146e7fa81c883ef25ea8403dde8acae0e3b31762fd0f4b4275bd52a0`.
- Este gate valida a fundação J23 e o APK, não a precisão de sincronização em áudio cantado nem a integração com engine real. Homologação acústica/física permanece pendente.

## Falha encontrada e correção rastreada — AI-02

- CI #916 / run `48096054810`, SHA `42f6a2e41a4724ee3e8dbcce5bdd5512c0567ab0`: FAILURE em 1 de 385 testes unitários. A compilação Kotlin passou; falhou `VocalAlignmentComparisonServiceTest.normalizesAccentedPortugueseAndRejectsMultipleWords` na asserção de token com separador de pontuação.
- Causa: normalização já preservava separadores como espaços para paridade com Windows, mas a validação ainda não rejeitava espaço gerado pela normalização.
- Correção enviada: exigir `token.contains(' ')` além de whitespace original; aplicada em PR #146 commit `769dbdc199489c1b448210261c673c4cdd587484` e repetida no ramo empilhado PR #147 commit `3381e6460bad1dd51f408434c7931068cb11ac46`.
- Runs #918 (PR #146, SHA #769dbd) e #919 (PR #147, SHA #3381e6) iniciados; aguardar resultados terminais. Não tratar #916 como aprovado nem esconder a falha.
- PR #145 permanece base validada; a correção de paridade de pontuação está no follow-up #146/#147. Não mesclar PR #145 isoladamente antes de resolver a pilha completa.

## Estado de pilha atual

- PR #145 SYNC-J23: CI #914 SUCCESS 505/505; APK auditado.
- PR #146 AI-02: branch `feature/android-ai-corpus-integrity-j21`, HEAD atualizado após correção #769dbd; run #918 em andamento.
- PR #147 AI-03: branch `feature/android-ai-runtime-safety-j19-j20`, HEAD #3381e6; run #919 em andamento.
- Runs antigos #915/#916/#917 validam SHAs anteriores; não usar como validação dos HEADs atuais.



## Diferenças entre as duas branches Windows — auditoria de paridade (08/12/2026)

- J17/J18: feature/ai-sync-original-left contém RuntimeModelPathGuard.cs e AsyncSemaphoreLease.cs; os mesmos arquivos não foram encontrados em feature/ai-sync-equipe-right. Android está portando a semântica segura de ambas: caminho canônico sem symlink/traversal e lease suspensivo/cancelável com liberação única. O registry Android é por processo; cross-process será necessário somente se o engine for movido a processo separado.
- J19/J20: AtomicRuntimePromotion.cs difere entre Original e Equipe. A versão Original protege melhor pares de backup/manifesto durante limpeza e recuperação; a versão Equipe tem caminho de limpeza distinto. Android adotará a regra conservadora: não sobrescrever backup existente, não excluir backup incompleto, quarentenar runtime inválido e restaurar somente backup validado. Ainda falta adicionar manifesto/pares de arquivos e política de retenção validada.
- J21/J22: BenchmarkCorpusManifest.cs possui blob idêntico nas duas branches Windows; Android AI-02 porta schema 2 para SAF e hashes em streaming.
- J23: WordCue e VocalAlignmentComparisonService diferem entre branches; a identidade section/occurrence/layer foi encontrada na Equipe, não na Original. Android porta a capacidade mais completa e mantém fallback legado.
- Builds Windows confirmados: Equipe #2998 / run 48089131301 SUCCESS (SHA 36ce1a22...); Principal #2996 / run 48087894135 SUCCESS (SHA dd241278...). Não alterar nenhuma das branches Windows. Manter a matriz por SHA, não assumir paridade automática entre os layouts.



## AI-05 — CTC Viterbi / WordCue — PR #148 — 08/12/2026

- PR #148: https://github.com/jabesguitar/Lyravoxen/pull/148
- Branch: feature/android-ctc-viterbi-ai05; latest HEAD `effb69cde0b085ffb7f36c8274fc423801dbe2e1`; base PR #147 / runtime safety.
- Run #938 / ID `48100000959` valida SHA anterior `cdb095aab3da1fd87b96a0c53953e79013663d9b`; o HEAD atual após comentário/semântica de score requer run subsequente #939 (aguardar). Não declarar CI final ainda.
- CtcViterbiAligner recebe log-softmax por frame + sequência de tokens conhecida; implementa hold max(blank, token), STAR wildcard para gaps/ad-libs e backpointers bit-packed (1 bit/célula, teto 16 MiB). Não executa ASR nem reescreve letra.
- CtcWordCueBuilder agrupa tokens em WordCue e exige sectionId/occurrenceId/layer; confidence=1.0 porque a letra é fornecida; alignmentScore armazena log-likelihood bruto médio, não probabilidade, conforme contrato Windows.
- Nenhum modelo/peso foi incluído. Inferência ONNX, tokenizer/vocab, agrupamento por seção, gate acústico, NeedsReview e integração UI permanecem pendentes.
- Referência de algoritmo: LoggeL/turbo-lyrics (MIT), sem Python/Torch/NumPy no APK; o modelo PT-BR wav2vec2 tem licença Apache-2.0 separada e permanece opcional/experimental, pesado e treinado para fala.

## Estado consolidado dos gates atuais

- SYNC-J23 PR #145 / CI #914: SUCCESS, 505/505 (379 unitários +126 instrumentados), APK SHA-256 d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475.
- AI-02 PR #146: CI #918 SUCCESS em SHA anterior; PR atual inclui guard local-only e teste de provedor remoto; run #924 / SHA 83e290d7f5cb23ca1edb3a655caf74bfae7297fc IN_PROGRESS. Run #923 falhou porque o FakeResolver não implementava isLocalOnly; correção incluída no #924.
- AI-03 PR #147: CI #919 SUCCESS em SHA anterior; run #927 / SHA 424f3f931f76f7aef894958de43c3d8cdec33fd7 IN_PROGRESS para lease corrotina/cancelamento, API 23 e promoção/rollback. Runs #917 falhou antes da correção do normalizador; #920–#926 validam SHAs intermediários.
- AI-05 PR #148: runs #928–#938 validam SHAs intermediários; acompanhar #939 para HEAD atual.
- Não atribuir pontos de progresso funcional até gates terminais e integração. Percentual oficial continua 62,25%.
