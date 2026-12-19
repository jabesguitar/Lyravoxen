# Live219 • diagnóstico acústico do Lyravoxen

Candidato isolado. Não instalar sobre o app principal. O executável usa a base WPF dbaf3c720b12401095ee6baee5300f50f59551df e os módulos V214/V216/V217 do laboratório 193a580e44d262bcfa2592fdb893044584a566d5. O replay V219 permanece no laboratório. Esta compilação testa uma entrada alternativa no aplicativo original. Não agrega todas as alterações de interface e preparação da compilação V219. Sem publicação de letras, sem modificação da fila e sem banco de dados novo. Use um perfil de Windows de teste, pois a base original pode usar os mesmos dados locais do produto.

## Limite de uso

IFrame fornece identidade, eventos e tempo. IsDocumentPlayingAudio é um indicador, sem amostras. A API do YouTube proíbe separar ou isolar áudio de conteúdo disponibilizado pelos seus serviços. Não tratar permissão de reprodução, autoria do vídeo ou ausência de gravação como autorização para essa operação. Usar render somente com fonte cuja análise pelo endpoint esteja efetivamente autorizada, inclusive pela plataforma quando aplicável. Se faltar essa permissão, manter o player intacto, consumir somente uma fonte independente autorizada, por exemplo o instrumento da banda em canal separado, ou associar uma referência do acervo ao ID. A referência independente e o relógio sozinhos não comprovam áudio do player. Nenhum acesso ao DOM do iframe, interceptação de rede, remoção de proteção ou bloqueio de publicidade.

## Teste no Windows 10 x64 19045

1. Extrair Live219-diagnostic-win-x64 de Actions em pasta nova. Fechar outras instâncias. Requisitos .NET Desktop Runtime 8 x64, WebView2 Runtime e Python 3.11 x64. NAudio 2.2.1 e WebView2 SDK 1.0.2903.40 são referências do projeto. FFmpeg com x264 e AAC só para recriar o clipe ou ensaio AAC.
2. Abrir PowerShell na pasta Live219 dentro da extração. Preparar ambiente isolado uma vez.

~~~powershell
py -3.11 -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r requirements.txt
.\.venv\Scripts\python.exe test_live.py
~~~

3. O clipe original de 36 s contém acordes, sem palavras. Usar volume baixo. Pode ser recriado com o comando abaixo. A cópia distribuída tem SHA256 8ffa2bae2f2f15a40ecaa2f32a5810c9bca24e82d3b29a791e526f2d5920a958. O arquivo gerado localmente pode ter outro hash conforme o codificador.

~~~powershell
.\.venv\Scripts\python.exe field.py clip
~~~

4. Para o ensaio autorizado, usar uma publicação própria e incorporável do clipe, sem cortes. Nenhuma publicação é feita pelo código. Substituir VIDEO_ID_11 pelo identificador de 11 caracteres. A primeira chamada gera o cache a partir da fórmula dos acordes. Para uma música real, substituir a chamada bind por field.py bind VIDEO_ID_11 --cache caminho_do_cache_V216. Vincular só referências verificadas. Sem cache ainda há medição de energia, fluxo e pico, com no_reference. A identificação automática por ID vale para o vínculo já cadastrado. Um vídeo por sessão de diagnóstico.

~~~powershell
.\.venv\Scripts\python.exe field.py bind VIDEO_ID_11
.\.venv\Scripts\python.exe field.py run VIDEO_ID_11 --mode line
~~~

5. line recebe entrada independente de mesa. Para ensaio autorizado da saída dedicada usar --mode render. Em Preferências de volume e dispositivo do aplicativo, reservar uma saída física já disponível para o player, deixar os demais programas e notificações em outra saída. Conferir o roteamento com os medidores do Windows. O seletor enumera dispositivos ativos pelo Registro. Se não localizar o dispositivo, conferir o ID IMMDevice e permissões. Usar mono ou estéreo float32 compartilhado, 44100, 48000 ou 96000 Hz. Não escolher microfone ambiente ou mix geral. O dispositivo fica aberto enquanto o app de diagnóstico estiver em execução. Só quadros armados são encaminhados. Para encerrar a captura, fechar o aplicativo. Abrir diretamente sem as variáveis LV_* deixa a função desligada.
6. Escolher o número da saída ou entrada e confirmar a autorização. Abrir o link no player interno original em Ao Vivo, volume audível, velocidade 1x. Executar o clipe do início ao fim. Repetir com pausa, retomada, salto, buffering provocado por condição de rede de teste, troca de vídeo e retorno. Fechar a janela. O lançador mostra o relatório. Para reabrir, usar field.py report seguido do caminho do JSONL exibido. Os registros em %TEMP% incluem ID de vídeo, sessão e dispositivo, sem PCM. Tratar como privados e excluir após revisão.
7. Sem permissão de análise da saída, executar apenas o ensaio independente e registrar a prova direta como pendente.

## Funcionamento e diagnóstico

install.py injeta uma observação no Player_WebMessageReceived depois do filtro de sessão. Confere origem exata https://lyravoxen.local/index.html, ID atual e relatado, estado 1, ausência de retomada pendente e de reprodução offline, áudio indicado e WebView sem mudo. LiveTap recebe o formato do endpoint, reduz para mono, enquadra por número de amostras e estima o início pelo Stopwatch e duração do pacote. Relógio sem atualização por 550 ms, salto acima da tolerância, pausa, falta de pacotes ou fila cheia invalidam o contexto. Fila de dois quadros e processo persistente, sem servidor TCP. Reabrir após mudança de dispositivo ou falha do worker. Não há fallback para o dispositivo padrão.

