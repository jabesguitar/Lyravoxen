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
