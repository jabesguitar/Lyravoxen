# COMANDO DE RETOMADA — LYRAVOXEN IA HÍBRIDA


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


## Retomada 08/12/2026 — estado e prioridades
- Baseline builds: Principal 3110863 / run 48145440053 SUCCESS; Equipe ed905ed / run 48145451166 SUCCESS.
- SYNC-S1: identidade de seção/ocorrência adicionada ao LyricOccurrenceIndexer; a primeira CI revelou falha real do parser de cabeçalhos e o parser foi corrigido. Ver SHAs e situação exata em RETOMADA_ATUAL.md.
- Não declarar validação final até build Windows completo no SHA atual de cada branch. Equipe run #3025 estava em build Windows; Principal precisa CI para HEAD 258e111.
- Próximo lote: propagar SectionLabel até o resultado de alinhamento e cobrir refrões repetidos em teste de parser end-to-end.
- Em seguida: smoke test de inferência real do chat local Qwen3, incluindo histórico e execução sem internet após instalação; depois Qwen3-ASR/ForcedAligner e orquestração com mVocalToolkit/Turbo-Lyrics.
- Não alterar main, não fazer merge, não misturar variantes nem alterar geometria. Score musical permanece 92/100 até evidência acústica PT-BR e aceite físico Windows/Holyrics.


## Retomada 08/12/2026 — duas variantes com chat local real
- Principal #3030 / run 48154056945 / SUCCESS: inferência real Qwen3 0.6B, hashes de runtime/modelo confirmados, resposta LYRAVOXEN_LOCAL_OK e histórico recuperado.
- Equipe #3032 / run 48154776947 / SUCCESS: mesmo teste real aprovado e artefatos Windows/portable/installer gerados.
- Turbo-Lyrics Windows CPU model-load SUCCESS nas duas variantes: runs 48152625495 e 48152679925.
- Principal #3033 executa agora o teste de chat com saída externa bloqueada. Repetir na Equipe após a CI da Principal.
- Próximo lote SYNC-S3: propagar identidade de ocorrência até WordCue e comparar por WordIndex/SectionIndex para impedir deslocamento de refrões repetidos; LCS somente como fallback legado; NeedsReview permanece ativo.
- Score musical permanece 92/100 até benchmark acústico PT-BR e aceite físico Windows/Holyrics.


## Correção de retomada — SYNC-S3 e firewall offline
- Completar propagação do contrato existente SectionId/OccurrenceId/Layer na Equipe e portar para Principal.
- LyricOccurrenceIndexer gera IDs estáveis; parsers Turbo/mVocal propagam; comparator usa SectionId+OccurrenceId+Layer+token; router preserva os campos.
- Teste J23: primeira ocorrência repetida ausente, segunda corretamente pareada; Layer divergente rejeitado.
- Principal #3033 falhou apenas na notação de RemoteAddress; #3034 valida CIDR. Repetir na Equipe após aprovação.
- Não marcar operação offline estrita como concluída antes do firewall test passar.
- Score musical permanece 92/100.


## Retomada 08/12/2026 — offline e SYNC-S3
- Principal #3035 / run 48157631054 SUCCESS: bloqueio de saída externa para llama-server.exe/dotnet.exe/pwsh.exe, probe externo bloqueado e inferência local Qwen3 aprovada (LYRAVOXEN_LOCAL_OK).
- Artefatos Principal: Windows 16213847209; portable 16214642850; installer 16213772354.
- Equipe ainda precisa repetir o teste offline estrito.
- SYNC-S3 está em validação na Principal: commit 167307eb, Windows build #3036 e Turbo-Lyrics CPU #26 em andamento. Replicar na Equipe após aprovação.
- Contrato: SectionId/OccurrenceId/Layer; parser mapping por referência; comparator por ocorrência; shadow router preserva campos; NeedsReview permanece obrigatório.
