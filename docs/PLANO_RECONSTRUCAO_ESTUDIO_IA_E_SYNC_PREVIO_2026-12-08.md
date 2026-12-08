> Protocolo obrigatório: leia [AGENTS.md](../AGENTS.md), [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md) e [WINDOWS_LAYOUT_RELEASE_POLICY.md](WINDOWS_LAYOUT_RELEASE_POLICY.md). Registre antes de implementar; não altere `main`, não faça merge e preserve cada layout.

# Plano funcional — Estúdio IA e sincronismo prévio
**Data:** 08/12/2026 · **Escopo:** Windows Principal e Equipe · **Estado:** pré-registro, sem implementação neste documento · **Score:** 92/100, inalterado.

## 1. Pedido confirmado
O usuário reporta:
- Pesquisa abre Google em navegador embutido; quer chat de IA dentro do Lyravoxen, com conversa/histórico, perguntas e respostas, envio/gravação de áudio, transcrição PT-BR e resposta textual/voz.
- A conversa também deve aceitar pedidos de geração de imagens e vídeos, com resultado real e ligado à conversa/projeto.
- Imagens não oferece fluxo de pesquisa/geração; a captura mostra ComfyUI recusando conexão em 127.0.0.1:8188. Vídeos não demonstra pipeline funcional.
- Projetos não explica sua finalidade e aparece vazio; deve agrupar conversas, tarefas, entradas, saídas e logs, com persistência e retomada.
- Motores lista nomes, mas não comprova instalação, compatibilidade, health check ou execução.
- Atualizações precisa explicar versão, licença, requisitos, hash, download, instalação, teste e rollback; hash ausente/inválido deve continuar bloqueando ativação.
- Botão IA no Ao Vivo encaminha para Atualizações; deve abrir a conversa/área correta.
- Cabeçalho “Estúdio de Inteligência” e seletor Híbrido/Local/Online/Offline devem ficar compactos no topo, liberando a maior área possível para chat, imagens e vídeos.
- Pedidos apresenta tremulação vertical (não rolagem normal); precisa diagnóstico reproduzível.
- Sincronismo prévio associou letra e gravação de canções diferentes. Deve identificar a versão correta, validar letra contra o áudio e gerar cues antes da projeção, iniciando quando a mídia entra por Ao Vivo, Próxima Música ou Pedidos.
- Projeção desejada: 3 linhas por padrão, configurável (incluindo 3, 4 ou mais), avanço do próximo grupo com aproximadamente 1 segundo de antecedência.
- Preservar o que já funciona e não solicitado. Não reintroduzir layout antigo nem substituir XAMLs.

## 2. Evidências das capturas (não são diagnóstico definitivo)
- Pesquisa: Google e barra de URL/controles de navegador ocupam a área central.
- Imagens: prompt existe, mas ComfyUI não respondeu em 127.0.0.1:8188.
- Vídeos: prompt sem geração/prévia comprovada.
- Projetos: histórico vazio e sem tarefas persistidas.
- Motores: lista Qwen3-ASR/ForcedAligner, mVocalToolkit, UltraStarKaraokeMaker, UFPAalign/FalaBrasil, Singhouse/lyricsync, Turbo Lyrics, sherpa-onnx, MOSS-Music, Chromaprint/AcoustID, MelBand-RoFormer e ComfyUI; nomes não provam disponibilidade.
- Atualizações: 19 tecnologias; snapshot selecionado informa SHA-256 ausente e download automático bloqueado. Preservar bloqueio de segurança.
- Ao Vivo: botão IA com destino inadequado.
- Pedidos: tremulação relatada; causa ainda não identificada.

## 3. Experiência desejada do Estúdio IA
**Estrutura:** cabeçalho compacto no topo com título, modo e status; navegação compacta; workspace central amplo, sem navegador Google como tela inicial. Pesquisa na internet deve ser ferramenta acionada pela IA e apresentar fontes dentro da conversa.

**Chat multimodal:** histórico de mensagens; caixa ampla; anexos; gravar/enviar áudio; transcrever PT-BR; permitir revisar transcrição; resposta textual e opção de voz; estados de processamento, erro, cancelamento e repetição. Geração de imagem/vídeo deve poder ser solicitada na conversa e associar saída ao projeto. Modos local/online/offline/híbrido devem indicar o motor real e dependência de internet. Não exigir serviço pago ou chave paga escondida; nunca alegar processamento local quando remoto, nem simular resposta quando runtime indisponível.

**Imagens:** separar pesquisa de imagens existentes de geração; prompt, gerar, prévia, variações, cancelar, repetir, salvar/exportar; motor/modelo, resolução, requisitos, progresso e erro. ComfyUI só fica “pronto” após health check, endpoint, workflow/modelo e geração de teste. Não presumir localhost:8188.

**Vídeos:** prompt, referências, motor, parâmetros suportados, fila/progresso, prévia, exportação e histórico. Não listar motor como disponível sem runtime/modelo verificados.

**Projetos:** explicar que agrupa conversas, prompts, mídias, tarefas, resultados e logs. Criar/abrir/renomear/arquivar; estados queued/running/completed/failed/cancelled; retomar/repetir; persistência local após reiniciar. Não commitar áudio/letras protegidas no GitHub.

**Motores:** para cada motor mostrar finalidade, versão, origem/licença, compatibilidade CPU/GPU/VRAM/RAM, pesos, runtime, capabilities, health check, status e erro. Estados: não verificado, disponível para instalar, baixando, instalado, pronto, em execução, incompatível, indisponível, erro. Distinguir motor, modelo/pesos, runtime, backend e serviço remoto.

**Atualizações:** versão atual/alvo, changelog, origem, licença, requisitos, tamanho, SHA-256/assinatura, download, validação, instalação, teste pós-instalação e rollback. Snapshot não é automaticamente release instalável; hash/assinatura ausente ou inválida bloqueia ativação automática.

## 4. Sincronismo prévio — arquitetura e regras
**Entradas comuns:** Ao Vivo/carregar YouTube ou arquivo; Próxima Música/preparar; Pedidos/receber e preparar. Um orquestrador assíncrono comum deve deduplicar por identidade da mídia, usar cache, permitir cancelamento e manter reprodução sem bloqueio. Cues salvas para VideoId exato têm precedência.

**Identidade e letra:** fingerprint da gravação; título/intérprete são metadados auxiliares, nunca prova suficiente. Buscar candidatos em fontes permitidas; comparar transcrição, ordem, frases, refrões, repetições e versão. ASR adequado a canto/PT-BR e forced alignment temporal; WhisperX isolado não é reconhecedor de canto infalível. Registrar fonte, versão de referência, modelo, confiança e evidência por frase. Não aceitar correspondência apenas por título, BPM, harmonia, melodia ou similaridade textual.

**Playback instrumental:** não contém fonemas cantados; não é possível extrair diretamente dele palavras por ASR vocal. Identificar a canção/arranjo, localizar uma gravação cantada correspondente, transcrever e alinhar a voz nessa referência e transferir os tempos para o playback por correspondência acústica/estrutural e batidas. Se versão/arranjo/andamento divergirem, reduzir confiança e não aplicar cues automaticamente. Sem referência cantada confiável, sinalizar “aguardando validação”; nunca inventar tempos.

**Timeline/projeção:** cues com início/fim, confiança e origem; padrão de 3 linhas, configuração 1–10; pré-aviso de aproximadamente 1 s configurável e validado para não avançar cedo. Ambiguidade, letra conflitante, baixa confiança, versão diferente ou timeline inválida impedem aplicação automática. Falha de pré-análise não interrompe player.

**Proteções:** não sobrescrever sincronização salva; não projetar letra de outra música; não alterar ficha original, biblioteca, histórico ou pedido; manter logs locais sem áudio/letra protegida.

## 5. Tremulação de Pedidos
Reproduzir no build atual e registrar resolução/DPI/tamanho/quantidade de pedidos/posição do scroll. Inspecionar eventos de layout/size/scroll, Dispatcher/timers, atualizações periódicas, foco automático, animações, bindings e mudanças repetidas de altura. Determinar causa antes de corrigir. Criar regressão que garanta estabilidade de altura/posição durante atualizações sem mudança de conteúdo. Alterar somente o menor escopo necessário.

## 6. Lotes propostos
- **IA-0:** auditoria de views, navegação, serviços, runtimes, persistência e destino do botão IA.
- **IA-1:** chat inicial, cabeçalho compacto, modos, áudio/transcrição e roteamento.
- **IA-2:** imagens/vídeos/projetos, health check real, fila e persistência.
- **IA-3:** motores/atualizações com status, licenças, hash, instalação segura e rollback.
- **SYNC-0:** mapear fluxo atual das três entradas até áudio, identificação, letra, ASR, alinhamento, timeline e projeção; localizar associação errada.
- **SYNC-1:** fingerprint, escolha de versão, comparação letra/transcrição e rejeição de falsos positivos.
- **SYNC-2:** alinhamento de canto e transferência validada para playback instrumental.
- **SYNC-3:** orquestração prévia assíncrona comum nos três pontos de entrada.
- **SYNC-4:** 3 linhas, ajuste 1–10, pré-aviso 1 s e testes reais.
- **PED-0:** reproduzir e corrigir tremulação com regressão.
- **B2:** 3 gravações cantadas PT-BR autorizadas, 2 execuções por faixa, 2 anotações humanas independentes e adjudicação.
- **Aceite físico:** PC Windows, Ao Vivo, Próxima, Pedidos, projeção e Holyrics reais.

