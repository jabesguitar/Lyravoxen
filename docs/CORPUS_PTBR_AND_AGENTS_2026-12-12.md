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



## Pesquisa complementar — candidatos encontrados em 12/12/2026

- **Team BRAPA Public Corpus:** catálogo público de corpora de canto lista este recurso para português brasileiro com rótulos fonêmicos, mas informa **Custom ToS**, não licença aberta irrestrita. O repositório público da organização Team-BRAPA mostra ferramentas de fonética/síntese PT-BR, porém não foi possível confirmar um pacote de gravações pareadas vocal + instrumental nem obter termos de uso do corpus. Classificação: candidato para contato formal; não baixar nem usar no produto até receber os termos e confirmar o tipo de gravação.
- **GTSinger:** dataset global com WAV, TextGrid, JSON por gravação e partituras MusicXML; fontes públicas indicam licença CC BY-NC-SA 4.0 em mirrors. Não é opção de distribuição comercial e não foi confirmada uma partição PT-BR elegível; portanto não substitui o corpus de aceitação Lyravoxen.
- **CoVox:** confirmação bibliográfica atualizada: as participantes consentiram com partilha para fins não comerciais, sob CC BY-NC-SA. São performances vocais isoladas e fala; não fornece playback instrumental pareado. Pode apoiar estudo vocal não comercial, mas não fecha transferência vocal→instrumental nem o gate comercial.
- **Conclusão operacional:** nenhum candidato localizado remove o bloqueio da execução 6/9. O melhor próximo contato externo é solicitar ao Team BRAPA os termos completos, escopo de uso comercial, acesso aos arquivos originais e confirmação de stems instrumentais correspondentes. Em paralelo, coletar três pares de gravações próprias com cessão/consentimento escritos continua sendo o caminho mais direto.
- Referências de pesquisa: https://github-wiki-see.page/m/openvpi/MakeDiffSinger/wiki/Public-datasets ; https://huggingface.co/datasets/GTSinger/GTSinger ; https://link.springer.com/article/10.3758/s13428-025-02664-9 ; https://www.ae.mpg.de/en/newsroom/news/news-article/article/covox-a-matched-vocal-dataset-for-comparing-singing-and-speech-styles.html
