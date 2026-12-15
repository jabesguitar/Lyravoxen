# Laboratório de pares acústicos e repertório gospel — 14/12/2026

Protocolo de proatividade: operador não precisa pesquisar nem selecionar tecnologia. Referências públicas para testes do player e identificação, NÃO autorização para extração de mídia:
- Alvo Mais Que a Neve (Harpa 39): https://www.youtube.com/watch?v=jYFko89bKUU e https://www.youtube.com/watch?v=bwyLvXe6Tfs.
- Porque Ele Vive (Harpa 545): https://www.youtube.com/watch?v=zj-wNkmqNdU e https://www.youtube.com/watch?v=sDiSNsbQizA.
- Raridade: https://www.youtube.com/watch?v=Wb9Dx1wxYwo e https://www.mkmusic.com.br/vitrine-digital/album/raridade-play-back-em-cd/.
- A Casa É Sua: https://www.youtube.com/watch?v=vAsEzHHX5WE (playback, canal declara transposição; referência vocal correspondente ainda a localizar).
Não presumir que os pares são da mesma gravação. Usar player oficial, respeitar disponibilidade/embeddability. https://developers.google.com/youtube/terms/developer-policies/ restringe cópia e isolamento de áudio via API.

## Nova rota de corpus
https://github.com/ChurchApps/WorshipCommonsContent: árvore consultada em 14/12/2026 com 32 fichas em songs/pt; dois pares com mídia na árvore:
- songs/pt/a-balada-da-cruz-baUQ3_e3fjr: sources/demoAudio.mp3 e sources/extra/accompaniment.mp3. Manifesto contém timing.json gerado por faster-whisper (não anotação independente), confiança lyrics-only, direitos customizados larry-holder, SHA de áudio não informado.
- songs/pt/todo-meu-ser-Vc3XWFvZ8Oc: sources/master/song.mp3 e sources/extra/TodoMeuSer_acc.mp3. Manifesto contém hashes SHA-256 e concessão não lucrativa. Arquivo grants/larry-holder-permissions.txt descreve igreja/uso não lucrativo, uso for-profit requer permissão. Não importar sem verificação do uso de desenvolvimento. PT-BR não confirmado para ambos, não elegíveis automaticamente.
- Open Hymnal (https://openhymnal.org/) e BibleSlide (https://bibleslide.org/hymns/pt/) são fontes adicionais de partituras/textos, não prova de áudio pareado.
Nenhum arquivo de mídia foi baixado. DNS externo indisponível neste ambiente; .NET/Windows e executor de agentes independentes também indisponíveis. GitHub Actions e FlaUI já disponíveis, VM não equivale a áudio/HDMI físico.

## Entrega executada
benchmark_pair.py aceita arquivos locais com SHA-256, eventos independentes source_seconds/target_seconds, identidade de evento, evidência declarada e escopo synthetic ou authorized_research. Testa 12 tonalidades, DTW com chroma versus chroma+onset, mede erros P50/P95/máximo, custos diagnósticos e tempo. Limita duração e matriz. Nunca assina evidência, não valida direitos automaticamente e não aplica tempos; alinhamento global não demonstra identidade nem lida de modo confiável com cortes e repetição. Não substituir mapper de produção por este baseline.
Comando: python tools/whisperx-aligner/benchmark_pair.py manifest.json --output report.json
Teste: python tools/whisperx-aligner/test_benchmark_pair.py
Executado no Linux desta sessão: 1 unittest com caminho positivo e 5 rejeições (hash, direito ausente, ID duplicado, evento fora do intervalo, áudio idêntico), aprovado. Dois WAV sintéticos originais, 6 eventos harmônicos, 5 fronteiras avaliadas, transposição +3 e tempo variável: ambos recuperaram shift 9 (mod 12); P95 29.6 ms em ambos, mediana 24 ms, máximo 30 ms; resolução de 64 ms. NÃO demonstra canto real ou ganho de onset neste cenário. Margens de tonalidade não são confiança de identidade.
Nenhum modelo novo, custo, agendamento, modificação de main/Equipe/Android ou workflow. Candidato laboratorial separado do produto. Marco 5/9. Próximo: teste comparável de pares reais autorizados em VM, usar métrica contra anotação independente, depois integrar método que se provar melhor com Ajuda/Remoto. Não aprovar antes de evidência.

## Diagnóstico temporal do caminho DTW

Cada método inclui `path_diagnostics`. `source_frames_with_multiple_targets` conta os quadros da origem associados a mais de um quadro do destino. `max_target_span_ms` mede a maior distância entre o primeiro e o último destino de um mesmo quadro da origem. `target_frames_with_multiple_sources` e `max_source_span_ms` medem a relação inversa. Uma diagonal pura tem quatro valores zero.

Com os passos unitários padrão, os destinos de um quadro formam uma sequência consecutiva. O ponto médio dos extremos preserva a mediana anterior em uma passagem linear pelo caminho. Rever essa premissa se os passos mudarem. Os indicadores descrevem apenas o caminho selecionado. Não estimam confiança, identidade da gravação ou erro contra anotação humana.

Na fixture de seis acordes, ambos os métodos mantiveram P95 de 29,6 ms nos cinco eventos. Os maiores intervalos em cada direção foram de 128 ms com chroma e 64 ms com chroma mais onset. Essa diferença justifica inspecionar o caminho entre eventos antes de interpretar a mediana. Não autoriza escolher um método para produção.