## 7. Proteções
Somente `feature/ai-sync-original-left` e `feature/ai-sync-equipe-right`. Não alterar `main`, não fazer merge, não tocar Android/APK/DeX. Preservar geometrias Principal (navegação esquerda) e Equipe (direita); mudanças visuais limitadas ao workspace IA expressamente solicitado. Alterações em Ao Vivo/Próxima/Pedidos somente para integração mínima do sync e correção comprovada da tremulação. Portar seletivamente e revisar cada diff. Atualizar Ajuda e testes. Não enviar áudio/letras protegidas ao GitHub.

## 8. Aceite objetivo
- Pesquisa abre chat real, não Google embutido.
- Áudio é transcrito e resposta funciona; indisponibilidade é explícita.
- Imagens/vídeos são gerados de verdade ou a limitação é explicada.
- Projetos persistem/retomam.
- Motores têm health/status real; atualização verifica integridade.
- Botão IA abre conversa correta.
- Pedidos não treme.
- Canção/versão é identificada e letra divergente rejeitada.
- Playback instrumental usa referência cantada compatível e transferência validada.
- Pré-análise inicia nas três entradas e cues seguras ficam prontas.
- Projeção de 3 linhas/pré-aviso de 1 s passa em reprodução real.
- CI e artefatos das duas variantes aprovados; B2 e aceite físico separados.

## 9. Estado inicial verificado
- Principal #2996/run 48087894135 SUCCESS, SHA `dd2412780f4f813c9d511c7ce34844ceb496a000`.
- Equipe #2998/run 48089131301 SUCCESS, SHA `36ce1a22a0532e1944239c4afc31b1ba969c0edb`.
- Ambos os runs concluíram `cloud-worker-tests` e `build`; Windows x64, portable e installer foram encontrados para ambas as variantes.
- CI comprova compilação/testes automatizados, não aceite real do chat, geração, sincronismo acústico, tremulação ou Holyrics.
- Score permanece 92/100. Os 6 pontos B2 e 2 pontos de aceite físico continuam pendentes.
- Próxima ação: auditoria IA-0/SYNC-0/PED-0 nas duas branches; identificar arquivos/contratos e causa real antes de implementar. Nenhum código alterado por este pré-registro.


## Auditoria técnica inicial — código e tecnologias (08/12/2026)

### Código atual — fatos confirmados na branch Principal (#2996)
- `MainWindow.AiStudioWorkspace.cs`: `BuildResearchPanel()` cria WebView2 e transforma texto em URL `https://www.google.com/search?q=...`; não é chat/modelo conversacional.
- `BuildProjectsPanel()` é apenas um StackPanel com texto fixo dizendo que não há tarefas persistidas; nenhum CRUD/armazenamento de projetos nessa tela.
- `BuildGenerationPanel()` faz health check do ComfyUI, lista checkpoint e envia `/prompt` para imagem ou Wan vídeo; exibe prompt_id, mas não consulta histórico/resultado para trazer a mídia à UI. `ComfyUiLocalService` usa endpoint fixo loopback 127.0.0.1:8188.
- `BuildEnginePanel()` mostra perfil de hardware, catálogo de candidatos e botão de health check mVocalToolkit; catálogo não é prova de instalação/execução.
- `BuildUpdatesPanel()` faz catálogo e download para staging, bloqueando artefato sem SHA-256; mantém corretamente o estado “sem ativar”. Não confundir download validado com runtime ativado.
- `OpenAiQuickPanel_Click` chama `OpenAiStudioWorkspace()`. Na segunda abertura, o método apenas seleciona `AiWorkspaceTab` e retorna, sem trocar o painel interno. Portanto reabre o último painel selecionado (por exemplo, Atualizações); a primeira abertura inicia em “music”. Isso explica o destino incorreto observado e deve ser corrigido por roteamento explícito para a conversa.
- O cabeçalho atual tem título, subtítulo, seletor de modo e mensagem de status em linhas próprias; a navegação interna ocupa coluna fixa de 190 px. É possível compactar cabeçalho e navegação para liberar workspace, sem mexer nas geometrias externas das duas variantes.

### Código atual — fatos confirmados no sincronismo
- `AiPreparationCoordinator.WorkerLoopAsync` verifica biblioteca local, cache, perfis salvos e chama `LyricsPreviewService.CheckAsync/CheckOnlineAsync`. Não executa nessa cadeia a transcrição da voz cantada nem forced alignment.
- `PrepareLocalAudioAsync` calcula fingerprint local, procura perfis pela composição e compara assinatura/arranjo. Perfil semelhante sem identidade exata fica NeedsReview; não cria automaticamente uma nova sincronização validada.
- `MainWindow.AiPreparationIntegration.cs` consulta perfis locais e aplica apenas perfil Validated exato, preservando cues já salvas. É um mecanismo de recuperação/aplicação, não o pipeline completo de descoberta e alinhamento de nova gravação.
- `MVocalToolkitClient.cs` tem CheckAsync, AlignAsync e GetJobAsync; não expõe endpoint de transcrição. Não há referência a MVocalToolkitClient em `MainWindow.AiSyncProfiles.cs` nem na integração principal. O adaptador está presente, mas não integrado ao orquestrador automático.
- `WhisperXForcedAlignmentClient.AlignAsync` existe como worker local opcional, exige Python/modelo já configurados e retorna resultado para revisão. `MainWindow.AiSyncProfiles.cs` usa WhisperX em fluxo de perfil/revisão, com aprovação humana; não comprova pré-sincronização autônoma na chegada do link.
- `LyricsPreviewService.IsSafeAutomaticMatch` exige sincronização, identidade de origem exata, artista compatível, score/margem e cues. A proteção contra aplicar letra ambígua existe, mas o mecanismo atual não demonstrou identificar e alinhar a nova versão cantada que o usuário enviou.

### Pedidos — hipótese principal a reproduzir
- `AiPreparation_StatusChanged` chama `RefreshRequestsWindow()` em cada evento de prioridade Request.
- `RefreshRequestsWindow()` agenda `RebuildRequestsWindowContent()`, limpa/recria todos os cartões, restaura VerticalOffset e tenta devolver foco ao controle anterior.
- Existem muitos outros caminhos que chamam refresh (45 ocorrências no arquivo analisado). A reconstrução completa repetida, combinada com restauração de scroll/foco, é o primeiro suspeito técnico da tremulação. Ainda requer reprodução controlada e teste; não registrar como causa definitiva antes da confirmação.

### Paridade entre variantes
- Arquivos compartilhados idênticos entre os SHAs de código Principal/Equipe: `MainWindow.AiPreparationIntegration.cs`, `Services/AiPreparationCoordinator.cs`, `Services/MVocalToolkitClient.cs`, `Services/WhisperXForcedAlignmentClient.cs`, `MainWindow.AiSyncProfiles.cs`.
- Arquivos que diferem e exigem portagem seletiva/revisão separada: `MainWindow.AiStudioWorkspace.cs`, `MainWindow.xaml`, `MainWindow.Requests.cs`, `MainWindow.NextLyrics.cs`. Não copiar XAML de uma variante para outra.

### Pesquisa externa de tecnologia — avaliação inicial, não decisão de dependência
- mVocalToolkit (MIT no toolkit; motores/modelos têm licenças próprias): API local inclui transcrição, alinhamento SOFA/HubertFA/TIFA, separação vocal, refinamento e jobs/progresso/cancelamento. É candidato para unificar backend, mas a integração atual do Lyravoxen cobre somente health/alinhamento/status e precisa de extensão; verificar catálogo/modelos realmente disponíveis em português.
- TIFA: código MIT, mas os pesos publicados aplicam CC BY-NC-SA 4.0 e os modelos públicos listados cobrem chinês, inglês, japonês e cantonês — não português. Não adotar seus pesos para PT-BR nem distribuir sem resolver licença/idioma.
- MOSS-Music: modelo Apache 2.0 com transcrição de letras e compreensão musical; o quickstart pede MOSS-Music 8B e serving SGLang/CUDA. Candidato de segunda opinião em computador/servidor com GPU, não runtime padrão para o PC antigo do usuário.
- Singhouse: biblioteca `lyricsync` CTC Fusion usa quatro modelos/ensemble e publica benchmark de 41 ms mediano e 95,5% dentro de 0,2 s em 20 faixas Jamendo; app Singhouse é AGPL-3.0, biblioteca lyricsync indicada separadamente sob MIT. Investigar somente a biblioteca MIT, suas dependências/pesos e desempenho PT-BR; não incorporar o app AGPL.
- ELYSY (MIT) demonstra pipeline local Demucs + WhisperX + editor e modo manual; é referência de fluxo, não prova de ASR de canto perfeito em português.
- Chromaprint/AcoustID identifica áudio idêntico ou quase idêntico; útil para fingerprint/identidade, mas não resolve sozinho versões ou arranjos diferentes.
- Limite do alinhamento: playback instrumental não contém fonemas; qualquer pipeline que prometa transcrever diretamente a letra do instrumental está errado. É necessário obter uma referência cantada compatível, alinhar nela e transferir os tempos ao playback com comparação de estrutura/andamento e validação.

