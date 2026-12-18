# V150 — Kit privado de preparação do marco 6/9
Não contém áudios, letras, gabaritos, permissões ou assinaturas preenchidos. As pastas e CSVs são modelos vazios. Não publicar material privado no GitHub. Usar somente gravações próprias/autorizadas, de três composições distintas, vocal + instrumental correspondente. Duas pessoas marcam palavras e eventos pareados de modo independente sem ver previsões; terceira pessoa adjudica. Copiar cases.template.json para cases.json, preencher as identidades reais, consentimentos, revisões e caminhos. Consultar os protocolos existentes incluídos no kit. Os cabeçalhos de eventos pareados são diferentes dos cabeçalhos de palavras; não misturar.
No computador Windows isolado, com Python instalado, execute:
```powershell
python scripts/preflight_authorized_corpus.py --help
python scripts/make_authorized_corpus_manifest.py --corpus-root corpus --cases corpus/cases.json --owner "NOME REAL DO RESPONSÁVEL" --output corpus/authorized-corpus-manifest.json
.\benchmark\Lyravoxen.BenchmarkRunner.exe --holdout --corpus-root corpus
```
O benchmark mede somente o produtor acústico cromático local, não todo o FastSync/VozGuia. Modo holdout mede apenas entradas holdout; para os outros pares usar os argumentos --vocal, --instrumental, --corpus-root e --output conforme README. Pré-validação, hashes, comparação humana e trust/signer são necessários; nenhum relatório sozinho promove o marco. Não executar a DLL candidata sobre a biblioteca de culto. O V149 é um pacote experimental separado. O kit não substitui consentimento, anotações independentes e revisão.
