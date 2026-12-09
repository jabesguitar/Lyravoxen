# Auditoria do produtor acústico real — lotes 14A–14E (09/12/2026)

> Antes de qualquer alteração, leia e cumpra [AGENTS.md](../AGENTS.md). Este documento é um registro de auditoria, não uma aprovação funcional.

## 1. CI de referência #3263

- Run: 48235308774; branch: `feature/ai-sync-batch-13c-current-session-guard`; SHA: `0fbe6d9339e82dba6fc7d84ea3f7681a02a09220`.
- `cloud-worker-tests`: COMPLETED / SUCCESS (job 148068804670).
- `build`: COMPLETED / SUCCESS (job 148069561917).
- Artefatos:
  - `Lyravoxen-Equipe-Windows-x64`: ID 16251822332; 88,231,650 bytes; SHA-256 zip `8d1e78475c5330f8e2018f1c238a3914e589b2824cff8c62b0b9857480606680`.
  - `Lyravoxen-Equipe-Windows-x64-portable`: ID 16250619675; 88,228,929 bytes; SHA-256 zip `97b1c26486d4f518d8bd0e2687c1c2c0a5dfa0e554785de69950f2ea68a3948f`.
  - `Lyravoxen-Equipe-Installer-Windows-x64`: ID 16252044596; 62,692,217 bytes; SHA-256 zip `85f36e3efd4671ab514e49ecf5fe379a21c9765deff3657db31d9d5f03eed17a`.
- Logs confirm os passos de teste offline, cue timeline, build, pacote portable, Inno Setup e verificação dos três artefatos concluíram sem erro fatal.
- Avisos não bloqueantes observados: CS8604 em `LyricEngineShadowComparisonService.cs:62` (argumentos possivelmente nulos para comparação de timelines); CA2014 em `WaveAudioMetadataReader.cs:49,62` (stackalloc dentro de loop); avisos de depreciação Node/punycode e identificador Inno `x64`. Não foram corrigidos neste checkpoint porque não são necessários ao escopo 14A e não se deve ampliar o diff sem relação demonstrada.

## 2. O que os logs realmente provam

- Os testes D1 aceitam/rejeitam manifestos e WAV PCM sintéticos para integridade, formato, duração, paths e licença. São testes de contrato/validação, não execução de separador em gravação real.
- N7 testa o orquestrador com adapters de teste, concorrência e modo shadow. Isso valida o scheduler/contrato, não a qualidade de uma engine de canto.
- N6 testa o pacote de evidências com casos positivos/negativos e provider falso. O próprio log afirma: `N6 permite testar a política com provider falso; isso não comprova sincronismo real`.
- N8.4a mede concordância lexical e explicitamente não transforma concordância lexical em aprovação acústica ou WordCue.
- Nenhum passo da CI #3263 executou alinhamento WhisperX/mVocalToolkit em gravação PT-BR autorizada, nem comparou vocal de referência com playback instrumental.

## 3. Caminho de execução encontrado

### WhisperX

- `WhisperXForcedAlignmentClient.TryAlignConfiguredAsync(audioPath, lyrics)` chama worker local/offline e retorna `LexicalCoverage`, `Words`, `AlignmentScore` por palavra quando presente, e recursos.
- O worker `tools/whisperx-aligner/align.py` carrega o áudio recebido, usa o modelo português fixado e alinha a letra em CPU.
- `MainWindow.AiSyncProfiles.SaveAiSyncDraftProfileAsync` chama esse cliente com `targetVideo.LocalPath` e a letra atual. Quando o resultado passa nos checks lexicais/timeline, os tempos entram no rascunho, mas o perfil continua `NeedsReview`.
- A cobertura lexical e os scores CTC não são confiança acústica calibrada. A execução no áudio atualmente selecionado não representa uma referência vocal separada.

### mVocalToolkit

- `MVocalToolkitClient` oferece health/catalog, POST `/align`, consulta/cancelamento de job no loopback `127.0.0.1:8765`.
- `MVocalToolkitResultParser` produz preview de revisão; comentário do próprio parser declara que o gate de produção não está habilitado sem benchmark humano de canto PT-BR.
- No caminho auditado de gravação/aprovação de perfil em `MainWindow.AiSyncProfiles.cs`, não foi encontrada chamada a esse cliente nem ligação do resultado ao orquestrador/status remoto. Não inferir integração por existir a classe.

