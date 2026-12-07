# Protocolo de validação musical WhisperX — pt-BR

Status: preparado; execução com áudio real ainda pendente. Não atribui precisão por inspeção de código ou CI.

## Objetivo
Medir alinhamento palavra a palavra de canto em português brasileiro, comparando saída WhisperX local com anotação manual independente, sem promover automaticamente perfis.

## Conjunto de avaliação
Usar no mínimo três gravações com autorização de uso para teste. Preferir gravações distintas, não três cortes da mesma faixa. Guardar localmente os áudios e registrar somente identificadores internos/checksums no relatório; não versionar áudio, letra protegida ou dados pessoais no Git.

Cobrir, entre as três faixas:
- refrão repetido pelo menos duas vezes, com ocorrência de seção identificada;
- ad-libs e backing vocals (anotar camada principal e secundária separadamente);
- pausas instrumentais e introduções/interlúdios;
- pronúncia regional, contrações, melismas e palavras sustentadas;
- mudanças de andamento e rubato.

## Referência manual independente
1. Dois passes de anotação, separados do resultado WhisperX: anotador marca início/fim de cada palavra audível na faixa principal.
2. Em caso de desacordo, registrar adjudicação e incerteza; não ajustar anotação para coincidir com WhisperX.
3. Registrar versão exata da letra revisada, offsets, ocorrência de refrão, seção e camada vocal.
4. Para ocorrências repetidas, usar occurrence_id/section_id para evitar associação do refrão 1 com o refrão 2.
5. Não exigir anotação de palavra não audível; marcar como inaudível/variante, mantendo rastro da decisão.

## Execução local
- Instalar Python 3.10/3.11 64-bit, FFmpeg, PyTorch CPU e WhisperX em ambiente virtual dedicado, conforme WHISPERX_FORCED_ALIGNMENT_SETUP.md.
- Preparar modelo pt explicitamente, confirmar diretório, registrar versão/hash/licença e tamanho em disco.
- Desconectar rede após cache/modelo pronto. Executar o worker pelo próprio app e também teste direto, registrando confirmação de ausência de tentativas de rede.
- Usar mesmo áudio e letra exata da referência. Não truncar a música para caber no modelo; se particionar, manter offset global e sobreposição documentados.
- Repetir cada execução ao menos duas vezes para identificar variação de saída/consumo.

## Métricas obrigatórias
- cobertura de palavras pareadas por sequência e omissões;
- palavras extras/duplicadas;
- erro absoluto de início, fim e ponto médio em ms;
- mediana e P95 do erro absoluto;
- deslocamentos entre ocorrências de refrão;
- CPU média/pico, RAM pico e tempo total;
- status do motor (NeedsReview obrigatório) e fallback/timeout/cancelamento.

## Cenários específicos
- Refrão repetido: cada ocorrência deve ser tratada separadamente; falso pareamento entre refrões é falha.
- Ad-libs: não podem deslocar a sequência da voz principal.
- Backing vocals: avaliar como camada separada, nunca misturar cegamente na ordem principal.
- Instrumental: não inventar palavras nem distribuir artificialmente tempos pela pausa.
- Pronúncia: reportar variantes fonéticas sem alterar a letra original/metadados.
- Mudança de andamento: medir erro local por seção, não apenas média global.

## Critério de aprovação
Não estabelecer limiar numérico retrospectivamente. Antes de olhar os resultados, o responsável deve definir e registrar tolerâncias de aplicação; manter NeedsReview por padrão. Qualquer métrica ausente resulta em NÃO TESTADO, não zero erro. Precisão musical não será declarada com menos de três faixas, referência manual independente e relatório reproduzível.

## Privacidade e integridade
- Somente gravações autorizadas.
- Não incluir os arquivos de áudio ou letra protegida no repositório.
- Guardar relatório sem dados pessoais; usar IDs anonimizados.
- Preservar letra original, pontuação, idioma e metadados; normalização serve apenas para avaliação.

## Artefatos
- tools/whisperx-aligner/evaluate_alignment.py: compara JSON de referência independente com JSON previsto e gera cobertura, omissões/extras, erro mediano/P95 e lista de erros pareados.
- tests/fixtures/whisperx-evaluation/README.md: esquema das anotações e orientação para amostras externas não versionadas.

## Regras de pareamento de ocorrências e camadas (adicionado)

