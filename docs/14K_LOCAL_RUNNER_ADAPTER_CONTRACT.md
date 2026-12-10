> Protocolo obrigatório: seguir AGENTS.md, RETOMADA_ATUAL.md e MEMORIA_CONTINUA.md. Este documento especifica o próximo lote; não altera produção nem autoriza engine selection.

# 14K — Contrato proposto para runner local atestado

## Estado atual confirmado

- O WhisperXForcedAlignmentClient executa o worker Python local/offline e valida hash do modelo e do script.
- O SingingAlignmentEvaluationOrchestrator injeta ISingingAlignmentLocalRunner, mas não existe implementação concreta dessa interface encontrada na árvore auditada.
- A interface atual recebe apenas caminho WAV e letra exata. O orquestrador compara Candidate.RecordingId com o RecordingId do manifesto autorizado, mas esse ID não é fornecido ao runner.
- O instalador atual usa pip install whisperx e PyTorch CPU sem lock de versões. O manifesto offline atual atesta caminho, modelo, hashes e worker, mas não atesta de forma suficiente a revisão exata das dependências nem a licença/termos de uso do modelo.
- O perfil de engine exige ModelRevision imutável, ModelSha256, RuntimeId, LicenseId e LicenseVerified. Nenhum desses campos pode ser inventado a partir de um nome de pasta ou de uma configuração booleana.

## Bloqueios que impedem wiring seguro

1. **Identidade/proveniência:** runner precisa receber o RecordingId autorizado, SHA-256 esperado, duração/sample rate e identidade da revisão da letra; não pode inferir RecordingId de caminho local.
2. **Runtime reprodutível:** instalar pacotes sem versões fixadas não fornece revisão imutável; é necessário lock aprovado, snapshot de versões instalado e hash do lock.
3. **Licença:** verificar licença do código WhisperX, modelo específico, pesos e dependências; gravar identificadores e fonte de verificação. Não tratar LicenseVerified=true fornecido pelo chamador como prova.
4. **Attestation:** fingerprint precisa vincular worker, pesos, lock, runtime Python/PyTorch/WhisperX e configuração CPU/offline.
5. **Semântica de saída:** WhisperX retorna palavras e score de forced alignment; score não deve ser convertido em AcousticConfidence calibrada. LexicalConfidence também deve permanecer null salvo calibração independente.
6. **Cancelamento:** propagar cancellation token e timeout, encerrar árvore de processos e preservar abstention em caso de runtime indisponível.
7. **Isolamento:** execução candidate-only; nenhuma escrita em scheduler, player, timeline definitiva, cues ou projeção.

## Contrato aditivo proposto

Antes de implementar, introduzir um objeto de contexto imutável para execução com, no mínimo:
- RecordingId e AudioSha256 obtidos do manifesto autorizado e do verificador de integridade;
- LyricRevisionId e LyricSha256;
- identificador do modelo, revisão imutável e SHA-256;
- RuntimeId derivado de snapshot verificável de Python, PyTorch, WhisperX, dependências e lock;
- LicenseId/referência e evidência verificável de compatibilidade de licença;
- hash do worker e fingerprint de attestation;
- caminho WAV local e letra exata somente na memória do processo, sem gravá-los em receipt/log.

O orquestrador deve construir o contexto a partir do pacote já validado e passá-lo ao runner. O runner não escolhe nem substitui engines e não pode fabricar valores de provenance. Se qualquer campo obrigatório estiver ausente, retorna abstention/NotMeasured com reason code estável.

## Sequência proposta de lotes

- **14K.3A-3n:** adicionar o contrato/contexto tipado e testes unitários do binding manifesto→runner, mantendo a interface antiga disponível até uma migração aditiva revisada. Não ligar worker ainda.
- **14K.3A-3o:** especificar e validar lock fechado do runtime e relatório de licenças/model card, sem atualizar pacotes automaticamente nem fazer downloads no CI.
- **14K.3A-3p:** implementar adapter local somente depois de 3n/3o aprovados, com testes de processo/cancelamento, attestation e CandidateOnly.
- **14K.4:** ensaio local com gravações autorizadas e ground truth independente; não usar fixtures como prova.

