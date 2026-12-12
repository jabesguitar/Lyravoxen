# 14E.2 — Contrato de interoperabilidade dos manifestos de corpus

## Objetivo e limites

Este documento evita que o runner WhisperX operacional seja forçado a aceitar campos inventados ou que a validação de corpus autorizado seja confundida com a validação simples de casos para execução do worker.

Existem três contratos diferentes no repositório e eles não são intercambiáveis:

1. `tests/fixtures/whisperx-evaluation/manifest.example.json`: manifesto operacional do batch runner, atualmente `cases[]` com `id`, `audio` e `lyrics_file`. Os caminhos são relativos à pasta do manifesto e são resolvidos com bloqueio de traversal.
2. `BenchmarkCorpusManifest` / `BenchmarkCorpusManifestValidator`: contrato C# schema 2 para exatamente três gravações com `RecordingId`, áudio e letra com SHA-256, revisão de letra, idioma pt-BR, owner, data, direitos e consentimento. Valida os arquivos, mas não representa pares vocais/instrumentais nem anotação adjudicada.
3. `AuthorizedSingingCorpusManifest` / `AuthorizedSingingCorpusManifestValidator`: contrato C# schema 1 para corpus de pesquisa completo. Exige pelo menos três gravações, identidade de música/arranjo, pares de áudio vocal e instrumental, letra, hashes, referências de direitos/consentimento, partições Train/Calibration/Holdout e duas anotações independentes mais uma adjudicação por gravação. Também evita vazamento de música entre partições e valida a integridade dos ativos.

## Decisão técnica para este lote

- Manter o JSON `cases[]` atual para a execução operacional local. Não exigir `schema_version`, `owner` ou `created_at_utc` nesse arquivo sem uma migração versionada e um fixture atualizado.
- Não transformar automaticamente o manifesto `cases[]` em corpus autorizado: os metadados de direitos/consentimento e as anotações humanas não existem ali.
- Para a avaliação acústica 14E, usar o contrato C# `AuthorizedSingingCorpusManifest` como gate autoritativo de elegibilidade. O contrato `BenchmarkCorpusManifest` schema 2 pode continuar atendendo ao benchmark menor, mas não substitui o gate de pesquisa completo.
- O adaptador entre o C# e o runner Python será uma etapa distinta. Deve receber uma representação validada do manifesto completo e produzir apenas as entradas de execução que referenciam arquivos contidos na raiz do corpus. Nenhum campo de licença/consentimento pode ser inferido do nome do arquivo, URI ou hash.
- O adaptador deve falhar fechado antes de invocar o worker se houver caso sem áudio vocal, instrumental correspondente, letra/revisão, referências de direitos/consentimento, split definido, hashes íntegros ou as duas anotações independentes e adjudicação.
- Os arquivos de áudio, letras integrais, anotações e referências sensíveis ficam fora do repositório. Somente fixtures sintéticas redigidas, sem conteúdo de música real, podem ser versionadas.
- A camada de CI pode testar desserialização, validação estrutural, caminhos, hashes sintéticos, IDs repetidos, vazamento de split e comportamento fail-closed. Esses testes não comprovam que existe corpus real autorizado nem precisão de sincronismo.

## Plano de implementação em lotes

### 14E.2a — contrato serializável
Definir DTO/JSON versionado somente para `AuthorizedSingingCorpusManifest` schema 1, com nomes de propriedade explícitos e enums/string converters estáveis. Criar fixture sintética redigida que corresponda aos records C# atuais e teste de round-trip. Não alterar o manifest operacional `cases[]`.

### 14E.2b — gate/adapter
Criar um adaptador testado que valida o manifesto completo com `AuthorizedSingingCorpusManifestValidator`, só então materializa a lista de caminhos do worker. Bloquear path traversal, symlink/reparse point, SHA incompatível, caso incompleto e tentativa de misturar splits. O adaptador não deve copiar conteúdo de áudio/letra para JSON ou logs.

### 14E.2c — testes de rejeição e CI
Cobrir manifest válido sintético, schema incompatível, par vocal/playback ausente, referência de direitos/consentimento ausente, anotações incompletas/duplicadas, ausência de adjudicação, caminho externo, hash incorreto e vazamento de música entre splits. Integrar ao job OfflineTests já existente; não criar segundo runner.

### 14E.2d — piloto com dados autorizados
Só após disponibilização privada de três músicas PT-BR distintas e seus pares autorizados, executar duas repetições offline, manter anotações cegas independentes/adjudicação e holdout congelado. Sem esses ativos externos, manter o estado BLOCKED e o score acústico 92/100.

## Critérios de aceite

- O exemplo operacional antigo `cases[]` continua a funcionar sem campos extras.
- O manifesto de corpus completo tem schema inequívoco e desserialização determinística.
- O adaptador só chama o worker depois de validação C# completa; qualquer falha impede execução e nenhum resultado parcial é publicado como validado.
- Os testes e CI identificam somente integridade/contrato, nunca precisão acústica.
- Nenhum arquivo de gravação privada é commitado.
- Nenhuma elevação do score acústico é feita com base em fixtures ou builds.

## Estado ao encerrar esta especificação

Especificação preparada após #3770 SUCCESS 6/6 (run 48901511999; testes Sync Windows/Ubuntu, Cloud Worker, Playwright, build Windows e FlaUI). Esta página define o trabalho proposto; ainda não implementa o adaptador nem encerra o bloqueio de corpus.
