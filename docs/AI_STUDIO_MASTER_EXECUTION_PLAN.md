# Plano mestre — Estúdio IA multimídia e sincronização musical Lyravoxen

Data: 2026-12-08
Branch desta atualização: `feature/ai-sync-equipe-right`
Repositório: https://github.com/jabesguitar/Lyravoxen

## Objetivo e ordem de prioridade
Construir a aba IA como centro de pesquisa, preparação e criação multimídia, com upgrades seguros de engines/modelos. A prioridade número 1 é resolver a sincronização musical automática e confiável em todos os pontos de entrada: Ao Vivo, Próxima Música, Pedidos e Biblioteca offline. A prioridade número 2 é completar Pesquisa, Imagens, Vídeos e Animações locais/offline e online.

## Estado já confirmado no código/documentação
- Workspace `MainWindow.AiStudioWorkspace.cs` existe e apresenta módulos Música, Pesquisa, Imagens, Vídeos, Projetos, Motores e Atualizações; variante Equipe usa rail à direita.
- Pesquisa via WebView2 já foi ligada.
- IA Musical mantém modos Offline/Híbrido/Online, preparação WhisperX e bancada mVocalToolkit local.
- mVocalToolkit já usa API de jobs para /align, consulta de progresso/etapa, cancelamento e formatos de saída HTK/TextGrid/JSON; resultado experimental ainda NÃO alimenta timeline/projeção ao vivo.
- Qwen3-ASR aparece no catálogo de modelos.
- ComfyUI já tem integração local em teste para workflows de imagem e vídeo Wan 2.1 1.3B, condicionada a runtime/modelos disponíveis.
- Detecção de hardware CPU/instruções/memória existe.
- Consulta GitHub/Hugging Face e download staging limitado já existem; ativação segura/rollback e integração TUF/Sigstore ainda pendentes.
- Prévia visual está descrita em `docs/AI_STUDIO_PREVIEW_SPEC.md`. A imagem é conceitual, não screenshot do executável. Não afirmar recursos como ativos até smoke-test.
- Progresso musical documentado: 92/100. Não alterar sem checklist ponderado, corpus e evidência física.

## Falha de CI #2933 e correção aplicada
Run: 47986997002, commit que foi compilado: d8db7e50b9e0bfa1cfc6695200423490116c78eb.
Jobs `cloud-worker-tests` SUCCESS e `build` FAILURE. O Restore, preparação Rust e engine nativa passaram; dotnet Build falhou por CS0104 em `src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs`: ambiguidade System.Drawing.Color vs System.Windows.Media.Color; System.Drawing.Brushes vs System.Windows.Media.Brushes; WPF Button/TextBox/ListBox vs Windows Forms. Os erros iniciaram nas linhas 27–138.
Correção já aplicada nesta branch no commit `ee950f379231af9c01bbb954b03b3dc69845f7b3`: aliases explícitos para Color, Brushes, Button, TextBox, ListBox e ComboBox WPF. Esta correção ainda precisa de CI terminal no SHA novo; não afirmar compilação aprovada até lá.

## Arquitetura alvo de sincronização (motor único, adaptadores múltiplos)
1. **Ingestão uniforme**: Ao Vivo (URL ou reprodução), Próxima Música (colar/confirmar link), Pedidos (solicitação recebida), importação de arquivo e Biblioteca offline chamam um único MusicPreparationOrchestrator.
2. **Identidade da gravação**: obter metadados title/artist/author/version/duration/provider/videoId; comparar fingerprint acústico, duração, arranjo, andamento/tonalidade e segmentos. Nunca aplicar timings de outra gravação apenas porque a letra coincide. Sem certeza, NeedsReview.
3. **Descoberta/licença da letra**: priorizar letra local do usuário, fontes autorizadas e provedores que permitem uso; preservar exatamente o texto/metadados editados. Detectar versões e variantes; apresentar comparação e confirmação quando houver dúvida.
4. **Pré-processamento**: FFmpeg normaliza formato/sample rate/canais; detectar clipping/silêncio; manter áudio original imutável e cache por hash; vocal separation é opcional, explícita e não destrutiva.
5. **Transcrição**: WhisperX/faster-whisper e Qwen3-ASR como hipóteses/segunda opinião (Qwen upstream declara Portuguese e áudio de canto/música). Transcrição não substitui letra confirmada.
6. **Alinhamento de canto**: mVocalToolkit como servidor/adaptador; enumerar capabilities/languages/models dinamicamente; comparar SOFA, HubertFA, TIFA. Avaliar turbo-lyrics CTC e Singhouse/lyricsync como candidatos separados. Qwen3-ForcedAligner descrito upstream como speech; só usar no fluxo cantado se benchmark Lyravoxen provar adequação.
7. **Refino e validação**: mRefiner opcional para fronteiras; fonética PT-BR/G2P/variantes; palavras curtas, contrações, sílabas sustentadas, melismas, backing vocals, ad-libs, repetições de refrão e trechos instrumentais; validar monotonicidade, sobreposição, cobertura, lacunas, drift, onset e divergência. Não inventar timestamps.
8. **Seleção sem média cega**: IAlignmentEngine/adapters + router baseado em idioma/modelo/hardware/corpus; comparar métricas e escolha; desacordo vira NeedsReview. Métrica lexical jamais é chamada de confiança acústica.
9. **Timeline canônica**: cue por palavra (start/end, texto original, índice de linha/ocorrência, fonte, engine/model/version, quality metrics, offset, recording fingerprint, status review). Derivar grupos visuais de 1–10 linhas; preservar configuração típica 3–5, 3 linhas no caso descrito.
10. **Antecipação de projeção**: alvo configurável de 1.000 ms antes do início de cada grupo; compensar latência real da saída e latência do player; apresentar próxima linha antes, sem adiantar a música. Timeline referenciada ao relógio de mídia real, não timer livre.
11. **Sincronismo do player**: tratar play/pause/resume/seek/speed/volume/ buffering/ troca de vídeo/ fim e reconexão. Usar posição do player e VideoId como chave; compensar drift e ressincronizar em seek/restart. Evitar repetição/duplicação de linhas.
12. **Projeção e fallback**: adapter de projeção (Lyravoxen/local/Holyrics integração suportada); não assumir API privada. Se baixa confiança, oferecer revisão manual e fallback seguro de letra não temporizada; não projetar letra errada automaticamente.
13. **Persistência/offline**: pacote coeso gravação + metadados + letra + timeline + engines/model IDs/licenças + hash; TTL opcional 7/14/30 dias conforme preferência; funcionar sem rede depois de preparado.
14. **Telemetria privada**: logs sem letra/mídia pessoal por padrão; permitir export de diagnóstico sem tokens, caminhos pessoais ou conteúdo confidencial.

## Padrão de um segundo e grupos de linhas
- Requisito do usuário: cada grupo da letra deve aparecer na projeção cerca de um segundo antes de começar a ser cantado; ao acabar o grupo atual, o seguinte já deve estar disponível.
- Tornar offset configurável (default 1.000 ms), com compensação por calibração de saída e opção de 0–3s.
- Não antecipar áudio, apenas texto na tela; lidar com três linhas simultâneas e mesmo offset para o grupo.
- Testes: introdução instrumental, pickup vocal, anacruse, palavra sustentada, melisma, pausa, repetição, refrão, ponte, final, playback com latência, seek para trás/frente e troca de faixa.

## IA multimídia e pesquisa
- Pesquisa: modo online WebView2, modo offline na biblioteca/index local; filtros por tipo, licença, idioma, fonte e data; download salvo na biblioteca com metadados e atribuição.
- Imagens: gerar, editar, variar, inpainting/outpainting e usar referências. Exibir dimensões, sampler/seed/modelo, prompt, arquivo final e histórico.
- Vídeo: texto/imagem para vídeo; selecionar duração, resolução, FPS, proporção; fila, progresso, cancelamento, preview, export; respeitar VRAM.
- Animações: interpolação, keyframes, movimento de câmera, loop, transições e composição; separar função de animação de texto-para-vídeo.
- Biblioteca visual offline: assets, miniaturas, tags, busca indexada, favoritos, projetos e limpeza segura. Offline só oferece capacidades que tenham modelos/recursos já baixados.
- Projeto preserva workflow e pins de versão, para reprodutibilidade. Importar/exportar workflow via botões; JSON validado/allowlist, nunca executar workflow arbitrário sem inspeção.
- Modo Online é opcional, com provedor/custo/termos/privacidade informados; não prometer grátis se serviço externo cobrar. Offline não chama rede.

