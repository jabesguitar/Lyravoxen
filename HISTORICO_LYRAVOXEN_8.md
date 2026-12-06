# Lyravoxen — histórico e estado do projeto

> Gerado automaticamente para você não perder o contexto se os tokens acabarem.
> Cole este arquivo numa conversa nova e peça para continuar de onde parou.

## 1. Projeto
- App Windows (.NET 8, WPF) **Lyravoxen**: toca YouTube, sincroniza letras, projeta (tela própria e Holyrics) e tem a aba Bíblia.
- Repositório: https://github.com/jabesguitar/Lyravoxen — trabalho na branch `feature/integrated-bible-microphone-holyrics` (PR #9). A `main` está desatualizada.
- Reconhecimento de voz: Whisper.net (runtime sem AVX, para PCs antigos). Letras: LRCLIB. Bíblia: API do Holyrics (`pt_arc`) + leitor local (midvash).
- Quem compila e testa: GitHub Actions (aba **Actions**). No ambiente do Claude **não há .NET**: nada foi compilado lá.

## 2. Regras do usuário
- Economizar tokens; ele não envia imagens. Respostas curtas.
- Quando os tokens estiverem acabando: reunir tudo em Markdown (este arquivo).
- Quer qualidade profissional: nada com cara de rascunho.
- **Teste único**: ele não quer instalar a cada etapa. O Claude faz todas as etapas, revisa o código por leitura e entrega **uma lista só** do que ele precisa fazer; os erros do teste voltam todos de uma vez.
- Sempre atualizar este arquivo com o relatório de tudo que foi feito.

## 3. Como aplicar um ZIP de alterações
1. Descompactar. 2. GitHub → branch acima → **Add file → Upload files**. 3. Arrastar as pastas `src` e `tests` (substitui só os arquivos do ZIP). 4. **Commit changes**. 5. Aba **Actions**: verde = compilou e testes passaram. Se der erro, copiar o texto do erro.

## 4. O que já foi feito
1. **Salvar e sincronizar** (ZIP `Lyravoxen-salvar-e-sincronizar`): ao salvar a letra colada, a sincronização automática começa sozinha (ou no primeiro play); pergunta se pode reiniciar a música se já passou de 15 s; projeta na prévia, na tela própria e no Holyrics. Correções: frases puladas não somem mais da letra salva; busca se alarga quando trava; novo `AutoSyncPlanner` e testes.
2. **Correção do XAML**: havia uma tag `<Button ` solta na linha 88 (herdada de edição anterior) que quebrava o build. Corrigida.
3. **Central Bíblica** (ZIP `Lyravoxen-central-biblica`): aba refeita (versão, campo de referência, livros/capítulos/versículos, prévia, Projetar/Anterior/Próximo/Limpar). Novo `BibleReferenceParser` com 66 livros, intervalos (`1Co 13:4-7`), "Jo" = João (antes virava Jó), "1 João" ≠ João. Cache local de livros e capítulos.
4. **Ajustes pós-teste** (ZIP `Lyravoxen-biblia-ajustes`): com a Bíblia do Holyrics não aparece mais o texto local de grafia antiga (só a numeração; o texto é do Holyrics); **Limpar telão** agora fecha a janela de projeção própria (some o fundo e aparece a área de trabalho).

5. **Etapa 2 + marcação por toque + letra sem tempos** (ZIP `Lyravoxen-etapa2-voz-toque`, ainda **sem teste do usuário**):
   - **Microfone na Central Bíblica** (aba Bíblia, nova linha abaixo da referência): lista de dispositivos (inclui interface de áudio externa; botão ↻ procura de novo; lembra a escolha em `%LocalAppData%\Lyravoxen\microfone.txt`), botão **Segure para falar** (ou tecla **F4** segurada), medidor de nível, limite de 12 s. Fala é transcrita localmente pelo mesmo modelo Whisper (sem internet depois do download, sem API paga) com uma dica de vocabulário bíblico.
   - **Confirmação antes de projetar**: aparece "Entendi: João 3:16 (ouvi: …)" com **Projetar (Enter)** e **Descartar (Esc)**. A referência já é localizada na lista; nada vai ao telão sem confirmar.
   - Novo `VoiceBibleReferenceParser`: converte números por extenso ("João três dezesseis", "Salmos vinte e três", "cento e dezenove") e reaproveita o `BibleReferenceParser`. Só o nome do livro dentro de frase longa e sem número é recusado (evita "os", "is" virarem livro).
   - **Marcação por toque** (aba Cadastrar letra, painel novo): estrofes separadas por linha em branco (sem linha em branco: grupos de 4). Com a música tocando: **Espaço** ou botão TOQUE = começou a estrofe; **Backspace** desfaz; um toque a mais depois da última (ou *Concluir e salvar*) salva. A estrofe é projetada na hora (prévia, tela própria e Holyrics); as linhas internas recebem tempo proporcional ao tamanho do texto. Novo `TapSyncPlanner` (com testes).
   - **Letra do catálogo sem tempos**: se o LRCLIB só tiver texto, o app agora mostra a letra encontrada e, em **Sim**, preenche a caixa, salva e já sincroniza; **Criar** só preenche a caixa para revisar. Antes descartava.
   - Arquivos novos: `MainWindow.Voice.cs`, `MainWindow.TapSync.cs`, `Services/MicrophoneReferenceService.cs`, `Models/VoiceBibleReferenceParser.cs`, `Models/TapSyncPlanner.cs`. Alterados: `MainWindow.xaml`, `MainWindow.xaml.cs` (3 trechos), `LiveAudioTranscriptionService.cs` (`ModelPath` ficou `internal`), testes.
   - Verificação feita sem .NET: XAML bem formado, chaves balanceadas, todos os eventos do XAML têm método, sem nomes duplicados. **Falta o Actions compilar.**

6. **Pacote "máximo" para teste único** (mesmo ZIP, cumulativo — ainda **sem teste do usuário**):
   - **Relatório de uso e erros**: botão **📋 Relatório** (aba Bíblia e painel de toque) copia para a área de transferência tudo que o app fez e todos os erros, mais dados do PC (Windows, núcleos, **AVX2 sim/não**). Fica em `%LocalAppData%\Lyravoxen\logs\lyravoxen-AAAAMMDD.log` (guarda 14 dias). Todas as mensagens de status do app entram sozinhas; erros inesperados são registrados e o app **não fecha de repente** (mostra aviso e continua). Arquivos: `Services/AppLog.cs`, `App.xaml.cs`, `MainWindow.Diagnostics.cs`.
   - **Comandos de voz** na aba Bíblia (`VoiceBibleCommandInterpreter`): "próximo", "anterior", "projetar", "limpar o telão", "cancelar", "sim/ok" (só confirma se houver referência esperando) e "versículo dezessete" / "versículos 16 ao 18" dentro do capítulo aberto (pede confirmação).
   - **Correção de nomes mal ouvidos** (`CorrectBookTypos`): "Romano" → Romanos, "Efesio" → Efésios etc. (1–2 letras de diferença, candidato único, só quando há número na frase).
   - **Modo clique** (caixa ao lado do medidor): clicar começa a gravar e clicar de novo envia (alternativa a segurar o botão).
   - **Recentes**: lista das últimas 12 referências projetadas; clicar reabre a referência.

7. **Mais ajustes no mesmo pacote** (ainda **sem teste do usuário**):
   - **Busca de letras mais esperta** (`LyricsSearchQueryBuilder`): além do texto original, procura sem "(Ao Vivo)", "Clipe Oficial", "Playback", "HD" etc. e sem acentos (ajuda músicas como "Reconstrução").
   - **Dica automática para playback**: se em 45 s o reconhecimento não identificou nenhuma frase, o app sugere a Marcação por toque.
   - **Controles manuais**: botões **Tudo −0,5 s / +0,5 s** (desloca todos os tempos e salva) e **Exportar .LRC** (`CueTools`).
   - **Bíblia**: **F2** anterior / **F3** próximo versículo (projetam).
   - O relatório agora mostra a **data de compilação** do app, para saber qual versão está instalada.
   - `docs/GUIA_RAPIDO.md`: guia de operação de uma página.

8. **Bíblia do Holyrics com texto fiel na tela própria** (pedido do usuário: o texto será conferido pela igreja, não pode ter erro; ainda **sem teste**):
   - **Regra**: para versões do Holyrics, o Lyravoxen **nunca** usa Bíblia gratuita. O Holyrics exibe e o Lyravoxen **lê de volta** o texto exato (API `GetCurrentQuickPresentation`, depois `GetCurrentPresentation`, com `include_slides`) e o repete na prévia e na **tela própria** (caixa "Mostrar também na tela própria", marcada por padrão).
   - **Plano B (callback fiel)**: se a leitura falhar, usa o texto que o próprio Holyrics já entregou antes para o mesmo versículo (cache `%LocalAppData%\Lyravoxen\BibleCache\holyrics-<versão>.json`). Se não houver, a tela própria **não mostra nada** e o app explica a permissão que falta (melhor vazio que errado).
   - **⇩ Guardar capítulo do Holyrics**: faz o Holyrics exibir cada versículo do capítulo uma vez e guarda o texto fiel (usar fora do culto; avisa antes). Depois a prévia mostra o texto fiel sem projetar.
   - **Permissões no Holyrics** (Configurações > API Server > Gerenciar permissões do token): habilitar `GetCurrentQuickPresentation` e `GetCurrentPresentation` (além de `ShowVerse`, `GetBibleVersionsV2`, `CloseCurrentQuickPresentation`, `CloseCurrentPresentation` que já eram usadas).
   - Segurança: texto de `GetCurrentPresentation` só é aceito se a resposta citar o livro pedido (evita projetar letra de música como versículo). Faixas de versículos (ex.: 4-7) não entram no cache, só versículos únicos.
   - **Incerteza**: o formato exato da resposta do Holyrics não pôde ser conferido (documentação oficial bloqueada para o Claude; só um resumo de terceiros). O app grava a resposta bruta no relatório (`[holyrics] GetCurrent… → HTTP …`) para o Claude ajustar o leitor no próximo ciclo se necessário.
   - Arquivos: `Models/HolyricsSlideTextExtractor.cs`, `Services/HolyricsBibleCache.cs`, `Integration/HolyricsClient.cs` (`ReadCurrentVerseTextAsync`), `MainWindow.HolyricsBible.cs`.

