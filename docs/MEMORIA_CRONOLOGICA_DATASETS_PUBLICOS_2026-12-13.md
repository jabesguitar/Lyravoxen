# Memória cronológica — pesquisa pública de corpus e decisão Dropbox — 13/12/2026

1. O usuário esclareceu que aceitou o trial de 30 dias do Dropbox apenas para permitir consulta/extração de dados úteis, mas rejeita qualquer dependência paga do Dropbox no Lyravoxen.
2. A busca na raiz conectada do Dropbox e quatro buscas por WAV, MP3, Lyravoxen e letras/stems retornou zero ficheiros/pastas. Nenhum conteúdo do usuário foi extraído.
3. A pesquisa encontrou JaCRC (Zenodo 6536490), com 76 gravações de acompanhamento jinghu correspondentes, metadata que declara 'accompaniment=yes', sufixo '-jh' e anotações Praat/TextGrid. Direitos CC BY 4.0 para gravações produzidas para o conjunto; SVAD precisa de licença de origem. Quinze itens comerciais estão excluídos do áudio público.
4. JaCRC é Jingju chinês, jinghu ao vivo em sala diferente, sem garantia de clock comum e não equivale a playback completo nem a corpus PT-BR. Serve apenas para benchmark preparatório de ingestão e offset/drift.
5. CoVox fornece canto PT-BR real e letras de seis melodias/22 cantoras, mas não tem instrumental pareado e está licenciado CC BY-NC-SA para uso não comercial. URSing tem vocal isolado+mix por música, 65 canções, idioma não confirmado. MIR-1K tem stems em canais separados, mas arquivos restritos no Zenodo.
6. Foi desenvolvido um indexador JaCRC com verificação opcional de WAV PCM, SHA-256, duração, taxa de amostragem e classificação conservadora de licenças. Foram executados 9 testes offline locais; todos passaram. A etapa de teste foi adicionada ao workflow Windows build.
7. A tentativa de download binário direto falhou devido à ausência de resolução DNS no executor local. Não se alega download nem alinhamento acústico; somente o README e o CSV foram inspecionados via navegador.
8. Estado funcional do Lyravoxen mantém 5/9. Branch exclusiva feature/ai-sync-original-left; main, Equipe e Android/APK/DeX não alteradas.


## 13/12/2026 — ccMixter: primeiros stems humanos PT-BR localizados
- Tamy publicou dois pacotes com vocal humano e acompanhamentos instrumentais separados: Cidade Sol (vocals + guitarra/percussão) e Que Pena/Tanto Faz (vocals 4:00 + guitarra/beat/FX). Páginas e pacotes Curve Music indicam CC BY-NC 3.0. Uso somente não comercial com atribuição; nenhuma inclusão no aplicativo comercial ou bundle.
- Existe raw pack da Curve Music: 41 MB de vocais e 29,4 MB de guitarra/percussão. Ainda não foi baixado nem verificado nesta execução.
- Zone/Manola Micalizzi tem acapella e remix com stems, mas língua/proveniência precisa ser confirmada. “Music Unites Us” é voz/arranjo gerados por Suno; excluído do corpus humano.
- Team BRAPA Public Corpus é listado com labels fonêmicos, mas usa Custom ToS no Google Drive; ainda não foi possível ler o termo. GTSinger não possui PT-BR e tem licença NC-SA.
- Gate permanece 5/9: sem arquivos físicos baixados/verificados, letras/direitos integralmente validados, dupla anotação cega e adjudicação.



## 13/12/2026 — builds #3959/#3960, Problem-Solver e auditoria Qwen
1. #3959: commit de código `f5597983c246bc9f8c7af9adc3f9570793d35f94`, run `49066455511`, SUCCESS 6/6. Corrigido status terminal `done` e parsing do objeto upstream `result.model/result.engine` do mVocalToolkit. Não houve execução real do runtime.
2. Auditoria mVocalToolkit upstream (commit `9d1a32cd7d2c0a6a9929c7ba46715a3b5a69bb30`): não existe alinhador PT-BR de canto no catálogo padrão; MCFL oferece português apenas para segmentação sem texto. O orquestrador TrustedHostComposition não tem chamador de produção auditado. Não houve inferência.
3. Problem-Solver integrado no commit `3497e98bcd2c6224526c83f4a3155493aa69e38c`: reporter/triagem, 6 testes, workflow job final. #3960 provou primeiro ciclo do mecanismo.
4. #3960: run `49067005223`, SUCCESS 7/7, três artefatos Windows + artifact JSON checkpoint. JSON capturou reporter ainda in_progress; API depois confirmou reporter SUCCESS. Issue #162 comments `7666039975` (automatic) e `7666059747` (terminal reconciliation).
5. O reporter detecta categorias de falha, faz fingerprint, sanitiza logs e consulta issues públicas por códigos de erro genéricos; ele não aplica patches externos automaticamente. O agente/automation continua a investigação/correção.
6. ccMixter: endpoint oficial confirmou 6 upload IDs/9 assets de Tamy/Zone; todas as URLs oficiais download_url retornaram 403. Nenhum áudio foi baixado ou processado; não houve contorno.
7. Qwen audit: ASR 0.6B supports Portuguese/singing; qwen-asr 0.0.6 API can return word timestamps through Qwen3-ForcedAligner, but this model is speech-only. A patch optional forced_aligner (--timestamps) was tested by agent in clean worktree with 13/13 unit tests, but its temporary patch file did not persist; a new agent is reconstructing the diff in parts. No model downloaded, no real inference, and C# consumer currently ignores alignment output. Keep timestamps experimental/shadow-only/human review.
8. Gates remain 5/9; no 6/9 PT-BR corpus with 3 pairs, rights, blind annotations and adjudication; no 7/9 holdout calibration; no 8/9 physical Intel i5/Xeon benchmark; no 9/9 human Holyrics acceptance.