## Matriz tecnológica e licenças (revalidar antes de cada release)
### Música
- mVocalToolkit: código MIT; engines e pesos têm licenças próprias — conferir engine.toml/model page de cada modelo.
- Qwen3-ASR: repo oficial QwenLM/Qwen3-ASR; código Apache-2.0 conforme registro; ASR declara português, singing voice e songs with BGM. Verificar licença exata dos pesos.
- Qwen3-ForcedAligner: upstream descreve alinhamento de speech, não presumir canto.
- WhisperX: código BSD-2-Clause; checkpoint wav2vec2 PT possui licença/model card próprios; validar canto.
- SOFA/HubertFA/TIFA/mRefiner: acessar via catálogo mVocalToolkit, verificar a licença específica do modelo e compatibilidade Portuguese antes de habilitar.
- turbo-lyrics: MIT no código; checkpoints registrados no upstream são Apache-2.0; modelo PT-BR e qualidade com backing vocal devem ser benchmarkados.
- MFA PT-BR: acoustic model e Brazilian dictionary CC BY 4.0 e treinados principalmente em fala; experimento comparativo, nunca assumir canto.
- Demucs/RoFormer: separação vocal opcional; verificar checkpoint e custo CPU/GPU.
- FFmpeg: build/licença variam conforme codecs habilitados.
- Não usar dependência AGPL ou CC-BY-NC como default redistribuível sem revisão e autorização.

### Imagem/vídeo
- ComfyUI Core GPL-3.0. Rever obrigações de distribuição; preferir runtime gerenciado baixado pelo usuário e avisos/atribuições corretas, sem incorporar indevidamente ao app proprietário.
- Wan2.2 código/modelos Apache-2.0 conforme licença oficial; avaliar tamanho e VRAM em hardware real.
- LongCat-Video pesos/código MIT conforme repo e model card; demanda alta de GPU/memória.
- Z-Image-Turbo e FLUX.2 Klein: candidatos; confirmar licença e uso do checkpoint exato antes de download/distribuição. Nunca inferir licença dos pesos pela licença do repositório.
- Templates ComfyUI: confirmar licença por arquivo/repo.
- Sem pacote base com dezenas de GB; modelos sob demanda com consentimento, estimativa de armazenamento e compatibilidade.

## Upgrade pelo botão "Verificar atualizações"
- Catálogo assinado/manifesto: id, versão semver, commit imutável, origem oficial, asset, tamanho, SHA-256/digest, assinatura, licença SPDX, dependências, idiomas/capabilities, hardware, app min/max, changelog, data e canal stable/beta/experimental.
- Clique pesquisa upstream (GitHub Releases/commits, Hugging Face model revisions e catálogos oficiais) e compara com versão instalada/pinned; mostrar melhorias, regressões, compatibilidade, espaço e licença.
- Separar update de app, runtime, engine, modelo, workflow, vocabulário e dicionário.
- Baixar para staging; validar TLS, digest e assinatura (TUF quando configurado); verificar archive traversal e tamanho; fazer smoke test isolado; promoção atômica; manter versão anterior e rollback.
- Não atualizar motor em uso; instalação exige consentimento. Auto-check pode notificar; não baixar modelos gigantes sem confirmação.
- Suportar canais stable (padrão), beta e experimental; pin por projeto; histórico e botão restaurar; atualização offline via pacote importado e verificado.
- Sem hash/digest oficial: avisar, confirmar estrutura e origem TLS; não fingir assinatura.
- Atualizador nunca executa código/modelos arbitrários sem allowlist e validação de procedência. Gerar SBOM/THIRD_PARTY_NOTICES.

## Segurança, privacidade e engenharia reversa
- Permitido: código aberto conforme licença, documentação, releases, issues, formatos públicos, APIs documentadas e interoperabilidade em interfaces autorizadas; análise black-box apenas do comportamento acessível e sem violar termos.
- Proibido: burlar DRM, login, paywall, rate-limit, assinatura, proteção técnica, endpoints privados, chaves ou dados sem direitos; copiar código proprietário.
- Restringir serviços locais ao loopback por padrão; token se acesso remoto for habilitado. Não expor 0.0.0.0 por padrão.
- Segregar runtime Musical, Visual, Pesquisa e Web; não deixar update visual alterar WhisperX nem vice-versa.
- Export diagnóstico sanitizado; controles claros de rede e armazenamento.

## Lotes máximos — execução incremental com dependências e gates
Cada lote é um bloco de trabalho pequeno, compilável, testável e registrado. Não criar commits concorrentes enquanto CI relevante está rodando; trabalhar em sequência para não cancelar validação.

### BLOCO A — Build e estrutura
A0 corrigir CS0104 (commit ee950f3 aplicado) e CI exata; A1 validar aliases e namespace lint; A2 auditoria de warnings/nullable/async; A3 paridade do Estúdio IA Principal/Equipe; A4 teste do fluxo Help/F1; A5 screenshot real do layout e comparação contra preview. Gate: build Windows verde no SHA exato e no outro variant.

### BLOCO B — Contrato comum de música
B1 inventário dos atuais pontos de entrada; B2 MusicPreparationOrchestrator e DTOs canônicos; B3 deduplicação/idempotência por faixa e fingerprint; B4 identity gate e resolução de versão; B5 fontes/licenças de letra; B6 cache de metadados/letra/timeline; B7 logs/diagnóstico sanitizados. Gate: testes unitários/contrato e regressão.

### BLOCO C — Transcrição/alinhamento
C1 interface ITranscriptionEngine; C2 Qwen3-ASR adapter local; C3 inventário dinâmico mVocalToolkit capabilities/models; C4 wrappers SOFA/HubertFA/TIFA por manifesto; C5 integração opcional mRefiner; C6 harness turbo-lyrics/CTC; C7 MFA Brazilian Portuguese baseline; C8 avaliação de G2P/pronúncias PT-BR; C9 pontuação calibrada separando lexical/acoustic/identity; C10 NeedsReview e fallback. Gate: corpus PT-BR e annotation set.

### BLOCO D — Timeline e projeção
D1 timeline por palavra/ocorrência/linha; D2 agrupar linhas e prévia de 1s; D3 compensação de latência; D4 adapter player clock e buffer; D5 play/pause/resume/seek/speed; D6 refrão/ocorrência repetida; D7 Holyrics/saída local; D8 fallback/manual correction. Gate: testes deterministic e playback real.

### BLOCO E — Integração dos três pontos
E1 Ao Vivo; E2 Próxima Música; E3 Pedidos; E4 Biblioteca offline; E5 prewarm/cache e troca automática; E6 falha de rede; E7 retomar job; E8 regression cross-flow. Gate: mesmo motor, timeline idêntica para mesma gravação e versão.

### BLOCO F — Evidência e qualidade musical
F1 harness in-app para 3 gravações; F2 duas anotações humanas independentes; F3 adjudicação; F4 duas execuções por áudio; F5 métricas median/P95, coverage, omissions, insertions, boundary error e drift; F6 CPU/RAM/VRAM/duration; F7 hardware antigo/sem AVX; F8 TESTAR REAL só habilitado quando artefatos/checklists estiverem prontos. Gate: atualizar score só com evidência e aceite físico.

### BLOCO G — Estúdio multimídia
G1 catálogo de pesquisa/licenças; G2 indexação offline; G3 biblioteca de imagens; G4 adapter ComfyUI robusto; G5 instalação/health-check/repair runtime; G6 workflow image; G7 workflow edit/ref; G8 video Wan adapter; G9 LongCat candidate benchmark; G10 animação/keyframe/interpolation; G11 fila/persistência/preview/cancel; G12 projetos e export. Gate: geração real com modelo instalado por hardware suportado.

