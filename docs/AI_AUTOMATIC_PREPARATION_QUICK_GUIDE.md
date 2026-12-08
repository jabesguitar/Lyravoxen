# Lyravoxen — Guia rápido de preparação automática de músicas

Status: fluxo-alvo aprovado; automação compartilhada ainda em implementação.
Branch: feature/ai-lyrics-sync-engine
Escopo: Windows Desktop. Não alterar Android/APK nem main.

## Objetivo

O operador não deve precisar abrir o assistente IA, pesquisar artista/título, escolher um resultado e carregar manualmente a música para sincronizar. A preparação deve acompanhar as ações normais do aplicativo e acontecer em segundo plano.

## Fluxo do operador

### Ao Vivo
1. Cole o link no campo atual.
2. Clique em Carregar YouTube.
3. O player começa a carregar sem esperar a IA.
4. A preparação roda em paralelo: identifica a gravação, procura perfil salvo, procura letra e prepara sincronismo.
5. Se já existir perfil validado para aquela gravação, ele é reaproveitado.
6. Se a análise não terminar a tempo, toque normalmente; a análise continua em segundo plano.

### Próxima música
1. Cole ou abra o link no fluxo já existente.
2. Clique em Preparar.
3. A música atual continua tocando enquanto a próxima é analisada.
4. Ao clicar em Tocar próxima, o aplicativo reaproveita o que já foi preparado.

### Pedidos
1. A solicitação chega pelo formulário, serviço online ou importação permitida.
2. O aplicativo adiciona o pedido à lista e inicia a preparação automaticamente.
3. O cartão informa a etapa e o resultado.
4. Preparar como próxima aumenta a prioridade e reutiliza a análise em andamento/concluída.

### Biblioteca, Histórico, Fila e Controle remoto
Esses caminhos devem consultar o mesmo perfil e enviar a faixa ao mesmo coordenador. Não podem criar análises duplicadas ao promover a fila ou avançar automaticamente.

## Estados visíveis sugeridos

- Recebida
- Identificando música
- Procurando letra
- Sincronizando
- Salvando sincronização
- Pronta
- Precisa conferir
- Não foi possível preparar (a reprodução continua disponível)

## Regras para eventos ao vivo

- A IA nunca bloqueia o player, a projeção ou o Holyrics.
- O trabalho da música atual e da próxima tem prioridade sobre análises da biblioteca.
- A mesma música/versão não é analisada duas vezes em paralelo.
- Uma gravação diferente recebe perfil separado.
- Uma sincronização validada ou corrigida manualmente não é substituída por resultado inferior.
- Modo Offline não faz chamadas de rede.
- Fontes online e modelos opcionais obedecem licenças e consentimento.
- Não extrair áudio de streams do YouTube por métodos não suportados.

## Assistente IA separado

O botão IA é uma ferramenta opcional de pesquisa e produtividade. Não é necessário para preparar música. A automação acontece no fluxo normal do Ao Vivo, Próxima música, Pedidos, Biblioteca e Fila.

## Bíblia com IA — proposta

O assistente bíblico poderá encontrar passagens por tema/referência, mostrar referências cruzadas, preparar esboços de estudo e sequências de leitura, resumir capítulos e montar uma sequência de versículos para projeção. Deve sempre mostrar a versão bíblica usada, separar citação literal de explicação gerada, respeitar licenças do Holyrics e funcionar offline quando o texto e o índice estiverem instalados. Nenhuma dessas ações deve substituir os controles atuais nem ser apresentada como já implementada.

## Estado técnico conhecido

A branch já contém modelos de palavra, perfil de sincronização, fingerprint, armazenamento JSON atômico, painel compacto de pesquisa, aba Assistente IA, coordenador compartilhado com prioridades, seletor Offline/Híbrido/Online, busca local de perfis candidatos e estados de fila por faixa. Ainda falta o alinhador word-level de áudio cantado, fingerprint real de arranjo e aplicação automática segura de perfis. A pesquisa offline do painel filtra a biblioteca local; a pesquisa online abre resultados Google no WebView2. Nenhuma build real foi validada no ambiente desta etapa.

## Próxima etapa

Concluir o alinhamento word-level e a identidade de arranjo, integrar aplicação segura de perfis e completar a matriz de testes Windows/Offline/Online, mantendo a reprodução independente da IA.


## Implementado parcialmente na branch (2026-12-06)

