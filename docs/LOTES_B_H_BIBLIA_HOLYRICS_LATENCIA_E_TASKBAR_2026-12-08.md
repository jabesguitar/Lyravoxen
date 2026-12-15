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

## Atualização técnica — causa adicional do flash e foco (09/12/2026)

### Helper de retorno de foco encontrado

A chamada `BringToFrontAsync()` em `MainWindow.xaml.cs` é implementada em `MainWindow.QuickBible.cs` nas duas variantes. Após cada `ShowBibleVerseAsync`, agenda duas tentativas separadas por 300 ms e 800 ms. Cada tentativa:
- chama `NativeWindows.SendToBack` para janelas com título Apresentação Rápida/Quick Presentation;
- normaliza a janela Lyravoxen se minimizada;
- modifica `Topmost` temporariamente e volta ao valor dependente de `_pinnedOnTop`;
- chama `Activate()`;
- chama `BibleSearchBox.Focus()`.

Isso confirma disputa/reativação de foco repetida no caminho de cada versículo e é uma causa provável adicional do flash da barra. Não demonstra sozinho a causa exata da barra nas telas externas; requer teste com Holyrics aberto em dois monitores.

### Fato adicional de permissão

`HolyricsClient.RequiredActions` exige `GetCurrentQuickPresentation` e `CloseCurrentQuickPresentation`, além de `ShowVerse`, mesmo que o cliente esteja apenas enviando um versículo. `ShowBibleVerseAsync` então executa a limpeza em cada chamada. A primeira verificação HTTP, a segunda verificação HTTP, a enumeração Win32 e o atraso de 140 ms podem somar latência; as permissões parciais são atualmente tratadas como fallback para limpeza nativa.

### Direção de correção por lotes

- **B1 (foco):** remover ativação Topmost/Activate por tentativa a 300/800 ms de cada versículo; manter uma política de foco não intrusiva, sem alterar foco caso operador esteja digitando em outra área. A seleção e projeção da Bíblia continuam sem depender do foreground da janela principal.
- **B2 (limpeza):** instrumentar cada fase de limpeza e envio; evitar a consulta HTTP duplicada e o delay fixo se a janela rápida já foi encerrada e não há janela nativa residual. Preservar fallback WM_CLOSE quando API não permite.
- **B3 (reuso):** estudar fluxo de apresentação normal/quick session e ActionNext/Previous/GoToIndex apenas após confirmar comportamento da API instalada. Documentação pública lista navegação de apresentação atual e Quick Presentation separadamente; não comprova que `ShowVerse` possa ser atualizado in-place.
- **B4 (taskbar):** inspecionar `HWND`, título, classe, PID, owner e estilo das janelas Holyrics em ambiente real. Não alterar estilos de janelas do Holyrics nem esconder globalmente a barra do Windows.

Referências: Holyrics Features (versículos e Quick Presentation) https://holyrics.com.br/tips/features.html ; API-Server Presentation Control (ActionNext/Previous/GoToIndex e lifecycle) https://deepwiki.com/holyrics/API-Server/4.5-presentation-control ; Holyrics Actions (`presentation_next`, `presentation_previous`, `presentation_go_to_index`) https://github.com/holyrics/jslib/blob/main/doc/pt/HolyricsActions.md ; Microsoft SetForegroundWindow https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setforegroundwindow .

### Estado desta atualização

