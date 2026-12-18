# V122 • Inventário executável e adaptador estrutural FastSync

Este candidato isolado parte de a449296d92f7c38b679efa54be8fe6d638dc4f8d e não altera WPF, player, projeção, cadastro ou versões anteriores. JABESENGINE coordena; FastSync trata identidade, estrutura e relógio musical; VozGuia trata a letra, voz e fonética. A atribuição no inventário é a rota inicial, não uma exclusividade de uso.

O inventário lê sinais locais das 14 tecnologias selecionadas. Um sinal de pacote, binário ou checkout **não** prova execução, modelo válido, integração ao produto ou acurácia. Mesmo Matchmaker e seu OLTW compartilham o mero sinal de pacote, sem duplicar uma medição. Todos os registros retornam executionVerified=false e automaticProjection=false. O Wav2Vec2 pt-BR exige ainda o modelo português específico. Nenhuma instalação automática.

```sh
cd tools/jabesengine
python runtime_inventory.py --project .
python -m unittest test_sync14_inventory
cd candidates
python -m unittest test_v122_structure
```

## Estrutura musical: candidato para eliminar o bloqueio do NATTEN

O fork [All-In-One-Infer](https://github.com/openmirlab/all-in-one-infer/tree/c83bc00800fe5e6edf568ace427fd35587d7d567) documenta atenção de vizinhança em PyTorch sem a extensão NATTEN; API AllInOneSession e entrada com quatro stems. O código é MIT, mas os pesos Harmonix são marcados CC-BY-NC-SA-4.0 no manifesto da revisão. Uso experimental somente após conferir termos de pesos e dependências, sem redistribuição. Não há promoção para produção.

O adaptador v122_structure.py só aceita uma instalação local identificada pelo commit fixado e oito pesos locais com SHA-256 do manifesto. Copia os pesos para cache temporário, sem apagar ou substituir originais. Exige quatro stems PCM WAV de 16 bits de igual formato e comprimento, no mesmo relógio; não roda outra separação. Os arquivos anteriores voice.wav e instrumental.wav não equivalem a quatro stems: obter bass.wav, drums.wav, other.wav e vocals.wav de uma separação local autorizada da faixa completa. Não inventar stems. A identidade dos bytes é registrada antes e depois, mas essa vinculação não prova a procedência da separação. Nenhum material privado no Git.

Com dependências instaladas e pesos locais revisados, em ambiente de laboratório sem saída de rede, executar:

```sh
python v122_structure.py --source /private/reference.wav --stems /private/four-stems --cache /private/harmonix --acknowledge-noncommercial > /private/structure-v122.json
```

A saída relaciona tempos de batidas e seções à duração dos stems, não certifica grafemas, fonemas, covers ou identidade musical. Saídas inválidas são rejeitadas, sem uso na projeção. Não mudar os 18 tempos candidatos V121.

## Validação desta etapa

Testes unitários locais incluídos: inventário exato, detecção sem promoção, limites, ordem, sobreposição, números não finitos, pesos ausentes/adulterados, quatro arquivos no mesmo relógio e recusa de proveniência/configuração sem confirmação. Faltam ambiente com dependências verificadas, pesos, quatro stems completos e execução real a comparar com controles e marcação humana. O adaptador é código candidato, não inferência demonstrada. MFA e UFPAlign continuam com os adaptadores V112 e dependências locais pendentes; SOFA requer modelo e dicionário português compatíveis antes da qualificação. Sem mudança de marco funcional por estes testes.
