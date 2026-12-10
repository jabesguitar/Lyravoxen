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