### Orquestrador, stems e comparação

- `AutonomousAlignmentOrchestrator` executa apenas adapters elegíveis com identidade/licença/hash e trust provider; opções padrão são `ShadowOnly = true`. Na integração inspecionada, não foi localizado registro de adapter de produção.
- `AutonomousAlignmentContracts.cs` exige identidade de áudio/letra, idioma, duração, timeline, proveniência de métricas, calibração, atestado confiável e holdout. Os contratos não produzem essas evidências.
- `VocalStemManifestValidator` valida manifesto e arquivos WAV PCM já existentes; não executa separação.
- `VocalAlignmentComparisonService` compara timelines já temporizadas e mede mediana/P95/máximo/drift; não alinha áudio, não altera cues e não aprova resultado.

## 4. Decisão técnica por lote

| Lote | Estado nesta auditoria | Motivo / próxima ação |
|---|---|---|
| 14A | BLOQUEADO para integração produtiva | Falta confirmar/registrar engine real de produção com trust provider e métricas acústicas/temporais calibradas. Não converter WhisperX lexical coverage ou CTC bruto em aprovação. |
| 14B | BLOQUEADO | Não há pipeline comprovado de referência vocal separada → mapa temporal de subsequência/eventos → playback instrumental. Não copiar timestamps crus nem criar mapa linear por duração. |
| 14C | PENDENTE | Executar regressão visual real de Equipe/Dark/Light e revisar diffs de XAML/layout; não houve captura visual nem teste manual nesta auditoria. |
| 14D | PARCIAL / PENDENTE | Há detecção de capabilities e política de workers, mas CI não é matriz real em CPUs/arquiteturas/RAM físicas. |
| 14E | BLOQUEADO POR ENTRADA EXTERNA | Não há gravações autorizadas, letras de referência e anotações independentes disponíveis nesta sessão. O runbook continua preparado, não executado. |

## 5. Ações proibidas para fechar os bloqueios

- Não criar adapters simulados/fakes e chamá-los de engines.
- Não marcar alinhamento como funcional por testes estáticos, fixture, compilação ou CI verde.
- Não usar WhisperX em instrumental vazio de voz como se fosse alinhamento vocal de referência.
- Não usar CTC bruto, LexicalCoverage ou score lexical como probabilidade de precisão temporal.
- Não aprovar transferência de referência para instrumental sem identidade do arranjo, mapa temporal e medição de erro.
- Não aumentar score ou percentual de progresso sem evidência medida.

## 6. Próxima ação objetiva

1. Auditar `WhisperXSetupService`, manifesto/model hash e caminho de configuração local para identificar como um adapter real pode ser confiavelmente atestado.
2. Auditar o endpoint/contrato real do mVocalToolkit e a disponibilidade/licença/hash de modelos de canto PT-BR instalados; não assumir que health/catalog equivale a resultado válido.
3. Definir a fonte de referência vocal e a origem do playback instrumental como duas identidades de áudio distintas, ambas com SHA-256/duração/proveniência.
4. Implementar apenas quando os contratos e o trust provider reais estiverem disponíveis; manter NeedsReview até calibração/holdout e revisão humana.
5. Solicitar as gravações autorizadas e anotações do usuário para 14E; não inserir áudio/letra protegidos no Git.

**Resultado:** esta auditoria não declara nenhum lote 14A–14E concluído e não modifica engine, player, projeção, layout, sync manual, fallback, Android ou main.


## 7. Complemento da auditoria — trust, manifesto e resolução temporal