9. **Diagnóstico de um clique** (ainda **sem teste**): botão **🩺 Diagnóstico** (barra do topo, ao lado de *Conectar Holyrics*) confere de uma vez: conexão com o Holyrics, **cada permissão do token** (inclui `GetCurrentQuickPresentation` e `GetCurrentPresentation`, necessárias para a Bíblia fiel), se a ARC está instalada, ações opcionais `SetF8/SetF9/SetF10` (para decidir como ocultar a tela do Holyrics), microfones, modelo de voz, monitores e acesso ao catálogo de letras. O resultado abre numa janela, é **copiado** e gravado no relatório. Também: a aba Bíblia lembra as caixas "Mostrar também na tela própria" e "Modo clique" (`%LocalAppData%\Lyravoxen\preferencias-biblia.txt`).

10. **Reconstrução e correção de build** (ZIP `Lyravoxen-correcao-build-e-diagnostico`, **sem compilar nem testar**; arquivos: `.github`, `src`):
   - **Erro do Actions corrigido**: no `HolyricsClient.CheckPermissionAsync` (ZIP `correcao-voz-holyrics`) faltava o `return DeniedActions(responseBody);` (erro CS0161). Adicionado.
   - **Workflow**: copia `vcruntime140.dll`, `vcruntime140_1.dll` e `msvcp140.dll` do runner para a pasta do app (instalador e ZIP portátil herdam). Só avisa se faltar, não quebra o build.
   - **Recriados**: `Services/AppLog.cs`, `App.xaml.cs` (erros inesperados não fecham o app), `MainWindow.Diagnostics.cs` (botões **📋 Relatório** e **🩺 Diagnóstico**, na barra do topo), `Models/VoiceBibleCommandInterpreter.cs` + execução em `MainWindow.Voice.cs` (próximo, anterior, projetar, limpar o telão, cancelar, sim/ok, "versículo N [a M]"), **F2/F3** (anterior/próximo versículo), `HolyricsClient.DiagnoseAsync`. O status da aba Bíblia agora entra no log.
   - **Ainda NÃO recriados** (descritos nos itens 6–9 acima, o código foi perdido): correção de nomes mal ouvidos (`CorrectBookTypos`), Modo clique, lista Recentes, `LyricsSearchQueryBuilder`, dica de playback em 45 s, Tudo ±0,5 s / Exportar .LRC (`CueTools`), `docs/GUIA_RAPIDO.md` e **toda a Bíblia fiel do Holyrics** (item 8: leitura de volta, cache, ⇩ Guardar capítulo). O `Diagnóstico` já mostra se o token tem `GetCurrentQuickPresentation`/`GetCurrentPresentation`.
   - Os arquivos `HISTORICO_LYRAVOXEN_4/5/6.md` eram idênticos entre si; este é o `_7` (6 + item 10).

11. **Digitação rápida da Bíblia e foco** (ZIP `Lyravoxen-biblia-digitacao-rapida`, **sem compilar**; arquivos: `src`):
   - Estando na aba Bíblia, **qualquer letra/número digitado vai para o campo de referência**; o livro é destacado na lista enquanto digita (`o` → Oseias, `sl` → Salmos, `1co`). **Enter projeta** (antes só localizava; Ctrl+Enter deixou de ser necessário). Ex.: `jo 3 16` + Enter. Se o nome está incompleto (`ger 3 4`), o app completa com o primeiro livro que começa assim. Arquivo: `MainWindow.QuickBible.cs`.
   - Depois de projetar no Holyrics, o Lyravoxen volta para a frente (a janela "Apresentação Rápida" é do próprio Holyrics e a API não permite escondê-la) e o foco volta ao campo de referência.
   - Voz: teste do usuário (Actions já compila) → "A biblioteca existe, mas o Windows recusou carregá-la [AVX sim; whisper.dll presente]". O erro completo agora vai para o log (📋 Relatório). Plano B se persistir: reconhecedor de voz do próprio Windows com gramática fixa (livros e números), sem DLL nativa nem download.
   - O usuário aceita abandonar a voz se for inviável; prioridade é o atalho rápido por teclado como no Holyrics.

12. **Voz pelo Windows + fixar à frente** (ZIP `Lyravoxen-voz-windows`, **sem compilar**; arquivos: `src`):
   - Relatório do usuário: PC Windows 10 (19045), 4 núcleos, **sem AVX2**; `whisper.dll` presente mas "Cannot load the library… PInvokeError: A operação foi concluída com êxito" (o Windows recusa carregar mesmo com o VC++). Digitação rápida da Bíblia **funcionou**; permissões do Holyrics todas OK no último Diagnóstico.
   - Novo `Services/WindowsSpeechReferenceRecognizer.cs` (pacote `System.Speech`): se o Whisper não carrega, a voz da Bíblia usa o reconhecedor do Windows em pt-BR com gramática fechada (livros, números até 176, "capítulo/versículo", a/ao/até, comandos). Precisa do recurso "Reconhecimento de fala" do Português (Brasil) instalado; senão o app explica como instalar.
   - **A sincronização automática de letras (loopback) também usa Whisper e continua indisponível neste PC**; usar Marcação por toque.
   - Botão **📌 Fixar à frente** mantém o Lyravoxen sobre a "Apresentação Rápida" do Holyrics. Dica: arrastar essa janela do Holyrics para outro monitor (ele costuma lembrar a posição).
   - Onde ficam as músicas: `%LocalAppData%\Lyravoxen\library.json` (+ `.bak`), histórico em `video-history.json`, mídia em `Media\`. Não há backup automático.

13. **Janela do Holyrics para trás** (ZIP `Lyravoxen-janela-holyrics`, **sem compilar**): o botão Fixar à frente não adiantou (a janela "Apresentação Rápida" do Holyrics é de outro programa e também fica por cima). Agora, após projetar, o app manda essa janela para o fundo via Windows (`Services/NativeWindows.cs`) e registra no log "Janelas do Holyrics enviadas para trás: N". Se N=0, o título não bate; se N>0 e nada muda, o Holyrics provavelmente roda como administrador (rodar o Lyravoxen como administrador).
   - **Voz**: no teste, o Windows do usuário não tem nenhum reconhecedor de fala instalado ("instalados: nenhum") e o Whisper não carrega (sem AVX2). Voz inviável neste PC; recomendado abandonar (a digitação rápida cobre o uso).

14. **Backup em pasta (☁ Backup)** (ZIP `Lyravoxen-backup`, **sem compilar**): `Services/BackupService.cs` + `MainWindow.Backup.cs`. Botão ☁ Backup na barra do topo: escolher pasta (sugere a do OneDrive; serve Google Drive/pendrive), fazer backup agora, restaurar, abrir pasta. Gera `Lyravoxen-backup.zip` (library.json, video-history.json, preferences.json, Media, ProjectionBackgrounds; **não** inclui o token do Holyrics). Automático: ao abrir, a cada 10 min e ao fechar, só se algo mudou. Restaurar guarda a biblioteca atual como `.antes-da-restauracao` e pede para reabrir o app.
   - **Roteiro combinado**: (1) backup em pasta [feito]; (2) "Entrar com conta" Google ou Microsoft guardando o backup numa pasta privada do Drive/OneDrive (precisa de cadastro gratuito do app, escolher Google ou Microsoft); (3) controle remoto pelo celular via página na rede local + QR + PIN, voz pelo microfone do teclado do celular; (4) app Android para botão de volume com tela desligada (projeto à parte). Outras ideias: lista do culto, favoritos/recentes, funcionar sem Holyrics, tecla de pânico, histórico do culto, avisos/contagem regressiva, aparência/logo.

15. **Atalhos de navegação na Bíblia** (ZIP `Lyravoxen-atalhos-biblia`, **sem compilar**): `MainWindow.BibleKeys.cs`. ←/→ versículo anterior/próximo (projeta, atravessa capítulos); Ctrl+←/→ ou PageUp/PageDown capítulo; Ctrl+Shift+←/→ livro; Esc limpa o telão. Em campos de texto as setas continuam do campo (exceto o campo de referência vazio/todo selecionado, que fica assim após projetar). F2/F3 e F4 continuam.
   - Teste do usuário (Relatório): **backup funcionou** (zip criado em OneDrive\Lyravoxen); **janela do Holyrics vai para trás** (log "enviadas para trás: 1"); digitação rápida OK.
   - Respostas do usuário: usa **Google** e **Android** (iPhone se não complicar). Próximo: controle remoto pelo celular (página na rede local + QR + PIN, voz pelo microfone do teclado). "Entrar com Google" dispensável: pasta do Google Drive para computador já sincroniza o backup.

16. **Pacote único: celular + ajuda por aba** (ZIP `Lyravoxen-completo`, **sem compilar**; cumulativo, contém tudo dos itens 10–16; novo pacote NuGet `QRCoder` 1.6.0):
   - **📱 Celular** (`Services/RemoteControlServer.cs`, `MainWindow.Remote.cs`): servidor HTTP próprio (TcpListener, porta 5280+, sem precisar de administrador; o Windows pede liberação do firewall em redes privadas). Página para celular (Android/iPhone) com PIN (arquivo `remote-pin.txt`, botão Trocar PIN), campo de referência (voz = microfone do teclado do celular), Projetar, versículo ◀▶, capítulo ◀▶, Limpar telão. Botão 📱 Celular mostra QR code, endereço e PIN. Só controla a aba Bíblia.
   - **❓ Ajuda** (`MainWindow.Help.cs`): última aba "❓ Ajuda" (ou tecla **F1**) abre janelinha com a explicação da aba atual e de cada botão (itens que abrem/fecham; "Abrir tudo"). Textos em `LiveHelp`, `RegisterHelp`, `NextSongHelp`, `BibleHelp` — atualizar quando botões mudarem.
   - Ainda não feito: app Android (volume + tela desligada), lista do culto, favoritos/recentes, funcionar sem Holyrics, avisos/contagem regressiva.

17. **📥 Pedidos de músicas** (no mesmo `Lyravoxen-completo.zip`, **sem compilar**; `MainWindow.Requests.cs`, `Services/SongRequestStore.cs`, rota `/pedido` em `RemoteControlServer.cs`): página pública na rede local (`http://IP:5280/pedido`, sem PIN) onde a pessoa informa o nome do grupo (opcional) e até 10 músicas (nome opcional + link). Os pedidos chegam na lista de espera (botão **📥 Pedidos (N)**, salvo em `pedidos.json`, incluído no backup) com quem enviou e horário. Ações: **Preparar como próxima** (só links YouTube; pede confirmação se já houver próxima), Abrir (na aba Próxima música), Copiar link, Descartar. Proteções: links inválidos/repetidos ignorados, máx. 6 envios/min por aparelho, nada toca sozinho. Só funciona com quem está na mesma rede (Wi-Fi ou ponto de acesso), sem internet; envio de fora da rede exigiria um serviço na internet (não feito).

