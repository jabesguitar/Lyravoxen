# 14K.3A-3o.2 — revisão de licenças do runtime WhisperX

Data: 10/12/2026  
Estado: **EVIDÊNCIA DE LICENÇA COLETADA; REVISÃO FINAL/REDISTRIBUIÇÃO AINDA BLOQUEADA**.

## Escopo e regra

Este documento registra a licença declarada pelos projetos upstream para as versões observadas no ensaio Windows x64/Python 3.11. Não constitui parecer jurídico, não substitui a inspeção do wheel efetivamente distribuído e não autoriza redistribuição. A licença do código, os pesos do modelo, FFmpeg e avisos de terceiros são analisados separadamente.

## Pacotes que vieram como UNKNOWN no primeiro relatório

| Pacote observado | Versão | Evidência upstream localizada | Estado |
|---|---:|---|---|
| pyannote-core | 6.1.0 | MIT — https://github.com/pyannote/pyannote-core/blob/develop/LICENSE | Revisar correspondência com tag/artefato exato |
| pyannote-database | 6.3.0 | MIT — https://github.com/pyannote/pyannote-database | Revisar LICENSE/tag/artefato exato |
| pyannote-metrics | 4.3.0 | MIT — https://github.com/pyannote/pyannote-metrics/blob/main/LICENSE | Revisar correspondência com tag/artefato exato |
| pyannote-pipeline | 4.1.0 | MIT — https://github.com/pyannote/pyannote-pipeline/blob/develop/LICENSE | Revisar correspondência com tag/artefato exato |
| pyannoteai-sdk | 0.4.0 | MIT — https://github.com/pyannote/pyannoteAI-python-sdk/blob/main/LICENSE | Revisar correspondência com tag/artefato exato |
| torchcodec | 0.7.0 | BSD-3-Clause — https://github.com/meta-pytorch/torchcodec/blob/main/LICENSE | Revisar correspondência com tag/artefato exato |

## Distribuições que faltavam no primeiro relatório

A primeira chamada de pip-licenses não incluía pacotes de sistema. A auditoria foi corrigida para usar `--with-system`, que deve incluir pip, pip-licenses, prettytable, setuptools e wcwidth no próximo artifact. Evidência upstream localizada:
- pip 26.3: MIT — https://pypi.org/project/pip/26.3/
- pip-licenses 5.5.5: MIT — https://pypi.org/project/pip-licenses/5.5.5/
- prettytable 3.19.0: BSD-3-Clause — https://pypi.org/project/prettytable/3.19.0/
- setuptools 65.5.0: MIT — https://pypi.org/project/setuptools/65.5.0/
- wcwidth 0.9.6: MIT — https://github.com/jquast/wcwidth

## Evidências técnicas e gates restantes

- Artifact inicial do runtime audit: run 48451511972, artifact 16357451145. O relatório tinha 107 distribuições e 102 entradas porque pip-licenses omitiu pacotes de sistema por padrão.
- Correção para incluir pacotes de sistema commitada em `f407fcc6823434b600305aec302dded17c6b5493`; aguardar artifact seguinte para confirmar a cobertura completa.
- Confirmar a licença no artefato/wheel exato, não apenas na branch main/develop do repositório upstream.
- Fixar versão/revisão imutável do modelo português, baixar/validar pesos localmente, calcular SHA-256 e preservar o model card e a licença/termos que se aplicam ao checkpoint exato.
- FFmpeg não foi instalado nem inventariado no ensaio de pacotes Python; identificar distribuição/build, licença e notices da versão que será efetivamente empacotada.
- Gerar notices de redistribuição e verificar compatibilidade de todas as licenças antes de marcar `LicenseVerified`.
- Não enviar pesos de modelo, gravações autorizadas ou letras privadas ao GitHub.

## Decisão

3o.2 permanece **EM REVISÃO** até que o artifact com `--with-system`, a correspondência dos seis pacotes com os artefatos exatos, os termos do modelo e a origem/licença do FFmpeg estejam documentados. O lock gerado pelo lote 3o.3 é apenas candidato técnico e não pode ser promovido ao instalador enquanto este gate estiver aberto.
