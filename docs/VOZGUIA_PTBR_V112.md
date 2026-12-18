# FastSync VozGuia • fonética brasileira V112

## O que mudou

Antes, o caminho local normalizava a letra para pesquisa antes de qualquer análise de pronúncia. Agora preserva também o original UTF-8. A versão simplificada continua disponível para comparação de palavras. A letra original permanece na prévia de revisão. O capítulo de fonética é opcional, experimental e sem execução nesta entrega.

1. O motor local mantém a busca de pares pelo acompanhamento e as verificações de identidade. A análise de voz recebe janelas mono de 16 kHz de até 30 segundos.
2. Um modelo CTC residente em CPU decodifica uma sequência livre, sem receber a letra como entrada. O reconhecimento do instrumental de controle usa o mesmo modelo. A posição temporal é estimada pelo passo de convolução, sem calibração independente.
3. Para APT e Facebook, a pronúncia esperada vem de dicionário IPA revisado ou G2P em pt-br. A correspondência usa os símbolos do vocabulário local e conserva símbolos compostos. As substituições de variantes regionais são aproximações a avaliar. Símbolos desconhecidos fazem a linha ficar indisponível.
4. Para CORAA, CORAA-CV8 e XLS-R 1B, comparar grafemas reconhecidos. Não converter rótulos ortográficos em fonemas por suposição.
5. Uma comparação por distância de edição localiza a sequência completa da linha dentro da hipótese livre. Candidatas repetidas, incompatíveis, muito curtas ou sem representação ficam fora. Exigir duas janelas concordantes. Os limiares iniciais de 0,8 de similaridade, 0,55 de mediana dos picos e 350 ms de variação são hipóteses de engenharia, não precisão medida.
6. A rota opcional exige concordância também com reconhecimento exato anterior e suporte acústico. Evidência de letra no controle bloqueia a linha. A nova condição pode reduzir a cobertura. As janelas sobrepostas não são ensaios independentes.
7. O JSON separa hipóteses fonéticas de prévias e mantém automaticProjection=false. As saídas de alinhamento forçado ficam separadas. O código não altera o player, WPF, layout ou a branch de produção.

## Componentes e pré-requisitos

| Código | Uso | Dependências locais |
|---|---|---|
| [VozGuia](../tools/jabesengine/candidates/vozguia_local.py) | Entrada de áudio e vídeo local | Python 3.11+, FFmpeg, NumPy, SciPy, faster-whisper e modelo local |
| [PT-BR](../tools/jabesengine/candidates/v112_ptbr.py) | Uma rede CTC, conversão e decisão | torch CPU, transformers com Wav2Vec2ForCTC, safetensors, eSpeak NG local e opcionalmente phonemizer |
| [Alinhamento](../tools/jabesengine/candidates/v112_forced.py) | Operação separada por recorte | MFA com align_one local ou UFPAlign/Kaldi ou Qwen3, praatio para TextGrid |
| [Inventário](../tools/jabesengine/runtime_inventory.py) | Sinais de instalação por projeto | Biblioteca padrão. GET local do Open WebUI somente sob solicitação explícita. Não autoriza inferência. |

