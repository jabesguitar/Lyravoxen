# Proposta P2-05B — backup portátil com mídia incorporada

**Estado:** proposta técnica registrada; aguarda aprovação explícita do usuário.  
**Peso proposto:** +2,50 pontos percentuais globais.  
**Crédito atual:** 0,00 p.p.  
**Dependência:** P2-05A (backup JSON com referências URI) concluído e validado.

## Objetivo

Complementar o backup JSON leve do P2-05A com um arquivo portátil que também carregue os bytes dos áudios locais. O P2-05A continua sendo um backup pequeno de metadados e referências URI; este pacote seria separado para migração entre aparelhos ou restauração quando as URIs antigas não forem acessíveis.

## Escopo proposto

- Arquivo ZIP versionado com manifesto, biblioteca JSON e arquivos de mídia.
- Manifesto associa cada URI de origem a um caminho interno, MIME type, tamanho e SHA-256.
- Deduplicação de mídia por hash para não armazenar duas vezes o mesmo áudio.
- Exportação por SAF e ContentResolver com streaming em blocos, sem carregar arquivos grandes inteiros na memória.
- Importação para diretório privado do app, com URIs locais novas e remapeamento dos SavedSong.audioUris.
- Validação de versão, IDs, tamanho, hash, quantidade de entradas e caminho seguro antes de alterar a biblioteca.
- Staging temporário e publicação atômica; falha ou cancelamento não pode deixar biblioteca parcialmente atualizada.
- Feedback de progresso, cancelamento, espaço insuficiente, URIs sem permissão e arquivos inválidos.

## Segurança e compatibilidade

- Rejeitar caminhos absolutos, segmentos '..', entradas duplicadas e arquivos fora do diretório esperado (zip-slip).
- Conferir hash e tamanho de cada mídia antes da publicação.
- Consultar espaço disponível antes da restauração e impor limites configuráveis compatíveis com aparelhos de entrada.
- Não usar APIs pagas, nuvem, serviços externos, root ou Shizuku.
- Preservar a única MediaSession/ExoPlayer Media3 existente.
- Não alterar o comportamento nem o formato URI-only do P2-05A.

## Testes de aceitação propostos

- Round-trip de biblioteca com uma e várias faixas, inclusive URI repetida/deduplicada.
- Metadados manuais, autor, intérprete, letras, cues, lead offset e pastas preservados.
- Hash errado, ZIP truncado, versão desconhecida, path traversal e IDs duplicados rejeitados sem mutação.
- URI de origem sem permissão reportada sem produzir backup parcial.
- Cancelamento durante exportação/importação sem deixar arquivos ou biblioteca em estado parcial.
- Restauração gera URIs locais reproduzíveis pelo Media3.
- Teste de espaço insuficiente e rollback de staging.

## Contabilidade

O peso de +2,50 p.p. é uma proposta para pacote funcional distinto do P2-05A; não altera o percentual global e não está aprovado até confirmação do usuário. Só poderá receber crédito após implementação, testes unitários/instrumentados integrais, APK e SHA-256 do mesmo commit. Se aprovado e validado, somado a P2-06 (+1,00) e P2-05A (+1,50), alcançaria +5,00 p.p. nesta conversa sem recontar P1-03/P1-04/P1-05 já aceitos.



## Fechamento CI #443 — 05/12/2026

