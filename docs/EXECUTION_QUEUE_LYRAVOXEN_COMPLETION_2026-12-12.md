## 14/12/2026 · Diagnóstico por ocorrência no Estúdio (#168)

[Windows build #4064](https://github.com/jabesguitar/Lyravoxen/actions/runs/49274088763) em `2b1078a04ede09df79100d8a0dcc2f706f3388f9` passou 7/7. [Registro do lote](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7696994620). As revisões independentes indicaram como distinguir uma sessão sem candidatos de uma referência indisponível e como testar duas derivas locais em sentidos opostos.

O diagnóstico existente exibe cobertura, candidatos com par, erro P95 e deriva por ocorrência quando a avaliação é comparável. Valores não medidos aparecem como n/d. O Estúdio reconhece a referência carregada quando faltam candidatos. A reprodução, as cues, o layout e a exigência de revisão humana permanecem inalterados.

Passaram 639 verificações de OfflineTests na cópia Linux, a análise estática C#, a paridade estrutural e as 12 verificações da fronteira da interface. Uma matriz da formatação conferiu 720 linhas em 192 cenários com três culturas. Conferir o novo CI, inclusive WPF. Próxima avaliação sugerida é verificar a ordem temporal na passagem entre ocorrências. Falta material PT-BR autorizado com adjudicação para medir sincronismo musical. Marco 5/9.

## 14/12/2026 · 08h12 BRT · Tempos obrigatórios na anotação vocal e instrumental (#168)

[Windows build #4063](https://github.com/jabesguitar/Lyravoxen/actions/runs/49272849303) em `bfc077f7b5a29ba4a0f6290d8f542a979dcf6681` passou 7/7. [Registro anterior](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7696589084). As duas revisões identificaram a mesma omissão no JSON. A auditoria do corpus reproduziu 3/4 pares sem o primeiro tempo vocal e 120 ms de erro espúrio sem o tempo instrumental, com tolerância de 50 ms e candidatos sintéticos exatos.

A leitura do JSON agora exige sourceTimeSeconds e targetTimeSeconds em cada par. O zero declarado continua permitido no início da gravação. A regressão no loader usa os WAVs PCM da suíte e recalcula o SHA-256 dos bytes de cada variante. Falhou antes da correção e passou depois com 635 verificações em Linux .NET 8.0.428. Uma matriz independente rejeitou 72 variantes e preservou as três serializações completas.

Conferir o novo CI e separar no diagnóstico do Estúdio a referência ausente da sessão sem candidatos. A árvore pública oferece manifesto sintético. Permanecem pendentes os pares PT-BR autorizados, evidências de direitos e consentimento, duas anotações independentes e adjudicação. Marco 5/9.

## 14/12/2026 · Cobertura por ocorrência e por evento em 14B.3 (#168)

[Windows build #4062](https://github.com/jabesguitar/Lyravoxen/actions/runs/49271868975) em `8d980d4316dbd4acb2808ff8358f1e77416dd8e1` passou 7/7. O [registro do lote](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7696589084) inclui a revisão do limite de tempo e o diagnóstico seguinte. O agente corpus0802 conferiu o uso das métricas na interface e regressao0802 revisou os cenários.

No relatório inteiro e em cada ocorrência, `ReferenceCoveragePercent` mede pares por evento adjudicado e `CandidateMatchPercent` mede pares por candidato. Denominador ausente produz null. Zero indica que havia eventos desse lado e nenhum par. O agregado usa contagens totais. O campo anterior `CoveragePercent` permanece compatível. As duas propriedades adicionais aparecem no JSON. Nenhuma alteração de reprodução ou aprovação automática.

A nova verificação de JSON falhou antes da alteração e a suíte Linux em .NET 8.0.428 registrou 632 PASS depois. Uma matriz com 64 subconjuntos de quatro candidatos correspondentes e dois extras, em ordem direta e inversa, conferiu 128 avaliações e 352 ocorrências serializadas. Conferir o novo CI. A entrada pública é sintética. O próximo teste real exige pares autorizados, hashes conferidos e referências humanas independentes. Marco 5/9.

## 14/12/2026 · 08h04 BRT · Limite inclusivo de tempo no avaliador 14B.3 (#168)

[Windows build #4061](https://github.com/jabesguitar/Lyravoxen/actions/runs/49227480375) em `c7c852be37bac49f92a1b3ea6e1aebb58f9cd03f` passou 7/7 com x64, portátil, instalador e checkpoint. [Registro anterior](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7689734031). Retomado o diff das 03h42 após conferir a cópia de teste byte a byte. O histórico detalhado do agendador veio vazio, sem comprovação dos ciclos intermediários.

A subtração de tempos podia excluir eventos exatamente a 100 ms da referência. O avaliador agora tolera um passo de representação com teto de 1 ns para decidir a inclusão. O custo usa o delta original. A revisão de regressao0342 motivou o teto e corpus0342 identificou ocorrências sem referência a distinguir no diagnóstico.

No Linux, OfflineTests em .NET 8.0.428 falhou a −100 ms antes da correção. Depois dela o log chega à última asserção, com 626 PASS, incluindo os seis casos dentro, no limite e fora dele nas duas direções. Conferir o novo CI e distinguir cobertura da referência e proporção de candidatos com par em cada ocorrência. Manter 5/9 até medir com gravações autorizadas.

## 14/12/2026 · Separação do corpus por música e arranjo (#168)

[Windows build #4060](https://github.com/jabesguitar/Lyravoxen/actions/runs/49226562822) em `4a584bbf04c769b7576580b2b78ca39de1e04fdb` passou 7/7, com x64, portátil, instalador e checkpoint. [Fila do lote](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7689734031). Na base anterior a050781 o agente regressao0322 confirmou a compatibilidade dos resumos. O agente audit0322 reproduziu em leitura a mistura de versões da mesma música usando seis WAVs sintéticos e verificou o contrato de AuthorizedSingingCorpusManifestValidator.

O validador Python e o lote aceitam `--require-song-identities`. Todas as versões declaradas da mesma música devem permanecer na mesma partição. Os relatórios acrescentam apenas contagens de músicas por partição. A identificação depende dos metadados fornecidos. Procedimento em `docs/14E1_CORPUS_VALIDATOR_CLI.md`.

Na cópia isolada passaram 53 testes de corpus e a suíte do avaliador. Em 256 distribuições sintéticas houve 48 aprovações e 208 rejeições esperadas. Oito subprocessos com worker simulado e oito avaliações por CLI preservaram a medição de 20 ms. Conferir o CI do novo SHA e examinar a inclusão do limite de tolerância no avaliador vocal para instrumental. Marco 5/9 até validar o fluxo real com gravações autorizadas.

## 14/12/2026 · 03h22 BRT · Consistência entre rodadas e máximos de erro (#168)

[Windows build #4059](https://github.com/jabesguitar/Lyravoxen/actions/runs/49225490135) em `a0507813e87a559cc78e1e7d5ba5bbf1c05f6316` passou 7/7 e gerou x64, portátil, instalador e checkpoint. [Fila do candidato](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7689534924). A auditoria de leitura audit0312 demonstrou divergência entre partições e atraso ausente das métricas. O integrador reproduziu ambos os casos em cópia isolada.

Agora o resumo completo é conferido antes de selecionar uma rodada. Predições podem variar entre repetições. Cada caso mantém a mesma partição, gravação, letra e referência. As métricas incluem os máximos de início, fim e ponto médio. Passaram 49 testes de corpus e a suíte do avaliador. Quatro controles com duas a cinco rodadas passaram e 584 remoções isoladas de campos foram rejeitadas. Um desvio de 1.000 ms entre 21 medições aparece mesmo com mediana e P95 de zero.

Conferir o CI do novo SHA na issue #168. Próxima análise é a separação por música e arranjo na entrada privada. Letras iguais podem ocorrer em gravações diferentes. O resumo exige armazenamento confiável. Sem ensaio real autorizado e teste vocal para instrumental, manter 5/9.

## 14/12/2026 · 03h12 BRT · Repetições vocais entre rodadas (#168)

[Windows build #4058](https://github.com/jabesguitar/Lyravoxen/actions/runs/49224519776) em `0b01978d44aabba27aaeb9d67d9d2fa8de14b030` passou 7/7, com x64, portátil, instalador e checkpoint. A fila da [issue #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7689392647) forneceu a impressão SHA-256 do candidato. A cópia isolada coincidiu byte a byte com o patch já testado. Preservados os resultados da suíte do avaliador e dos 46 testes de corpus.

A comparação sinaliza repetições com contagens divergentes e evita a matriz quando as sequências normalizadas coincidem. Preservou os pares em 116.281 comparações sintéticas. Em 1.000 palavras iguais, o pico medido pelo tracemalloc caiu de 12.722.968 para 191.268 bytes. A revisão de leitura regressao0312 exerceu quatro casos e oito respostas simuladas. Ordem diferente pode gerar sequência instável mesmo sem repetição ambígua. Conferir os dois indicadores e os tempos originais.

A auditoria de leitura audit0312 identificou registros inconsistentes de partição entre rodadas aceitos pelo avaliador. Próximo passo após conferir o CI deste lote é validar a tabela completa da rodada e os máximos dos erros de tempo. Marco 5/9 até ensaio com gravações autorizadas, anotação independente e avaliação instrumental.

## 14/12/2026 · 03h02 BRT · Avaliação direta da revisão vocal (#168)

[Windows build #4057](https://github.com/jabesguitar/Lyravoxen/actions/runs/49221291366) em `ab614dcf31ccdc8989aaea3ce6444f5c19d938a3` passou 7/7, com x64, portátil, instalador e checkpoint. [Fila recuperada](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7688592199) após interrupção das 02h52 sem envio. Auditorias locais de leitura corpus0302 e tests0302 em cópia isolada dessa base reproduziram a alteração de mediana de 20 para 0 ms no JSON intermediário com origem inalterada e a presença de palavras e rótulos no diagnóstico.

O avaliador agora mede os CSVs conferidos na própria rodada e oferece apenas agregados nesse modo. Procedimento em `docs/14E1_CORPUS_VALIDATOR_CLI.md`. O controle sintético no limite de 20 ms passou de 1/2 para 2/2 palavras, com 0/2 a 19,9999 ms. Passaram 46 testes de corpus e a suíte do avaliador em Python. Conferir o novo SHA e artefatos na issue #168. Sem corpus real autorizado, manter 5/9. Próximo passo é validar a consistência entre repetições e a cobertura por partição antes do ensaio vocal real.

## 14/12/2026 · 02h32 BRT · Medição de concordância e integridade do lote vocal (#168)

[Windows build #4056](https://github.com/jabesguitar/Lyravoxen/actions/runs/49219213159) em `c52db591a30e2fea3cfb3c9000851a5b14486a4b` terminou em falha no [job Windows](https://github.com/jabesguitar/Lyravoxen/actions/runs/49219213159/job/151417162015). ZIP transferido, FinalizeArtifact recebeu HTML em vez de JSON após cinco tentativas. Quatro testes e checkpoint aprovados, FlaUI pulado, apenas checkpoint 16721011297 disponível. Último verde #4055. Nenhuma mudança de workflow ou repetição de SHA. Conferir a [fila do lote](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7688592199) antes de publicar.

A entrada privada permite comparar os dois anotadores com `--agreement-tolerance-ms`. O executor valida os hashes declarados e oferece `--require-runtime-hashes` para exigir modelo e worker. Procedimento em `docs/14E1_CORPUS_VALIDATOR_CLI.md`. O conversor agora permite ligar a revisão de identidades à referência adjudicada e ao CSV da rodada por hash. Usar --batch-summary, --case-id e --run conforme docs/14E1_CORPUS_VALIDATOR_CLI.md. Conferir CI do lote antes de prosseguir. Marco 5/9 até prova real autorizada.

## 14/12/2026 · 02h22 BRT · Correspondência de palavras cantadas (#168)

[Windows build #4055](https://github.com/jabesguitar/Lyravoxen/actions/runs/49218289172) em `09ca137df309a4acf5ec6a5d4be442e56d84a827` terminou com sete etapas aprovadas e quatro artefatos. Os registros de execução do GitHub confirmam os 27 testes de corpus e o avaliador. O ciclo automático retomou o patch lexical da [fila anterior](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7688355449).

O avaliador e a comparação entre repetições agora exigem uma chave lexical não vazia. Pontuação isolada permanece sem correspondência e não desloca palavras. Marco 5/9. Conferir o novo CI por SHA na issue #168. Preparar a medição da concordância entre anotadores antes de avaliar gravações PT-BR autorizadas.

## 14/12/2026 · 02h12 BRT · Integração do corpus ao lote vocal (#168)

[Windows build #4054](https://github.com/jabesguitar/Lyravoxen/actions/runs/49217216811) em `5a56d1f9de32005fb6f55749019285315de210f5` passou nas sete etapas. O GitHub publicou x64, portátil, instalador e checkpoint. O [primeiro ciclo automático comprovado](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7688355449) recuperou esse SHA da execução direta.

O lote atual liga o manifesto privado ao WhisperX com `--intake-manifest`, mantém a separação de treino, desenvolvimento e avaliação e trata espaços nos identificadores como o conversor de anotações. Testes sintéticos locais aprovados. Conferir o CI do novo SHA na issue #168 antes do próximo envio. Marco **5/9**. Próxima ação para 6/9: obter o corpus PT-BR autorizado e o ambiente offline verificado, seguir `docs/14E1_CORPUS_VALIDATOR_CLI.md` e avaliar as predições com revisão humana.

## CHECKPOINT OPERACIONAL — 13/12/2026 — Windows build #3942

- Branch Principal: `feature/ai-sync-original-left`; último SHA de código validado `14945643af0171c5b921b1efda26a312fc30ada0`.
- Windows build #3942 / run `49049043293`: COMPLETED / SUCCESS, **6/6 jobs** (Cloud Worker, Playwright, Sync Windows, Sync Ubuntu, Build Windows Principal e FlaUI Principal). [Actions #3942](https://github.com/jabesguitar/Lyravoxen/actions/runs/49049043293).
- #3942 completa o cancelamento 14D.1.3: além de rejeitar cancelamento antes da amostragem e depois do delegate, agora verifica o token imediatamente antes de retornar a telemetria. Um terceiro teste cancela o token durante a coleta do PID/telemetria e confirma que o resultado é descartado. Os três cenários passaram no OfflineTests Linux e Windows.
- Artefatos #3942 verificados: Windows x64 `16648014287`; portable ZIP `16648563373`; instalador `16648826248`.
- #3941 (`1cfc7ee3b5802888f6bb14c65898ddffc0e4f105`) SUCCESS 6/6; #3940 (`b51532dfc53c882523c1405a11fda5b0b9905c41`) SUCCESS 6/6. As correções de benchmark/telemetria estão cobertas por regressões, mas não equivalem a medições físicas.
- Contagem funcional continua **5/9 (55,56%)**, score acústico **92/100**. Execução 6 requer corpus PT-BR real autorizado; 7 calibração/holdout real; 8 benchmark físico Intel i5/Xeon; 9 aceite Principal/Holyrics.
- Trust fail-closed, mapper review-only e shadow-only preservados. Nenhuma alteração em `main`, Equipe, Android/APK/DeX ou layouts.

---

## CHECKPOINT OPERACIONAL — 13/12/2026 — builds #3940 e #3941

- Branch autorizada: `feature/ai-sync-original-left` (Principal). HEAD de código validado: `1cfc7ee3b5802888f6bb14c65898ddffc0e4f105`.
- Windows build #3941 / run `49048353648`: COMPLETED / SUCCESS, **6/6 jobs**. Jobs: Cloud Worker/OfflineTests, Playwright, Sync Windows, Sync Ubuntu, Build Windows Principal e Desktop UI smoke/FlaUI. Artefatos: Windows x64 `16648481193`; portable ZIP `16647439498`; instalador `16648477341`. [Actions #3941](https://github.com/jabesguitar/Lyravoxen/actions/runs/49048353648).
- Lote #3941: `1cfc7ee3b5802888f6bb14c65898ddffc0e4f105` — `HardwareBenchmarkExecutionService.MeasureAsync` agora respeita cancelamento antes da amostragem e depois do delegate, antes de publicar telemetria. Dois testes regressivos passaram no OfflineTests Linux e Windows: cancelamento prévio impede a execução; cancelamento após o delegate descarta o resultado.
- Lote #3940: `b51532dfc53c882523c1405a11fda5b0b9905c41` — identidade de anotador e adjudicador no benchmark comparada sem distinção de maiúsculas/minúsculas. Dois testes regressivos passaram; Windows build #3940 / run `49047703202`, SUCCESS 6/6. Artefatos: Windows x64 `16648241995`; portable `16648251950`; instalador `16648680200`. [Actions #3940](https://github.com/jabesguitar/Lyravoxen/actions/runs/49047703202).
- **Contagem funcional permanece 5/9 (55,56%)**, score acústico **92/100**. #3940 e #3941 são correções de suporte/robustez; não são prova acústica nem fecham os marcos 6–9.
- 6/9 ainda depende de três pares reais PT-BR vocal/instrumental autorizados, letras, evidência de direitos/consentimento, duas anotações independentes, adjudicação e holdout. 7/9 depende de medições reais e holdout congelado. 8/9 depende de benchmark físico nos Intel i5 e Xeon. 9/9 depende de aceite real Principal/Holyrics.
- Nenhuma alteração em `main`, Equipe, Android/APK/DeX, layouts ou projeção. Trust fail-closed, mapper review-only e shadow-only preservados.
- Próxima ação operacional: usar o build #3941 para teste físico no i5/Xeon e aceite Principal/Holyrics quando o usuário executar; importar corpus autorizado pelo intake privado antes de declarar 6/9 ou 7/9.

---

# Lyravoxen — fila operacional de conclusão (13/12/2026)

## CHECKPOINT OPERACIONAL — 13/12/2026 (HEAD 999ee5da75de90d1c87e9faee82f09cbe9ffd37f)

- Windows build #3939 / run `49045647190`: **COMPLETED / SUCCESS, 6/6 jobs**, SHA `999ee5da75de90d1c87e9faee82f09cbe9ffd37f`. Jobs: Cloud Worker/OfflineTests, Playwright, Sync Engine Windows, Sync Engine Ubuntu, Build Windows Principal e Desktop UI smoke/FlaUI.
- Artefatos Principal: Windows x64 `16646573385`; portable ZIP `16647430919`; instalador `16646768584`. Os três foram publicados e a etapa `Verify three published release artifacts` passou.
- O intake PT-BR foi endurecido: exige data de autorização ISO válida e não expirada, recording_id único, múltiplos casos por split, hashes distintos de vocal/instrumental, três anotadores/conteúdos distintos por gravação e CSV estrito (cabeçalho exato/sem duplicatas, número exato de colunas por linha, aspas válidas). Regressões positivas/negativas passaram no #3939.
- Histórico corretivo: #3936 detectou indevida comparação de hashes de anotação entre gravações; a regra foi restringida ao caso individual. #3938 detectou fixtures de CSV com escapes de newline duplos; os fixtures foram corrigidos em `999ee5da75de90d1c87e9faee82f09cbe9ffd37f`. #3939 validou o resultado final em todos os gates e build.
- Execução de engenharia desta rodada não altera o contador funcional: **5/9 (55,56%)**. Execução 6 ainda requer três pares reais PT-BR vocal/instrumental com autorização e anotações independentes/adjudicação/holdout. Execução 7 depende de dados reais; 8 exige benchmark físico Intel i5/Xeon; 9 exige aceite real Principal/Holyrics.
- Score acústico permanece **92/100**. CI, fixtures e intake não são prova de sincronismo acústico real. Trust fail-closed, mapper review-only e shadow-only preservados. Não alterar `main`, Equipe, Android/APK/DeX ou layouts.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/49045647190

---



## CHECKPOINT OPERACIONAL ATUAL — 12/12/2026 (supersede estados históricos abaixo)

- Branch: `feature/ai-sync-original-left` (Principal). HEAD atual antes deste registro: `789418339f04ab5b63c20ddc7a55303cd54332b6`; último código funcional validado: `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`.
- Execuções baseline 1–5/9 concluídas: (1) #3925 / run `49037683517` / SHA `b41affb0e985b99732a593497a3d56677ed76aab` SUCCESS; (2) loader 14B.1b — #3929 / run `49039392877` / SHA `04bf97111eb2fe51d1058f98234cac79be954bf4` SUCCESS; (3) trust host fail-closed — #3930 / run `49040118408` / SHA `291dae0d7ca7fc1a49cbbfbb416d91a991e128dc` SUCCESS; (4) mapper assinado review-only — #3931 / run `49040755164` / SHA `7076df637aa8e551bfb659d4ca96c690859d41f3` SUCCESS; (5) diagnósticos por ocorrência — #3932 / run `49041425508` / SHA `0d0369e6b3c8f833b82019e496b6d2fe2304fb15` SUCCESS. Cada run foi terminal e 6/6.
- Execuções 6–9 pendentes: (6) primeiro alinhamento real em corpus PT-BR autorizado; (7) calibração/holdout com erros medidos; (8) benchmark físico Intel i5 e Xeon; (9) aceite ponta a ponta Principal/Holyrics.
- Busca da Library por WAV/MP3/FLAC/M4A/OGG nesta retomada não encontrou arquivos de áudio. Issue #162 atualizada com o resultado e com o requisito de três pares vocal/instrumental, letras, direitos/consentimento, duas anotações independentes, adjudicação e holdout. Nenhum áudio foi baixado ou publicado.
- CoVox não substitui os pares de transferência vocal→instrumental e sua licença CC BY-NC-SA é não comercial; MSingers ainda carece de confirmação de licença e do formato de par equivalente. Não presumir elegibilidade.
- A UI Principal já produz diagnóstico unsigned via `VocalPlaybackIncrementalSessionOrchestrator`; o mapper e a composição host-side confiáveis permanecem deny-all até manifesto/signer e trust anchor legítimos provisionados. Não contornar essa fronteira.
- Score acústico permanece 92/100; CI/fixtures não contam como sincronismo real. Não aumentar o total de nove execuções nem declarar 6/9 sem a execução real.
- Próxima ação executável sem dados: preparar intake privado/reprodutível e verificar formatos/identidades; assim que corpus elegível estiver disponível, executar 6, medir, corrigir e então 7–9. Hardware real continua necessário para 8.


Branch autorizada: `feature/ai-sync-original-left` (Principal).
Fonte de verdade: GitHub. Não reiniciar o projeto.

## ESTADO REAL ATUAL — 12/12/2026 (prevalece sobre os registros históricos abaixo)

- Branch Principal: `feature/ai-sync-original-left`; último código funcional validado `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`; Windows build #3932 / run `49041425508`, SUCCESS 6/6.
- Baseline 1–5/9 concluído: #3925 `49037683517` SHA `b41affb0e985b99732a593497a3d56677ed76aab`; #3929 `49039392877` SHA `04bf97111eb2fe51d1058f98234cac79be954bf4`; #3930 `49040118408` SHA `291dae0d7ca7fc1a49cbbfbb416d91a991e128dc`; #3931 `49040755164` SHA `7076df637aa8e551bfb659d4ca96c690859d41f3`; #3932 `49041425508` SHA `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`. Todos SUCCESS terminal, 6/6.
- 6/9: primeiro alinhamento real com corpus PT-BR autorizado. Busca na Library desta conta não encontrou arquivos WAV/MP3/FLAC/M4A/OGG. CoVox não tem instrumental pareado e é CC BY-NC-SA não comercial; MSingers tem stems corais, mas licença e correspondência instrumental não confirmadas; Team BRAPA Public Corpus está listado com Custom ToS e precisa de contato/termos. Não baixar nem assumir licença.
- 7/9: calibração/holdout; 8/9: testes físicos Intel i5 e Xeon; 9/9: aceite Principal/Holyrics. Dependem de 6/9 e/ou hardware físico.
- Diagnóstico UI já chama `VocalPlaybackIncrementalSessionOrchestrator` e produz candidatos unsigned. Mapper assinado e composição mVocalToolkit permanecem fail-closed até manifesto/signer e trust anchor legítimos provisionados.
- Score 92/100 inalterado. Nenhuma fixture/CI conta como prova acústica. Não alterar o total nove nem declarar 6/9 sem gravações, permissões e anotações reais.
- Issue #162 contém o registro da busca e dos candidatos. Próxima ação útil: solicitar/obter três pares vocal+instrumental autorizados e preparar o intake privado; sem esse material, a execução 6 não pode ser concluída honestamente.


## Regras de execução
- Um lote de código por SHA publicado; só avançar a referência da branch depois de o workflow desse SHA chegar a estado terminal.
- Não cancelar nem substituir validação ativa. O workflow `Windows build` serializa por branch (`cancel-in-progress: false`) e executa em paralelo os jobs independentes: Cloud Worker, Playwright, Sync Engine Ubuntu e Windows. O build Windows depende desses jobs e o smoke FlaUI roda no pipeline.
- Não publicar vários commits em sequência durante uma execução ativa: o grupo de concorrência do GitHub mantém apenas um run pendente por grupo; novos pushes podem substituir o pendente. Preparar objetos Git filhos sem mover a branch e publicar apenas o próximo quando liberado.
- Commits somente Markdown são ignorados pelo gatilho `push` do Windows build; agrupar atualizações documentais por marco e não esperar build para docs-only.
- Enquanto um build roda, adiantar em paralelo auditoria read-only, leitura de logs, desenho do próximo lote, documentação, e testes independentes com grupo de concorrência próprio. Não mover a branch nem abrir outro build na mesma branch.
- Não repetir suíte verde no mesmo SHA. Reexecutar somente após mudança relevante, falha corrigida, plataforma faltante ou novo cenário distinto; registrar SHA + run + job + suíte.
- Performance paralela só quando houver harness/dataset e workflow/grupo de concorrência independente. CI hospedada não substitui benchmark físico i5/Xeon.
- Reutilizar resultados verdes no mesmo SHA; não repetir testes sem alteração relevante, falha ou necessidade de evidência nova.
- Build/CI/teste sintético não provam sincronismo acústico real. Nunca aumentar score acústico sem gravações autorizadas e adjudicação.
- Não alterar `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX, layouts/XAML, player, projeção ou sincronismo manual nesta frente.
- Railway/OpenHands permanece suspenso por falta de token/quota.

## Fila já preparada e próxima execução

### 14C.4 — hardening de confiança e artefato acústico
1. **14C.4.1 — concluído e validado:** commit `69ec9db77bb8f0c4b17666877364f0559209574a`; CI #3906 SUCCESS.
2. **14C.4.2 — concluído e validado:** commit `357ff488b3d1bb6105b68d477ec6c921f9e6b804`; CI #3907 SUCCESS (Ubuntu/Windows Sync, Cloud Worker, Playwright, Windows build e Desktop UI smoke Principal).
3. **14C.4.3 — concluído e validado:** 14 casos determinísticos de JSON/candidatos/tipos/IDs/timestamps passaram em Windows e Ubuntu no #3910.
4. **14C.4.4 — publicado e validado:** commit `70efe63a8b062a6a1efc126fe7e8795bc63a438d`; composição compartilha snapshot exato de trust anchors/revogações e testes ECDSA/disposal passaram. Não cria chaves de produção.
5. **14C.4.5 — próximo lote:** diagnóstico de fluxo do AI Studio/Preparação. Sem trust externo manter UNSIGNED/NeedsReview; provar que nenhum mapper/cue/projeção é aplicado sem validação. Corrigir somente o call path comprovadamente defeituoso.

### 14B/14C — sincronismo vocal → instrumental
6. Fechar call path de produção do adapter mVocalToolkit e trust provider já existentes; health/catálogo PT-BR, submit/poll/cancel/timeout e validação de identidade/hash/modelo.
7. Implementar/fechar extração e associação de eventos acústicos independentes nos arquivos vocal e playback; integrar o artefato canônico e mapper sem transformar candidatos em aprovação.
8. Instrumentar harness de avaliação: onset/offset, cobertura, omissões/extras, P50/P95/máximo, drift e diagnóstico por seção/ocorrência.
9. Executar corpus PT-BR autorizado: pelo menos três pares vocal/instrumental, letra literal, duas anotações independentes, adjudicação e holdout. Sem corpus, registrar bloqueio externo; não simular aceite.

### 14A/14E — confiança e dados de validação
10. Fechar provisionamento verificável de trust anchors/manifesto e rotação/revogação com origem legítima do host; manter deny-all sem confiança válida.
11. Validar manifesto/schema, proveniência, hash de áudio, assinatura, identidade de modelo e integridade dos artefatos; testes negativos para replay, adulteração, expiração e chave desconhecida.

### 14D/14F — aceite de produto
12. Benchmark físico em Intel i5 e Xeon: latência, memória, CPU, estabilidade e sincronismo; CI hospedada não substitui hardware.
13. Aceite Principal ponta a ponta: playback, pause/seek/restart, troca de faixa, cues, projeção e Holyrics, com evidência de gravação autorizada.
14. Só após Principal aprovada, portagem seletiva para Equipe alterando exclusivamente sidebar/tabs/icons/buttons; comparar parity sem misturar layouts.

### IA integrada ao aplicativo — frente separada, sem misturar com 14B–14F
15. Auditar e fechar o runtime local Qwen3/offline: manifesto, integridade/hash, carregamento, cancelamento, limites de CPU/memória e fallback.
16. Auditar pipeline WhisperX/ASR e worker remoto: identidade do modelo, PT-BR, payload, timeout/cancelamento, resultados e fallback offline.
17. Integrar os resultados ao AI Studio/Preparação com estado explícito (offline/online, modelo carregado, diagnóstico, erro); sem habilitar caminhos não confiáveis.
18. Executar testes funcionais de uso real e regressões Windows no Principal; preservar o layout e separar evidência sintética da evidência de uso real.
19. **FIO-1 — concluído e validado:** histórico do chat local aceita somente user/assistant, remove null/vazio/oversized e limita contexto às últimas 12 mensagens; regressões system/developer passaram.
20. **B1 Turbo-Lyrics — concluído e validado:** parser bloqueia scores CTC individuais/agregados fora de [0,1]; regressões passaram. Workflow independente #27 SUCCESS com modelo PT-BR CPU, FFmpeg e silêncio rejeitado.
21. **FIO-2 — concluído e validado:** persistência local atômica de jobs ComfyUI, estados/logs/outputs, refresh, retry, recuperação de artefatos e cancelamento somente pendente confirmado; #3913 e #3914 SUCCESS 6/6. Não repetir sem regressão.
22. **FIO-3 — próximo lote:** validação prática em instância ComfyUI/modelos reais (gerar imagem/vídeo, refresh, recuperar arquivos, retry, cancelar pendente) quando houver runtime local acessível; não simular sucesso.

## Política de paralelismo
- Permitido em um mesmo workflow: jobs independentes Cloud Worker, Playwright, Sync Ubuntu e Sync Windows; build aguarda os gates; FlaUI smoke permanece no pipeline.
- Permitido em workflows distintos somente quando não disputarem a mesma branch/artefatos e houver capacidade/limite de concorrência confirmado. A alteração em `TurboLyricsAlignmentParser.cs` ativa o workflow de compatibilidade CPU, com grupo de concorrência próprio; ele pode rodar junto ao `Windows build`.
- Não criar workflows redundantes para repetir testes idênticos no mesmo SHA.
- Não iniciar benchmark físico sem host/hardware disponível; preparar harness e registrar a dependência.

## Checkpoint adicional — #3916
- Último commit de código: `ff781b297ddb8033c095057148d8102dd3dbe26c`; run #3916 `49031174517` SUCCESS 6/6.
- 14C.4.5 fechado por #3915 e #3916. Próximo lote pré-registrado pela issue #162: 14B.1 contrato de ground truth versionado; seguir 14B.2 extração acústica independente, 14B.3 matcher/métricas e 14B.4 corpus autorizado. Manter trust/ground-truth/hardware/Holyrics como gates externos não comprovados.
- Estratégia: paralelizar jobs independentes do workflow existente; enquanto ativo fazer apenas análise read-only e documentação. Não empilhar pushes; docs-only não disparam build; não repetir testes verdes.

## Estado no momento desta fila
- Último SHA de código validado: `ff781b297ddb8033c095057148d8102dd3dbe26c`; Windows build #3916 / run `49031174517` SUCCESS 6/6. HEAD documental anterior referenciado abaixo foi superado por este checkpoint.
- CI #3912 (`49028758110`), #3913 (`49029254007`) e #3914 (`49030104495`) SUCCESS 6/6; #3914 inclui confirmação fail-closed de cancelamento ComfyUI.
- Turbo-Lyrics Windows CPU Compatibility #27 SUCCESS.
- Artefatos #3914 publicados: app Windows x64, ZIP portátil e instalador.
- FIO-2 Projetos IA concluído por contrato/CI; FIO-3 exige teste local com instância ComfyUI real.
- Próxima sequência: FIO-3, 14C.4.5, 14B/14A/14E/14D/14F. Score acústico oficial permanece 92/100.
- Score acústico oficial continua 92/100 até nova medição autorizada e adjudicada.


## Auditoria técnica 14B.1 — resultado read-only (12/12/2026)

- Confirmado no código da Principal: `AuthorizedSingingCorpusManifestValidator` e `AuthorizedSingingCorpusManifestJson` já fornecem schema estrito, pt-BR, identidade de gravação/canção/arranjo, paths e SHA-256 separados para vocal/instrumental/letra, referências de direitos/consentimento, anotações independentes/adjudicação, splits sem leakage e proteção contra path traversal/symlink/duplicidade de conteúdo. Schema v2 também vincula hashes físicos dos documentos de direitos e consentimento.
- `AlignmentRecoveryShadowCoordinator` já valida o manifesto, associa `SourceRecordingId` e `TargetCorpusRecordingId`, compara hashes vocal/instrumental e mantém a execução shadow-only. Reutilizar esse fluxo; não criar segundo manifesto de corpus nem outro validador de assets.
- `VocalToInstrumentalAnchorMapper` já define a semântica de evento pareado: IDs distintos de evento fonte/alvo, timestamps em segundos, similaridade, margem de ambiguidade, fingerprint SHA-256, SectionId e OccurrenceId. Exige proveniência assinada confiável e mantém apenas MappedForReview; não é ground truth humano.
- Gap confirmado: o manifesto atual só registra cada anotação como arquivo opaco (AnnotatorId, AnnotationRevision, RelativePath, Sha256, IsAdjudicated). Não define nem valida o conteúdo temporal desses arquivos como pares de eventos vocal→instrumental. O mapper consome âncoras produzidas pelo motor, não uma referência adjudicada independente. Portanto, o contrato 14B.1 ainda não existe.
- Decisão de implementação para 14B.1: adicionar um contrato versionado e separado de ground truth de eventos, vinculado a RecordingId + SongIdentity/ArrangementIdentity e aos SHA-256 vocal/instrumental já declarados; cada par deve conter SourceEventId/TargetEventId, SourceTimeSeconds/TargetTimeSeconds, SectionId/OccurrenceId e anotador/revisão; a adjudicação deve apontar para as anotações independentes sem confundir evidência de produtor com rótulo humano. Validar IDs únicos, campos obrigatórios, ordenação temporal estrita por ocorrência, limites físicos de duração, integridade/hash e correspondência exata dos assets do manifesto. JSON estrito, versão explícita e fail-closed.
- Não alterar ainda o manifesto v2 nem reinterpretar fixtures legadas: primeiro implementar DTO/codec/validator isolados com testes positivos e negativos, depois vincular opt-in ao manifesto em sublote separado. Isso evita invalidar o corpus atual e mantém compatibilidade.
- Nenhuma alteração de código ou compilação foi publicada nesta auditoria; nenhum teste foi declarado. Próxima ação: implementar DTO/codec/validator isolados + testes OfflineTests em um único lote 14B.1a, reutilizando `AlignmentEvidenceValidator.IsSha256` e o validador de assets existente onde possível. Gravações reais autorizadas e adjudicação continuam gates externos; fixtures só provam contrato.


## 14B.1a — implementação publicada / CI pendente (12/12/2026)

- Commit de implementação: `0226a40dd9f9320a64e6ad3d45b16f0814e115d0` — `VocalInstrumentalGroundTruthContract.cs`, contrato isolado schema v1 + codec JSON estrito + validação de vínculo à gravação/canção/arranjo, SHA-256 vocal/instrumental, metadados/hash dos artefatos de anotação, dois anotadores independentes e uma adjudicação, IDs únicos, monotonicidade temporal por ocorrência e limites de duração.
- Commit de integração OfflineTests: `8bad9185851cdf4c1af0bf70975855d6d0835810` — inclui o novo contrato no projeto de testes.
- Commit de testes: `b1a9b1c926c1054607d106a51b4b8c8147803f4b` — cobre round-trip JSON, hashes de áudio divergentes, vínculo de anotação adulterado, ordem temporal inválida, timestamp fora da duração, IDs duplicados, adjudicação ausente e rejeição de propriedade JSON desconhecida.
- Windows build #3919 / run `49033232817` foi criado para o SHA dos testes e estava `pending` na última consulta. Não declarar sucesso até status terminal e inspeção dos jobs/logs.
- A execução continua isolada e não é consumida pelo mapper nem por UI/player/projeção. O contrato ainda não prova áudio real, anotação humana real, produtor acústico confiável ou transferência de cues. Não ligar ao manifesto legado nesta etapa.
- Revisão de diff identificou que a chamada antiga `TestAuthorizedSingingCorpusManifest(root)` precisa ser preservada junto à nova chamada do teste 14B.1a; corrigir após o run #3919 atingir estado terminal, sem empilhar commits durante a execução.


## Pré-auditoria 14B.2 — extração acústica real (12/12/2026)

- `AcousticAnchorCandidateProducer.ProduceFromAudioFiles` valida WAV PCM e hashes antes/depois, mas recebe `Func<string, IReadOnlyList<TemporalChromaFrame>> extractFrames` injetado pelo host. Não há extração de features implementada nesse produtor.
- `ChromaSubsequenceAligner`, `TempoWarpedChromaSubsequenceMatcher` e `PlaybackReferenceAlignmentService` operam sobre frames temporais já fornecidos. Eles fazem associação subsequencial candidate-only, não decodificam PCM.
- `WaveAudioSignalAnalyzer` é análise streaming de qualidade (peak/RMS/DC/clipping/silêncio); não produz onset, fluxo espectral ou chroma.
- Gap confirmado para 14B.2: não foi localizado no conjunto auditado um extrator PCM→features temporais independente, bounded-memory, com timestamp físico, canalização de cancelamento e mesma execução separada para vocal e playback. A interface injetada não é prova de implementação.
- Próxima implementação segura: localizar qualquer extrator existente antes de criar um; se inexistente, implementar um único serviço PCM streaming para frames de energia/onset e chroma complementar, com janela/hop explícitos, timestamps em segundos derivados da posição de amostra e cancelamento cooperativo. Manter o matcher atual e o produtor unsigned; nenhuma promoção.
- Não integrar ainda ao host/UI; testes sintéticos devem ser rotulados apenas como testes matemáticos/estruturais, não como evidência acústica real.


## Checkpoint autoritativo — #3920 SUCCESS (12/12/2026)
- Último commit funcional verificado: `82c90f7c1f20afb1befdeb5d499d04fb25aa3286` — restaura `TestAuthorizedSingingCorpusManifest(root)` ao lado dos testes JSON e 14B.1a.
- Windows build #3920 / run `49034048325`: COMPLETED / SUCCESS, 6/6 jobs: Cloud Worker/OfflineTests, Sync Windows, Sync Ubuntu, Playwright, Build Windows (incluindo OfflineTests, Qwen3 local, Rust, pacotes e três artefatos) e Desktop UI smoke/FlaUI Principal.
- #3919 / run `49033232817` falhou porque a chamada antiga de preparação do fixture foi substituída pela nova chamada; o teste de recovery não encontrou `authorized-corpus/manifest.json`. A correção foi mínima e #3920 confirmou a recuperação.
- 14B.1a está validado em CI, mas o contrato continua isolado: não está integrado ao manifesto/mapper/UI e não prova sincronismo real.
- Correção da auditoria 14B.2: existe extrator PCM temporal em `LocalAudioFingerprintService.ExtractTemporalChromaFrames` (streaming, timestamps físicos, cancelamento, limite 24.000). Não criar outro extrator de chroma.
- Próximo lote seguro: limite explícito de 24.000 frames vocais no `VocalPlaybackIncrementalSessionOrchestrator` antes de `ComputeSequenceProvenance`; manter playback limitado a 4096 e acrescentar regressão que prove rejeição antes da alocação/cópia. Localizar harness correto antes de alterar.
- Problemas de continuidade reconhecidos: documentação extensa e duplicada deixou estados antigos aparentando ser atuais; issue #162 e arquivos de retomada precisavam do novo checkpoint. Criado resumo compacto `docs/LYRAVOXEN_CURRENT_STATE.md` para ser o ponto de entrada; os arquivos históricos permanecem preservados.
- Gates externos permanecem: trust anchor legítimo, corpus PT-BR autorizado/adjudicado/holdout, hardware i5/Xeon e aceite Holyrics. Score acústico 92/100 inalterado.

## Atualização #3923 — falha de compilação e correção raiz
- #3923 / run `49035009266` falhou apenas no job Windows build, etapa `Test cue timeline`: `CS0103 LocalAudioFingerprintService does not exist` no orquestrador e no teste TimelineTests. O projeto de testes não compila esse serviço; os jobs Sync Windows, Sync Ubuntu, Cloud Worker e Playwright passaram.
- #3921 / run `49035001762` terminou SUCCESS; confirma apenas a alteração de limite compartilhado daquele SHA, não a proteção/teste no SHA posterior.
- Correção agrupada: mover o limite 24.000 para `TempoWarpedChromaSubsequenceMatcher`, classe já incluída em TimelineTests, e fazer serviço fingerprint/orquestrador/teste consumirem a mesma constante. Evita dependência entre projetos não incluídos.
- Protocolo anti-retrabalho reforçado em `AGENTS.md`: pré-flight de último SHA verde e logs; nunca substituir testes legados; verificar consumidores e Compile Include; agrupar commits; não repetir testes verdes; aguardar CI terminal; atualizar estado/issue.


## Checkpoint 12/12/2026 — #3924 SUCCESS e próximo 14B.1a
- #3924 / run `49036195904` / SHA `29f5bdb39e157038d03595998e779cafc84fba79`: SUCCESS 6/6; Sync Windows/Ubuntu, Cloud Worker, Playwright, Windows build e FlaUI Principal passaram. Logs confirmaram TimelineTests, build/installer e três artefatos publicados. Não repetir estes gates sem mudança relevante.
- Próxima correção de código: `VocalInstrumentalGroundTruthContract.ValidatePairs` deve validar a ordem original de `EventPairs`, sem `OrderBy(SourceTimeSeconds)`. Adicionar apenas regressão source `[1,3,2]` / target `[1.2,3.4,2.3]`, que atualmente pode ser mascarada pela ordenação. Preservar todos os testes legados.
- Publicar a correção e o teste em um único commit; não avançar a branch enquanto o workflow não ficar terminal. Depois prosseguir com loader opt-in 14B.1b reutilizando manifesto validator/hash físico e `WaveAudioMetadataReader`.
- Issue #162 comentário de checkpoint: `7661527849`. Estado compacto atualizado no commit documental `5145b6bfe867ef80e02138dce2538fc752ce48b5`.
- Score acústico continua 92/100; CI verde não representa validação acústica PT-BR real.


## Auditoria prévia 14B.1b — reutilização confirmada
- `AuthorizedSingingCorpusManifestValidator.Validate(manifest, rootPath)` já percorre os assets de anotação e calcula SHA-256 diretamente do stream físico, valida contenção do caminho sob a raiz e rejeita reparse points/symlinks. O loader deve chamar este validador primeiro e não duplicar essas proteções.
- `WaveAudioMetadataReader.Read(path)` deriva duração dos bytes PCM físicos e valida RIFF bounds, sample rate, canais, bit depth, byte rate, block alignment e comprimento dos frames. Escopo atual é PCM inteiro RIFF/WAVE; codecs comprimidos e WAVE_FORMAT_EXTENSIBLE são rejeitados deliberadamente. O loader deve falhar fechado nesses formatos, não estimar duração.
- `Lyravoxen.OfflineTests.csproj` já inclui explicitamente os três tipos: manifesto validator, ground-truth contract e WAV metadata reader. Não é necessário adicionar nova referência de compilação para estes serviços.
- Ainda falta projetar o loader opt-in: validar manifesto/raiz; resolver apenas os três caminhos de anotação já aprovados pelo manifesto; ler bytes limitados/UTF-8 estrito; calcular SHA-256 dos bytes exatos lidos e vincular ao artefato; desserializar JSON estrito; derivar durações dos dois WAVs validados; chamar o contrato; devolver erro estruturado sem ativar mapper/cues. Antes de implementar, inspecionar limites de tamanho, encoding/BOM, TOCTOU entre validação e leitura e assinatura de APIs existentes.


## 12/12/2026 — contagem consolidada de execuções restantes (baseline fechado)
Definição: uma execução = um lote de engenharia coerente, publicado em um único commit de código, com CI terminal e revisão dos logs. Subtarefas, testes unitários e jobs paralelos dentro do mesmo lote não aumentam a contagem.

**Meta 1 — chegar ao primeiro teste acústico com gravações reais: 6 execuções planejadas.**
1. Corrigir a validação de ordem serializada do ground truth 14B.1a e acrescentar a regressão source [1,3,2] (defeito já identificado).
2. Entregar loader opt-in 14B.1b: manifesto/hash físico, JSON estrito, limites/TOCTOU e duração WAV, sem ativar mapper/cues.
3. Fechar composição host-side do adapter mVocalToolkit + fluxo de confiança 14A/14C.4.5, mantendo deny-all até trust anchor legítimo provisionado.
4. Fechar produção/associação de eventos acústicos independentes vocal→instrumental e integração candidate-only com mapper; reutilizar extração existente e não duplicar chroma.
5. Fechar harness de avaliação com onset/offset, cobertura, omissões/extras, P50/P95/máximo, drift e relatório por seção/ocorrência.
6. Preparar e validar o corpus PT-BR real mínimo: pelo menos três pares autorizados, letra correspondente, duas anotações independentes, adjudicação e holdout; em seguida executar o primeiro alinhamento real. O fornecimento/consentimento dos áudios é dependência externa, não pode ser fabricado por engenharia.

**Meta 2 — concluir a validação prática do Principal: mais 3 execuções planejadas (7 a 9).**
7. Corrigir/calibrar o motor somente com base nos erros medidos no primeiro corpus real e repetir avaliação no holdout sem vazamento.
8. Executar benchmark físico em Intel i5 e Xeon (CPU, RAM, latência, estabilidade e sincronismo), registrando hardware e resultados.
9. Executar aceite Principal ponta a ponta: playback, pause/seek/restart, troca de faixa, cues, projeção e Holyrics com gravações autorizadas; fechar relatório e critérios de aprovação.

**Contagem de referência:** 6 execuções até o primeiro teste real; 9 execuções planejadas até a conclusão de validação do Principal. Isso é baseline de trabalho conhecido, não promessa de que nenhum defeito novo aparecerá: falha objetiva em CI ou reprovação acústica pode exigir execução corretiva adicional, que será identificada como correção de um dos nove lotes, sem inventar sublotes nem esconder retrabalho. Não inclui FIO-3/ComfyUI, portagem posterior para Equipe, Android/APK/DeX ou novas funcionalidades fora do aceite de sincronismo Principal.

**Ponto atual:** Windows build #3932 / run `49041425508` SUCCESS 6/6, SHA `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`. A branch HEAD `d9f014f4fc735067a0cf02bc752303c1fdbd53f6` está dois commits à frente, ambos docs-only, sem código pendente de CI. Execuções 1–5/9 concluídas; 6/9 bloqueada por corpus PT-BR autorizado; 7–9 dependem de primeiro teste real, calibração/holdout, benchmark físico Intel i5/Xeon e aceite Principal/Holyrics. Score acústico segue 92/100, sem validação real adjudicada.

**Auditoria 14B/14A no HEAD documental:** `LocalAudioFingerprintService.ExtractTemporalChromaFrames` já reutilizado pelo painel de diagnóstico produz chroma temporal via NAudio em blocos, com cancelamento e teto 24.000 frames; `VocalPlaybackIncrementalSessionOrchestrator` já chama `AcousticAnchorCandidateProducer.ProduceFromFrames`, confere hashes/proveniência e limita vocal 24.000/playback 4.096 frames. O produtor continua unsigned/candidate-only e o mapper somente `MappedForReview`. `MVocalToolkitAlignmentEngineAdapter` já implementa health/catálogo, submit, polling, timeout/cancelamento e parser; `MVocalToolkitTrustedHostComposition` exige manifesto verificado e anchors SPKI provisionados pelo host. Não há trust anchor/manifesto/signer de produção nem integração confiável operacional na UI; a UI atual permanece unsigned e a guarda fail-closed deve ser preservada. Nenhum teste sintético, fixture ou CI representa teste real de sincronismo.

**Compatibilidade da anotação humana (audit 12/12):** `CORPUS_PTBR_ANNOTATION_PROTOCOL.md` requer anotação independente palavra a palavra com `word/start/end/section_id/occurrence_id/layer`; `annotations_to_json.py` preserva `section_id`, `occurrence_id` e `layer`, e `LyricSyncBenchmarkService` avalia timelines `WordCue` com identidades. Já `VocalInstrumentalGroundTruthContract` valida pares de eventos/âncoras (`SourceEventId/TargetEventId`, tempos, `SectionId/OccurrenceId`) e não contém texto lexical nem `Layer`. São dois níveis complementares: preservar os CSV/ELAN originais adjudicados + hashes no corpus privado para a avaliação lexical; produzir artefato/pares vocal→instrumental para a transferência de tempo. Não tentar comprimir nem substituir a anotação palavra-a-palavra por pares de âncora. Antes de executar 6/9, validar a ligação de recording/audio hashes e occurrence identity entre os dois níveis; qualquer conversão deverá preservar a trilha original e ser reversível/auditável.


## PROTOCOLO DE ACOMPANHAMENTO — CONTAGEM FIXA DE EXECUÇÕES (12/12/2026)
- A cada avanço, mostrar ao usuário somente o quadro curto: total planejado, concluídos e conferidos (com lote, SHA, número/link do GitHub Actions e resultado terminal), pendentes numerados e próximo lote.
- Uma execução é um lote coerente com um commit de código e CI terminal conferida. Sublotes, subtarefas, testes individuais e jobs paralelos não aumentam o contador.
- Não marcar concluído por código escrito, commit publicado ou CI ainda em andamento. Só fechar após examinar o run terminal, jobs/logs pertinentes e confirmar o SHA exato.
- Não repetir lotes concluídos sem mudança relevante. Se houver correção, vinculá-la ao lote correspondente e registrar causa/resultado, sem esconder trabalho adicional nem inflar a contagem com sublotes.
- Não aumentar o total silenciosamente. Se surgir trabalho realmente novo fora do escopo dos nove itens, identificar o motivo e atualizar o total e o quadro antes de contá-lo como obrigação.
- O usuário não quer explicações de engenharia macro nem listas extensas de sublotes. Relatórios de progresso devem ser curtos, objetivos e focados no que foi conferido e no que falta.
- Contagem baseline: 9 execuções planejadas para validação do sincronismo Principal; 6 até o primeiro teste real. Estado conferido em 12/12/2026: 5 execuções concluídas e conferidas; execução 6 bloqueada por dependência externa de corpus PT-BR autorizado; 3 pendentes. Nenhuma gravação sintética/online substitui os pares reais consentidos.
- Quadro oficial (atualizar a cada progresso):
  1. [CONCLUÍDA] Corrigir ordem serializada do ground truth + regressão — commit `b41affb0e985b99732a593497a3d56677ed76aab`; Windows build #3925 / run `49037683517` SUCCESS 6/6, logs e artefatos conferidos.
  2. [CONCLUÍDA] Loader opt-in 14B.1b com hash físico/JSON estrito/duração WAV — código `67f1420001ed12ac029652cb74b8b8aa04968ab6`, import de produção corrigido em `04bf97111eb2fe51d1058f98234cac79be954bf4`; CI #3929 / run `49039392877` SUCCESS 6/6, offline tests, build Desktop, três artefatos e FlaUI conferidos.
  3. [CONCLUÍDA] Composição host-side mVocalToolkit e trust 14A/14C.4.5 — commit `291dae0d7ca7fc1a49cbbfbb416d91a991e128dc`; CI #3930 / run `49040118408` SUCCESS 6/6, regressões para chave revogada, manifesto ambíguo, runtime ausente e PT-BR indisponível; UI continua fail-closed sem anchor legítimo.
  4. [CONCLUÍDA] Integração candidate-only vocal→instrumental com mapper — commit `7076df637aa8e551bfb659d4ca96c690859d41f3`; CI #3931 / run `49040755164` SUCCESS 6/6. Artefato canônico, assinatura ECDSA host, trust provider e `MapWithArtifact` produziram apenas `MappedForReview`; rejeição sem trust provider e após adulteração de bytes confirmada.
  5. [CONCLUÍDA] Harness por seção/ocorrência — commit `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`; CI #3932 / run `49041425508` SUCCESS 6/6. Relatório validado com onset/offset, P95/máximo, drift, omissões e ocorrências extras.
  6. [BLOQUEADA EXTERNA] Corpus PT-BR real mínimo: faltam pelo menos três pares de gravações vocal/instrumental autorizadas, letras correspondentes, evidência de direitos/consentimento, duas anotações independentes por gravação, adjudicação e holdout. O repositório contém apenas fixture sintética; não fabricar nem buscar áudio protegido para substituir autorização.
  7. [PENDENTE] Calibração baseada em resultados reais e holdout.
  8. [PENDENTE — HARDWARE] Benchmark físico Intel i5 e Xeon.
  9. [PENDENTE] Aceite Principal playback/seek/restart/cues/projeção/Holyrics.
- Último checkpoint fechado: Windows build #3932, run `49041425508`, SUCCESS 6/6, SHA `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`. Execuções 1/9 a 5/9 concluídas. Harness por ocorrência validado; primeiro teste acústico real aguarda corpus PT-BR autorizado (execução 6/9).
- Escopo excluído da contagem: FIO-3/ComfyUI, Android/APK/DeX e portagem posterior para Equipe.

## Retomada 13/12/2026 — build #3942 e auditoria para desbloqueio

- Branch autorizada: `feature/ai-sync-original-left`; código validado #3942: `14945643af0171c5b921b1efda26a312fc30ada0`; run `49049043293` COMPLETED/SUCCESS 6/6. O HEAD atual após sincronização documental é `9280cde4478521116b8f5bdc5e974875809b46e8` (docs-only, três commits à frente do código validado).
- #3942 fecha 14D.1.3 (cancelamento até a finalização da telemetria). Não altera a qualidade/precisão acústica e não aumenta o contador funcional.
- Auditoria da implementação confirmou que a extração temporal real já existe em `LocalAudioFingerprintService.ExtractTemporalChromaFrames`; `VocalPlaybackIncrementalSessionOrchestrator` já consome o extrator injetado, valida hashes/proveniência e produz apenas candidatos. `AcousticAnchorCandidateProducer`, `PlaybackReferenceAlignmentService`, mapper e trust providers também existem. Não criar outro extrator, matcher, sampler ou orchestrator.
- O gate de produção continua fail-closed: `MVocalToolkitTrustedHostComposition` exige manifesto assinado, runtime/modelo instalado e trust anchors SPKI provisionados pelo host; `SignedAcousticAnchorPairEvidenceTrustProvider` rejeita ausência/revogação/assinatura inválida. Nenhum trust anchor, signer, licença ou runtime operacional legítimo foi provisionado nesta sessão. Não fabricar esses elementos.
- 6/9 permanece bloqueada por corpus real PT-BR autorizado: três pares vocal/instrumental correspondentes, direitos/consentimento, letras, duas anotações palavra-a-palavra independentes, adjudicação e holdout por música. Os candidatos públicos previamente pesquisados não satisfazem sozinhos o pacote: CoVox não confirma instrumental pareado/word timestamps e tem licença não comercial; MSINGERS não confirma licença nem instrumental de playback; JamendoLyrics não lista PT-BR. Não baixar, incorporar nem tratar qualquer um como autorizado sem licença expressa.
- 7/9 não pode calibrar sem os erros reais e holdout. 8/9 requer execução física nos computadores Intel i5 e Xeon; runners hospedados não substituem hardware. 9/9 requer aceite real Principal/Holyrics após os gates anteriores.
- Score acústico permanece 92/100. Contador de referência permanece 5/9 concluídas; a 6ª execução é o primeiro teste acústico real e não pode ser declarada concluída por CI, fixtures, extração local sem corpus, documentação ou teste sintético.
- Próxima ação técnica segura: preservar serviços atuais e não enviar um patch especulativo que repita componentes; manter a fila 6→7→8→9 pronta para execução assim que corpus/trust/hardware estiverem disponíveis. Se existir falha reproduzível independente desses insumos, corrigi-la em lote próprio e medir por CI.
- CONFERE: https://github.com/jabesguitar/Lyravoxen/actions/runs/49049043293 ; issue #162: https://github.com/jabesguitar/Lyravoxen/issues/162.


## Execução de continuidade — 13/12/2026 — regra de lote completo e #3944

- Confirmado diretamente no GitHub: Windows build #3944 / run `49051916072`, SHA `beb26f03c18a45c80afd4087af1c094312e84a96`, COMPLETED/SUCCESS, 6/6 jobs (Playwright, Cloud Worker, Sync Windows, Sync Ubuntu, Build Windows Principal e FlaUI Principal). Etapas finais do build, empacotamento e verificação dos três artefatos passaram.
- Lote #3944: `perf(sync): reject oversized vocal segment batches before audio work`; rejeição antecipada do limite de segmentos antes de hashing/decoding, com regressão CountOnly e zero chamadas ao extrator.
- Regra reforçada: um lote completo por vez; correções relacionadas, regressões necessárias e documentação juntas; sem sublotes fragmentados, sem reteste de cenário verde sem justificativa e sem builds concorrentes.
- O próximo lote técnico inclui o limite global de frames da sequência vocal em `PlaybackReferenceAlignmentService.AlignSegments`, distinto do limite por segmento já existente. A regressão deve usar lista CountOnly para provar rejeição sem indexação/enumeração.
- Contagem funcional continua 5/9 (55,56%); #3944 e este lote defensivo não contam como primeiro teste acústico real. Score 92/100 inalterado.


## Continuidade 13/12/2026 — resultado #3945 e lote de otimização

- #3945: `64b7f382e9fd745dd28aa3d88c8b4b02ef3ea35a`, Windows build run `49052805268`, COMPLETED/SUCCESS 6/6. Limite global da referência vocal (24.000 frames) e regressão CountOnly aprovados.
- Um lote completo por vez; sem sublotes, retestes sem justificativa ou builds concorrentes. HEAD e Actions devem ser conferidos diretamente na retomada.
- 6/9 continua bloqueada: pesquisa da Library sem novos arquivos de áudio; CoVox não comprova playback instrumental pareado e MSINGERS permanece sem licença confirmada e sem playback instrumental pareado. Não elevar o contador por CI sintética.
- Lote de engenharia em preparação: substituir a varredura integral por segmento por uma única validação temporal e buscas binárias de limites, com teste de contagem de leituras em 24.000 frames e regressão de cancelamento por indexação.

## Correção de estado — 13/12/2026 — #3946/#3947

A linha anterior que indicava a busca binária como “em preparação” foi superada: ela foi implementada no commit `dd2a55bbc465bf2a807e8e0973cf80c6fe905777` e validada em #3946. Em seguida, #3947 adicionou 14F.15 e endureceu 14F.14; o run `49054343591` terminou SUCCESS 6/6, incluindo FlaUI e verificação dos três artefatos.

- Código HEAD: `1a138948e49c9a1bacb3b2632278f8c2b4441d70`.
- Artefatos: x64 `16650049260`, portable `16650657684`, installer `16651270818`.
- Agentes auxiliares Claude Sonnet 5.5: quatro auditorias/revisões read-only; nenhuma escrita delegada. Issues #164, #165, #166 e #167 fechadas com os relatórios/conclusões.
- App AI Studio já tem o caminho vocal→instrumental candidato/review-only; a ausência de corpus autorizado é o bloqueio para 6/9.
- Codecs: NAudio 2.2.1 e FFmpeg no setup do WhisperX; WhisperX + modelo PT-BR; importação de stem/playback limitada a WAV PCM. Sem Demucs/UVR/MFA adapter.
- Corpus público verificado: CoVox CC BY-NC-SA sem instrumental pareado; MSingers sem licença confirmada; Team BRAPA com Custom ToS, Drive/login e conteúdo pareado não confirmado.
- Contador 5/9 e score 92/100 permanecem inalterados.


## 13/12/2026 — 14B.2 e corpus: resultado desta retomada

- Windows #3948 / run `49055409821`: SUCCESS 6/6, incluindo Sync Windows/Ubuntu, Cloud Worker, Playwright, Build Principal, teste da timeline, três artefatos e FlaUI.
- Turbo-Lyrics Windows CPU #28 / run `49055409858`: SUCCESS; dependências fixadas, FFmpeg e checkpoint PT-BR carregado em CPU. Não é validação de precisão musical.
- Lote 14B.2: `AcousticAnchorCandidateProducer` mantém API legada e recebe novo caminho token-aware `ProduceFromAudioFilesWithCancellation`. O token é passado ao extractor; cancelamento durante a extração propaga `OperationCanceledException` e impede iniciar o segundo arquivo.
- Testes de regressão consolidados no OfflineTests: propagação do token, cancelamento no meio da extração, cancelamento prévio e ausência de duração no parser Turbo-Lyrics. A suíte TimelineTests não duplica mais os testes do parser.
- Pesquisa adicional: Database II/USP lista gravações de fala e canto em PT-BR de 11 pares de participantes, mas não confirma stems instrumentais pareados nem licença de uso no produto; dataset CC0 de vogais cantadas contém vogais isoladas, não letras contínuas; GTSinger oferece nove idiomas, nenhum PT-BR, e licença CC BY-NC-SA. Nenhum desses atende ao aceite 6/9.
- Sem arquivos de áudio elegíveis na Library/anexos. Sem novo agente externo nesta sessão; Railway/OpenHands suspenso.
- Contador oficial permanece 5/9 (55,56%); score acústico 92/100. 6/9 requer três pares autorizados, letra, dupla anotação, adjudicação e holdout.


## 13/12/2026 — 14B.2.1: cobertura explícita de cancelamento

- #3949 / run `49056185097`: SUCCESS 6/6 no SHA `0c98000b2dad3ad14f7a58b19fdebd9740a1072f`. Jobs e três artefatos foram verificados; FlaUI passou.
- Método token-aware `AcousticAnchorCandidateProducer.ProduceFromAudioFilesWithCancellation` está implementado preservando a assinatura legada.
- Testes adicionados ao OfflineTests existente para propagação do token, cancelamento durante extração sem iniciar o segundo WAV e cancelamento prévio sem chamar o extrator. Esta atualização documental acompanha o commit de teste; aguardar o próximo CI para validar o novo teste.
- A correção não altera player, scheduler, timeline/cues, projeção ou fluxo de sincronismo manual.
- Contador permanece 5/9 e score 92/100; corpus PT-BR autorizado continua sendo a dependência externa para o primeiro alinhamento real.


## 13/12/2026 — 14C.1 e estado dos lotes

- #3953 / run `49058331487`: SUCCESS 6/6, com FlaUI e três artefatos verificados. Artefatos: x64 `16652752481`, portable `16652603335`, installer `16652314879`.
- O contrato de ground truth rejeita ocorrências com menos de duas âncoras; o mapper e o contrato passam a compartilhar a constante `MinimumAnchorsPerOccurrence`. O teste cobre uma anotação 2+1 inválida.
- #3952 falhou apenas porque a fixture antiga do loader não atendia ao novo contrato; a fixture foi corrigida com duas âncoras por ocorrência e #3953 confirmou sucesso.
- #3950 validou cancelamento token-aware em OfflineTests; #3951 validou SHA-256 do WAV, bloqueio de escrita durante o alinhamento e parser que rejeita hash divergente; Turbo-Lyrics CPU #29 passou com checkpoint PT-BR e FFmpeg.
- 6/9 continua bloqueado por corpus real autorizado; não elevar contador nem score com CI ou fixtures.


## 13/12/2026 — status consolidado pós #3954

- HEAD `7d6f8e330a7c2e2597b8cfe2c87931d2103b0a13`; #3954 / run `49059048607`: SUCCESS 6/6. Artefatos x64 `16652900421`, portable `16652833771`, installer `16652677593`.
- 14C.1: contrato exige no mínimo duas âncoras por ocorrência e usa as constantes do mapper. Fixture 2+1 foi corrigida para 2+2; #3953 e #3954 passaram.
- 14B.2: cancelamento token-aware testado no OfflineTests (#3950). 14B.3: SHA-256 do WAV, lease de leitura durante CTC e parser que rejeita hash divergente (#3951). Turbo-Lyrics Windows CPU #28 e #29 passaram; #29 também executou decodificação FFmpeg e rejeitou silêncio.
- XIM Audio anuncia 2.006 pares vocal/instrumental com direitos comerciais para modelos vocais/separação e sample sob solicitação. Não há distribuição de idiomas publicada: pedir confirmação de pelo menos três pares PT-BR, preço, direitos de avaliação e termos por faixa antes de adquirir. Ainda não foi solicitado nem recebido.
- DAMP-VSEP não é elegível para o produto; CoVox não possui instrumental pareado e é NC-SA; Database II não tem stems e a licença para produto não foi confirmada.
- Progresso funcional segue 5/9 (55,56%), score 92/100. Não há gravações elegíveis na Library/anexos. O marco 6 exige três pares autorizados, letras, dupla anotação independente, adjudicação e holdout.


## 13/12/2026 — #3954 e fechamento da etapa automatizada

O run #3954 foi consultado diretamente: `49059048607`, SHA `7d6f8e330a7c2e2597b8cfe2c87931d2103b0a13`, terminal SUCCESS 6/6 na Principal. Artefatos ativos verificados na resposta do endpoint: x64 `16653231437`, portable `16653291235`, installer `16652689515`. O contrato de ground truth passou a reutilizar limites do mapper e exige duas âncoras em cada ocorrência. #3950/#3951 e Turbo-Lyrics #29 continuam como evidência de robustez de cancelamento/integridade/runtime, não de precisão acústica.

A auditoria dos serviços/testes existentes não encontrou razão para duplicar producer, mapper, loader ou harness. Os testes cobrem adulteração, replay, vínculos SHA, IDs de evento, tempos e ocorrência; o produtor segue unsigned/NeedsReview e o mapper não autoriza aplicação automática. A etapa automatizada de suporte 1–5/9 está consolidada. A próxima etapa é execução/aceite com insumos externos reais: três pares PT-BR vocal/instrumental autorizados, letras, direitos/consentimento, duas anotações independentes por gravação, adjudicação, holdout e signer/trust anchor legítimos. Depois disso: calibração holdout, benchmark físico Intel i5/Xeon e aceite Principal/Holyrics. Nenhum progresso acústico adicional foi contado; status 5/9 (55,56%), score 92/100.