18. **Pedidos por WhatsApp (sem rede local)** (no `Lyravoxen-completo.zip`, **sem compilar**; `Services/OfflineRequestForm.cs`, `SongRequestStore.MessageToJson`, botões na janela 📥 Pedidos): **📄 Gerar formulário para enviar por WhatsApp** salva `Pedido-de-musicas.html` (arquivo único, abre offline no navegador do celular; número de WhatsApp do operador opcional, lembrado em `pedidos-whatsapp.txt`); a pessoa preenche, toca em Gerar mensagem e envia pelo WhatsApp (link wa.me) — a mensagem traz a lista legível e a linha `#LYRA:<base64>`. **📋 Importar pedido** cola a mensagem e a lê (aceita também texto livre com links: "Conjunto: X" e "nome - link" por linha). Limite: no iPhone o HTML recebido pode não abrir; nesse caso a pessoa manda texto livre.
   - **Opção por internet (pendente, aguardando decisão do usuário)**: um serviço gratuito na nuvem (ex.: Cloudflare Worker + KV) receberia os pedidos em um link público e o Lyravoxen os buscaria periodicamente; exige conta gratuita do usuário e publicação do código (passo a passo a fornecer).

## 5. Feedback do usuário (último teste)
- A lista de versões apareceu e projetou.
- "Limpar telão" deixava o fundo do telão; ele quer ver a área de trabalho.
- O texto local de domínio público tinha palavras estranhas (grafia antiga). Quer usar a Bíblia do Holyrics como servidor e operar tudo dentro do Lyravoxen.

## 6. Pendências / próximos passos
- **Teste único (lista para o usuário)**: ver seção 9. Nada do que foi entregue depois do "Salvar e sincronizar" foi testado; o Actions falhou no ZIP `correcao-voz-holyrics` (corrigido no item 10).
- **Etapa 3 (Vosk com vocabulário restrito)**: só se o relatório mostrar que o Whisper erra muito os nomes dos livros mesmo com a correção automática.
- **Limpar telão no Holyrics**: hoje fecha apresentação rápida e atual. Se o fundo do Holyrics continuar, o Diagnóstico mostra se `SetF8/SetF9/SetF10` existem para este token; então liga-se um botão "Tela preta".
- **Bíblia fiel**: formato real da resposta `GetCurrent…Presentation` ainda não confirmado; ajustar `HolyricsSlideTextExtractor` com a resposta bruta do relatório.
- Reconstrução (Eliã Oliveira): testar busca nova, colar letra + Salvar e sincronizar e marcação por toque.

## 7. Mapa do código (src/Lyravoxen.Desktop)
- `MainWindow.xaml(.cs)`: tela principal; sincronização automática (`StartAutoRecognitionAsync`, `BeginAutomaticSyncAfterSaveAsync`); Central Bíblica (`LocateBibleReferenceAsync`, `ReloadBibleChapterTextAsync`, `ProjectBibleSelectionAsync`).
- `Models/`: `CueTimeline`, `LiveLyricsMatcher`, `AutoSyncPlanner`, `BibleReferenceParser`.
- `Services/`: `LiveAudioTranscriptionService` (loopback + Whisper), `BibleReaderService` (midvash + cache).
- `MainWindow.Voice.cs`: microfone da Bíblia (push-to-talk, F4, confirmação, atalhos). `MainWindow.TapSync.cs`: marcação por toque.
- `Models/CueTools.cs` (deslocar/exportar LRC), `Models/LyricsSearchQueryBuilder.cs` (consultas ao catálogo), `MainWindow.Extras.cs` (botões novos e dica de playback).
- `Services/AppLog.cs` + `MainWindow.Diagnostics.cs` + `App.xaml.cs`: relatório e tratamento de erros. `Models/VoiceBibleCommandInterpreter.cs`: comandos de voz.
- `Services/MicrophoneReferenceService.cs`: gravação do microfone (NAudio WaveInEvent, 16/48/44,1 kHz com reamostragem, ganho automático) + Whisper local.
- `Models/VoiceBibleReferenceParser.cs`, `Models/TapSyncPlanner.cs`: lógica pura, coberta por testes.
- `Integration/HolyricsClient.cs`: `GetBibleVersionsAsync`, `ShowBibleVerseAsync`, fila de envio.
- `ProjectionWindow`: tela própria (tela cheia, fundo escuro; `Close()` some com ela).
- `tests/Lyravoxen.TimelineTests/Program.cs`: testes que rodam no Actions.

## 8. Cuidados
- Tudo que o Claude entrega vem **sem compilar**: se o Actions falhar, mande o texto do erro.
- A primeira sincronização baixa o modelo de voz; faça-a antes de usar ao vivo.
- Tempo das frases vem de blocos de 5 s: a projeção ao vivo pode atrasar alguns segundos.
- Atalhos novos: **F4** (segurar) fala na aba Bíblia; **Enter/Esc** confirmam/descartam a referência ouvida; **Espaço/Backspace** marcam/desfazem durante a marcação por toque. Não clique no vídeo do YouTube durante a marcação (o Espaço iria para o player).
- O `MEMORIA_CONTINUA.md` do repositório descreve um microfone antigo que já não existe no código desta branch; vale o que está aqui.

## 9. Teste único — o que o usuário faz
0. Clicar em **🩺 Diagnóstico** logo ao abrir (confere Holyrics, permissões, microfone, monitores e internet; o resultado já fica no relatório).
1. Subir o ZIP (pastas `src` e `tests`) → aguardar o **Actions** ficar verde. Se falhar, copiar o texto do erro **inteiro**.
2. Instalar a versão nova **uma vez** e abrir com a internet ligada (a 1ª voz baixa o modelo, ~150 MB).
3. **Bíblia por voz**: aba Bíblia → escolher o microfone/interface → o medidor deve se mexer ao falar → segurar o botão (ou F4) e dizer "João três dezesseis" → soltar. Esperado: "Entendi: João 3:16" → Enter projeta. Testar também "Salmos vinte e três", "Romanos oito vinte e oito", "1 Coríntios 13 versículo 4 ao 7". Testar o **Modo clique**.
4. **Comandos de voz** (com um versículo aberto): "próximo", "anterior", "versículo dezessete" (pede confirmação), "projetar", "limpar o telão", "cancelar". Conferir a lista **Recentes**.
5. **Marcação por toque**: música playback → Cadastrar letra → letra com linha em branco entre estrofes → play → Iniciar marcação por toque → Espaço a cada estrofe → Espaço extra ao fim. Voltar a música ao início e conferir se projeta sozinha nos tempos marcados (entra 1,5 s antes).
6. **Letra sem tempos**: música cujo catálogo só tenha texto → Procurar letra → Sim → a caixa deve encher e a sincronização começar.
7. **Limpar telão**: projetar um versículo → Limpar telão → anotar se a tela própria some e o que o Holyrics mostra.
8. **Ajustes**: depois da marcação por toque, testar *Tudo −0,5 s / +0,5 s* e *Exportar .LRC*; na aba Bíblia, **F2/F3**. Com uma música playback e a letra salva, iniciar o reconhecimento automático e ver se, em 45 s, aparece a sugestão da marcação por toque.
9. **Bíblia do Holyrics fiel** (o teste mais importante): no Holyrics, habilitar as permissões `GetCurrentQuickPresentation` e `GetCurrentPresentation` do token → no Lyravoxen escolher a versão do Holyrics (ARC) → Projetar João 3:16 → conferir: (a) projeta no Holyrics, (b) a tela própria mostra o MESMO texto, palavra por palavra, (c) a prévia mostra o texto. Depois testar ⇩ **Guardar capítulo do Holyrics** num capítulo curto (ex.: Salmos 23) fora do culto e conferir a prévia de cada versículo. Se a tela própria ficar sem texto, não precisa fazer nada além de mandar o relatório (ele traz a resposta bruta do Holyrics).
10. **No final, UM só envio**: clicar **📋 Relatório**, colar (Ctrl+V) na conversa e acrescentar: o que errou na voz, o que estranhou, erros do Actions (se houver). O relatório já traz as mensagens do app, o que foi ouvido e os erros.

