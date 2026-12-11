> Antes de continuar, leia `AGENTS.md` e siga o protocolo de continuidade obrigatório deste repositório.

# Despacho consolidado dos lotes 14A–14F — 10/12/2026

## Auditoria do estado existente
- **14A:** `SignedAlignmentEngineTrustProvider` já verifica ECDSA, validade, revogação, hashes de payload e evidências de licença. Sem trust anchor/manifesto legítimo de fornecedor, produção permanece deny-by-default.
- **14B:** clientes/parsers WhisperX e mVocalToolkit existem; falta adapter elegível atestado pelo 14A, gravação cantada PT-BR autorizada e holdout anotado independentemente.
- **14C:** `ChromaSubsequenceAligner`, `PlaybackReferenceAlignmentService`, `PlaybackReferenceMapper` e `VocalToInstrumentalAnchorMapper` existem como descoberta/diagnóstico. Não criam autorização de projeção. O booleano `IndependentlyExtracted` em `AcousticAnchorPair` é autodeclarado e não prova origem; deve ser substituído/condicionado por evidência de sessão verificável.
- **14D:** base de detecção de capacidades existe; faltam medições físicas em Intel i5 e Xeon.
- **14E:** `AuthorizedSingingCorpusManifestValidator` valida manifesto, hashes, pares, partições, caminhos e duas anotações independentes mais adjudicação. Fixtures não são corpus real autorizado.
- **14F:** gate E2E está especificado, mas depende dos gates predecessores.

## Despacho único
1. **14A — Trust:** não duplicar verificador; integrar apenas manifesto/anchor legítimos. Engines sem trust continuam bloqueadas.
2. **14B — Alinhamento vocal:** completar adapter somente para engine elegível; preservar fallback; separar confiança lexical/acústica; abster sem áudio/licença/proveniência.
3. **14C — Transferência:** validar sessão (producer/version/method, SHA vocal, SHA playback e SHA do artefato), preservar ocorrência/repetição, monotonicidade, escala e não extrapolação; saída NeedsReview.
4. **14D — Hardware:** medir i5/Xeon, ISA, CPU/RAM/VRAM, RTF, latência, mediana/P95 e fallback; não inferir medições da CI.
5. **14E — Corpus:** usar somente gravações com direitos/consentimento verificáveis, holdout pré-registrado por música/arranjo, duas anotações e adjudicação. Não enviar mídia privada ao repo público.
6. **14F — E2E:** executar após todos os gates anteriores; validar playback, seek/restart e projeção Holyrics com aceite humano.

## Estado honesto do pacote
14A BLOCKED (anchor/manifesto real); 14B PARTIAL/BLOCKED (adapter elegível + gravação autorizada); 14C PARTIAL/BLOCKED (proveniência real de eventos); 14D BLOCKED (medições físicas); 14E PARTIAL/BLOCKED (corpus real); 14F BLOCKED (dependências anteriores).

## Regras transversais
- Principal-first; não tocar `main`, Equipe, Android/APK/DeX, XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback.
- Uma CI consolidada por pacote; conferir Actions ativas antes de push e aguardar terminal antes de novo push.
- Não declarar sincronismo real por build verde, fixture, adapter simulado, parser ou cromagrama sintético. Não elevar score acústico de 92/100 sem holdout real adjudicado.
- Dependência externa ausente deve ficar BLOCKED com motivo explícito; não inventar evidência.

**Próxima ação de código:** revisar referências de `AcousticAnchorPair`, implementar proveniência de sessão validada sem quebrar compatibilidade/fallback, adicionar testes de provider ausente, sessão cruzada e hash divergente e rodar CI consolidada.


## 11/12/2026 — Retomada após Windows build #3621 e próximo lote de evidência

