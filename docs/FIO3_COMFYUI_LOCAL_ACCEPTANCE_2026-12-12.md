# FIO-3 — Aceite prático local do ComfyUI (12/12/2026)

## Objetivo
Validar a aba **Projetos** do Estúdio IA contra uma instância ComfyUI real, sem fixtures HTTP, sem servidor simulado e sem interromper jobs em execução. Este aceite cobre geração de imagem/vídeo, persistência, refresh, recuperação de artefatos, retry e cancelamento seguro.

## Pré-requisitos
- Lyravoxen Principal atualizado para o build do commit `d95a88241f0af6f809a43430ec0de4815c26f7d0` ou posterior.
- ComfyUI local acessível em `http://127.0.0.1:8188`.
- Modelo de imagem instalado e selecionável no ComfyUI.
- Workflow Wan 2.1 1.3B e dependências de vídeo instalados para o caso de vídeo.
- Espaço livre suficiente na pasta de saída do ComfyUI.
- Não usar workflows de terceiros não revisados; não habilitar execução remota.

## Caso A — imagem
1. Abrir Lyravoxen → Assistente IA → Imagens.
2. Selecionar um checkpoint instalado e enviar um prompt simples e não sensível.
3. Confirmar que o ComfyUI recebe o job e que o Lyravoxen mostra o identificador externo.
4. Abrir Projetos → Atualizar histórico.
5. Confirmar tipo IMAGE, engine ComfyUI, modelo, prompt, ID externo e estado coerente.
6. Aguardar o estado COMPLETED; selecionar o job e clicar Recuperar arquivos.
7. Confirmar que o artefato aparece no histórico com caminho local e que pode ser visualizado/aberto pela área de anexos.
8. Reiniciar o Lyravoxen e confirmar que a tarefa e seus logs continuam no histórico.

## Caso B — retry
1. Selecionar uma tarefa IMAGE concluída ou falha.
2. Clicar Repetir tarefa.
3. Confirmar que um novo ID externo é criado.
4. Confirmar que a tarefa original permanece no histórico, sem sobrescrita.
5. Atualizar o histórico e recuperar o artefato da nova execução.

## Caso C — cancelamento pendente
1. Enfileirar uma geração quando houver outro job ocupando a execução, de modo que o novo item permaneça PENDING.
2. Em Projetos, selecionar o job PENDING e clicar Cancelar pendente.
3. Confirmar que o item desaparece da fila pendente do ComfyUI e que o histórico confirma `cancelled`.
4. Confirmar que o Lyravoxen só marca CANCELLED após essa confirmação explícita.

## Caso D — proteção de job em execução
1. Enfileirar uma tarefa e aguardar que entre em RUNNING.
2. Confirmar que Cancelar pendente fica desabilitado para esse item.
3. Confirmar que o Lyravoxen não chama interrupção global e não afeta outro workflow.
4. Se o job passar de PENDING para RUNNING entre a leitura e o pedido de cancelamento, confirmar que o estado final é reconsultado e o app não declara cancelamento.

## Caso E — vídeo (quando Wan estiver instalado)
1. Abrir Assistente IA → Vídeos e enviar um prompt de teste.
2. Confirmar job Wan 2.1 no histórico de Projetos.
3. Aguardar COMPLETED, recuperar arquivo final e validar que o artefato é um vídeo reproduzível.
4. Reiniciar o Lyravoxen e confirmar persistência de estado, logs e caminho do vídeo.

## Evidências a registrar
- Versão do Lyravoxen e commit.
- Versão do ComfyUI e modelo/checkpoint utilizado.
- Tipo de tarefa, prompt de teste e ID externo (não incluir prompts privados).
- Estados observados e timestamps.
- Caminhos dos artefatos e SHA-256 dos arquivos recuperados.
- Logs de retry e cancelamento.
- Confirmação de que um job RUNNING não foi interrompido.

## Critérios de aprovação
- Todos os jobs permanecem no histórico após reiniciar o aplicativo.
- Estados PENDING/RUNNING/COMPLETED/FAILED/CANCELLED correspondem ao estado real do ComfyUI.
- Retry cria novo job e preserva o original.
- Artefatos recuperados têm conteúdo e hash verificáveis.
- Cancelamento só é confirmado com estado terminal explicitamente CANCELLED.
- Job RUNNING nunca é interrompido por ação de cancelamento da aba Projetos.
- Nenhuma ação altera timeline ativa, cues, projeção, player ou layout Principal.

## Limite
Os testes de CI #3913/#3914 validam contratos, persistência e respostas HTTP simuladas. Eles não substituem este aceite contra ComfyUI e modelos reais instalados no computador de teste. O FIO-3 só pode ser marcado como concluído após evidência real registrada.