## 11. Pedidos por grupo do WhatsApp + correção do formulário no celular + controle Ao vivo (SEM compilar, sem teste)
- **Formulário HTML**: o arquivo recebido pelo WhatsApp abre em visualizadores sem JavaScript (a tela mostrava só o nome e os botões mortos). Agora há um formulário simples SEM JS (textarea + botão que envia a `wa.me`) e, se o JS rodar, ele é trocado pelo formulário com cartões. Qualquer erro de script volta ao formulário simples.
- **Grupo**: `Services/WhatsAppSettings.cs` (número, nome e link do grupo, importação automática; arquivo `pedidos-whatsapp.txt`, incluído no backup). Janela Pedidos → ⚙ WhatsApp. Botões "Enviar para o grupo" abrem a lista de conversas do WhatsApp com a mensagem pronta (o WhatsApp não permite preencher texto direto num grupo); "Copiar e abrir o grupo" copia e abre o link de convite. 💬 "Copiar texto de convite" gera a instrução para colar no grupo.
- **Receber do grupo**: o Lyravoxen não lê o WhatsApp sozinho. Copie as mensagens no WhatsApp Web/Desktop (Ctrl+C) e ele importa sozinho (`ClipboardTick`, só textos que parecem pedido); 🗂 Importar conversa exportada (.txt); 📋 Importar (aceita várias mensagens, o nome de quem enviou vira o conjunto). Links já recebidos há menos de 2 dias são ignorados (`pedidos-vistos.txt`).
- **Celular, aba Ao vivo**: Tocar próxima, pausar/continuar, encerrar música, preparar o pedido mais antigo como próxima/trocar (`MainWindow.Remote.cs`, página em `RemoteControlServer.cs`). Tocar/encerrar pedem confirmação no celular.
- Testes novos no `Program.cs` (conversa Android/iPhone/Web, link de grupo).
- Relatório de 19/11: Whisper não carrega neste PC (sem AVX2) mesmo com o pacote NoAvx; usa o reconhecimento do Windows. Pendente investigar com o erro bruto do Actions/pacote.

## 12. Prévia de letra da próxima música e dos pedidos (SEM compilar, sem teste)
- `Services/LyricsPreviewService.cs` (sem janelas): dado o videoId, procura (1) a letra na biblioteca (mesmo vídeo ou a mesma música em outro vídeo), (2) senão pega o título no oEmbed do YouTube, limpa ("Clipe Oficial", "Ao Vivo"...) e consulta o catálogo lrclib. Resultado: ✅ sincronizada / 🟡 só texto ou artista não confere / ❌ não encontrada / ⚠ sem internet, com as 5 primeiras linhas para conferir se é o mesmo louvor. Cache em memória; erro vale só 2 min.
- `MainWindow.NextLyrics.cs`: caixa de prévia no painel PRÓXIMA MÚSICA (aba de pesquisa) atualizada ao preparar a próxima (pelo botão, por pedido ou pelo celular) e ao abrir o app; botão 🔎 Verificar letra. Cada pedido na janela 📥 mostra a verificação (feita em fila, uma por vez, assim que o pedido chega). O celular mostra o resumo na aba Ao vivo.
- Não altera nem salva nada; só informa. Testes novos no `Program.cs`.

## 13. Celular (aba Ao vivo): música e autor da próxima + verificar e confirmar a letra (SEM compilar, sem teste)
- Página do celular: campos Música/Autor (microfone do teclado), 🔎 Verificar letra (`nextcheck`), ✅ Confirmar letra (`nextconfirm`), ⏭ Tocar próxima. O resultado fica na tela por 90 s (a atualização automática de 4 s não apaga mais).
- `LyricsPreviewService.SearchByNamesAsync` procura pelo nome/autor digitados (ou pelo título do vídeo se vazio); `ParseLrc` guarda as frases com tempo. Confirmar grava/atualiza o vídeo na biblioteca (pasta "Músicas sincronizadas") com TrackName, Artist, FullLyrics e Cues; ao tocar a próxima, `LoadVideoAsync` já carrega essas frases e a projeção segue o player.
- Só texto (sem tempos) é salvo mas não roda sozinho; "Tocar próxima" avisa quando não há letra com tempos. Tempos do catálogo são da gravação de estúdio: playback/ao vivo pode desalinhar (usar Tudo ±0,5 s ou marcação por toque).
- Consultas ao catálogo agora em paralelo; timeout do servidor do celular subiu para 45 s.

## 14. Pedidos pela internet, de qualquer rede (Cloudflare Worker + KV, grátis) (SEM compilar, sem teste)
- Pedido do usuário: o HTML enviado pelo WhatsApp deve mandar o pedido direto ao programa, sem exigir a mesma rede.
- Janela 📥 Pedidos → ☁ Pedidos pela internet: endereço do serviço + senha (gerada, mín. 12) + busca automática a cada 20 s. **📄 Gerar código do serviço** salva `worker.js` (traz a página /pedido) e `LEIA-ME-nuvem.txt` (passo a passo no painel do Cloudflare, sem linha de comando). 🧪 Testar conexão (`/ping`).
- Serviço (`Services/CloudWorker.cs`): POST `/enviar` (público, aceita formulário simples e JSON; exige link; texto ≤4000; fila ≤150; guarda 2 dias), GET `/pedidos?v=` e POST `/confirmar` e GET `/ping` (exigem `Authorization: Bearer <senha>` = ADMIN_TOKEN). A busca usa a chave `ultimo` para quase não gastar o limite grátis do KV (≈1000 gravações/listagens por dia, 100 mil leituras).
- `Services/CloudRequestClient.cs` busca/confirma; o app importa com `ImportMessageText` (repetidos são ignorados) e só então apaga do serviço. Pode levar até ~1 min (KV é eventualmente consistente).
- Formulário HTML (`OfflineRequestForm.Build(settings, sendUrl)`): com nuvem, o formulário simples (sem JS) faz POST ao serviço e o completo faz XMLHttpRequest; WhatsApp/grupo viram alternativas. A senha NUNCA vai no HTML. Arquivo `pedidos-whatsapp.txt` (agora com nuvem/senha) segue no backup.
- Risco conhecido: quem tem o link público pode enviar pedidos (só texto com link); não consegue ler a fila sem a senha.

## 15. Vários computadores recebendo os mesmos pedidos da nuvem (SEM compilar, sem teste)
- Problema: o primeiro Lyravoxen a buscar apagava os pedidos do serviço; o outro (igreja) nunca os via.
- Agora o app não apaga nada: cada computador guarda os ids já importados (`_cloudSeenIds`) e o serviço descarta sozinho após 12 h (TTL 43200). `/confirmar` continua existindo no serviço, sem uso. Quem já tem o worker antigo publicado continua funcionando (TTL de 2 dias); regenerar o `worker.js` só muda o TTL.

## 16. Aba Ao vivo do celular "como no computador": sugestão de letra, miniatura/prévia e escolha de músicas (SEM compilar, sem teste)
- Causa do "Confirmar letra não funciona": o celular só confirmava depois de tocar em Verificar (exigia `_remoteLyricsCheck`). Agora há um único candidato (`_nextLyrics`/`_nextLyricsVideoId`) que o app acha sozinho ao preparar a próxima; "Confirmar letra" usa ele (`ConfirmNextLyrics`, também botão ✅ no painel PRÓXIMA MÚSICA do computador).
- Novo comando `livejson` (a página consulta a cada 3 s): o que está no telão (`_currentProjectedLyric`, próxima frase, estado), próxima música (miniatura do YouTube `i.ytimg.com`, status da letra, 5 primeiras linhas num "slide" preto, caixa verde "Encontrei esta letra… Confirmar", campos Música/Autor já preenchidos), pedidos (com status da letra e botão Preparar por pedido: `reqpick`) e busca na biblioteca (`libsearch`/`libpick`: Próxima ou ▶ Tocar já).
- A página monta tudo com `textContent` (títulos/pedidos vêm de terceiros); "Tocar" avisa se não há letra com tempos e se vai trocar a música atual. A miniatura precisa de internet no celular (se faltar, some sozinha).
- `PrepareNextForRemote` centraliza "deixar como próxima" para pedidos, biblioteca e "pedido mais antigo".

## 17. Aba Ao vivo: testes automáticos, correções e novos controles (C# AINDA NÃO COMPILADO)
- Testes rodados (em `tests/js`, Node + Chromium): serviço da nuvem com KV falso (30), formulário com e sem JavaScript e envio ao serviço (23), página do celular contra um "computador" falso com a mesma estrutura JSON do `BuildLiveJson` (45), regex reais do C# aplicadas a conversas Android/iPhone/Web, títulos de vídeo e .lrc (41). Também: XAML bem formado, chaves/parênteses balanceados, símbolos usados existem. NÃO foi compilado (sem .NET no ambiente): rodar o Actions.
- Bug achado e corrigido: nomes que começam com número ("10.000 Razões") perdiam o nome ao importar (a limpeza de numeração era gananciosa). Agora só tira "1.", "2)", "3 -", "•".
- Mensagens de resposta do celular agora ficam fixas no pé da tela (antes ficavam fora da vista).
- Novos controles na aba Ao vivo: ◀ Frase / Frase ▶ (projeção manual), 🔄 Voltar ao automático (aparece no modo manual), ⏪ −10 s / +10 s ⏩, 🔉 − / 🔇 Mudo / 🔊 + (só YouTube). Comandos `cueprev`, `cuenext`, `auto`, `seek`, `vol`.