### Hardware observado na captura
- Diagnóstico mostrado: Intel64 Family 6 Model 58, 4 processadores lógicos, cerca de 7,9 GB de memória disponível, AVX sim, AVX2 não, FMA não.
- Esse perfil limita modelos grandes e geração local de vídeo/imagens. Não prometer MOSS-Music 8B ou Wan 2.1 como execução local viável nesse computador. O app deve detectar incompatibilidade e oferecer runtime em outro computador/servidor do próprio usuário, ou declarar a função indisponível; não depender de API paga escondida.

### Conclusão da auditoria inicial
- Pesquisa e Projetos são comprovadamente incompletos; Imagens/Vídeos têm enqueue local sem recuperação integrada do resultado; botão IA reabre o último painel; o pipeline automático de sincronismo não está conectado à cadeia ASR+alinhamento de canto; tremulação tem um suspeito claro, ainda não reproduzido.
- Nenhum código de produto foi alterado nesta auditoria. Próximo lote: corrigir o roteamento e redesenhar/implementar chat real após decidir runtime conversacional compatível; em paralelo, mapear o caminho de mídia e integrar transcrição/alinhamento vocal em uma orquestração com validação. PED-0 deve começar com reprodução e instrumentação.


## 10. Expansão exigida em 08/12/2026 — IA cooperativa e controle dos intervalos instrumentais

O usuário esclareceu que não quer novas recomendações isoladas: quer **integração real** das tecnologias em agentes cooperativos. O orquestrador deve coordenar discovery, identidade da gravação, referência cantada, separação vocal, ASR de canto, conferência de letra, múltiplos alinhadores, transferência para playback, detecção de intervalos e timeline de projeção. Cada etapa retorna evidência estruturada, confiança, versão do motor e timestamps. Um árbitro compara resultados e rejeita conflito; LLM explica/planeja, mas não substitui evidência acústica.

### 10.1 Grafo cooperativo de sincronismo
1. Intake: normalizar URL/arquivo/VideoId e coletar título, artista, canal, descrição, versão/cover/remix/live.
2. Discovery: pesquisar gravações cantadas candidatas, inclusive cover indicado por metadados; rankear por título/artista/duração/estrutura e fonte.
3. Identity: fingerprint/Chromaprint e assinatura acústica. Near-match não prova mesmo arranjo.
4. Separation: extrair stem vocal (Demucs/MelBand-RoFormer) e medir qualidade.
5. Singing ASR: Qwen3-ASR 1.7B/0.6B como candidato PT-BR, com mVocalToolkit/HeartTranscriptor ou outro modelo como segunda opinião quando disponível.
6. Lyric verifier: comparar letra candidata com transcrição de canto em ordem, frases, repetições e seções.
7. Aligners: ensemble independente (Qwen3 ForcedAligner, Turbo Lyrics/wav2vec2 PT, lyricsync CTC Fusion, mVocalToolkit SOFA/HubertFA quando licenças/modelos/idioma permitirem). Conciliar somente quando resultados concordarem dentro de tolerâncias calibradas.
8. Arrangement transfer: playback instrumental exige referência cantada da mesma versão/arranjo; transferir cues por anchors, beat/estrutura e mapa temporal piecewise/DTW; recusar se mudanças estruturais/tempo divergirem.
9. Vocal interval segmenter: classificar vocal ativo, instrumental, silêncio, fala, backing vocals/transição. Usar stem vocal + ASR/CTC + energia e modelos de segmentação como evidência; não confundir detector de fala com detector de canto.
10. Arbiter: pontuar identidade, letra, qualidade do stem, alinhamento, transferência e intervalos; estados READY/REVIEW/REJECTED. Não projetar letra de baixa confiança.
11. Projection package: timeline de palavras/frases, intervalos, mídias de fundo, cues de 3 linhas, pré-aviso 1 s e overrides manuais.

Jobs correlacionados e idempotentes devem iniciar automaticamente por Ao Vivo, Próxima Música e Pedidos; retomar/cancelar/repriorizar sem interromper player. Persistir evidências e logs locais; sem áudio/letras protegidas no GitHub.

### 10.2 Intervalos instrumentais — requisito do usuário
Criar configuração por música/playlist para três modos:
- **Ocultar letras:** remover texto da tela durante instrumental e retornar no próximo trecho cantado.
- **Manter fundo:** retirar texto e manter o fundo atual da projeção.
- **Mídia de intervalo:** exibir imagem fixa, galeria, animação ou vídeo escolhido pelo usuário e retornar à letra quando a voz entrar.

A timeline deve guardar vocal_start/end, instrumental_start/end, silence/speech/transition, confiança, fonte e mídia vinculada. Permitir selecionar mídia global, por música ou intervalo; editar pontos/fades; pré-carregar antes da reprodução; hotkeys para forçar letra/fundo/mídia e retomar automático. Histerese evita piscar em backing vocals/respirações. Retorno de letra com antecipação aproximada de 1 s antes do primeiro ataque vocal confirmado. Se classificação incerta, manter fundo e não exibir mídia indevida. Não alterar texto original da letra.

### 10.3 Chat multimodal cooperativo
Chat é interface principal. Um Assistant Orchestrator em PT-BR chama ferramentas especializadas: pesquisa web profunda e citada, leitura de documentos, áudio/transcrição, geração de imagem, geração de vídeo e projetos. Serviços executam e retornam artefatos; só anunciar sucesso depois de arquivo final recuperado e verificado. Projetos persistem mensagens, anexos, jobs, modelos, outputs e logs. Modo local/remoto é explícito; nenhum serviço pago obrigatório ou chave escondida.

ComfyUI deve completar o ciclo oficial: POST /prompt, progresso WebSocket /ws, GET /history/{prompt_id}, GET /view para recuperar imagem/vídeo. Prompt_id isolado não é resultado.

### 10.4 Pesquisa adicional desta rodada
- Qwen3-ASR oficial declara canto/música com BGM e português entre idiomas suportados; resultados de canto publicados para M4Singer/MIR-1k/Opencpop/Popcs. Qwen3-ForcedAligner declara texto-fala em português; benchmark publicado de alinhamento é fala, não valida canto automaticamente.
- AutoKaraoke combina Qwen3-ASR, Qwen3-ForcedAligner, MMS como segunda opinião e envelope vocal; referência de arquitetura, mas GPL-3.0 exige avaliação antes de reutilizar código.
- Turbo Lyrics usa faster-whisper + wav2vec2 e modelos XLSR para português; candidato para CPU e segunda opinião.
- inaVAMOS gera segmentação speech/music/other a cada 20 ms, útil como detector auxiliar; não é isoladamente detector confiável de canto vs instrumental. inaSpeechSegmenter rotula canto como música e não deve comandar sozinho os intervalos.
- Demucs gera stems vocais e instrumentais; avaliar modelo, qualidade e licença de pesos separadamente.
- LangGraph pode orquestrar grafo com estado, execução durável, streaming e human-in-loop; manter desktop .NET e workers Python isolados via contratos tipados é opção de baixo risco.
- ComfyUI oficial: /prompt → /ws → /history/{id} → /view.
- OpenWOP/MCP/A2A são protocolos candidatos; adotar apenas se interoperabilidade justificar complexidade.

### 10.5 Testes de aceite novos
- Agentes mostram no job a sequência, outputs, confidence, versões e razão de rejeição.
- Mesmo job correlacionado inicia automaticamente pelas três entradas.
- Teste negativo link da música A + letra da música B deve ser REJECTED.
- Playback e referência vocal do mesmo arranjo transfere cues; arranjo diferente é rejeitado.
- Modos ocultar/manter fundo/mídia funcionam em instrumental e retomam letra ~1 s antes do canto.
- Cobrir intro, solo, mudança de BPM, refrão repetido, backing vocals, fala e final instrumental.
- Chat executa pesquisa profunda, transcrição, geração real de imagem/vídeo e guarda resultados no projeto.

Não houve implementação de código nesta atualização documental. Score oficial permanece 92/100.


## 10. Expansão exigida em 08/12/2026 — IA cooperativa e controle dos intervalos instrumentais