## Proteções

Não modificar WhisperXForcedAlignmentClient, align.py, setup existente, configuração/seleção de engine, UI, player, scheduler, WordCue definitivo, sincronismo manual, fallback ou projeção nesta fase de especificação. Não enviar WAV/letra ao GitHub. A ausência de corpus autorizado mantém métricas acústicas como **NÃO MEDIDAS** e score oficial 92/100.
## Auditoria de licenças e versão — 10/12/2026

- O repositório oficial m-bain/whisperX declara licença BSD-2-Clause; o pyproject atual da branch principal exibe versão 3.8.7rc1 e dependências com intervalos amplos, não um lock fechado. Fonte: https://github.com/m-bain/whisperX e https://github.com/m-bain/whisperX/blob/main/pyproject.toml.
- A página oficial do pacote PyPI indica release 3.8.6 em 25/05/2026 e licença BSD-2-Clause. A existência de release não substitui a seleção/pin e a verificação do artefato instalado. Fonte: https://pypi.org/project/whisperx/.
- O model card do `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese` declara Apache-2.0. Isso permite registrar a licença declarada do modelo, mas a implantação ainda deve fixar o commit/revisão do repositório, hashear os pesos efetivamente instalados e manter o aviso/licença correspondente. Fonte: https://huggingface.co/jonatasgrosman/wav2vec2-large-xlsr-53-portuguese.
- A combinação de licenças não está completamente fechada apenas com essas duas referências: as dependências transitivas e a versão exata instalada também precisam ser inventariadas e analisadas. Não preencher `LicenseVerified=true` apenas com os rótulos de licença acima.
- Decisão técnica desta etapa: não alterar o instalador nem escolher versões automaticamente. O lote 3o deve propor um lock compatível com Windows CPU/Python 3.11 e testar instalação/`pip check` em ambiente limpo, sem tocar no runtime já preparado do usuário. Só depois da revisão de compatibilidade e avisos de licença esse lock pode ser promovido.

## Auditoria 14K.3A-3o — inventário do setup atual (10/12/2026)

### Evidências observadas no repositório

1. **Ambiente-alvo:** prepare_whisperx_pt.ps1 cria venv com CPython 3.11 64-bit e instala dependências para CPU.
2. **Resolução não reproduzível:** o script executa `pip install --upgrade pip` sem versão; instala `torch torchaudio` pelo índice CPU sem pins e depois `whisperx psutil` sem pins. Não usa arquivo requirements WhisperX nem `--require-hashes`.
3. **Verificação atual:** `pip check` e smoke import confirmam consistência/importabilidade naquele momento, mas não congelam versões nem provam que uma instalação futura resolverá o mesmo grafo.
4. **Manifesto atual:** verify_model.py registra versões reportadas de Python, PyTorch e WhisperX, identificador do alinhador, caminho do modelo e, quando solicitado, hash/contagem/bytes dos pesos e SHA-256 do worker. Não registra snapshot completo das distribuições, versões transitivas, hashes dos wheels, índice/origem por pacote ou inventário de licenças.
5. **FFmpeg:** a preparação tenta instalar Gyan.FFmpeg via WinGet sem versão fixada e registra o caminho do executável. Não registra versão, build configuration nem hash do binário no manifesto WhisperX.
6. **Lock existente não aplicável:** src/Lyravoxen.Desktop/Services/turbo-lyrics-cpu-requirements.lock é do pipeline Turbo-Lyrics (Torch 2.15.0+cpu, faster-whisper etc.). Não contém a resolução específica WhisperX/torchaudio e não deve ser copiado ou reaproveitado.
7. **Licenças:** as declarações upstream BSD-2-Clause do WhisperX e Apache-2.0 do model card português são apenas parte do inventário. A árvore instalada/transitiva, avisos dos wheels, termos do modelo e a distribuição/uso de FFmpeg ainda não estão fechados neste repositório.

