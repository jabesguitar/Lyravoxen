> Protocolo de continuidade: leia e siga [AGENTS.md](../AGENTS.md) antes de continuar.

# Lotes B/H — Bíblia, latência Holyrics e barra de tarefas

**Data:** 08/12/2026  
**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branches:** `feature/ai-sync-original-left` e `feature/ai-sync-equipe-right`

## Pedido do usuário

O usuário relatou atraso perceptível ao navegar de um versículo para outro na Central Bíblica, suspeitando da sincronização/comunicação Lyravoxen ↔ Holyrics. Relatou também que, quando o Holyrics é acionado, seu botão pisca na barra de tarefas do Windows e a barra acaba aparecendo nas telas externas destinadas à projeção. Solicitou implementação em lotes e progresso máximo possível sem reiniciar etapas concluídas.

## Base de execução confirmada

- Principal: Windows build #3087, run `48188193448`, commit `01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6`, SUCCESS.
- Equipe: Windows build #3086, run `48188137695`, commit `a343684c9527158b8e9351a0a1f2dec2fabb29da`, SUCCESS.
- Nos dois runs, jobs `cloud-worker-tests` e `build` terminaram SUCCESS; três artefatos por variante publicados.
- HEAD das branches já avançou em commits documentais de U4b; run #3087 continua sendo a última compilação funcional aprovada que o usuário enviou, não necessariamente o HEAD documental atual.

## Auditoria técnica confirmada

### Caminho de navegação

No código Principal, `MainWindow.xaml.cs`:

- `QueueBibleSelectionProjection` inicia um debounce fixo de 110 ms.
- `StepBibleVerseAsync` altera a seleção e chama `ProjectBibleSelectionAsync` no mesmo capítulo; ao cruzar capítulo, primeiro chama `ReloadBibleChapterTextAsync` e depois projeta.
- A saída de fonte Holyrics chama `_holyrics.ShowBibleVerseAsync(referenceText, source.Id)`.
- Após sucesso, chama `BringToFrontAsync`; a implementação desse helper ainda precisa ser localizada/entendida antes de mudar foco.

### Caminho atual no HolyricsClient

Em `src/Lyravoxen.Desktop/Integration/HolyricsClient.cs`:

- `ShowBibleVerseAsync` serializa a operação com `QuickPresentationGate`.
- Antes de enviar `ShowVerse`, chama `CloseAllQuickPresentationsAsync`.
- A limpeza pode consultar `GetCurrentQuickPresentation`, fechar via `CloseCurrentQuickPresentation`, enviar `WM_CLOSE` a janelas nativas com título Apresentação Rápida/Quick Presentation, esperar 140 ms e contar janelas restantes.
- O ciclo pode repetir até 24 vezes; também pode consultar estado mais de uma vez.
- Só depois a ação `ShowVerse` é enviada com `quick_presentation=true`.

Esse fluxo de várias chamadas HTTP/Win32 + espera fixa antes de cada versículo é candidato forte para o lag. O fato de criar/fechar janelas rápidas sucessivamente também pode contribuir para a cintilação/ativação, mas isso ainda precisa ser confirmado no ambiente real. Não afirmar causa única sem telemetria e teste físico.

### Janelas e foco

- `src/Lyravoxen.Desktop/Services/NativeWindows.cs` enumera janelas visíveis e envia `WM_CLOSE` às apresentações rápidas; não fecha diretamente a janela principal do Holyrics.
- Não foi encontrada nesta auditoria a implementação de `BringToFrontAsync`, embora exista a chamada na projeção bíblica. Procurar em arquivos parciais, referências, classes-base/geradas ou corrigir chamada após localizar.
- Não usar `SetForegroundWindow` às cegas: Windows restringe ativação de primeiro plano e pisca o botão da tarefa quando o processo não pode assumir o foreground. Manter o foco do operador e não forçar foreground em cada versículo.

## Lotes planejados