O usuário esclareceu que não quer novas recomendações isoladas: quer **integração real** das tecnologias em agentes cooperativos. O orquestrador deve coordenar discovery, identidade da gravação, referência cantada, separação vocal, ASR de canto, conferência de letra, múltiplos alinhadores, transferência para playback, detecção de intervalos e timeline de projeção. Cada etapa retorna evidência estruturada, confiança, versão do motor e timestamps. Um árbitro compara resultados e rejeita conflito; LLM explica/planeja, mas não substitui evidência acústica.

### 10.1 Grafo cooperativo de sincronismo
1. Intake: normalizar URL/arquivo/VideoId e coletar título, artista, canal, descrição, versão/cover/remix/live.
2. Discovery: pesquisar gravações cantadas candidatas, inclusive cover indicado por metadados; rankear por título/artista/duração/estrutura e fonte.
3. Identity: fingerprint/Chromaprint e assinatura acústica. Near-match não prova mesmo arranjo.
4. Separation: extrair stem vocal (Demucs/MelBand-RoFormer) e medir qualidade.
5. Singing ASR: Qwen3-ASR 1.7B/0.6B como candidato PT-BR, com mVocalToolkit/HeartTranscriptor ou outro modelo como segunda opinião quando disponível.
6. Lyric verifier: comparar letra candidata com transcrição de canto em ordem, frases, repetições e seções.
7. Aligners: ensemble independente (Qwen3 ForcedAligner, Turbo Lyrics/wav2vec2 PT, lyricsync CTC Fusion, mVocalToolkit SOFA/HubertFA quando licenças/modelos/idioma permitirem). Conciliar somente quando resultados concordarem dentro de tolerâncias calibradas.
8. Arrangement transfer: playback instrumental exige referência cantada da mesma versão/arranjo; transferir cues por anchors, beat/estrutura e mapa temporal piecewise/DTW; recusar se mudanças estruturais/tempo divergirem.
9. Vocal interval segmenter: classificar vocal ativo, instrumental, silêncio, fala, backing vocals/transição. Usar stem vocal + ASR/CTC + energia e modelos de segmentação como evidência; não confundir detector de fala com detector de canto.
10. Arbiter: pontuar identidade, letra, qualidade do stem, alinhamento, transferência e intervalos; estados READY/REVIEW/REJECTED. Não projetar letra de baixa confiança.
11. Projection package: timeline de palavras/frases, intervalos, mídias de fundo, cues de 3 linhas, pré-aviso 1 s e overrides manuais.

Jobs correlacionados e idempotentes devem iniciar automaticamente por Ao Vivo, Próxima Música e Pedidos; retomar/cancelar/repriorizar sem interromper player. Persistir evidências e logs locais; sem áudio/letras protegidas no GitHub.

### 10.2 Intervalos instrumentais — requisito do usuário
Criar configuração por música/playlist para três modos:
- **Ocultar letras:** remover texto da tela durante instrumental e retornar no próximo trecho cantado.
- **Manter fundo:** retirar texto e manter o fundo atual da projeção.
- **Mídia de intervalo:** exibir imagem fixa, galeria, animação ou vídeo escolhido pelo usuário e retornar à letra quando a voz entrar.

A timeline deve guardar vocal_start/end, instrumental_start/end, silence/speech/transition, confiança, fonte e mídia vinculada. Permitir selecionar mídia global, por música ou intervalo; editar pontos/fades; pré-carregar antes da reprodução; hotkeys para forçar letra/fundo/mídia e retomar automático. Histerese evita piscar em backing vocals/respirações. Retorno de letra com antecipação aproximada de 1 s antes do primeiro ataque vocal confirmado. Se classificação incerta, manter fundo e não exibir mídia indevida. Não alterar texto original da letra.

### 10.3 Chat multimodal cooperativo
Chat é interface principal. Um Assistant Orchestrator em PT-BR chama ferramentas especializadas: pesquisa web profunda e citada, leitura de documentos, áudio/transcrição, geração de imagem, geração de vídeo e projetos. Serviços executam e retornam artefatos; só anunciar sucesso depois de arquivo final recuperado e prévia verificada. Projetos persistem mensagens, anexos, jobs, modelos, outputs e logs. Modo local/remoto é explícito; nenhum serviço pago obrigatório ou chave escondida.

ComfyUI deve completar o ciclo oficial: POST /prompt, progresso WebSocket /ws, GET /history/{prompt_id}, GET /view para recuperar imagem/vídeo. Prompt_id isolado não é resultado.

### 10.4 Pesquisa adicional desta rodada
- Qwen3-ASR oficial declara canto/música com BGM e português entre idiomas suportados; resultados de canto publicados para M4Singer/MIR-1k/Opencpop/Popcs. Qwen3-ForcedAligner declara texto-fala em português; benchmark publicado de alinhamento é fala, não valida canto automaticamente.
- AutoKaraoke combina Qwen3-ASR, Qwen3-ForcedAligner, MMS como segunda opinião e envelope vocal; referência de arquitetura, mas GPL-3.0 exige avaliação antes de reutilizar código.
- Turbo Lyrics usa faster-whisper + wav2vec2 e modelos XLSR para português; candidato para CPU e segunda opinião.
- inaVAMOS gera segmentação speech/music/other a cada 20 ms, útil como detector auxiliar; não é isoladamente detector confiável de canto vs instrumental. inaSpeechSegmenter rotula canto como música e não deve comandar sozinho os intervalos.
- Demucs gera stems vocais e instrumentais; avaliar modelo, qualidade e licença de pesos separadamente.
- LangGraph pode orquestrar grafo com estado, execução durável, streaming e human-in-loop; manter desktop .NET e workers Python isolados via contratos tipados é opção de baixo risco.
- ComfyUI oficial: /prompt → /ws → /history/{id} → /view.
- OpenWOP/MCP/A2A são protocolos candidatos; adotar apenas se interoperabilidade justificar complexidade.

### 10.5 Testes de aceite novos
- Agentes mostram no job a sequência, outputs, confidence, versões e razão de rejeição.
- Mesmo job correlacionado inicia automaticamente pelas três entradas.
- Teste negativo link da música A + letra da música B deve ser REJECTED.
- Playback e referência vocal do mesmo arranjo transfere cues; arranjo diferente é rejeitado.
- Modos ocultar/manter fundo/mídia funcionam em instrumental e retomam letra ~1 s antes do canto.
- Cobrir intro, solo, mudança de BPM, refrão repetido, backing vocals, fala e final instrumental.
- Chat executa pesquisa profunda, transcrição, geração real de imagem/vídeo e guarda resultados no projeto.

Não houve implementação de código nesta atualização documental. Score oficial permanece 92/100.

## PRÉ-REGISTRO 08/12/2026 — IA nativa/offline-first e execução em lotes

### Pedido explícito do usuário
A IA deve ser integrada nativamente ao Lyravoxen Windows e continuar utilizável sem internet depois que runtimes, modelos e dependências forem instalados/verificados. Offline deve incluir chat/respostas/conversa, perguntas sobre conteúdo local, transcrição/áudio, sincronismo musical, geração de imagens e, quando o hardware suportar, vídeos. Ao enviar a última compilação numa conversa nova, o agente identifica run/SHA/branch, lê a memória e continua sem reiniciar.

### Distinção essencial
- “Nativo/offline” significa runtime integrado ao instalador/aplicativo e modelos armazenados localmente, com download inicial controlado/verificado quando houver internet; depois, execução sem conexão. Não significa que todos os pesos gigantes estarão dentro do instalador inicial.
- A assinatura ChatGPT do usuário não fornece automaticamente credencial/API nem permissão técnica para incorporar o modelo ChatGPT dentro de um aplicativo Windows de terceiros. Não copiar sessão/cookies, automatizar a interface ChatGPT ou expor chaves. Para respeitar o pedido sem API paga, a experiência offline usa modelos abertos locais com licenças verificadas. A assinatura ChatGPT permanece independente.
- Recursos locais são condicionados ao hardware. O PC capturado tem 4 processadores lógicos, ~7,9 GB disponíveis e AVX sem AVX2/FMA; chat pequeno e ASR leve são o primeiro alvo, imagem pode exigir GPU/RAM e vídeo generativo de alta qualidade não é realista nesse hardware. Detectar capacidade e não prometer o impossível. Outro PC/GPU na LAN pode ser servidor local sem internet.

