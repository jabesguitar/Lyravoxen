# Estúdio IA — Especificação visual e prévia

Data: 2026-12-08
Status: conceito visual apresentado; shell implementado em código; validação de build pendente.

## Referência visual
A imagem gerada em 2026-12-08 nesta conversa é uma prévia conceitual de alta fidelidade, não um screenshot capturado do executável e não representa motores já instalados/ativos. A imagem mostra nomes/estados ilustrativos. A aplicação real deve mostrar o estado verdadeiro de cada motor e esconder indicadores não confirmados.

O screenshot antigo da aba IA não foi recuperado como arquivo verificável nesta conversa. O código anterior foi localizado em `MainWindow.AiQuickPanel.cs`; a versão anterior era um painel compacto com pesquisa local, WebView2 e preparação WhisperX. A nova prévia amplia esse espaço sem substituir as telas principais.

## Estrutura visual

### Cabeçalho
- Marca Lyravoxen e identidade azul/ciano.
- Título “Estúdio de Inteligência Artificial do Lyravoxen”.
- Status de conectividade e estado local.
- Acesso direto a Atualizações e Central de Modelos.

### Navegação lateral
- Chat IA / Conversa geral.
- IA Musical.
- Gerar Imagens.
- Gerar Vídeos.
- Animações.
- Pesquisa Inteligente.
- Estúdio de Projetos.
- Gerenciar Modelos.

### Workspace central
- Área ampla para conversa/prompt e pesquisa.
- Ferramentas rápidas para identificar música, criar letra, imagem e vídeo.
- Preview/resultado separado do histórico.
- Player, waveform, timeline ou canvas conforme o tipo de projeto.
- Fila de tarefas com progresso, cancelamento, logs e repetição.
- Comandos e mensagens em português brasileiro.

### Painel de motores
- Motor, versão instalada e versão upstream.
- Estado: disponível, não instalado, atualização disponível, incompatível ou bloqueado.
- Compatibilidade CPU/GPU/RAM/VRAM.
- Licença e fonte do modelo.
- Atualizar, preparar, validar, ativar e reverter — ações só aparecem quando suportadas e seguras.

### Painel inferior
- Sincronização automática.
- Pré-processamento da próxima música.
- Pedidos automáticos.
- Projeção inteligente.
- Verificação de coerência.
- Fila de processamento e indicadores CPU/RAM/GPU/cache.

## Diferenças entre variantes
- Principal: navegação lateral do Estúdio IA à esquerda, workspace à direita.
- Equipe: navegação lateral do Estúdio IA à direita, workspace à esquerda, mantendo o padrão dos botões principais desta variante.
- Ambas compartilham a mesma lógica e os mesmos motores; somente a posição do rail acompanha o layout.

## Estado funcional real (não confundir com a imagem conceitual)
- Navegação e painéis: implementados, aguardando CI/build.
- IA Musical: preparação WhisperX, pesquisa da biblioteca e bancada de alinhamento local mVocalToolkit.
- Pesquisa: WebView2 integrado com pesquisa geral, música/letras, Bíblia e navegação por endereço.
- Imagens: envio real de workflow padrão para ComfyUI local, se o servidor e checkpoint estiverem instalados.
- Vídeos: workflow Wan 2.1 1.3B inicial para ComfyUI local, se nós e pesos oficiais estiverem presentes.
- Motores: diagnóstico de hardware, mVocalToolkit local e lista de tecnologias.
- Atualizações: consulta GitHub/Hugging Face, cache de consulta e download staging de GitHub release asset com SHA-256 publicado.
- Ainda pendentes: geração de animação avançada, importação de resultados de alinhamento ao vivo, ativação/rollback de updates, TUF/Sigstore, instalação automática de modelos HF e persistência completa de jobs/projetos.