Para cada palavra, registrar `section_id`, `occurrence_id` e `layer` na referência e na previsão. O avaliador agrupa pela tripla antes de executar LCS, impedindo que a palavra de um refrão seja pareada com a mesma palavra de outra ocorrência ou de backing vocal. IDs devem ser idênticos nos dois lados; IDs ausentes entram na sequência legada vazia e não podem ser misturados com grupos identificados.

A saída apresenta contagens por grupo, omissões/extras, erros absolutos de início/fim/ponto médio e mediana/P95. Grupos presentes apenas na previsão também são reportados como extras. A separação por ID é um controle de avaliação, não um mecanismo de reconhecimento automático de camadas: a anotação humana precisa atribuir os IDs.

## Telemetria coletada automaticamente pelo worker

O worker inclui duração real do processo e, quando `psutil` está disponível, CPU média estimada e RSS de RAM após o alinhamento. RAM reportada é RSS no fim da execução, não pico; para pico, registrar amostragem externa em futuras rodadas. Campos ausentes/null são NÃO MEDIDOS, nunca zero. A camada C# valida finitude e não negatividade e preserva os dados no resultado.

## Execução reproduzível em lote

A ferramenta `tools/whisperx-aligner/run_validation_batch.py` executa o worker local duas vezes por faixa (configurável), grava a resposta bruta e cria CSV de previsão para anotação de seção/ocorrência/camada. O resumo inclui SHA-256 do áudio, duração e recursos disponíveis. Use manifesto local com pelo menos três gravações autorizadas, mantenha resultados fora do Git e depois passe CSV de referência/previsão pelo conversor e avaliador. Se o modelo não estiver em cache, a execução offline deve falhar claramente; não baixar modelo durante a avaliação.

## Identidade explícita do modelo de alinhamento pt

Worker e verificador agora fixam o modelo de alinhamento português `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`, em vez de depender apenas do mapeamento padrão mutável do WhisperX. O repositório oficial WhisperX lista esse modelo para o código de idioma `pt`. A preparação deve registrar a versão/hash dos pesos realmente baixados, a licença e a data; a disponibilidade do modelo não é prova de qualidade em canto. Fonte de implementação: https://github.com/m-bain/whisperX/blob/main/whisperx/alignment.py

O passo `-OfflineVerify` grava `%LOCALAPPDATA%\Lyravoxen\whisperx-pt-environment.json` com timestamp UTC, Python, PyTorch, WhisperX, identificador do alinhador e caminho do cache. Para calcular SHA-256 consolidado dos arquivos do modelo (pode levar algum tempo), execute `-OfflineVerify -HashModelFiles`; o manifesto inclui hash da pasta, quantidade de arquivos e bytes totais. Guarde o manifesto junto dos relatórios de avaliação, fora do repositório se contiver caminhos locais.

O runner em lote exige o manifesto produzido por `-OfflineVerify`; não inicia se o modelo não estiver verificado offline ou se o ID do alinhador não for o fixado. Isso vincula cada lote à identidade do modelo/ambiente usado.

O resumo também compara cada repetição com a primeira: estabilidade da sequência de palavras, omissões/extras e jitter absoluto de início/fim/ponto médio (mediana, P95 e máximo). Isso mede repetibilidade do worker, não precisão; só a comparação com referência manual independente mede erro musical.

O avaliador calcula também o drift linear assinado do erro de ponto médio ao longo do tempo (ms/min), globalmente e por seção/ocorrência/camada. O drift indica tendência de adiantar/atrasar progressivamente; não substitui mediana/P95 nem análise de mudanças locais de andamento. Com menos de duas palavras pareadas no grupo, o drift fica null.


## Validação estrita de identidade no aceite final

A execução final deve usar a opção --require-identities do evaluate_alignment.py. Nesse modo, toda palavra da referência e da previsão precisa conter section_id, occurrence_id e layer não vazios; previsão vazia também é rejeitada. Isso impede que a avaliação final produza métricas agregadas tratando refrões repetidos ou backing vocals como uma única sequência sem identidade. O modo legado permanece disponível para inspeções exploratórias, mas não deve aprovar a validação musical final.


## Integridade do conjunto e contrato do worker — lote 59