### Arquitetura offline-first requerida
1. Offline AI Runtime Manager: detectar/instalar/atualizar/verificar/ativar/desativar runtimes e modelos locais; catálogo versionado com licença, origem, tamanho, SHA-256, arquitetura, requisitos CPU/RAM/VRAM, dependências, capability tags, path containment e status. Downloads retomáveis/canceláveis e atomicamente promovidos; executar somente artefatos verificados; rollback; consentimento.
2. Local Chat Runtime: backend local (avaliar llama.cpp/GGUF como baseline leve, ONNX Runtime/Sherpa para tarefas); conversa offline, histórico local, RAG sobre Ajuda, arquivos e documentos indexados. Sem internet, informar que conhecimento externo não está atualizado; respostas com base local identificam fontes.
3. Local Music Intelligence: workers locais coordenados por contratos: Qwen3-ASR canto quando hardware suportar, mVocalToolkit/lyricsync/Turbo Lyrics/WhisperX como adapters com licença/modelo validados, Demucs/MelBand-RoFormer para stem, fingerprint, lyric verification, aligner ensemble, arrangement transfer e vocal interval segmentation. Cache e execução offline.
4. Local Image Runtime: ComfyUI gerenciado, workflows versionados, modelos baixados/verificados; completar job até recuperar arquivo final. Offline depois da instalação.
5. Local Video Runtime: ComfyUI + Wan ou alternativa leve, capability gate por VRAM/RAM; pacote opcional, não instalado por padrão em PCs modestos; sem modelo adequado, explicar limitação.
6. Audio I/O: VAD, STT local, TTS local quando instalado; microfone e saída local.
7. Dados locais: conversas, projetos, mídia e índices em AppData/DataRoot com backups, retenção e exportação, sem sincronização obrigatória.
8. Híbrido opcional: atualizar catálogos/pesquisa externa quando houver internet ou usar servidor local na LAN. Nuvem/API não obrigatória.
9. Perfis Lite CPU, Balanced CPU/GPU e High VRAM; instalação por componentes, sem baixar modelos redundantes.
10. Licença por código/peso/dataset/custom node/runtime; bloquear redistribuição sem direito. SHA-256 verificado, SBOM/manifest, allowlist e sem executar scripts arbitrários.

### Lotes de implementação
- OFFLINE-0: pré-registro em memória, retomada e plano nas duas branches antes do código.
- OFFLINE-1: catálogo/contrato de capabilities e diagnóstico de runtimes; identificar modelos locais e ausências.
- OFFLINE-2: runtime manager seguro (manifest, path guard, SHA, downloads retomáveis, instalação atômica, rollback, consentimento).
- OFFLINE-3: chat local real (runtime leve, streaming, histórico e RAG) integrado ao painel Pesquisa/Chat.
- OFFLINE-4: ASR/transcrição e TTS locais, seleção de modelo e teste offline.
- OFFLINE-5: Music Intelligence Orchestrator no pipeline automático das três entradas, ensemble e gates.
- OFFLINE-6: ComfyUI gerenciado, geração de imagem offline com output final recuperado.
- OFFLINE-7: vídeo offline opcional com verificação de hardware/modelos.
- OFFLINE-8: projetos, memória local, fila retomável e Ajuda.
- OFFLINE-9: testes rede desligada, instalação limpa, corrupção/hash, interrupção de download, restart, sem GPU e ambas variantes.

### Pré-registro do primeiro lote de código
Primeiro lote autorizado: serviço de catálogo/diagnóstico de capacidades offline, sem redesenhar workspace e sem tocar layouts, player, sincronismo existente ou Pedidos. Arquivos planejados após leitura: novo Services/OfflineAiCapabilityService.cs, integração mínima apenas em BuildEnginePanel() de MainWindow.AiStudioWorkspace.cs, testes dedicados e Ajuda/retomada. Se contratos atuais não permitirem mudança segura, parar e registrar bloqueio.

### Regra de continuidade
Ao receber uma compilação/run do usuário, buscar execução e artefatos no GitHub, identificar branch/SHA, ler AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e plano, conferir commits/lotes e retomar sem reiniciar. Registrar último commit/run/artefatos reais nas duas variantes. Não alterar main, não fazer merge, não tocar Android/APK/DeX, não misturar layouts.

### Estado inicial
OFFLINE-0 pré-registro; implementação ainda não iniciada. Score de sync permanece 92/100; IA offline terá métricas próprias e não altera score antigo. Nenhum recurso declarado funcional sem teste offline real.

## AUDITORIA DE SOLUÇÃO REAL — 08/12/2026 (continuação)

### Correção de rumo exigida pelo usuário
O usuário rejeita novas descrições de abas/arquitetura e exige integração funcional dos motores, com pesquisa internacional de repositórios, forks, implementações e engenharia reversa pública. Não apresentar botão/diagnóstico como IA implementada. Dark web não será usada: não é necessária para obter código legítimo e verificável; priorizar repositórios públicos, releases, issues, papers e documentação. Não executar código clandestino, não usar credenciais/cookies de terceiros, nem contornar licenças.

### Auditoria objetiva da etapa anterior
- O primeiro lote OfflineAiCapabilityService foi apenas diagnóstico de pré-requisitos, não entrega de chat/geração.
- Runs Windows #3003 (48141503434) e #3004 (48141513289) falharam no mesmo erro de compilação: OfflineAiCapabilityService.cs(70,46) CS0103 HttpRequestException não existe no contexto. Causa: falta using System.Net.Http;. Cloud tests passaram; build Windows não. Não ocultar esta falha.
- Primeiro reparo mínimo desta etapa: adicionar using System.Net.Http; ao serviço nas duas branches, gerar novos runs e exigir build/artefatos antes de seguir.

### Pesquisa técnica externa e decisões técnicas preliminares (não confundir com implementação)
1. Chat local Windows: ggml-org/llama.cpp como runtime portátil gerenciado pelo app, llama-server.exe com API HTTP local/OpenAI-compatible; bind estrito em 127.0.0.1, processo controlado, health check, timeout, logs, encerramento, model path sob DataRoot. Alternativa secundária Ollama (Windows nativo e localhost:11434) apenas se compatibilidade/release binário e CPU antiga for melhor; não depender de serviço instalado separadamente.
2. Modelo chat inicial: Qwen3-0.6B GGUF Q4_K_M (~0.4–0.5 GB) como baseline de baixo consumo e smoke test, com aviso explícito de capacidade limitada; perfis maiores opcionais depois de benchmark. Modelo upstream Qwen3-0.6B tem licença Apache-2.0; usar GGUF de terceiro somente com revisão de origem/quantização e hash. Não afirmar que 0.6B é assistente de alta qualidade; serve para validar pipeline local e máquina modesta.
3. Voz/transcrição: Qwen3-ASR-0.6B/1.7B declara suporte offline a português, voz cantada e músicas com acompanhamento; Qwen3-ForcedAligner-0.6B suporta alinhamento português. Integrar como worker Python local isolado após benchmark em hardware, comparar com WhisperX/mVocalToolkit já existentes e não substituir pipeline validado sem testes A/B.
4. Imagem: leejet/stable-diffusion.cpp suporta Windows, CPU AVX/AVX2/AVX512, Vulkan/CUDA e GGUF/safetensors, além de sd-server. Alternativa ComfyUI Windows portable (inclusive CPU) já está no projeto. Implementar execução real + captura de output/history; CPU sem GPU pode ser muito lenta. Começar por SD Turbo/LCM/quantized apenas após validar modelo, licença, runtime e benchmark; não instalar por padrão.
5. Vídeo: ComfyUI + Wan 2.1 1.3B é opção real, mas mesmo versão 1.3B tem modelo/text encoder/vae pesados e ~8.19GB VRAM reportados em referência nativa; não é solução para PC de 8GB RAM/sem AVX2. Tratar como módulo opcional e permitir servidor de inferência na LAN, sem nuvem paga.
6. TTS: avaliar sherpa-onnx/Kokoro e Piper; selecionar voz PT-BR licenciada e testar empacotamento Windows, sem afirmar voz PT-BR pronta até prova.
7. ComfyUI tem API documentada para prompt, history, outputs e /view; não considerar job aceito como geração completa. O Lyravoxen deve consultar histórico, baixar o arquivo e salvar em sua biblioteca local.

### Primeira fatia funcional a construir
- Corrigir build primeiro.
- Implementar LocalChatRuntimeService: detectar/instalar runtime llama-server.exe e GGUF versionados, SHA-256, download retomável/atomicamente promovido, path guard, iniciar processo com argumentos sem shell, porta loopback livre, health-check /health e /v1/models, POST /v1/chat/completions, streaming SSE ou resposta incremental, histórico local persistido, cancelamento, erro legível, unload/stop. Não chamar qualquer API externa. Usar catálogo fixado por versão/arquitetura/licença/hash e consentimento explícito antes de baixar.
- UI do chat já existente deve enviar mensagens ao serviço real e mostrar resposta; sem redesenhar abas.
- Testes: parser do catálogo, path traversal, SHA incorreto, download interrompido, inicialização/health, chat mock HTTP, timeout, cancelamento, persistência e teste offline com modelo real em runner apropriado.
- Depois, integração real do ComfyUI (status/history/output) e depois Qwen3-ASR e pipeline musical. Vídeo só depois da validação de hardware.

### Estado e honestidade
O chat, imagem, vídeo e voz offline ainda NÃO estão entregues. O único lote enviado antes foi diagnóstico e está com build quebrado. Não somar percentual de conclusão sem checklist ponderado e testes. Não declarar funcional até executar prompt local real e desligar a rede durante o teste.