live.py valida limites e identidade, converte para 22050 Hz com filtro polifásico por bloco e reutiliza frame da V216 e ContextClock de 16 quadros. Alterna 5512 e 5513 amostras. A segunda janela usa a cauda anterior e a primeira metade atual. Em conflito de tom ou diferença temporal grande, retorna phase_conflict. Pontuação mínima 0,90 e margem 0,035 contra concorrentes. Há 4 s de aquecimento e até 125 ms extras na segunda fase. A posição é do início da janela. A estimativa de relógio presume 1x. Não extrapolar esta prova para outra velocidade do player. O comparador modela variação musical de andamento. Fluxo espectral positivo é indício de ataque. peakHz é pico dominante e não identificação vocal. Esses dois valores são diagnósticos e não alteram a pontuação do V217.

A aplicação grava received, sent e first no mesmo relógio monotônico. received menos sent inclui fila, cópia, IPC, DSP e retorno. received menos first inclui a janela estimada, sem compensação calibrada do driver. QPC de IAudioCaptureClient::GetBuffer, marcadores externos e medição da tela são necessários para latência física até projeção. Ausência de DataAvailable pode ocorrer em silêncio. no_packets, stale_clock e no_reference são distintos. ID de endpoint e ID do vídeo não provam exclusividade. Anúncios, sons misturados e uma segunda instância tocando a mesma versão podem enganar o sistema. Nunca atribuir um vídeo só pela energia.

## Aceitação proposta

- Guardar versão do app e Windows, CPU, formato, dispositivo, ID, início e fim de três execuções completas. Verificar ready, capture_started, clock_armed, RMS e pico variáveis, sequência, episódio e correspondência do hash. Comparar posições com o clipe original. Exigir pelo menos 90% das janelas esperadas após aquecimento com candidato e P95 absoluto até 250 ms no clipe, contabilizando também janelas ausentes. Alvo de P95 de retorno após envio abaixo de 100 ms. Report mostra apenas pacotes recebidos. Conferir lacunas pelo tempo de reprodução independente.
- Desligar a fonte, usar outro endpoint, silêncio, outra música, notificação isolada, cache adulterado, ID divergente, pausa e vídeo diferente. Exigir zero candidatos válidos nessas condições e nenhuma publicação. Pausa e salto exigem novo aquecimento. Falha de exclusividade invalida o ensaio. Uma mixagem com notificação sobre música pode manter candidato e requer teste específico de contaminação.
- Para frases, usar referências cantadas autorizadas e marcações humanas separadas, três hinos incluindo instrumental, cover transposto e refrão repetido. Medir frases perdidas, duplicadas, tempo de retomada, erro mediano e P95 por frase. Não inferir qualidade de letra com o clipe de acordes. Exigir revisão antes de liberar projeção.
- NoAVX exige máquina real ou VM com AVX mascarado desde o boot. Testar importação e carga de DLLs, test_live.py e reprodução completa. Manter as versões fixadas. Desativar despacho opcional do NumPy não modifica instruções obrigatórias das DLLs. Se houver instrução ilegal, suspender o worker e validar build x64 baseline SSE2 compatível de NumPy, SciPy e BLAS. Não requer GPU, Whisper ou Torch.

## Integração e fontes

A receita completa está em .github/workflows/live219.yml. Aplicar install.py uma única vez sobre checkout descartável do app fixado. Rodar tools/New-Splash.ps1 e compilar o csproj Desktop Release win-x64. Copiar os três módulos Python de tools/jabesengine/candidates como no workflow. verify_pipe.py troca somente a inicialização física e a ligação de eventos por injeção de PCM em uma cópia de teste. Não executa o WebView nem valida o driver.

Próxima etapa para Pedidos, Próxima música e Ao vivo, nessa ordem de preparação. Consultar índice privado por videoId, versão da gravação e hash do cache, rejeitar colisão de edição. Sem vínculo, buscar por artista, título e duração no catálogo autorizado e candidatos de tempo no LRCLIB. Legendas da conta só com permissão de edição. Exigir proveniência das frases e conservar associação com a versão cantada. Ajustar referências acima de 330 s por segmentos sobrepostos com origem absoluta antes da V217. Ainda não implementado o cadastro universal, busca vocal automática ou particionamento. O hash local detecta alterações acidentais e não autentica um manifesto substituído em conjunto com o cache.

- https://developers.google.com/youtube/iframe_api_reference
- https://developers.google.com/youtube/terms/developer-policies
- https://developers.google.com/youtube/v3/docs/captions/download
- https://lrclib.net/docs
- https://learn.microsoft.com/windows/win32/coreaudio/loopback-recording
- https://learn.microsoft.com/windows/win32/api/audioclientactivationparams/ne-audioclientactivationparams-audioclient_activation_type
- https://github.com/microsoft/Windows-classic-samples/tree/main/Samples/ApplicationLoopback
- https://github.com/naudio/NAudio/tree/v2.2.1
- https://arxiv.org/abs/2510.10087