- CI #443 / run 47533063797 / SHA ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab SUCCESS: 177 unitários + 76 instrumentados = 253/253, zero failures/errors/skipped.
- APK interno 17.732.048 bytes; SHA-256 27da09d6c30a7f0ed88edb824074cae27ad747df34cb500110cdfe7d97ba3fa9. APK artifact 15938154594; reports 15938955224.
- P2-05A +1,50 p.p. aprovado; P2-06 +1,00 p.p. aprovado. Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 para a meta mínima.
- P1-03/P1-04/P1-05 são históricos já creditados (#421/#435), não recontar.
- P2-05B continua proposta não aprovada, +2,50 p.p. propostos, 0,00 creditado. Só iniciar implementação após confirmação do usuário. Objetivo: ZIP portátil com manifesto, bytes de áudio, hash SHA-256, deduplicação, SAF, staging/rollback, validação zip-slip e remapeamento de URIs para armazenamento privado.
- Próximo comando: pedir confirmação para P2-05B; se autorizado, executar em dois lotes, sem APIs pagas/root/Shizuku, preservando Media3/MediaSession única, validar testes completos e APK do mesmo SHA.


## PROTOCOLO OBRIGATÓRIO DE EXECUÇÃO CONTÍNUA EM LOTES — 05/12/2026

**Objetivo:** impedir que uma CI ativa seja confundida com motivo para encerrar ou suspender o desenvolvimento. A meta é manter execução contínua, em lotes de dois pacotes relacionados, sem retrocesso e sem cancelar validações.

### Regra principal: CI ativa não significa parar
1. Ao iniciar/retomar, consultar HEAD real da branch, workflow ativo, jobs, etapas e artifacts. Não confiar apenas em registros históricos.
2. Se houver CI ativa com `cancel-in-progress: true`, NÃO enviar outro commit de código para a mesma branch até essa execução terminar. Isso evita cancelar a validação em andamento.
3. Enquanto a CI executa, continuar trabalhando na mesma conversa: analisar resultados anteriores, revisar arquivos adjacentes, preparar a implementação do próximo lote em rascunho isolado, preparar testes unitários/instrumentados, critérios de aceitação, comandos de validação e lista exata de arquivos. Não ficar repetindo consultas idênticas nem enviar mensagens de progresso sem conteúdo.
4. Preparar o próximo lote sem mover a branch ativa. Quando possível, manter patch/rascunho fora da referência da branch; não criar commit concorrente na branch ativa. Após a CI terminar, buscar novamente o HEAD e integrar o rascunho sobre o SHA efetivamente validado.
5. Assim que a CI concluir, ler conclusão e logs, baixar relatórios, contar testes e conferir APK/manifest/ABIs/tamanho/SHA. Se sucesso, creditar somente o pacote validado e enviar o próximo lote preparado. Se falha, identificar causa, corrigir sem retirar assertions nem reduzir cobertura e disparar nova CI; depois continuar o lote seguinte.
6. Não terminar o ciclo apenas porque uma CI começou, porque uma consulta retornou `in_progress`, ou porque um lote foi commitado. Continuar com trabalho independente e preparar o próximo envio. Se a execução ainda estiver ativa no fim do turno, deixar o próximo lote e sua matriz de testes documentados, com comando de retomada que ordene continuar automaticamente a partir do estado real.
7. Não alegar execução em background depois do encerramento do turno. A continuidade ocorre dentro de cada sessão ativa e é retomada pelo comando integral no chat seguinte.

### Pipeline de dois lotes
- **Lote A:** implementar pacote funcional e seus testes.
- **Gate A:** CI completa; auditar XMLs, APK e SHA do mesmo commit.
- **Enquanto Gate A executa:** preparar Lote B, incluindo testes e critérios, sem atualizar a branch que cancelaria A.
- **Lote B:** após Gate A concluir, integrar sobre o HEAD mais recente e enviar.
- **Gate B:** repetir validação integral; corrigir falhas e continuar.
- Em caso de falha de A, não descartar B: preservar o rascunho, ajustar dependências e continuar após a correção.
- Manter fila explícita: pronto para preparar / preparado aguardando CI / enviado / CI ativa / aprovado / falhou e corrigir.

### Protocolo de polling e economia de tempo
- Consultar a execução ativa e seus jobs em conjunto; evitar chamadas repetidas sem mudança.
- Enquanto o emulador/instrumentação executa, fazer revisão estática, preparar testes de regressão e auditar APIs/compatibilidade dos próximos arquivos.
- Fazer nova consulta quando houver tempo razoável para mudança de etapa ou quando o trabalho paralelo estiver pronto; não usar loops de consultas frenéticas.
- Ao terminar, verificar artifacts e relatórios antes de decidir o próximo envio.
- Se houver limitação real da ferramenta ou do tempo da sessão, registrar exatamente o bloqueio e deixar a retomada executável; nunca transformar uma espera técnica em encerramento voluntário.

### Regras de qualidade que não podem ser relaxadas
- Não remover testes, assertions, cenários de regressão nem validações para obter CI verde.
- Não creditar planejamento, documentação, commits, CI incompleta/cancelada ou APK de SHA diferente.
- Não inventar percentuais. Meta mínima de +5,00 pontos percentuais reais por conversa; contabilizar apenas pacotes completos e aprovados.
- Atualizar checkpoint, memória cronológica, métrica, roadmap, build index e comando integral após cada pacote importante.
- Não pedir ao usuário que repita dados já registrados. Solicitar confirmação somente para decisões realmente pendentes ou irreversíveis.
- Não alterar `main`, não fazer merge e trabalhar somente em `feature/android-foundation`.
- Preservar Kotlin, Jetpack Compose, Material 3, JDK 17, minSdk 23, Media3/MediaSession única, compatibilidade com aparelhos modestos, APIs gratuitas/local-first, sem root ou Shizuku.
- Não fazer alterações que possam parar a reprodução ou limpar `localAudioUris` enquanto a decisão sobre separar fila global e áudio por música estiver pendente.

### Próxima fila já definida
1. P2-05B: proposta de backup portátil ZIP com mídia real, ainda aguardando aprovação explícita. Não implementar antes de aprovada.
2. Enquanto a aprovação não chega, preparar a matriz de aceitação de P2-05B sem alterar código: round-trip de uma/múltiplas faixas, deduplicação por SHA-256, URI sem permissão, ZIP truncado, hash incorreto, zip-slip, caminhos absolutos, entradas duplicadas, versão desconhecida, IDs duplicados, cancelamento durante export/import, falta de espaço, rollback, remapeamento para URI privada e reprodução Media3.
3. Após autorização, executar exportação/streaming (Lote A) e restauração/transação (Lote B), cada um com testes unitários e instrumentados. Durante a CI do Lote A, preparar a restauração em rascunho; não enviar código até o gate A terminar.
4. Se P2-05B não for aprovado, não ficar parado: selecionar o próximo pacote Android já autorizado no roadmap, preparar seus dois lotes e executar sem ultrapassar decisões pendentes.

### Instrução direta ao próximo chat
Não responder apenas com diagnóstico, planejamento ou pedido para o usuário repetir o comando. Começar verificando GitHub e Actions; continuar a execução em lotes. CI ativa = preparar próximo lote e testes, aguardar conclusão, auditar, então enviar o próximo commit. Nunca cancelar uma CI verde-em-potencial por push concorrente. Manter progresso real e deixar novo comando integral no final.


## Matriz de aceitação detalhada — preparação sem autorização de implementação

O formato atual de P2-05A permanece JSON v1 URI-only. P2-05B deve ser um artefato separado ZIP v1 e não pode mudar o comportamento do backup JSON existente.

### Lote A — exportação/streaming

| ID | Cenário | Resultado obrigatório |
|---|---|---|
| EXP-ROUNDTRIP-01 | Uma música com um áudio | manifesto e bytes conferem; metadados/cues preservados |
| EXP-ROUNDTRIP-02 | Várias músicas e áudios | todas as relações SavedSong-audio preservadas |
| EXP-DEDUP-01 | Duas músicas referenciam bytes idênticos | uma entrada física por SHA-256; múltiplas referências no manifesto |
| EXP-URI-01 | URI sem grant persistente ou revogada | falha explícita antes de publicar backup parcial |
| EXP-URI-02 | ContentResolver retorna null/IOException | abortar, limpar staging e informar item |
| EXP-STREAM-01 | Áudio grande | copiar em blocos limitados; memória não cresce com tamanho total |
| EXP-CANCEL-01 | Cancelamento entre faixas/durante streaming | fechar streams, limpar temporários e não declarar sucesso |
| EXP-SPACE-01 | Espaço temporário insuficiente | abortar com mensagem clara e sem corromper biblioteca |
| EXP-SAF-01 | Usuário cancela CreateDocument | nenhuma gravação/estado de biblioteca |
| EXP-SAF-02 | Provider falha no meio da escrita | tentar excluir documento parcial e reportar falha |
| EXP-META-01 | Autor, intérprete, título, letras, cues, leadOffset e pasta | preservar valores exatos, sem substituir por título do arquivo |

### Lote B — importação/transação

| ID | Cenário | Resultado obrigatório |
|---|---|---|
| IMP-ROUNDTRIP-01 | ZIP válido exportado pelo app | mídia restaurada em URI privada nova e tocável |
| IMP-HASH-01 | SHA-256 divergente | rejeitar antes de alterar catálogo |
| IMP-SIZE-01 | tamanho declarado diferente do real | rejeitar e limpar staging |
| IMP-TRUNC-01 | ZIP truncado/central directory ausente | rejeitar e preservar catálogo/arquivos existentes |
| IMP-VERSION-01 | schema/versão desconhecida | rejeitar sem mutação |
| IMP-ZIPSLIP-01 | caminhos ../, absolutos, barra invertida ou NUL | rejeitar; nenhum arquivo sai do staging |
| IMP-DUP-01 | entradas ZIP duplicadas, manifesto duplicado ou IDs duplicados | rejeitar arquivo inteiro |
| IMP-UNKNOWN-01 | entradas não listadas no manifesto | rejeitar arquivo inteiro |
| IMP-BOMB-01 | excesso de entradas, bytes expandidos ou tamanho por arquivo | interromper dentro de limites configurados |
| IMP-CANCEL-01 | cancelamento durante extração/cópia | limpar staging e não publicar catálogo parcial |
| IMP-SPACE-01 | armazenamento cheio durante staging/finalização | rollback; biblioteca anterior permanece byte a byte |
| IMP-ROLLBACK-01 | falha no commit/readback do catálogo | restaurar JSON anterior e remover mídia nova publicada |
| IMP-URI-01 | várias referências para o mesmo hash | remapear todas para uma URI privada deduplicada |
| IMP-MEDIA3-01 | reproduzir áudio restaurado | Media3 existente abre URI nova sem criar outro player/MediaSession |
| IMP-QUEUE-01 | fila atual está tocando durante importação | não parar player, não limpar localAudioUris nem alterar fila global |

### Regras de implementação e limites

- SavedSong.audioUris é uma lista serializada por AudioQueueStore, separada por newline; usar AudioQueueStore.decode/encode em vez de split improvisado.
- ZIP deve usar nomes internos gerados pelo app a partir de SHA-256, não nomes de arquivo externos fornecidos pelo usuário.
- Manifesto pode ser gravado como última entrada lógica depois que hashes/tamanhos forem conhecidos; import deve aceitar somente o formato e conjunto de entradas declarados.
- Limitar tamanho do manifesto, número de entradas, tamanho por mídia e bytes expandidos totais; não confiar apenas no tamanho comprimido do ZIP.
- Importar primeiro para staging privado; validar manifesto, tamanhos e hashes; só depois mover mídia e efetuar commit/readback do catálogo sob o mesmo Mutex do store. Se falhar, restaurar JSON anterior e remover arquivos novos.
- Não substituir áudio que já existe, não apagar mídia de origem e não alterar o estado do player. Deduplicação deve usar hash do conteúdo, não título/URI.
- Preservar P2-05A JSON v1 URI-only sem alterações incompatíveis.

**Status:** matriz preparada; P2-05B continua aguardando aprovação explícita. Nenhuma implementação foi iniciada e crédito permanece 0,00 p.p.


## Estrutura de implementação sugerida após autorização explícita

### Lote A — codec e exportação (streaming)
- Novo núcleo puro: LibraryMediaArchiveCodec.kt para schema/version, manifest, relações song-id/hash/path/MIME/size e validação de nomes internos.
- Exporter: LibraryMediaArchiveExporter.kt com ContentResolver, ZipOutputStream, MessageDigest SHA-256 incremental e buffer limitado (64 KiB como ponto de partida a validar); sem ByteArray de áudio inteiro.
- Entrada de mídia baseada em hash: media/<sha256>.bin; deduplicar pelo conteúdo, nunca por nome/título/URI.
- Manifesto pode ser a última entrada lógica para registrar hashes/tamanhos conhecidos após o streaming. Validar todos os URIs antes de declarar sucesso.
- SAF CreateDocument com feedback de progresso/cancelamento e limpeza do destino parcial quando o provider permitir.
- Testes puros para manifest/schema, deduplicação, IDs, path canonicalization e hash; testes instrumentados com ContentResolver/SAF e streams que falham/cancelam.

### Lote B — importação e publicação transacional
- Importer: LibraryMediaArchiveImporter.kt com ZipInputStream, limite de manifesto/contagem/bytes expandidos, rejeição de entradas duplicadas/desconhecidas e caminhos perigosos.
- Extrair somente para staging privado do app; calcular hash/tamanho durante a escrita; nunca confiar no nome ou tamanho declarado sem conferir bytes reais.
- Validar manifesto e conjunto exato de entradas antes de mover qualquer arquivo para o diretório definitivo.
- AndroidLibraryStore recebe operação transacional sob o Mutex existente: capturar JSON bruto anterior, mesclar por ID/timestamp, mover mídias verificadas, commit e readback estrito; em falha, restaurar JSON anterior e remover arquivos novos publicados.
- Remapear todas as referências de áudio pelo AudioQueueStore.decode/encode; o formato é newline-delimited e não deve ser dividido manualmente.
- Gerar URI privada persistente para cada hash restaurado; preservar metadados e ordem de áudio; Media3 existente deve abrir as URIs sem criar Player/MediaSession adicionais.
- Testes instrumentados de rollback, armazenamento cheio, cancelamento, reinício após staging, readback, deduplicação de URIs e reprodução Media3.

**Não alterar antes da autorização:** nenhuma dessas classes foi criada; este trecho é plano técnico. A fila global atual e localAudioUris permanecem intocados durante backup/restauração de SavedSong.