### BLOCO H — Atualização de engines
H1 schema de manifesto; H2 UI de comparação de versões; H3 GitHub/HF providers; H4 digest/assinatura; H5 TUF metadata; H6 staging seguro; H7 promoção atômica; H8 smoke test; H9 rollback; H10 pin de versão/cache compartilhado; H11 logs/relatório/licenças. Gate: teste de update e rollback em versões de fixture; atualização real consentida.

### BLOCO I — Integração final/release
I1 espelhar lógica e testes nas variantes; I2 compilar Principal e Equipe; I3 validar Windows x64; I4 Portable ZIP; I5 installer; I6 screenshot e tutorial de testes; I7 atualizar scorecards e docs; I8 novo comando de retomada. Gate: artefatos reais de CI terminal e smoke tests.

## Critérios que não podem ser relaxados
- O mesmo motor de sincronismo deve ser chamado nos quatro fluxos; não implementar quatro alinhadores separados.
- Um segundo antecipado é requisito de projeção textual, não deslocamento do áudio.
- A versão musical precisa corresponder ao áudio; caso contrário NeedsReview.
- Letras/metadados do usuário preservados exatamente.
- Fail closed: se não há certeza, não publicar tempos falsos.
- Offline significa sem dependência de internet para o que já foi baixado; modo híbrido/online é explícito.
- Engine/model updates sempre opt-in, com compatibilidade/licença/integridade/rollback.
- Nenhuma nota 10/10 ou 100% por pesquisa, commit ou CI isolada.
- Não exigir PowerShell do usuário.
- Preservar os layouts existentes: Equipe rail à direita; Principal rail à esquerda. Nenhuma alteração visual global sem dependência provada.

## Próxima execução imediata
1. Confirmar CI para commit ee950f3.
2. Ler log da nova build; resolver apenas o próximo erro real sem redesign.
3. Auditar interface atual de sincronismo e todos os entry points; identificar exatamente onde conectar o orquestrador sem duplicar sistemas existentes.
4. Executar B1/B2 e testes de contrato.
5. Continuar lotes sequencialmente até obter gate real; registrar pendências e próximo SHA.

## Fontes primárias da pesquisa técnica
- mVocalToolkit: https://github.com/Megageorgio/mVocalToolkit (MIT; engines/pesos com licenças individuais; API local/jobs/catalog).
- Qwen3-ASR: https://github.com/QwenLM/Qwen3-ASR (Portuguese, singing/music claims; forced aligner é speech no README).
- turbo-lyrics: https://github.com/LoggeL/turbo-lyrics (MIT; CTC/vocal stem; pesos com licenças próprias).
- MFA: https://github.com/MontrealCorpusTools/mfa-models (portuguese acoustic + Brazilian Portuguese dictionary; CC BY 4.0).
- ComfyUI: https://github.com/Comfy-Org/ComfyUI (GPL-3.0; runtime/API modular).
- ComfyUI install docs: https://github.com/Comfy-Org/ComfyUI/blob/master/docs/installation.md (GPU vendor installers; portable caution).
- Wan2.2: https://github.com/Wan-Video/Wan2.2 (Apache-2.0 license file; evaluate resources).
- LongCat-Video: https://github.com/meituan-longcat/LongCat-Video (MIT code/model card; large model).
- TUF: https://theupdateframework.org/docs/overview/ and https://github.com/theupdateframework/python-tuf.
- Sigstore: https://www.sigstore.dev/ (verify signatures/provenance; integrate only with concrete signing flow).

Fontes consultadas em 2026-12-08; revalidar releases/branches/model cards/licenças no momento da instalação/atualização.


## Atualização da pesquisa de tecnologias — fonte upstream verificada em 2026-12-08
- mVocalToolkit upstream atual confirma integração por API local HTTP: GET /health, /capabilities, /engines, /languages, /models; POST /align, /pipelines/label, /refine, /separate; jobs com long-poll/WebSocket/cancelamento; catálogos dinâmicos e ambientes isolados por engine. SOFA, HubertFA, TIFA, WFL-ASR, MCFL e mRefiner são realmente listados no projeto; cada engine/peso precisa de sua licença individual. Fonte: https://github.com/Megageorgio/mVocalToolkit.
- Ajuste de arquitetura: antes de criar adapters duplicados, o Lyravoxen deve perguntar ao mVocalToolkit as capabilities/model catalog e selecionar modelo por idioma/hardware. O app pode manter catálogo próprio de versões, mas não deve assumir IDs fixos sem consultar upstream. Restringir localhost.
- Qwen3-ASR upstream atualizado: ASR declara fala, canto e músicas com BGM; Portuguese está na lista. README publicado em 2026 inclui benchmarks de Singing Voice (M4Singer, MIR-1k-vocal, Opencpop, Popcs); Qwen3-ASR 1.7B/0.6B pode ser transcritor de canto offline/streaming. Qwen3-ForcedAligner é explicitamente descrito para speech e continua não qualificado automaticamente para canto. Benchmarks do autor não substituem o conjunto de testes PT-BR do Lyravoxen. Fonte: https://github.com/QwenLM/Qwen3-ASR.
- Turbo-lyrics upstream confirma dois caminhos: letra conhecida alinhada diretamente a vocal stem, ou ASR + CTC wav2vec2. Inclui gate que rejeita alinhamento ruim e usa cache de emissões; modelo de português consta no conjunto de checkpoints permissivos. Candidato relevante como baseline adicional CPU após verificar modelo/terms. Fonte: https://github.com/LoggeL/turbo-lyrics.
- TUF specification vigente consultada como v1.0.37, modificada em 2026-10-08. Exige controle de versões de metadata, expiração, papéis e limites contra rollback; deve orientar atualização segura. Fontes: https://theupdateframework.github.io/specification/latest/ e https://theupdateframework.io/docs/metadata/.
- ComfyUI upstream recomenda Comfy Desktop para usuários comuns e alerta que Portable não é recomendado; há pacotes Windows separados para NVIDIA/AMD/Intel e exceção cu126 legacy para GTX 10 ou inferior. A escolha do runtime deve acompanhar suporte oficial vigente e não assumir uma única Portable para todas as GPUs. Fonte: https://github.com/Comfy-Org/ComfyUI/blob/master/docs/installation.md.
- LongCat-Video upstream declara licença MIT inclusive para pesos no model card/repositório; é candidato de alta demanda de recursos e não deve ser oferecido sem perfil GPU/VRAM validado. Fonte: https://github.com/meituan-longcat/LongCat-Video.
- Wan2.2 tem LICENSE Apache-2.0 publicada, mas os requisitos efetivos dependem do checkpoint, quantização, workflow e VRAM. Fonte: https://github.com/Wan-Video/Wan2.2/blob/main/LICENSE.txt.


## Auditoria de compilação A0 — Windows build #2934 (2026-12-08)
- Run `47988821431` no SHA `ee950f379231af9c01bbb954b03b3dc69845f7b3`: testes cloud SUCCESS, job build FAILURE, zero artefatos.
- O alias inicial do commit ee950f3 foi parcial. Erros fatais remanescentes: Orientation (WPF/WinForms), OpenFileDialog (WinForms/Microsoft.Win32), seis HorizontalAlignment.Left com resolução de membro incorreta e referências System.IO ausentes nos três serviços de catálogo/ComfyUI/mVocalToolkit.
- A0 corrige somente esses conflitos e imports. Avisos de nulabilidade/async/stackalloc ficam como revisão posterior e não devem ser ocultados.
- Não liberar o resultado mVocalToolkit para timeline/projeção por esta correção. B só inicia após CI verde; integração de saída exige parser de formato real, preservação de labels/ocorrências e validação NeedsReview.
- Progresso musical permanece 92/100.


