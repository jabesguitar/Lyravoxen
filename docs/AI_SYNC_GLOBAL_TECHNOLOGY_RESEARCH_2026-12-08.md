> Protocolo: antes de usar este relatório, leia e cumpra AGENTS.md.

# Pesquisa global de tecnologias — sincronização musical e IA híbrida
**Data:** 08/12/2026

## Candidatos
- Qwen3-ASR: https://github.com/QwenLM/Qwen3-ASR — Apache-2.0; upstream declara fala, canto, músicas com BGM e Português. Avaliar 0.6B primeiro em CPU, concorrência 1; sem benchmark PT-BR no Lyravoxen.
- Qwen3-ForcedAligner: https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B-hf — Apache-2.0; inclui Português e timestamps por palavra, mas o upstream classifica o áudio como speech, não canto. Candidato experimental, nunca autoridade única.
- Singhouse/lyricsync: https://github.com/singhouse/singhouse — separação vocal, Needleman-Wunsch e ensemble CTC de quatro modelos; upstream informa 41 ms mediano em 20 faixas Jamendo. Resultado auto-reportado, não PT-BR. App AGPL-3.0-only; licença da biblioteca precisa ser revista separadamente.
- AutoKaraoke: https://github.com/GiacoBot/AutoKaraoke — referência de pipeline Qwen3-ASR + Qwen3-ForcedAligner + CTC/MMS e divergência para revisão. Código GPL-3.0; não copiar sem análise jurídica.
- ELYSY: https://github.com/gabrielxcom/elysy — referência de fluxo local Demucs + WhisperX; rever licenças de pesos individualmente.

## Pipeline candidato, ainda não aprovado como implementação final
1. Identidade do áudio por hash/fingerprint e duração; original imutável.
2. Separação vocal/instrumental local, com pesos/licença aprovados.
3. Qwen3-ASR em mix/stem para transcrição independente.
4. Qwen3-ForcedAligner, Turbo-Lyrics e mVocalToolkit como candidatos temporais independentes.
5. Mapear palavras por ocorrência de seção/refrão; comparar onset/offset, monotonicidade, pausas e drift.
6. Promover somente com gates acústicos validados e consenso independente; divergência mantém NeedsReview.
7. Pré-carregar blocos seguintes antes da projeção.

## Lacunas atuais
mVocalToolkit e Turbo-Lyrics são executados separadamente em modo sombra, sem orquestração conjunta nem aplicação à timeline/projeção. Não há separador neural Demucs/UVR/MDX integrado. Qwen3-ASR/ForcedAligner ainda não executam no app. O chat local precisa teste de inferência real, persistência e operação sem rede após instalação.

## Segurança
Não pesquisar nem baixar binários/pesos de serviços ocultos/Dark Web. Usar repositórios oficiais, model cards, releases verificáveis, hash/manifesto, revisão imutável e rollback. Separar licença do código, runtime, checkpoint, dataset e custom nodes.

## Critério
Exigir inferência real, arquivo recuperado, timestamps válidos, refrões repetidos corretos e benchmark com gravações cantadas PT-BR autorizadas, duas anotações independentes e adjudicação. Score musical permanece 92/100 até os gates acústicos e aceite físico Windows/Holyrics.
