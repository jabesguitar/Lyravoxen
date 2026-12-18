# JABESENGINE e FastSync VozGuia • V116 e V117

A versão de laboratório preserva o player, a interface e a saída ao vivo. O marco funcional permanece em 5/9. A detecção do acompanhamento e a validação do início das frases têm critérios separados. O reconhecimento de palavras por si só não autoriza projeção.

## O que passou a funcionar

- O roteador local consulta 42 registros novos. Cinco são prioridades de avaliação, 24 ficam em reserva e 13 aguardam identificação. Ele bloqueia ativação de serviços pagos, instalação automática e recomendações de design prematuras no Lyravoxen. Prioridade não significa instalação.
- A triagem local reduz o volume para revisão. O [log Q114](https://github.com/jabesguitar/Lyravoxen/actions/runs/50201219413) passou de 28.994 para 4.096 bytes na prévia. O [log V116](https://github.com/jabesguitar/Lyravoxen/actions/runs/50230069667) passou de 55.397 para 4.094 bytes. Os dois originais foram restaurados e conferidos byte a byte. As prévias omitem 310 e 562 linhas distintas respectivamente. A primeira versão da filtragem perdeu a linha de resultado acústico na prévia. A correção prioriza essas linhas e informa quantas ficaram de fora. Bytes não medem créditos.
- O processamento de uma caixa privada mantém o ZIP original, hashes de anexos, nós, ramificações e índice SQLite para pesquisa. A cada execução processa os ZIPs, logs e textos da pasta indicada, sem acessar contas. Dados não fornecidos não são recuperados. Usar pastas protegidas fora do Git. O armazenamento local não inclui criptografia própria.
- O VozGuia admite uma verificação opcional com o modelo local Nemotron 3.5 ASR de 0,6 bilhão de parâmetros. A opção compara a referência escolhida com o playback, considerando o deslocamento estimado. A saída é um evento adicional de revisão após a análise progressiva. O comparador conta coincidências em blocos ordenados e compara com a ordem invertida. Uma janela de 45 segundos pode não conter as seis linhas inteiras. Esse indicador não é uma taxa de acerto nem mede precisão temporal.
- [Primeira execução](https://github.com/jabesguitar/Lyravoxen/actions/runs/50230069667) em CPU com áudio real de Plena Paz. O modelo offline levou 14,08 s para processar duas janelas de 45 s e não devolveu palavras em nenhuma. A execução técnica foi bem-sucedida e a identificação textual falhou.
- [Segunda execução](https://github.com/jabesguitar/Lyravoxen/actions/runs/50230477255) em modo contínuo. O Nemotron retornou 0/13 no controle de fala sintética e 0/32 em cada uma das duas janelas cantadas de 0–45 s e 30–75 s. O instrumental ficou vazio. O CLI encerrou com sucesso e informou escrita dos dois arquivos, mas nenhum token alfabético chegou ao comparador. A causa permanece aberta. Não usar como fonte de tempos.
- Os 27 testes locais cobrem ingestão e reimportação, compactação, catálogo, seleção, fonética e controles. Uma simulação da verificação adicional confirmou que o atraso de 0,5 s chega ao adaptador e o evento final não envia comandos à saída ao vivo.
- O [roteador](https://github.com/jabesguitar/Lyravoxen/actions/runs/50230477273) passou os 45 controles anteriores. A [consulta de atualizações](https://github.com/jabesguitar/Lyravoxen/actions/runs/50230477364) passou oito verificações e registrou 48 itens observados sem qualificação, sete para revisão manual, quatro para qualificação, dois com identidade igual e dois indisponíveis. Essa consulta abrange um inventário diferente dos 42 itens de 18/12.
- A [primeira comparação V117](https://github.com/jabesguitar/Lyravoxen/actions/runs/50231066867) falhou ao serializar um inteiro NumPy. O adaptador agora converte a contagem antes da gravação. Na [reexecução](https://github.com/jabesguitar/Lyravoxen/actions/runs/50231276617), a fonte da Harpa expirou. O par alternativo verificado foi o Hino Nacional do MEC. Faster-Whisper small em CPU encontrou 10/13 palavras em ordem na mesma fala sintética e 16/28 no canto do MEC entre 18 e 63 segundos, contra três na ordem invertida e zero no instrumental correspondente. Na janela instrumental inicial de outro controle produziu 137 palavras espúrias, das quais uma coincidiu. Manter o controle negativo em cada trecho. Os cantos diferentes impedem comparar modelos diretamente nesse quesito. Nenhum intervalo foi aprovado para o aplicativo.

## Uso no laboratório

A partir de `tools/jabesengine`, com Python 3.11 ou superior, usar caminhos privados fora do repositório.

```sh
python inbox116.py /private/inbox /private/vault
python ingest116.py /private/inbox/export.zip /private/vault/exports --find Lyravoxen
python economy116.py /private/run.log /private/vault/logs --budget 4096
python -m unittest test_economy116 test_ingest116 test_v116
python candidates/vozguia_local.py VIDEO REFERENCIAS MODELO_WHISPER --nemotron CLI GGUF
```

A última chamada requer as dependências do VozGuia, FFmpeg, imageio-ffmpeg, o binário nemo-speech e o GGUF Q8 verificado no adaptador. Os insumos temporários da execução do GitHub não instalam esses componentes no computador do usuário. Não há agendamento novo.

## Escolhas anteriores

O roteador conserva as famílias de tecnologias das listas anteriores. FFmpeg faz a decodificação, Faster-Whisper produz hipóteses locais e a análise harmônica auxilia a seleção para revisão. O Qwen4-35B-A3B continua em reserva para texto e imagem. O Qwen3-ForcedAligner acertou a tolerância de 350 ms em 13 de 28 palavras no controle de deslocamento anterior. O vocabulário fonético incompatível do V113 segue bloqueado. Magnitude, Open WebUI e Locally Uncensored constam como itens de inventário sem instalação confirmada. A próxima evidência necessária é a comparação com tempos de frase independentes e a reprodução no aplicativo.

## Lista recebida em 18/12

Cada alternativa é uma proposta. Os links de itens pendentes apontam para possíveis correspondências. Não há ganho individual medido para as reservas.

|Nome recebido|Área|Estado|Alternativa|Uso ou ressalva|
|---|---|---|---|---|
|[Qwen 4](https://huggingface.co/Qwen/Qwen4-35B-A3B)|texto|reserva|Qwen3-ForcedAligner-0.6B|Qwen4-35B-A3B, Apache-2.0. Revisão de texto e imagem. Para tempo de canto, comparar alinhadores dedicados.|
|[PawerToys](https://github.com/microsoft/PowerToys)|ocr|reserva|Tesseract|PowerToys, MIT. Extração manual de texto no Windows.|
|[Buzz](https://github.com/chidiwilliams/buzz)|asr|reserva|faster-whisper|Buzz, MIT. Interface de revisão de transcrição local.|
|[Vert](https://github.com/VERT-sh/VERT)|conversão|reserva|FFmpeg local|VERT, AGPL-3.0. Verificar servidor de vídeo antes de usar arquivos privados.|
|[Krokiet](https://github.com/qarmin/czkawka)|arquivos|reserva|SHA-256|Krokiet da família Czkawka. Conferir licença da interface. Listar duplicatas sem apagar originais.|
|[Screenity](https://github.com/alyssaxuu/screenity)|captura|reserva|OBS Studio|Screenity, GPL-3.0. Gravação manual para reproduzir falhas.|
|[Our Free Model](https://github.com/Ebony-Vinyl/dsh-our-free-model)|modelos|identidade pendente|llama.cpp|Possível dsh-our-free-model. Termos e provedor incertos. Sem garantia de gratuidade.|
|[FFmapg 9](https://ffmpeg.org/download.html)|áudio|prioridade|FFmpeg já validado|FFmpeg 9.1 Gauss. Decodificação e normalização locais. LGPL-2.1+ ou GPL conforme compilação. Validar compatibilidade antes de atualizar.|
|[DrawVg](https://github.com/DRAWSVG/drawsvg-editor)|design|identidade pendente|Inkscape|Possível DrawSVG, LGPL-3.0. Edição de vetores.|
|[Wisper 8](https://github.com/openai/whisper)|asr|identidade pendente|faster-whisper|Whisper da OpenAI, MIT. Versão 8 não confirmada. Diferenciar do filtro whisper do FFmpeg.|
|[FFmpegSkill](https://github.com/kajisho5/ffmpeg-skill)|áudio|prioridade|FFprobe e FFmpeg|Candidato kajisho5, MIT. Padronizar comandos locais sem importar scripts externos.|
|[YouTube agent Skill](https://github.com/FenixAi312/youtube-agent-skill)|vídeo|identidade pendente|metadados do player autorizado|Possível FenixAi312, MIT. Metadados e legendas quando disponíveis e permitidos.|
|[Unslop](https://github.com/heydamir/unslop)|design|identidade pendente|lista local de revisão|Possível heydamir, CC BY 4.0. Revisar qualidade visual com atribuição.|
|[Elephant Goldfish](https://github.com/google/elephant-goldfish-model)|economia|prioridade|resumo e revisão independente|Google, Apache-2.0. Planejar com histórico e verificar com contexto reduzido. Ganho a medir.|
|[AgentReach](https://github.com/Panniantong/Agent-Reach)|pesquisa|reserva|busca pública direcionada|Agent-Reach, MIT. Conferir permissões das fontes e custos de serviços.|
|[Design taste](https://github.com/Leonxlnx/taste-skill)|design|reserva|guia visual local|Taste Skill, MIT. Referência para futuras telas.|
|[Grilling](https://github.com/mattpocock/skills)|requisitos|identidade pendente|perguntas agrupadas|Provável grill-me de Matt Pocock, MIT. Reservar para decisões bloqueantes.|
|[Fins skills](https://github.com/vercel-labs/skills)|pesquisa|identidade pendente|catálogo local|Provável find-skills da Vercel, MIT. Conferir origem e licença de cada extensão.|
|[Grill - me](https://github.com/mattpocock/skills)|requisitos|reserva|roteiro local|Grill-me, MIT. Pode coincidir com Grilling. Agrupar dúvidas essenciais.|
|[Astryx](https://github.com/meta/astryx)|design|reserva|componentes nativos|Meta Astryx, MIT. Componentes web em interfaces futuras.|
|[Hallmark](https://github.com/Nutlope/hallmark)|design|reserva|revisão local de interface|Hallmark de Nutlope, MIT. Referência visual.|
|[Mcp do 21st](https://github.com/21st-dev/magic-mcp)|design|reserva|componentes locais|Magic MCP, ISC para o cliente. Serviço pode ter limites e custos.|
|[Meetily](https://github.com/Zackriya-Solutions/meetily)|asr|reserva|whisper.cpp|Meetily, MIT no repositório. Reuniões com consentimento. Sem validação para canto.|
|[Joplin](https://github.com/laurent22/joplin)|memória|reserva|Markdown local|Joplin para consulta de notas. Verificar termos de cada componente e sincronização.|
|[Sharex](https://github.com/ShareX/ShareX)|captura|reserva|ferramenta de captura do Windows|ShareX, GPL-3.0. Usar apenas captura manual local sem envio automático.|
|REA|indefinida|identidade pendente|nenhuma definida|Sigla insuficiente. Pode coincidir com Raea.|
|[Ponytail](https://github.com/DietrichGebert/ponytail)|economia|reserva|revisão de complexidade|Ponytail, MIT. Limitar alterações ao necessário.|
|[Humanizer](https://github.com/blader/humanizer)|texto|reserva|revisão manual|Humanizer, MIT. Editar apenas resumos, preservando o original.|
|[Last 30 dias](https://github.com/mvanhorn/last30days-skill)|pesquisa|reserva|fontes públicas com filtro de data|last30days, MIT. APIs opcionais podem cobrar.|
|[Scrapling](https://github.com/D4Vinci/Scrapling)|pesquisa|reserva|consulta pública com cache|Scrapling, BSD-3-Clause. Usar em páginas autorizadas respeitando limites.|
|[Diagran design](https://github.com/luffy666code/diagram-design-skill)|design|identidade pendente|Mermaid|Possível diagram-design-skill, MIT. Documentar arquitetura.|
|[Omniroute](https://github.com/diegosouzapw/OmniRoute)|modelos|reserva|Ollama local|OmniRoute, MIT. Roteamento não elimina tarifas ou cotas dos provedores.|
|[Claude mem](https://github.com/thedotmack/claude-mem)|memória|reserva|SQLite e Markdown|Claude-Mem, Apache-2.0 no repositório. Conferir componentes e privacidade antes de indexar.|
|[Headroom](https://github.com/headroomlabs-ai/headroom)|economia|prioridade|filtragem local de logs|Headroom, Apache-2.0. Compactar cópias de saídas repetidas. Sem alteração da cota Plus.|
|[Task observer](https://github.com/Toessi/Taskobserver)|automação|identidade pendente|registro de execução local|Possível Taskobserver de Toessi, CC BY 4.0. Evitar monitoramento contínuo.|
|[Hearshot](https://github.com/AkemiFF/earshot)|asr|identidade pendente|whisper.cpp|Pode ser Earshot de AkemiFF. Exporta SRT e JSON. Conferir licença.|
|Soundeffects|áudio|identidade pendente|Openverse|Nome genérico. Conferir licença de cada efeito sonoro.|
|[Openverse](https://openverse.org/about)|áudio|reserva|gravações próprias|Busca de mídia com licenças abertas ou domínio público. Confirmar atribuição em cada arquivo.|
|[Obsidian wiki](https://github.com/obsidianmd/obsidian-skills)|memória|reserva|Markdown local|Obsidian Skills, MIT para as extensões. Aplicativo tem termos próprios.|
|[grafhfy](https://github.com/Graphify-Labs/graphify)|memória|identidade pendente|índice SQLite|Provável Graphify, Apache-2.0 e MIT. Mapear dependências por análise local.|
|[Raea](https://github.com/shinyobjectz/raea)|design|reserva|Blender|Render Anything Engine. Conferir licenças por componente e requisitos da GPU.|
|[Nemotron](https://huggingface.co/nvidia/nemotron-3.5-asr-streaming-0.6b)|asr|prioridade|faster-whisper|Nemotron 3.5 ASR Streaming 0.6B, OpenMDW-1.1. Inclui pt-BR e pt-PT. Medir latência, memória e precisão em canto antes de adotar.|