## Evidência CI #2938 e correção A0 adicional — 2026-12-08
- Run #2938 no SHA `f619bbe960976dc6ba99672467dcb2ab79c57a6e`: testes cloud SUCCESS completos; build falhou por cinco CS0176 em propriedades de alinhamento WPF no arquivo MainWindow.AiStudioWorkspace.cs (linhas 554, 570, 584, 595, 651). Os imports System.IO e aliases de tipos não geraram novos erros; Restore/Rust/native build passaram.
- Correção mínima commitada em `f20e556589672b9a0350632c6cd095d04f78aba4`, qualificando as cinco propriedades. CI #2939 Run `47994097925` é a validação pendente.
- Workflow possui concurrency por branch e cancel-in-progress; evitar múltiplos commits de código antes da conclusão da CI.
- Contrato mVocalToolkit verificado diretamente no upstream: GET /languages retorna grupos com code e models; POST /align recebe input.items + model + language + output; GET /jobs/{id} retorna JobInfo; status finais done/failed/cancelled; result.items contém label.tiers com Interval(start,end,text,confidence) e files. A UI existente inicia/alinha e consulta job, mas ainda não converte resultado em WordCue/CueTimeline nem apresenta preview validado.
- Lote B deve implementar parse seguro de Label/tiers e TextGrid/JSON, identidade de gravação, correspondência de letra/ocorrências, monotonicidade, duração e confiança separada; preview isolado, NeedsReview obrigatório e aplicação explícita do usuário. Nenhum envio automático à projeção.
- Fonte primária: https://github.com/Megageorgio/mVocalToolkit (README, docs/API.md, api_models.py, server/app.py, jobs.py, pipelines/label.py). Código MIT; engines/pesos/datasets têm licenças próprias.
- Score permanece 92/100. Não pontuar integração parcial nem testes sintéticos como acurácia acústica.


## CI #2939 — A0 Equipe aprovado e pacote completo (2026-12-08)
- Run #2939 / `47994097925`, código SHA `f20e556589672b9a0350632c6cd095d04f78aba4`: COMPLETED / SUCCESS. Cloud-worker-tests e build Windows passaram. As cinco referências HorizontalAlignment remanescentes foram qualificadas; Restore, Rust/native, publish, asset integrity, cue timeline, portable e installer concluídos.
- Artefatos: Windows x64 ID `16138951151`, 88,074,840 bytes, SHA256 `5b2e805b18a0c13252831e9131dab7640f304f85db9f93c275e1f9cee0b993c7`; portable ID `16138199127`, 88,073,568 bytes, SHA256 `8fb786968905ed2de57e85f9083e9049f98714168abfe6e1e4b6b46260ee69be`; installer ID `16137184474`, 62,593,560 bytes, SHA256 `1a64715de793c68469c1dfbd5fbbd1e9ecfd542cdc4bab2718f0363a230bbe09`. Artefatos expiraram em 2027-03-08, se não removidos antes.
- Isso valida build/empacotamento da variante Equipe, não teste físico de instalação/projeção. Layout azul/rail direito preservado por escopo; ainda exige execução real em Windows 10/11 e teste Holyrics.
- Variante Principal: correção A0 commit `e55938ee6ea808925009e66e2e7054c7eed4d37e`; CI #2940 / run `47994444240` com cloud-worker-tests SUCCESS e build Windows ainda em execução na última leitura (Rust native em andamento). Não marcar Principal aprovada até run terminal e três artefatos.

## Protocolo obrigatório de retomada dinâmica — última compilação enviada pelo usuário
- Quando o usuário iniciar a próxima conversa com a última compilação/log/comando, não assumir que o texto é o HEAD atual. Consultar GitHub Actions para ambas as branches oficiais e localizar o run mais recente por branch e seu `head_sha`; validar run/jobs/status/conclusion, logs do job build e lista de artifacts.
- Ler antes de editar: `AGENTS.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/AI_STUDIO_MASTER_EXECUTION_PLAN.md`, `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`, `docs/AI_PLATFORM_AND_UPGRADE_ROADMAP.md`, `docs/AI_SINGING_ALIGNMENT_TECH_RESEARCH.md`, `docs/AI_STUDIO_PREVIEW_SPEC.md`, `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`, `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md` e este comando.
- Retomar a partir do SHA mais novo verificado, preservar lotes e resultados já aprovados; não repetir build aprovado sem mudança de código, não usar build de uma branch como prova da outra. Workflow tem `cancel-in-progress: true` por branch: não empilhar push de código enquanto CI estiver ativa.
- Ordem imediata: confirmar #2940 Principal; se verde, comparar/validar paridade de A0 e seguir lote B com engine PT-BR especializada; se falhar, corrigir somente erros reais do log.
- Lote B recomendado após A0 nas duas variantes: turbo-lyrics como engine opcional isolado, CPU, referência de letra conhecida sobre vocal stem, modo sombra, gate de qualidade, parser WhisperX-compatible e preview NeedsReview; manter WhisperX baseline e mVocalToolkit apenas para modelos realmente compatíveis. Testar Windows antes de distribuir; upstream turbo-lyrics não possui CI Windows.
- Restrições: não tocar `main`, não merge, não alterar Android/APK/DeX, não reverter layout aprovado. Principal = rail esquerdo; Equipe = rail direito. Paridade funcional com portagem seletiva, não copiar XAML.
- Score musical permanece 92/100 até corpus real com três gravações cantadas PT-BR autorizadas, duas anotações independentes e adjudicação por gravação, duas execuções por gravação e aceite físico Windows/Holyrics. Não inventar percentual.

### Comando curto para iniciar a próxima conversa
CONTINUE LYRAVOXEN WINDOWS IA EXATAMENTE DO GITHUB. BUSQUE A ÚLTIMA COMPILAÇÃO DE CADA BRANCH OFICIAL (feature/ai-sync-equipe-right e feature/ai-sync-original-left), IDENTIFIQUE SHA/RUN/STATUS/LOGS/ARTEFATOS E LEIA TODOS OS DOCUMENTOS DE CONTINUIDADE LISTADOS ACIMA. NÃO RECOMECE, NÃO REPITA BUILDS APROVADOS, NÃO TOQUE main/Android/APK/DeX E NÃO ALTERE OS DOIS LAYOUTS. CONCLUA A VALIDAÇÃO A0 NAS DUAS VARIANTES E AVANCE O MÁXIMO DE LOTES REAIS POSSÍVEL, PRIORIZANDO TURBO-LYRICS PT-BR EM MODO SOMBRA, TESTES WINDOWS/CPU, VALIDAÇÃO LEXICAL/ACÚSTICA E REVISÃO HUMANA. ATUALIZE MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md E ROADMAPS APÓS CADA MARCO. MANTENHA O SCORE 92/100 ATÉ EVIDÊNCIA REAL.


## Lote B1 — parser turbo-lyrics e suíte offline (2026-12-08)
- Commit de parser/tests: `c631db35493f1ab1a05deb059c8ea04ed7cceedf`. Primeiro run #2941 falhou somente porque a fixture WAV tentou gravar antes de criar a pasta temporária; não era falha do parser. Correção no commit `9debadddbadb1b4bd36d005572fd927e41fd3ed6` moveu `Directory.CreateDirectory(root)` para antes dos testes.
- CI #2942 / run `47995282775`, SHA `9debadddbadb1b4bd36d005572fd927e41fd3ed6`: cloud-worker-tests COMPLETED/SUCCESS. OfflineTests e C# static checks passaram, incluindo novos testes B1: gate, áudio idêntico, letra/acentos, repetição de refrão, score CTC separado de Confidence lexical, intervalo fora da duração e sobreposição. AI parity, worker, formulário e controle remoto móvel também passaram. Build Windows estava queued na última consulta; aguardar resultado terminal e artefatos.
- Parser `TurboLyricsAlignmentParser.cs` produz candidato não destrutivo, preserva ordem/repetições e marca `NeedsReview=true` sempre. Só considera elegível se gate, sequência lexical, identidade do áudio e timeline forem válidos. Não conecta nem aplica timeline.
- Próximo lote B2: serviço local isolado turbo-lyrics v0.1.0, commit upstream `6b5229ff22b2fb6b2d8b35b542c282f034aff8f2`, com Python 3.11, CPU, modelo wav2vec2 português já baixado pelo WhisperX em `WhisperXModels` (reutilizar, não duplicar 1.26 GB), cache offline e execução via EngineExecutorContract sem shell. O modelo é de ASR de fala/Common Voice, não treinado em canto; precisa teste real. Preferir vocal stem WAV; resultado permanece shadow/NeedsReview.
- Criar smoke workflow Windows para validar import/dependências e carregar modelo local em CPU, pois upstream turbo-lyrics CI oficial testa Linux/macOS e não declara Windows. Não assumir compatibilidade Windows até esse teste.
- Score permanece 92/100; parser sintético não acrescenta pontos de precisão acústica.


