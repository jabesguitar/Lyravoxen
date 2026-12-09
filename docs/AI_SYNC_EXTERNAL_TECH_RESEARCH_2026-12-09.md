# Pesquisa técnica externa — sincronismo musical Lyravoxen
Data da auditoria: 09/12/2026
Branch de referência: feature/ai-sync-equipe-right

## Requisito de produto confirmado
- Quantidade de linhas por bloco vem da configuração do usuário: 1 a 10. Quatro linhas foi apenas exemplo.
- O próximo bloco deve estar preparado antes do trecho vocal correspondente; ao terminar o bloco atual, avançar para palavras/linhas seguintes, sem repetir o mesmo bloco.
- Refrão repetido é uma nova ocorrência musical e precisa reaparecer no momento correto; não deve ser eliminado como duplicação textual.
- Quando o playback for instrumental, os tempos precisam vir de uma gravação vocal de referência e ser transferidos para o instrumental por alinhamento entre gravações da mesma composição. Não usar duração total ou proporção linear como substituto de alinhamento.
- Sem identidade/ocorrência/timing confiáveis, a IA deve abster-se e preservar o fluxo manual.

## Candidatos de alinhamento avaliados

### 1. w2v-BERT 2.0 Music Lyrics CTC + ONNX INT8
- Modelo: https://huggingface.co/mrfakename/w2v-bert-2.0-music-lyrics-ctc
- Export CPU: https://huggingface.co/redbaty/ytm-lyrics-aligner
- O modelo é voltado a mix musical completo (voz + banda), não exige separação vocal para alinhar letras conhecidas; fornece emissões CTC e alinhamento de onsets de palavras/sílabas.
- 0,6B parâmetros; vocab de 921 tokens com scripts latinos e outros; modelo base e export indicam MIT. A variante ONNX INT8 é anunciada para CPU e tem aproximadamente 587 MB.
- Limitações documentadas: treinamento em janelas até 30 s; o conjunto de treinamento não está documentado; avaliação pública reporta CER em músicas sem discriminar português; word offsets não são confiáveis e precisam de refinamento de fronteira. A exportação ONNX não inclui os heads auxiliares VAD/F0.
- Decisão: candidato prioritário para teste de alinhamento da gravação vocal de referência, ainda não aprovado para incorporação/redistribuição sem validação PT-BR e revisão de proveniência. Não alinhar diretamente instrumental sem voz.

### 2. Turbo-Lyrics
- Código: https://github.com/LoggeL/turbo-lyrics (MIT).
- Pipeline local em CPU, caminho de referência alinha letra conhecida a stem vocal; fornece tempos por palavra e gate de qualidade. Possui modelos CTC Apache-2.0 para vários idiomas, incluindo português.
- Limitação: o checkpoint português é treinado para reconhecimento de fala, não especificamente canto; requer stem vocal. Benchmark publicado é em Apple M5 Pro e Zen 4, não em Intel i5/Xeon antigos.
- Decisão: reutilizar conceitos e avaliar como segunda rota quando houver stem vocal de referência; não declarar precisão PT-BR cantada sem avaliação.

### 3. Qwen3-ASR
- Código/modelo oficial: https://github.com/QwenLM/Qwen3-ASR
- Apache-2.0; suporta português e entrada com música/voz cantada, mas benchmarks de canto publicados são principalmente chinês/inglês. O Qwen3 ForcedAligner é de fala, não um alinhador calibrado para canto.
- Decisão: usar como hipótese de transcrição/checagem textual PT-BR, não como relógio acústico único.

### 4. Sylla-600M
- Modelo: https://huggingface.co/radiant-lyrics/sylla-600m-v1
- Resultados publicados incluem 95,9% de onsets dentro de 0,3 s no benchmark JamendoLyrics MultiLang (inglês, espanhol, alemão e francês) e 86,2% no conjunto indonésio.
- Não há resultado PT-BR publicado; modelo sob GPL-3.0 e treinamento usa gravações comerciais com letras cronometradas não distribuídas.
- Decisão: referência de pesquisa; não integrar no produto sem revisão de GPL/proveniência e sem avaliação PT-BR.

### 5. Turbo-RoFormer / separação vocal
- Código: https://github.com/LoggeL/turbo-roformer (MIT), mas os pesos BS-Roformer usados são de terceiros e seus termos não estão licenciados pelo repositório.
- O fast path depende de AVX512-BF16; Windows e CPUs Intel client sem esse conjunto usam caminho FP32 sem benchmark de velocidade. O benchmark de referência foi em Ryzen 7 8845HS; não comprova desempenho em i5/Xeon.
- Decisão: não empacotar os pesos até obter licença explícita e validar desempenho. Separação não é requisito se o CTC de mix completo resolver a referência vocal.