### Conclusão verificável

- O setup atual é opt-in e local, mas **não é reproduzível por lock fechado**.
- O pip check atual é uma verificação de compatibilidade pontual, não uma prova de reprodutibilidade.
- Não há base técnica para escolher pins ou hashes de wheel apenas lendo o script. Não foram inventadas versões, hashes, licenças transitivas ou um RuntimeId.
- Esta sessão não dispõe de um Windows descartável com CPython 3.11 para resolver, instalar e validar o grafo de dependências em CPU. Portanto, nenhum lock candidate foi promovido e nenhuma instalação real foi alegada.
- Nenhum arquivo de produção, instalador, worker, configuração de engine ou runtime local foi modificado.

### Próximos sublotes e gates

- **14K.3A-3o.1 — resolução isolada:** em runner Windows x64 descartável, capturar versões e origem dos pacotes efetivamente resolvidos; confirmar disponibilidade de wheels compatíveis, pip check, smoke import e execução offline de verificação do modelo. Não usar a máquina do usuário.
- **14K.3A-3o.2 — integridade/licenças:** produzir inventário transitivo SPDX ou equivalente, revisar notices/termos e hashes de cada wheel/modelo/FFmpeg; separar dependências apenas de build das redistribuídas.
- **14K.3A-3o.3 — lock candidato:** gerar arquivo fechado com versões e hashes somente depois de 3o.1/3o.2. Instalar com --require-hashes em ambiente limpo e validar pip check + smoke test.
- **14K.3A-3p — adapter:** continua BLOQUEADO até lock, licenças, RuntimeId e attestation serem verificáveis e até o contexto imutável de provenance ser passado ao runner. Não alterar o caminho WhisperX estável existente.
- Se o CI Windows não puder acessar/baixar o modelo, o teste de lock deve separar instalação de pacotes (sem secrets) da etapa opcional de cache do modelo; não fazer download de mídia privada nem incluir pesos no repositório.

**Estado:** auditoria documental 3o concluída; lock WhisperX ainda NÃO EXISTE / NÃO VALIDADO. Métricas acústicas continuam **NÃO MEDIDAS**; score oficial permanece 92/100.


## 14K.3A-3o.4a — identidade determinística do runtime candidato (10/12/2026)

Foi criado `WhisperXRuntimeIdentityCandidateFactory` separado do validator/runner existente. O factory compõe um RuntimeId por SHA-256 de campos canônicos: Python, arquitetura x64, CPU, WhisperX, torch/torchaudio/torchvision, hash do lock, hash do snapshot de pacotes, worker SHA-256, ModelId, revisão imutável do modelo, hash dos pesos e hash da evidência de licença.

Regras fail-closed testadas: exige todos os hashes SHA-256, revisão de modelo de 40 ou 64 hex, arquitetura x64 e device CPU. Alterar lock, snapshot ou hash de modelo altera o RuntimeId. O resultado é sempre `CandidateOnly=true`, `EligibleForRunner=false` e status `candidate_only_external_license_and_attestation_gates_pending`. A identidade não é assinatura, prova de licença, verificação de accuracy, nem autorização para executar adapter.

Testes adicionados ao TimelineTests. Build #3431 (run 48456296399) pendente no checkpoint. O adapter continua bloqueado até revisão de licença/modelo/FFmpeg e attestation verificável.


## 14K.3A-3o.4b — snapshot hash do runtime candidato (10/12/2026)

O script tools/whisperx-runtime-snapshot-audit.py compara o conjunto e as versões de pacotes entre pip-freeze.txt, lock hash, distributions.json e wheelhouse-manifest.json. Rejeita conjuntos divergentes, versões divergentes, hash de wheel/lock divergente, metadados de interpreter diferentes de CPython x64 e torch/torchaudio/torchvision sem sufixo +cpu. Gera fingerprint SHA-256 determinístico e runtime-snapshot-candidate.json com candidate_only=true e eligible_for_runner=false.

