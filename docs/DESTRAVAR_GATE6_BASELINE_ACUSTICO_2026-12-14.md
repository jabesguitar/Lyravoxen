# Destravar 6/9 — caminho crítico e primeiro ensaio independente (14/12/2026)

## Diagnóstico comprovado
Base 81f147b8f2f193cfb74130af3bdfe2c03077e98f, #4091 ainda em execução na última consulta. #4089 e #4090 foram bloqueios distintos de contrato estático e compilação C#, não medições acústicas. AlignmentEngineConsensusService compara e nunca mescla/seleciona; AcousticAnchorCandidateProducer produz evidência não assinada; VocalToInstrumentalAnchorMapper exige evidência confiável e não autoriza projeção. Essas proteções não devem ser desativadas. Falta executar um caminho vertical com áudio real autorizado, ligar resultados por identidade e ocorrência, medir qualidade e só então promover. Corpus 14E exige três pares PT-BR distintos, direitos, dupla anotação, adjudicação e holdout; não confundir com número de builds. Prioridade: não criar mais wrappers/validadores sem execução.

## Pesquisa selecionada
- Sync Toolbox (https://github.com/groupmm/synctoolbox): DTW multiescala, chroma e ataques DLNCO. Baseline independente em vez de substituir o motor existente sem medir.
- https://github.com/jhuang448/LyricsAlignment-Multilingual: alinhamento especializado em canto e pitch conjunto; código MIT, verificar pesos/idiomas e desempenho PT-BR separadamente. WhisperX/Turbo Lyrics já presentes como rotas de comparação; verificar independência real dos modelos.
- https://github.com/ProjetoMPB/mpb-corpus: 500 peças, contorno melódico, ritmo e harmonia, CC BY 4.0, sem áudio/letra original. Usar para identidade/estrutura quando pertinente, não gate acústico.
- https://registry.opendata.aws/covers-br/: 102298 gravações, 26366 grupos; metadados/características não comerciais CC BY-NC-SA, sem áudio. Não incorporar no produto sem autorização.
- https://huggingface.co/datasets/Felipehonorato/pt_it_jamendolyrics: candidatos vocais portugueses; verificar PT-BR, licença original de áudio/letra e termos, não assumir pares ou tempos de palavra.
- https://github.com/musetric/musetric/issues/1129: corpus público de investigação com fontes e licenças por faixa; 11 portuguesas no inventário. Verificar individualmente. Não copiar material protegido nem usar dados NC em produto comercial.

## Experimento realizado
Executor Linux, Python com numpy 2.3.5, scipy 1.17.0, librosa 0.11.0. Sem .NET e sem DNS para download de mídia. Gerados dois WAVs de acordes/ataques originais, 12 eventos, 11 fronteiras avaliadas, variações locais de tempo, +3 semitons e camada senoidal extra simulando timbre (não canto). Controle negativo com outra progressão. Comparação com o mesmo sinal e DTW, alteração única: custo adicional de ataques.
- Chroma: erro mediano 4 ms, P95 53 ms, máximo 66 ms; custo 0.1576; negativo 0.3420.
- Chroma + ataques: erro mediano 4 ms, P95 7 ms, máximo 8 ms; custo 0.1640; negativo 0.3589.
- Correção de tom recuperada em ambos: 9 semitons módulo 12 (equivale a -3).
Os valores são um ensaio sintético específico, não precisão por palavra nem estimativa de uso real. DTW força um caminho até para o controle negativo; custos não são confiança calibrada. Não publicar cues nem assinar evidência. O script reproduz o núcleo e organiza a saída em JSON, sem alterar aplicativo/CI.

## Próxima implementação útil
Executar baseline e motor nativo no mesmo WAV autorizado e mesma referência temporal, comparar chroma/ataques, testar ausência de seções, refrões repetidos e cover homônimo; usar identidade de composição independente. Extrair voz e acompanhamento quando licenciado, alinhar texto confirmado com motor especializado + WhisperX, selecionar por qualidade medida em holdout, não por votação cega. Usar mapa de âncoras com abstinência por ocorrência ambígua; depois validar perfil e projetar 1 s antes. Fazer primeiro uma música real e depois gate completo. Proibir falsa promoção e não reduzir critérios. Ajuda/Remoto continuam inalterados neste experimento de laboratório sem nova função de produto; integrar os dois quando houver rota real. Sem gastos, main/Equipe/Android, workflow novo ou automação. Candidato funcional de transição permanece separado b5b002c. Marco 5/9.
