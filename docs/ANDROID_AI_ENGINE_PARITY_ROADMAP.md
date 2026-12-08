# Roadmap de paridade do motor IA Windows → Android/DeX

Atualizado em 08/12/2026. Fonte Windows: branches feature/ai-sync-original-left e feature/ai-sync-equipe-right. Fonte Android: branches Android dedicadas; nunca alterar main ou o projeto Windows durante a portagem.

## Princípio

Toda mudança Windows posterior à criação do DeX deve ser analisada e portada quando aplicável. Não copiar WPF, runtime Python ou UI Windows literalmente: preservar o contrato funcional, adaptar ao ciclo de vida/sandbox/ABI Android e manter o shell DesktopWorkspace/DeX quando melhor. Usar somente o layout Windows novo como referência visual.

## Estado Android encontrado

- Existe política de temporização em blocos (LyricTimingPolicy.kt) e alguns fluxos de biblioteca/fila/preparação.
- Não foi localizado engine Android de ASR/forced alignment, registry de modelos, executor isolado de engine, benchmark corpus validator ou pipeline de comparação de WordCue.
- SYNC-J23 está em PR #145: modelo WordCue, validador, comparador diagnóstico e indexador lexical; CI #914 ainda em execução na última atualização.
- PhoneBox/DeX possui gates separados; seus leases de staging não substituem leases de runtime IA.

## Pacotes funcionais de portagem

### AI-01 — Contrato de WordCue e identidade
- WordCue com start/end, texto, confiança, alignment score e identidade section/occurrence/layer.
- Validação de timeline, normalização lexical PT-BR, repetição de refrões, backing/ad-libs.
- Comparador diagnóstico que nunca aplica nem aprova perfis automaticamente.
- Status: SYNC-J23 / PR #145 em validação.

### AI-02 — Corpus e integridade de evidências (Windows J21/J22)
- Manifesto schema 2: exatamente três gravações autorizadas, IDs e caminhos distintos, SHA-256 de áudio e letra, idioma pt-BR, owner, data, referência de consentimento e direitos.
- Android deve usar SAF ou armazenamento app-private; validar URIs persistidas, paths relativos sem traversal, documentos distintos, hashes em streaming e texto UTF-8 não vazio.
- Corpus e letras permanecem locais; nunca commitar arquivos de mídia nem subir a serviços externos sem consentimento.
- Fluxo de aceite local: três gravações × duas execuções, anotações independentes e adjudicação, exportando apenas relatório/manifesto se o usuário solicitar.
- Status: não implementado.

### AI-03 — Segurança do runtime/modelo (Windows J17–J20)
- Adaptar path guard, lease cancelável, serialização de operações, staging atômico, retenção de backup completo/incompleto e recuperação após encerramento inesperado.
- Android: diretório privado do app, File.canonicalPath/DocumentFile/SAF conforme destino, SHA-256, manifesto assinado ou digest confiável, fsync/rename no mesmo filesystem e rollback sem apagar backup ativo.
- Não assumir que lease de PhoneBox serve para engine; criar domínio separado. Evitar symlinks/traversal e falhas de processo. Nunca executar scripts baixados sem verificação.
- Status: não implementado.

### AI-04 — ASR local
- Candidato: whisper.cpp upstream (MIT, Android/NDK, CPU/ARM NEON, quantização).
- Modelos opcionais por canal (stable/experimental), não embutidos no APK; tiny/base para aparelhos limitados; download explícito, espaço estimado, hash, licença e rollback.
- Separar transcrição ASR de forced alignment da letra já conhecida.
- Status: pesquisa documentada; POC pendente.

### AI-05 — Forced alignment local PT-BR
- Avaliar CTC/Viterbi com modelo PT-BR Apache-2.0 como candidato experimental; não presumir precisão em canto porque foi treinado em fala.
- ONNX Runtime Mobile com CPU/XNNPACK como baseline; NNAPI apenas quando suportado e medido; fallback CPU obrigatório.
- Modelos pesados são downloads opcionais, não APK base. Não usar MMS-FA CC-BY-NC-4.0 sem licença comercial adequada.
- Saídas sempre NeedsReview até validação humana com corpus autorizado.
- Status: pesquisa documentada; POC pendente.

