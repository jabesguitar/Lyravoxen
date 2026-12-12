# Corpus PT-BR e colaboração multiagente — avaliação de 12/12/2026

## Resultado objetivo

Nenhum dos dois corpora pesquisados substitui integralmente os pares vocais/instrumentais autorizados exigidos para o primeiro teste de transferência para playback instrumental. Eles podem apoiar pesquisa auxiliar, respeitando licença e escopo.

## CoVox — pesquisa vocal, não corpus de transferência instrumental

- 22 cantoras brasileiras; 1.320 vocalizações de seis excertos melódicos.
- Três estilos cantados (ninar, pop, ópera) e duas condições de fala; produções com letra original em português brasileiro e versões /lu/.
- Gravações AIFF, 24-bit/44.1 kHz; voz e fala pareadas por cantora/melodia.
- Licença informada: CC BY-NC-SA; uso não comercial, atribuição e compartilhamento sob os mesmos termos.
- Adequação: estudo não comercial de características de canto/fala, variação de estilo e alinhamento vocal preliminar.
- Limite: não contém stems de acompanhamento instrumental. Não é evidência de sincronismo vocal→instrumental nem pode ser distribuído em produto comercial.
- Fontes: https://link.springer.com/article/10.3758/s13428-025-02664-9
  https://www.ae.mpg.de/en/newsroom/news/news-article/article/covox-a-matched-vocal-dataset-for-comparing-singing-and-speech-styles.html
  https://osf.io/cgexn/

## MSingers — material coral com stems, licença pendente

- Artigo descreve 114 arquivos WAV de dez excertos corais brasileiros, com mixdown do conjunto e faixas individuais SATB, pitch tracks e partituras.
- Gravação descrita em 44.1 kHz/24-bit.
- Adequação potencial: pesquisa de separação de vozes, pitch tracking e relação voz individual→mix coral.
- Limites: a licença de uso/redistribuição não foi confirmada; a página de download citada no artigo não pôde ser acessada nesta verificação. O mixdown contém conjunto vocal coral, não acompanhamento instrumental.
- Status: candidato de pesquisa, não autorizado para o corpus do produto. Não baixar, distribuir nem incluir até confirmar permissão e licença com os autores.
- Fontes: https://compmus.ime.usp.br/sbcm/2017/papers/sbcm-2017-24.pdf
  Página citada pelos autores: http://inf.ufrgs.br/~rschramm/projects/msingers/

## Critério para liberar a execução 6/9

Exigir no mínimo três pares vocal/instrumental PT-BR, letras correspondentes, autorização e consentimento documentados para ambos os stems, hashes físicos, duas anotações humanas independentes por gravação, adjudicação e holdout sem vazamento. ELAN pode apoiar anotação independente; Sonic Visualiser, inspeção; MFA PT-BR, alinhamento automático comparativo. Nenhuma ferramenta ou corpus substitui consentimento nem prova precisão musical.

## Agentes auxiliares

O repositório contém `GEMINI.md` apontando para `AGENTS.md` e instruções do Copilot apontando para as mesmas regras. Foram adicionados subagentes Antigravity read-only para auditoria de continuidade, testes, confiança e performance. O Antigravity CLI documenta subagentes, `/swarm` e sessões remotas, mas nenhuma sessão foi iniciada nesta conversa ChatGPT. A ativação real depende do CLI no workspace local; não declarar agentes ativos antes de observar a execução.

- Antigravity CLI: https://antigravity.google/docs/getting-started/?app=antigravity&tab=cli
- Subagents: https://antigravity.google/docs/subagents/?app=cli
- Remote agents: https://antigravity.google/docs/cli/features/