## Lotes adicionais de execução em ciclo máximo — retomada #2950 (2026-12-08)

### Ponto de partida verificado
- Branch Equipe: `feature/ai-sync-equipe-right`; HEAD exato `1ef138fb87edc9ffb5975865c69ba8d89b19437a`.
- Windows build #2950 / run `47998947125`: `completed/success`, commit `1ef138fb87edc9ffb5975865c69ba8d89b19437a`; jobs cloud-worker-tests e build concluídos com sucesso.
- Artefatos não expirados: Equipe Windows x64 ID `16140602747` (88,101,850 bytes); Portable ID `16140327309` (88,101,025 bytes); Installer ID `16140756030` (62,617,484 bytes). Validade informada: 2027-03-08.
- Commit #2950 separa `WordCue.Confidence` (correspondência lexical exata) de `WordCue.AlignmentScore` (score acústico/alinhamento devolvido pelo mVocalToolkit). A UI passa a rotular o último como score, não confiança.
- A CI verde prova build/testes automatizados apenas para Equipe e para este SHA; ainda não prova gravações cantadas reais, teste físico de Windows/Holyrics nem valida a variante Principal.
- `AGENTS.md`, o comando de retomada, plano mestre, progressão musical e política de release foram consultados. Os caminhos `docs/ANDROID_COMPLETION_ROADMAP.md` e `docs/CONTINUITY_AND_QUALITY_PROTOCOL.md` não existem nesta branch e ficam como lacunas explícitas; não presumir seu conteúdo.
- O workflow `.github/workflows/windows-build.yml` usa `cancel-in-progress: true` por branch e ignora Markdown em `push`. Não empilhar commits/pushes na mesma branch enquanto CI funcional estiver ativa; commit exclusivamente documental não dispara Windows build.
- Progresso musical permanece 92/100. Não conceder pontos por mera CI, parser, score lexical ou testes sintéticos.

### Regras operacionais desta execução
1. Preservar tudo que já funciona; mudança em comportamento existente somente quando necessária para um requisito explícito ou correção demonstrada por teste/bug reproduzível.
2. Cada recurso novo/alterado deve ser avaliado nas duas variantes Windows. A mesma funcionalidade deve existir no Controle Remoto, com UI e navegação atuais preservadas.
3. Toda mudança funcional deve receber documentação na Ajuda principal (F1/Ajuda) e documentação correspondente no controle remoto. Manter `tests/help_coverage.py` e testes da página remota como gates obrigatórios.
4. Antes de cada lote funcional: registrar intenção/arquivos no histórico e retomada conforme AGENTS; após o lote, registrar diff, CI exata, erros, solução, arquivos/commits, artefatos e próximo passo.
5. Não alterar geometrias, dimensões, margens, proporções, posições, ordem ou identidade dos layouts Principal à esquerda e Equipe à direita. Não copiar XAML entre branches.
6. Não mexer em `main`, não mesclar, não misturar Android/APK/DeX/PhoneBox/ArteMica/quizzes.
7. Não marcar capacidade como implementada só porque existe plano, catálogo ou protótipo. Só promover feature quando implementação, teste automatizado e smoke real pertinente forem comprovados.
8. Não executar loops infinitos nem ações cegas. Usar loops finitos, idempotentes, com limite de tentativas, timeout, cancellation, detecção de mudança de SHA e parada diante de erro; sempre serializar commits no mesmo branch para respeitar concurrency.

### Lotes novos — sequência executável

**Lote J0 — Estado e integridade de release (read-only)**
- Confirmar HEAD, workflow run, jobs, logs e artefatos de Equipe e Principal.
- Comparar nomes/tamanhos/expiração dos artefatos com política oficial; verificar que não há build de SHA antigo sendo confundido com o atual.
- Inspecionar status dos quatro entregáveis-alvo; identificar ausência de Principal e executar somente após determinar se existe run terminal aplicável.
- Gate: mapa de evidência por branch/SHA; sem escrita de código.

**Lote J1 — Separação lexical/acústica em todo o pipeline**
- Pesquisar todos os usos de `WordCue.Confidence`, `AlignmentScore`, `LexicalCoverage`, `AcousticConfidence` e rótulos de UI/relatórios.
- Garantir tipos nullability e convenção inequívoca: lexical match, alinhamento/score acústico bruto e confiança acústica calibrada são grandezas distintas.
- Nenhuma métrica bruta deve ser apresentada como probabilidade calibrada; ausência de métrica significa N/D, não zero inventado.
- Testar parser mVocalToolkit com campo confidence ausente, nulo, zero, NaN/infinito, score fora da escala, palavra com mismatch, texto exato, sequência fora de ordem e timeline inválida.
- Portar/validar na Principal; Help/F1 e remote help devem explicar a distinção.

**Lote J2 — Contrato e catálogo mVocalToolkit**
- Consultar capabilities/languages/engines/models em runtime, com timeout, cancelamento e resposta parcial segura.
- Mapear engine/modelo por idioma, tipo de áudio (speech/singing), capacidade e licença dos pesos. Não fixar IDs que o servidor não anuncia.
- Isolar catálogo e diagnósticos em serviço; localhost somente, sem expor endpoints para a rede.
- Testar servidor ausente, versão incompatível, HTTP 4xx/5xx, JSON incompleto, job expirado/cancelado e retorno com schema inválido.
- Manter resultados no modo preview/NeedsReview; não conectar automaticamente à timeline.

**Lote J3 — Alinhamento de canto em modo sombra (sem promoção automática)**
- Implementar harness comparativo para WhisperX, mVocalToolkit engines disponíveis e turbo-lyrics apenas quando serviço/fixtures já estiverem presentes.
- Reutilizar modelos em cache quando hash e revisão coincidirem; não duplicar downloads grandes nem baixar sem consentimento.
- Distinguir fala vs canto e classificar cada checkpoint por proveniência/licença/treino.
- Resultado comparativo: coverage lexical, alignment score bruto, fronteiras, monotonicidade, drift, omissions/insertions, duração e recurso consumido.
- Rejeitar consenso cego; discrepâncias ou baixa confiança ficam NeedsReview.
- Gate acústico requer 3 gravações autorizadas PT-BR, 2 anotadores independentes e adjudicação.

**Lote J4 — Player clock, prévia 1 segundo e timeline**
- Auditar fonte de relógio da mídia e sincronismo real de play/pause/resume/seek/buffer/reconnect/speed/volume/troca de faixa.
- Validar pré-entrada visual configurável (default 1000 ms, limite documentado) sem antecipar áudio.
- Cobrir anacruse, introdução instrumental, melisma, sustentação, pausa, refrão repetido, ponte/final e seek para frente/trás.
- Preservar offsets salvos e conteúdo original; correção sem evidência deve ser reversível e NeedsReview.

**Lote J5 — Orquestrador único e quatro entry points**
- Inventariar Ao Vivo, Próxima Música, Pedidos, Biblioteca offline e caminho de importação.
- Integrar/adaptar serviço comum existente sem construir alinhadores duplicados.
- Idempotência por VideoId + fingerprint acústico + versão/modelo + letra; mesma gravação gera o mesmo artefato de timeline.
- Não usar timestamp de uma versão diferente da gravação; dados ambíguos pedem revisão.
- Falha de rede deve degradar para modo offline disponível; preservar operações atuais.