O Windows agora inicia a consulta de letra em segundo plano ao carregar uma faixa no Ao Vivo, ao preparar a próxima e ao verificar pedidos. Essas entradas reutilizam um coordenador compartilhado por ID de vídeo, com limite de duas consultas simultâneas. A subaba Assistente IA mostra a atividade mais recente.

A implementação atual antecipa a identificação e descoberta da letra, mas ainda não gera novos tempos por palavra para uma gravação sem sincronismo. O indicador atual é global (última atividade), e não um painel independente de cada pedido. O player não aguarda a consulta. A compilação e o teste funcional Windows ainda estão pendentes.


## Atualização do estado implementado (2026-12-06)

A implementação parcial agora inclui:

- Coordenador compartilhado com fila de prioridade e até dois workers.
- Prioridades: música atual, próxima faixa, pedidos e background.
- Promoção de trabalho ainda enfileirado sem duplicar uma análise já em execução.
- Snapshot isolado da biblioteca para cada consulta.
- Consulta de candidatos a perfis locais antes da descoberta de letras; perfis só são aplicáveis com fingerprint exato de arranjo e revisão da letra.
- Estado individual por vídeo (na fila/em execução) visível nos cartões de pedidos e na fila remota.
- Pesquisa offline de perfis salvos também ao reproduzir MP3/WAV da biblioteca.

O player continua sem aguardar a consulta. A UI ainda não mostra todos os estados propostos (identificação, alinhamento, salvamento, pronto/revisão) e o alinhamento word-level de áudio cantado não está implementado. O assistente não pode ser descrito como sincronizador completo. Build e testes automatizados ainda aguardam execução no Windows CI.


### Modos de preparação

A subaba Assistente IA possui um seletor persistente:

- **Offline:** consulta apenas biblioteca, cache local e perfis locais; não chama o catálogo externo, inclusive ao refazer a verificação.
- **Híbrido:** consulta dados locais primeiro e usa catálogo externo quando necessário.
- **Online:** faz consulta externa direta para descobrir metadados/letras.

O modo é lembrado no Windows. O botão explícito Buscar online do painel compacto continua sendo uma ação online independente. O primeiro download do modelo Whisper ainda exige internet; depois de instalado, o reconhecimento local pode operar sem rede.


No modo Offline, o botão manual Buscar letra e a busca de nomes pelo controle remoto consultam somente letras já salvas. Ações explicitamente online, como Buscar online no painel compacto, continuam exigindo conexão porque são escolhas diretas do operador.


No modo Offline, o reconhecimento Whisper também não inicia download se o modelo ainda não estiver instalado. Instale o modelo uma única vez em Híbrido/Online com internet e depois retorne ao Offline. O gerenciador de instalação com consentimento e progresso ainda será implementado.


The first Whisper model download now requires explicit operator confirmation; refusing leaves playback available and does not start recognition. After successful installation, the local-model readiness indicator updates immediately. Percentage progress, dedicated cancel/retry controls, and integrity/hash verification are still pending.


## Atualização técnica — lote de estados/cache (2026-12-06)

O coordenador agora publica eventos internos de fila, identificação, busca de letra e resultado final (pronta, precisa conferir ou falha). O feed permite que a interface WPF apresente estado individual por música; a ligação visual a cada cartão/linha ainda precisa ser concluída. As fases de alinhamento e salvamento estão reservadas, não são exibidas como concluídas.

Resultados positivos da descoberta de letras são armazenados em cache local persistente com origem, versão do mecanismo, modo Offline/Híbrido/Online e expiração. Um resultado Híbrido/Online não pode ser recuperado como Offline. Ausências transitórias e erros não ficam cacheados. Isso acelera consultas repetidas, mas não substitui fingerprint de gravação nem perfil de sincronização validado.

Os novos testes foram incluídos, porém não executados; build e validação Windows continuam pendentes.


## Atualização — fingerprint local e perfis exatos (2026-12-06)

O áudio MP3/WAV local agora pode receber fingerprint SHA-256 do conteúdo decodificado, normalizado por ganho. O resultado fica salvo na biblioteca para evitar recalcular em toda reprodução. Esse identificador reconhece o mesmo conteúdo local; não reconhece sozinho versões transpostas, mudanças de andamento ou gravações alternativas.

Quando composição, fingerprint, revisão da letra e perfil Validated coincidem exatamente, e não existem tempos manuais/salvos a preservar, o aplicativo pode reutilizar os tempos do perfil na reprodução local. A confiança mínima é 0,90.

Os testes correspondentes foram adicionados, mas ainda não executados. Progresso ponderado atualizado: 60% implementado, 40% restante. Consulte `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`.