### Proteções permanentes
Duas branches oficiais: feature/ai-sync-original-left e feature/ai-sync-equipe-right; não alterar main, não mesclar, não misturar Android/APK/DeX ou outros projetos; preservar os dois layouts; qualquer mudança funcional deve ir para ambas. Antes de cada novo código, registrar pedido/arquivos no histórico e retomada nas duas branches. Ao receber a última compilação, buscar automaticamente run/SHA/branch/artefatos e continuar esta linha.

## PRÉ-REGISTRO OFFLINE-3A — CHAT LOCAL EXECUTÁVEL (08/12/2026)
Pedido: implementar tecnologia funcional, não apenas telas ou diagnóstico. Área: chat local do Estúdio de IA nas duas variantes Windows. Arquivos planejados: novo Services/LocalChatRuntimeService.cs; integração do painel de chat em MainWindow.AiStudioWorkspace.cs; Ajuda; testes e memória. Não alterar geometria geral nem áreas não relacionadas.

### Artefatos fixados para a primeira prova de inferência local
- Runtime oficial llama.cpp Windows CPU x64 release b13077: https://github.com/ggml-org/llama.cpp/releases/download/b13077/llama-b13077-bin-win-cpu-x64.zip — 25,640,500 bytes — SHA-256 19dacdc381efc6791e5100e12ffa7708591a4c2ef22fac3149d135e0e036df26. Distribuição CPU x64 escolhida para compatibilidade com máquinas antigas; não pressupor AVX2.
- Modelo base Qwen/Qwen3-0.6B-GGUF, arquivo Qwen3-0.6B-Q4_K_M.gguf, commit Hugging Face fixo 8e42d41f70cb6c571f58c3f31bd9287b372d97cc — 397 MB — SHA-256 b0638f08417a2d3c8652760462eb5407c6e30173cf9608ad0820757a281eea0e. Licença upstream Qwen3: Apache-2.0. Modelo 0.6B é smoke-test/baixo consumo, não modelo premium; qualidade limitada, upgrades depois de benchmark.
- API local llama-server: bind exclusivo 127.0.0.1; nunca expor porta em LAN por padrão, nunca usar API externa. Modelo e runtime em WhisperXSetupService.DataRoot, que já resolve armazenamento AppData/portable.
- Instalação com consentimento explícito, download retomável, SHA-256 antes de ativar, extração ZIP com proteção contra path traversal, promoção atômica, processo iniciado sem shell, health check, request real /v1/chat/completions, histórico local e cancelamento/stop.
- O chat só pode ser declarado funcional após teste de inferência real com modelo e repetição com rede desligada. CI Windows sem modelo pode testar contrato/segurança e mock HTTP; não inventar smoke test real.

### Pesquisa técnica confirmada
- llama.cpp b13077 tem asset Windows CPU x64 com SHA oficial de release, e oferece llama-server.
- stable-diffusion.cpp tem release Windows CPU x64 e Vulkan x64 com SHA-256 publicado; isso permite lote posterior de imagem sem empacotar 1.5GB ComfyUI Intel portable por padrão.
- Qwen3-ASR (Apache-2.0) declara áudio speech/singing/song-with-BGM e offline, português; Qwen3-ForcedAligner tem suporte PT.
- ComfyUI tem API de job/history/output, mas a integração atual apenas enfileira prompt; lote posterior deve buscar histórico, baixar output via /view e importar no diretório do Lyravoxen.

### Bloqueios conhecidos
- Runs anteriores #3003/#3004 falharam por falta de using System.Net.Http no diagnóstico; corrigido nos commits 83aff53 e 58897c9. Novos runs #3005/#3006 estão verificando essa correção.
- Não marcar lote concluído até ambos builds passarem. O desenvolvimento do chat pode prosseguir depois da correção confirmada.

## MARCO DE CÓDIGO OFFLINE-3A — 08/12/2026

### Implementação enviada
- Novo serviço LocalChatRuntimeService: instala runtime llama.cpp CPU x64 b13077 e Qwen3-0.6B Q4_K_M GGUF; baixa com retomada por Range; verifica SHA-256; extrai ZIP com validação de path; inicia llama-server apenas em 127.0.0.1:11444; consulta /health; envia POST /v1/chat/completions; mantém histórico JSON local; permite parar o processo.
- O runtime binário é validado pela assinatura SHA-256 do ZIP oficial e gera hash local do executável para detectar corrupção posterior; modelo GGUF é validado pelo SHA-256 fixado.
- Painel CHAT LOCAL conectado ao serviço real; controles de preparar runtime/modelo, enviar mensagem e parar motor. Primeira instalação exige internet e baixa aproximadamente 420 MB; inferência após instalação não chama serviço externo.
- Ajuda atualizada com limitações do modelo 0.6B e fluxo real.

### Commits
- Principal: serviço e UI enviados; HEAD documental/código atual 3230ea18d906a9accad0ed8d46580a87d9d67d1f.
- Equipe: serviço e UI enviados; HEAD documental/código atual 9857312e6ac35afcbc1043a6d67e764b3f38714e.
- Arquivos principais: Services/LocalChatRuntimeService.cs, MainWindow.AiStudioWorkspace.cs, MainWindow.Help.cs.
- Pré-registro OFFLINE-3A já foi commitado antes da implementação em ambas as branches.

### Validação real — status honesto
- Runs Windows #3017 (48143588302) e #3018 (48143598202) estão em andamento no workflow; ambos ainda executam cloud-worker-tests, na etapa Test mobile remote page quando registrados. Nenhum build Windows foi declarado aprovado.
- C# static checks avançaram sem falha visível até a última consulta; Help coverage também avançou sem falha visível. A etapa completa, build e artefatos ainda aguardam conclusão.
- Nenhum modelo foi baixado neste ambiente e nenhum prompt local foi executado. Portanto o chat está implementado no código, mas ainda não está validado como funcional/offline. A validação final requer build CI, instalação do modelo em Windows e teste com internet desligada.
- O modelo Qwen3-0.6B é baseline de baixo consumo, não substituto de um modelo ChatGPT de grande porte; capacidade de resposta limitada. Evoluir para perfil 1.7B/3B apenas após benchmark no hardware.
- Imagens/vídeos ainda não foram completados: a integração ComfyUI atual envia job mas não recupera e importa output final. Próximo lote deve implementar consulta de history, download via /view e armazenamento local; depois integrar stable-diffusion.cpp CPU/Vulkan como alternativa leve. Qwen3-ASR/ForcedAligner continua como próximo lote musical.

### Próxima ação
Aguardar runs #3017/#3018; corrigir qualquer falha exata; quando ambos builds passarem, validar chat com rede desligada. Em seguida executar lote de recuperação real de outputs ComfyUI e lote de Qwen3-ASR, sempre nas duas variantes e com testes reais.

## PESQUISA TÉCNICA REFORÇADA — 08/12/2026 (fontes públicas verificadas)

### Correção de rota e critérios
- O usuário reforça que não quer novas estruturas de UI nem teste manual repetitivo; exige integração de motores reais e evidência objetiva. A preferência por pesquisa na dark web foi registrada, mas a execução será limitada a fontes públicas, repositórios e documentação verificáveis. Não usar executáveis/arquivos de origem obscura: a procedência não garante segurança, integridade ou ausência de malware. A responsabilidade do usuário não torna um binário desconhecido seguro.
- Nenhuma tecnologia deve ser marcada como funcional apenas por instalar, detectar serviço, aceitar prompt ou compilar. Critério de aceite: artefato gerado, baixado/importado, aberto no app, repetível, e teste offline quando a função promete operação offline.