## Reconhecimento de covers e mapeamento temporal
- Pesquisa: CoversBR (https://github.com/SPLab-IT/CoversBR) contém 102.298 gravações em 26.366 grupos de obras/covers, com cerca de 42 mil faixas brasileiras; não distribui áudio, apenas metadados e características extraídas. Metadados/features são CC BY-NC-SA 4.0, logo não usar como recurso do produto nem redistribuir; serve apenas como referência de pesquisa sob os termos.
- Essentia implementa HPCP/chroma, cross-similarity e alinhamento local de subsequências para cover identification (https://essentia.upf.edu/tutorial_similarity_cover.html), mas a biblioteca é AGPLv3 para uso não comercial e seus modelos pré-treinados são CC BY-NC-SA 4.0 (https://essentia.upf.edu/licensing_information.html). Não adicionar a dependência ao produto sem licença comercial.
- Estratégia compatível: ampliar o serviço existente LocalAudioFingerprintService (não duplicar fingerprint) com sequência de features em resolução temporal adequada, comparação subsequencial com tolerância a transposição/andamento/intro e retorno do caminho de mapeamento referência→playback. Rankear candidatos por evidência acústica, exigir margem top-1/top-2 calibrada e abster-se em negativos difíceis. A comparação atual de 48 segmentos é apenas descoberta de candidatos e não valida timings.
- 4MuLA fornece letras/metadados e features em português, mas não áudio sincronizado; não resolve alinhamento acústico.

## Outras auditorias de licença
- Singhouse: repositório principal AGPL-3.0-only; subpacote lyricsync tem licença MIT própria. Não classificar o projeto inteiro como MIT.
- AutoKaraoke: GPL-3.0-or-later; referência arquitetural, não dependência aprovada.
- Ax-Easy Lyricist Sync Desktop: não foi localizada licença explícita no repositório; não copiar código.
- Open Karaoke: código MIT; revisar separadamente licença/proveniência de pesos, dependências e fontes de letras.
- Essentia e modelos NC: excluídos da distribuição até eventual licença comercial.

## Plano de engenharia resultante
1. Fechar Lote 07a: blocos configuráveis 1–10, fronteiras de seção/ocorrência, índice local reiniciado no próximo bloco e testes automatizados.
2. Lote 04.1: testes determinísticos da identidade/fingerprint já existente (mesma gravação, transposição, andamento, arranjo diferente, silêncio/ruído/áudio curto, progressões comuns e falsos positivos); score apenas para ranking, sem autoaceite.
3. Lote 04.2: subsequência/recortes/intro variável e caminho de alinhamento referência→instrumental; abstention para ambiguidade.
4. Lote 05: localizar letra e referência vocal com revisão de fonte/licença e ocorrência de seção.
5. Lote 06: comparar CTC music-specific, Qwen3-ASR e Turbo-Lyrics em gravações vocais PT-BR; validar onsets/coverage/drift; refinar offsets e qualidade.
6. Lote 07: fila contínua de blocos, tamanho ativo 1–10, lead medido pelo relógio do player e sem repetição acidental.
7. Lote 08: integração aditiva em Player/Ao Vivo/Próxima Música/Holyrics, cancelamento imediato ao trocar videoId.
8. Lote 09: corpus autorizado, teste em i5/Xeon e comparação com/sem AVX2. Não elevar score acústico sem corpus real.

## Limites de aceite
- Build/CI prova compilação e testes automatizados, não precisão de canto.
- Fixtures sintéticas provam contratos/algoritmos, não generalização PT-BR.
- Não usar Dark Web, vazamentos, bypass de DRM/autenticação ou pesos sem proveniência. Fontes públicas, licença revisada e checksums fixados.
- Score acústico permanece 92/100 até validação real autorizada.


## Implementação inicial do Lote 04.1 (preparada em 09/12/2026)
- O método existente de comparação de chroma foi separado em `ArrangementFeatureComparer`, sem duplicar o cálculo de fingerprint. `LocalAudioFingerprintService.CompareArrangementFeatures` delega para essa classe.
- Foi adicionada rejeição explícita para sequência cromática inteiramente vazia/silêncio; antes, duas sequências vazias poderiam produzir similaridade 1.0 por distância local zero, um falso positivo.
- Testes sintéticos cobrem mesma sequência, transposição global, sequência aleatória não relacionada, silêncio, prefixo/base64/dimensão inválidos.
- Isso só valida o contrato matemático do comparador. Não comprova cover real, não cria perfil sincronizado, não calibra threshold e não deve autorizar aplicação de timing. Próxima etapa: negativos difíceis (progressões comuns, arranjo distinto, intro diferente, duração/andamento variados), ranking top-1/top-2 e abstention.