## Atualização — tempos de palavras reconhecidas

O reconhecimento local agora solicita timestamps experimentais por token do Whisper. O Lyravoxen agrupa os tokens em palavras e compara a sequência reconhecida com cada linha da letra. Palavras sem correspondência ficam sem tempo; o sistema não inventa posições.

Ao concluir/parar, os tempos encontrados podem ser salvos como perfil `NeedsReview`. O perfil ainda não possui fingerprint de arranjo e exige revisão humana. Isso é uma primeira camada de alinhamento por reconhecimento de fala, não o alinhador forçado definitivo para canto.

Progresso ponderado atualizado: 66% implementado, 34% restante. Testes adicionados, ainda sem execução.


## Gerenciador do modelo local

O download inicial do Whisper agora mostra percentual e MB baixados, permite cancelar e tentar novamente. O arquivo é baixado para temporário, verificado pelo tamanho e SHA-256 oficial, e só então instalado. Se for interrompido ou falhar, o arquivo parcial é descartado e a reprodução continua disponível.

A instalação usa o artefato versionado do Whisper.net 1.9.1; não baixa modelos diferentes silenciosamente.


## Atualização — proteção de cache e cancelamento

- O fingerprint local é recalculado quando o arquivo muda de tamanho ou data de modificação.
- Jobs de fingerprint são serializados para evitar sobrecarga de CPU e memória em PCs mais antigos.
- Letras atuais da biblioteca, inclusive itens Offline, têm prioridade sobre cache remoto antigo.
- Cancelar um pedido não cancela uma análise compartilhada por outra faixa/fila. Se o último solicitante cancelar antes de o trabalho começar, a tarefa sai da fila.
- O histórico de estados mantém no máximo 250 faixas recentes.

Progresso ponderado: 82% implementado; 18% restante.

## Estados por música — atualização

A interface agora pode mostrar a consulta de perfil, a busca de letra, o alinhamento ASR de palavras e o salvamento do rascunho para revisão. O estado `Salvando` da descoberta significa cache de letra; `Salvando perfil` é o perfil WordCue `NeedsReview`. Nenhum dos dois significa perfil validado.


**Correção do percentual:** a checklist anterior somava 108 pontos. O valor de 82% foi substituído pelo cálculo corrigido: **76% implementado e 24% restante**, com pesos que somam exatamente 100.

## Revisão segura e destaque de palavras

O rascunho de sincronização por palavra pode ser aprovado na aba de sincronização manual. A aprovação mostra uma amostra temporizada e exige áudio local exato, composição, revisão de letra, confiança mínima de 90% e confirmação do operador. Sem qualquer requisito, o perfil permanece NeedsReview.

Depois de Validado, o mesmo arquivo local pode reaproveitar os tempos e destacar a palavra ativa na projeção local, inclusive após pause e seek. O Holyrics continua recebendo sincronização por frases.


### Teste adicional de integridade Whisper

A suíte automatizada verifica o caso de arquivo com tamanho correto, mas conteúdo/hash incorreto. O gerenciador deve isolá-lo e rejeitá-lo sem iniciar download no teste. O workflow Windows #1702 está executando essa regressão.

### Preparação de áudio local pelo coordenador compartilhado

O fluxo de MP3/WAV local foi encaminhado ao mesmo coordenador de preparação. Ele calcula o fingerprint, consulta candidatos, calcula a revisão da letra e só retorna perfil Validated quando a composição, o áudio e a letra coincidem exatamente. A interface mantém a proteção contra conclusão atrasada de uma música anterior.

## Preparação de MP3/WAV

O fluxo de áudio local também utiliza o coordenador compartilhado. O fingerprint é calculado em streaming, sem manter a faixa inteira na memória, e o cache é renovado quando o arquivo muda. A preparação procura perfis locais exatos usando também a revisão da letra.


## Validação mais recente

CI #1706 concluiu compilação, testes, pacote portátil, instalador e upload com sucesso. CI #1707 passou compilação, testes e pacote portátil, incluindo a regressão de limpeza do arquivo temporário; o instalador ainda estava em execução na última consulta. A engenharia está em **81% concluída / 19% restante**.


## CI Windows concluído

O CI #1707 passou em compilação, testes, pacote portátil, instalador e upload dos artefatos. A limpeza do spool temporário em áudio silencioso também foi validada. Ainda falta o teste manual em PC real e projeção/Holyrics.


## Assinatura harmônica para encontrar versões em outros tons