- Entrada do usuário: CI #3621 / run `48721687471`, commit `2fe0c0b54e4ac5c767eadc1f1364d0568171cfcb`, status COMPLETED/SUCCESS. A execução passou em 6/6 jobs: Cloud Worker, Playwright de Controle Remoto/formulário público, sync Windows, sync Ubuntu 24.04, build Windows/artefatos e FlaUI Principal.
- A branch Principal avançou após o SHA do run para HEAD `abb01986363a624a6ffac49a6f2170e42c5ac13f`, por commit documental `docs(sync): checkpoint 14F.2 segment builder and CI evidence`. Não existe commit de código posterior ao #3621 no HEAD consultado.
- 14F.2: `VocalReferenceSegmentBuilder` e quatro testes passaram; valida agrupamento seção/estrofe, recusa de ocorrência única, rejeição de limites sobrepostos e intervalos inválidos. Artefatos do #3621: Principal portable `16490153820`, installer `16490044388`, x64 `16489994228`.
- Auditoria do caller: o painel AI Studio seleciona WAV vocal e playback em arquivos separados, valida SHA antes/depois e integridade do SHA vocal contra prévia CTC, extrai cromagramas temporais com `LocalAudioFingerprintService.ExtractTemporalChromaFrames`, usa revisão da letra e proveniência dos dois streams, cria sessão incremental e chama `VocalPlaybackIncrementalSessionOrchestrator`. Saída permanece somente candidate/NeedsReview; nenhum cue/timeline/projeção é modificado.
- Limite do caller: a extração é local e síncrona em Task.Run; o extractor injetado no orquestrador retorna frames pré-extraídos. Não há ligação demonstrada a worker independente para geração dessas âncoras nem validação de qualidade com corpus. Não chamar isso de validação acústica adjudicada.
- Busca na árvore do HEAD não encontrou WAV/FLAC/MP3 nem corpus real. `docs/14E_PTBR_AUTHORIZED_CORPUS.md` confirma que protocolo está pronto, mas gravações com direitos/consentimento, holdout por música e duas anotações + adjudicação ainda precisam ser fornecidos. 14E e o gate acústico 14F permanecem BLOCKED/NOT VALIDATED por insumo externo.
- 14C: `AcousticAnchorCandidateProducer`, `SignedAcousticAnchorPairEvidenceTrustProvider`, `VocalToInstrumentalAnchorMapper` e o validador canônico de artefato estão implementados. O produtor gera artefato unsigned candidate-only; mapper legado ignora o booleano `IndependentlyExtracted` e exige evidência por evento, hash do artefato, identidade de sessão comum e ECDSA verificada por provider. Sem chave pública confiável do fornecedor, não promover confiança.
- Lacuna automatizada: o runner `tests/PlaybackReferenceMapper.Tests/Program.cs` executa chroma, mapper simples, extração WAV, alignment service, sessão incremental e segment builder, mas o csproj não inclui `AcousticAnchorCandidateProducer.cs`, `VocalToInstrumentalAnchorMapper.cs`, `SignedAcousticAnchorPairEvidenceTrustProvider.cs` nem os contratos de confiança relacionados. Nenhuma mudança foi feita nessa auditoria.
- Próximo micro-lote proposto: acrescentar ao projeto de teste links para os serviços de evidência existentes e um conjunto isolado de testes de contrato para artefato canônico (hash/schema/identidade/cobertura), sessão cruzada, adulteração, provider ausente, assinatura ausente/expirada/revogada e abstenção fail-closed. Usar somente chaves efêmeras geradas no próprio teste, nunca apresentá-las como trust anchor de produção.
- Pré-condições do lote: baseline dos seis jobs #3621 permanece certificado; não repetir #3621 inteiro sem mudança. Antes do commit de código, pré-registrar plano e arquivos em RETOMADA_ATUAL/MEMORIA_CONTINUA; manter saída candidate-only/NeedsReview e não alterar player, scheduler, cues, timeline, projeção, sync manual/fallback, XAML/layout, Android/APK/DeX, Team ou main.
- Estado acústico oficial permanece 92/100; não aumentar por CI/fixtures. Principal-first continua em vigor; Equipe só depois da validação integral Principal e portagem seletiva.


### Adendo 14C.1 — inconsistência semântica entre hash de artefato e fingerprint do anchor (11/12/2026)