- A árvore `src/Lyravoxen.Desktop` não contém implementação concreta de `IAlignmentEvidenceTrustProvider` nem `IAlignmentEngineTrustProvider`; os providers encontrados no teste são `TestAlignmentEvidenceTrustProvider` e `TestAlignmentEngineTrustProvider`, com regras hardcoded para nomes de teste/hashes fictícios. Não podem ser registrados como providers de produção.
- `TechnologyEngineRegistry` é explicitamente metadata-only: valida metadados e hash de payload quando chamado, mas não executa engines, não verifica assinatura independente e não implementa trust provider do benchmark.
- `WhisperXSetupService.IsValidOfflineManifest` confere status/language/device/model/offline/path, mas não valida `model_directory_sha256`, `model_file_count` ou `model_total_bytes` que `verify_model.py -HashModelFiles` grava. O manifesto também não fixa o hash do script `align.py`. Portanto, a instalação verificada offline não é ainda uma atestação de confiança de engine para N6/14A.
- `LocalAudioFingerprintService` produz 48 segmentos de cromagrama (mais hash grosseiro de 12 segmentos) e descreve a comparação DTW como candidate-only. A resolução temporal desse fingerprint não pode ser reutilizada como mapa de cues palavra a palavra; é necessário um extrator de sequência musical de maior resolução, alinhamento de subsequência e validação independente.
- O teste N6 com `TestAlignmentEvidenceTrustProvider` pode produzir `Approved` apenas para fixture sintética; o log nomeia explicitamente o caso como não comprovação de sincronismo real. O teste N7 usa adapters de teste com hashes constantes `a*64` e `b*64`.

### Ação técnica 14A antes de integração produtiva
1. Corrigir verificação do manifesto local para conferir hash agregado, contagem/bytes e identidade do worker; incluir hash do worker no manifesto e validá-lo contra o payload instalado.
2. Definir trust provider independente para licença/hash de código e pesos, sem permitir que o próprio adapter se auto-ateste.
3. Registrar versão/revisão/hash exatos do modelo e origem/licença; o catálogo de licenças atual permanece pending para vários componentes.
4. Construir adapter real para referência vocal somente depois dos gates anteriores; produzir candidato NeedsReview, nunca aprovação automática sem benchmark/holdout confiável.
5. Não considerar o manifesto local como atestado de calibração: benchmark PT-BR independente continua obrigatório.

**Situação complementar:** 14A segue bloqueado para promoção produtiva; 14B segue sem mapa temporal de alta resolução. Este complemento é investigação documental, não implementação nem validação musical.


## 09/12/2026 — Fechamento CI #3265 / sublote 14A.1

- Branch Equipe: `feature/ai-sync-batch-13c-current-session-guard`.
- Commit funcional: `647cbb0e163e8be586416bfdf8908f587d4ef4fd` — `fix(sync): harden WhisperX manifest fingerprint edge cases`.
- CI #3265 / run 48239365412: COMPLETED / SUCCESS; `cloud-worker-tests` SUCCESS; `build` SUCCESS. CI #3264 / run 48238595967 também SUCCESS.
- Artefatos #3265 publicados e verificados: Windows x64 ID 16254092009, 88,235,500 bytes, SHA-256 `c73acadfeb75a9118e74fd2da8ee23fa8550f739c42e2fa71ada2dc4cf40c6a7`; Portable ID 16253907298, 88,233,452 bytes, SHA-256 `9f60950bfe893258261b8667632a314106dd634f1120f4de1692cb1a420d08f1`; Installer ID 16254107127, 62,706,073 bytes, SHA-256 `0774afdb181899b1218fd1082cab888e23c5514d85e2e23b09b126b8e7e72346`.
- 14A.1 implementado: `WhisperXRuntimeAttestationValidator` valida modelo/idioma/device/offline, caminho exato, SHA-256 agregado dos pesos, quantidade/bytes, SHA-256 do `align.py`; rejeita pesos/worker alterados e diretório vazio. `verify_model.py` grava o hash do worker e o script PowerShell passa `--worker-script` no OfflineVerify. Testes C# e Python passam.
- 14A.1 é integridade local do payload, NÃO assinatura independente, NÃO trust provider de produção, NÃO calibração e NÃO prova de sincronização acústica. O parser/alinhador real ainda não está ligado à autoridade de validação/projeção.
- CI logs mantêm N6 bloqueado sem trust provider configurado; o teste com provider falso explicitamente não comprova sincronismo real. D1 usa WAV/stems sintéticos. N7 usa adapters de teste e permanece shadow-only. Nenhum áudio PT-BR autorizado foi alinhado nesta CI.
- Avisos não bloqueantes: CS8604 em `LyricEngineShadowComparisonService.cs:62` e `ProjectionWindow.xaml.cs:113,120,146`; CS8602 em `MainWindow.AiSyncProfiles.cs:154` e `MainWindow.xaml.cs:1191,1521,1536,1544,1804,1839`; CS8629 em `MainWindow.LyricsEditor.cs:988`; CS4014 em `MainWindow.HolyricsWordSlides.cs:90,125` e `MainWindow.xaml.cs:2977,3274,4708`; CS8604 em `MainWindow.Requests.cs:387`; CA2014 em `WaveAudioMetadataReader.cs:49,62`; Node punycode/url.parse e Node 20 deprecation; Inno Architecture `x64` deprecation. Não foram corrigidos por estarem fora do escopo desta subetapa.
- O diff funcional da subetapa toca somente validator WhisperX, scripts/manifesto e testes; nenhum XAML/layout, player, projeção, sync manual, fallback, Android ou main foi alterado.
- Reclamações e aceite foram relidos em `docs/USER_ACCEPTANCE_FAILURE_REGISTER_2026-12-09.md` e issue #159. Os três ciclos anteriores de "pronto para teste real" não são aceites como validação. Commit de UI `8487aab` é ancestral do checkpoint #3263; não reiniciar nem descartar o trabalho visual anterior.
- Próxima ação: 14A.2 — implementar trust provider independente com licença/hash/revisão de código e pesos e benchmark/holdout calibrado; somente então registrar adapter de produção. 14B precisa extrator musical de alta resolução e mapa temporal de subsequência vocal→instrumental. 14C requer captura visual/manual; 14D matriz física; 14E aguarda gravações autorizadas e anotações independentes.
- Não declarar percentual. Score histórico 92/100 continua legado não revalidado. Não usar CI/build como aceite musical.



