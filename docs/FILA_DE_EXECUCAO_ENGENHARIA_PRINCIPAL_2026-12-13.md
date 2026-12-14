## 14/12/2026 — Lote de engenharia completo: perfis validados e preparação antecipada

- #4049 terminal SUCCESS 7/7, [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49205575209), SHA f6306d7ee72eb271a80239e53712b1c35d956ce0; artefatos não expirados x64 16715045918, portable 16715075826, installer 16714359184, checkpoint 16714732116. Binding físico integrado; diagnóstico unsigned não é aceite musical.
- Ordem explícita do usuário: lotes completos, não sublotes; integrar candidatos encadeados e5f9e505992b9bc3b8646f01983874c515a89d57 + f4ab6721d16a376c26629f9455422fefa0f1ed26 em um único lote de código, substituindo o plano de dois builds. Diff total 3 paths, bases idênticas ao HEAD 39ebfd1947062ec26c84498f255ed9c54cefba87; reaplicar blobs finais, preservar documentos e gates. Sem layout/sidebar, main/Equipe/Android/APK/DeX. Revisão estática, compilação local não disponível (dotnet ausente; git público sem DNS no container). CI necessário.
- Marco ORIGINAL 5/9; 6/9 é primeiro alinhamento acústico real PT-BR autorizado, 7/9 holdout, 8/9 hardware físico i5/Xeon, 9/9 Principal/Holyrics. Não confundir número de jobs com progresso musical. Usuário quer iniciar testes reais. Retomar corpus e harness existentes, não criar novas fases ou substituir áudio real por fixtures.
- Skills Superpowers dispatching-parallel-agents, executing-plans e verification-before-completion lidas; não há ferramenta de despacho de subagentes nesta sessão. GitHub Actions confirmado como executor real. Busca plugins Codex/VM: GitHub e Superpowers instalados; não há executor Windows remoto gratuito confirmado. Railway anteriormente bloqueado por quota, Replit/Deepnote não substituem WPF e hardware. Sem cobrança extra. Janela noturna não ativada.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "f6306d7ee72eb271a80239e53712b1c35d956ce0",
  "run": {
    "id": 49205575209,
    "number": 4049,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "f6306d7ee72eb271a80239e53712b1c35d956ce0",
    "run_id": 49205575209,
    "number": 4049
  },
  "objective": "Lote completo: identidade de gravação dos perfis validados e persistência de preparação antecipada.",
  "cause": "Após await de Holyrics, perfil local pode escrever cues de outra faixa; perfil online não revalida objeto; persistência ignorada; prefetch perde resultados fora da sessão.",
  "existing_assets": [
    "TryPersistCurrentCues",
    "PersistGeminiCandidate",
    "TryApplyValidatedYouTubeProfileAsync",
    "PrepareLocalAudioProfileAsync",
    "RunGeminiPrefetchAsync"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs",
    "src/Lyravoxen.Desktop/MainWindow.xaml.cs",
    "tests/gemini_auto_sync_toggle_contract_tests.py"
  ],
  "tests": [
    {
      "name": "CI #4049",
      "action": "reuse",
      "reason": "7/7 e artefatos conferidos",
      "evidence": "49205575209"
    },
    {
      "name": "Regressões de identidade e persistência",
      "action": "targeted",
      "reason": "Testes de contrato existentes ampliados para revalidação após await, histórico sem duplicatas, falha de gravação e isolamento da timeline",
      "evidence": "tests/gemini_auto_sync_toggle_contract_tests.py"
    },
    {
      "name": "CI existente",
      "action": "ci-integration",
      "reason": "Lote coeso com novo SHA, manter todos gates",
      "evidence": "Windows build"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## 14/12/2026 — Segundo candidato pré-registrado: histórico durável da preparação antecipada

- Candidato f4ab6721d16a376c26629f9455422fefa0f1ed26, parent e5f9e505992b9bc3b8646f01983874c515a89d57, árvore 8e1466754ea10f99a5170df88a074d079ca1f413. Três paths: src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs, src/Lyravoxen.Desktop/MainWindow.xaml.cs, tests/gemini_auto_sync_toggle_contract_tests.py. RunGeminiPrefetchAsync antes só guardava resultado no cache de sessão. Agora verifica relevância/opt-in e gravação exata depois do await, publica Saving, arquiva via PersistGeminiCandidate já existente e informa NeedsReview ou Failed conforme retorno real. Nenhuma alteração de timeline, biblioteca, projeção ou confiança; nunca Ready no background. Histórico compartilhado deduplica candidato reutilizado pela identidade de geração (PlaybackVideoId no dicionário, CreatedUtc, SungVideoId, Model, State). Teste textual atualizado preservando isolamento e exigindo guardas de identidade, estado de gravação e dedup. Diff revisado; NÃO publicado ou compilado; ainda não é cache persistente reutilizável nem sincronismo de conta.
- Ordem estrita: #4049 terminal SUCCESS 7/7 e artefatos -> candidato e5f9e50 (perfil exato local/YouTube) com preflight e CI próprio -> se verde e paths intactos, reaplicar apenas os três blobs deste candidato preservando docs, novo preflight e lease. Não pular gate, não reaplicar sobre divergência, corrigir falha real primeiro. Próximo lote além destes ainda não autorizado para promoção automática. 5/9.
- #4049 observado in_progress: quatro jobs de testes verdes e build na etapa Build. Sem CI repetida, sem agente externo em execução comprovada, sem agendamento noturno, sem custo adicional.

## 14/12/2026 — #4049 publicado, fila de perfis exatos preparada

- #4048 SUCCESS terminal 7/7 e quatro artefatos, ver registro imediatamente abaixo. Candidato acústico anterior f306c82 integrado por reaplicação exata dos dois blobs em f6306d7ee72eb271a80239e53712b1c35d956ce0, [#4049](https://github.com/jabesguitar/Lyravoxen/actions/runs/49205575209), observado in_progress/pendente; jobs Remote Control and public form (Playwright)=success; Sync engine tests (windows-latest)=success; Sync engine tests (ubuntu-24.04)=success; cloud-worker-tests=success; build=in_progress. Corrige session_source_binding_incomplete sem liberar projeção de diagnóstico unsigned. Não repetir #4048. 
- Próximo candidato e5f9e505992b9bc3b8646f01983874c515a89d57, parent f6306d7ee72eb271a80239e53712b1c35d956ce0, diff 2 paths: src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs e tests/gemini_auto_sync_toggle_contract_tests.py. Causa comprovada no código: PrepareLocalAudioProfileAsync verifica referência ativa antes de await EnsureHolyricsWordSlidesAsync, mas pode inserir exactCues na faixa diferente depois da espera; caminho YouTube verifica VideoId/token, mas não objeto após consulta ou espera; ambos ignoram retorno de persistência. Revalidação de referência/token, uso de TryPersistCurrentCues com mensagem de falha verdadeira; teste textual de regressão. Não mexe no motor Holyrics, timeline, layout, contratos de confiança. Revisão estática; não compilado localmente. Git objeto criado, NÃO promovido. Só aplicar após #4049 terminal SUCCESS, 7/7 e quatro artefatos, sem CI ativa, diff/lease e pré-voo. Se falhar, corrigir causa real primeiro. Não elevar 5/9.
- Bot GitHub existente: job problem-solver-checkpoint (Actions) escreve diagnóstico, artefato e issue; não é agente de implementação. Histórico de fila #168 documenta HTTP 403 do GITHUB_TOKEN ao tentar atualizar branch mesmo com gates verdes; job removido. Workflow windows-build.yml já tem workflow_dispatch na branch main e Principal; não alterar main, não restaurar auto-push que falhou. Docs oficiais https://docs.github.com/en/actions/concepts/security/github_token confirmam exceção de dispatch a eventos suprimidos, mas não resolvem 403 de escrita. Consulta assignees pelo conector recusada (endpoint indisponível); não inventar Copilot conectado. https://docs.github.com/en/copilot/concepts/agent-capabilities/agent-powered-workflows-and-operations/about-automations e https://docs.github.com/en/copilot/concepts/agent-capabilities/about-agents/about-third-party-coding-agents confirmam consumo AI Credits + Actions; sem verificação de cota/zero cobrança, não iniciar. Nenhuma nova cobrança ou credencial. Automação ChatGPT anterior pausada; janela 01h40–10h40 ainda não programada.
- Ordem: maximizar ações concretas e qualidade, continuar preparando lotes independentes durante CI, não declarar 24 execuções efetivas sem recibos de agente. Exclusivamente Principal, um escritor, memória registrada; 5/9 musical.
 
## 14/12/2026 — Meta noturna de 24 execuções, sem ativação antecipada

- Ordem do usuário: ampliar a meta de 10 para 24 execuções úteis entre 01h40 e 10h40 BRT, custo adicional zero. Não ativar agora; monitor anterior verificado pausado. Distinguir meta e capacidade real: automação ChatGPT oferece no máximo uma execução por hora (10 horários inclusivos); não criar tarefas sobrepostas para contornar limite nem confundir operações/jobs com 24 disparos de agentes. O executor de código independente ainda não está confirmado.
- GitHub Actions já executa jobs e reporter de diagnóstico por build. O reporter existente não corrige código nem promove candidatos. Docs oficiais: https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onschedule (cron mínimo 5 minutos, workflow agendado roda no branch padrão) e https://docs.github.com/en/actions/how-tos/troubleshoot-workflows (atrasos e possíveis descartes). Branch padrão main está protegida pela ordem do usuário; não alterá-la nem habilitar PAT/segredos/billing para criar agendamento. Uma rota de eventos/runner externo só pode ser anunciada operacional após autorização de escopo e execução real verificada. Não prometer 24 execuções nem atividade contínua antes disso.
- #4048 run 49204494151: in_progress; quatro jobs de testes SUCCESS, build na etapa Build Windows installer (dotnet publish já ultrapassado), FlaUI/triagem terminal e artefatos ainda pendentes. Não publicar código concorrente. Candidato acústico f306c82b9437e0820727f98e767c64d1287a07f8 revisado novamente: os blobs base de MainWindow.AiStudioWorkspace.cs (466aedf05f43755c24b6c46385bc64d085140332) e tests/ai_sync_ui_trust_boundary.py (032be71cca939ededca038e69b5b18262b5a58af) coincidem exatamente com HEAD b7fb469122443ba5bfd2a5047e7b0d4e26f7c8c0. Candidato ainda não publicado; promover após #4048 SUCCESS 7/7, artefatos e novo preflight/lease.
- Auditoria independente: HolyricsWordSlideBuilder gera páginas por palavra com até 6 palavras, sem antecedência de 1 s no relógio de destaque, enquanto CueTimeline usa blocos 1–10 e lead 1 s. Próximo lote deve reconciliar texto da página com tempos validados sem estimar linhas internas ou comprometer destaque, seek e identidade. BackupService aceita entradas arbitrárias dentro da raiz na restauração; candidata a correção por allowlist e proteção de caminhos/reparse points, ainda sem implementação publicada. Não confundir auditoria estática com aceite musical. 5/9.
 
## RETOMADA — #4046 / motor híbrido

- Último código publicado b443c3cb171e5f7e1ad7dfa926bca52b79cea20d, [#4046](https://github.com/jabesguitar/Lyravoxen/actions/runs/49200505653) in_progress, conclusão pendente. Último verde confirmado #4045 (49199200283, e7751ac4fd305312c1b4271d721192bf99d7cd5f) 7/7 e artefatos conferidos. #4046 espelho IA tipado; nenhuma alteração XAML. Não alegar que a rota acústica já está ativa em links.
- Auditoria adicional do código: MainWindow.AiStudioWorkspace.cs linhas 801–851 usa VocalPlaybackIncrementalSessionOrchestrator e gera evidência UNSIGNED; LocalAudioFingerprintService.ExtractTemporalChromaFrames já existe; AcousticAnchorCandidateProducer.ProduceFromAudioFilesWithCancellation já existe; VocalToInstrumentalAnchorMapper retorna MappedForReview/Blocked, CanApplyAutomatically=false, exige trust provider. Portanto, preservar contratos; próximo passo não é inventar outro motor: mapear entradas autorizadas de áudio e ativação de evidência independente, estabelecer confiança legítima e medir contra corpus autorizado. Cache/links sem áudio não provam versão ou tempos. Revisar logs #4046 antes de avançar; se verde, trabalhar nessa conexão e no benchmark, não repetir #4045. Se falhar, corrigir somente causa comprovada. Estúdio IA tem chat/anexos, ComfyUI e fila existentes; recursos criativos não são parte da cadeia de prova de sincronismo. Reutilizar antes de ampliar. PC fraco/forte e futuro DeX, sem alteração de DeX agora, sem billing.

## CHECKPOINT — #4045 verde; motor híbrido e espelho IA

- #4045 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49199200283) SUCCESS 7/7, código e7751ac4fd305312c1b4271d721192bf99d7cd5f, artefatos não expirados: x64 16711514786, portable 16712041926, installer 16711368400, checkpoint 16712086726. A fila antecipada Gemini foi integrada e passou em CI; não prova latência/acústica real. HEAD documental 1c6b37ca7d74ceb2d193650a2b6852ad704fd5cc. Candidato e80499590101b39e5f7179a2c658f82d4e53e8d0, sete paths revisados estaticamente, testes C# novos ainda não executados localmente; CI necessário. Espelho IA usa estados tipados da preparação, prioridades Ao Vivo > Próxima Música > Pedidos, separação descoberta/alinhamento e terminal/cancelamento. Mantém XAML, logo, botões e layout; barra indeterminada, sem percentual fictício.
- Ordem explícita do usuário: Gemini é especialista opcional, não motor principal; reconhecer composição e versão a partir de link, título, intérprete, compositor, melodia, harmonia, ritmo e referência fonética/vocal; instrumental sem voz, versões/covers, 12 tons, cortes, repetição, andamentos distintos; automatizar três entradas, sem exigir marcação manual, mostrar estado real no botão IA existente; antecipação de 1s, grupos 1–10 linhas. Projeção abstém em evidência ambígua, não inventa letra ou tempos. Preservar suporte a PC fraco/forte, preparar arquitetura portável para DeX futuro sem editar DeX agora. Plus para desenvolvimento, não licença API OpenAI embutida. Sem cobrança adicional ou downloads de IA offline não autorizados.
- Arquitetura escolhida: reutilizar AiPreparationCoordinator, AutonomousAlignmentOrchestrator, TechnologyEngineRegistry, HardwareCapabilityService, ChromaSubsequenceAligner, TempoWarpedChromaSubsequenceMatcher, PlaybackReferenceAlignmentService, VocalToInstrumentalAnchorMapper e política de consenso/trust. Hoje rota de links ainda dependente de Gemini para alinhamento antecipado; rota acústica existente diagnóstica/shadow, falta entrada de áudio autorizada, composição confiável de providers e evidência independente real. Não duplicar mapper nem contornar trust. Próxima tarefa: inventariar caminho autorizado para áudio local/referência, integrar evidência comparativa e cache por composição/gravação/revisão sob contrato existente; medir latência primeira letra e tempo total, cobertura, precisão de identidade, P50/P95, drift e falsos positivos. Meta de resposta em segundos é alvo a medir, não garantia.
- Pesquisa atual: Chromaprint https://github.com/acoustid/chromaprint (quase idênticos, não cover); MusicBrainz https://musicbrainz.org/doc/MusicBrainz_API (identidade obra/gravação/compositor, respeitar cota e licença); Essentia https://essentia.upf.edu/tutorial_similarity_cover.html (referência OTI/HPCP/local alignment; verificar licença antes de integração); Turbo-Lyrics https://github.com/LoggeL/turbo-lyrics e mVocalToolkit https://github.com/Megageorgio/mVocalToolkit (voz cantada, validar PT-BR/independência); ONNX Runtime https://onnxruntime.ai/docs/tutorials/mobile/ e XNNPACK https://onnxruntime.ai/docs/execution-providers/Xnnpack-ExecutionProvider.html (candidatos portáveis, quantização/benchmarks). Somente candidatos, sem novas dependências/downloads.
- Estúdio IA separado da projeção: reusar LocalChatRuntimeService e anexos/histórico, ComfyUiLocalService/JobStore; chat/arquivos primeiro, imagem/edição depois, vídeo e música criativa, agentes com sandbox e consentimento. llama.cpp https://github.com/ggml-org/llama.cpp (CPU/ARM Android); ComfyUI https://github.com/Comfy-Org/ComfyUI (workflows); ACE-Step https://github.com/ACE-Music/ACE-Step (música original; licença dos pesos à parte). Perfis de hardware, não incluir modelos pesados obrigatórios, priorizar projeção; CPU sem AVX2 usa apenas runtimes compatíveis comprovados; GPU forte habilita opcionalmente tarefas pesadas. Perfis ARM/DeX projetados, não portados. Sem gerar voz ou melodia como suposta evidência da música real. ChatGPT Plus não cobre API automaticamente (https://help.openai.com/en/articles/9039756-managing-billing-for-chatgpt-and-the-api-platform). Superpowers consultado; sem executor de subagentes confirmado. Não prometer processamento em background fora de CI.
- Marco 5/9 permanece. Exclusivamente Principal; main/Equipe/Android/APK/DeX intocados. Não reexecutar builds verdes nem cancelar CI. Registrar próximo run e retomar pelos gates.

## RETOMADA IMEDIATA — #4045 em execução

- Último código publicado: e7751ac4fd305312c1b4271d721192bf99d7cd5f, branch exclusiva `feature/ai-sync-original-left`. [Run #4045](https://github.com/jabesguitar/Lyravoxen/actions/runs/49199200283), observado in_progress; resultado e artefatos ainda não confirmados. Último verde confirmado #4044, SHA b8fb4f1270403e6c51e562cf51930265143ca21f, 7/7. #4042 e #4043 também verdes 7/7.
- #4045 incorpora o candidato de alinhamento antecipado 99d7b2820797c83e239a21aeea26ba1686908c59 com nove paths de código/testes exatos sobre memória prévia 940fc1b84b6465c7eac99a09b93be9b7335a3ce2. Uma fila serial, três entradas; testes de dedup, prioridade e identidade, sem layout novo. Não declarar testes novos aprovados antes do run terminal.
- Ordem de retomada: consultar #4045 e todos os jobs, conferir artefatos e SHA; se falhar investigar log e corrigir causa específica; se verde verificar gaps reais de antecipação 1s, grupos 1–10 e repetição/ocorrências, planejar validação com gravações autorizadas; não repetir #4042–44. O teste de áudio real continua pendente (5/9). Não depender de automação indisponível nem prometer agentes não executados. Não ativar billing. Preservar todas as outras branches e interfaces.

## CHECKPOINT — #4044 verde / fila R5 de alinhamento compartilhado

- #4043 SUCCESS 7/7 (49197106688); #4044 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49197897615) SUCCESS terminal 7/7, código b8fb4f1270403e6c51e562cf51930265143ca21f; artefatos observados x64 16711730389, portable 16710763319, installer 16711452834, checkpoint 16710879300. Cache schema 3 preserva origem e flags/revisão; regressões passaram. Não declarar aceite acústico por CI.
- Próximo candidato revisado 99d7b2820797c83e239a21aeea26ba1686908c59, parent b8fb4f1270403e6c51e562cf51930265143ca21f, [pré-registro #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7685636266): prepara Gemini nas três entradas, estágio serial único, prioridade Ao Vivo > próxima > pedidos, chave exata por gravação/letra/evidência, dedup/cache em sessão, preempção, cancelamento com ownership, limite 20 prefetch por sessão, bloqueio offline/opt-in, pausa automática em 403/429. Background não altera timeline/biblioteca. Filtro de referência vocal rejeita playback e próprio ID. Mudança de label e ajuda, sem XAML/layout. Testes escritos e revisão estática; execução .NET local indisponível, CI necessário. API usa chave existente; gratuidade do projeto não garantida; não ativar billing/contratar serviço.
- Promover somente após conferir lease e diff de 9 paths. Após CI do lote, verificar resultados e artefatos antes de qualquer novo push; se falhar, corrigir apenas causa evidenciada. Se verde, priorizar aceite real e avaliar lacunas de latência/antecipação 1s, agrupamento 1–10, preservação de repetições. Marco 5/9 permanece por falta de áudio autorizado/medição real. Main/Equipe/Android/APK/DeX intocados. Sem executor de subagentes disponível; GitHub Actions executa jobs reais, não simular agentes. Automação consultada retornou 404; não depender dela.

## CHECKPOINT — #4043 e fila de identidade/revisão

- #4042 código 08e2b5d99b0833245fac10cb27d07129ab27e248 SUCCESS 7/7; artefatos x64 16710845278, portable 16710346742, instalador 16711005091. #4043 código 36aa8d65b845220ca42dd0e1b1bf803877889dd9, [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49197106688): completed, conclusão success, jobs cloud-worker-tests: success; Remote Control and public form (Playwright): success; Sync engine tests (ubuntu-24.04): success; Sync engine tests (windows-latest): success; build: success; Desktop UI smoke test (Principal / FlaUI): success; Problem-solver checkpoint and failure triage (Principal): success. Artefatos observados: Lyravoxen-Principal-Installer-Windows-x64 16711515696; Lyravoxen-Principal-Windows-x64 16711196302; Lyravoxen-Principal-CI-Checkpoint 16711082909; Lyravoxen-Principal-Windows-x64-portable 16710319352.
- #4043 integra candidato de isolamento de faixa previamente registrado (26f2a2b): try/catch abrange descoberta, guardas de operação/faixa/token, descarte de obsoletos antes da persistência, rechecagem do dispatch e limpeza. Mudanças exclusivamente MainWindow.xaml.cs e gemini_auto_sync_toggle_contract_tests.py. Não declarar aceite físico por CI.
- Candidato seguinte be408d1ab78c9fdceb95e91f56557562926c6f3b, parent 36aa8d65b845220ca42dd0e1b1bf803877889dd9, [issue #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7685431680): preserva SourceVideoId e todos os campos do LyricCue no coordenador/cache; schema 3 explícito invalida caches antigos, sem apagar biblioteca; não promove NeedsReview; testes roundtrip e fronteira. Diff 7 arquivos revisado estaticamente; sem .NET local. Gate anterior confirmado, lote apto à publicação após lease e revisão de paths.
- Auditoria da automação: consulta 404, não afirmar execução; usuário não quer depender de automação noturna. Superpowers skills de verificação, revisão e colaboração consultadas; Context7 acessível, busca System.Text.Json não retornou docs Microsoft exatas. Nenhum executor de subagentes foi encontrado nesta sessão. Não simular agentes. Trabalhar com conector e CI reais, sem custos extras.
- Próxima prioridade de produto, após este lote: alinhar antecipadamente em Próxima Música/Pedidos usando GeminiLyricsService existente e um único estágio de preparação compartilhada. Hoje ambos usam descoberta de letras e disparam alinhamento Gemini ao entrar no Ao Vivo. Não confundir descoberta com alinhamento. Reusar chave/opt-in existentes somente dentro de condições gratuitas verificáveis; respeitar modo offline, não disparar repetidamente por refresh, preservar faixa atual e tempos aprovados. Candidatos de referência vocal local devem passar pelo filtro YouTubeSungReferencePolicy e não reutilizar playback/mesmo VideoId. Validar caso de referência errada, mudança de faixa, chave/cota indisponível, deduplicação e revisão. Não duplicar engine. Implementação maior ainda não validada.
- Marco 5/9 inalterado; CI não comprova áudio real. Preservar Principal, main/Equipe/Android/APK/DeX intocados. Não contratar serviço pago nem cancelar builds. Próximo lote deve ser publicado somente com CI anterior verde e parent validado.

## CHECKPOINT — #4042 aprovada / promoção do lote R5 de isolamento

- Branch exclusiva feature/ai-sync-original-left. SHA de código 08e2b5d99b0833245fac10cb27d07129ab27e248; [#4042](https://github.com/jabesguitar/Lyravoxen/actions/runs/49195704245) SUCCESS terminal 7/7: Playwright, Cloud Worker, Sync Ubuntu/Windows, Build, FlaUI, checkpoint. Artefatos conferidos e não expirados: x64 16710845278, Portable 16710346742, instalador 16711005091, checkpoint 16711110306. Consenso por ocorrência confirmado nos testes existentes; não equivale a sincronismo físico.
- HEAD documental observado 16105bc0c435bfd9e6b108a26dd9e453f475e860; comparação com o SHA verde confirma somente quatro arquivos Markdown modificados. Candidato pré-registrado 26f2a2b16128e2592cf0ff4f0eb05c78ed1adb69, parent 08e2b5d99b0833245fac10cb27d07129ab27e248, diff exclusivamente MainWindow.xaml.cs e gemini_auto_sync_toggle_contract_tests.py. Reaplicar os blobs exatos sobre HEAD atual, com lease, preservando memória. Nenhuma promoção feita neste registro prévio.
- Usuário reafirma não depender de automação noturna, continuar sem comandos repetidos e preparar o próximo lote durante CI. Tentativa de consultar automação retornou erro 404; não presumir que esteja executando. Não criar outra automação concorrente. Executor de subagentes ainda não confirmado. Um escritor, sem serviços pagos, sem cancelar runs, sem main/Equipe/Android/APK/DeX.
- Próxima auditoria: caminho de Próxima Música/Pedidos e reutilização real de preparação de playback sem projetar faixa errada. Preservar 5/9 até evidência acústica autorizada. Registrar cada SHA, run e bloqueio para retomada.

## CHECKPOINT — #4042 e próximo lote pré-registrado — 13/12/2026 BRT

- #4041 / código `1ec764ef70303beb691e03c25b6ccee6b4c7bec1`: SUCCESS 7/7; artefatos x64 16710415065, portable 16709777050, installer 16710181724. R4 gate automatizado fechado; não repetir o mesmo teste manualmente.
- #4042 / código `08e2b5d99b0833245fac10cb27d07129ab27e248` / [run 49195704245](https://github.com/jabesguitar/Lyravoxen/actions/runs/49195704245): in_progress, conclusão pendente. Jobs observados: Remote Control and public form (Playwright): success; cloud-worker-tests: success; Sync engine tests (ubuntu-24.04): success; Sync engine tests (windows-latest): success; build: in_progress. R5 corrige consenso de linhas Gemini: referência ordenada 1:1, sem reutilização de ocorrência, cobertura integral das linhas esperadas para Pronta, tolerância máxima de 1,5s, validação finita e regressões no OfflineTests existente. T2 Revisar e preservação de cues aprovados inalterados. Não declarar aceite real por CI.
- Próximo lote já preparado: `26f2a2b16128e2592cf0ff4f0eb05c78ed1adb69` (parent `08e2b5d99b0833245fac10cb27d07129ab27e248`), [registro na issue #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7685169435). Corrige falhas/cancelamento antes do try no evento Gemini Ao Vivo e resultados obsoletos após awaits; revalida disparo automático, mantém modo manual e UI. Diff conferido: exclusivamente MainWindow.xaml.cs e gemini_auto_sync_toggle_contract_tests.py. Candidato não promovido nem compilado.
- Promoção: após #4042 terminal SUCCESS 7/7 e artefatos verificados, conferir HEAD atual, ausência de CI ativa e diff exclusivamente documental desde `08e2b5d99b0833245fac10cb27d07129ab27e248`; registrar pré-voo V2 com evidência real em docs antes do código. Reaplicar somente os dois blobs do candidato sobre HEAD atual com lease, sem sobrescrever documentos, e disparar um único workflow. Se falhar #4042 ou divergir código, parar a promoção e diagnosticar; não cancelar runs, não retestar sem justificativa.
- Usuário reafirma continuidade sem novos comandos, preparar fila enquanto CI roda e registrar todos os resultados para nova conversa. Sem automação de promoção por evento confirmada; GITHUB_TOKEN anteriormente retornou 403. Não afirmar execução futura instantânea. Manter um escritor, sem custo adicional, sem main/Equipe/Android/APK/DeX. Marco histórico 5/9 preservado; próxima evidência real precisa de referência vocal e instrumental autorizadas.

## CHECKPOINT OPERACIONAL — #4041 aprovado / fila contínua R5–R6

- [Windows build #4041](https://github.com/jabesguitar/Lyravoxen/actions/runs/49194636495), SHA `1ec764ef70303beb691e03c25b6ccee6b4c7bec1`: terminal SUCCESS, 7/7 jobs (Sync Windows/Ubuntu, Playwright, Worker, Build, FlaUI, checkpoint). R4 automatizado aprovado; aceite físico ainda pendente. Artefatos conferidos: x64 16710415065, portable 16709777050, instalador 16710181724, checkpoint 16710157069 (não expirados na consulta).
- Ordem expressa do usuário: preparar/pré-registrar próximo lote enquanto CI atual roda, sem cancelar builds nem pedir novo comando; preservar todos os SHAs/runs/resultados na memória para retomada. Reutilizar issue #168, fila existente, um escritor, lease e avanço condicional ao CI verde. Não reativar avanço via GITHUB_TOKEN que falhou 403, nem criar infraestrutura paga. Sem executor contínuo confirmado nesta conversa; fila preparada não equivale a avanço automático sem agente/ação executora.
- R5 primeiro: corrigir concordância Gemini por ocorrência ordenada 1:1; não aprovar candidato incompleto, inválido ou com desvio acima de 1,5 s. Manter política provisória Revisar T2 e não substituir tempos aprovados. Reutilizar política existente, testes OfflineTests, sem novo motor.
- R5 sequência: auditar cancelamento/obsolescência do Ao Vivo e integração real Próxima Música/Pedidos; preparar somente alterações comprovadas em lote separado, condicionado ao resultado R5. R6: gate integrado e Portable; teste real autorizado não é CI. Não inventar lote nem aumentar 5/9.
- Nenhuma alteração em main, Equipe, Android/APK/DeX; sem custo adicional. Pré-voo abaixo é registro anterior à implementação. Histórico preservado.

# Fila de execução de engenharia — Principal — 13/12/2026

Branch exclusiva: `feature/ai-sync-original-left`. Fonte de verdade: este repositório.
Proibido alterar `main`, Equipe, Android/APK/DeX.

## Regra de execução
O workflow `Windows build` dispara automaticamente em cada push de código desta branch. O workflow serializa execuções e mantém somente um run pendente; portanto, não empilhar commits de código enquanto um build está ativo. Concluir a validação atual, registrar seus artefatos e só então enviar o próximo lote de código. Cada run concluído permanece no histórico do GitHub Actions.

## Fila pré-registrada

| Lote | Escopo | Estado |
|---|---|---|
| R1 | Refresh sem mudança e cache de cartões de pedidos por ID, incluindo limpeza de pedidos removidos | Código enviado; validação do run 49155774269 em andamento para SHA anterior; correção posterior no SHA 8e431e6 |
| R2 | Testes de contrato do cache por ID, conteúdo, remoção, janela vazia e integração CI; ampliar smoke visual WPF | Pré-registrado; script e etapa CI já incluídos |
| R3 | Auditoria e correção da navegação Principal, botões laterais, área superior e posicionamento da logo, com comparação contra baseline aprovada | Pré-registrado |
| R4 | Auditoria funcional do Estúdio IA: módulos reais, progressos/cancelamento, engines disponíveis e alternativas locais gratuitas | Pré-registrado |
| R5 | Preparação musical, fluxo Ao Vivo, revisão fail-closed e verificação de transferência de referência vocal para playback | Pré-registrado; não declarar alinhamento acústico aprovado sem gravação autorizada |
| R6 | Regressão integrada, build Windows, portable ZIP, instalador, inventário de artefatos e roteiro manual | Gate para devolver a versão ao usuário |

## Compilações preservadas
- Run 49154260016: SUCCESS, artefatos publicados.
- Run 49154506415: SUCCESS, artefatos publicados.
- Run 49155774269: validação do commit `ff4837d`; estado IN_PROGRESS no último acompanhamento. Esse SHA contém uma edição intermediária defeituosa de extração do método; a correção foi enviada em `65f243e` e limpeza adicional em `8e431e6`. Não distribuir o artefato desse run como build válido.
- Commit atual do código corrigido do cache: `8e431e6f94810efbf74eac35b410e0254c8e5060`.
- Teste de contrato: `tests/requests_card_reuse_tests.py`, executado no job `cloud-worker-tests` por etapa adicionada a `.github/workflows/windows-build.yml`.

## Critérios de liberação para testes manuais
1. CI Windows, Ubuntu, Worker, Playwright e smoke visual Principal em SUCCESS no SHA corrigido.
2. Artefatos Windows x64, portable e instalador presentes e IDs registrados.
3. Teste de contrato e C# lint aprovados.
4. Roteiro de teste de Pedidos cobrindo refresh repetido, mudança de um pedido, expansão, foco, rolagem, remoção e fila vazia.
5. Testes manuais de credenciais Gemini/YouTube e persistência continuam necessários.
6. Teste manual acústico com gravação autorizada é separado; CI não prova precisão musical.


## Sequência T1–T4 e fila automatizada

- **T1 — Ao Vivo / IA / progresso / chave / instalador:** implementação de UI e credenciais já está no histórico de builds #4018/#4019; falta validação manual com chave real no computador do usuário.
- **T2 — confiança, fontes independentes, preservação de tempos e controle desligável:** política de revisão já existe; este lote acrescenta a opção persistente de desligar a execução automática, mantendo a sincronização manual disponível.
- **T3 — Próxima Música / Pedidos / YouTube Data API oficial / análise dos vídeos:** integrações principais já estão presentes no código; validação operacional de ponta a ponta continua pendente.
- **T4 — legendas, comparação de motores/voz, âncoras, transposição e cortes:** SRT/VTT, comparação de timelines, segmentação por ocorrência e busca cromática nas 12 transposições estão presentes. A separação explícita de backing vocal por camada ainda precisa de verificação/integração; não declarar T4 totalmente aceito antes disso.
- **Fila GitHub:** issue [#168](https://github.com/jabesguitar/Lyravoxen/issues/168) contém os SHAs pré-registrados T2 → R3 → T4. O avanço automático por `GITHUB_TOKEN` foi tentado, mas o GitHub bloqueou a atualização da branch com HTTP 403 (`Resource not accessible by integration`), apesar dos gates de produto passarem. O job foi removido para não transformar a fila em uma falha artificial; a branch será avançada pelo conector GitHub após cada run validado, e cada push dispara a próxima compilação. A fila permanece com parent SHA verificado e termina após T4.


## Lote T4 — camada backing, âncoras, transposição e cortes

- O Estúdio IA permite selecionar a camada vocal `lead`, `backing` ou `adlib`, passada ao parser CTC e gravada em `WordCue.Layer` e `TurboLyricsOccurrenceCue.Layer`.
- O construtor de segmentos exige uma camada por sessão e incorpora a camada em `SectionId`/`OccurrenceId`; mistura de lead/backing na mesma sessão é bloqueada para não criar âncoras ambíguas. Cada stem isolado pode ser alinhado separadamente contra o mesmo playback.
- Testes C# cobrem identidade distinta para backing, rejeição de camadas misturadas e todas as 12 transposições cromáticas.
- SRT/VTT já é aceito pelo importador do Estúdio IA; a comparação de engines e vocal→playback já existe em modo diagnóstico/NeedsReview. O lote adiciona identidade explícita de camada ao fluxo de âncoras.
- O corte por seção/estrofe já é construído por `VocalReferenceSegmentBuilder`; os segmentos continuam monotônicos e sem sobreposição dentro de cada camada.
- Limite: não promove cues automaticamente e não valida sincronização acústica real. O gate manual exigirá stems autorizados de voz principal e backing, instrumental correspondente e revisão humana dos tempos.


## R4 — restauração da navegação e identidade visual Principal
- Commit de engenharia: `f5b150b6466f11e917ed2437b87410f1cd551436` (filho do T4 com compatibilidade de IDs preservada).
- A aba lateral Assistente IA agora inicializa o workspace sob demanda ao ser selecionada; o título recebe AutomationId para smoke test. Isso corrige o caminho em que a aba podia abrir vazia.
- A navegação reserva uma faixa inferior de 52 px para identidade visual; o logotipo original foi alinhado ao botão de tema, o playback bar foi elevado e o status de progresso Gemini ficou compacto. O arquivo do logotipo não foi substituído.
- FlaUI agora seleciona a aba Assistente IA, aguarda o workspace e verifica a separação entre a navegação e a faixa inferior.
- T4 primeira tentativa: run `49159740670` falhou somente no teste legado de identidade de âncoras lead após a adição do sufixo; correção em `e5cfe7e1748f22922b98649eb100eed2ad8efd26` restaura IDs antigos para lead e mantém sufixos backing/adlib. Nova tentativa T4: run `49159960305` em execução.
- Windows CPU model-load: run `49159740644` SUCCESS. Isso valida o runner Windows hospedado, não substitui teste no processador do usuário sem AVX2.
- R3: run `49158724155` SUCCESS. T2: run `49157816807` teve todos os gates de produto/build/smoke SUCCESS; falhou apenas o job opcional de avanço automático por HTTP 403 do GITHUB_TOKEN. Esse job foi removido; a sequência permanece pré-registrada na issue [#168](https://github.com/jabesguitar/Lyravoxen/issues/168) e o avanço da branch é feito pelo conector após cada run validado.
- **Gate manual:** não solicitar testes manuais até R4 compilar, publicar os três artefatos e passar no FlaUI. O roteiro está em `docs/ROTEIRO_TESTES_MANUAIS_PRINCIPAL_APOS_T4_2026-12-13.md`.