**Lote J6 — Controle remoto e Ajuda como parte da entrega**
- Para toda ação musical/IA adicionada, localizar affordance correspondente no controle remoto atual e expor apenas funções seguras/necessárias ao telefone.
- Não redesenhar controles nem outras áreas remotas; manter autorização/token e loopback/rede conforme política.
- Adicionar HelpItem claro para cada fluxo/estado/erro e seção de ajuda remota.
- Exigir Help coverage + testes mobile/page + paridade dos contratos em ambas as variantes.

**Lote J7 — B2 evidência acústica in-app**
- Criar fluxo guiado dentro do app para selecionar 3 gravações autorizadas, letra exata, duas anotações humanas independentes, duas execuções por gravação e adjudicação.
- Coletar mediana/P95, coverage, omissions, insertions, boundary error, drift por seção/ocorrência, duração, CPU/RAM/VRAM e status de medida.
- Guardar pacote reproduzível com hashes e versão dos motores; sanitizar conteúdo pessoal por padrão.
- TESTAR REAL fica desabilitado até pré-requisitos reais estarem completos; nenhum score é promovido antes de evidência.

**Lote J8 — Gerenciador Upgrade seguro**
- Manifesto com versão imutável, origem, SHA/digest, assinatura quando publicada, licença do código e pesos, dependências, idioma, capabilities, hardware e changelog.
- Verificação opt-in; stable default e beta/experimental separados; staging, validação, smoke, promoção atômica, versão anterior e rollback.
- Nunca interromper engine em uso, sobrescrever silenciosamente, executar workflows arbitrários ou baixar dezenas de GB sem confirmação.
- Testes de rollback, downgrade, metadata expirada, hash inválido, arquivo malicioso/traversal e falha parcial.

**Lote J9 — IA multimídia sob demanda**
- Completar Pesquisa/Imagem/Vídeo/Animação apenas com runtime/modelo realmente instalado e compatível com hardware.
- Testar ComfyUI health/start/stop/queue/cancel/recovery e workflows allowlisted; vídeo exige perfil VRAM/armazenamento verificado.
- Separar runtime visual do runtime musical; offline não chama rede.
- UI não deve prometer saída se modelo/engine não está disponível.

**Lote J10 — Matriz final das duas variantes**
- Portagem seletiva de serviços/testes para Principal e Equipe.
- Comparar XAML protegido antes/depois e confirmar layouts esquerdo/direito preservados.
- Build e testes de cada SHA exato; gerar 4 artefatos padrão e revisar nomes, IDs, tamanho e expiração.
- Smoke test manual Windows 10/11 e Holyrics permanece pendente até executado fisicamente.

**Lote J11 — Fechamento e retomada**
- Atualizar scorecard ponderado somente com provas verificadas.
- Atualizar Ajuda, testes, roadmap, RETOMADA_ATUAL, MEMORIA_CONTINUA e comando.
- Produzir instrução de teste simples em português brasileiro e link da compilação mais recente.
- Gerar próximo comando apontando para último SHA/run/artifacts e lotes ainda abertos.

### Lógica de execução em ciclos/loops finitos
- Um ciclo pode processar vários itens independentes de auditoria/read-only em paralelo, mas alterações em arquivos dependentes e commits do mesmo branch devem ser serializados.
- Para cada branch, ciclo recomendado: (a) read-only audit; (b) escolher no máximo 1–2 lotes com dependências satisfeitas; (c) pre-registro documental; (d) implementar testes e código; (e) executar testes possíveis; (f) CI exata; (g) revisar artefatos e diff; (h) atualizar estado.
- Tentar novamente somente falhas transitórias identificadas, até 2 retries por ação, com backoff/timeout; nunca repetir write quando o resultado é incerto sem verificar HEAD.
- Parar quando: CI relevante ativa, falha não diagnosticada, requisito depende de dados físicos do usuário, próximo passo requer consentimento/compra/download grande, ou capacidade da sessão se esgotar. Ao parar, preservar checkpoint e comando de retomada.
- Objetivo: maximizar ações úteis por sessão, não maximizar número de chamadas sem qualidade ou criar builds redundantes.

### Comando de retomada atualizado
Ao receber uma compilação/log novo, verificar novamente os dois branches e iniciar no próximo lote não concluído; esta referência #2950 é um checkpoint histórico, não uma âncora imutável.


## Lote J12 — instalação transacional do runtime Turbo-Lyrics
- Criar venv em diretório staging único; nunca executar `--clear` diretamente sobre o ambiente ativo.
- Instalar dependências, verificar pip, carregar modelo PT-BR em CPU e validar fingerprint do checkpoint antes de promover.
- Promover staging com backup temporário do runtime anterior; atualizar manifesto de forma transacional; rollback do diretório e manifesto se qualquer etapa da promoção falhar.
- Serializar instalação/reparo e alinhamento com gate assíncrono compartilhado; cancelamento e timeout devem liberar o gate e limpar apenas staging.
- Testes offline para primeira instalação, substituição válida, staging inválido, falha na atualização do manifesto e preservação do runtime anterior.
- Aplicar em Equipe e Principal sem copiar XAML nem alterar geometria; executar Help coverage e testes remotos se os contratos/estados expostos mudarem.
- Não promover score musical: smoke Windows de modelo e controle negativo não provam precisão em canto PT-BR.


## Lote J13 — dependências reproduzíveis e proveniência do runtime
- Usar os logs das execuções CPU compatibility Windows #6 e #7 como evidência de resolução real; extrair versões efetivamente instaladas, sem inferir versão apenas da faixa de dependência.
- Substituir faixas flutuantes por conjunto versionado e reproduzível para Python 3.11/Windows CPU; considerar também dependências transitivas relevantes e compatibilidade do checkpoint.
- Gerar snapshot de dependências instalado (ex.: `pip freeze --all`) durante o staging e registrar SHA-256, versões, versão do Python, arquitetura, versão turbo-lyrics, commit upstream e revisão/hash do modelo no manifesto.
- Validar o snapshot antes da promoção; detectar runtime alterado/incompleto e oferecer reparar em staging sem apagar o motor ativo.
- Testar versões incompatíveis, dependência ausente, manifesto adulterado, upgrade com rollback e execução offline após instalação.
- Não elevar score musical: pinning/reprodutibilidade não demonstra precisão de canto.


## Lote J14 — recuperação após interrupção durante promoção
- Recuperar runtime/manifesto se o processo ou Windows for interrompido entre renomeações da promoção J12.
- Correlacionar diretório e manifesto `.rollback-<id>`; só restaurar pares completos e validar hashes/manifesto antes de marcar runtime preparado.
- Se o ativo estiver válido, preservar ativo e limpar backups órfãos somente após confirmação; se estiver incompleto, restaurar backup íntegro e mover restos para quarentena, sem apagar automaticamente.
- Não restaurar um diretório sem o manifesto correspondente; não escolher backup por nome apenas; nunca apagar a única cópia íntegra.
- Executar recuperação sob o mesmo gate que protege preparação e alinhamento; testes simulam interrupções antes/depois da troca do diretório, antes/depois do manifesto e durante limpeza.
- J14 depende de J12 aprovado nas duas variantes. Não alterar UI/layout nem timeline ao vivo.


