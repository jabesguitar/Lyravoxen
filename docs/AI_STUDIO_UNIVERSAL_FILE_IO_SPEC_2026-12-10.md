> Protocolo obrigatório: leia [AGENTS.md](../AGENTS.md), [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md) e [AI_RELIABILITY_AND_STUDIO_ROADMAP.md](AI_RELIABILITY_AND_STUDIO_ROADMAP.md). Não altere `main), não faça merge, preserve os layouts Principal/Equipe e não toque Android/APK.

# Especificação — entrada e saída universal de arquivos na Aba IA
**Data:** 10/12/2026 · **Branch de pré-registro:** `feature/ai-sync-original-left` · **Estado:** requisito registrado; implementação pendente.

## 1. Pedido do usuário
- Cada agente/ferramenta de IA na Aba IA deve permitir anexar arquivos adequados à tarefa.
- O usuário deve poder enviar arquivos de áudio, vídeo, imagem e documentos para análise, diagnóstico, transformação ou solução de problemas.
- Resultados gerados — incluindo imagens, vídeos, áudio, documentos e outros artefatos — devem poder ser visualizados, reproduzidos quando aplicável, salvos e baixados.
- O chat deve oferecer experiência multimodal semelhante a ferramentas modernas de IA: anexar arquivos à conversa, receber respostas e baixar os artefatos produzidos.
- O requisito deve ser registrado no histórico do projeto, junto com propostas técnicas do assistente, sem confundir proposta com decisão aprovada.

## 2. Escopo funcional proposto
Implementar uma infraestrutura comum de anexos e artefatos, reutilizada por Chat, Pesquisa/Análise, Imagens, Vídeos, IA Musical, Projetos e demais agentes. Cada agente declara suas capacidades reais; a infraestrutura comum não deve fingir que todo modelo aceita todo formato.

### Entrada (upload/importação)
- Seleção múltipla por diálogo de arquivos e arrastar/soltar quando suportado.
- Anexar um ou vários arquivos a uma mensagem/tarefa, remover antes do envio, cancelar upload/processamento e mostrar progresso.
- Mostrar nome, extensão, MIME detectado, tamanho, duração/dimensões quando aplicável, miniatura/ícone e estado.
- Pré-visualização segura de imagem, reprodução de áudio/vídeo e leitura/extração de texto de documentos compatíveis.
- Preservar o original; conversões e normalizações devem gerar derivados separados e identificados.
- Associar anexos à conversa, tarefa, projeto, agente e revisão exatos.

### Saída (artefatos gerados)
- Receber arquivos produzidos por motores locais/remotos, validar existência, MIME, extensão, tamanho, integridade e origem.
- Exibir prévia; tocar/reproduzir áudio e vídeo; abrir imagens e documentos; permitir baixar/salvar/exportar.
- Manter histórico de geração com estado, motor/modelo/versão, parâmetros não secretos, duração, tamanho, hash SHA-256 e erros.
- Download individual e exportação de pacote quando houver múltiplos resultados; nomes de arquivo seguros e sem sobrescrita silenciosa.
- O botão de download só aparece quando o artefato final foi efetivamente recuperado e validado; prompt aceito ou job enfileirado não equivale a arquivo pronto.

## 3. Matriz inicial de formatos
A lista abaixo é um catálogo-alvo, sujeito a suporte real por agente, plataforma, codec e licença. Não prometer que todos os formatos serão decodificados por todos os motores.

| Categoria | Formatos de entrada prioritários | Formatos de saída prioritários |
|---|---|---|
| Imagens | PNG, JPG/JPEG, WebP, GIF, BMP, TIFF, SVG (sanitizado) | PNG, JPEG, WebP; GIF quando animação suportada |
| Áudio | WAV, MP3, M4A/AAC, FLAC, OGG/Opus, WMA (quando decodificador disponível) | WAV, MP3, FLAC, OGG/Opus |
| Vídeo | MP4, MOV, MKV, WebM, AVI (dependente de codec) | MP4/H.264 como alvo de compatibilidade; WebM quando suportado |
| Documentos | PDF, TXT, MD, DOCX, RTF, CSV, XLSX, PPTX, HTML sanitizado | PDF, TXT, MD, DOCX, CSV, XLSX, PPTX conforme tarefa |
| Dados/técnicos | JSON, XML, YAML, LOG, SRT, VTT, LRC, MIDI, ZIP | JSON, XML, YAML, LOG, SRT, VTT, LRC, MIDI, ZIP |
| Código | C#, Python, JS/TS, HTML/CSS, SQL e arquivos de configuração como texto | arquivos de código/texto e pacotes de diagnóstico |
| Arquivos compactados | ZIP inicialmente; TAR/GZ somente com limites de extração | ZIP com manifesto e hashes |

Outros formatos podem ser adicionados por capabilities registradas. Executáveis, scripts, instaladores, arquivos com macros e formatos desconhecidos nunca devem ser executados automaticamente por serem anexados.

## 4. Contratos de arquitetura (proposta do assistente)
- **IAttachmentStore**: armazenamento local com IDs imutáveis, metadados, hash, tamanho, MIME detectado, origem, retenção e estado.
- **IAttachmentInspector**: inspeção por assinatura/MIME, metadados, duração/dimensões, extração textual e verificação de integridade.
- **IAgentFileCapabilities**: por agente, declarar formatos aceitos/produzidos, limites, suporte multimodal, necessidade de conversão, execução local/remota e política de retenção.
- **IAttachmentProcessor**: conversões seguras e opcionais (ex.: áudio para WAV PCM, vídeo para faixa de áudio, PDF para texto/páginas), preservando original e provenance dos derivados.
- **IAgentArtifactProvider**: adaptadores específicos que recuperam resultados reais de cada motor.
- **IAgentJobStore**: estado persistente de upload, fila, processamento, conclusão, falha e cancelamento; retomada após reinício quando tecnicamente seguro.
- **IAttachmentDownloadService**: entrega de arquivos validados com nomes seguros e prevenção de path traversal/sobrescrita.
- **IAgentConversationBinding**: liga arquivo, mensagem, job, agente, projeto e resultado por IDs/revisões estáveis.

## 5. Capacidades por agente
- Chat: texto + anexos; multimodalidade de imagem/áudio/vídeo/documentos somente se o modelo ativo suportar ou se um pipeline de extração/conversão suportado estiver disponível. Respostas podem gerar arquivos via ferramentas.
- Pesquisa/solução de problemas: analisar documentos, imagens de erro, logs, gravações de tela, áudio e vídeo; citar o arquivo/origem usado na resposta.
- IA Musical: importar áudio/vídeo, extrair áudio quando permitido, letras/LRC/SRT, MIDI e relatórios; manter gates de licença, identidade e validação acústica.
- Imagens: imagens de referência e máscaras quando o motor suportar; saída final PNG/JPEG/WebP e variações recuperadas.
- Vídeos: vídeo/imagem/áudio de referência apenas conforme pipeline; saída final baixável com codec/container efetivamente produzido.
- Projetos: reunir entradas, derivados, prompts, tarefas, artefatos e logs sem duplicar bytes desnecessariamente.
- Motores/Atualizações: anexos de modelos/pacotes somente por importação explicitamente autorizada, com assinatura/hash/licença e validação; não executar conteúdo arbitrário.

## 6. Segurança, privacidade e robustez
- Allowlist de formatos por capacidade; MIME real por assinatura, não confiar apenas na extensão.
- Limites configuráveis de tamanho, quantidade, duração, resolução, páginas, profundidade de arquivo compactado e espaço em disco.
- Proteção contra arquivos malformados, ZIP bombs, path traversal, symlinks perigosos, macros, scripts, malware e consumo excessivo de recursos.
- Isolamento de workers; não executar anexos nem workflows arbitrários. Nunca enviar arquivos a serviços externos sem indicar claramente que o processamento é remoto e obter consentimento quando necessário.
- Não colocar áudio, vídeo, letras protegidas, documentos privados ou anexos do usuário no GitHub/CI/logs. Dados temporários com limpeza/retensão configurável.
- Segredos, tokens, cookies e dados pessoais devem ser removidos/redigidos dos logs.
- Verificar SHA-256 após gravação/download; falha de integridade bloqueia abrir/importar/baixar como resultado válido.
- Downloads devem usar caminhos controlados pelo app e apresentar falhas de espaço/permissão/rede claramente.

## 7. Reutilização e lacunas já observadas
- `MainWindow.AiStudioWorkspace.cs` já contém seletor de áudio local no painel musical; não é ainda uma infraestrutura universal por agente.
- `ComfyUiLocalService.cs` já verifica o endpoint local e identifica capacidades/modelos, mas a documentação do projeto registra que o fluxo ComfyUI ainda precisa recuperar o resultado final por history/`/view` e importá-lo à biblioteca.
- `LocalChatRuntimeService.cs` existe para chat local; não presumir que o modelo de chat aceite binariamente todos os anexos. O fluxo deve extrair/transformar somente tipos que o pipeline suporte.
- O Estúdio IA já possui módulos Chat, Pesquisa, Imagens, Vídeos, Projetos, Motores e Atualizações; a mudança deve acrescentar controles/contexto de arquivo sem reconstruir a navegação nem alterar a geometria aprovada.
- O suporte real de vídeo e geração de áudio permanece dependente dos motores disponíveis; não exibir artefato final antes da recuperação e validação dos bytes.

## 8. Lotes propostos
1. **FIO-0 — inventário e baseline:** mapear todos os agentes, diálogos de arquivo existentes, serviços, armazenamento, geração, formatos e testes; capturar baseline e arquivos protegidos.
2. **FIO-1 — contratos e armazenamento:** modelos Attachment/Artifact, store local, hash, MIME, limites, retenção e capabilities por agente; testes unitários/offline.
3. **FIO-2 — entrada multimodal:** anexar múltiplos arquivos ao Chat e Pesquisa, prévia segura, extração suportada, cancelamento e associação à conversa.
4. **FIO-3 — saída/baixar:** pipeline de artefatos, validação, prévia/reprodução e download; fechar recuperação ComfyUI de imagem/vídeo e testar bytes reais.
5. **FIO-4 — IA Musical e mídia:** anexos de áudio/vídeo/letra/legenda/MIDI, conversões derivadas e relatórios, sem alterar pipeline musical estável.
6. **FIO-5 — todos os agentes e projetos:** capacidades específicas, associação ao histórico/projeto, import/export de pacote e retomada.
7. **FIO-6 — segurança e paridade:** limites, arquivos maliciosos/ inválidos, falhas de disco/rede, cancelamento, retenção, testes Windows e portagem seletiva à Equipe.
8. **FIO-7 — aceite real:** geração/importação/baixar com motores reais, teste de formatos e regressão nos dois layouts; artefatos de build de ambas as variantes.

## 9. Critérios de aceite
- Cada agente apresenta apenas formatos que realmente aceita, explica formatos não suportados e oferece conversão somente quando viável.
- Usuário consegue anexar, visualizar, remover, cancelar e enviar arquivos compatíveis sem perder contexto da conversa.
- Saídas geradas são recuperadas, verificadas, pré-visualizadas, persistidas e baixáveis.
- Fechar/reabrir o app não perde artefatos concluídos nem deixa jobs falsamente marcados como concluídos.
- Falhas de rede, runtime, armazenamento, permissão, limite e integridade são visíveis e recuperáveis.
- Nenhum arquivo do usuário é enviado externamente sem transparência; nenhuma entrada é executada automaticamente.
- Regressões não alteram o fluxo musical, player, projeção, sync manual, layout Principal/Equipe, nem Android/APK.
- CI verde valida código/testes automatizados, mas não substitui teste com arquivos reais e motores ativos.

## 10. Separação entre pedido e propostas
- **Pedido do usuário:** anexar arquivos em cada IA/agente; enviar áudio/vídeo/imagem e demais arquivos para solução de problemas; baixar imagens, vídeos e demais saídas; registrar o requisito e avançar o projeto.
- **Propostas do assistente ainda não aprovadas isoladamente:** contratos compartilhados acima; matriz de formatos; store local com hashes; capacidades por agente; conversões derivadas; segurança/retensão; lotes FIO-0 a FIO-7.
- **Decisão pendente:** limites máximos de tamanho/quantidade e políticas detalhadas de retenção. Usar defaults conservadores documentados, configuráveis, sem bloquear a implementação inicial.
- **Não decidido:** substituir motores, tornar todos os formatos universais em cada modelo, enviar anexos automaticamente para nuvem, remover qualquer recurso existente.

## 11. Estado e próxima ação
- Estado: pré-registro documental criado; nenhum código funcional alterado nesta etapa.
- CI #3504 / run 48607486606: jobs cloud-worker-tests e build SUCCESS.
- CI #3506 / run 48607553669: cloud-worker-tests SUCCESS; build Windows em andamento no momento do registro. Não empilhar commits de código enquanto a execução estiver ativa.
- Próxima ação: após #3506 terminar, iniciar FIO-0: inventariar handlers de anexos, geração, downloads, armazenamento e capacidades reais nos arquivos da branch Principal; implementar o menor lote aditivo com testes; depois portar seletivamente para Equipe conforme política de paridade.


## FIO-0 inventário inicial + FIO-1 contrato de armazenamento (10/12/2026)
- Inventário do Estúdio IA: `MainWindow.AiStudioWorkspace.cs` contém um seletor de arquivo apenas no fluxo de áudio musical (mVocalToolkit/Turbo-Lyrics); `BuildChatPanel` aceita somente texto e envia string ao `LocalChatRuntimeService`; `BuildGenerationPanel` recebe prompt e enfileira imagem/vídeo no ComfyUI, mas não oferece arquivos de referência nem recupera bytes finais. `BuildProjectsPanel` informa que tarefas ainda não são persistidas.
- `LocalChatRuntimeService.SendAsync` envia conteúdo textual ao endpoint local OpenAI-compatible; não é um modelo multimodal binário. A primeira fase deve anexar e extrair texto/metadata suportados, e só enviar imagem/áudio/vídeo diretamente quando uma capability/modelo real suportar isso.
- `ComfyUiLocalService.QueueImageGenerationAsync` e `QueueWanTextToVideoAsync` retornam somente `prompt_id`; não consultam history nem fazem download via `/view`. A interface atual informa que o arquivo ficará na pasta do ComfyUI, sem incorporá-lo à biblioteca. Isso é uma lacuna funcional prioritária do lote FIO-3.
- FIO-1 implementado na branch Principal: novo `AiStudioAttachmentStore.cs`, inclusão no OfflineTests e casos para PNG por assinatura, SHA-256, manifesto sidecar, IDs exclusivos, rejeição de conteúdo incompatível/executável, limite de tamanho e WAV RIFF. O store copia para pasta local, mantém nome sanitizado e não executa nem renderiza anexos.
- Limite do FIO-1: assinatura/allowlist é triagem inicial, não antivírus, parser completo nem garantia de arquivo benigno; não extrai ZIP, não interpreta documentos, não implementa UI, upload/chat multimodal ou download de geração ainda. Não usar a saída como prova de decodificação ou de capacidade do motor.
- Commit funcional: `38e38dd2d0e2c0699f132c62b82953d7d6fb69f5`. CI #3507 / run 48609777032 foi criado como PENDING no primeiro check; #3506 / run 48607553669 ainda estava em build no check imediatamente anterior. Aguardando CI #3507 para declarar compilação/testes aprovados.
- Próximos lotes: FIO-2 anexos e prévia no chat/pesquisa com extração segura compatível com Qwen local; FIO-3 fechar ComfyUI history/`/view` e importar artefato final; depois capacidades por agente/projetos e portagem seletiva Equipe. Não alterar layout, player, projeção, sync manual, Android/APK ou main.


## FIO-3 — recuperação e download de outputs ComfyUI (10/12/2026)
- Implementação aditiva: `ComfyUiOutputManifestParser.cs` interpreta apenas outputs finais `type=output`, valida prompt ID, nome/subpasta sem traversal e extensão permitida; ignora temporários e tipos perigosos.
- `ComfyUiLocalService.RetrieveGeneratedArtifactsAsync` consulta `/history/{prompt_id}`, recupera bytes por `/view` e importa cada arquivo para o armazenamento local FIO-1 com assinatura/MIME inicial, limite e SHA-256.
- Painel de geração de Imagens/Vídeos ganhou lista de artefatos, botão para recuperar depois de a tarefa terminar e botão para salvar/baixar em local escolhido pelo usuário. A geração ainda é executada no ComfyUI local; a interface não declara conclusão até recuperar o arquivo.
- Teste parser cobre imagem/vídeo, rejeição de traversal, temporários e extensões não permitidas. Não há teste end-to-end contra uma instância real do ComfyUI nesta rodada; a recuperação real permanece pendente de smoke test com backend ativo.
- Commits: implementação FIO-3 `6d18f45fbb8c2520d6a74ebe3e609a68d10d2fde`; correção de literais/linhas `da783eb6cd7687a2516158c2f9c2aba1950ff0a9`; controles de UI `bd74a826124261da77aeac4fa783513e6526f783`. Os runs #3508–#3510 foram cancelados/supersedidos pela fila de concorrência antes de iniciar; #3511 / run 48610588839 está PENDING no último check. Run #3507 / 48609777032 ainda valida FIO-1 e estava executando testes offline Windows.
- Próximo: não empilhar commits até #3511 iniciar; analisar falhas dos testes/build e corrigir; depois FIO-2 (anexos no Chat/Pesquisa com extração textual suportada) e ampliar entradas por agente. Não afirmar que Chat Qwen3 local já entende imagem/áudio/vídeo diretamente.