O runner de aceite deve rejeitar caminhos absolutos ou que escapem da pasta do manifesto, inclusive por resolução de symlinks. Os três casos precisam ter hashes SHA-256 de áudio distintos. Cada resposta do worker deve declarar protocolo v1, engine whisperx, language_code pt e o modelo português fixado; duração e intervalos devem ser finitos, positivos, ordenados e contidos na duração, com pelo menos duas palavras. Score opcional deve ficar em [0,1], e métricas de CPU/RAM/tempo devem ser finitas e não negativas. Tokens normalizados vazios não podem ser pareados na comparação de repetibilidade. Os testes usam worker fake para validar contrato; não substituem áudio real.


Nota de integridade: a checagem SHA-256 do runner exclui cópias byte-a-byte idênticas, mas não é um detector de identidade musical; a mesma gravação reencodificada pode ter hash diferente. A independência musical dos três casos exige revisão humana e comprovação de autorização.


Lote 60 — validação estática de prontidão do pipeline (2026-12-06)

- Auditoria em HEAD inicial `50e9ab7fa2e1da7d737686e18999aafa4fb8d17a`; branch exclusiva `feature/ai-lyrics-sync-engine`.
- O pipeline existente já contém `run_validation_batch.py`, `annotations_to_json.py`, `evaluate_alignment.py --require-identities`, worker WhisperX, modelo pt fixado e roteiro de aceite. Não foi criado segundo motor nem repetido o Lote 59.
- Batch runner exige pelo menos três casos, manifesto offline verificado, modelo pt fixado, execução CPU, caminhos contidos, hashes distintos e contrato do worker; duas execuções por caso no padrão documentado.
- Batch runner produz CSV previsto com section_id/occurrence_id vazios intencionalmente; a anotação humana deve atribuir seção, ocorrência e camada antes da avaliação estrita. Não preencher identidades automaticamente.
- O conversor `annotations_to_json.py` exige colunas word/start/end, valida intervalos e aceita identidades; avaliador estrito exige identidades completas.
- Runbook exige três gravações cantadas pt-BR, autorizadas, letras exatas, duas anotações independentes e adjudicação, relatório de cobertura/omissões/extras/mediana/P95/drift/CPU/RAM/tempo e aceite Windows/Holyrics.
- Não há áudio autorizado, letras/referências independentes nem PC/Holyrics físico fornecidos nesta sessão. Nenhuma inferência WhisperX real foi executada. Não conceder os 8 pontos.
- CI #2280 / run 47701274348 continua sendo a evidência terminal para o último código validado `a809c82407d5593856d1a27cd67c5aac7c9ccccd`; confirma build/testes/artefatos e não precisão acústica.
- Progresso ponderado oficial permanece 92/100. Necessário: execução externa no PC autorizado com 3 gravações reais e depois teste físico de playback/projeção.
- Limite metodológico: dois passes independentes feitos pelo mesmo operador não equivalem necessariamente a dois anotadores independentes; registrar identidade de anotadores anonimizadas e adjudicação.


## Lote 61 — auditoria de telemetria externa (2026-12-06)

A auditoria identificou que o worker retorna CPU média do processo e RSS observado no fim, enquanto o protocolo de validação pede CPU/RAM de pico. O runner em lote passou a separar recursos reportados pelo worker e campos observados pelo runner; o novo caminho está em validação e ainda não foi aceito como medição de pico até o teste automatizado e CI terminarem. Amostragem periódica pode perder picos transitórios entre amostras; o intervalo e o método devem constar no relatório. Nunca rotular RSS final como RAM de pico.
## Limites de telemetria e evidência de CI — Lote 61 (2026-12-06)

- O runner coleta amostras periódicas da árvore de processos para estimar CPU e RAM. `peak_ram_mb` deve ser interpretado como máximo observado no intervalo, não como máximo absoluto; picos mais curtos que o intervalo podem não ser observados.
- Registrar método, intervalo, erros, CPU/RAM amostrados e estado `not_measured` em caso de indisponibilidade do sampler. Não converter ausência de medição em zero.
- CI #2318 / Run `47725991915` e #2319 / Run `47726072160` completed/success validam teste integrado, build e empacotamento Windows, mas não validam precisão acústica em gravação real.
- Manter protocolo de três gravações autorizadas pt-BR, letras exatas, anotações independentes, adjudicação e avaliação estrita. Nenhum ganho dos 6 pontos acústicos por CI.

## Lote 62 — robustez de telemetria parcial / fallback (2026-12-06)