## 18. Nomes (intérprete + título), letra ao colar o link e cadastro rápido (C# AINDA NÃO COMPILADO)
- Campo "Autor / compositor" removido da interface (só INTÉRPRETE e TÍTULO DA MÚSICA). O modelo ainda guarda `Composer` para não perder dados antigos.
- `Services/TrackTitleParser.cs`: separa intérprete e título a partir do título e do canal do YouTube. Ordem: canal = intérprete; intérpretes já cadastrados (biblioteca/histórico); senão padrão "Intérprete - Música" e o catálogo decide depois (`LyricsPreviewService.ResolveOrderAsync`). `CleanTitle` agora também tira Legendado, Playback, Clipe/Vídeo/Áudio Oficial, Lyrics, Letra, HD/HQ/4K, Ao Vivo/Live, emojis e colchetes. Canais de playback/karaokê/legendado não viram intérprete.
- Aplicado em `AddVideoToHistoryAsync`: só corrige o que ainda parece o título inteiro do vídeo (`LooksUncorrected`: igual ao título, com " - " ou com Playback/Legendado...). Nomes que o usuário já corrigiu ficam. Botão "✨ Corrigir nomes" refaz na hora.
- `MainWindow.LinkLyrics.cs`: dica "já tem letra?" sob a barra do link (a cada 700 ms após colar) e na aba Sincronização, com botão "Usar esta letra" (sincronizada: aplica e salva; só texto: leva para o cadastro). O celular também recebe palpite de música/autor mesmo quando o catálogo não acha.
- Cadastro rápido (aba Cadastrar letra): "📋 Colar e limpar letra" (`LyricsTextCleaner`: tira cifras, [Refrão], créditos, links, "(2x)") e "⚡ Cadastro rápido" (letra do catálogo ou da área de transferência → salva texto → reinicia a música do zero → inicia a marcação por toque). Concluir salva já com os nomes preenchidos.
- Testes: `tests/js/names.test.mjs` (35) usa as regex reais; `Program.cs` ganhou testes de nomes e limpeza. Limites conhecidos: título da música com " - " é tratado como "não corrigido" e será separado de novo ao carregar o link.

## 19. Celular: limpar telão, não usar/criar letra, toque pelo celular, salvas; busca tolerante; nomes; Ajuda (C# AINDA NÃO COMPILADO)
- **REGRA PERMANENTE:** toda função nova precisa atualizar a Ajuda do app (`MainWindow.Help.cs`). Rode `python3 tests/help_coverage.py` antes de entregar: ele lista botões do XAML/janelas que a Ajuda não cita (hoje: "Ajuda cobre todos os botões").
- Celular, aba Ao vivo: 🧹 Limpar telão (`clearlive`: congela o automático + limpa; "Voltar ao automático" retoma); sugestão de letra com ✅ Confirmar / ✖ Não usar (`nextreject`); ✎ Criar letra (cola o texto no celular: `lyricsnext` para a próxima, `lyricsnow` para a que toca); ⏱ Estimar tempos (`estimate`); 👆 Marcar por toque com botão grande TOQUE/Desfazer/Concluir/Cancelar (`tapstart/mark/undo/finish/cancel`); lista "Últimas músicas salvas" (`recent`, ordenada por `LibraryVideo.SavedAt`); ⇄ Trocar campos e ✨ Corrigir nomes (`fixnames`). Servidor aceita URL até 64 KB (letras coladas).
- Busca de letra pelo celular não achava o que o computador achava. Causas prováveis (sem rede para reproduzir aqui): (1) a verificação automática pelo título, mais lenta, sobrescrevia o resultado da busca manual (agora a busca manual invalida a automática: `_nextLyricsToken`); (2) a escolha exigia o nome do catálogo contido no que foi digitado e rejeitava "Reconstrução - Ao Vivo". Novo `LyricsPreviewService.PickByNames`: aceita sufixos, campos trocados e pequenas diferenças (música curta como "Deus" só vale igual ou com intérprete certo), consulta também por `track_name`/`artist_name`, e "não encontrada" informa quantos resultados vieram do catálogo.
- Nomes: `CleanTitle` agora tira "um/dois/meio tom(s) abaixo/acima", "Tom de G", Instrumental e "feat./ft. Fulano"; canais "Hinos/Louvores/Músicas/Vídeos/Canal" não viram intérprete; o catálogo decide a ordem Intérprete/Música no celular também (`DecideOrder` em `CheckAsync`); intérprete vazio é completado pelo catálogo; botão "✨ Corrigir nomes de todas as músicas" (Biblioteca) limpa biblioteca e histórico (não adivinha por cima de nomes digitados).
- Rascunho de tempos: `TapSyncPlanner.EstimateStarts` (proporcional ao texto; se a música toca, o instante atual é o começo da 1ª estrofe).
- Pesquisa sobre cadastrar música nova em segundos: legendas do YouTube não são uma saída (desde 2026 o endereço das legendas exige PO token; scrapers retornam vazio), LRCLIB só tem o que foi publicado. O que existe de rápido: letra pronta (catálogo/colar e limpar) + estimar tempos (segundos) ou marcar por toque (duração da música).
- Testes: JS 228 (worker 30, formulários 23, celular 70, leitores de texto 41, nomes/busca/estimativa 64) + C# no `Program.cs`.

## 20. Ouvir a música do PC no celular (som pela rede local) (C# AINDA NÃO COMPILADO)
- `Services/AudioMonitorService.cs`: captura o som do Windows (NAudio `WasapiLoopbackCapture`), converte para mono 16 bits 24 kHz (média por passo, posição inteira) e entrega blocos de 100 ms + nível 0-100 (dB, decai 8 por 100 ms). Silêncio contínuo quando nada toca (a placa não envia dados). Liga sozinho no primeiro uso e para após 20 s sem celular.
- Servidor (`RemoteControlServer`): rota `GET /audio?pin=` com fluxo longo (sem o limite de 45 s), PCM s16le; comando `audiolevel` para o medidor (resposta `ERR:motivo` se a captura falhar).
- Celular: cartão "🎧 Som do computador" com medidor (consulta a cada 1 s) e botão "Ouvir a música do PC: LIGADO/DESLIGADO" (fetch em streaming + Web Audio; folga de 0,3 s, descarta blocos se o atraso passar de 1,5 s). Precisa do gesto do toque; no iPhone o modo silencioso muda o volume do Web Audio.
- Limites: captura TUDO o que o Windows toca; conteúdo protegido pode vir mudo; ~48 KB/s por celular; qualidade de monitoramento (não de gravação). Testado só a parte do celular (Chromium com servidor falso) e a matemática (`audio.test.mjs`); a captura real depende do Windows.

## 21. Link colado no celular, fila, tocar sozinho ao terminar e texto automático da letra (C# AINDA NÃO COMPILADO)
- Celular: card "🔗 Colar link do YouTube" (`setnext "0|1|link"`: ▶ Como próxima, troca com confirmação; ➕ Na fila: `qadd "url|link"`); pedidos e biblioteca ganharam ➕ Fila (`qadd req|id`, `lib|id`); card "📋 Fila" com ✖ e 🗑 Limpar (`qremove`, `qclear`).
- Fila (`MainWindow.RemoteQueue.cs`): lista em memória (até 20, não persiste). Sem próxima preparada, o item vira a próxima; quando a próxima começa a tocar (`PromoteQueue` no ponto em que `_nextVideoUrl = null`), a primeira da fila assume.
- Tocar a próxima sozinha: caixa no painel PRÓXIMA MÚSICA (PC) e botão no celular (`autoadvance`); salvo em `preferences.json` (`AutoAdvance`); só dispara quando o player avisa o fim (state 0), espera 3 s, não dispara em "Encerrar" manual (`firstEnd`).
- Texto automático: `VagalumeLyricsService` (API oficial `api.vagalume.com.br/search.php?art=&mus=&apikey=`, chave gratuita em `fontes-letra.txt`, no backup). Só aceita se o nome achado combinar (`NameMatch`). Usos: 🔎 Buscar texto da letra (PC), 2ª chance quando o catálogo não acha (vira "📝 Usar o texto"), ⚡ Cadastro rápido, e 📝 Buscar o texto automaticamente no celular (`lyricsfetch`). A resposta real do Vagalume NÃO foi testada aqui (sem rede/chave): o formato foi lido na documentação de terceiros; `Parse` é defensivo.
- Ajuda atualizada; `tests/help_coverage.py` passa.
- Testes: JS 280 (celular 99, nomes/busca/Vagalume 70, leitores de texto 41, worker 30, formulários 23, áudio 17) + C# no `Program.cs`.

