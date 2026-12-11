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