Diagnóstico estático avançado concluído. Nenhuma alteração funcional dos lotes B/H enviada ainda. U4b segue concluído e CI dupla verde. Próximo patch deve ser pequeno, comum às duas variantes e com preservação dos layouts.
## B1/H1 — alteração de foco enviada; validação CI em andamento (09/12/2026)
- Removida somente a chamada pós-projeção a BringToFrontAsync em MainWindow.xaml.cs. O método permanece no código, mas sem chamadas nesse caminho; não alterar o PinTop manual. XAML/layout intocados.
- Ajuda foi atualizada nas duas variantes para manter a explicação original de limpeza de quick presentations/permissões e acrescentar que Lyravoxen preserva o foco atual sem reativar a janela automaticamente.
- Principal: commit funcional `94b8ad0ec0c0a07e35e178905ce52cdee28122b1`, commit Ajuda atualizado `9cbe418f41f8064ce966ee58a7053ffc40ffca9d`; run #3101 / 48193250216 em andamento, último estado Worker/testes offline em execução.
- Equipe: commit funcional `a3950d4b6562d5ab95f359d3436a8a3b41c15894`, commit Ajuda `501b38dbb7fc182fb1a6faa752930d56f0f31379`; run #3102 / 48193256495 em andamento, Worker em execução.
- Runs #3098/#3099 falharam por causa de lint: Principal Ajuda tinha perdido a frase de prevenção de quick windows/permissões; Equipe U3b tinha atributos MarshalAs/StructLayout não reconhecidos por csharp_lint.py. Ajuda restaurada com conteúdo compatível; lint recebeu commit independente 'recognize standard interop attributes'. Builds finais ainda pendentes.
- Nenhum teste real com Holyrics/multimonitor foi feito. Mudança apenas elimina a reativação repetida do Lyravoxen, não prova que o Holyrics não pisque por abrir sua quick presentation. Lotes B2/H2 continuam pendentes.
## 09/12/2026 — B1/H1 foco não intrusivo validado por CI nas duas variantes
- Correção: removida a chamada a BringToFrontAsync após cada ShowBibleVerseAsync. Isso evita duas tentativas atrasadas de trazer o Lyravoxen à frente (300 ms e 800 ms), alternar Topmost/Activate e forçar foco ao campo Bíblia. Método auxiliar permanece sem chamadas nesse fluxo; XAML e layout não foram alterados.
- Ajuda manteve a explicação de GetCurrentQuickPresentation, CloseCurrentQuickPresentation, fallback de janelas rápidas, permissões do token e proteção contra acúmulo; acrescenta a preservação do foco do operador.
- Principal run #3101 / 48193250216 / SHA 9cbe418f41f8064ce966ee58a7053ffc40ffca9d: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Principal artefatos não expirados: x64 16231909023, 88,148,093 bytes, SHA-256 6a74662625d9ebdc5238ffb1d0a676df556b3c3201a09f9ceaf0430d4583c335; portable 16233915634, 88,145,803 bytes, SHA-256 c4be925098be4f625f35cce1f2b10bf3c28caf5be79fb5e247000f88908edf76; installer 16233290786, 62,649,436 bytes, SHA-256 10cfc448057a0a75664548293579b44cce5229b1a2c22e022352e66e5d457e49.
- Equipe run #3102 / 48193256495 / SHA 501b38dbb7fc182fb1a6faa752930d56f0f31379: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Equipe artefatos não expirados: x64 16231889091, 88,174,894 bytes, SHA-256 73a686edfc75fab0ed1dabc045840138884ad22a6c44ba9249c693f245aab2b8; portable 16231014823, 88,172,029 bytes, SHA-256 5feaedda167390fc9b353758e830a2adf139e9bcd188ba470ca065dda2c4ebf6; installer 16234030381, 62,660,930 bytes, SHA-256 3719377a60dc0407752f4ef42f3cdc5fbeefd0324eba006e6ebd7fb992688353.
- CI validou Help coverage, lint C#, testes offline, Qwen3 offline, AI parity, assets/worker, WhisperX evaluator, Worker Playwright (formulário e remoto móvel), build Windows, verificação uBlock/GPL, timeline e pacote/instalador.
- Limitação: não houve teste físico Holyrics + duas telas. A alteração elimina o re-foco do Lyravoxen, mas não prova que ShowVerse não ative a janela rápida do próprio Holyrics. B2 (latência HTTP/Win32) e H2/H3 (HWND/tela externa) continuam pendentes. Score musical continua 92/100.
## B2 — fast path sem apresentação rápida e telemetria pré-registrados (09/12/2026)