## 09/12/2026 — Revisão corretiva do 14A.2 e estado CI #3272
- A primeira implementação 14A.2 (commits b437b56 e 1683e8e) adicionou allowlist local fail-closed, mas revisão constatou que não havia raiz externa provisionada nem consumidor operacional no orquestrador. Para não deixar um mecanismo de aparência de confiança sem raiz real, foi removida a política e seus testes.
- Commits de retirada: b853593f8831a2262eb1c932747b922c0f453634 (remove política de trust não conectada); d59d6556a3aed3b8e24577a1d9b3ab8b13b60f1b (remove testes correspondentes). A atestação local 14A.1 e a integração opt-in 14A.3 foram preservadas.
- 14A.2 fica BLOQUEADO para provider de produção até que uma raiz criptográfica independente seja provisionada (chave pública/assinatura verificável ou allowlist revisada, externa à configuração do adapter) e integrada ao consumidor real. Não inventar assinatura nem declarar allowlist configurada.
- 14A.3 ainda está no branch HEAD e inclui TryValidateAttestedOfflineManifest opt-in e testes de compatibilidade: manifesto legado passa no validador antigo; manifesto legado sem fingerprints não obtém atestação; manifesto com hashes corretos passa no caminho novo. A CI #3268 foi cancelada porque pushes posteriores acionaram cancel-in-progress; seus jobs cloud/build aparecem CANCELLED, não é falha do código e não valida o HEAD.
- Novo workflow #3272 / run 48305207122 foi criado para SHA d59d6556a3aed3b8e24577a1d9b3ab8b13b60f1b. No último check, cloud-worker-tests IN_PROGRESS (job 148307716974); build ainda não havia concluído. Aguardar status terminal e logs. Não declarar 14A.3 concluído até CI SUCCESS no SHA exato.
- O ciclo deve separar três estados: (a) integridade local de payload 14A.1 = implementada Equipe/Principal; (b) integração opt-in 14A.3 = código enviado, aguardando CI; (c) trust provider independente 14A.2 = bloqueado por ausência de raiz externa.
- Baseline não mudou: WhisperX legado opcional/offline, rota ativa, NeedsReview, engines, player, cues, projeção, sync manual, fallback, remoto, Principal/Equipe e Dark/Light intactos. Sem main, sem Android, sem merge.
- Próxima ação: validar #3272; depois 14B.1 contrato de mapa vocal→instrumental com fonte vocal e playback como gravações distintas, anchors musicais e mapa monotônico com gaps/ocorrências e abstention; sem timestamps crus ou alinhamento linear por duração.
- Score acústico permanece sem atualização; 92/100 é legado não revalidado. Nenhuma CI/fixture é validação musical real.