Os testes cobrem consistência/determinismo, pacote ausente no wheelhouse, divergência de hash e build sem CPU. O resultado é proveniência de candidato, não prova de licença, integridade assinada, segurança, accuracy ou autorização de execução. O workflow Windows foi ampliado para executar estes testes antes do auditor de licença e incluir o JSON compacto no artifact.


## 14K.3A-3o.4c — evidência do modelo pt e FFmpeg (10/12/2026)

O script tools/whisperx-aligner/audit_model_ffmpeg_candidate.py inspeciona manifesto offline verificado, hash/contagem/bytes do diretório do modelo, revisão imutável no cache Hugging Face (somente se exatamente uma pasta snapshots/<commit> for identificada), hash real do worker e versão/hash do binário FFmpeg. Não tenta baixar modelo, não modifica setup e não altera worker.

Se a revisão do modelo não puder ser identificada, retorna revisão null + reason code; não infere o branch main como revisão. O relatório é candidate-only, elegibilidade do runner false e revisão externa de licença pendente. O teste do FFmpeg injeta um processo de versão simulado para validar parser/hash, não atesta o FFmpeg instalado no PC. O dado real só será coletado quando o manifesto e diretório local reais forem fornecidos/inspecionados em máquina autorizada.


## Estado de CI 10/12/2026 — runtime candidate lots 3o.4a–3o.4c

- 3o.4a: RuntimeIdentityCandidateFactory foi adicionado com hash determinístico de lock, snapshot, worker, modelo e evidência de licença; sempre candidate-only e não elegível para runner. A validação do build que inclui esta classe ainda aguarda correção do TimelineTests.csproj e Program.cs após #3433.
- 3o.4b: runtime snapshot auditor compara pins/versões/hash entre freeze, lock, distributions e wheel manifest; exige CPython 3.11 x64 e torch family +cpu. Relatório candidate-only.
- 3o.4c: coletor de evidência local para revisão do modelo Hugging Face e FFmpeg. A revisão só é reportada quando há exatamente um snapshot commit identificável; worker hash é comparado com o manifesto; FFmpeg version/hash é recolhido. Testes usam fixture e processo simulado, não medem o modelo ou FFmpeg real.
- Auditoria #11 comprovou a execução do auditor de wheels; resultado e classes de pendência estão em docs/14K_WHISPERX_LICENSE_REVIEW.md. As novas alterações de excerpt/snapshot/model collector ainda aguardam CI #18/#21.
- O adapter WhisperX continua bloqueado até aprovação externa de licenças/modelo/FFmpeg e atestação verificável.


## 14K.3A-3o.4d — validação cruzada de RuntimeId candidato e attestation

WhisperXRuntimeIdentityCandidateValidator recalcula a identidade candidata a partir do input tipado, compara RuntimeId/fingerprint, exige CandidateOnly=true e EligibleForRunner=false e cruza ModelId/ModelDirectorySha256/WorkerScriptSha256 com a attestation local verificada. Falha fechada em ausência, stale fingerprint, modelo/pesos/worker divergentes ou tentativa de promoção prematura. Não valida assinatura externa, licença, calibração ou accuracy; não executa runner e não integra no player/scheduler.

Testes C# adicionados para correspondência, hash de modelo divergente, hash de worker divergente, fingerprint stale, elegibilidade prematura e attestation ausente. Build #3444 aguarda validar o código e o projeto de testes após a correção de XML do build #3433.


## 14K.3A-3o.4d — estado de CI e correções de import/XML

O coletor modelo/FFmpeg passou seus quatro testes no run #18, mas o runtime snapshot auditor falhou antes de executar por importação do arquivo com hífen. O teste foi corrigido para carregar o script por caminho explícito (importlib). A auditoria #22 valida a correção. O build #3441 falhou num SHA anterior à correção do XML do TimelineTests.csproj/Program.cs; o build #3445 está na fila para validar os arquivos corrigidos e o validator 3o.4d.
