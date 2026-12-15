# 14E — Corpus PT-BR autorizado, anotações e holdout

**Estado:** protocolo pronto; corpus real precisa ser fornecido/validado com direitos e consentimento.

Cada gravação: recording ID, SHA-256, formato/PCM, taxa/canais/duração, origem, titular dos direitos, autorização/licença para processamento e avaliação, retenção e consentimento. Não incluir mídia privada em repositório público; hash não substitui licença.

Separar treino/calibração/holdout por música/arranjo, sem recortes da mesma gravação em partições distintas. Pré-registrar holdout antes de ajustar limiares. Duas pessoas anotam independentemente início/fim por palavra e eventos/seções; adjudicador resolve divergências com trilha auditável. Preservar transcrição literal, pontuação/ocorrências, melismas, sustentações, backing vocals, repetições, omissões, entradas instrumentais e intervalos sem voz.

Métricas: WER/CER, cobertura lexical, omissões/extras, onset/offset mediano/P95/máximo, drift por seção, correspondência vocal→instrumental, abstenção e falsos positivos por música e agregado. Mínimo operacional proposto: 3 músicas PT-BR distintas autorizadas, cada uma com referência vocal e playback instrumental; ampliar antes de alegar generalização. Sem autorização documentada, arquivo inelegível. Nenhum corpus foi inventado/incorporado nesta rodada.

Validação do manifesto: objetos JSON com campos repetidos são rejeitados, inclusive em metadados internos; corrigir o manifesto local sem publicar conteúdo privado. Controle Remoto não recebe ou modifica este corpus.


## Candidato — consistência entre intake e leitores C#
Os codecs de manifesto e ground truth verificam membros JSON duplicados recursivamente antes de desserializar, reutilizando o validador já integrado em #4110. Os testes cobrem manifesto/annotation válidos, duplicatas de raiz, nomes escapados e objetos aninhados. Não valida direitos por si só, não cria anotações e não promove o gate. CI pendente.


## Revisão lexical — rejeição de ambiguidades de entrada
O conversor de anotações rejeita nomes de colunas CSV duplicados, linhas com valores faltantes ou excedentes e membros JSON duplicados no resumo de batch antes de vincular a revisão humana. Campos opcionais vazios continuam aceitos. Regressões no harness corpus_intake_tests.py; não cria anotações, não comprova direitos ou aceite acústico. CI pendente.

## Exportação de revisão sem sobrescrita — candidato
O conversor lexical passa a rejeitar sintaxe CSV malformada pelo parser estrito e retorna código 2 no CLI. O argumento `--output` exige um caminho novo (criação exclusiva); para repetir uma avaliação, escolher outro nome. Entradas e relatórios anteriores não são substituídos. Dois testes de regressão cobrem colisões com entradas/relatório, exportação válida e aspas malformadas. CI pendente; não constitui prova de canto humano nem promoção do gate.

## ELAN EAF — seleção inequívoca de anotações
O conversor rejeita TIER_ID duplicado (inclusive quando uma das camadas não possui anotação alinhável) e exige exatamente um ANNOTATION_VALUE por anotação selecionada. Valores explicitamente vazios continuam ignorados. Teste com fixture válida e três entradas ambíguas. CI pendente; proteção de evidência, não demonstra sincronismo real.

## Avaliador lexical — limites uniformes
O modo JSON legado também rejeita membros duplicados, aplica o limite existente de 2 milhões de células LCS antes da alocação e exige um destino novo para relatórios. Preserva a avaliação de entradas válidas sem alterar métricas ou critérios de aceite. Para repetir, use outro caminho de saída. Regressão CLI positiva e negativa incluída; CI pendente.