A preparação local agora calcula também uma assinatura harmônica aproximada, baseada em FFT e classes de altura, que pode localizar perfis da mesma composição possivelmente transpostos. Esses perfis aparecem como candidatos para revisão. A assinatura não é prova da mesma sequência de acordes ou arranjo e nunca aplica tempos sozinha: o fingerprint exato do áudio e a revisão exata da letra continuam obrigatórios.

Cada palavra reconhecida também guarda sua própria confiança. Para aprovar um perfil, a confiança geral precisa ser de pelo menos 90% e cada palavra precisa ter ao menos 82%.

CI #1711 passou build, testes e instalador; CI #1716 e #1717 passaram build/testes da integração de candidatos e da trava de hash exato. Empacotamento dos dois últimos workflows estava em andamento na última consulta.

Progresso ponderado: **83% concluído; 17% restante**.


## Correspondência automática sem escolha manual

O sistema pode salvar automaticamente uma letra sincronizada quando título/intérprete combinam com score suficiente, artista compatível, não há resultado concorrente semelhante e existem tempos para pelo menos duas frases. Resultados ambíguos, texto sem tempos ou artista incompatível ficam para revisão. A música atual só recebe o resultado se a sessão continuar igual e não houver letra/cues manuais.

O score é heurística interna, não probabilidade estatística. Essa automação não substitui o alinhamento de palavras cantadas.

Aceite manual preparado em `docs/AI_LYRICS_SYNC_ENGINE_MANUAL_ACCEPTANCE.md`.

Progresso ponderado: **84% concluído; 16% restante**.


## Auditoria das rotas e interpretação da pontuação

Foi confirmada a ligação ao mesmo coordenador em Ao Vivo, Próxima música, Pedidos, fila remota (req/lib/url), Histórico e reprodução local MP3/WAV.

A pontuação de cada palavra é similaridade textual entre a letra e os tokens reconhecidos pelo Whisper. Não é probabilidade acústica nem garantia de precisão dos tempos. Os limites de 82% por palavra e 90% médio são filtros de correspondência textual; o alinhamento forçado acústico real continua pendente.

Progresso ponderado: **85% concluído; 15% restante**.


## Assinatura temporal de arranjo

O fingerprint também observa a ordem relativa dos acordes em 12 segmentos do áudio, e não apenas a distribuição harmônica geral. Isso permite encontrar candidatos transpostos e tolerar uma mudança uniforme da duração global. Não reconhece com segurança mudanças locais de andamento, cortes ou repetições de refrão; continua sendo apenas um filtro de candidatos.

CI #1723 passou build e testes de ordem/transposição; CI #1724 passou build, testes de duração uniforme e pacote portátil. O instalador estava em execução na última consulta.

Progresso ponderado: **86% concluído; 14% restante**.


## Proteção da linha do tempo de palavras

Cada palavra precisa ter duração positiva. Antes de validar/aplicar um perfil, a sequência deve estar em ordem e não pode ter sobreposição superior a 80 ms. Sobreposições pequenas são toleradas nas bordas dos tokens do ASR. Palavras inválidas não são descartadas silenciosamente: o perfil é recusado para revisão.

## Setup WhisperX pt com automação do repositório

No Windows, use `tools/whisperx-aligner/prepare_whisperx_pt.ps1`:
- `-Install`: cria venv dedicado e instala PyTorch CPU, WhisperX e psutil;
- `-PreparePortugueseModel`: carrega/cacheia explicitamente o alinhador pt e pode acessar a rede;
- `-OfflineVerify`: força Hugging Face/Transformers offline e exige que o modelo já esteja em cache.

O script não ativa o backend do app. Depois da verificação, configurar manualmente `%APPDATA%\Lyravoxen\whisperx-alignment.json` conforme o guia. O app mantém o perfil NeedsReview.


WhisperX usa explicitamente o alinhador pt `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; o verificador imprime esse identificador. Registre o hash/versão dos pesos obtidos e não trate o download como validação de precisão musical.

O passo `-OfflineVerify` grava `%LOCALAPPDATA%\Lyravoxen\whisperx-pt-environment.json` com timestamp UTC, Python, PyTorch, WhisperX, identificador do alinhador e caminho do cache. Para calcular SHA-256 consolidado dos arquivos do modelo (pode levar algum tempo), execute `-OfflineVerify -HashModelFiles`; o manifesto inclui hash da pasta, quantidade de arquivos e bytes totais. Guarde o manifesto junto dos relatórios de avaliação, fora do repositório se contiver caminhos locais.
