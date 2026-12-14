## 14/12/2026 — Aceleração por lotes funcionais e evidências (ordem do usuário)

Separar entrega funcional de certificação 5/9; não inflar contagem nem criar fases artificiais. Usuário autoriza lotes maiores coerentes, uso gratuito de agentes/skills/repositórios/VM e memória integral de decisões, evidências e links. Prioridade A: preparação, projeção incremental, persistência; B: áudio autorizado, reaproveitar motores existentes e trust; C: biblioteca portátil/conta; D: Estúdio IA independente. Fazer auditoria de próximos lotes enquanto CI executa, sem escritores concorrentes; um build por lote, não empilhar nem repetir. Certificação 6–9 depende de autorização/corpus/trust/hardware; benchmark/holdout pausados pela ordem anterior; não simular aceite. 
- GitHub público confirmado, runners padrão de Actions gratuitos para repos públicos segundo https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax ; confirmar limites/sem custos antes de qualquer alternativa, não ativar billing. Usar os jobs Windows/Ubuntu/Playwright/FlaUI existentes. Não usar Actions para VM interativa permanente/fora de CI; hardware físico continua distinto.
- Windows Sandbox (https://learn.microsoft.com/pt-br/windows/security/application-security/application-isolation/windows-sandbox/windows-sandbox-configure-using-wsb-file): candidato local, edição e virtualização compatíveis; mapear somente pasta de artefato read-only, rede desativada inicialmente; não é benchmark físico. Aider (https://github.com/Aider-AI/aider) + Ollama local (https://github.com/Aider-AI/aider/blob/main/aider/website/docs/llms/ollama.md): candidato sem API paga, dependente de hardware e instalação; não executado. Cloudflare Quick Tunnel (https://developers.cloudflare.com/tunnel/get-started/quick-tunnels/): somente teste temporário de endpoint autorizado sem segredos, não produção/VM/desktop remoto, não aberto nesta sessão. Codex https://chatgpt.com/codex somente uso incluído; não executor confirmado. Superpowers instalado (catálogo), Context7 disponível para docs; perfis de auditoria já existem em .agents/agents, não são processos ativos. CodeRabbit instalado conforme memória anterior; revisão desta alteração não confirmada. GitHub MCP e Actions são os únicos executores externos confirmados para este lote. Não contratar serviços, não instalar novos agentes sem necessidade concreta, não reativar Railway/OpenHands. Links exatos enviados ao Go para VM/túnel não recuperados; não atribuir candidatos novos ao usuário.
- Automação Fila CI Lyravoxen existente ativa, verificada com último run concluído; prompt anterior limita-se ao candidato antigo #4042/#4043; atualizar escopo de monitoramento para novo lote somente após promoção, sem gerar escritor concorrente ou prometer atividade contínua ilimitada.
- Lote preparado: corrigir falso Ready por falha de histórico/biblioteca, registrar revisão, incluir gravação ausente no caminho de persistência existente; rollback de prévia em falha, respeitar validação para projeção automática, preservar opção manual. Não implementar círculo, prefixo incremental, conta ou acústica nova neste lote; não mudar layout, workflow, main, Equipe, Android/APK/DeX. Revisão estática; execução .NET local indisponível pelo conector, CI necessário. 
- Pré-voo: #4046 SUCCESS 7/7, quatro artefatos; HEAD antes do lote dce407bb1bfe3f407ee523524101067172f25e36; CI da branch sem execução ativa observada. Após CI terminal conferir gates e artefatos e corrigir causa real; próximo lote mapear prefixo incremental/relógio e providers com confiança; depois portabilidade segura.

<!-- LYRAVOXEN_PREFLIGHT_V2 -->
```json
{
  "version": 2,
  "branch": "feature/ai-sync-original-left",
  "source_sha": "b443c3cb171e5f7e1ad7dfa926bca52b79cea20d",
  "run": {
    "id": 49200505653,
    "number": 4046,
    "status": "completed",
    "conclusion": "success"
  },
  "last_green": {
    "sha": "b443c3cb171e5f7e1ad7dfa926bca52b79cea20d",
    "run_id": 49200505653,
    "number": 4046
  },
  "objective": "Lote coeso: persistência verdadeira da letra/sincronia e revisão automática sem falso Pronta.",
  "cause": "GeminiLiveSync_Click ignora resultado de SaveLibrary e histórico; gravação ao vivo pode ser objeto fora da biblioteca; SaveAutomaticLyricsPreview também ignora falha e pode usar objeto destacado; discovery fresco Synced/Library com zero cues fica Ready; candidato provisório pode ser automaticamente projetado.",
  "existing_assets": [
    "SaveLibrary (retorna bool)",
    "PersistCurrentCues",
    "MarkLyricsRevision",
    "PersistGeminiCandidate",
    "SaveAutomaticLyricsPreview",
    "AiPreparationCoordinator",
    "GeminiCandidateProjectionPolicy"
  ],
  "planned_paths": [
    "src/Lyravoxen.Desktop/MainWindow.xaml.cs",
    "src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs",
    "src/Lyravoxen.Desktop/Services/AiPreparationCoordinator.cs",
    "tests/gemini_auto_sync_toggle_contract_tests.py"
  ],
  "tests": [
    {
      "name": "CI #4046",
      "action": "reuse",
      "reason": "7/7 e artefatos já verificados, sem rerun",
      "evidence": "49200505653"
    },
    {
      "name": "Contrato de persistência e revisão",
      "action": "targeted",
      "reason": "Verificar guardas de falha, biblioteca real, rollback, status e projeção automática sem revisão",
      "evidence": "tests/gemini_auto_sync_toggle_contract_tests.py"
    },
    {
      "name": "CI existente",
      "action": "ci-integration",
      "reason": "Novo SHA exige gates existentes; sem workflow duplicado",
      "evidence": ".github/workflows/windows-build.yml"
    }
  ]
}
```
<!-- /LYRAVOXEN_PREFLIGHT_V2 -->

## 13/12/2026 — Ordem de produto: projeção progressiva, salvamento automático e conta multi-dispositivo

**Estado verificado:** Windows build [#4046](https://github.com/jabesguitar/Lyravoxen/actions/runs/49200505653), código b443c3cb171e5f7e1ad7dfa926bca52b79cea20d, completed/success, 7/7 jobs. Artefatos observados não expirados: x64 16712885739, portable 16712193121, installer 16711704764, checkpoint 16712169787. HEAD documental anterior e52a43cfb50bd37b7785039f723ce79f4d864beb. Não repetir #4046. Não confundir CI com validação musical real; marco 5/9 inalterado. Não reabrir benchmark/holdout/certificação pausados sem nova ordem.

### Requisitos explícitos do usuário
- Preparar automaticamente desde a chegada do link no Ao Vivo, Próxima Música ou Pedidos; começar antes do play sempre que possível, sem exigir marcação manual, sem atrasar playback por preparação integral. Prioridade Ao Vivo > Próxima Música > Pedidos; Gemini é opcional, motor híbrido transparente; manter demais ideias anteriores de sincronismo e Estúdio IA.
- Projetar cada bloco de 1–10 linhas (três é só exemplo) exatamente 1,0 s antes do início cantado da primeira palavra do bloco, segundo o relógio real da gravação; limitar início a zero quando necessário. Recalcular ao alterar tamanho dos blocos, seek/restart, troca de faixa e versão; preservar ocorrências e repetições legítimas, pausas e introduções. Não confundir linha individual com bloco.
- Consumir prefixo incremental suficientemente validado, não esperar conclusão integral; publicar snapshots monotônicos por gravação/revisão, sem trocar tempos já aprovados arbitrariamente. Validar identidade e evidência independente para cada bloco promovido; sem evidência, manter revisão/abstenção, não projetar conjectura. Nenhum contorno de trust, nenhuma simulação de áudio. Não interromper reprodução nem exibir letra errada quando o buffer de blocos válidos terminar; preservar controles de emergência.
- Botão IA circular existente representa progresso real da música relevante, independentemente do provedor; indeterminado quando não houver denominador real. Estados distintos para preparação, prefixo utilizável, processamento restante, validação final, persistência, conclusão, revisão/erro/cancelamento. Círculo cheio somente após todos os blocos validados e persistência local confirmada; upload separado, com pendência/erro próprios. Não apresentar 100% em falha de disco ou resultado parcial.
- Salvar automaticamente biblioteca, letra, cues, blocos, ocorrências, identidade composição/gravação/versão, fontes, confiança, versão de motor e revisões; reaproveitar somente correspondência validada, preservar revisão anterior e retomar trabalho interrompido sem promover resultado incompleto. Preservar também arquivos/projetos do Estúdio IA, repertórios/pastas, histórico, fundos e preferências portáveis, mídias autorizadas; separar preferências de hardware e segredos locais.
- Conta Lyravoxen autenticada por e-mail (ex.: Google ou fluxo de verificação equivalente); mesmo usuário em PC de casa e igreja deve receber biblioteca e arquivos privados sem refazer sincronismo. Login verificado, não mera string de e-mail; funcionamento offline, fila persistente, sincronização após reconexão e status independente. DeX/celular futuro com mesmo contrato, sem editar Android/APK/DeX agora.
- Exportação/importação de pacote portátil versionado, incluindo dados e mídias autorizadas; planilha/CSV opcional para inventário, não fonte de verdade. GitHub apenas código/memória de engenharia, nunca dados pessoais, letras/áudio sem licença ou chaves.

### Auditoria e decisão técnica (proposta, não implementação)
- Reutilizar AiPreparationCoordinator, AiPreparationStatusFeed, PreparationResultCache, CueTimeline e políticas de consenso/mapper existentes. #4046 trouxe status tipado, não comprova buffer incremental de produto nem círculo completo persistido. Auditar relógio e agrupamento antes de alterar XAML ou scheduler; manter controles e layout aprovados.
- Reutilizar LyricsCloudSyncService e MainWindow.LyricsCloudSync.cs: já transferem letra, cues, seções, ordem de ocorrências, ajustes e revisões; timer 40 s, pull/push por HTTPS/token compartilhado de Pedidos, cursor local, por VideoId não offline. Não é autenticação por conta nem sincronização de todos os arquivos. Isolar identidades de conta/workspace, cursores e filas por conta; não distribuir ADMIN_TOKEN como credencial de usuário. Reutilizar contrato de revisões com controle de concorrência, preservação de conflitos e upload idempotente, sem sobrescrever versão ativa durante culto.
- BackupService já cria ZIP local a partir de library.json, histórico, preferências, pedidos, fontes, Media e ProjectionBackgrounds; opção de pasta OneDrive. Ainda não cobre todos os perfis/cache/projetos. Auditar allowlist tanto na exportação quanto na restauração (hoje restauração verifica caminho sob root mas não limita tipos de arquivo permitidos), tamanho/hash/schema, staging e rollback; não transportar DPAPI, chaves, tokens, cookies, dados pessoais de pedidos sem opção/consentimento, executáveis ou modelos licenciados sem autorização. Nunca publicar backup no GitHub.
- Proposta local-first: manter armazenamento/backup atual e adaptar, não criar segundo motor nem escolher fornecedor obrigatório agora. Avaliar pasta privada de nuvem escolhida pelo usuário como opção de transporte; para login automático real, autenticação e armazenamento por usuário com isolamento servidor, quotas, revogação, exportação/remoção, TLS, consentimento e proteção de conflitos. Sem cobrança adicional, billing ou contratação. Se não houver infraestrutura gratuita adequada, entregar portabilidade local primeiro; não prometer nuvem ilimitada.
- Preparar por etapas: (1) mapear caminhos existentes para bloco, relógio, cache e persistência; (2) corrigir primeira lacuna comprovada com testes de prefixo e conclusão após save; (3) ampliar exportação segura e importação interoperável; (4) autenticação e sincronização privada reaproveitando infraestrutura existente, depois de verificação de custo/licença/segurança; (5) teste real de dois PCs e retomada offline. Não expandir fila artificialmente; manter Estúdio IA independente e prioridade de projeção.
- Aceite: blocos de 1, 3 e 10 linhas, início zero, pausas/repetições, seek, troca de vídeo, atraso de motor, cancelamento, erro de disco e recuperação; prefixo validado só, versão final durável e indicador verídico. Latência primeira projeção/total medidas em hardware real, sem promessa universal em segundos. Portabilidade: dois PCs com mesma conta, contas diferentes isoladas, concorrência/rede offline/reconexão/revogação, pacote corrompido, exclusão de segredos. CI sintético não substitui aceite real.
- Escopo: exclusivamente feature/ai-sync-original-left; main, Equipe, Android/APK/DeX intocados. Registro documental, sem mudança funcional, sem nova build por Markdown. Próximo código somente após pré-voo e lease do HEAD, um escritor e revisão de gates existentes.


## CHECKPOINT — #4045 verde; motor híbrido e espelho IA

- #4045 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49199200283) SUCCESS 7/7, código e7751ac4fd305312c1b4271d721192bf99d7cd5f, artefatos não expirados: x64 16711514786, portable 16712041926, installer 16711368400, checkpoint 16712086726. A fila antecipada Gemini foi integrada e passou em CI; não prova latência/acústica real. HEAD documental 1c6b37ca7d74ceb2d193650a2b6852ad704fd5cc. Candidato e80499590101b39e5f7179a2c658f82d4e53e8d0, sete paths revisados estaticamente, testes C# novos ainda não executados localmente; CI necessário. Espelho IA usa estados tipados da preparação, prioridades Ao Vivo > Próxima Música > Pedidos, separação descoberta/alinhamento e terminal/cancelamento. Mantém XAML, logo, botões e layout; barra indeterminada, sem percentual fictício.
- Ordem explícita do usuário: Gemini é especialista opcional, não motor principal; reconhecer composição e versão a partir de link, título, intérprete, compositor, melodia, harmonia, ritmo e referência fonética/vocal; instrumental sem voz, versões/covers, 12 tons, cortes, repetição, andamentos distintos; automatizar três entradas, sem exigir marcação manual, mostrar estado real no botão IA existente; antecipação de 1s, grupos 1–10 linhas. Projeção abstém em evidência ambígua, não inventa letra ou tempos. Preservar suporte a PC fraco/forte, preparar arquitetura portável para DeX futuro sem editar DeX agora. Plus para desenvolvimento, não licença API OpenAI embutida. Sem cobrança adicional ou downloads de IA offline não autorizados.
- Arquitetura escolhida: reutilizar AiPreparationCoordinator, AutonomousAlignmentOrchestrator, TechnologyEngineRegistry, HardwareCapabilityService, ChromaSubsequenceAligner, TempoWarpedChromaSubsequenceMatcher, PlaybackReferenceAlignmentService, VocalToInstrumentalAnchorMapper e política de consenso/trust. Hoje rota de links ainda dependente de Gemini para alinhamento antecipado; rota acústica existente diagnóstica/shadow, falta entrada de áudio autorizada, composição confiável de providers e evidência independente real. Não duplicar mapper nem contornar trust. Próxima tarefa: inventariar caminho autorizado para áudio local/referência, integrar evidência comparativa e cache por composição/gravação/revisão sob contrato existente; medir latência primeira letra e tempo total, cobertura, precisão de identidade, P50/P95, drift e falsos positivos. Meta de resposta em segundos é alvo a medir, não garantia.
- Pesquisa atual: Chromaprint https://github.com/acoustid/chromaprint (quase idênticos, não cover); MusicBrainz https://musicbrainz.org/doc/MusicBrainz_API (identidade obra/gravação/compositor, respeitar cota e licença); Essentia https://essentia.upf.edu/tutorial_similarity_cover.html (referência OTI/HPCP/local alignment; verificar licença antes de integração); Turbo-Lyrics https://github.com/LoggeL/turbo-lyrics e mVocalToolkit https://github.com/Megageorgio/mVocalToolkit (voz cantada, validar PT-BR/independência); ONNX Runtime https://onnxruntime.ai/docs/tutorials/mobile/ e XNNPACK https://onnxruntime.ai/docs/execution-providers/Xnnpack-ExecutionProvider.html (candidatos portáveis, quantização/benchmarks). Somente candidatos, sem novas dependências/downloads.
- Estúdio IA separado da projeção: reusar LocalChatRuntimeService e anexos/histórico, ComfyUiLocalService/JobStore; chat/arquivos primeiro, imagem/edição depois, vídeo e música criativa, agentes com sandbox e consentimento. llama.cpp https://github.com/ggml-org/llama.cpp (CPU/ARM Android); ComfyUI https://github.com/Comfy-Org/ComfyUI (workflows); ACE-Step https://github.com/ACE-Music/ACE-Step (música original; licença dos pesos à parte). Perfis de hardware, não incluir modelos pesados obrigatórios, priorizar projeção; CPU sem AVX2 usa apenas runtimes compatíveis comprovados; GPU forte habilita opcionalmente tarefas pesadas. Perfis ARM/DeX projetados, não portados. Sem gerar voz ou melodia como suposta evidência da música real. ChatGPT Plus não cobre API automaticamente (https://help.openai.com/en/articles/9039756-managing-billing-for-chatgpt-and-the-api-platform). Superpowers consultado; sem executor de subagentes confirmado. Não prometer processamento em background fora de CI.
- Marco 5/9 permanece. Exclusivamente Principal; main/Equipe/Android/APK/DeX intocados. Não reexecutar builds verdes nem cancelar CI. Registrar próximo run e retomar pelos gates.

> Leia AGENTS.md antes de qualquer implementação.

## Atualização 13/12/2026 — seleção de tecnologias e prioridades de entrega

A ordem do usuário é chat com mensagens/arquivos, imagens e edição, vídeo, música e agentes/programação. Recuperar UI existente antes de ampliar. Sincronismo principal não depende da geração criativa. Todas as opções abaixo são candidatas ou componentes existentes, não alegação de instalação, qualidade, execução ou licença integral já verificada.

| Área | Reusar primeiro | Candidatos opcionais, somente após teste |
|---|---|---|
| Chat/arquivos | LocalChatRuntimeService, AiStudioAttachmentStore, AiStudioTextAttachmentReader, histórico existente; llama.cpp e Qwen3 0.6B GGUF | Gemma/Qwen pequenos quantizados, KoboldCpp para CPU antiga conforme instruções/ISA; modelo multimodal para imagens somente se hardware permitir. Avaliar contexto, streaming, cancelamento, anexos, histórico, privacidade; guardar bytes não prova entendimento multimodal. |
| Imagem/edição | ComfyUiLocalService, AiStudioJobStore, workflows locais existentes | SD1.5/SDXS para perfil leve; SDXL/Qwen Image Edit, FLUX conforme licença específica; Real-ESRGAN, BiRefNet, CodeFormer somente após licença e teste de desempenho. |
| Vídeo | ComfyUI + Wan 2.1 1.3B já referenciado no código | Wan 2.2, LTX, FramePack/Wan2GP, RIFE/ProPainter conforme hardware e licença. Não prometer vídeo generativo rápido sem GPU; oferecer edição/transcodificação FFmpeg local. |
| Música criativa | Painel IA Musical existente; manter separado da sincronização | ACE-Step (código Apache-2.0; pesos e runtime a verificar), DiffRhythm somente se trouxer vantagem; geração não serve de referência acústica para canções reais. |
| Agentes/programação | GitHub, Actions, quatro perfis .agents; Superpowers e Context7 conectados para apoiar engenharia | Codex incluído no Plus sem excedentes, Aider com modelo local. Cline/OpenHands somente se houver backend local viável e custo zero. Agente de aplicativo deve ter sandbox, aprovação de ações destrutivas, arquivos/segredos protegidos e logs; não executar comandos de anexos automaticamente. |
| Sincronismo | AiPreparationCoordinator, TurboLyrics/WhisperX, alinhamento chroma, referência vocal, mapper e política de consenso existentes | Qwen3-ASR como candidato independente, Singhouse lyricsync como referência técnica (licenças MIT/AGPL variam), fontes oficiais/permitidas de letras e áudio. Não importar motor redundante nem tratar alinhamento de fala como prova de canto. |

Fontes públicas consultadas: https://github.com/ggml-org/llama.cpp/releases ; https://github.com/Comfy-Org/ComfyUI ; https://github.com/Comfy-Org/workflows ; https://github.com/ACE-Music/ACE-Step ; https://github.com/LoggeL/turbo-lyrics ; https://github.com/singhouse/singhouse ; https://github.com/obra/superpowers ; https://github.com/upstash/context7 ; https://help.openai.com/pt-br/articles/11369540-using-codex-com-seu-plano-chatgpt (usar artigo oficial se URL redirecionar). Revisar versões/licenças na adoção; não incluir todos os modelos no instalador. Hardware reportado Windows x64 sem AVX2, GPU/RAM ainda precisam confirmação. Priorizar detectar capacidades, escolher perfil, instalar somente sob demanda, hash e licença; sem serviços pagos obrigatórios.

# Lyravoxen — IA confiável, sincronização e Estúdio Criativo

Data do registro: 2026-12-08
Status: decisão aprovada / pesquisa técnica inicial / implementação pendente
Escopo: Windows Principal e Equipe. Não alterar `main`, não fazer merge, não tocar Android/APK e preservar integralmente os layouts atuais.

## 1. Evidência crítica recebida do teste físico

O usuário esclareceu que a música reproduzida no YouTube e a letra exibida na prévia/projeção eram músicas completamente diferentes, não apenas a mesma letra fora de tempo. O usuário conhece a letra da música que tocava e não reconheceu a letra projetada.

Classificação: falha crítica de identidade musical/conteúdo. A hipótese de que a reutilização temporária de ficha por equivalência segura tenha causado a associação errada deve ser investigada; ainda não está provada como causa raiz.

Evidências do relatório:
- `Sincronização salva por equivalência segura: vídeo M0phH2a8iFw reutiliza temporariamente a ficha MPkdHkjIR7g`.
- Whisper nativo falhou ao carregar `whisper.dll`.
- CPU informa AVX2 indisponível.
- preparação automática da IA não concluiu.
- houve timeout HTTP de 8 segundos no envio ao Holyrics.
- chamadas ao Holyrics inicialmente recusadas em 127.0.0.1:8091 e depois respondendo OK.
- reprodução, prévia e saída projetada precisam compartilhar um único estado/timeline verificável.

## 2. Regras obrigatórias de segurança de projeção

1. Identidade musical vem antes de letra e alinhamento. Não aceitar correspondência por título/artista isolados.
2. Não reutilizar letra/timeline de outro vídeo por equivalência aproximada sem verificação de identidade da gravação e correspondência textual/acústica.
3. Cache deve ser vinculado a identificadores fortes: plataforma + video ID, fingerprint do áudio efetivamente analisado, hash da letra aprovada, versão do pipeline/modelos e metadados da gravação. Mudança de gravação ou conteúdo invalida associação anterior.
4. Validar letra candidata contra trechos vocais reconhecidos na gravação; comparar identidade acústica e evidência lexical de forma independente. Versões/covers devem ser tratadas como gravações distintas até validação.
5. Se identidade ou alinhamento forem ambíguos, marcar NeedsReview/Blocked e NÃO enviar letra nova à projeção. Preservar a última apresentação válida; nunca projetar uma letra possivelmente pertencente a outra música.
6. Não existe promessa honesta de IA absolutamente infalível. O objetivo de engenharia é reduzir risco, medir falhas e adotar comportamento fail-closed: na dúvida, não substituir a projeção.
7. Prévia, reprodução e projeção devem consumir o mesmo SongSessionId, TrackIdentity, LyricsRevision, TimelineRevision e PlaybackClock. Nenhum componente mantém timeline independente.
8. A janela de projeção usa buffer de N linhas (3/4/5 configuradas): prepara bloco seguinte, troca bloco sem lacuna, não duplica a mesma ocorrência, mas respeita refrões/repetições que realmente ocorram na música como ocorrências distintas.
9. Ação “Sincronização inteligente” no Ao Vivo é um verificador/reparador manual complementar: diagnostica drift, pausa, retomada, saltos e divergência entre relógio do player e timeline. Não substitui a preparação automática preventiva.
10. Comandos Holyrics têm estados distintos: Requested, Sent, Acknowledged, Confirmed, Failed/TimedOut. Não afirmar encerramento sem confirmação observável; operações devem ser serializadas e reconciliadas com estado real.

## 3. Fluxo automático aprovado

Um único AiPreparationCoordinator com deduplicação e prioridade:
- Ao Vivo: ao carregar/selecionar vídeo, identificar gravação, obter/validar letra, alinhar e preparar antes da projeção.
- Próxima Música: ao inserir link, iniciar preparação em background; “Preparar/Confirmar” mostra identidade, letra e estado de validação; manter a música atual intacta.
- Pedidos: ao receber solicitação, identificar música e procurar letra automaticamente; preparar em background e entregar resultado à fila.
- Reutilizar trabalho somente quando chave forte e revisões coincidirem. Sem bloquear reprodução; sem projetar automaticamente resultado não validado.

## 4. Pipeline técnico candidato — avaliação, não adoção cega

### Identidade / fingerprint
- Chromaprint/AcoustID: https://github.com/acoustid/chromaprint — fingerprints compactos para gravações quase idênticas, duplicatas e monitoramento de streams. O próprio projeto informa que não é fingerprint genérico e troca precisão/robustez por busca. Usar como sinal, não como prova única nem como reconhecedor universal de covers.
- Combinar fingerprint do áudio analisado com video ID, metadados, duração/estrutura e validação vocal/lexical. Pesquisar uma segunda técnica de embedding musical para casos de versões/covers, sempre com limiares calibrados no corpus PT-BR.

### Transcrição e alinhamento de canto
- Baseline existente: WhisperX + wav2vec2 português `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; manter intercambiável e testar com áudio cantado real, não presumir que alinhador de fala resolve canto.
- turbo-lyrics: https://github.com/LoggeL/turbo-lyrics — pipeline local com faster-whisper e wav2vec2 CTC, referência de letra conhecida alinhada diretamente ao stem vocal, gate de qualidade que rejeita alinhamentos ruins, saída compatível WhisperX e suporte a modelo português. MIT no código; pesos têm licenças próprias. O benchmark divulgado é em Apple M5 Pro, não prova desempenho em Intel 4-core sem AVX2. Avaliar como candidato, não prometer desempenho.
- Singhouse/lyricsync: https://github.com/singhouse/singhouse — projeto de karaokê self-hosted e pipeline CTC Fusion. O repositório divulga benchmark de 20 músicas Jamendo: mediana 41 ms, 95,5% em 0,2s e 1,4% de erros >1s. São resultados do próprio projeto em corpus específico; reproduzir metodologia e testar PT-BR antes de adotar.
- UltraStarKaraokeMaker: https://github.com/walterfr/UltraStarKaraokeMaker — pipeline local com letra conhecida, separação vocal, forced alignment CTC/MMS/wav2vec2, BPM/pitch e revisão de baixa confiança. Investigar código/licenças e reaproveitar conceitos, não importar stack inteira sem auditoria.
- MOSS-Music: https://github.com/OpenMOSS/MOSS-Music — modelo musical para ASR de letra cantada, análise estrutural e perguntas sobre música; pesos declarados Apache-2.0. Modelo 8B é pesado para PCs antigos e suas métricas publicadas mostram erros relevantes em benchmarks de canto; usar apenas como avaliador/segunda opinião opcional em hardware compatível, nunca como fonte única de letra ou sincronismo.
- stable-ts consta como alternativa histórica, mas contexto anterior registra que foi arquivado em 2026-05; não tratá-lo como baseline atual sem revalidar manutenção.

### Separação vocal
- MelBand-RoFormer-Infer: https://github.com/openmirlab/melband-roformer-infer — inferência e registry de checkpoints com SHA-256; verificar cada licença de peso individual e compatibilidade CPU/GPU.
- pymss: https://github.com/pymss-project/pymss — catálogo de separação com BS-Roformer, MDX23C, Demucs e outros. Benchmarks publicados usam RTX 5090; não extrapolar para CPU Intel sem AVX2.
- Demucs permanece fallback conhecido, não obrigatório; separar vocal pode melhorar alinhamento, mas não prova identidade nem garante letra correta.
- Executar separação pesada como preparação opcional/cacheada, não durante a troca de slide ao vivo.

### Estúdio de IA / criação
- ComfyUI: https://github.com/Comfy-Org/ComfyUI — backend/API e workflows modulares para geração/edição de imagem, vídeo e áudio. Candidato de integração como serviço local opcional com fila, progresso, cancelamento e gerenciamento de modelos.
- Wan2.1: https://github.com/Wan-Video/Wan2.1 — geração de vídeo texto/imagem; código/pesos declarados Apache-2.0 no repositório. Modelos pesados; exigir detecção de VRAM, perfil de qualidade e aviso de tempo.
- A aba Estúdio IA deve ser um workspace amplo: área central de pesquisa/conversa e visualização; navegação lateral vertical para Música, Pesquisa, Imagens, Vídeos/Animação, Projetos e Motores/Modelos. Controles de criação, prompt, referências, fila, progresso, prévia e exportação no painel central. Não ser uma página de navegador disfarçada.
- Botão IA dentro de Ao Vivo executa verificação/sincronização da sessão atual, não navega para a aba IA.
- Geração local pesada é opcional e condicionada ao hardware. Não prometer vídeo local em tempo real em PC sem GPU adequada. Provedores remotos são opcionais, nunca obrigatórios ou pagos sem escolha explícita.

## 5. Compatibilidade Windows e hardware

- Diagnosticar AVX, AVX2, arquitetura, memória, GPU/VRAM, runtime nativo e dependências antes de selecionar motor.
- Corrigir o carregamento de Whisper DLL: arquitetura x64, dependências transitivas, runtime VC++, variante de CPU e binários publicados devem ser verificados. A presença do arquivo DLL não prova que possa ser carregado.
- Ter perfil CPU compatível sem AVX2, perfil acelerado quando suportado e fallback explícito. Nenhuma dependência deve impedir o restante do aplicativo de abrir.
- Modelos/checkpoints têm licenças separadas do código; manter inventário de licença, versão, origem, SHA-256 e compatibilidade antes de distribuir.
- Upgrade de motor deve ser versionado, verificável, reversível e não baixar/substituir modelos silenciosamente.

## 6. Estúdio IA — requisitos aprovados pelo usuário

- Aba independente, dinâmica, com área grande de trabalho/pesquisa/visualização.
- Navegação lateral com botões do mesmo padrão visual dos botões principais do Lyravoxen.
- Seções: IA Musical, Pesquisa Inteligente, Imagens, Vídeos/Animação, Projetos/Histórico, Motores e Atualizações.
- Área central adaptável ao modo, com espaço para prompt, resultados, preview, player, timeline e fila de geração.
- Pesquisa deve funcionar dentro do aplicativo e apresentar resultados/ações; não simplesmente redirecionar para uma página externa.
- Ferramentas de geração devem executar tarefas reais e mostrar limitações/hardware/estado.
- Preservar a identidade azul, tipografia, dimensões e layouts Principal (menu à esquerda da área principal) e Equipe (menu à direita); não redesenhar outras telas.

## 7. Testes de aceitação obrigatórios

- Conjunto de pelo menos três gravações cantadas PT-BR autorizadas, letra exata, duas anotações humanas independentes e adjudicação.
- Adicionar casos negativos: letra de outra música, versão ao vivo vs estúdio, cover, medley, vídeo com áudio substituído, intro falada, refrão repetido, silêncio, pausa/retomada, seek e mudança de velocidade.
- Caso negativo de letra de outra música deve ser rejeitado antes de projetar; é teste bloqueante.
- Medir taxa de identificação errada, taxa de rejeição correta, WER/CER da transcrição, erro temporal mediano/P95, ocorrências duplicadas/omitidas, drift de playback, latência de preparação e CPU/RAM.
- Rodar duas execuções por gravação, comparar resultados, auditar logs e guardar versões de modelos/hash.
- Teste físico Windows 10/11 + Holyrics: conexão, enviar, atualizar, pausa/retomada, trocar música, encerrar e confirmar, desconectar/reconectar e sessão prolongada.
- Score oficial fica 92/100 até evidências reais e critérios ponderados atualizados. CI SUCCESS não substitui benchmark ou teste de palco.

## 8. Ordem de execução

A0: reproduzir e localizar a causa da associação de música errada; auditar cache por equivalência e chaves de identidade.
A1: implementar identidade forte e bloqueio fail-closed para letra incompatível.
A2: unificar SongSession/TrackIdentity/LyricsRevision/TimelineRevision/PlaybackClock entre player, preview e projeção.
B1: preparar automaticamente Ao Vivo, Próxima Música e Pedidos com coordenador único e deduplicação.
B2: implementar buffer configurável de 3/4/5 linhas e validação de ocorrências/repetições.
C1: corrigir integração Holyrics com ACK/estado real, timeout configurável e serialização.
D1: corrigir runtime Whisper/AVX2 e matriz de motores CPU/GPU.
D2: benchmark comparativo turbo-lyrics, Singhouse lyricsync, WhisperX/wav2vec2 e alternativas CTC/MMS em PT-BR.
E1: integrar separação vocal como pré-processamento opcional e cacheado, com checkpoints licenciados.
F1: construir Estúdio IA independente com navegação lateral e workspace central.
F2: integrar ComfyUI/Wan e motores de imagem/vídeo conforme hardware/licença.
G1: executar benchmark e teste físico; somente então recalcular score.

## 9. Restrições de continuidade

- Branches exclusivas: `feature/ai-sync-original-left` e `feature/ai-sync-equipe-right`.
- Não alterar `main`; não fazer merge; não tocar Android/APK.
- Preservar layouts atuais, logo, proporções, posições, botões e navegação fora das alterações funcionais aprovadas na aba IA.
- Portar mudanças seletivamente entre as duas branches e validar CI em cada uma.
- Atualizar RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/D1_VOCAL_SEPARATION_ARCHITECTURE.md e este documento em ambas as branches.
- Não declarar implementação, testes, licenças, métricas ou score sem evidência.


## Hotfix fail-closed — bloqueio de letra de gravação não verificada (2026-12-08)
- Inspeção do código encontrou uma rota de risco concreta em `LyricsPreviewService.CheckAsync`: `FindEquivalentSavedVideo` podia retornar a ficha/cues de outro VideoId como `Availability.Library`, com base em título/canal, e armazenar esse resultado sob o VideoId consultado. Isso é compatível com o sintoma relatado (músicas diferentes), embora o log fornecido não prove sozinho que essa rota específica foi a causa da letra exibida.
- Alteração aplicada nesta branch: equivalência de outra gravação permanece somente como candidata/log para revisão; não retorna mais a ficha salva como letra do destino.
- Alteração aplicada em `MainWindow.xaml.cs`: cues sincronizados do catálogo LRCLIB não são enviados automaticamente à projeção enquanto `SourceVideoId` não comprovar identidade exata com o vídeo atual. O resultado permanece candidato; a projeção automática é bloqueada.
- Comportamento intencional temporário: pode tocar vídeo sem letra automática quando a gravação não está validada. É preferível não projetar do que projetar letra de música diferente. A próxima implementação deve substituir este bloqueio por validação acústica forte e não por fuzzy title matching.
- Principal: serviço commit `4bbdd54c1c74b34b38a24ee2a06f0a366db224b7`; MainWindow commit `e316f94ddd9474a96a4bedcf30eafc214f777d59`.
- Equipe: serviço commit `d8f85da671bf1a0b8ad386e863f4b3eec343e623`; MainWindow commit `3a95a7bc66fe7227f57d722484156ee159b3cd8a`.
- CI e compilação destas alterações ainda pendentes de confirmação. Não considerar hotfix validado até CI verde e teste de regressão de letra de outra música.
- Não alterados: layouts, XAML, main, merge, Android/APK. Score oficial permanece 92/100.


## Diretriz do usuário — Plataforma IA modular e upgrades (2026-12-08)
- Usuário exige implementar, não apenas pesquisar, as melhores tecnologias internacionais e brasileiras aplicáveis ao Lyravoxen Windows, com experiência em português brasileiro e possibilidade de upgrade contínuo sem reconstruir o app.
- Botão de atualização deve pesquisar internet/upstream, exibir melhorias, changelog/versão, compatibilidade e licença; preparar upgrade verificado e oferecer rollback. Nunca ativar release sem hash/assinatura/licença/health check. Não executar scripts ou custom nodes arbitrários.
- Estúdio IA aprovado: rail lateral e workspace central amplo, com IA Musical, Pesquisa, Imagens, Vídeos, Projetos, Motores e Atualizações; prompt PT-BR, prévias, fila, progresso, cancelamento, histórico, logs, hardware/estado local e online.
- Imagem de preview criada em 2026-12-08 é conceito visual, não screenshot de build. Context search não recuperou screenshot original da aba; identificou o painel antigo `MainWindow.AiQuickPanel.cs` com pesquisa local, WebView2 e setup WhisperX.
- Novo código adicionado nas duas branches: `MainWindow.AiStudioWorkspace.cs` (shell e painéis); `AiEngineUpdateCatalogService.cs` (consulta GitHub releases/commits e download de release asset com allowlist HTTPS + SHA256 em staging). Entrada antiga encaminha para novo workspace.
- Estado honesto: pesquisa de versões e staging verificado estão implementados no serviço; ativação automática, assinatura TUF/Sigstore, rollback e adapters reais ComfyUI/Wan ainda pendentes. Não afirmar que motor já está instalado/atualizado.
- Fontes prioritárias e arquitetura detalhadas em `docs/AI_PLATFORM_AND_UPGRADE_ROADMAP.md`, incluindo Singhouse/lyricsync, turbo-lyrics, sherpa-onnx, whisper.cpp, faster-whisper, MMS_FA, Qwen3-ASR/utasub, MOSS-Music, Chromaprint/AcoustID, MelBand/BS-RoFormer, Demucs, ComfyUI, Wan2.1, FFmpeg, ONNX Runtime, OpenVINO, TUF e Sigstore/Cosign.
- Plano de lotes S0-S7, M1-M9, C1-C6, P1-P4 e V1-V6. Estado, critérios e pendências no roadmap.
- Preservar Principal `feature/ai-sync-original-left` e Equipe `feature/ai-sync-equipe-right`; não alterar main, não fazer merge, não tocar Android/APK. Validar CI/build em ambas. Score continua 92/100 até evidências reais.


### Fontes brasileiras adicionadas
- mVocalToolkit (MIT no código; modelos com licenças individuais): https://github.com/Megageorgio/mVocalToolkit
- UltraStarKaraokeMaker (Brasil/Fortaleza; código MIT; MMS_FA CC-BY-NC): https://github.com/walterfr/UltraStarKaraokeMaker
- UFPAlign / FalaBrasil / UFPA (MIT, Linux only no upstream): https://github.com/falabrasil/ufpalign
- FalaBrasil (kaldi-br, speech-datasets, annotator): https://github.com/falabrasil
- BRAPA-DiffSinger (fonética PT-BR e síntese, não aligner): https://github.com/Team-BRAPA/BRAPA-DiffSinger


## Descoberta prioritária adicional — Qwen3-ASR (2026-12-08)
- Repositório oficial: https://github.com/QwenLM/Qwen3-ASR (Apache-2.0 no código, conferir pesos individualmente).
- A família declara ASR multilíngue para fala, música e canto, com detecção de idioma; Portuguese está na lista de idiomas. O Qwen3-ForcedAligner-0.6B alinha pares texto-áudio e fornece timestamps por palavra/caractere em 11 idiomas, incluindo Portuguese. O model card do aligner indica pesos Apache-2.0 e aproximadamente 1,84 GB.
- Isso o torna um candidato prioritário para benchmark de PT-BR cantado e alinhamento, em especial como alternativa ao WhisperX. Ainda não é garantia de precisão em louvor ao vivo: o próprio README descreve alinhamento texto-fala; comportamento com canto, reverberação, backing track, sotaques brasileiros, medleys e coros precisa ser medido no corpus Lyravoxen.
- Streaming ASR no upstream usa backend vLLM e não fornece timestamps nessa modalidade; para preparação de música usar fluxo offline/batch e ForcedAligner, sem depender do streaming.
- O catálogo de atualizações nas duas branches agora inclui QwenLM/Qwen3-ASR.
- Fontes primárias: https://github.com/QwenLM/Qwen3-ASR ; https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B


## Precisão de escopo Qwen3 (correção técnica 2026-12-08)
- Qwen3-ASR-0.6B/1.7B é candidato forte para transcrição de voz cantada e músicas com acompanhamento; upstream declara Portuguese entre 52 idiomas/dialetos e apresenta benchmarks de canto (M4Singer, MIR-1k-vocal, Opencpop, Popcs). Isso não comprova acurácia em louvor PT-BR; precisa benchmark brasileiro.
- Qwen3-ForcedAligner-0.6B alinha pares texto-fala em 11 idiomas incluindo Portuguese. O upstream o descreve como forced alignment de speech, não como alinhador comprovado de canto. Portanto, não presumir que ele fornece timestamps precisos para música; avaliar em bancada e preferir alinhadores treinados para canto (TIFA/HubertFA/SOFA/turbo-lyrics/Singhouse) para a etapa temporal.
- O catálogo HF agora acompanha os checkpoints Transformers atuais `Qwen/Qwen3-ASR-0.6B-hf` e `Qwen/Qwen3-ForcedAligner-0.6B-hf`.
- Fontes: https://github.com/QwenLM/Qwen3-ASR e https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B-hf.