### Mudança planejada
- Adicionar medição monotônica por fase em ShowBibleVerseAsync: espera do gate, consulta inicial, CloseCurrentQuickPresentation, enumeração/WM_CLOSE, espera de drenagem, verificação residual e ShowVerse. Registrar somente milissegundos/contagens/status; nunca token, URL com token nem conteúdo da Bíblia.
- Se GetCurrentQuickPresentation responder sucesso indicando `data` vazio e `NativeWindows.CountQuickPresentationWindows()` for zero, encerrar limpeza imediatamente: não chamar CloseCurrentQuickPresentation, não aguardar os 140 ms e não repetir a consulta GET.
- Se a API indicar apresentação ativa ou se existirem janelas nativas, manter o caminho completo de encerramento e confirmação, inclusive fallback de token sem permissão e erro se restarem janelas após o limite de segurança.
- Não reduzir ainda a espera do caminho em que há janela ativa; os 140 ms só podem ser removidos do caso comprovadamente vazio. Não alterar ShowVerse, `quick_presentation=true`, versão bíblica ou estado da interface.
- Criar testes de política pura para `apiEmpty && nativeCount==0` (fast path), API ativa, janela nativa residual, API sem permissão e estado inválido; verificar contagem de round-trips/delays em um executor testável ou abstração dedicada.

### Telemetria
- Medir `gate_wait_ms`, `api_probe_ms`, `api_close_ms`, `native_close_ms`, `native_drain_wait_ms`, `api_verify_ms`, `show_verse_ms`, `total_ms`; contagem de `WM_CLOSE`, número de janelas antes/depois, se a API estava autorizada e caminho escolhido.
- Não incluir token, host completo, URL, referência de versículo nem conteúdo bíblico em logs.