- O runner passou a validar cada leitura de processo antes de agregar RSS/CPU. Processos filhos que desaparecem ou ficam inacessíveis são ignorados na amostra parcial, com erro registrado; a execução do worker continua.
- Campos explícitos: `cpu_metrics_status`, `peak_metrics_status`, `sampling_error_count`; quando psutil está ausente, CPU/RAM ficam `not_measured` e `null`, nunca zero artificial.
- Testes integrados adicionados: ausência de psutil (fallback); processo filho que desaparece entre enumeração e leitura; amostra parcial ainda mensurável com processo raiz; worker continua normalmente.
- Código runner: `c0129960d87626353658a27923e2476cc76e957d`. Teste fallback: `d279beb246d5b0c74909cb08198543940bc6c7bd`. Ajuste do mock para compartilhar a classe de erro do psutil: `d71989a4d98f0da8eb004a1a419b69b0eccf45df`.
- CI #2321 / Run `47726542853` (runner), #2322 / Run `47726566191` (fallback/filho inacessível), e #2324 / Run `47726911885` (mock combinado corrigido): todos **completed / success**. O CI #2323 falhou por mock de teste com hierarquia de exceção divergente; corrigido em `d71989a4...` e confirmado por #2324.
- CI #2324 artefatos: Windows x64 `16019722501` (75,772,094 bytes; SHA-256 `dcd3122a7d53d5bb41d2cfd1fa2739830961eb532ddb447a938efebd399f33d9`); portable ZIP `16018779453` (75,806,562 bytes; SHA-256 `128c544bfc83a61c2e1480a50e7a2f16f8cf88d6c58a35d39e3398153ff77308`); instalador `16019712405` (53,294,335 bytes; SHA-256 `5e1b6fc4fb16e092d9c0867eb334833116d4801a48ccc8f5af9dd5159a89e037`).
- Limite metodológico: a RAM máxima é o máximo observado entre amostras; picos entre amostras podem escapar. Filhos inacessíveis são excluídos da soma e contados em `sampling_error_count`, não estimados por suposição.
- Progresso ponderado segue **92/100**. Lote 62 é robustez de telemetria e testes automatizados; não concede os 6 pontos de validação acústica real nem os 2 pontos de aceite físico Windows/Holyrics.
- Próximo lote recomendado: endurecer timeout/cancelamento e garantir encerramento/recolha de worker e descendentes, drenagem stdout/stderr sem deadlock e tratamento de BrokenPipe/worker que fecha stdin; depois executar três gravações reais autorizadas pt-BR e aceite físico.
- Sem alteração em `main`, sem merge, sem escopo Android/APK/DeX/PhoneBox. `NeedsReview` e aprovação humana preservados.

## Lote 63 — encerramento de worker e descendentes (2026-12-06)

- Código: `df9f96f311119ee7d0daed8c64dc507254dee0c2` adicionou `terminate_worker_tree` e drenagem de stdout/stderr com tempo limite; `ccb174a826711e90495e83c6f30af7a7fec67372` registra stdin fechado; `d2d8452a78e4d8bf0794f448048ddab4c87e29dc` tenta terminar descendentes mesmo se o pai já saiu.
- Testes: timeout com filho herdando pipes e worker que fecha stdin com descendente vivo em `08b14e993ab384e5abbb956102f6f8bb224a6018`; scripts filhos simplificados em `6e9673eccc78db29d7f3bd2b84439dcadf270aca`; teste PID sentinel após saída normal do pai em `0a33b0218f3e26391e6d9f3a22ff84543575fef3`.
- CI #2330 / Run `47727419637` em `6e9673e...`: completed/success. Restore, Build, Test cue timeline, portable, Windows x64 e installer passaram. Artefatos: Windows `16020051844` SHA-256 `297681894a2b78a5a0380a9705b12c4565cba8bea2725a3e06b3d4835cef7f14`; portable `16019249586` SHA-256 `9603e3e83bdcf42838080877f6bff5159e238c80962d6f296b71853877bc710d`; installer `16019939029` SHA-256 `710bf60675ebdcf74fa96181eb861833ef66d0a4f2818c9e08d1b0be6e2afd50`.
- CI #2331 / Run `47728527771` testa o PID sentinel após saída normal do pai; status na última consulta: in_progress, Restore/Build concluídos e Test cue timeline em execução. Confirmar estado terminal antes de encerrar o lote.
- Lote 63 (timeout com pipes herdados) passou Test cue timeline em #2330. O teste PID sentinel está no #2331 e é o check adicional do cenário de pai saindo antes do filho.
- Não pontuar esse lote; progresso permanece 92/100. Os 6 pontos acústicos exigem três gravações pt-BR reais autorizadas, letras exatas e anotações humanas independentes. Os 2 pontos restantes exigem PC Windows/Holyrics e projeção real.
- Pendências para próxima sessão: obter 3 gravações autorizadas distintas musicalmente e letras exatas; rodar duas vezes cada no WhisperX CPU/offline português; coletar referências independentes com seção/ocorrência/camada; avaliar cobertura/omissões/extras/mediana/P95/drift/estabilidade/CPU/RAM/duração; depois aceite físico no Windows com áudio local, pause/resume/seek/troca, projeção palavra a palavra e Holyrics QuickPresentation/permissões/fallback.
- Restrições: main intocada, sem merge; não misturar Android/APK/DeX/PhoneBox; NeedsReview e aprovação humana mantidos.

