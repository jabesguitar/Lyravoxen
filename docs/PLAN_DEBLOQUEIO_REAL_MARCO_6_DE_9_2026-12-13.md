# Plano de desbloqueio real do marco 6/9 — 13/12/2026

## Objetivo e decisão operacional

Sair do estado funcional 5/9 por evidência acústica real, não por aumento de builds, fixtures, mocks ou testes de contrato. O foco passa a ser aquisição/produção de corpus autorizado, anotação humana independente, provisão legítima do runtime/modelo e execução end-to-end vocal → instrumental.

**Não usar dark web, vazamentos, scraping de conteúdo protegido, credenciais não autorizadas ou modelos com licença incompatível.** Isso não é necessário e cria riscos de direitos, segurança e contaminação do corpus. Dados privados ficam fora do GitHub.

## Diagnóstico do bloqueio

O repositório já contém:
- \`tools/whisperx-aligner/validate_corpus_intake.py\` para validar integridade do corpus privado;
- \`tools/whisperx-aligner/annotations_to_json.py\` para importar CSV/ELAN EAF;
- \`AcousticAnchorCandidateProducer\`, \`VocalPlaybackIncrementalSessionOrchestrator\`, \`PlaybackReferenceAlignmentService\`, \`VocalToInstrumentalAnchorMapper\`;
- \`VocalInstrumentalGroundTruthContract/Loader\` e \`AuthorizedSingingCorpusManifestValidator\`;
- adapter/composição mVocalToolkit com política candidate-only/shadow-only e trust fail-closed.

O bloqueio não é falta de codec nem de mais um agente de programação. São três dependências externas:
1. três pares PT-BR vocal/instrumental reais com autorização escrita e letras autorizadas;
2. duas pessoas anotadoras independentes e uma pessoa adjudicadora por gravação;
3. runtime/modelo realmente executável e provisionado por seu responsável, com manifest/hash/assinatura/trust anchor legítimos, se o caminho de produção exigir esse gate.

## Rota A — preferencial e mais rápida: gravações produzidas sob controle do usuário

Solicitar a três músicos/produtores de confiança (por exemplo, equipe musical da igreja, estúdio local ou compositor independente) três músicas distintas em português brasileiro. O caminho ideal é exportar os stems diretamente da mesma sessão DAW, sem separação por IA.

Para cada música:
- vocal isolado e instrumental/acompanhamento completo, exportados do mesmo projeto e mesmo início de timeline;
- duração idêntica e sem deslocamento temporal entre stems;
- WAV PCM sem compressão, preferencialmente 24-bit, 44.1 kHz ou 48 kHz; manter a mesma taxa nos dois arquivos;
- vocal mono ou estéreo conforme a fonte; instrumental estéreo;
- letra final em UTF-8, vinculada à gravação e autorizada;
- metadados: ID pseudônimo, BPM/tom se conhecidos, duração, sample rate, origem e versão;
- declaração assinada pelo titular cobrindo gravação vocal, instrumental, composição/letra, processamento local, avaliação de modelos e armazenamento privado. Não presumir que autorização de uma gravação cobre a composição ou a letra.

Os três pares devem ser de identidades musicais diferentes. Separar por música (nunca por trecho da mesma música): uma em train, uma em dev e uma em holdout. Três pares constituem o mínimo do gate 6/9, não uma amostra estatística ampla; a limitação deve constar no relatório.

## Rota B — alternativa comercial licenciada

XIM Audio publica um catálogo de 2.006 pares acapella/instrumental, cerca de 222 horas, descritos como alinhados da mesma sessão e licenciados para uso comercial em modelos de separação/vocais. O catálogo público consultado não informa distribuição PT-BR. A licença padrão também declara que composição e letras não estão incluídas. Portanto:
- pedir amostra de avaliação explicitamente PT-BR;
- pedir confirmação por escrito de direitos de gravação, uso de avaliação e permissão de armazenar/processar localmente;
- obter direitos separados da composição/letra;
- não comprar nem incorporar se não confirmarem idioma e escopo de uso.

Links:
- https://ximaudio.com/data/acapella-instrumental-pairs
- https://ximaudio.com/licence
- https://ximaudio.com/request

Não usar CoVox ou outros corpora non-commercial para produto comercial sem autorização específica. Não usar datasets sem prova de licença/consentimento.

## Ferramentas necessárias — sem inventar novos codecs

- **Formato canônico:** WAV PCM 24-bit / 44.1 ou 48 kHz. Evitar MP3/AAC como fonte de referência por perdas e ambiguidades de atraso/encoder.
- **FFmpeg:** já usado no toolchain para inspeção/conversão quando necessário; não é o bloqueio e não requer novo codec proprietário. Preservar início, duração, canais e taxa; registrar comando e hashes.
- **ELAN:** anotação temporal multi-tier e exportação EAF; usar uma cópia independente por anotador. Manual: https://www.mpi.nl/tools/elan
- **Praat:** revisão acústica, TextGrid, inspeção de forma de onda/espectrograma e pontos/intervalos. https://praat.org/praat
- **Audacity:** inspeção de forma de onda/espectrograma e cortes de diagnóstico, sem alterar os originais. https://www.audacityteam.org/
- **Runner Lyravoxen já existente:** validar/importar o corpus e executar o caminho vocal → instrumental; não criar um segundo harness ou mapper.

ELAN e Praat são ferramentas de anotação, não substitutos de anotadores humanos. Os dois anotadores devem trabalhar sem ver os tempos um do outro nem a saída do modelo. A adjudicação ocorre depois.

## Papéis/auxiliares a recrutar

Não existe, neste ambiente, ferramenta conectada para iniciar Codex/Claude/Antigravity ou um agente Railway de engenharia. Não alegar execução desses agentes. Os papéis que realmente desbloqueiam o gate são:
1. **Titular/compositor/produtor:** entrega três pares exportados da sessão original e assina autorização.
2. **Anotador A (PT-BR):** experiência com transcrição musical/fonética; cria EAF ou TextGrid independente.
3. **Anotador B (PT-BR):** pessoa diferente, repete a anotação às cegas.
4. **Adjudicador:** resolve divergências com acesso às duas anotações e ao áudio; pode ser um foneticista/linguista ou profissional experiente em transcrição musical, distinto dos anotadores.
5. **Responsável do runtime/modelo (mVocalToolkit/host):** fornece pacote/runtime, versão, modelo PT-BR, hash, licença, endpoint/credenciais de teste autorizadas e manifesto/assinatura/certificado/trust anchor legítimos. Não gerar chaves nem falsificar assinatura.
6. **Operador de teste:** executa o app Windows Principal e registra logs/hashes/relatório sem publicar áudio ou letras.

O mesmo indivíduo não pode ocupar os dois papéis de anotador. O adjudicador também deve ser distinto conforme o contrato de intake atual.

## Formato da anotação

Para cada vocal, dois arquivos independentes e um adjudicado. Cada linha deve conter:
\`word,start,end,section_id,occurrence_id,layer\`

- \`start\`/\`end\` em segundos, intervalos positivos, monotônicos e dentro da duração;
- grafia literal PT-BR, sem corrigir a letra para coincidir com o modelo;
- \`section_id\` identifica verso/refrão/ponte;
- \`occurrence_id\` distingue repetições do mesmo refrão;
- \`layer\` identifica a camada vocal anotada (ex.: lead/backing), sem inferir isso do nome do tier ELAN;
- duas anotações independentes devem ter IDs de anotador distintos e conteúdo/hash distintos;
- adjudicação deve registrar divergências resolvidas e responsável.

## Plano de execução e critérios de saída

| Etapa | Ação | Evidência de conclusão |
|---|---|---|
| 0. Provisionar | confirmar responsável do runtime, versão/modelo PT, licença, hashes, assinatura/trust e acesso de teste | pacote legítimo instalado/verificado; sem bypass |
| 1. Receber | obter três pares, letras e autorizações | seis WAV + três letras + três autorizações, guardados privadamente |
| 2. Preparar | conferir PCM, taxa, canais, duração, alinhamento de stems e hashes | manifesto privado passa \`validate_corpus_intake.py\` |
| 3. Anotar | dois anotadores independentes por música; adjudicador resolve divergências | seis anotações independentes + três adjudicadas |
| 4. Split | train/dev/holdout por identidade musical | nenhuma música/versão duplicada atravessa splits |
| 5. Executar | rodar o runtime real no vocal e transferir âncoras para instrumental, pelo fluxo Principal existente | resultados não simulados, logs, hashes, estados de revisão e saída do mapper |
| 6. Avaliar | comparar candidatos com ground truth adjudicado e inspecionar falhas/abstenções | relatório por música e agregado; cobertura, omissões/extras, P50/P95/máximo/drift como diagnóstico; sem declarar calibração 7/9 |
| 7. Aceitar | revisão humana do resultado e registro das limitações | evidência reproduzível e aceite do gate 6/9 |

**Gate 6/9:** só marcar concluído quando as três gravações autorizadas forem processadas pelo caminho real vocal→instrumental e a evidência de corpus/anotação/holdout estiver íntegra. Se o runtime estiver em shadow/candidate-only, o resultado pode provar execução acústica candidata sob revisão, mas não autoriza promoção automática. Manter \`unsigned\`, \`NeedsReview\`, \`MappedForReview\` e trust fail-closed.

## Cronograma operacional proposto (dependente de disponibilidade externa)

- Bloco A — recebimento e direitos: 30–90 min após o produtor entregar os arquivos e autorizações.
- Bloco B — preparação e intake: 30–60 min após recebimento.
- Bloco C — anotação independente: 2–4 h de trabalho humano para três músicas curtas; paralelizável entre A e B.
- Bloco D — adjudicação: 45–90 min após as duas anotações.
- Bloco E — execução/diagnóstico no app: 1–2 h após runtime e corpus validados.
- Bloco F — revisão e documentação: 30–60 min.

Estimativas são planejamento, não promessa; dependem do tamanho das músicas, divergências e disponibilidade do runtime. O tempo de espera por pessoas/licença não pode ser eliminado com CI.

## Ação imediata para o usuário

A rota mais rápida é obter três pares da mesma sessão de músicos/produtores que autorizem gravação, composição e letra. Entregar os arquivos por anexo privado nesta conversa ou armazenamento privado aprovado; não fazer commit de áudio/letra. Se não houver três pares prontos, começar com uma música para validar o processo de anotação e formato, mas não declarar 6/9 até completar as três.

## Checkpoint técnico ao registrar este plano

- Branch: \`feature/ai-sync-original-left\`; não alterar \`main\`, Equipe, Android/APK/DeX ou layouts.
- Commit da proteção XML: \`d9eb6e843e9f026086fc842ebddfd153f838765b\`; run #3956 SUCCESS 6/6.
- Commit de testes ampliados UTF-16: \`34c0d74623381306e581b6f6ce35452d2cb8821d\`; run #3957 / \`49062081644\` SUCCESS 6/6.
- Progresso funcional permanece 5/9. O #3957 valida apenas testes/compilação/UI, não sincronização acústica.
- Nenhum corpus privado foi recebido ou incorporado.