### Limites e aceite
- Uma consulta API + uma enumeração Win32 no caso sem quick presentation; zero delay fixo e nenhuma segunda consulta nesse fast path.
- Caso ativo preserva a limpeza existente e não permite sobreposição/acúmulo de janelas.
- Build/Worker SUCCESS em ambas as variantes; teste físico deve comparar pelo menos 20 trocas de versículo com a versão anterior, observando latência mediana/P95, janelas rápidas e taskbar.
- Não declarar bug resolvido apenas com CI: a confirmação de latência e taskbar depende de Holyrics em execução e dois monitores.
## B2 — fast path e telemetria Holyrics enviados (09/12/2026)
- `HolyricsClient.ShowBibleVerseAsync` agora mede gate wait, consulta API, fechamento, Win32, espera de drenagem, verificação residual, ShowVerse e duração total via Stopwatch. Logs incluem somente tempos, status/caminho e contagens; não incluem token, host/URL, referência bíblica ou texto.
- Novo fast path: quando GetCurrentQuickPresentation responde sucesso com data vazia e CountQuickPresentationWindows()==0, retorna `empty_fast_path` sem CloseCurrentQuickPresentation, WM_CLOSE, espera fixa de 140 ms nem segunda consulta GET.
- Caminho com apresentação ativa conserva fechamento API, fechamento nativo, pausa/checagem, fallback nativo para 401/403 e limite MaxQuickPresentationsToClose. ShowVerse continua `quick_presentation=true`; sem alteração de layout.
- Arquivo idêntico nas duas branches; novo SHA `59419412a23c13fa5380dc9ef7151cc0020bd5b0`.
- CI pendente nos dois branches. Ainda sem teste físico Holyrics; fast path só reduz overhead quando não há quick window antes do envio. Em fluxo de troca contínua pode permanecer uma quick window ativa, então o ganho steady-state ainda precisa ser medido e a estratégia de reuso continua futura.
## B2 — fast path de Bíblia e telemetria validado por CI nas duas variantes (09/12/2026)
- Principal #3105 / run 48195211341 / SHA 8e9cb045d6c18d00cbccbae11d6f760e68238f9f: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Principal artefatos: x64 16233207163 / 88,151,574 bytes / SHA-256 c32dfd680b6e2c71172d3b31d01a307791696f5c37406a8ebddfd011a7e05b44; portable 16232777639 / 88,150,094 bytes / SHA-256 b1bb499bb0e3edf438442760a28b05172518b50f4ec41c6fc0da1df716166d8e; installer 16234791465 / 62,652,038 bytes / SHA-256 6a446a44ffae0a2ae6fcb13a3b28dd039ade59cb4e7f38184bf0fd812320f3d8.
- Equipe #3106 / run 48195219585 / SHA fba1d7b531af30740608950e1cc69558f2ec4920: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Equipe artefatos: x64 16233463805 / 88,177,619 bytes / SHA-256 9ff67f4f11f74d7965340eb65dbed252eb7cbf12d98e0a78ff43a049a5186461; portable 16234461060 / 88,173,803 bytes / SHA-256 1a824db38dea9c565d5d4d88066a1448b148bfe1ffec0c6e87478ba018ef3444; installer 16232742869 / 62,663,538 bytes / SHA-256 7a8cc633e96906bb9e0ad323659d3e0a56c08a3118118e5997efb723b360d577.
- Implementado no mesmo HolyricsClient nas duas variantes: telemetria Stopwatch por fase sem segredos/conteúdo bíblico e fast path `empty_fast_path` somente quando API válida declara vazio e a contagem nativa é zero. Nesse caso não executa close, WM_CLOSE, espera 140 ms nem segunda consulta. Quando há estado ativo/desconhecido, o fallback de limpeza/segurança permanece.
- Primeiro build #3103/#3104 falhou só pela omissão do `using System.IO`; correção em `8e9cb045...` e `fba1d7b...`; runs #3105/#3106 passaram em CI.
- Limite: sem teste físico Holyrics, não há medida de ganho em troca sequencial enquanto quick presentation permanece ativa. A taskbar ainda não tem aceite multimonitor. B2 CI concluído, validação funcional no PC ainda pendente.
- Prioridade retomada agora: IA/sincronismo musical N7.1–N7.5. A regra de não regressão do usuário é mandatória: não substituir engines/fluxos funcionais; implementar aditivamente em shadow, preservar offline/fallback, sem promover cues nem alterar player/UI.
## V7 — nova evidência física e mudança de modo bíblico — 15/12/2026
- Três vídeos analisados por amostragem; referência 18.11.02 mostra transições contínuas; 18.11.14 evidencia retorno ao fundo principal e barra do Windows entre versículos; 18.11.36 mostra barra após saída. B1/B2 não eliminam o problema físico.
- Fonte oficial: https://github.com/holyrics/API-Server#showverse documenta quick_presentation opcional (padrão false), modo popup retorna à apresentação anterior quando encerrado. O caminho anterior fechava cada popup antes de enviar o próximo. Alteração: usar apresentação bíblica normal (substitui a apresentação anterior), sem mudar a saída musical; preservar validação HTTP, gate, versão, referência, limpeza residual e fast path quando vazio. Nenhum SetForegroundWindow, Topmost adicional ou alteração global de taskbar. Ajuda local e orientação Controle Remoto atualizadas; o remoto já utiliza o mesmo comando.
- Teste de contrato no CI existente: modo normal apenas no caminho bíblico, preservação da limpeza explícita de ambos os modos, proteção de foco e caminho de letras. Não é mock de comportamento da versão instalada. Aceite físico: 20 transições para frente/trás, capítulo e versão, limpar, PC/remoto, dois monitores; nenhum quadro da área de trabalho durante trocas e nenhuma barra/ícone piscando, medir mediana/P95. Se persistir, investigar sessão de capítulo com ActionNext/Previous e estado confirmado; sem forçar estilos de janelas de terceiros. Não promover etapa musical por este lote.
