# Estado atual — pesquisa de corpus sem dependência Dropbox — 13/12/2026

## Diretriz
Dropbox é apenas fonte opcional de consulta a documentos/arquivos que o usuário já tenha. Nenhum SDK, login, plano pago ou ligação com Dropbox será incorporado ao Lyravoxen. Na consulta feita nesta sessão, a pasta raiz conectada e quatro buscas por WAV, MP3, Lyravoxen e letras/stems retornaram zero itens.

## Descobertas públicas
- JaCRC: 76 acompanhamentos jinghu correspondentes a gravações vocais; 217 vozes anotadas, inclusive frase/sílaba/fonema; áudio novo sob CC BY 4.0, com exceção da fonte SVAD. Não é PT-BR nem playback de banda; útil como benchmark preparatório de canto+acompanhamento e estimativa de offset.
- CoVox: 1.320 gravações de 22 cantoras brasileiras, seis melodias PT-BR e letras originais; é vocal-only e CC BY-NC-SA para uso não comercial.
- URSing: voz solo e mix com acompanhamento para cada música, 65 canções; idioma PT-BR não confirmado.
- MIR-1K: 1.000 clipes e canais de voz/acompanhamento separados, mas os arquivos estão restritos no Zenodo e dependem de aprovação de acesso.

## Alteração de engenharia
Adicionados:
- tools/whisperx-aligner/index_jacrc_public_pairs.py
- tests/jacrc_public_dataset_tests.py
- docs/JACRC_PUBLIC_BENCHMARK_ROUTE_2026-12-13.md
O workflow Windows build executará os 9 testes do indexador.

## Limites e aceite
O indexador não baixa, separa, desloca nem alinha áudio. No modo extraído, valida apenas presença de arquivos, PCM, hashes, duração e sample rate. Não assume offset zero. Os resultados não podem ser promovidos ao marco 6/9, que continua 5/9 até existir prova de três pares PT-BR autorizados, letras/direitos, anotação dupla cega, adjudicação, holdout e execução real Principal.

## Execução observada
- 9 testes offline com fixtures foram executados no ambiente local e passaram.
- A busca no Dropbox não encontrou ficheiros do usuário.
- Tentativa de download binário do CSV via executor local falhou por DNS; o conteúdo do CSV/README pôde ser consultado no navegador, mas nenhum áudio foi baixado.
- Nenhuma alteração em main, Equipe ou Android/APK/DeX.