### Descobertas novas, com fontes primárias
1. Chat local: manter llama.cpp como runtime base por suporte a CPU AVX/noAVX, AVX2/AVX512, Vulkan, CUDA, HIP, SYCL e híbrido CPU/GPU. A documentação oficial Qwen3 recomenda escolher build de acordo com ISA/hardware; não assumir AVX2 em Xeon antigo. Fontes: https://github.com/QwenLM/Qwen3/blob/main/docs/source/run_locally/llama.cpp.md ; https://github.com/ggml-org/llama.cpp.
2. Alternativas de runtime a benchmarkar antes de trocar o atual: KoboldCpp (portable one-file com builds CPU/old-PC, API local) e Ollama (serviço local fácil, mas exige gerenciar processo/instalação); Jan é app completo e não deve ser embutido como dependência. Nenhuma substituição até comparar binário, licença, requisitos ISA, API, inicialização/encerramento e RAM em Intel i5/Xeon alvo.
3. Reconhecimento musical: Qwen3-ASR 0.6B/1.7B declara explicitamente suporte a português, offline, fala cantada e músicas com acompanhamento; usar como motor ASR candidato A/B com WhisperX/mVocalToolkit. Qwen3-ForcedAligner suporta timestamps para fala em português, mas a documentação não afirma explicitamente canto; validar letras cantadas com dataset real antes de usá-lo como alinhador definitivo. Fonte: https://github.com/QwenLM/Qwen3-ASR.
4. Separação de voz/instrumental: Ultimate Vocal Remover GUI (UVR 5.6) oferece integração de modelos Demucs e MDX23C, pacotes Windows que incluem Python/PyTorch/dependências, DirectML para Radeon/Intel Arc. É uma referência útil para pipeline vocal, mas seu bundle completo é pesado e não deve ser copiado para o instalador Lyravoxen; avaliar extração do motor/modelos licenciados e execução worker sob demanda. Fontes: https://github.com/Anjok07/ultimatevocalremovergui ; https://github.com/Anjok07/ultimatevocalremovergui/releases.
5. Imagens: stable-diffusion.cpp (preferir upstream https://github.com/leejet/stable-diffusion.cpp e acompanhar forks ativos) suporta Windows, CPU AVX/AVX2/AVX512, CUDA, Vulkan, Metal, OpenCL, SYCL, GGUF/safetensors, VAE tiling/TAESD e inclui suporte recente a famílias de difusão maiores. Melhor candidato para benchmark leve e integração nativa do que empacotar ComfyUI + Python/PyTorch inteiro por padrão. Não afirmar rapidez em CPU: testar resolução pequena, RAM pico e tempo real. Fonte: https://github.com/leejet/stable-diffusion.cpp.
6. Vídeo: LTX-Video v0.9.x está marcado como legado; LTX-2.5 é a linha atual indicada pelo próprio Lightricks (código/pesos no repo LTX-2), com áudio/vídeo sincronizados e multi-shot. Porém requer pipeline PyTorch/ComfyUI e não há evidência de desempenho aceitável em CPU antiga; módulo opcional para máquina com GPU ou servidor local da LAN. Wan2.1 1.3B é alternativa de modelo pequeno, 480P recomendada; repo requer PyTorch >=2.4 e ainda usa modelos pesados. Fontes: https://github.com/Lightricks/LTX-Video ; https://github.com/Lightricks/LTX-2 ; https://github.com/Wan-Video/Wan2.1.
7. ComfyUI: fluxo atual do projeto precisa ser fechado. API oficial: POST /prompt -> prompt_id; acompanhar websocket /ws ou GET /history/{prompt_id}; extrair os outputs e baixar bytes por GET /view?filename=...&subfolder=...&type=output. Só depois salvar no DataRoot/Biblioteca, validar MIME/tamanho e abrir preview. O código atual que apenas retorna prompt_id não completa geração para o usuário. Fontes: https://github.com/Comfy-Org/ComfyUI/blob/master/script_examples/websockets_api_example.py ; https://github.com/Comfy-Org/ComfyUI/blob/master/tests/execution/test_execution.py.

### Ordem técnica revisada
- Gate 0: fechar CI Windows e chat local real; testar em hardware de menor capacidade sem AVX2 e com AVX2. Trocar o modelo 0.6B por perfil 1.7B/3B opcional apenas após benchmark de memória/latência/qualidade.
- Gate 1 (imagens): benchmark stable-diffusion.cpp CPU/noAVX e Vulkan, modelo compacto com licença revisada; integração deve esperar o processo, detectar sucesso, validar e importar PNG final. ComfyUI continua suportado como backend avançado, mas precisa recuperar arquivo de output.
- Gate 2 (música): comparar Qwen3-ASR com WhisperX/mVocalToolkit em conjunto de teste de músicas em português; métricas WER/CER, nomes repetidos/refrões, timestamps e alinhamento por seção; incluir UVR/MDX23C/Demucs como pré-processamento opcional para separar vocal quando o BGM prejudicar a letra.
- Gate 3 (vídeo): LTX-2.5 como candidato principal em GPU; Wan2.1 1.3B como perfil alternativo. Não prometer vídeo offline útil em Xeon CPU sem teste de desempenho; permitir execução remota na LAN sem serviço pago.
- Gate 4 (voz): avaliar TTS local PT-BR e licença da voz; não marcar TTS concluído até gerar WAV real e tocar no app.

### Política de validação anti-retrabalho
- Um único smoke test automatizado por motor antes de liberar interface: entrada de fixture -> inferência real -> arquivo/saída validada -> importação/preview. Testes de unidade e mock para falhas de rede/paths; não usar o usuário como testador de integração.
- Matriz hardware registra CPU/ISA, RAM, GPU/VRAM, sistema e tempos. Seleção automática de backend/modelo; não instalar todos os pesos por padrão.
- Toda versão e modelo com URL oficial fixada, licença, hash SHA-256, tamanho esperado, dependências e caminho de rollback. Sem baixar de domínio/drive desconhecido.
- Status atual permanece: chat foi implementado no código mas ainda aguarda build e inferência real; geração de imagem/vídeo não está concluída; Qwen3-ASR/UVR ainda não integrados.


## DIRETRIZ CENTRAL — IA HÍBRIDA E SINCRONISMO MUSICAL PRIORITÁRIO (08/12/2026)

### Prioridades obrigatórias, sem inversão
1. PRIORIDADE MÁXIMA: sincronismo inteligente de letras com a música. Múltiplas IAs/motores devem cooperar para reconhecer canto e música, identificar trechos e ocorrências repetidas, produzir timestamps/alinhamento, corrigir divergências e preparar antecipadamente os próximos blocos para projeção. A projeção precisa estar pré-carregada e disparar no tempo correto, sem atraso, salto ou repetição errada. O pipeline deve manter compatibilidade com o fluxo atual de projeção e com as duas variantes de layout.
2. IA independente híbrida: um único Lyravoxen deve operar online e offline. Offline: chat, recursos e modelos locais já baixados, processamento local, arquivos e biblioteca sem internet. Online: ampliar capacidades, permitir modelos maiores/serviços opcionais e obter atualizações reais. A alternância online/offline deve ser automática e transparente, sem perder conversa, arquivos, configuração, fila ou sessão. A interface deve informar modo ativo e recursos indisponíveis sem conexão.
3. Atualização real online/offline: online, consultar manifesto/versionamento assinado, baixar componentes/modelos, validar hash e licença, instalar com rollback; offline, permitir importar pacote de atualização previamente baixado por arquivo/local/rede USB, validar assinatura/hash e aplicar sem internet. Não chamar de atualização offline apenas abrir o aplicativo sem conexão.

### Tecnologias candidatas e repositórios oficiais para integração/avaliação
- LLM/chat local e API OpenAI-compatível: llama.cpp — https://github.com/ggml-org/llama.cpp (motor já iniciado no código; validar ISA CPU, chat real e modo sem internet).
- Modelos de chat: Qwen3 — https://github.com/QwenLM/Qwen3 (perfil leve e perfis maiores conforme RAM/CPU; pesos separados do runtime).
- ASR musical e fala cantada em português, offline/streaming: Qwen3-ASR — https://github.com/QwenLM/Qwen3-ASR (candidato prioritário para A/B; README declara singing voice e songs with BGM).
- Alinhamento forçado de texto/áudio: Qwen3-ForcedAligner dentro do projeto Qwen3-ASR — https://github.com/QwenLM/Qwen3-ASR (documentado para speech; canto precisa teste real e não será presumido).
- Separação vocal/instrumental: UVR — https://github.com/Anjok07/ultimatevocalremovergui ; modelos/implementações Demucs — https://github.com/facebookresearch/demucs ; MDX-Net/MDX23C via ecossistema UVR. Usar como pré-processamento opcional, licenças e pesos revisados individualmente.
- Geração de imagens local: stable-diffusion.cpp — https://github.com/leejet/stable-diffusion.cpp (CPU/Vulkan/GPU; benchmark em hardware real antes de selecionar modelos).
- Orquestração multimodal e recuperação de outputs: ComfyUI — https://github.com/Comfy-Org/ComfyUI (não basta enfileirar prompt; recuperar arquivo final por history/view e importar à biblioteca).
- Geração de vídeo e áudio sincronizados: LTX-2 — https://github.com/Lightricks/LTX-2 (linha indicada pelo upstream como atual; GPU/VRAM de alto porte, módulo opcional ou worker LAN).
- Alternativa vídeo 1.3B: Wan2.1 — https://github.com/Wan-Video/Wan2.1 (avaliar tamanho, VRAM e velocidade; não prometer CPU antiga).
- TTS local: Piper — https://github.com/rhasspy/piper (avaliar licença atual do runtime e de cada voz PT-BR; só integrar após produzir WAV real e validar voz/licença).
- Downloads e pacotes: manter downloads retomáveis, SHA-256, manifesto assinado, origem oficial e rollback. Runtime/modelo devem ser módulos opcionais e sob demanda, não empacotar todos os pesos no instalador base.

### Critérios de validação para sincronismo (prioridade máxima)
- Montar conjunto de músicas brasileiras com áudio real e letras de referência, incluindo voz solo, banda cheia, backing vocals, refrões repetidos, introduções instrumentais, mudanças de andamento e gravações ao vivo.
- Medir WER/CER da letra, precisão temporal por palavra/linha, erro de início/fim, detecção de seção e identificação correta da ocorrência de refrão repetido.
- A/B test: pipeline atual WhisperX/mVocalToolkit vs Qwen3-ASR + alinhador; testar separação vocal UVR/Demucs como etapa opcional.
- Teste de projeção end-to-end: preparar letras antes da música, reproduzir áudio, verificar que cada bloco chega antes do instante de exibição e registrar latência/jitter e erros. Regressão nas duas variantes original-left e equipe-right.
- O motor só será considerado validado quando gerar alinhamento e projeção com arquivo/relatório de teste reproduzível; build verde sozinho não basta.

### Online/offline e atualização
- Um único perfil de dados e histórico local; conectividade seleciona recursos disponíveis, não uma aplicação diferente.
- Cache local dos modelos e componentes; após download verificado, inferência local deve funcionar com rede desligada.
- Atualização online: consultar versão, baixar delta/pacote, validar hash/assinatura, preparar staging, trocar atomicamente e permitir rollback.
- Atualização offline: importar pacote assinado de atualização; validar compatibilidade, assinatura/hash, dependências e versão; instalar sem rede e oferecer rollback.
- Registrar claramente o que funciona offline, o que requer internet e o que requer GPU/worker LAN.

### Comando de retomada
Ao usuário enviar a última compilação/execução GitHub Actions, localizar o run mais recente nas branches feature/ai-sync-original-left e feature/ai-sync-equipe-right; identificar SHA, jobs, artefatos e logs; ler este comando, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e plano de IA. Retomar sem pedir ao usuário para repetir contexto. Nunca alterar main nem misturar variantes. Prioridade imediata: (1) confirmar chat local real e build atual; (2) fechar o pipeline de sincronismo musical multi-IA e projeção antecipada; (3) implementar atualização online e pacote offline verificável; (4) recuperar/importar outputs do ComfyUI; (5) integrar os demais motores por gates de teste automatizado. Não marcar recurso concluído sem prova funcional.


## Correção de compilação OFFLINE-CHAT — 08/12/2026
Os runs Windows #3017 (48143588302) e #3018 (48143598202) falharam no mesmo ponto: `LocalChatRuntimeService.cs(304,48)` não resolvia `StreamReader` (CS0246). Os testes cloud-worker passaram; publicação Windows foi interrompida no `dotnet publish`. Correção planejada e registrada antes da alteração: importar explicitamente `System.IO` no serviço local de chat nas duas branches, sem mudar comportamento. Reexecutar build e verificar os próximos erros até publicação/artefatos. A funcionalidade do chat continua NÃO validada por inferência real/offline.


## Adendo de execução — 08/12/2026

A retomada SYNC-S1 implementa a identidade estrutural de seções no indexador de ocorrências. Cabeçalhos de verso/refrão/ponte não são palavras cantadas; cada passagem por seção recebe SectionIndex próprio, preservando a identidade de refrões repetidos e offsets originais. A primeira CI revelou que a regex de cabeçalho não reconhecia a fixture; foi substituída por parser delimitador simples e o fixture foi corrigido para CRLF real. Ver detalhes e SHAs em RETOMADA_ATUAL.md.

Pesquisa global adicionada em docs/AI_SYNC_GLOBAL_TECHNOLOGY_RESEARCH_2026-12-08.md. Prioridade técnica candidata: Qwen3-ASR 0.6B (canto/música com BGM e Português, Apache-2.0) para transcrição independente; Qwen3-ForcedAligner 0.6B (Português, mas documentado para fala) somente como candidato de timestamps a validar em canto; Turbo-Lyrics/mVocalToolkit como candidatos independentes; ensemble CTC e separação vocal com licenças/pesos revisados. Não incorporar código GPL/AGPL nem pesos NC sem decisão/licença compatível.

Lacunas confirmadas: motores de alinhamento ainda estão em modo sombra e separados; não há separador neural real consumido pelo fluxo; Qwen3-ASR/ForcedAligner ainda não executam no aplicativo; chat local carece de inferência real automatizada com persistência/offline; atualização offline assinada e rollback pendentes. Não alterar geometria Principal/Equipe. Score permanece 92/100 até benchmark acústico PT-BR autorizado e aceite físico Windows/Holyrics.


## Adendo — resultados de 08/12/2026 e pré-registro SYNC-S3

Principal SYNC-S1/SYNC-S2 aprovado em CI #3027 (48152625433), SHA 925e463. Equipe SYNC-S1/SYNC-S2 aprovado em CI #3029 (48152824936), SHA 1d591898. Ambos os Windows builds e cloud-worker-tests concluíram SUCCESS.

Turbo-Lyrics Windows CPU model-load foi validado nas duas variantes: Principal run 48152625495 e Equipe run 48152679925. Os logs confirmam ambiente isolado, checkpoint carregado em CPU, FFmpeg WAV decode e rejeição de silêncio.

Chat Qwen3 local teve inferência real na Principal, run #3030 (48154056945): runtime e modelo verificados por SHA-256, llama-server local, resposta LYRAVOXEN_LOCAL_OK e histórico recuperado. A rede ainda não foi bloqueada durante a inferência; teste offline estrito permanece pendente. Equipe run #3032 está em validação final no momento deste adendo.

### SYNC-S3 — pré-registro
Transportar WordIndex/OccurrenceNumber/LineIndex/StanzaIndex/SectionIndex/SectionLabel para WordCue a partir da letra de referência, nos parsers Turbo-Lyrics e mVocalToolkit. Atualizar VocalAlignmentComparisonService para comparar por identidade explícita quando disponível, mantendo LCS como fallback legado; preservar metadados em LyricEngineShadowRouter.CloneCue. Adicionar teste em que a primeira de duas palavras iguais é omitida, verificando que a segunda ocorrência não é deslocada. Não habilitar promoção automática; NeedsReview permanece obrigatório até benchmark cantado PT-BR e aceite físico.

Score musical permanece 92/100. Chat offline, atualização offline e sincronização acústica têm critérios separados; não somar pontos sem checklist ponderado e evidência.


## Correção de SYNC-S3 e do teste offline — 08/12/2026

SYNC-S3 será um port de paridade, não um novo esquema: a Equipe já possui SectionId/OccurrenceId/Layer em WordCue e comparação de ocorrência no VocalAlignmentComparisonService. A Principal deve receber o mesmo contrato. LyricOccurrenceIndexer fornecerá SectionId e OccurrenceId estáveis derivados de SectionLabel/SectionIndex; os parsers Turbo-Lyrics e mVocalToolkit preencherão WordCue apenas após correspondência lexical exata; LyricEngineShadowRouter.CloneCue preservará os campos. O teste J23 de omissão da primeira palavra repetida e divergência de camada será obrigatório nas duas variantes.

Run #3033 (48155987376) falhou ao criar regra Windows Firewall porque a notação de intervalo IP em RemoteAddress foi rejeitada. Não houve falha de modelo/chat; o smoke não chegou à inferência. Run #3034 usa CIDR válidos e está em andamento. Não marcar operação offline estrita como concluída antes desse teste passar.


## Atualização do teste offline estrito — 08/12/2026

- Run #3033 falhou porque a sintaxe de intervalo IP foi rejeitada pelo New-NetFirewallRule.
- Run #3034 também falhou: o cmdlet rejeitou os prefixos CIDR. Runtime e modelo continuaram com SHA-256 confirmados; o smoke não chegou à inferência.
- Run #3035 usa os grupos nativos RemoteAddress "Internet" e "Internet6", preservando o loopback local. Resultado pendente.
- Não declarar o teste offline estrito aprovado até o run #3035 concluir com inferência Qwen3 e histórico recuperado enquanto a saída externa estiver bloqueada.


## Resultado final do teste offline estrito — 08/12/2026

Run #3035 / 48157631054 / SHA 63af0dd14080f7eeb6b4e2a35cca2f2e17074789 concluiu SUCCESS em cloud-worker-tests e Windows build.

Evidência no log:
- OFFLINE_EGRESS_BLOCK_ACTIVE para llama-server.exe, dotnet.exe e pwsh.exe.
- OFFLINE_NETWORK_EGRESS_BLOCKED_OK.
- LOCAL_CHAT_INFERENCE_OK: LYRAVOXEN_LOCAL_OK.
- SHA-256 do runtime e do Qwen3-0.6B verificados antes de bloquear a saída externa.
- O teste de histórico local também foi executado pelo smoke harness.

Artefatos:
- Windows x64: 16213847209 (88.11 MB).
- Portable ZIP: 16214642850 (88.11 MB).
- Instalador: 16213772354 (62.62 MB).

A Principal agora tem evidência automatizada de inferência Qwen3 local com saída externa bloqueada. Repetir o mesmo teste na Equipe é obrigatório antes de marcar a capacidade offline como validada nas duas variantes.