## 09/12/2026 — Correção de CI #3272 e nova validação #3273
- CI #3272 / run 48305207122 (SHA d59d6556a3aed3b8e24577a1d9b3ab8b13b60f1b) terminou FAILURE em Test offline media service; build foi SKIPPED. Logs exatos: Program.cs continha referências residuais a WhisperXIndependentTrustPolicy/WhisperXTrustPolicy (CS0103/CS0246) após a retirada deliberada da proposta de trust policy sem raiz externa. Não foi falha do validador 14A.1 nem da integração opt-in.
- Corrigido somente tests/Lyravoxen.OfflineTests/Program.cs, removendo o bloco residual de 2.346 caracteres. Commit: 4b385b3bd1fa6586aae6180928c2ab21740de319.
- CI #3273 / run 48305478796 foi iniciada no SHA exato 4b385b3. No último check: cloud-worker-tests IN_PROGRESS, job 148308649496, passo Test offline media service IN_PROGRESS; passos anteriores de continuidade e setup .NET SUCCESS. Ainda sem resultado terminal.
- 14A.2 continua BLOQUEADO para provider de produção até haver raiz criptográfica independente provisionada e ligada a consumidor real. A proposta in-code foi removida e não deve ser ressuscitada sem raiz real.
- 14A.3 permanece no branch como método opt-in TryValidateAttestedOfflineManifest em WhisperXSetupService, preservando IsValidOfflineManifest legado. Seus testes cobrem manifesto legado aceito no caminho antigo, legado recusado como atestação e manifesto com hash/model worker completo aceito. Aguardando #3273 para validação.
- 14A.1 (integridade local) continua validada na Equipe #3265 e Principal #3266. Não é autenticidade independente nem prova acústica.
- Diff corretivo: somente OfflineTests/Program.cs. Sem engines, setup legado, player, UI/layout, manual sync, fallback, projeção, remoto, Android ou main.
- Próxima ação: aguardar resultado terminal de #3273; ler log se falhar. Se SUCCESS, encerrar 14A.3 como integração opt-in de infraestrutura e avançar para 14B.1 (contratos de mapa vocal→instrumental) antes de 14B.2.
- Score acústico não atualizado; 92/100 permanece legado não revalidado. CI, testes sintéticos ou build não são aceite acústico.



## 09/12/2026 — Correção de escopo 14A.3 e CI #3273
- Revisão verificou que TryValidateAttestedOfflineManifest era apenas wrapper interno sem consumidor operacional, e os testes pretendidos de integração não estavam presentes na versão efetiva de Program.cs da branch. Para evitar API morta ou declarar compatibilidade não testada, o wrapper foi removido.
- Commit de remoção: 2cce17db332a96914e458a36ca0726fa469beffd (WhisperXSetupService.cs). IsValidOfflineManifest e PrepareAsync continuam intactos. 14A.3 retorna a PENDENTE para integração ponta a ponta, com pré-registro próprio exigido antes de recomeçar.
- A CI #3273 / run 48305478796 foi iniciada no SHA anterior 4b385b3bd1fa6586aae6180928c2ab21740de319; Cloud SUCCESS, inclusive offline tests e mobile remote page. Build Windows estava em teste transacional offline, ainda IN_PROGRESS no último check. O commit 2cce17d foi enviado durante a execução e portanto #3273 não valida o HEAD novo.
- Aguardar estado terminal de #3273; se o push cancelar, tratar CANCELLED e criar uma nova CI para o HEAD final. Não assumir build/artefatos sem confirmação.
- Estados corretos: 14A.1 integridade local de payload validada Equipe #3265 e Principal #3266; 14A.2 provider independente de produção BLOQUEADO por ausência de raiz confiável externa; 14A.3 integração completa PENDENTE; CI #3273 Cloud SUCCESS e build ainda sem conclusão no checkpoint.
- Não alterar IsPrepared, PrepareAsync, manifesto legado, engines, NeedsReview, player, cues, projeção, manual sync, fallback, remoto, UI, layout, Android ou main.
- Próxima ação após CI terminal: escolher entre (a) pré-registrar implementação completa 14A.3 com consumidor real e teste de migração, ou (b) priorizar 14B.1 (contratos de mapa vocal→instrumental) como pré-registrado em 6bd39f3d4c5c3844aae1e1658cd725aba11dfa20. Não reintroduzir wrapper sem integração.
- Sem alteração de score acústico ou percentual. 92/100 segue valor histórico não revalidado.
