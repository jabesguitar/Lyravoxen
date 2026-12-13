# 14A — Trust independente para engines de alinhamento

**Branch:** `feature/ai-sync-original-left` (Principal)
**Estado em 10/12/2026:** verificador criptográfico implementado e coberto por testes; provisionamento de trust anchor de produção e manifesto real continuam pendentes. Promoção de engines permanece bloqueada até existir autoridade legítima.

## Implementação confirmada no HEAD 314d850

- `SignedAlignmentEngineTrustProvider.cs` implementa verificação ECDSA/SHA-256 de manifestos, importação de trust anchors SPKI fornecidos pelo host, validade temporal, revogação, validação de licenças/evidências e recomputação de hashes de código/modelo.
- `AutonomousAlignmentOrchestrator` exige `IAlignmentEngineTrustProvider` e só considera elegíveis adapters cujas capacidades, licenças, hashes e identidade coincidam com a declaração confiável.
- `tests/Lyravoxen.OfflineTests/Program.cs` contém testes com chave efêmera para assinatura válida e cenários negativos (ausência de anchor, revogação, expiração, assinatura/chave/identidade/licença/hash inválidos).
- `WhisperXRuntimeAttestationValidator` verifica integridade local do payload WhisperX; isso não substitui a proveniência assinada nem prova precisão acústica.
- `MVocalToolkitClient` consulta um serviço local em loopback, submete jobs e consulta seu estado. `MVocalToolkitResultParser` valida identidade do áudio, correspondência lexical e timeline, mas retorna somente preview de revisão: `ProductionGateEnabled=false`, `NeedsReview=true`.

## Limite que não pode ser removido por código fictício

O verificador criptográfico existe, mas a auditoria não encontrou configuração de produção com chave pública legítima, manifesto emitido por autoridade independente e inventário/licenças verificadas dos payloads reais. Não inserir chave inventada, assinatura de teste, licença presumida ou trust anchor efêmero no pacote de produção. Sem configuração válida, a política deve continuar deny-all.

## Critérios restantes para fechar 14A

1. Definir owner/autoridade legítima que assina manifestos e controla a chave privada fora do repositório.
2. Provisionar a chave pública SPKI por canal de release/configuração revisado e documentado.
3. Emitir manifesto assinado que vincule engine ID/versão, model ID/revisão, origem imutável, hashes reais de código/worker/modelo, plataformas, capacidades e licenças/evidências SPDX.
4. Validar a cadeia em instalação limpa e confirmar que alteração de payload, chave revogada, expiração ou licença pendente resulta em abstention.
5. Manter confiança de engine separada da qualidade acústica: trust não equivale a precisão em canto PT-BR.

## Próxima execução

- Não duplicar o verificador já existente.
- Integrar o cliente mVocalToolkit com ciclo de vida completo do job (health/catalog → submit → poll/timeout/cancel → parser), mantendo resultado em revisão.
- Fazer o orquestrador consumir apenas adapter cuja identidade/hash/licença possa ser atestada pelo trust store legítimo; enquanto esse provisionamento não existir, registrar `engine_manifest_trust_provider_missing`/`engine_manifest_untrusted` e não promover.
- Avançar em paralelo apenas no harness de avaliação e nos diagnósticos de transferência, sem declarar alinhamento real até haver áudio autorizado e ground truth independente.

## Evidência e estado

- Última compilação informada: Windows build #3496, run 48596590233, commit 314d850, SUCCESS.
- O commit #3496 corrigiu somente o import `System.IO` no validador do corpus; não altera a capacidade acústica.
- Score acústico permanece 92/100 conforme o registro existente; não elevar sem resultados reais adjudicados.


## Auditoria de integração Principal — 12/12/2026

- A UI `MainWindow.AiStudioWorkspace.cs` instancia `MVocalToolkitClient` para verificação manual do runtime, envio manual de job, consulta manual de status e cancelamento manual. O parser exibe preview e mantém gate de produção desabilitado.
- A mesma UI instancia `VocalPlaybackIncrementalSessionOrchestrator` para o caminho diagnóstico vocal→instrumental, mas não instancia `MVocalToolkitTrustedHostComposition` nem `AutonomousAlignmentOrchestrator`.
- Busca nos partials principais `MainWindow.AiPreparationIntegration.cs`, `MainWindow.AiQuickPanel.cs`, `MainWindow.AiStudioWorkspace.cs`, `MainWindow.AiSyncProfiles.cs` e `MainWindow.xaml.cs` não encontrou caller de produção para a composição mVocalToolkit confiável. Portanto, a composição de engine autônomo continua implementação de serviço/contrato, não caminho operacional conectado à UI.
- O ciclo de job completo (health/catalog → submit → polling com timeout → parser → cancelamento em falha) existe no `MVocalToolkitAlignmentEngineAdapter`, mas não está conectado à UI. Não duplicar cliente, parser ou orquestrador; eventual integração deve reutilizar esses serviços e continuar shadow/review-only.
- Bug identificado e corrigido em `cff9f9a`: `MVocalToolkitClient.CheckAsync(token)` agora captura `TaskCanceledException` somente quando o token caller não foi cancelado; cancelamento solicitado propaga `OperationCanceledException`. Teste Offline pré-cancelado incluído; CI #3882 valida.
- A integração confiável permanece bloqueada por ausência de trust anchor/manifesto legítimo provisionado pelo host. Não contornar esse bloqueio com chave efêmera, autoassinatura local ou promoção automática.

## Auditoria 14A — 13/12/2026

- A composição confiável permanece fail-closed. `SignedAlignmentEngineTrustProvider` valida manifesto ECDSA/SHA-256, validade, revogação, licenças e hashes; `SignedAcousticAnchorPairEvidenceTrustProvider` valida assinatura do artefato acústico e schema v2.
- `MVocalToolkitTrustedHostComposition` recebe trust anchors SPKI e manifesto do host; não há provisionamento de produção identificado nem call site operacional na UI para a composição confiável.
- `WhisperXRuntimeAttestationValidator` só verifica integridade local do payload/modelo/worker; não substitui assinatura independente nem comprova qualidade acústica.
- O AI Studio produz CandidateEvidence unsigned em revisão; não promove para `VocalToInstrumentalAnchorMapper`. Não fabricar chaves, signer, trust anchor ou manifesto.
- Nenhum teste/CI substitui a autoridade externa necessária. O bloqueio de confiança é separado da validação acústica: candidato pode ser avaliado com ground truth, mas não promovido.
- Auditoria auxiliar Claude Sonnet 5.5 read-only registrada na issue #165; issue concluída. Issue #162 continua aberta.