- A revisão do produtor e mapper identificou dois valores distintos: `EvidenceArtifactSha256` identifica o JSON canônico completo; `FeatureFingerprintSha256` identifica os frames/fontes do evento individual.
- O produtor expõe os dois campos separadamente em `AcousticAnchorCandidateEvent`, mas o mapper atualmente exige `AcousticAnchorPair.FingerprintSha256 == EvidenceArtifactSha256` e, em seguida, `Evidence.FingerprintSha256 == AcousticAnchorPair.FingerprintSha256`. Já o validador de artefato compara `Evidence.FingerprintSha256` com o `FeatureFingerprintSha256` do evento canônico. Essas três igualdades são incompatíveis para hashes distintos.
- Correção proposta e pré-registrada: o campo legado `AcousticAnchorPair.FingerprintSha256` terá semântica única de fingerprint por evento e será comparado a `Evidence.FingerprintSha256`; a vinculação do documento completo permanecerá exclusivamente em `EvidenceArtifactSha256`/SHA passado para `MapWithArtifact` e no ECDSA assinado. O builder de teste deve usar `candidate.FeatureFingerprintSha256`, não o hash do artefato.
- Não relaxar nenhuma barreira: SHA do JSON canônico, session/producer/method, source/target audio hashes, event IDs, timestamps, similaridade/margem, ECDSA, chave revogada/expirada, mesma sessão, monotonicidade, escala, cobertura e sem extrapolação permanecem exigidos.
- Esta correção é apenas para tornar coerentes os campos criptograficamente distintos; não cria trust anchor, não assina em produção e não autoriza timeline/projeção. Resultado continua MappedForReview/NeedsReview.
- Próximo código: corrigir a comparação única no mapper e corrigir o fixture; adicionar teste de fingerprint divergente e executar CI consolidada após #3627 liberar a fila. Não alterar UI, player, timeline, cue ou branch Equipe.


### 14C.1 — diagnóstico #3637 e correções do fixture (11/12/2026)

- #3637 falhou: os dois runners de sync rejeitaram o fixture canônico porque os anchors foram enviados sem Evidence tipada. A suíte foi corrigida para construir evidência vinculada ao artefato e ao fingerprint por evento.
- O cloud-worker também rejeitou o fixture legado 14C.4: o anchor usava o hash do artefato no lugar do fingerprint individual. Program.cs agora usa FeatureFingerprintSha256.
- #3638 confirmou Windows e Ubuntu SUCCESS, mas cloud-worker FAILURE por usar SHA anterior à correção de Program.cs; Playwright ainda estava em execução. #3639 e #3640 cancelados por commits posteriores.
- HEAD de código antes dos commits de documentação: 61d67f9b4b848db41052a779292d1e5e0d56d1b5. A próxima execução deve validar esse HEAD mais os commits documentais; não inferir sucesso de runs cancelados/intermediários.
- Teste adicional verifica que substituição do fingerprint individual é rejeitada, independentemente do hash do artefato.
- Sem alteração de confiança: EvidenceArtifactSha256 = hash do JSON canônico; FeatureFingerprintSha256 = fingerprint individual; assinatura ECDSA continua exigida para confiança. O produtor permanece unsigned/candidate-only; resultado não aplica automaticamente.
- Não alterar trust anchors de produção, UI, player, scheduler, cues, timeline, projeção, Android, main ou Equipe. 14C.1 só fecha após CI integral verde. 14E/14F continuam NOT VALIDATED sem gravações autorizadas e adjudicação; score acústico permanece 92/100.


## 11/12/2026 — checkpoint #3645 e despacho de aceleração paralela

- CI #3645 / run `48755777089` / SHA `b64a1381017e04c342af1dc0b97b1c813fe9ab1d`: SUCCESS 6/6 (sync Windows, sync Ubuntu, Cloud Worker, Playwright, Windows build/Qwen3/offline/native AdBlock/artifacts e FlaUI Principal). Certifica somente os gates automatizados executados.
- Estratégia e catálogo operacional: `docs/ACCELERACAO_PARALELA_AGENTES_E_DEVICE_FARMS_2026-12-11.md`.
- Agentes a avaliar em workspaces isolados: Codex Cloud, Claude Code, GitHub Copilot coding agent e OpenHands. Nenhum acesso/instalação é presumido; revisar diffs e não permitir merges automáticos.
- Testes web: Playwright sharding e BrowserStack Automate. WPF nativo: VMs Windows independentes + FlaUI (BrowserStack/Sauce browser cloud não substituem execução nativa WPF). Mobile: Google Developer Device Platform Device Run, BrowserStack App Automate ou Sauce Labs somente quando o build mobile for escopo autorizado.
- Não contratar/acionar serviços pagos sem aprovação. Medir o ganho real antes de afirmar 80–90%.
- Próxima atividade: preparar matriz de shards e evidências em tarefas isoladas, sem modificar player, scheduler, cues/timeline, projeção, fallback, layouts, Android/APK/DeX, main ou branch Equipe.