## Evidência concreta para J13 — Windows CPU compatibility #6/#7
Ambas as execuções (#6 Equipe e #7 Principal) usaram Python 3.11.9 x64 e pip 26.3, resolveram o mesmo conjunto:
- torch 2.15.0+cpu; numpy 1.26.4; soxr 1.2.0
- faster-whisper 1.2.1; transformers 4.57.6; turbo-lyrics 0.1.0
- ctranslate2 4.9.2; onnxruntime 1.32.0; av 18.1.1
- huggingface-hub 0.36.2; tokenizers 0.22.2; safetensors 0.8.0
- protobuf 7.36.2; flatbuffers 25.12.19; fsspec 2026.9.0
- MarkupSafe 3.0.4; Jinja2 3.1.6; filelock 4.3.3; setuptools 84.2.1
- certifi 2026.11.20; charset-normalizer 3.5.3; colorama 0.4.6; idna 3.21; requests 2.34.2; urllib3 2.8.0
- mpmath 1.3.0; networkx 3.6.1; sympy 1.14.0; packaging 26.4; PyYAML 6.0.4; regex 2026.12.6; tqdm 4.70.1
Esta lista é o conjunto observado nos logs dos dois runners, não uma alegação de hash/wheel lock ainda. J13 deve materializar lock exato, verificar disponibilidade dos wheels e capturar `pip freeze --all`/SHA no manifesto.


## J12 concluído — CI e artefatos aprovados (08/12/2026)
- Código J12 Equipe: `4a30f195fe827d5e2a77572f72f2f7964a9a9cd8`.
- Windows build #2956 / run `48002525685`: COMPLETED/SUCCESS; `cloud-worker-tests` e `build` SUCCESS. OfflineTests, C# static checks, Help coverage, parity, source assets, evaluator, Worker, formulário público e página remota móvel passaram.
- Artefatos Equipe #2956:
  - Windows x64 ID `16140554635`, 88,104,097 bytes, SHA-256 `e5b016277f52d9470dd4e7a9e1d4620365c72b0b9569739fd04d4498a688e576`.
  - Portable ID `16141422809`, 88,102,683 bytes, SHA-256 `c0f7ad7e71824cf7deae80ed86107d94fc56debb783dac4512c9d2e91f794314`.
  - Installer ID `16141477885`, 62,616,757 bytes, SHA-256 `404674bfd0273d2868fb4983a6f761dbc430f8e47251bc15f3a991e32c779142`.
- CPU compatibility Equipe #6 / run `48001471192`: COMPLETED/SUCCESS; modelo CTC PT-BR carregado, FFmpeg/WAV decode e silêncio rejeitado.
- J12: ambiente staging, smoke test antes da promoção, backup/rollback, manifesto transacional e gate compartilhado entre preparação/alinhamento implementados; fixture de testes corrigido; imports explícitos corrigidos. CI não substitui teste físico de atualização/rollback em PC real.
- Score musical permanece 92/100; não há corpus cantado autorizado nem benchmark adjudicado.
- Próximo: iniciar J13 (lock de dependências e proveniência) somente com versões observadas em #6/#7, sem atualizar versões por inferência.



## J13 — implementação enviada e validação lock-specific em andamento (08/12/2026)
- Código J13 Equipe: `bdcf74827984f59ca7f1fafded803e61dd19c9bf`; adiciona lock Windows CPU exato, recurso embarcado, validação de versões, snapshot `pip freeze --all`, SHA-256 no manifesto schema 2 e detecção de lock/snapshot adulterados.
- Windows build #2958 / run `48005654506`: COMPLETED/SUCCESS, ambos os jobs aprovados. Artefatos:
  - Windows x64 ID `16144125026`, 88,107,552 bytes, SHA-256 `e5abeb2847e3a2a849130c2828ecc6a7b3e2591dea342613e3b931240b44f4d5`.
  - Portable ID `16143501542`, 88,105,361 bytes, SHA-256 `0c6f5ca49ee0d0e151ec148deeac4ed0c5ab7b21cac99d1c5fa1df1cb0349ba4`.
  - Installer ID `16143296648`, 62,618,072 bytes, SHA-256 `503d4768051c77c64d5ba2b2d7b6096f6bffccaf17f10a360169b199a4a4055c`.
- CPU compatibility #8 / run `48005654660`: SUCCESS, porém ainda executou o workflow antigo (dependências por faixa no Python global), portanto não valida o novo lock.
- Workflow CPU atualizado para consumir o lock no venv aninhado, validar todas as versões e carregar o modelo nesse mesmo ambiente. Commit de workflow: `79d59bc72b8bf5e93b2e592af50bf1b3b69bd317`.
- Execuções lock-specific atuais: Windows build #2960 / `48006521577` e CPU compatibility #10 / `48006521582`, ambas IN_PROGRESS na última consulta. Não marcar J13 concluído até ambas terminarem com sucesso e artefatos serem inspecionados.


## J13 — dependência ausente identificada no lock-specific Windows CPU #10
- CPU compatibility #10 / run `48006521582` falhou ao carregar CTC porque o lock não continha `typing-extensions==4.16.0`; logs mostram que huggingface-hub 0.36.2 e torch 2.15.0+cpu exigem esse pacote.
- A etapa de validação de versões imprimiu sucesso porque o lock omisso não era detectado; `pip check` imprimiu a dependência ausente, mas o PowerShell não propagou o código de saída do processo nativo antes de seguir para o modelo.
- Correção pré-registrada: incluir `typing-extensions==4.16.0` no lock, validar o pacote na lista e fazer cada chamada pip do workflow verificar `$LASTEXITCODE` imediatamente. Não confiar apenas em `$ErrorActionPreference` para comandos nativos.
- CPU compatibility Principal #11 / `48006545930` ainda estava em execução na última consulta; acompanhar seu resultado. Build Windows #2960 / `48006521577` também estava em andamento; não fazer novo push até terminar, pois a concorrência de build cancela execuções anteriores.
- J13 não está aprovado até lock + `pip check` + carga de modelo em venv aninhado passarem nas duas variantes.


## J13 — lock específico validado em Windows CPU (08/12/2026)
- CPU compatibility Equipe #12 / run `48007390931`: COMPLETED/SUCCESS usando venv aninhado e lock do repositório. Logs confirmam pip 26.3, todas as versões do lock incluindo `typing-extensions==4.16.0`, `WINDOWS_CPU_DEPENDENCY_LOCK_OK`, `WINDOWS_CPU_TURBO_LYRICS_MODEL_LOAD_OK`, `WINDOWS_FFMPEG_WAV_DECODE_OK` e `WINDOWS_SILENCE_NEGATIVE_CONTROL_REJECTED`.
- CPU compatibility Principal #13 / run `48007473291`: COMPLETED/SUCCESS com os mesmos sinais de validação e mesmas versões.
- O PowerShell agora verifica `$LASTEXITCODE` após cada instalação e `pip check`; o teste offline também confirma que o lock contém `typing-extensions==4.16.0`.
- Gates CPU/lock J13 passaram nas duas variantes. Windows builds lock-specific #2962 / `48007390581` e #2963 / `48007473252` ainda estavam em execução na última consulta; aguardar sucesso e inspecionar os seis artefatos antes de fechar J13.


## J13 concluído — lock de dependências e proveniência validados (08/12/2026)
- Código final Equipe: `5fcee874ff5590dfae663269845b208715097de0`.
- CPU compatibility #12 / run `48007390931`: COMPLETED/SUCCESS no venv aninhado, com lock versionado, pip 26.3, `typing-extensions==4.16.0`, validação de todas as versões, pip check, carregamento CTC PT-BR, FFmpeg/WAV e rejeição de silêncio.
- Windows build #2962 / run `48007390581`: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe #2962:
  - Windows x64 ID `16144615788`, 88,107,549 bytes, SHA-256 `fe3fd8f0eb7959f6517557db1545bd855e9f2b2919c5d3749585a9ad6979be55`.
  - Portable ID `16144058645`, 88,105,478 bytes, SHA-256 `ca02e5eb2692feb8b9482b2d8fe44e8e1b04d15eb22ebcb6c74fa32955331d19`.
  - Installer ID `16144741090`, 62,618,903 bytes, SHA-256 `6a852fb5ceca51e31f4bac7aa625aa2b6ce44a931fbf6f2aac631a20667f6618`.
- Manifest schema 2 registra SHA-256 do lock e snapshot `pip freeze --all`, além do perfil CPython 3.11 / Windows x64 / pip 26.3. `IsPrepared` recusa lock/snapshot ausentes ou alterados.
- O workflow de compatibilidade foi atualizado para usar o mesmo venv aninhado do aplicativo, lock versionado e checagem explícita de exit codes.
- J13 aprovado nas gates CI/CPU; não representa prova de precisão acústica em canto real. Score permanece 92/100.
- Próximo lote: J14 recuperação após interrupção no meio da promoção transacional; pré-registrado, ainda não implementado.



## J14 — correção de compilação pré-registrada (08/12/2026)
- Windows build #2964 / run `48008826211` falhou no OfflineTests antes do build Windows: `TurboLyricsRuntimeManifest` expõe a propriedade `Version`, não `EngineVersion`. O novo método `IsRecoverableRuntimePair` usou o nome incorreto.
- Correção limitada: comparar `manifest.Version == EngineVersion`; manter a validação de source commit, modelo, Python, lock e snapshot.
- CPU compatibility Equipe #14 / run `48008826314` permanece em execução e não compila o C# helper; acompanhar separadamente.
- Não declarar J14 aprovado até testes offline e Windows build passarem nas duas branches, além de verificar cenários de recuperação.


## J14 — recuperação após interrupção implementada; validação parcial
- Código Equipe: `a3b76796e86dbfedaa75051fd97e6745596a482c`; correção do nome da propriedade do manifesto aplicada (`Version`).
- Run Windows #2966 / `48009496821`: cloud-worker-tests COMPLETED/SUCCESS; OfflineTests passou incluindo cenários J14 (runtime novo inválido em quarentena, restauração de manifesto isolado, limpeza segura quando ativo íntegro e preservação de backup incompleto). Job build Windows ainda estava em execução.
- CPU compatibility #16 / `48009496705`: COMPLETED/SUCCESS, lock, modelo CTC, FFmpeg/WAV e controle negativo.
- J14 ainda precisa de build Windows aprovado e validação específica do filesystem Windows.

## Lote J15 — executar testes transacionais também no Windows
- Acrescentar ao job Windows build uma execução de `tests/Lyravoxen.OfflineTests` em Windows antes de publicar artefatos.
- Cobrir as mesmas operações de rename/move, quarentena e recuperação no filesystem Windows/NTFS, além do teste Ubuntu já existente.
- Não alterar layout nem código funcional; gate adicional de compatibilidade Windows.


## Lote J15 — gate transacional nativo Windows/NTFS (08/12/2026)
- Meta: executar os mesmos OfflineTests que cobrem J12/J14 em Windows antes de publicar o aplicativo. O job Ubuntu já executa a suíte; isso não valida semântica de File.Move/Directory.Move/quarentena no NTFS.
- Mudança mínima planejada: inserir um passo no job `build`, após Setup .NET (ou após Restore), chamando `dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj -c Release`. Nenhum arquivo de produção, XAML, layout, player ou timeline será alterado.
- Gate: sucesso em cloud-worker-tests (Ubuntu), OfflineTests no Windows, WPF publish, asset integrity, TimelineTests, portable ZIP e installer; obter três artefatos por variante.
- Sequência: Equipe primeiro, depois Principal; aguardar CI terminar antes de atualizar a próxima branch devido a `concurrency.cancel-in-progress=true`.
- Critério de aceite: recuperar manifesto isolado, recuperar par íntegro, quarentenar runtime novo inválido, limpar backup somente quando ativo válido e preservar backup incompleto no runner Windows. Capturar saída de teste e SHA/run correspondentes.
- J15 não aumenta score musical. Score permanece 92/100 até corpus cantado PT-BR autorizado, dupla anotação independente, adjudicação, métricas e teste físico Windows/Holyrics.


## J16 — testes adversariais de recuperação transacional
- Executar em ambas as variantes os casos: sufixo de diretório/manifesto divergente (nunca correlacionar nomes diferentes), múltiplos backups (ignorar o candidato mais recente inválido e restaurar o par íntegro válido), runtime ativo válido com manifesto órfão (limpar somente par completo e preservar órfão), e todos os backups inválidos (preservar integralmente o material de recuperação).
- Escopo inicial somente `tests/Lyravoxen.OfflineTests/Program.cs`; não alterar `AtomicRuntimePromotion.cs` neste lote. Se algum teste mostrar falha real, registrar e abrir lote corretivo separado antes de mudar produção.
- Validar em Ubuntu e Windows/NTFS na Principal e Equipe, com os quatro artefatos portáteis/instaláveis correspondentes.
- Não avançar score musical (92/100); os cenários são de confiabilidade de atualização/recuperação, não de precisão acústica.


## J17 — validação de topologia dos caminhos de promoção atômica
- Dependência: J16 aprovado nas duas variantes.
- Fazer `AtomicRuntimePromotion.Promote` rejeitar antes de qualquer alteração quando diretório staging, diretório ativo, manifesto staging e manifesto ativo não compartilham o mesmo diretório-pai/volume, ou quando staging/active ou manifest staging/active colidem como caminho.
- Cobrir manifestos staging/ativo externos e colisões com asserts de preservação de runtime/manifesto. Preservar caso válido e rollback já existentes.
- Escopo mínimo: helper `AtomicRuntimePromotion.cs` e `tests/Lyravoxen.OfflineTests/Program.cs`; sem UI/layout/player/timeline. Portagem seletiva para Principal/Equipe.
- CI deve executar OfflineTests em Ubuntu + Windows NTFS e gerar os três artefatos por variante. Score musical continua 92/100.


## J16 — aprovado nas duas variantes (08/12/2026)
- Equipe SHA `9478b0fe246ece2b36e1885e4663e3029590f07b`, run #2970 / `48071437950`: cloud-worker-tests e Windows build SUCCESS. OfflineTests Ubuntu e Windows/NTFS passaram; TimelineTests, publish, portable e installer concluídos.
- Principal SHA `21fe6c950ab4005dae52825e681618b3114eb1b2`, run #2971 / `48071449185`: cloud-worker-tests e Windows build SUCCESS. OfflineTests Ubuntu e Windows/NTFS passaram; TimelineTests, publish, portable e installer concluídos.
- Os seis artefatos, IDs e SHA-256 estão registrados em MEMORIA_CONTINUA.md nas duas branches. J16 foi exclusivamente testes; produção e layouts não mudaram.

## J17 — guard de topologia de caminhos em andamento
- Implementar validação antecipada de que staging directory, active directory, staging manifest e active manifest compartilhem o mesmo diretório-pai/volume.
- Rejeitar staging/active iguais e colisões entre manifestos antes de qualquer move.
- Testes de falha devem comprovar que diretórios/manifestos existentes permanecem intactos. Manter o caminho válido sob mesmo pai.


## J18 — preservar backup incompleto depois da promoção
- Dependência: J17 validado nas duas variantes.
- Corrigir a limpeza de `AtomicRuntimePromotion.Promote`: só remover diretório e manifesto quando ambos formarem o backup correspondente; manter diretório/manifesto órfão quando faltar a outra metade; se Directory.Delete falhar, não excluir o manifesto correspondente.
- Testar sucesso da promoção com runtime ativo sem manifesto e com manifesto ativo sem diretório; garantir que os artefatos incompletos permaneçam. O caso normal com par completo deve continuar limpando com segurança.
- Escopo mínimo: helper e OfflineTests; Ubuntu + Windows/NTFS; sem alteração visual. Score musical permanece 92/100.


## J17 — aprovado nas duas variantes (08/12/2026)
- Equipe SHA `e8498ef69f07c362c88b778ecacc571b9d4d95da`, run #2973/`48072881316`: cloud-worker-tests e build Windows SUCCESS; OfflineTests Ubuntu/NTFS, timeline e os três artefatos passaram.
- Principal SHA `0bc98969b95c3ca162a67bed572fdc49174f65c2`, run #2975/`48072903839`: cloud-worker-tests e build Windows SUCCESS; OfflineTests Ubuntu/NTFS, timeline e os três artefatos passaram.
- Seis IDs e SHA-256 de artefatos registrados em MEMORIA_CONTINUA.md.

## J18 — preservar backups incompletos após promoção
- Implementação ativa. Limpar backup somente se o diretório e o manifesto da mesma transação existirem juntos; não deletar a outra metade se uma limpeza falhar.
- Casos novos: diretório rollback sem manifesto e manifesto rollback sem diretório devem permanecer após promoção válida; par completo continua sendo limpo.
- Escopo: AtomicRuntimePromotion.cs + OfflineTests/Program.cs; Ubuntu e Windows/NTFS em Principal/Equipe. Sem alteração visual. Score 92/100.