O perfil não foi ativado no computador do operador. Não foram instalados pesos. O comando de preparação é separado do reconhecimento. Requer huggingface_hub e conexão apenas para a preparação. Usa a [revisão fixa do modelo](https://huggingface.co/caiocrocha/wav2vec2-large-xlsr-53-phoneme-portuguese/commit/847d58e5199a5cbfd6f3946ee3dcf9cf99574ea6) e verifica o SHA-256 do arquivo model.safetensors de 1.261.979.632 bytes. A validação desse arquivo não cobre os demais arquivos de configuração de uma pasta fornecida manualmente. O modelo pode confundir fonemas segundo o autor. A ficha de fala não garante resultados em música.

### Preparação futura

A partir de tools/jabesengine/candidates, para um ambiente que já tenha as dependências da rota selecionada, a preparação futura do APT é feita por `python v112_ptbr.py --prepare-apt MODELOS/apt-br`. O comando não foi executado nesta etapa. Manter modelos, configurações locais, gravações e textos privados fora do Git.

Usar uma cópia do [perfil de exemplo](../tools/jabesengine/candidates/vozguia.ptbr.example.json) fora do repositório. Caminhos relativos são resolvidos a partir do JSON. A entrada local lê, por ordem, --phonetics ARQUIVO, VOZGUIA_PTBR_CONFIG ou vozguia.ptbr.local.json ao lado do programa. Sem perfil, permanece o comportamento anterior. Configuração indicada mas ausente, pesos divergentes ou vocabulário incompatível interrompem a rota. Não há compra ou fallback em nuvem.

| kind | Interpretação | Condição |
|---|---|---|
| apt-br | Fonemas PT-BR | Versão e hash já indicados |
| espeak-multi | Fonemas multilíngues | Forçar pt-br no G2P. O modelo Facebook declara en-us como padrão |
| coraa | Letras portuguesas | Perfil Edresson |
| coraa-cv8 | Letras portuguesas | Perfil lgris |
| xls-r-1b | Letras portuguesas | Perfil jonatasgrosman, adiar se a memória for limitada |

Para os quatro perfis alternativos informar sha256 de uma origem verificada. Cada pasta precisa de model.safetensors único, config.json, preprocessor_config.json e vocab.json compatíveis. Não há carregamento de código remoto nem conversão automática de pickle. APT usa o vocabulário IPA, não encoded_vocab.json. O arquivo dictionary opcional contém uma palavra por linha, tabulação e símbolos IPA. A importação de dicts-br ou outra fonte exige conversão e revisão quando o alfabeto difere. A opção g2p aceita auto, espeak-ng, phonemizer ou dictionary. O cache evita reconverter a mesma palavra. Pronúncia por palavra não resolve todas as elisões de canto.

## Alinhadores independentes do caminho principal

O comando `python v112_forced.py trecho.wav trecho.txt perfil.json` recebe até 30 s de PCM 16 bits, mono a 16 kHz, e o texto correspondente. Usa caminhos locais do diretório de trabalho. Saída contém texto e tempos, portanto não publicar os registros originais. Exemplos de formato de configuração, que dependem do pacote instalado e do nome real do tier.

- MFA com interface clássica local `{"provider":"mfa","dictionary":"pt-br.dict","acoustic":"portuguese_mfa.zip","tier":"words"}`.
- UFPAlign `{"provider":"ufpalign","root":"/opt/ufpalign","tier":"words"}`. A distribuição precisa exportar o TextGrid junto do recorte temporário. Caso a instalação use outra pasta, importar a grade já exportada.
- TextGrid `{"provider":"textgrid","grid":"trecho.TextGrid","tier":"phones"}`. Para EasyAlign ou outra ferramenta que exporte esse formato.
- Qwen3 `{"provider":"qwen3-forced","folder":"MODELOS/Qwen3-ForcedAligner-0.6B"}`. Modelo local em português, separado do Qwen3-ASR.

Não interpretar uma grade preenchida a partir da letra como reconhecimento espontâneo. Comparar com referência humana independente, letra trocada, repetição de refrão e playback negativo quando a pausa for encerrada. Medir frases, erro de início, falsos positivos, cobertura, RAM e tempo por minuto. Não há ganho de V112 medido.

## Alternativas identificadas

- [xphoneBR](https://github.com/traderpedroso/xphoneBR) para G2P brasileiro e [BRAPA](https://github.com/Team-BRAPA/BRAPA-DiffSinger) para estudar a representação de canto. Exigem compatibilização dos símbolos antes de uso.
- [CTC Segmentation](https://github.com/lumaku/ctc-segmentation) para comparação futura com o alinhamento local.
- [Qwen3-ForcedAligner](https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B) para referências de fala em português. A implementação de chamada não demonstra precisão em canto.

[Inventário completo das três listas](INVENTARIO_TECNOLOGIAS_V112.md)