## Lote 64 — score acústico por palavra e benchmark de motores alternativos (2026-12-07)

- O runner `run_validation_batch.py` agora preserva o campo `score` CTC por palavra no CSV previsto. O conversor `annotations_to_json.py` preserva esse valor no JSON de avaliação e rejeita scores não finitos ou fora de [0,1].
- `evaluate_alignment.py` reporta distribuição de score (quantidade disponível/ausente, mediana, P05/P95 e contagens abaixo de 0,3/0,5/0,6), globalmente, por grupo e por palavra pareada. Esses limites são somente faixas diagnósticas, não gates de aprovação.
- O score CTC não é probabilidade calibrada de confiança e não pode aprovar automaticamente uma sincronização. A relação entre score e erro temporal precisa ser medida com referência humana independente em gravações cantadas pt-BR.
- Teste determinístico `tests/whisperx_evaluator_tests.py` cobre preservação do score, ausência como NÃO MEDIDO, rejeição de valor fora de faixa e isolamento de ocorrência/camada.
- Pesquisa documentada em `docs/AI_SINGING_ALIGNMENT_TECH_RESEARCH.md`: turbo-lyrics é candidato para shadow benchmark por VAD/packing de regiões vocais, emissões CTC compartilhadas, curinga entre linhas e gate de qualidade. Benchmarks publicados são de uma música em alemão e hardware específico; não provam precisão pt-BR/Windows.
- turbo-roformer: código MIT, porém pesos de terceiros com termos próprios; fast path publicado depende de Linux x86-64/AVX512-BF16 e Windows usa caminho FP32 sem benchmark publicado. Não empacotar pesos nem ativar separação por padrão sem licença e benchmark.
- Decisão atual: WhisperX continua motor padrão e fallback; alternativas somente em modo sombra, sem alterar cues nem perfis. NeedsReview e aprovação humana permanecem obrigatórios.
- Limite: não há gravações autorizadas pt-BR e anotações independentes disponíveis nesta execução. Nenhum resultado acústico novo foi medido; progresso ponderado não aumenta por pesquisa, código de avaliação ou CI.

