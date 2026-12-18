# FastSync VozGuia V120 • revisão da primeira estrofe

O teste em CPU encontrou a referência cantada das três faixas entre três candidatas. Nenhuma das seis combinações de gravações trocadas produziu âncoras verificadas. Seis testes adicionais de letra trocada não geraram marcações. As faixas serviram para desenvolvimento. Este conjunto pequeno não é avaliação independente.

|Harpa|Âncoras mantidas|Frases com tempo candidato|Segundos de análise local|
|---|---:|---:|---:|
|3 • Plena Paz|28/29|6/6|9,05|
|1 • Chuva de Graça|15/15|3/4|13,36|
|36 • O Exilado|10/11|7/8|15,03|

A cobertura das primeiras estrofes é 16/18, sem aferição humana. O tempo exclui instalação, rede e carga inicial do modelo. O início da voz é estimado pela diferença espectral entre referência e playback. O alinhamento usa o texto fornecido, duas janelas do cantado e uma com atenuação instrumental. Há controles com ordem invertida e playback. O filtro de relógio exclui até 10% de pontos isolados antes de aplicar os limites anteriores. A troca de janela gerou uma sobreposição de 120 ms, corrigida no segundo processamento com limite de 250 ms. As prévias programadas para um segundo antes são somente dados. Não houve medição da saída WPF.

## Reprodução privada

Em `tools/jabesengine/candidates`, usar Python 3.11+, NumPy, SciPy, beautifulsoup4, FFmpeg e faster-whisper 1.2.1 com o modelo small local da V117. Cada pasta deve conter vocal.mp3, playback.mp3 e lyrics.html no formato das páginas da Harpa 3, 1 e 36 em hinos-times.com.br. Usar pasta de saída privada nova, fora do Git.

```sh
python v120_review.py MODELO SAIDA HARPA3 HARPA1 HARPA36
python -m unittest test_v120_review
```

Para cada par, separar blind.json e o playback original para dois revisores independentes. Abrir ../review120.html localmente. Não fornecer receipt.json ou prediction.json aos revisores. Preservar os comprovantes e usar revisão independente adicional para divergências. A procedência humana requer conferência externa. Executar o avaliador anterior para cada par.

```sh
python v68_independent_lyrics.py prediction.json A.json B.json --adjudication C.json --output resultado.json
```

A saída de laboratório não libera o aplicativo. Próximas etapas incluem verificar a letra e todas as ocorrências, confrontar os tempos com as anotações independentes e aferir a antecipação efetiva no player original. Não alterar player, layout ou aprovações.

## Cópia privada

Em tools/jabesengine, replica120.py recebe uma pasta de exportação criada por ingest116 e um diretório privado em outro volume. A cópia verifica hashes e reconstrói o índice antes de finalizar. Não é sincronização automática do Box. O destino deve ter espaço para uma cópia e um índice temporário.