### AI-06 — Coordenação, cache e políticas
- Portar comportamento do coordenador: deduplicação single-flight, fila limitada e prioridade (faixa atual > próxima > pedidos > background), promoção de tarefas e cancelamento seguro.
- Modos Offline/Híbrido/Online explícitos; Offline não pode chamar rede nem compartilhar job com modo de rede.
- Cache persistente com proveniência, revisão da letra, ID exato da gravação, versão de engine/modelo e expiração.
- Feed de status por faixa; trabalho em background sem bloquear reprodução.
- Status: parcial/incompleto no Android; auditar componentes existentes antes de implementar.

### AI-07 — Identidade de gravação e matching
- Fingerprint SHA-256 do áudio local como identidade exata; fingerprint de arranjo/chroma/DTW apenas para descoberta de candidatos.
- Correspondência aproximada nunca autoriza aplicar cues; requer ID de fonte exato, letra/revisão exata, timeline válida e aceite humano.
- Status: auditar Android; gap provável.

### AI-08 — Integração de produto
- Integrar em Ao Vivo, Próxima Música e Pedidos sem interromper música atual.
- Controles IA no workspace novo e no shell DeX; remoto pode preparar/consultar estado, com autorização e acknowledgements.
- Preservar layouts Android, Principal/Equipe como referências de comportamento e apenas layout Windows novo como referência visual.
- Status: parcial; exige auditoria de cada fluxo.

### AI-09 — Testes e aceite
- Unitários determinísticos; instrumentados; emulador secondary-display; testes de concorrência, cancelamento, crash/restart, SAF, rede e offline.
- Homologação em Moto G32, Redmi Note 13, Moto G9 Play, Moto G7 Play e Samsung antigo, com CPU/RAM/bateria/latência e áudio autorizado.
- Testes acústicos com duas anotações independentes e adjudicação; teste físico DeX USB-C/HDMI, mouse/teclado, hotplug e multi-display.
- Não conceder pontos por commits, testes sintéticos ou CI sem critérios oficiais.

## Ordem operacional sugerida

1. Fechar SYNC-J23 / PR #145 com CI completa e revisão.
2. Implementar AI-02 corpus/consentimento/hashes SAF.
3. Implementar AI-03 runtime seguro de modelos/engine.
4. Prototipar AI-04/AI-05 (whisper.cpp + CTC/ONNX) com modelos opcionais e benchmarks.
5. Implementar AI-06 coordinator/cache/modes/status feed.
6. Fechar AI-07 matching/fingerprint e AI-08 integração em todas as superfícies.
7. Realizar AI-09 aceite acústico e físico.

## Regra de atualização

Após cada commit Windows em Principal ou Equipe, comparar os diffs com este roadmap e a matriz WINDOWS_TO_DEX_PARITY_MATRIX.md. Acrescentar gap e próxima tarefa antes de implementar; atualizar estado após CI. Não afirmar equivalência funcional até os testes do Android passarem.



## Status de execução — AI-01/02/03 (08/12/2026)

- AI-01 / SYNC-J23 PR #145: CI #914 SUCCESS, 379 unitários +126 instrumentados =505/505, APK 18.060.679 bytes, SHA-256 d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475. Foundation validada; integração acústica ainda não.
- AI-02 / PR #146: latest HEAD 769dbdc199489c1b448210261c673c4cdd587484; run #918/48096935178 IN_PROGRESS. Run #916 anterior falhou em um teste de token com hífen; correção adicionou validação do espaço produzido pela normalização. Aguardar #918.
- AI-03 / PR #147: latest HEAD 3381e6460bad1dd51f408434c7931068cb11ac46; run #919/48096942789 IN_PROGRESS. Foundation de leases/path guard/promoção/rollback ainda não validada.
- Run #915 valida SHA antigo do PR #146 e não substitui #918; run #917 valida SHA antigo do PR #147 e não substitui #919.
- Progresso funcional oficial continua 62,25%; não atribuir pontos até integração e aceite ponderado.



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