## 2026-12-07 — lote de telemetria por fase WhisperX (CI #2571)
- Branch: `feature/ai-sync-original-left`; HEAD de código do lote completo: `0f35e8b389e4b94b6ef70901a760f2f66c778e57`.
- Alterações espelhadas nas duas variantes: `align.py` mede importação, carregamento de áudio, carregamento do modelo, alinhamento e pós-processamento; `worker_total_seconds` preserva o tempo total. `run_validation_batch.py` valida tempos finitos/não negativos e registra os tempos no resumo por execução. Campos ausentes permanecem null, nunca zero.
- Testes determinísticos ampliados para arredondamento, preservação, ausência e rejeição de valores negativos/NaN/infinito/não numéricos. Os arquivos Python compartilhados possuem os mesmos blobs nas duas branches.
- CI cloud: run 47790590095 (#2571) — ainda `pending`; run anterior 47790568902 (#2569), associado ao commit intermediário `24aeb3e6b0db774ded92273901355693f767fc53`, continua `in_progress` e o endpoint de steps ainda não expõe etapas. Não interpretar a espera/cancelamento de execuções intermediárias como falha do código. O run #2571 corresponde ao HEAD final com o conjunto completo de arquivos e testes; aguardar a fila e conferir todos os passos antes de aprovar.
- Os commits de código/teste não alteram o layout: Principal continua com navegação à esquerda; Equipe continua com navegação à direita. Assistente IA permanece embutido no workspace novo, sem janela antiga separada.
- O progresso ponderado permanece **92/100**. Instrumentação de desempenho e CI não comprovam precisão musical. Permanecem 6 pontos condicionados a três gravações cantadas pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas; e 2 pontos condicionados ao aceite físico Windows/Holyrics.
- Próxima ação: concluir os runs finais, registrar os três artefatos e hashes por variante, depois executar o lote offline com três áudios reais e as duas repetições por faixa. Manter resultados/áudios/letras fora do Git.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Complemento de status — CI Principal #2571 (2026-12-07)
- Run 47790590095 — https://github.com/jabesguitar/Lyravoxen/actions/runs/47790590095 — HEAD de código `0f35e8b389e4b94b6ef70901a760f2f66c778e57`.
- A execução intermediária #2569 / 47790568902, commit `24aeb3e6b0db774ded92273901355693f767fc53`, terminou `cancelled` ao liberar a fila; ela não é a execução terminal do conjunto completo.
- Run #2571 está `in_progress`. No último acompanhamento, C# static checks, paridade IA, integridade de assets/worker, testes WhisperX evaluator/CTC (incluindo validação de tempos por fase), Cloudflare Worker e formulário público passaram; teste da página remota mobile está em execução. Job build ainda não começou.
- Não existem artefatos do novo HEAD Principal confirmados ainda. Aguardar cloud-worker-tests e build, conferir publicação Windows x64, portable ZIP e instalador, IDs e SHA-256 antes de declarar sucesso.
- Progresso permanece 92/100; não atribuir pontos por CI ou telemetria sintética. Gates acústico (6) e físico Windows/Holyrics (2) continuam pendentes.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Complemento de acompanhamento — Principal #2571, cloud concluído (2026-12-07)
- Run 47790590095 / CI #2571: job `cloud-worker-tests` agora está `completed / success`; teste mobile remoto concluiu com sucesso. Todos os testes de nuvem, incluindo telemetria por fase WhisperX, passaram.
- Job `build` está `in_progress`, ID 146535275540. Restore, setup Rust e cache Cargo concluíram com sucesso; no último acompanhamento, `Build native adblock engine` estava em execução. Ainda não declarar build/artefatos Principal aprovados.
- Próximos passos: aguardar Build, verificação de assets/worker, cue timeline, portable ZIP, uploads Windows/portable, Inno Setup, installer e upload. Depois registrar os três IDs e SHA-256.
- Run #2574 Equipe já concluiu success e publicou os três pacotes; não confundir o estado da Equipe com o da Principal.
- Progresso do motor permanece 92/100; sem áudio pt-BR autorizado, letras exatas, anotações humanas independentes e aceite físico Windows/Holyrics não se atribuem os 8 pontos finais.


## Complemento — Principal #2571: build e dois pacotes publicados (2026-12-07)
- Run 47790590095; HEAD de código `0f35e8b389e4b94b6ef70901a760f2f66c778e57`; cloud-worker-tests concluído success.
- No job build, Restore, setup Rust, Build native adblock engine, Build, verificação de assets/worker, bundling nativo, extensão uBlock Origin Lite, Test cue timeline, Package portable ZIP, upload Windows x64 e upload portable passaram.
- Pacotes já publicados:
  - Lyravoxen-Principal-Windows-x64 — ID 16046744876 — sha256:82a4280b03856a80d0285cc9938b03767c68fc57a8537bef9941434aaa5deaa4
  - Lyravoxen-Principal-Windows-x64-portable — ID 16047308033 — sha256:b5e2bc9d8ec54805e9f85d0b478b2d54174e8ba650571f0d543090ebaa7bd70d
- No último acompanhamento, Inno Setup já estava instalado e `Build Windows installer` estava em andamento; o upload do instalador ainda não estava confirmado. Não declarar o run completo até esse passo terminar.
- Progresso oficial segue 92/100; CI e empacotamento não pontuam precisão acústica ou aceite físico.


## Complemento final — CI #2571 Principal concluído (2026-12-07)
- Run 47790590095 — https://github.com/jabesguitar/Lyravoxen/actions/runs/47790590095 — `cloud-worker-tests` e `build` completed/success. HEAD de código: `0f35e8b389e4b94b6ef70901a760f2f66c778e57`.
- Todos os passos concluíram com sucesso: Restore, Build native adblock engine, Build, verificação de assets/worker, cue timeline, ZIP portable, upload Windows x64, upload portable, Inno Setup, build installer e upload installer.
- Três artefatos publicados e não expirados:
  - Lyravoxen-Principal-Windows-x64 — ID 16046744876 — sha256:82a4280b03856a80d0285cc9938b03767c68fc57a8537bef9941434aaa5deaa4
  - Lyravoxen-Principal-Windows-x64-portable — ID 16047308033 — sha256:b5e2bc9d8ec54805e9f85d0b478b2d54174e8ba650571f0d543090ebaa7bd70d
  - Lyravoxen-Principal-Installer-Windows-x64 — ID 16047591124 — sha256:8c9f4c795700b6da28c7dc938f78e4df7c6a86efedbdfb86c7c2c297042152bc
- A versão contém a telemetria por fase do worker WhisperX e passou pelos testes de nuvem correspondentes.
- Em conjunto com Equipe CI #2574 / run 47790617774, ambas as variantes passaram por cloud-worker-tests e build, com três pacotes cada. Progresso oficial continua 92/100; a validação acústica real e o aceite físico ainda não foram executados.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Atualização 2026-12-07 — telemetria estatística WhisperX e CIs recentes
- Os arquivos compartilhados `tools/whisperx-aligner/run_validation_batch.py`, `tests/whisperx_evaluator_tests.py` e `tools/whisperx-aligner/align.py` foram conferidos nas duas branches e possuem blobs idênticos. O runner agora agrega min/mediana/P95/máximo de cada fase globalmente e por gravação; campos null são contados como ausentes, nunca como zero. O resumo vazio não inventa gravações nem estatísticas.
- Testes determinísticos cobrem distribuição global/por caso, P95, ausências e lote vazio.
- Principal HEAD de código/testes: `36bb805d706fb0757bdba72d6d40cdbdddbd11f6`. CI #2577 / run 47837322878 terminou com `cloud-worker-tests=success` e `build=success`. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47837322878.
- Artefatos não expirados:
  - Lyravoxen-Principal-Windows-x64 — ID 16066763097 — sha256:805eeddf2f4ddc0c335f68ec4bd08f7ec37f28d30f35ba226161cd3f19cb7185
  - Lyravoxen-Principal-Windows-x64-portable — ID 16068925764 — sha256:c21e6dfec8c634de98d71812b2141d5e2e27b3576d8f52d74cf75333e8e43d1b
  - Lyravoxen-Principal-Installer-Windows-x64 — ID 16068630605 — sha256:38f58250cf2f648e416c879b2014215ac5b4007bad77409a504c69ef03798272
- O CI #2577 Principal e #2578 Equipe já verificaram o código de telemetria e compilaram as duas variantes. A alteração mais recente do teste de lote vazio na Equipe está sob validação adicional no #2579.
- Progresso do motor permanece **92/100**. Métricas de tempo, testes sintéticos e CI não provam precisão acústica em canto real. Permanecem os 6 pontos dependentes de três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas, e os 2 pontos de aceite físico Windows/Holyrics.
- O setup de IA de canto já está integrado no aplicativo: Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. A preparação inicial requer internet e espaço em disco; depois o modelo deve ser verificado offline. O teste acústico ainda depende dos arquivos reais autorizados.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Fechamento do lote de telemetria estatística — 2026-12-07
- Os três arquivos comuns do worker/testes estão com blobs idênticos nas duas variantes: `align.py`, `run_validation_batch.py`, `whisperx_evaluator_tests.py`.
- O resumo estatístico global e por caso calcula mínimo, mediana, P95 e máximo; ausências ficam null e são contadas explicitamente. O teste adicional de lote vazio confirma que não são inventados casos nem valores estatísticos.
- A suíte de nuvem e o build validaram a telemetria por fase, agregação de distribuição, casos ausentes e lote vazio na Equipe #2579 e na Principal #2577; a Principal recebeu a mesma cobertura de teste no commit de espelhamento e está em novo CI #2580.
- Motor IA permanece 92/100; CI, build e dados sintéticos não substituem a validação de canto real nem o aceite físico Windows/Holyrics.
- O registro de decisões `docs/AI_ENGINE_DECISION_REGISTER.md` consolida decisões aprovadas, requisitos antigos do Windows, ideias experimentais, propostas não aprovadas e itens que não devem ser reintroduzidos sem autorização.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.

### CI Principal #2577 — run 47837322878 — sucesso
- HEAD validado: `36bb805d706fb0757bdba72d6d40cdbdddbd11f6`. Jobs cloud-worker-tests e build: success.
- Lyravoxen-Principal-Windows-x64 — ID 16066763097 — sha256:805eeddf2f4ddc0c335f68ec4bd08f7ec37f28d30f35ba226161cd3f19cb7185
- Lyravoxen-Principal-Windows-x64-portable — ID 16068925764 — sha256:c21e6dfec8c634de98d71812b2141d5e2e27b3576d8f52d74cf75333e8e43d1b
- Lyravoxen-Principal-Installer-Windows-x64 — ID 16068630605 — sha256:38f58250cf2f648e416c879b2014215ac5b4007bad77409a504c69ef03798272

### CI Equipe #2579 — run 47838503426 — sucesso
- HEAD validado: `d13bac184779d1de3301e020a303ced18536fa65`. Jobs cloud-worker-tests e build: success.
- Lyravoxen-Equipe-Windows-x64 — ID 16067979486 — sha256:56d9c2d990c1a1bdd8214466688bef06c49983a0dbf944dd7a5ba6e55173127a
- Lyravoxen-Equipe-Windows-x64-portable — ID 16067198908 — sha256:1c85b006abd4990b36cadccf03f51dcabe403fc82a4108a21442e93638312a49
- Lyravoxen-Equipe-Installer-Windows-x64 — ID 16068781282 — sha256:c291864a98da49cf8cdb40cfed7a868dac32ef63dc8e10355206e1e9e00dbb33

### HEAD atual e CI adicional
- Branch desta documentação: `feature/ai-sync-original-left`; HEAD de código/testes atual: `86952f5c4a9365e818032fb7919516a4946cecd0`.
- A Principal espelhou o teste adicional de lote vazio para manter os arquivos de teste idênticos. CI #2580 / run 47839545917 está em andamento; não declarar concluído até a suíte e o build terminarem.


## Resultado final da validação estatística e publicação — 2026-12-07
- Branch: `feature/ai-sync-original-left`; HEAD de código/testes: `86952f5c4a9365e818032fb7919516a4946cecd0`.
- CI #2580 / run 47839545917: `cloud-worker-tests=success` e `build=success`. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47839545917.
- Os testes incluem validação de tempos por fase, agregação global e por gravação (min/mediana/P95/máximo), contabilização explícita de null e caso de batch vazio sem fabricar valores. Os três arquivos Python comuns (`align.py`, `run_validation_batch.py`, `whisperx_evaluator_tests.py`) possuem blobs idênticos nas duas branches.
- Artefatos publicados e não expirados:
  - Lyravoxen-Principal-Windows-x64 — ID 16067189002 — sha256:62e3c72b5b04b3ad9fbbc00a05e117ddb93d9f1fe4aab6c881a3f2f99e4150f9
  - Lyravoxen-Principal-Windows-x64-portable — ID 16068437066 — sha256:9a23851d879bfe4c982a719401b571e29ea9fdc3d92c3f2f051720d749ca350e
  - Lyravoxen-Principal-Installer-Windows-x64 — ID 16068702325 — sha256:5bbbae3cedcfd564a4422e65cb9cf16e561226e85c99ae8d48e2e8894bb6c664
- Ambos os layouts passaram em cloud CI e build Windows após a cobertura adicional de estatísticas: Principal #2580 e Equipe #2579. Nenhum layout antigo foi reintroduzido; o Assistente IA continua integrado ao workspace atual.
- O setup de preparação de canto permanece integrado no app: Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. Primeira preparação requer internet e espaço em disco; execução de validação posterior exige modelo offline verificado.
- Progresso oficial do motor IA permanece **92/100**. Os 6 pontos acústicos continuam condicionados a três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas. Os 2 pontos finais dependem de aceite físico no Windows/Holyrics. CI/build não substituem esses testes.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.