## 22. Correções do celular (capítulo, limpar telão), busca no topo, QR dos pedidos online, verificação de erros (C# AINDA NÃO COMPILADO)
- **Capítulo ◀/▶ no celular não fazia nada visível**: `ChangeBibleChapterAsync` só recarrega o texto (não projeta). O comando do celular agora usa `ChangeBibleChapterForRemoteAsync`: troca o capítulo e projeta o versículo 1 (espera 0,7 s se mudou de livro).
- **Limpar telão (Ao vivo)** agora faz o mesmo que o da Bíblia: chama `ClearBibleProjection_Click` (fecha a projeção própria e limpa o Holyrics) além de congelar a letra automática. "Voltar ao automático" reabre a projeção própria (`_reopenProjectionAfterClear` + `EnsureProjectionWindow`) e retoma.
- **Celular**: "Buscar na biblioteca" e "Últimas músicas salvas" são os primeiros cartões da aba Ao vivo; botão "📲 QR code dos pedidos online" (tela cheia, toque fecha) usa o comando `onlinelink` e `GET /qr.png?pin=` (PNG gerado pelo QRCoder). Bug achado pelo teste: com PIN errado o QR abria mesmo assim (corrigido).
- **PC, janela de Pedidos**: QR code (190 px) + link + copiar, sempre visível. Link = `WhatsAppSettings.OnlineRequestLink` (endereço cadastrado em ☁ Pedidos pela internet ou, se vazio, `DefaultCloudUrl` = https://lyravoxen-pedidos.ferkt319.workers.dev) + `/pedido`.
- **Verificação de erros sem compilador**: `tests/csharp_lint.py` (usings faltando, campos `_x` sem declaração, chamadas sem definição, membros estáticos inexistentes) — validado injetando erros; projeto real limpo. Assinaturas dos métodos antigos chamados pelo código novo conferidas à mão. O CI (`windows-build.yml`) também roda `dotnet run` do projeto de testes: um `Check` falhando derruba o build. Rode também `python3 tests/help_coverage.py`.
- Testes JS: 291 (celular 110, nomes/Vagalume 70, leitores 41, worker 30, formulários 23, áudio 17).


## 23. Retomada IA de sincronismo — CI #1739 validado e continuidade (2026-12-06)

- Frente ativa: `feature/ai-lyrics-sync-engine` (Windows AI Lyrics Sync Engine). Não misturar com a implementação Android/DeX/PhoneBox e não alterar `main` nem fazer merge.
- Corrigida a retenção do `AiPreparationStatusFeed`: limite em memória alinhado a 200, com regressão cobrindo retenção e estados mais recentes. Commit funcional corretivo: `ea30d0608ccb7b3c1d3d9a446bbf9bc854e1fffe`. Commit adicional de estilo no mesmo arquivo: `6fd9edc7386c836cc3a431398cf6200513f4c69d`.
- Diagnóstico CI: #1735 falhou na projeção WordCue→LyricCue; #1736/#1737 tinham CS0128 por variável `boundedStatusFeed` duplicada; #1738 falhou porque teste esperava 200 e implementação mantinha 250.
- CI #1739 — Run `47684066288` — terminou **completed / success**. Restore, Windows publish/build, suíte `Test cue timeline`, ZIP portátil, upload do executável, upload do ZIP, instalação Inno Setup, geração do instalador e upload do instalador concluídos com sucesso. Não repetir diagnóstico/correção dessas falhas, salvo se novo CI apontar regressão.
- Percentual funcional IA permanece **87/100** (13 pontos). A correção e a compilação verde validam estabilidade, mas não geram avanço artificial de capacidade. Fonte única dos pesos: `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`.
- Pendências funcionais ponderadas: alinhamento musical/forced alignment real; identidade de arranjo temporal completa (variação local de andamento/cortes/repetições e gravações alternativas); aplicação segura de perfis para gravações/YouTube; projeção palavra-a-palavra no Holyrics; aceite manual em PC Windows com áudio real e projeção. Dois pontos de aceite físico seguem reservados no checklist.
- Nova diretriz de seleção de letras: priorizar **Português brasileiro (pt-BR)** na descoberta e ranking quando compatível com a gravação e sincronismo. Preservar original e metadados; nunca traduzir silenciosamente; rotular idioma/versão; permitir escolha manual. Identidade da gravação e precisão temporal têm precedência sobre mero idioma.
- Roadmap pedido pelo usuário (futuro, NÃO implementado nesta frente): independência do Holyrics/Rolyrics; adaptadores próprios para projeção/controle; acervo próprio de letras com proveniência e idioma; catálogo bíblico extensível incluindo versões evangélicas e as desejadas, somente após verificar licença/autorização; área Utilitários com Imagens, Vídeos, Slides e Sorteios; área Temas com fundos independentes para letras/Bíblia/sorteio, estáticos e animados; importação/exportação segura celular↔PC com integridade e preservação de metadados; pesquisa prévia de projetos open source gratuitos, ativos, compatíveis e leves. Repositórios públicos não implicam licença livre para redistribuir conteúdo bíblico.
- Próxima ação técnica: ler checklist/progress/spec/handoff e conferir HEAD da branch; avançar os pontos restantes do motor IA em lotes grandes, protegidos pelos testes. Não misturar a implementação dos utilitários/Bíblia/temas com a estabilização do motor. Para qualquer aumento percentual, demonstrar código conectado, testes e evidência CI conforme os pesos.
- Documentos a consultar primeiro: `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`, `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`, `docs/AI_LYRICS_SYNC_ENGINE_HANDOFF.md`, `docs/AI_LYRICS_SYNC_ENGINE_SPEC.md`, `docs/AI_AUTOMATIC_PREPARATION_QUICK_GUIDE.md` e `docs/AI_LYRICS_SYNC_ENGINE_MANUAL_ACCEPTANCE.md`.


---

## Atualização cronológica — Lotes 28, 29 e 30 (2026-12-06)

> Esta entrada substitui o estado funcional anterior de 87/100 registrado acima. O percentual atual é calculado pela checklist ponderada, não por número de commits.

### Lote 28 — backend local opcional WhisperX

- Adicionado `WhisperXForcedAlignmentClient.cs`: processo Python separado, protocolo JSON v1, timeout configurável, prioridade baixa, limite de threads e cancelamento da árvore de processos.
- Adicionado `tools/whisperx-aligner/align.py`: worker WhisperX local/CPU, português `pt`, variáveis offline Hugging Face/Transformers, sem download automático de modelos.
- Configuração explícita em `%APPDATA%\Lyravoxen\whisperx-alignment.json`; Python e pesos não entram no instalador base.
- Integração no fluxo de sincronização somente para arquivo de áudio local e letra de referência. Saída permanece `NeedsReview`; score acústico `AlignmentScore` é separado da cobertura lexical `Confidence`.
- Parser valida versão do protocolo, quantidade de palavras, duração, ordem, sobreposição e timeline. Fallback mantém o rascunho ASR se o worker falhar, exceder timeout ou retornar dados inválidos.
- Guia: `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md`.
- Teste manual de sintaxe Python executado com `compile(...)`, resultado OK.
- CI #1809 — Run `47686919441` — **completed / success** (Restore, Build, Test cue timeline, ZIP portátil, instalador e uploads).
- A checklist atribui 2 pontos à infraestrutura e integração testadas: 1 para worker/protocolo/offline/timeout/cancelamento e 1 para integração/fallback/validação fail-closed. Não há crédito pela precisão musical sem teste de modelo real.

### Lote 29 — identidade exata para vídeo YouTube

- `SyncProfile` agora grava `SourceVideoId` e `SourceDurationSeconds` para perfis sem arquivo local.
- Aprovação manual exige o mesmo ID YouTube, duração dentro de 0,5 s, composição exata, revisão exata da letra, confiança média mínima de 90%, cada palavra >=82%, timeline válida e confirmação do operador.
- Reutilização automática só ocorre para o mesmo ID/duração/revisão; não há fallback por título, artista, semelhança de arranjo ou outro vídeo.
- Arquivo local continua exigindo SHA-256 exato. O ID YouTube é identificador estável da origem, não hash criptográfico do áudio; alteração do conteúdo preservando ID e duração não é detectada.
- Testes cobrem ID diferente, duração diferente, revisão diferente, lookup exato e rejeição de aplicação a outro ID.
- CI #1821 — Run `47687330074` — **completed / success**.

### Lote 30 — projeção palavra a palavra no Holyrics

- Adicionado `HolyricsWordSlideBuilder.cs`: gera uma Quick Presentation com um slide por palavra, preserva a frase e destaca a palavra ativa com StyledText ciano/negrito.
- `HolyricsClient` envia os slides e navega por `ActionGoToIndex`; o MainWindow atualiza o índice com timestamps do áudio local e do player YouTube.
- Permissão `ActionGoToIndex` é opcional. O array de slides requer Holyrics API Server Local v2.23+; sem permissão, versão compatível ou navegação funcional, há fallback para projeção por frase.
- A sequência consome apenas WordCue já `Validated`; não gera timestamps nem aprova perfil. Playback end fecha a Quick Presentation e a projeção manual pode substituir a sequência.
- Testes cobrem slide por palavra, mapeamento de índice, StyledText, escape de texto e rejeição de cues fora de ordem.
- CI #1838 — Run `47687951804` — **completed / success**.
- CI #1846 — Run `47688160561` — **completed / success**, validando também a versão com fallback imediato e reconstrução da sequência quando os tempos mudam.

### Estado ponderado atual

- **92/100 concluído; 8 pontos restantes.**
- `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md` é a fonte única dos pesos e do cálculo.
- Restam 6 pontos de validação real do forced alignment: executar modelo pt local com gravações de canto pt-BR, comparar com referência manual e medir erros/omissões/deslocamentos.
- Restam 2 pontos de aceite físico em Windows real, Holyrics e projeção; somente o usuário pode executar esse aceite no seu equipamento.
- Documentação atualizada: checklist, progress, handoff, spec, manual acceptance e guia WhisperX.
- Frente exclusiva: `feature/ai-lyrics-sync-engine`. Não alterar `main`, não fazer merge automático, não misturar com Android/APK/DeX/PhoneBox.
- A frente futura de independência do Holyrics/Rolyrics continua separada pelo arquivo raiz `COMANDO_INICIO_INDEPENDENCIA_HOLYRICS.md`; não iniciar essa frente agora.

### Próxima ação

1. Conferir HEAD real e CI mais recente da branch.
2. Preparar o ambiente opcional conforme `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md`.
3. Executar WhisperX em amostra autorizada de canto pt-BR e comparar tempos palavra a palavra com referência manual.
4. Ajustar o alinhamento e os gates com evidência; atualizar checklist somente pelos pontos realmente validados.
5. Depois, entregar ao usuário o artefato Windows para os testes físicos reservados.


### Registro final da conversa — comando de retomada

- Criado `COMANDO_RETOMADA_LYRAVOXEN_IA.md` na raiz da branch para iniciar a próxima conversa sem recomeçar.
- Último HEAD documental: `885b04a656e364441fbbe03c094818d8515bb13a`; último código validado: `5730e9754f7bc4618997e44f0c16e6207a452988`.
- Último CI completo de código: #1846, Run ID `47688160561`, **completed / success**.
- Percentual funcional ponderado atual: **92/100**. Restam 6 pontos de validação real WhisperX em canto pt-BR e 2 pontos de aceite físico Windows/Holyrics/projeção.


## Lote 31 — avaliação independente WhisperX pt-BR (2026-12-06)

- Criados `docs/WHISPERX_MUSICAL_VALIDATION_PROTOCOL.md`, `tools/whisperx-aligner/evaluate_alignment.py` e `tests/fixtures/whisperx-evaluation/README.md`.
- O protocolo prevê três ou mais gravações autorizadas, anotação manual independente, occurrence_id/section_id de refrões, camadas vocais e métricas de omissões, extras, erro mediano/P95, CPU, RAM e duração.
- Teste sintético de lógica do pareador passou: 2 palavras pareadas, 1 omissão, 0 extras, mediana 70 ms. Esse valor é sintético e NÃO constitui precisão musical.
- Checklist ponderada preservada em 92/100. Os 6 pontos musicais não são concedidos sem áudio real e anotação independente; 2 pontos físicos seguem pendentes.
- Limitação de ambiente: não foi possível acessar o PC Windows, o modelo local ou gravações autorizadas nesta sessão. Não registrar métricas acústicas/recursos fictícias.
- Atualizados progress, handoff e manual acceptance. Próximo passo: executar protocolo no Windows autorizado, em modo offline após cache do modelo pt.


## Lote 32 — endurecimento do avaliador WhisperX (2026-12-06)

- Endurecida a validação de entrada do `tools/whisperx-aligner/evaluate_alignment.py`: objeto raiz, elementos como objetos, timestamps numéricos e finitos, estrutura de resources e tolerância finita/não negativa.
- Teste CLI local executado com fixture sintética temporária: PASS; métricas esperadas foram 2 palavras pareadas, 1 omitida, 0 extras e mediana 70 ms. Casos inválidos de tolerância e timestamp foram rejeitados (exit code 2).
- Nenhuma gravação real/modelo foi executado; nenhum ponto adicional na checklist e nenhum claim de precisão musical.
- CI pós-lote ainda precisa confirmar build/testes Windows.


## Lote 33 — regressão de CLI do avaliador na suíte Windows (2026-12-06)

- Integrado teste do CLI Python ao projeto `Lyravoxen.TimelineTests`, com cópia do script para a saída do projeto e execução com fixture sintética determinística.
- O teste valida os campos: 2 pareadas, 1 omitida, 0 extras e mediana 70 ms; exige também rejeição de tolerâncias -1, NaN e Infinity (exit code 2).
- A suíte executa apenas dados sintéticos, não requer modelo WhisperX nem gravações reais.
- Script Python foi compilado por `compile(...)` e executado localmente no container: PASS; métricas sintéticas e entradas inválidas também PASS.
- Encontrado e removido um primeiro bloco duplicado/inválido da tentativa inicial de integração; teste consolidado usa o caminho de arquivo copiado no diretório de saída do projeto de testes.
- O CI Windows ainda precisa executar após os commits deste lote para confirmar compatibilidade com o runner e disponibilidade do Python no PATH.
- Checklist funcional permanece 92/100: sem evidência musical real e sem aceite físico, nenhum ponto adicional.


## Lote 33 — avaliação executável integrada à suíte de CI (2026-12-06)

- A suíte `Lyravoxen.TimelineTests` copia `tools/whisperx-aligner/evaluate_alignment.py` para sua pasta de saída e executa o CLI com fixture sintética.
- O teste verifica as contagens (2 pareadas, 1 omitida, 0 extras), mediana sintética 70 ms e rejeição das tolerâncias inválidas -1, NaN e Infinity.
- A fixture é artificial; valida o avaliador e sua integração, não qualidade do modelo, não precisão musical.
- Run Windows #1880, Run ID `47689793580`, commit `c94da7310136efde64d1d2127f90d1db2eb2b3b7`: no último acompanhamento estava in_progress, aguardando setup/restore/build/testes/empacotamento. Confirmar resultado terminal antes de declarar CI verde.
- O push documental posterior avançou HEAD para `024a3cf420fe2c6bb11cf5b77a3a0b50f15ba67d`; esse commit não tem run associado no instante do registro. Se #1880 passar, ele valida a árvore de código-testes; docs posteriores não alteram binários.
- Checklist permanece 92/100: 6 pontos dependem de áudio autorizado real, referência independente e medição; 2 pontos dependem do teste físico do usuário.


## Lote 34 — diagnóstico/correção CI #1880 (2026-12-06)

- Log real do run `47689793580` mostrou Build do aplicativo passou e compilação da suíte falhou por `System.Diagnostics.ProcessStartInfo/Process` sem namespace importado.
- Inserido `using System.Diagnostics;` na suíte, preservando os testes do motor.
- Hardening adicional no script evaluator: verificar item como dict antes de usar .get e verificar objeto raiz JSON. Testes CI também cobrem raiz array, item null e timestamp não numérico.
- Teste CLI do avaliador rodado localmente: fixture sintética, tolerância -1/NaN/Infinity, raiz array, item null e timestamp textual; todos com códigos esperados. Mediana 70 ms / P95 74,5 ms na fixture é sintético, não avaliação musical.
- O novo Windows CI após a correção ainda precisa concluir. Nenhuma precisão musical foi declarada e checklist permanece 92/100.


## Confirmação CI #1889 — testes e instalador verdes (2026-12-06)

- Run ID `47689995404`, commit `a89fbc9c76cb834e396da8f424d08f8bf42c2bb9`.
- Restore, Build, Test cue timeline, ZIP portátil, uploads executável/ZIP, instalação Inno Setup, build de instalador e upload do instalador concluíram com success nas etapas observadas.
- A falha #1880 foi resolvida com import `System.Diagnostics`; avaliador hardening e casos sintéticos também passaram.
- Não é evidência de precisão musical nem substitui gravações reais/ref manual. Peso continua 92/100.


## Correção CI #1891 — variável do script de avaliação (2026-12-06)

- Run #1891 / `47690075697` falhou em `Test cue timeline`: três novos casos de JSON malformado referenciavam `evaluatorScript`, mas a variável nesse escopo se chama `pythonScript`.
- Corrigida a referência para `pythonScript`. O teste mantém casos de raiz JSON array, item null e timestamp não numérico.
- CI #1889 segue completed/success com Build, suíte, ZIP e instalador para o commit `a89fbc9...`; #1891 é execução intermediária que não inclui ainda o fix.
- O novo commit precisa de outro CI; não aumentar percentual pela correção.


## Correção CI #1891 e verificação pendente #1905 (2026-12-06)

- CI #1891 / Run `47690075697` falhou em `Test cue timeline` porque o bloco para JSON malformado referenciava variável fora de escopo `evaluatorScript` em vez de `pythonScript`.
- Corrigido em `90a927826a9df790265a814a376bd3c95395657b`. Casos continuam verificando item nulo, raiz array e tempo textual não numérico com exit code 2.
- CI #1905 / Run `47690228901` foi iniciado para o commit corrigido; no momento do registro estava em checkout. Não afirmar sucesso até terminar Restore, Build, Test cue timeline, ZIP e instalador.
- CI #1889 / Run `47689995404` é evidência verde completa para o commit anterior `a89fbc9...`, com todos os passos inclusive installer upload e três artifacts disponíveis.
- Peso permanece 92/100. Não houve áudio real de canto pt-BR nem aceite físico nesta sessão.

## Verificação CLI local e modelo pt (2026-12-06)

- O avaliador foi executado com fixture sintética no ambiente local: PASS; 2 pareadas, 1 omitida, 0 extras, mediana 70 ms e P95 74,5 ms — valores artificiais.
- Seis entradas inválidas foram rejeitadas com exit code 2: três tolerâncias inválidas, raiz array, item null e timestamp textual.
- O guia WhisperX requer cache explícito do modelo de alinhamento pt com Python 3.11/PyTorch CPU/WhisperX/FFmpeg e depois modo offline; o hook é para áudio local, não URL stream sem arquivo.
- CI #1905 / Run `47690228901` passou Build e estava executando Test cue timeline na última leitura. Confirmar resultado terminal.
- Nenhum áudio real foi processado e o percentual permanece 92/100.

## Correção diretamente no HEAD e CI #1919 (2026-12-06)

- O CI #1905 falhou em commit que não tinha import System.Diagnostics; a cronologia de commits intermediários tornou o estado incongruente.
- Atualizado o arquivo de testes diretamente no HEAD atual, commit `5385db378c033bd4ca79472ead1b321d9576ed20`: import Diagnostics e todas as chamadas de script com variável `pythonScript` correta.
- Run #1919 / `47690435999` foi aberto para o SHA exato corrigido. Aguardar build, suite e installer.
- Nenhuma precisão musical medida, sem aumento de checklist (92/100).


## Run #1919 — build e testes do HEAD corrigido (2026-12-06)

- Run ID `47690435999`, SHA `5385db378c033bd4ca79472ead1b321d9576ed20`.
- Build, Test cue timeline, ZIP portátil e uploads do app e ZIP passaram; Inno Setup foi instalado com sucesso. Build/Upload do instalador ainda em andamento na última consulta.
- Artefatos: app Windows x64 ID `16005410631`; ZIP portátil ID `16004816769`.
- Testes sintéticos apenas. Sem WhisperX real/áudio pt-BR e sem aumento do 92/100.

## CI #1919 — concluído com sucesso e artefatos completos (2026-12-06)

- Run ID `47690435999`, run #1919, SHA de código `5385db378c033bd4ca79472ead1b321d9576ed20`.
- Todas as etapas concluídas com success: Restore, Build, Test cue timeline, ZIP portátil, upload Windows x64, upload ZIP, instalação Inno Setup, Build Windows installer e upload do instalador.
- Artefato app x64: ID `16005410631`, 75,76 MB, SHA256 `5c37fb9e2e7b07f3adfdeb73a3e6e969b7b6274412d761d818c9eb6d0989b174`.
- Artefato ZIP portátil: ID `16004816769`, 75,80 MB, SHA256 `75b7f6ca7e70cfb739b75ae16c369ca5af351805f8b3bdcf59710d3671c8b9f5`.
- Artefato instalador: ID `16004882335`, 53,28 MB, SHA256 `30f0d82de48987e7164547a41428797a5e6287d9e3e7f13fb62a94e17d0cc5b5`.
- Esse CI valida a árvore de código/testes e pacote Windows. O teste do avaliador usa dados sintéticos e não executa WhisperX nem mede alinhamento acústico real.
- Checklist ponderada permanece 92/100. Próximos 6 pontos precisam de pelo menos três gravações autorizadas pt-BR com anotação independente; 2 pontos finais dependem de teste físico Windows/Holyrics/projeção.


## Retificação Run #1919 — conclusão terminal (2026-12-06)

Atualiza o estado provisório: Run #1919 `47690435999` concluiu completed/success com todas as etapas, inclusive build e upload do instalador. Artifact IDs: `16005410631`, `16004816769`, `16004882335`. O CI não é validação acústica; peso oficial 92/100.

## Lotes 36–40 — avaliação musical e preparo offline (2026-12-06)
- Avaliador passa a isolar seção/ocorrência/camada e reportar erros absolutos de início/fim/ponto médio, mediana/P95 e grupos extras previstos.
- Scripts novos `verify_model.py` e `prepare_whisperx_pt.ps1`: instalação opt-in de Python venv, PyTorch CPU, WhisperX, cache modelo pt e verificação offline.
- Testes de regressão para refrão repetido e backing vocals; CI valida o CLI e a distribuição dos scripts, não carrega o modelo real.
- Falha intermediária por assertion de métrica obsoleta corrigida no SHA `c775c675306ec2b6608397dc27c2e7b5a62f7ccc`; CI #1961 / `47691882283` em andamento.
- Sem áudios reais ou teste físico; checklist permanece 92/100.

## Lotes 41–43 — telemetria CPU/RAM/duração (2026-12-06)
- Adicionado ao worker: elapsed_seconds, CPU média do processo e RSS RAM ao fim via psutil opcional.
- Setup instala psutil. C# parseia/preserva métricas e rejeita valores inválidos.
- Testes sintéticos adicionados para valores válidos e CPU negativa.
- RAM é RSS ao final, não pico; telemetria ausente é null.
- CI #1973 / `47692071078` em andamento no commit de teste de telemetria; confirmar resultado.
- Nenhuma evidência musical real; permanece 92/100.

## Lotes 44–45 — persistência de métricas WhisperX (2026-12-06)
- Identificado que a telemetria estava apenas no resultado transitório e não era persistida no perfil.
- Campos opcionais adicionados a SyncProfile; MainWindow salva valores CPU/RSS/elapsed e registra log.
- Teste round-trip de SaveAsync/LoadAsync verifica os três campos.
- CI #1988 / `47692337700` em andamento; conferir resultado.
- Sem áudio autorizado, nenhuma precisão musical declarada; continua 92/100.

## CI #1988 — telemetria persistida validada (2026-12-06)
- Run `47692337700`, SHA `b4a9c0b76541ea69c5b9ed107c5a52d8cc561c4b`: completed/success em build, suite, ZIP e instalador.
- Artefatos: app `16004858215`, portable `16004703680`, installer `16005222717`; hashes no registro de continuidade.
- Testes verificam round-trip dos campos CPU/RSS/elapsed em SyncProfile.
- Conversor CSV foi criado em commit posterior e aguarda CI; sem áudio real, 92/100.

## CI #2000 e #2004 — métricas e conversor CSV
- #2000 `47692490019` completed/success com três artefatos Windows: app `16005364522`, ZIP `16005617799`, installer `16005961159`.
- #2004 `47692604985` Build/Test cue timeline success; pipeline de CSV manual para JSON e avaliação passou, incluindo separação de refrões/camadas.
- #2012 valida a correção de flags offline herdadas no script de preparação; pendente na última leitura.
- Não há validação acústica real; permanece 92/100.

## Lotes 46–50 — modelo e batch runner reproduzíveis
- Alinhador pt fixado ao modelo Hugging Face `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`.
- Manifesto de ambiente registra versão Python/PyTorch/WhisperX, modelo e hash opcional do diretório.
- Batch runner exige 3 faixas autorizadas, repete execuções offline, salva worker_response/CSV, hashes de áudio/letra e métricas; interrompe se fontes mudarem.
- Teste automatizado executa três casos/two runs com worker simulado; CI #2030 completo SUCCESS. CI #2037–#2041 Build/Test passaram; #2050 valida opções finais.
- Sem gravações reais ou aceite físico: 92/100.

## Lote 51 — persistência do identificador de alinhamento (2026-12-06)
- Adicionado `alignment_model` ao protocolo do worker.
- Cliente valida o modelo esperado e preserva ID no resultado.
- SyncProfile persiste AlignmentModel; MainWindow transfere para NeedsReview e loga.
- Testes cobrem identidade esperada, rejeição de modelo inesperado e persistência.
- CI #2069 / `47693779897` aguarda conclusão.
- Sem gravações reais, sem avanço de checklist (92/100).

## Lote 52 — gate de manifesto offline no batch runner (2026-12-06)
- Batch runner exige manifesto verificado offline e confere idioma, device CPU, ID do modelo e caminho exato do cache usado.
- Teste fake worker cria manifesto/diretório e exercita três faixas e repetições.
- CI #2080 `47693946232` Build/Test success; #2083 `47694000932` em andamento no último acompanhamento.
- Perfil agora guarda AlignmentModel. Sem áudio real, 92/100.

## CI #2080–#2084 — fixture do manifesto offline
- #2080: teste fake não fornecia --environment-manifest.
- #2083: manifesto fake sem device=cpu e model_directory.
- Atualizados fixture e argumentos; gate permanece estrito.
- #2084: Build/Test cue timeline passaram, ZIP e uploads app/ZIP concluídos; installer em andamento.
- Não é erro de modelo real; não houve áudio. 92/100.

## CI #2084 — gate offline e batch runner aprovados
- Run `47694024147`, SHA `864de56c3bb6ac0035b800aa163a7f93612d3cdc`, completed/success em todas as etapas.
- Artefatos app `16005853467`, portable ZIP `16005874832`, installer `16006615593`; hashes no progresso/retomada.
- Testes validaram manifesto verified_offline e diretório exato com fake worker. Não é execução WhisperX real.
- 92/100 permanece até três gravações autorizadas e aceite físico.

## Lotes 53–54 — repetibilidade e drift temporal (2026-12-06)
- Batch runner mede estabilidade de sequência e jitter entre execuções repetidas.
- Avaliador calcula drift assinado ms/min global e por seção/ocorrência/camada.
- CI #2107 `47694372578` passou Build/Test cue timeline, incluindo batch fake de 3 casos/2 repetições.
- Drift aguarda CI posterior; não há gravação real, total 92/100.

## Correção CI #2110–#2128 — grupo previsto sem referência
- Drift por grupo gerou KeyError para grupo backing-only; default agora fornece listas vazias e métricas null.
- Fix commit `801853ab059d848566e6ed19fc91817964143f27`.
- Run #2128 / `47694615848` iniciado para confirmar.
- Nenhum áudio real; 92/100.

## CI #2128 — drift por grupo aprovado
Run `47694615848` Build/Test cue timeline success; grupo só previsto agora gera métricas vazias/null sem KeyError. App artifact `16006233132`, ZIP `16006447318`; installer em preparação. #2135 valida batch runner atualizado.

## CI #2135 — fingerprint e repetibilidade
Run `47694689019`: Build/Test cue timeline success para runner com manifesto offline, 3 casos, duas execuções, hashes e jitter. App artifact `16006786222`, ZIP `16007190349`; installer em construção.

## CI #2135 — runner e drift completos no Windows
Run `47694689019` completed/success, incluindo installer. App `16006786222`, portable ZIP `16007190349`, installer `16007245199`. Teste fake de repetibilidade/hashes/drift passou. Sem gravações WhisperX reais, 92/100.

## Dependência de dados para validação real
Nenhuma gravação de áudio foi encontrada na conversa ou Library. O batch runner está pronto, mas precisa de pelo menos três gravações autorizadas pt-BR e referências manuais. Sem isso, os 6 pontos musicais e 2 físicos permanecem não validados.

## Templates de entrada para a validação real
Criados `tests/fixtures/whisperx-evaluation/manifest.example.json` (3 faixas) e `annotations.example.csv` (colunas de palavra/tempo/seção/ocorrência/camada). Copiar para pasta local, preencher caminhos e anotações; manter áudios e resultados fora do Git.