### B — Latência e navegação Bíblia

- **B1 Diagnóstico:** medir separadamente seleção/debounce, HTTP `GetCurrentQuickPresentation`, `CloseCurrentQuickPresentation`, limpeza nativa, atraso fixo, `ShowVerse` e retorno. Registrar duração sem gravar token nem conteúdo sensível.
- **B2 Caminho rápido:** quando nenhuma apresentação rápida existir, evitar chamadas de fechamento/consultas repetidas desnecessárias. Manter serialização, timeout, erros e fallback.
- **B3 Atualização contínua:** confirmar a semântica suportada pelo Holyrics instalado para atualizar um versículo sem destruir/recriar a janela. Implementar sessão reutilizável somente com evidência de compatibilidade. Caso a API não permita atualização direta, estudar alternativa baseada em apresentação normal e navegação por índice apenas se suportada pela API e pela tradução/tema.
- **B4 Navegação:** preservar navegação rápida de versículos, tratar comandos rápidos sem perder o último comando, evitar projeções antigas chegarem depois das novas e manter transição de capítulo correta.
- **B5 Saída:** fechar apresentação rápida explicitamente ao limpar/encerrar a sessão bíblica, não antes de cada versículo.

### H — Holyrics, janela e barra de tarefas

- **H1 Telemetria:** mapear títulos/classes/estilos, HWND, owner, visibilidade e transições de janelas rápidas/principal em ambiente Windows de teste.
- **H2 Ativação sem roubar foco:** identificar a origem da ativação; evitar foreground forçado e callbacks que tragam o Holyrics/Lyravoxen à frente a cada versículo.
- **H3 Janelas auxiliares:** avaliar configuração de janela não ativável/sem botão de tarefa apenas quando o Lyravoxen for proprietário da janela. Não tentar mudar estilo de uma janela nativa do Holyrics sem confirmação de compatibilidade.
- **H4 Multi-monitor:** preservar tela cheia e conteúdo de projeção, garantindo que barras de tarefas não sejam visíveis na tela de saída; não esconder a taskbar globalmente ou alterar preferências do Windows como workaround.
- **H5 Teste físico:** dois monitores externos/internos, tarefa automática/manual, clique, teclas, navegação rápida, limpar e encerrar.

### Q — Qualidade e paridade

- Portar mudança comum para Principal e Equipe seletivamente, sem trocar arquivos XAML nem alterar a posição/identidade dos layouts.
- Acrescentar testes puros de política/estado e testes de regressão em cada branch, respeitando diferenças dos projetos de testes.
- Validar Worker + build Windows em ambas, revisar diffs e gerar os artefatos de cada versão.
- Não declarar resolvido o piscar nem o lag enquanto o teste físico com Holyrics e múltiplas telas não for aprovado.

## Restrições

- Não alterar `main`; não fazer merge.
- Não substituir nem redesenhar layouts Principal/Equipe.
- Não tocar em player, áudio, fila, Pedidos, biblioteca offline, Worker, Android ou projetos externos a menos que uma dependência comprovada exija o menor patch possível.
- Manter o score de sincronismo musical em 92/100; estes lotes não validam precisão acústica.
- Atualizar Ajuda apenas se o fluxo funcional realmente mudar.

## Evidências externas usadas

- Holyrics descreve a Bíblia, a seleção rápida de referência e a apresentação automática de versículos: https://holyrics.com.br/tips/features.html
- Microsoft documenta restrições de `SetForegroundWindow` e o flash da barra quando o processo não pode assumir o primeiro plano: https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setforegroundwindow

## Estado inicial deste registro

- Pré-registro feito antes de qualquer código funcional.
- Diagnóstico do fluxo estático concluído; implementação ainda não enviada.
- Próxima ação: confirmar o helper de ativação/foreground e examinar a API e testes atuais; depois executar o menor patch de desempenho sem remover o fallback de segurança.
