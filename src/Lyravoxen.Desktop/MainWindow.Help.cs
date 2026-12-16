using System.Windows;
using Lyravoxen.Services;

namespace Lyravoxen;

// ❓ Ajuda: a última aba (ou a tecla F1) abre uma janelinha explicando a aba atual e cada botão.
public partial class MainWindow
{
    private sealed record HelpItem(string Name, string Text);
    private sealed record HelpPage(string Title, string Intro, HelpItem[] Items);

    private System.Windows.Controls.TabItem? _helpTab;
    private object? _lastTab;
    private Window? _helpWindow;

    private void InitializeHelp()
    {
        _helpTab = new System.Windows.Controls.TabItem
        {
            Header = new System.Windows.Controls.StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                VerticalAlignment = System.Windows.VerticalAlignment.Center,
                Children =
                {
                    new System.Windows.Controls.Border
                    {
                        Width = 29, Height = 29, CornerRadius = new CornerRadius(15),
                        Background = Hex("#8B4DE8"), BorderBrush = Hex("#FFFFFF"),
                        BorderThickness = new Thickness(1.5), Margin = new Thickness(0, 0, 8, 0),
                        Child = new System.Windows.Controls.TextBlock
                        {
                            Text = "?", Foreground = Hex("#FFFFFF"), FontSize = 14,
                            FontWeight = FontWeights.Black,
                            HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                            VerticalAlignment = System.Windows.VerticalAlignment.Center
                        }
                    },
                    new System.Windows.Controls.TextBlock
                    {
                        Text = "Ajuda", VerticalAlignment = System.Windows.VerticalAlignment.Center,
                        FontSize = 12, FontWeight = FontWeights.Bold
                    }
                }
            }
        };
        WorkspaceTabs.Items.Add(_helpTab);
        _lastTab = WorkspaceTabs.SelectedItem;
        WorkspaceTabs.SelectionChanged += (_, e) =>
        {
            if (!ReferenceEquals(e.OriginalSource, WorkspaceTabs)) return;
            if (ReferenceEquals(WorkspaceTabs.SelectedItem, _helpTab))
            {
                var target = _lastTab ?? WorkspaceTabs.Items[0];
                WorkspaceTabs.SelectedItem = target;
                ShowHelp(target);
            }
            else
            {
                _lastTab = WorkspaceTabs.SelectedItem;
            }
        };
    }

    private HelpPage GetHelpPage(object? tab)
    {
        if (ReferenceEquals(tab, OfflineLibraryTab)) return OfflineLibraryHelp;
        if (ReferenceEquals(tab, BibleWorkspaceTab)) return BibleHelp;
        if (ReferenceEquals(tab, ManualSyncTab)) return RegisterHelp;
        if (ReferenceEquals(tab, AiWorkspaceTab)) return AiHelp;
        if (ReferenceEquals(tab, NextMusicTab))
            return NextSongHelp;
        return LiveHelp;
    }

    private void ShowHelp(object? tab)
    {
        var page = GetHelpPage(tab);
        _helpWindow?.Close();

        var text = Hex(App.IsLightTheme ? "#17324D" : "#F2F6F8");
        var muted = Hex(App.IsLightTheme ? "#536D83" : "#B5C8E7");
        var stack = new System.Windows.Controls.StackPanel { Margin = new Thickness(18) };
        stack.Children.Add(new System.Windows.Controls.TextBlock
        {
            Text = page.Title, FontSize = 22, FontWeight = FontWeights.Bold, Foreground = text, Margin = new Thickness(0, 0, 0, 8)
        });
        stack.Children.Add(new System.Windows.Controls.TextBlock
        {
            Text = page.Intro, FontSize = 14, TextWrapping = TextWrapping.Wrap, Foreground = text, Margin = new Thickness(0, 0, 0, 14)
        });
        stack.Children.Add(new System.Windows.Controls.TextBlock
        {
            Text = "BOTÕES E RECURSOS (clique para abrir)", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = muted, Margin = new Thickness(0, 0, 0, 6)
        });

        var search = new System.Windows.Controls.TextBox
        {
            Margin = new Thickness(0, 0, 0, 10), MinHeight = 32,
            ToolTip = "Pesquisar assunto ou botão na ajuda desta aba"
        };
        stack.Children.Add(new System.Windows.Controls.TextBlock
        {
            Text = "Pesquisar na ajuda", Foreground = muted, Margin = new Thickness(0, 0, 0, 4)
        });
        stack.Children.Add(search);
        var expanders = new List<System.Windows.Controls.Expander>();
        foreach (var item in page.Items)
        {
            var expander = new System.Windows.Controls.Expander
            {
                Header = item.Name,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = text,
                Background = Hex(App.IsLightTheme ? "#EAF2F8" : "#0B2450"),
                BorderBrush = Hex(App.IsLightTheme ? "#A8C3D5" : "#245B88"),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 7, 10, 7),
                Margin = new Thickness(0, 0, 0, 6),
                Content = new System.Windows.Controls.TextBlock
                {
                    Text = item.Text, FontSize = 13, FontWeight = FontWeights.Normal, TextWrapping = TextWrapping.Wrap,
                    Foreground = muted, Margin = new Thickness(18, 4, 0, 8)
                }
            };
            expanders.Add(expander);
            stack.Children.Add(expander);
        }

        search.TextChanged += (_, _) =>
        {
            var term = search.Text.Trim();
            for (var i = 0; i < expanders.Count; i++)
            {
                var item = page.Items[i];
                var found = term.Length == 0 ||
                    item.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                    item.Text.Contains(term, StringComparison.CurrentCultureIgnoreCase);
                expanders[i].Visibility = found ? Visibility.Visible : Visibility.Collapsed;
            }
        };

        var toggle = new System.Windows.Controls.Button { Content = "Abrir tudo", Padding = new Thickness(14, 8, 14, 8), Margin = new Thickness(0, 0, 8, 0), Background = Hex("#123A66"), Foreground = Hex("#F2F6F8"), BorderBrush = Hex("#00D9F5"), BorderThickness = new Thickness(1) };
        var opened = false;
        toggle.Click += (_, _) =>
        {
            opened = !opened;
            foreach (var expander in expanders) expander.IsExpanded = opened;
            toggle.Content = opened ? "Recolher tudo" : "Abrir tudo";
        };
        var close = new System.Windows.Controls.Button { Content = "Fechar", Padding = new Thickness(20, 8, 20, 8), IsCancel = true, IsDefault = true, Background = Hex("#087F9E"), Foreground = Hex("#FFFFFF"), BorderBrush = Hex("#00D9F5"), BorderThickness = new Thickness(1) };

        var buttons = new System.Windows.Controls.StackPanel
        {
            Orientation = System.Windows.Controls.Orientation.Horizontal,
            HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
            Margin = new Thickness(12)
        };
        buttons.Children.Add(toggle);
        buttons.Children.Add(close);

        var dock = new System.Windows.Controls.DockPanel();
        System.Windows.Controls.DockPanel.SetDock(buttons, System.Windows.Controls.Dock.Bottom);
        dock.Children.Add(buttons);
        dock.Children.Add(new System.Windows.Controls.ScrollViewer { Content = stack, VerticalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Auto });

        var window = new Window
        {
            Title = "Ajuda — " + page.Title,
            Owner = this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = 580,
            Height = 640,
            Background = Hex(App.IsLightTheme ? "#F4F8FC" : "#06152F"),
            Content = dock
        };
        close.Click += (_, _) => window.Close();
        window.Closed += (_, _) => { if (ReferenceEquals(_helpWindow, window)) _helpWindow = null; };
        _helpWindow = window;
        window.Show();
    }

    private static readonly HelpPage OfflineLibraryHelp = new(
        "Biblioteca Offline",
        "Organize cópias locais para tocar músicas mesmo sem internet. Os arquivos de áudio ficam separados das letras e dos dados.",
        new[]
        {
            new HelpItem("📁 Escolher pasta de armazenamento", "Escolha a pasta principal onde o Lyravoxen guardará músicas, letras e dados. O aplicativo cria Musicas, Letras, Dados e Temporarios e lembra o caminho nas próximas aberturas. A mudança de pasta preserva o arquivo de letras anterior e copia uma cópia para o novo local, sem apagar a pasta antiga."),
            new HelpItem("Letras permanentes", "As letras completas e as frases sincronizadas são salvas em Letras/letras-permanentes.json, com cópia de segurança. Apagar uma cópia de áudio ou remover um atalho da biblioteca não apaga esse arquivo. Ao carregar novamente o mesmo vídeo ou URL, o aplicativo tenta recuperar a letra e os tempos arquivados."),
            new HelpItem("Pedidos recebidos", "O botão Baixar offline nos pedidos guarda os arquivos em Musicas e cria a coleção Pedidos recebidos. Links diretos MP3/WAV são validados; links do YouTube podem gerar uma cópia M4A pública pelo yt-dlp oficial, com verificação SHA-256 e confirmação de uso autorizado na primeira utilização. O arquivo M4A é reproduzido pelo MediaElement do Windows. A disponibilidade depende do vídeo; não são usados cookies nem contornados DRM, paywalls ou anúncios."),
            new HelpItem("Validade das cópias", "Ao baixar pelo pedido, escolha 5, 7, 14 ou 30 dias. Ao vencer, a cópia local pode ser removida se não houver outro vínculo válido. Os dados da música e as letras permanentes são preservados."),
            new HelpItem("Escolher destino", "No bloco DOWNLOAD MANUAL — LINK DIRETO MP3/WAV, use Escolher destino para selecionar a pasta física onde o arquivo será salvo. Se não escolher outra, o aplicativo usa a pasta Musicas da Biblioteca Offline."),
            new HelpItem("⬇ Baixar link para esta coleção", "Cole um endereço HTTP ou HTTPS que entregue diretamente um arquivo MP3 ou WAV autorizado. Selecione uma coleção na coluna Pastas e Coleções, escolha o destino físico e clique em Baixar link para esta coleção. O arquivo é validado, registrado na coleção selecionada e recebe validade de 5, 7, 14 ou 30 dias. Páginas de vídeo do YouTube não são links diretos de arquivo e não são aceitas neste campo.")
        });

    private static readonly HelpPage LiveHelp = new(
        "Ao vivo",
        "Aqui você toca a música (YouTube ou arquivo), acompanha as frases sincronizadas e projeta na tela própria e no Holyrics. " +
        "A navegação das abas fica na lateral esquerda em botões compactos. A área principal permanece dedicada à reprodução, sincronização e prévia. Na barra de ferramentas ficam os comandos de música, Holyrics, controle remoto, diagnóstico, backup, pedidos, fixar à frente e relatório. Os comandos de projeção própria e escolha de fundo não aparecem nesta interface; isso não altera o fluxo de projeção do Holyrics.",
        new[]
        {
            new HelpItem("⌕ Buscar offline", "Pesquisa músicas, intérpretes e trechos de letras já salvos na biblioteca local, sem conexão com a internet."),
            new HelpItem("🌐 Buscar online", "Abre a pesquisa online incorporada para localizar músicas e letras. Exige conexão com a internet."),
            new HelpItem("Carregar música selecionada", "Abre a música selecionada na biblioteca, reproduzindo o arquivo local quando disponível ou carregando o vídeo salvo."),
            new HelpItem("Cancelar preparação", "Interrompe a preparação do ambiente local de IA. A preparação pode ser retomada posteriormente."),
            new HelpItem("Suspender / liberar letra desta gravação", "No menu circular IA, suspenda uma letra incorreta já cadastrada. O áudio continua, a letra não é projetada; a ficha original é preservada em registro local, inclusive após reiniciar. Uma associação errada já identificada por evidência do operador também pode ser suspensa automaticamente para evitar repetir o erro. Isso não significa que uma nova letra ou novos tempos já foram encontrados. Corrija a letra no Cadastro e salve. Só depois de conferir a gravação e a letra, use a mesma ação para liberar. O aplicativo não restaura tempos em uso automaticamente: carregue a faixa novamente. Não use a suspensão para apenas pausar temporariamente a projeção."),
            new HelpItem("Diário de revisão seletiva", "A conferência grava uma cópia íntegra da ficha original e uma proposta separada, com identidade e revisão da gravação. A proposta não altera tempos salvos nem comprova validação acústica. A aprovação e aplicação de correções ainda exigem revisão qualificada; não estão disponíveis pelo celular."),
            new HelpItem("Conferência seletiva da sincronização salva", "Uma referência Validated da gravação exata pode conferir as frases já salvas sem refazer as corretas. A IA faz conferência antecipada de cadastros em Pedidos e Próxima com perfis locais; perfis exatos de vídeo ou áudio só ativam novos tempos e realce após gravar as frases ou confirmar os tempos já salvos. Falha de gravação conserva a ficha e não autoriza novos tempos; a conferência antecipada permanece em revisão até confirmar a duração real em Ao Vivo, mantém os tempos originais que conferem e registra propostas locais para divergências. No menu IA, use Revisar correções de tempo após uma comparação exata, com a reprodução pausada: compare os segundos, selecione as frases e clique em Preparar rascunho para abrir o Cadastro de Letras. Quando uma referência exata permite completar frases faltantes, o mesmo menu apresenta a sequência completa para preparar um rascunho; confira os tempos e ocorrências antes de salvar. Confira ou cancele; nada é salvo ou projetado automaticamente. Se Salvar falhar ao gravar a biblioteca, a sincronização anterior continua ativa e o rascunho fica disponível para nova tentativa. Se a biblioteca for gravada mas o arquivo permanente falhar, o aviso fica separado: verifique a pasta de armazenamento. Para vídeos com ID exato, a revisão pendente fica na biblioteca e pode ser recuperada ao reabrir o programa, sem sobrescrever revisão divergente ou arquivo de outro destino. Áudio local ainda exige conferência manual. Se os tempos ou a identidade forem alterados, o realce por palavra anterior é descartado; a projeção segue por frases elegíveis até nova conferência exata. Propostas não são aplicadas automaticamente nesta etapa; divergência de letra, ordem, versão ou evidência insuficiente exige conferência. Frases provisórias não entram em blocos de projeção automática nem em palavras no Holyrics; frases elegíveis permanecem. Revisões conflitantes recebidas de outro aparelho são preservadas localmente sem sobrescrever uma ficha suspensa ou tempos elegíveis com candidatos provisórios. Conferência manual continua disponível. Suspender letra incorreta é uma ação distinta. A antecipação de um segundo não modifica os tempos cadastrados."),
            new HelpItem("IA musical — botão circular", "Clique no botão IA para Abrir Assistente IA, Sincronizar música atual ou Configuração e teste do Gemini. O anel gira apenas durante processamento, não quando está na fila ou terminou. Passe o mouse para ver a etapa, música e eventual erro. A preparação começa nos Pedidos, depois Próxima música; carregar direto em Ao vivo é a alternativa. O motor respeita a música já em execução."),
            new HelpItem("Estado e segurança da sincronização", "Preparação disponível não significa tempos aprovados. Se o estado indicar revisão ou falha, não aplique uma letra incerta. Confira título, intérprete e gravação. Em Pedidos, cada cartão mostra seu próprio estado; em Próxima música, passe o mouse no aviso para ler os detalhes. No celular, a página IA acompanha o estado do computador; não há segundo motor nem liberação automática de candidato."),
            new HelpItem("Assistente IA", "O painel Assistente IA reúne pesquisa local e online e preparação do alinhador WhisperX em português. Resultados externos e sincronizações de IA só são aplicados automaticamente com VideoId de origem exato e critérios de qualidade aprovados. Sem identidade exata, a prévia permanece em NeedsReview; perfis Validated e fichas originais ficam protegidos."),
            new HelpItem("Carregar YouTube", "Cole o link do vídeo e clique. Tempos salvos da Biblioteca/arquivo e resultados sincronizados externos só entram automaticamente quando o VideoId de origem coincide exatamente com o vídeo consultado e os critérios de qualidade são aprovados. Título/intérprete semelhantes, sem VideoId de origem exato, ficam em NeedsReview: a prévia é mantida, mas nenhum cue é aplicado. Use Revisar candidata ou Conferir / editar para revisar e salvar uma ficha independente. Letra só em texto não rola sozinha; os metadados cadastrados são preservados."),
            new HelpItem("Troca automática online/offline", "Quando a música está tocando pelo YouTube e a conexão cai, o Lyravoxen verifica se existe uma cópia offline válida do mesmo vídeo. Se existir, troca para o arquivo local no ponto atual e mantém a sincronização da letra. Quando a internet volta, prepara o YouTube no segundo atual e só interrompe a cópia local depois que o player online confirma o vídeo correto, a reprodução e a posição. Enquanto essa confirmação não termina, a cópia offline continua sendo a referência do relógio, volume, histórico e letra. Se você trocar de música durante a preparação ou durante a verificação da conexão, a tentativa antiga é descartada sem substituir o player da faixa atual. Sem cópia offline válida, o aplicativo não tem como continuar a música sem internet. A detecção e a retomada automática são tentadas em intervalos curtos; falhas temporárias não devem mandar a música ao começo. Se o salvamento do ponto de reprodução falhar, a posição anterior da biblioteca é preservada e o aplicativo tenta novamente durante a reprodução. Gravações com IDs distintos do YouTube não são tratadas como a mesma música para transferência automática de tempos, mesmo que tenham o mesmo título e intérprete."),
            new HelpItem("Tocar próxima", "Solicita a reprodução da faixa preparada. A seleção só sai da fila após confirmar reprodução; uma falha mantém a faixa, inclusive se a cópia offline estiver vencida. Se o navegador bloquear o início automático, clique no Play do player oficial. Erros 101/150 indicam restrição de incorporação; abra outra versão permitida ou use uma cópia local autorizada. O controle remoto não anuncia que a música já está tocando antes da confirmação."),
            new HelpItem("Letra sincronizada e rascunhos", "O Ao Vivo usa somente a sincronização salva da faixa atual. Alterações não salvas no Cadastro ficam suspensas e isoladas por VideoId: trocar/preparar outra música não abre a janela de substituir letra, não salva nem descarta o rascunho e não muda os tempos que já estão tocando. Ao voltar ao mesmo vídeo, o rascunho é restaurado para continuar a edição."),
            new HelpItem("Usar sincronização salva", "A opção aparece marcada e desabilitada quando a faixa tem tempos sincronizados salvos, protegendo a reprodução. Marque Conferir / editar esta sincronização para liberar a edição em rascunho; se quiser suspender os tempos para pesquisar outra versão, entre primeiro na conferência e então desmarque Usar sincronização salva. A ficha original da Biblioteca/arquivo não é apagada nem alterada. Você pode marcar novamente para restaurar os tempos anteriores."),
            new HelpItem("Conferir / editar esta sincronização", "Com uma sincronização salva ativa, marque Conferir / editar esta sincronização para liberar os campos e revisar a letra em rascunho. A música continua usando os tempos salvos enquanto você confere. As mudanças só substituem a ficha quando você clicar em Salvar cadastro; Cancelar restaura a versão salva. Ao concluir ou cancelar, a edição volta a ficar protegida."),
            new HelpItem("Pedidos como próxima música", "Ao preparar um pedido, o Lyravoxen recupera automaticamente tempos salvos ou sincronizados somente quando o VideoId de origem coincide exatamente com o vídeo preparado e os demais critérios são aprovados. Fichas equivalentes de outro VideoId e resultados externos sem origem exata aparecem como NeedsReview; nenhum cue é aplicado automaticamente. Use Revisar candidata ou Conferir / editar para comparar e salvar uma ficha própria do vídeo do pedido, sem alterar a ficha original nem perfis Validated. Correspondência ambígua nunca é aplicada automaticamente."),
            new HelpItem("Conectar Holyrics", "Informe endereço, porta e token da API do Holyrics e teste. Sem isso o app projeta só na tela própria."),
            new HelpItem("🩺 Diagnóstico", "Faz uma checagem ativa do Holyrics, microfones, modelo/compatibilidade de voz, monitores, catálogo LRCLIB e acesso ao YouTube usado pelo failover. Também informa a faixa atual, a posição, a quantidade de frases temporizadas e se existe uma cópia offline válida correspondente por ID ou por título/intérprete único. O resultado aparece na tela e é copiado."),
            new HelpItem("☁ Backup", "Guarda uma cópia da biblioteca (letras, tempos, mídia) numa pasta de sua escolha, como OneDrive ou Google Drive. É automático ao abrir, a cada 10 minutos e ao fechar. Também restaura em outro computador."),
            new HelpItem("Janela Pedidos recebidos", "Os pedidos aparecem em cartões separados, com o título da música, o nome do conjunto ou cantor, link e situação offline. Use Preparar próxima, Baixar offline, Abrir link ou Descartar pedido. Bloquear IP e Desbloquear IP controlam remetentes. Configurar internet, Configurar WhatsApp, Colar pedido, Importar conversa .txt e Copiar link da rede local ficam em Configurar recebimento de pedidos e links. A janela é um pouco mais compacta sem reduzir as fontes; use a rolagem vertical para percorrer os pedidos. Atualizações preservam a posição e a ação em foco."),
            new HelpItem("📥 Pedidos", "Lista de músicas enviadas pelas pessoas, com o nome de quem enviou e, abaixo, se a música já tem letra (✅ sincronizada para o VideoId exato, 🟡 NeedsReview/sem identidade exata, 🟡 só texto, ❌ não achada). Para cada uma: Preparar como próxima (YouTube), Abrir, Copiar link ou Descartar.\nComo as pessoas enviam:\n• Link da rede local (no topo da janela): funciona no mesmo Wi-Fi.\n• ☁ Pedidos pela internet: link que funciona em qualquer rede, por um serviço gratuito do Cloudflare. O botão gera o código e o passo a passo (LEIA-ME). Informe o endereço e a senha, teste a conexão e divulgue o link /pedido. O app busca os pedidos sozinho.\n• ⚙ WhatsApp: cadastre seu número e o link do grupo e gere o formulário .html para enviar. Ele funciona mesmo no celular sem JavaScript. 💬 copia o texto de convite para colar no grupo.\nPedidos feitos dentro de um grupo: copie as mensagens no WhatsApp Web (Ctrl+C) e elas entram sozinhas; ou use 📋 Importar pedido / 🗂 Importar conversa exportada (.txt). Links repetidos há menos de 2 dias são ignorados."),
            new HelpItem("Buscar ou preparar letra no pedido", "Cada cartão de pedido tem o painel Buscar ou preparar letra. Os campos Título e Intérprete são editáveis; 🔍 Buscar versões consulta o LRCLIB e mostra opções para você conferir antes de usar. Cada resultado informa se está SINCRONIZADA (com tempos) ou SOMENTE TEXTO (sem tempos) e mostra uma prévia. Usar letra sincronizada neste pedido grava os tempos no arquivo permanente vinculado ao ID exato do vídeo; não adiciona música à Biblioteca, não remove o pedido nem altera a faixa que está tocando. Salvar texto e sincronizar por estrofe ou Salvar texto sem tempos guarda apenas o texto e não afirma que ele já está sincronizado. Depois, Preparar como próxima (manter pedido) prepara a faixa sem removê-la da lista e sem substituir outra próxima já preparada. Quando o mesmo vídeo estiver tocando, use Atualizar estado da música, marque cada começo com Marcar estrofe, corrija com ↶ Desfazer última marcação e finalize em Concluir sincronização. Os tempos entre marcações são estimados e devem ser conferidos; esse processo não pausa, busca, reinicia nem muda o volume ou a saída do player. Se outra faixa estiver carregada, a marcação fica desabilitada."),
            new HelpItem("📁 Escolher pasta de armazenamento", "Na Biblioteca Offline, escolha a pasta principal onde o Lyravoxen guardará os arquivos. O aplicativo cria automaticamente as subpastas Musicas, Letras, Dados e Temporarios e lembra a escolha nas próximas aberturas. As letras e sincronizações também são preservadas em um arquivo independente, separado dos áudios; apagar uma cópia de áudio não deve apagar a letra arquivada."),
            new HelpItem("⬇ Baixar offline no pedido", "Na ficha de cada pedido, Baixar offline guarda uma cópia local. Endereços diretos MP3/WAV são baixados e validados. Para links do YouTube, o Lyravoxen pode obter a faixa pública M4A com o yt-dlp oficial, baixado sob demanda e verificado por SHA-256; na primeira utilização, confirme que tem autorização para usar esse conteúdo. Não são usados cookies nem contas, e não há contorno de DRM, paywalls ou anúncios. A disponibilidade depende do vídeo e da plataforma. Se falhar, você pode associar um MP3/WAV autorizado. O pedido é salvo na pasta Pedidos recebidos e vinculado à cópia offline. Escolha 5, 7, 14 ou 30 dias."),
            new HelpItem("🛡 Gerenciar IPs bloqueados / Atualizar bloqueios da internet / Bloquear este IP / Desbloquear", "Gerenciar IPs bloqueados permite revisar remetentes bloqueados. Atualizar bloqueios da internet consulta a lista guardada no Worker. Cada pedido online mostra o IP público de origem quando o Worker atualizado está publicado. Bloquear este IP impede novos pedidos daquele endereço; Desbloquear este IP remove a restrição. O Worker atualizado limita cada IP a 5 envios por 10 minutos. O formulário avisa que IP e horário são registrados para prevenção de abuso. Endereço MAC não é coletado nem pode ser visto pelo site."),
            new HelpItem("Botões da janela de Pedidos", "No topo da janela fica o QR code do link de pedidos pela internet: a pessoa aponta a câmera e abre a página de pedidos (no celular, o botão 📲 QR code dos pedidos online mostra o mesmo QR em tela cheia, para outra pessoa escanear). Copiar link de pedidos: copia o link da rede local. Copiar link da internet: copia o link /pedido do serviço na nuvem.\n☁ Pedidos pela internet (qualquer rede): endereço do serviço e senha, 🧪 Testar conexão, 🔑 Nova senha e 📄 Gerar código do serviço (worker.js), que vem com o passo a passo (LEIA-ME).\n⚙ WhatsApp: número e grupo / formulário: cadastra seu número e o grupo; 📄 Gerar formulário (.html) cria o arquivo para enviar; 💬 Copiar texto de convite para o grupo copia o texto para colar no grupo.\n📋 Importar pedido (colar mensagem) e 🗂 Importar conversa exportada (.txt) trazem pedidos de mensagens do WhatsApp."),
            new HelpItem("🎧 Som do computador no celular", "Na aba ▶ Ao vivo do celular, o cartão \"Som do computador\" tem um medidor que mostra se está saindo som no PC (🔊) ou se está em silêncio (🔇) e o botão \"Ouvir a música do PC\": LIGADO / DESLIGADO, que toca no celular o mesmo som que o computador está tocando, para você ter certeza de que a música rolou. Funciona pela rede Wi-Fi local, sem internet, com um atraso de menos de 1 segundo. O som é captado do Windows e só é enviado enquanto o botão estiver ligado. Se o medidor mostrar silêncio com música tocando, confira o volume e a saída de áudio do PC. No iPhone, desligue o modo silencioso."),
            new HelpItem("📱 Celular", "Mostra o QR code e o PIN para controlar o Lyravoxen pelo celular, na mesma rede Wi-Fi. Trocar PIN gera um PIN novo.\nAba Bíblia: digite ou fale a referência, versículo e capítulo anterior/próximo (o capítulo novo já é projetado desde o versículo 1), Limpar telão. 📲 QR code dos pedidos online: mostra o QR do link de pedidos em tela cheia.\nNa aba ▶ Ao vivo a Buscar na biblioteca e as Últimas músicas salvas ficam no topo.\nAba ▶ Ao vivo:\n• No telão agora: a frase projetada, ◀ Frase / Frase ▶ (modo manual), 🔄 Voltar ao automático, 🧹 Limpar telão (igual ao da Bíblia: fecha a projeção própria e limpa o Holyrics; Voltar ao automático reabre e retoma), ⏪/⏩ 10 s, volume e mudo, pausar/continuar e encerrar.\n• Próxima música: miniatura, prévia da letra, ✅ Confirmar letra ou ✖ Não usar, ✎ Criar letra (cole o texto), ⇄ Trocar campos, ✨ Corrigir nomes, 🔎 Verificar com estes nomes e Tocar próxima.\n• Sem letra com tempos: ⏱ Estimar tempos e 👆 Marcar por toque (botão grande TOQUE no celular).\n• Som do computador: medidor de nível e botão para ouvir a música do PC no celular.\n• 🔗 Colar link do YouTube: vira a próxima (▶ Como próxima) ou entra na fila (➕ Na fila). A 📋 Fila guarda até 20 músicas; quando a próxima começa a tocar, a primeira da fila assume o lugar. Pedidos, biblioteca e últimas salvas também têm ➕ Fila.\n• ⏩ Tocar a próxima sozinha ao terminar e 📝 Buscar o texto automaticamente (com a chave do Vagalume).\n• Pedidos (Preparar), Últimas músicas salvas e busca na biblioteca (Próxima / Tocar já)."),
            new HelpItem("Rascunho e sincronização no controle móvel", "As edições de Letras pelo celular ficam no rascunho do VideoId atual; trocar ou preparar uma faixa não abre a janela de substituir letra e não descarta a edição. Ao Vivo, Pedidos e Próxima Música só aplicam automaticamente cues cuja origem declara o VideoId exato do destino e passa pelos critérios de qualidade. Sem essa identidade, a prévia fica em NeedsReview e nenhum cue é aplicado; o controle móvel mostra o aviso. Para identidade exata, a sincronização fica pronta sem pedir confirmação novamente. Rascunhos isolados por música, perfis Validated e fichas originais permanecem protegidos; correspondência ambígua exige conferência."),
            new HelpItem("📌 Fixar à frente", "Mantém o Lyravoxen por cima das outras janelas."),
            new HelpItem("📋 Relatório", "Copia os registros recentes de uso/erros e acrescenta um retrato da reprodução: faixa, segundo atual, estado do player, frases sincronizadas, última sonda do YouTube e existência, localização e validade da cópia offline correspondente. Use quando o problema acontecer e cole o conteúdo na conversa de suporte."),
            new HelpItem("Configuração e teste do Gemini", "Abre a configuração da API Gemini. Cole sua chave e escolha Salvar neste computador para armazená-la criptografada pelo Windows (DPAPI, usuário atual), fora da pasta do repositório e fora do GitHub. Testar Gemini consulta a lista de modelos liberados para a chave, seleciona um modelo Flash que anuncie generateContent e faz uma geração mínima. O teste não sincroniza áudio nem altera a letra; a sincronização real só será considerada Pronta quando houver evidência independente de alinhamento e concordância dentro de 1,5 segundo. Se a chave não estiver configurada, os caminhos LRCLIB e biblioteca continuam disponíveis."),
            new HelpItem("ⓘ Criar chave YouTube", "Abre o Google Cloud para criar uma credencial API Key no projeto escolhido. A chave é independente da Gemini e deve ser restringida à YouTube Data API v3. O aplicativo não cria credenciais automaticamente."),
            new HelpItem("Ativar YouTube API", "Abre a página da YouTube Data API v3 no Google Cloud. Ative a API no mesmo projeto em que a chave foi criada; ativar a API em outro projeto não habilita a chave atual."),
            new HelpItem("Salvar chave YouTube", "Armazena a chave YouTube localmente, protegida por DPAPI para o usuário Windows atual. A chave não é enviada ao GitHub nem compartilhada entre computadores."),
            new HelpItem("Testar YouTube", "Faz uma chamada de validação à YouTube Data API v3 usando videos.list. O teste não executa uma pesquisa de música nem consome o limite local de 20 pesquisas diárias; a API do Google pode contabilizar a unidade de cota correspondente à operação videos.list."),
            new HelpItem("Limpar chave YouTube", "Remove a credencial YouTube armazenada neste perfil do Windows. Use somente se desejar trocar ou revogar a chave cadastrada."),
            new HelpItem("Sincronizar automaticamente no Ao Vivo", "Ativa ou desativa a execução automática Gemini no Ao Vivo, Próxima Música e Pedidos. A preparação antecipada cria apenas um candidato, sem alterar a música atual, e reutiliza resultados da mesma gravação e letra. Ao Vivo tem prioridade. Usa a chave já configurada, com limite de 20 preparações antecipadas por sessão e pausa em caso de cota indisponível. O modo offline não inicia análise externa. A preferência é salva neste computador; a ação manual Sincronizar música atual continua disponível quando a automação está desligada."),
            new HelpItem("Sincronizar música atual", "Compara a versão cantada com o playback da música atual. Informe o link público da versão cantada; o vídeo atual será o destino. O Gemini propõe tempos por linha no instrumental e o app preserva cada resultado no histórico local por VideoId. A resposta do próprio Gemini não vale como segunda fonte independente; sem outra referência temporizada concordante dentro de 1,5 s, permanece Revisar e não substitui os tempos atuais."),
            new HelpItem("Abrir projeção própria", "Abre ou fecha a tela independente de projeção (tela cheia, no outro monitor)."),
            new HelpItem("Escolher fundo", "Importa uma imagem JPG ou PNG para ser o fundo da projeção própria."),
            new HelpItem("Holyrics ativo", "Liga ou desliga o envio ao Holyrics, sem fechá-lo."),
            new HelpItem("Sair da projeção", "Fecha a projeção própria e a apresentação atual do Holyrics."),
            new HelpItem("Encerrar música", "Para a música e fecha a projeção no Lyravoxen e no Holyrics."),
            new HelpItem("Sub-aba Sincronização", "Mostra a letra e o andamento da música. Os campos são INTÉRPRETE e TÍTULO DA MÚSICA: o app preenche sozinho a partir do título do vídeo. ✨ Corrigir nomes refaz a separação (e o catálogo ajuda a descobrir quem é o intérprete). Buscar letra procura no catálogo online. Quando a sincronização do catálogo tem título e intérprete confirmados, ela é carregada automaticamente no Ao Vivo. O botão Usar esta letra fica para resultados que precisam de escolha manual; Salvar cadastro grava explicitamente a versão revisada."),
            new HelpItem("Sub-aba Controles manuais", "◀ Anterior / Próxima ▶ / Projetar selecionada: navegam e projetam frases à mão.\n" +
                "Modo automático: a projeção acompanha o tempo da música.\n" +
                "Editar selecionada, Atualizar frase, Excluir frase, ↑/↓ Reordenar: corrigem a letra.\n" +
                "Adicionar tempo, Marcar frase no tempo atual: acertam o instante de cada frase.\n" +
                "Importar letra sincronizada (.LRC / .SRT): traz uma letra com tempos de um arquivo."),
            new HelpItem("Biblioteca Offline — Histórico de vídeos", "Na aba principal Biblioteca Offline, lista os vídeos já usados. Use a lupa (⌕) para filtrar e clique para reabrir."),
            new HelpItem("Editar música e letra selecionada", "Na aba Biblioteca, selecione uma música e use este botão para editar o título, o intérprete e a letra completa sem sair da Biblioteca."),
            new HelpItem("Salvar alterações", "Dentro do editor da Biblioteca, grava os dados e a letra atualizados na coleção local, preservando a sincronização já existente."),
            new HelpItem("Biblioteca Offline — Biblioteca", "Na aba principal Biblioteca Offline, suas músicas ficam organizadas em pastas. Criar pasta, Renomear e Excluir organizam as coleções. Adicionar vídeo atual a esta pasta guarda o link/ID do vídeo aberto e copia os dados da letra e sincronização; não baixa o vídeo. ＋ Importar áudio MP3/WAV para uso offline permite colar um endereço direto autorizado de MP3/WAV para baixar e validar ou deixar o campo vazio para importar arquivos locais. Se colar um link do YouTube, o app explica a limitação e abre a seleção de MP3/WAV autorizado no computador. A validade é de 5, 7, 14 ou 30 dias. Editar música e letra selecionada abre o editor da faixa selecionada; altere o título, intérprete e letra e clique em Salvar alterações. Mover para outra pasta muda a música de coleção sem apagar o arquivo; Remover desta pasta apaga só o registro da coleção e preserva o arquivo. No seletor de destino, Usar pasta selecionada confirma a coleção escolhida e Criar nova pasta adiciona uma coleção. A busca considera título, intérprete e compositor. Ao vencer, o arquivo local é removido, mas a ficha e a letra permanecem. Corrigir nomes de todas as músicas é uma ação em lote: separa intérprete e título e limpa sufixos como Playback, Legendado e um tom abaixo em toda a biblioteca e histórico; revise antes de usar."),
        });

    private static readonly HelpPage RegisterHelp = new(
        "Cadastrar letra",
        "Cadastro de Letras (v1.1): aba reconstruída. a grade de blocos ocupa a coluna esquerda; a lateral direita reúne título/intérprete, busca e as quatro abas Projetar, Letra, Buscar e Sincronizar. Os botões das abas ficam azuis com texto branco quando selecionados. Cancelar e Salvar são ações pequenas no rodapé; os avisos usam toda a largura para não quebrar palavra por palavra. Na janela maximizada, a prévia e os comandos da aba Projetar ficam visíveis sem rolagem. Um clique no bloco projeta. Atalhos: ←→/F6/F7 navegam, 1–9 saltam ao bloco, Home/End, PageUp/PageDown, Enter/F8 projeta, B ou F9 limpa, Espaço marca tempo, Ctrl+S salva.",
        new[]
        {
            new HelpItem("Título da música / Intérprete", "São os únicos campos visíveis de identificação e pesquisa. O campo interno de compositor permanece preservado em fichas antigas e metadados importados, mas não é exigido para pesquisar."),
            new HelpItem("🔍 Buscar letra", "Pesquisa no LRCLIB usando Título da música + Intérprete. Confira as versões e a prévia. A busca não pausa, reinicia nem reposiciona a música."),
            new HelpItem("Outras fontes", "Abre as fontes externas escolhidas para pesquisa manual. Confira versão, autoria e permissões antes de importar."),
            new HelpItem("Usar letra + tempos", "Na prévia dos resultados LRCLIB, aplica ao rascunho a versão que já contém tempos. Confira título, intérprete e duração antes de aceitar."),
            new HelpItem("Usar texto para revisar", "Na prévia dos resultados, importa apenas o texto. Em seguida, monte a sequência e marque ou reconheça os inícios das frases."),
            new HelpItem("{Binding MarkButtonText}", "O botão em cada cartão mostra MARCAR AGORA quando o bloco ainda não tem tempo e REMARCAR quando já existe marcação. Use-o no instante em que a frase começa; a mudança fica no rascunho."),
            new HelpItem("🧪 Testar chave", "No painel de fontes, verifica se a chave opcional da API Vagalume responde. Sem ela, a busca LRCLIB, colagem e importação de arquivos continuam disponíveis."),
            new HelpItem("1. LETRA ORIGINAL", "Cole a letra completa neste campo. Prefira separar estrofes por linha em branco e, quando souber, use cabeçalhos como [Verso], [Refrão] e [Ponte]."),
            new HelpItem("Colar e limpar", "Cola o texto copiado e remove cifras e ruídos comuns. Revise o resultado antes de montar a sequência."),
            new HelpItem("Montar blocos", "Analisa o texto-fonte e monta cartões individuais. Cada cartão fica visível na coluna BLOCOS PARA SELECIONAR; rótulos explícitos e linhas em branco são pistas, e trechos incertos precisam de conferência."),
            new HelpItem("↻ Atualizar blocos", "Reconstrói os cartões usando o texto-fonte atual. Normalmente isso acontece automaticamente depois de colar ou editar e parar por um instante; use este botão para forçar a atualização."),
            new HelpItem("Gerar cartões agora", "Aparece no painel vazio quando ainda não há cartões. Toque para tentar dividir a letra em partes sem precisar procurar a ação no cabeçalho."),
            new HelpItem("🔎 Pesquisar letra online", "No controle remoto, pesquise gratuitamente no LRCLIB usando Título e Intérprete. Confira as versões, a prévia e se há tempos antes de importar. A busca não pausa nem reposiciona a música."),
            new HelpItem("🌐 Pesquisar em sites externos", "No Controle, abre uma pesquisa no navegador móvel usando Título e Intérprete. Copie manualmente a letra de uma fonte que você possa utilizar e volte à aba Letras para colar. O Lyravoxen não coleta nem extrai letras automaticamente desses sites."),
            new HelpItem("📋 Colar letra e gerar blocos", "Cole no telefone o texto completo copiado de outra fonte. Uma linha em branco pode separar estrofes. O computador recebe o texto no rascunho do Estúdio e monta os cartões com o builder existente; confira a sequência antes de salvar."),
            new HelpItem("⚙ Gerar blocos no editor", "Envia a letra colada no Controle para a música atual e prepara cartões somente no rascunho. Se já houver uma edição pendente para essa música, ela permanece guardada e não é substituída; não aparece janela de confirmação. Retome o rascunho pelo mesmo vídeo e salve ou descarte manualmente quando decidir."),
            new HelpItem("📋 Colar texto para gerar blocos", "Atalho no cartão Sequência da letra que leva ao campo dedicado de colagem do Estúdio remoto."),
            new HelpItem("Importar texto", "No telefone, importa somente o texto da versão escolhida para o rascunho do Cadastro de Letras. Monte/revise os blocos, marque os inícios e salve no computador."),
            new HelpItem("Importar letra + tempos", "No telefone, importa a letra e os tempos existentes da versão LRCLIB escolhida para o rascunho. Confira os cartões e ajuste o que precisar antes de Salvar cadastro."),
            new HelpItem("Mais opções de letra e arquivos", "Reúne busca alternativa, fontes externas, importação/exportação e repositório. Essas ferramentas ficam recolhidas para deixar a operação principal simples."),
            new HelpItem("Pesquisa alternativa (opcional)", "Quando expandida, permite pesquisar por outro termo em vez de usar a combinação Título + Intérprete."),
            new HelpItem("Pesquisar este termo", "Executa a busca LRCLIB com o texto alternativo informado no painel Mais opções."),
            new HelpItem("Importar arquivo", "Importa OpenLyrics XML, OpenSong XML, arquivo oficial SongSelect, LRC, SRT, TXT ou JSON público/CC0 para o rascunho. Revise metadados, copyright e texto antes de salvar."),
            new HelpItem("Exportar o rascunho:", "Escolha OpenLyrics XML, LRC, SRT ou TXT e exporte a versão que está sendo editada. Tempos ausentes permanecem ausentes; o programa não inventa sincronização."),
            new HelpItem("Exportar", "Grava o rascunho no formato selecionado."),
            new HelpItem("📚 Repositório gospel", "Abre uma coleção comunitária de arquivos. A licença do repositório não garante que cada letra esteja livre; verifique a situação de cada música."),
            new HelpItem("Grade principal de blocos", "Os cartões se reorganizam em várias colunas conforme a largura da janela; foram compactados para exibir mais blocos simultaneamente. Se a janela estiver estreita, a grade reduz naturalmente o número de colunas. Um clique projeta imediatamente; não precisa de duplo clique. A lateral reúne navegação, saída da projeção, letra original, pesquisa e ferramentas avançadas."),
            new HelpItem("Painel lateral compacto", "Título, intérprete e busca ficam no topo. Projetar, Letra, Buscar e Sincronizar compartilham a área central; a aba selecionada usa fundo azul e texto branco. Na base, os botões compactos Cancelar e Salvar ficam em uma linha própria, enquanto o aviso de rascunho e o status ocupam toda a largura. A aba Projetar foi dimensionada para mostrar prévia e comandos em janela maximizada sem rolagem."),
            new HelpItem("Persistência e sincronização", "Depois de cadastrar, use Salvar cadastro (Ctrl+S). O projeto deve recuperar texto, metadados, ordem e tempos ao reabrir o mesmo vídeo. Se o cadastro manual não reaparecer ou os tempos não forem usados no Ao Vivo, registre o VideoId e o relatório de diagnóstico; essa regressão está em investigação. Uma sincronização já salva é protegida contra substituição automática."),
            new HelpItem("Gerar blocos agora", "Quando a grade estiver vazia, use este botão para reconstruir os blocos a partir da letra original."),
            new HelpItem("＋ Repetir ocorrência", "Cria outra ocorrência do bloco selecionado sem duplicar o texto da letra original."),
            new HelpItem("◀ Anterior · F6", "Seleciona e projeta o bloco anterior. Também pode usar F6 ou a seta para a esquerda."),
            new HelpItem("Próximo · F7 ▶", "Seleciona e projeta o próximo bloco. Também pode usar F7 ou a seta para a direita."),
            new HelpItem("Projetar selecionado · F8", "Envia imediatamente o cartão selecionado para a saída. O clique no cartão já faz isso; F8 é o atalho explícito."),
            new HelpItem("🌐 Outras fontes da letra", "Abre as fontes externas permitidas para pesquisa manual da música; confira a versão e os direitos antes de usar."),
            new HelpItem("💾 Salvar cadastro · Ctrl+S", "Grava título, intérprete, letra-fonte, cartões, ordem e tempos. Ctrl+S executa a mesma ação."),
            new HelpItem("⏹ Sair da projeção · F9", "Limpa a saída do telão sem parar o áudio; use F9 ou o botão lateral para sair da projeção."),
            
            new HelpItem("⏹ Sair da projeção · F9", "Limpa somente a projeção do Lyravoxen/Holyrics. Não para a música nem altera o áudio. O atalho F9 e o botão lateral fazem a mesma ação; Esc também limpa a saída."),
            new HelpItem("F6 / F7 / F8 / F9", "F6: bloco anterior. F7: próximo bloco. F8: projetar o selecionado. F9: sair/limpar a projeção. As setas também navegam e projetam. Espaço marca o início do bloco quando a música está tocando. Ctrl+S salva o cadastro."),
            new HelpItem("Rascunhos isolados por música", "Cada rascunho pertence ao VideoId exato. Ao trocar ou preparar uma faixa, o rascunho atual é guardado e só volta quando o mesmo vídeo é carregado. Nenhuma busca ou troca no Ao Vivo abre confirmação, substitui, salva ou descarta uma edição pendente. O Ao Vivo continua usando apenas os tempos salvos, nunca os tempos provisórios do editor."),
            new HelpItem("Letras sincronizadas no ao vivo", "Ao preparar um pedido, uma próxima música ou carregar um link diretamente, o Lyravoxen recupera automaticamente cues salvos ou externos somente quando o VideoId de origem coincide exatamente com o vídeo atual e os critérios de qualidade são aprovados. Uma gravação diferente, mesmo com título e intérprete semelhantes, fica em NeedsReview: a prévia permanece disponível, mas nenhum cue é aplicado automaticamente. Use Conferir / editar para revisar e salvar uma ficha independente, preservando a original. Resultados sem identidade exata, letra sem tempos e correspondências ambíguas exigem conferência."),
            new HelpItem("2. BLOCOS PARA SELECIONAR", "Cada cartão mostra seção, ocorrência, texto, tempo e estado. Um clique seleciona e projeta; F6/F7 ou as setas percorrem a sequência e projetam o bloco alcançado."),
            new HelpItem("＋ Repetir", "Adiciona outra ocorrência do bloco selecionado à sequência. O texto original não é duplicado."),
            new HelpItem("↑ Mover ocorrência / ↓ Mover ocorrência", "Move a ocorrência inteira com todos os seus slides; não separa os cartões que pertencem à mesma parte."),
            new HelpItem("3. PRÉVIA E PROJEÇÃO", "A prévia tem proporção mais próxima de 4:3/quadrada e os controles Anterior/Próximo ficam ao lado. O cartão selecionado é identificado com sua posição na sequência."),
            new HelpItem("Projetar selecionado · Enter / F8", "A projeção ocorre ao selecionar o cartão. Enter/F8 repetem a ação explicitamente quando necessário. Não comanda Play, Pause, Stop ou Seek."),
            new HelpItem("Sair da projeção", "Limpa o texto projetado sem encerrar a música. Use o botão lateral ou F9; Escape também limpa a saída."),
            new HelpItem("Avanço automático", "Quando marcado, usa os tempos salvos ou o reconhecimento local incremental durante a reprodução. Isso não é alinhamento completo antecipado de toda a música."),
            new HelpItem("Manual", "Desativa o avanço automático. Nesse modo, selecionar/clicar um bloco projeta-o; a música continua no ponto atual."),
            new HelpItem("Anterior / Próximo", "Os botões ficam na lateral da prévia. No modo Manual, o bloco alcançado é enviado ao telão; no modo automático, a navegação seleciona para conferência. As setas ← / → e ↑ / ↓ fazem o mesmo percurso sem precisar clicar nos botões."),
            new HelpItem("⏱ Marcar início do bloco", "No controle remoto, registra o instante atual como início do bloco selecionado. Só fica habilitado quando há música tocando e um bloco selecionado; a marcação aguarda Salvar cadastro."),
            new HelpItem("Marcar início", "Registra o segundo atual como início do cartão selecionado. A marcação fica no rascunho até Salvar cadastro."),
            new HelpItem("Marcar início · Espaço", "Marca no instante atual o início do cartão selecionado, usando o mesmo comando do atalho Espaço. Só funciona enquanto a música está tocando; a alteração fica no rascunho até salvar."),
            new HelpItem("Marcar próxima · Espaço", "Registra o início da próxima frase pendente e avança a seleção. O atalho Espaço executa a mesma ação quando a lista está focada."),
            new HelpItem("Atalhos do teclado", "Quando o foco está na lista/prévia: ← / ↑ volta um cartão; → / ↓ avança; Enter projeta o selecionado; Espaço marca o início da frase quando a música toca; Ctrl + ↑ / ↓ move a ocorrência inteira. Ctrl + S salva o cadastro rapidamente, inclusive enquanto você está digitando a letra. As setas não são interceptadas dentro dos campos de texto nem na linha do tempo."),
            new HelpItem("Ctrl+S", "Salva imediatamente o rascunho do Cadastro de Letras, sem precisar mover o mouse até o botão Salvar cadastro."),
            new HelpItem("↑ Mover / ↓ Mover", "Move a ocorrência inteira para cima ou para baixo na lista, mantendo todos os cartões da mesma ocorrência juntos."),
            new HelpItem("Mais controles de sincronização", "Reúne marcação por sequência, reconhecimento local, repetição/movimento e ferramentas menos usadas. Expanda apenas quando precisar delas."),
            new HelpItem("▶ Iniciar marcação", "Inicia a sessão de marcação manual. Dê play na música e marque cada frase quando ela começar."),
            new HelpItem("↪ Continuar daqui", "Começa no bloco selecionado e continua a partir do segundo atual, sem reiniciar a música."),
            new HelpItem("Concluir", "Encerra a sessão de marcação e mantém os tempos no rascunho. Use Salvar cadastro para gravá-los."),
            new HelpItem("Cancelar marcação", "Descarta somente as marcações feitas na sessão atual, sem alterar tempos que já estavam salvos."),
            new HelpItem("↶ Desfazer marcação", "Reverte a última marcação/alteração da sessão atual no rascunho. Use quando precisar corrigir a última frase marcada."),
            new HelpItem("Reconhecer cantado (offline)", "Usa Whisper local durante a reprodução. Frases com baixa confiança devem ser revisadas; o reconhecimento não analisa toda a música antecipadamente."),
            new HelpItem("Ajuste fino de tempo", "Abre os ajustes de sincronização menos frequentes. As mudanças ficam no rascunho até salvar."),
            new HelpItem("−0,5 s / −0,1 s / +0,1 s / +0,5 s", "Ajusta o tempo do cartão selecionado e dos próximos cartões marcados. O áudio não é pausado, reiniciado ou reposicionado."),
            new HelpItem("Acelerar 1% / Desacelerar 1%", "Corrige progressivamente a distância entre os tempos posteriores ao cartão selecionado. A alteração permanece no rascunho."),
            new HelpItem("LINHA DO TEMPO", "Permite conferir outro instante da frase. A posição é uma prévia até Aplicar ajuste."),
            new HelpItem("Aplicar ajuste", "Aplica o deslocamento ao cartão e aos cartões marcados seguintes. A mudança fica no rascunho; Salvar cadastro grava na biblioteca."),
            new HelpItem("Cancelar prévia", "Descarta a posição temporária do marcador e mantém os tempos anteriores."),
            new HelpItem("O rascunho só entra na biblioteca quando você salvar.", "É uma edição temporária. A biblioteca só muda quando Salvar cadastro é usado."),
            new HelpItem("Salvar cadastro", "Grava identificação, letra-fonte, seções, sequência, repetições e tempos no cadastro da música. A música continua no mesmo ponto."),
            new HelpItem("Cancelar edição", "Descarta o rascunho e restaura o último cadastro salvo, sem alterar a posição da música."),
            new HelpItem("Sincronizar biblioteca entre computadores", "A sincronização atual compartilha cadastros salvos associados a vídeos do YouTube quando os computadores usam o mesmo Worker e ADMIN_TOKEN. Não envia áudio, caminhos locais nem rascunhos; fichas MP3/WAV locais ainda não estão incluídas."),
            new HelpItem("Ativar sincronização dos cadastros desta instalação", "Permite participar da sincronização opcional entre computadores com o mesmo Worker e ADMIN_TOKEN."),
            new HelpItem("⇄ Sincronizar agora", "Executa uma rodada imediata de envio e recebimento das revisões salvas."),
            new HelpItem("↻ Gerar/atualizar cartões", "No telefone, solicita ao computador que reconstrua a sequência a partir da letra já carregada. Depois, toque em um cartão para projetar; Marcar início registra o tempo do cartão selecionado enquanto a música toca."),
            new HelpItem("Pelo celular", "A aba Letras do controle permite pesquisar/importar e editar uma letra como rascunho. O rascunho é isolado por VideoId: ao trocar a música, fica guardado e não interfere no Ao Vivo. Em Pedidos/Próxima, somente uma origem com VideoId exatamente igual ao destino pode ser aplicada automaticamente; uma ficha equivalente de outra gravação ou resultado externo sem origem exata fica em NeedsReview e não fornece cues. O controle remoto exibe o aviso; a revisão manual e o salvamento de uma ficha independente são feitos no desktop. Identidade exata fica pronta sem confirmação repetida. Os comandos de projeção não comandam Play, Pause, Stop ou Seek, exceto os controles de áudio explicitamente indicados."),
            new HelpItem("Revisar IA", "Depois de salvar uma sincronização reconhecida, use Revisar IA para conferir a amostra de palavras e seus tempos. O perfil só pode ser aprovado quando a composição, a revisão da letra e a identidade exata do áudio local (fingerprint SHA-256) ou do vídeo (ID e duração) correspondem. A aprovação exige confirmação explícita, converte as palavras em blocos de projeção e registra o perfil como Validated. Se a gravação da biblioteca falhar, o perfil aprovado fica separado e a sincronização anterior continua ativa; rascunhos NeedsReview e fichas de outra gravação nunca são aplicados automaticamente."),
        });

    private static readonly HelpPage AiHelp = new(
        "Assistente IA",
        "Pesquisa musical, navegação geral e preparação antecipada de letras em uma única aba. O escopo da pesquisa online é independente do modo de preparação IA.",
        new[]
        {
            new HelpItem("Assistente IA", "A aba reúne biblioteca offline, pesquisa online em navegador integrado e preparação de letras/sincronização. A pesquisa geral usa o navegador embutido; não exige API paga."),
            new HelpItem("CHAT LOCAL", "Conversa com um modelo Qwen3 GGUF executado pelo llama.cpp neste computador. Após a preparação inicial e a verificação SHA-256 do runtime/modelo, o chat envia as mensagens somente para 127.0.0.1 e continua sem internet. O modelo Qwen3-0.6B Q4_K_M é um perfil leve de compatibilidade, com capacidade inferior a modelos maiores; não possui conhecimento externo atualizado nem consulta a web."),
            new HelpItem("Preparar motor e modelo local", "Baixa uma vez o runtime CPU x64 do llama.cpp e o modelo Qwen3-0.6B Q4_K_M (aproximadamente 420 MB no total), retoma downloads interrompidos, verifica SHA-256 e instala em LocalChat dentro da pasta de dados do Lyravoxen. A primeira preparação exige internet; depois, a inferência é local."),
            new HelpItem("Enviar mensagem", "Envia a pergunta ao servidor local em 127.0.0.1:11444/v1/chat/completions. Não chama ChatGPT, API paga ou serviço remoto. As últimas mensagens são mantidas no histórico local."),
            new HelpItem("Anexar arquivos", "Permite selecionar até oito arquivos por mensagem. Arquivos de texto e código em UTF-8 são lidos com limite de tamanho e incluídos no contexto local. Outros formatos são armazenados e identificados, mas o Qwen3-0.6B textual não interpreta imagens, áudio, vídeo ou documentos binários; esses formatos serão encaminhados a motores especializados nas próximas etapas."),
            new HelpItem("Remover anexo", "Remove da mensagem preparada o arquivo selecionado antes do envio. A cópia já importada permanece na pasta local de anexos até a política de retenção/limpeza ser aplicada."),
            new HelpItem("Fontes locais e IA", "Expande a área de fontes da Pesquisa. Permite anexar até oito arquivos textuais, consultar o conteúdo com Qwen3 local e visualizar a resposta. A consulta não envia arquivos à internet."),
            new HelpItem("Anexar fontes locais", "Importa até oito arquivos textuais UTF-8, com limite de 96 KiB por arquivo, para o armazenamento local compartilhado da Aba IA."),
            new HelpItem("Remover fonte", "Retira a fonte selecionada da consulta atual. O arquivo já importado permanece no armazenamento local."),
            new HelpItem("Perguntar à IA local", "Combina a pergunta e as fontes selecionadas dentro do limite de contexto e consulta o Qwen3 executado em 127.0.0.1 em uma chamada isolada, sem carregar ou alterar o histórico do Chat. O conteúdo dos arquivos é tratado como dado não confiável; a IA não consulta a internet."),
            new HelpItem("Prévia da fonte", "Ao selecionar uma fonte textual local, exibe uma prévia limitada e segura do conteúdo UTF-8 antes da consulta à IA.") ,
            new HelpItem("Parar motor", "Encerra o processo llama-server local. O histórico da conversa permanece salvo neste computador."),

            new HelpItem("⌕ Buscar offline", "Pesquisa títulos, intérpretes e trechos de letras já salvos na biblioteca deste computador. Não usa internet."),
            new HelpItem("🌐 Buscar online", "Abre a pesquisa no navegador integrado. Escolha Música e letras para preservar a busca musical ou Pesquisa geral para pesquisar qualquer assunto sem acrescentar termos musicais."),
            new HelpItem("Música e letras", "Escopo padrão da busca online. Acrescenta o contexto musical ao termo pesquisado para encontrar músicas, intérpretes e letras."),
            new HelpItem("Pesquisa geral", "Pesquisa o termo informado sem sufixo musical, permitindo assuntos gerais e navegação fora do repertório."),
            new HelpItem("Endereço / Ir", "Digite um endereço HTTP/HTTPS para abrir um site. Se o texto não for um endereço HTTP/HTTPS válido, ele será pesquisado na web."),
            new HelpItem("Voltar", "Retorna à página anterior do navegador integrado, quando houver histórico."),
            new HelpItem("Avançar", "Avança no histórico do navegador integrado, quando disponível."),
            new HelpItem("Atualizar", "Recarrega a página aberta no navegador integrado."),
            new HelpItem("Carregar música selecionada", "Abre a faixa escolhida na biblioteca. Áudios offline usam o arquivo local; vídeos com URL são carregados no player."),
            new HelpItem("Modo de preparação IA", "Offline usa fontes locais; Híbrido combina fontes locais e online; Online prioriza a descoberta na internet. Esse modo não altera o escopo da pesquisa geral/musical do navegador."),
            new HelpItem("Preparar IA de canto automaticamente", "Prepara Python, FFmpeg, WhisperX e o modelo português usado no alinhamento musical. A primeira instalação exige internet. O modelo Whisper de transcrição local é separado."),
            new HelpItem("Verificar / reparar IA de canto", "Confere os componentes locais e repara os que estiverem ausentes ou danificados."),
            new HelpItem("Cancelar preparação", "Interrompe a instalação ou reparação em andamento; componentes já instalados permanecem disponíveis."),
            new HelpItem("NeedsReview / Validated", "Correspondência de outra gravação não é aplicada automaticamente. A identidade musical precisa ser conferida; somente sincronização validada pode ser tratada como confirmada."),
            new HelpItem("Verificar modelos", "Consulta o mVocalToolkit local e lista os modelos de alinhamento que o catálogo anuncia para Portuguese."),
            new HelpItem("Selecionar áudio", "Importa WAV/MP3/FLAC/OGG/Opus/M4A/AAC ao armazenamento comum da Aba IA, valida a assinatura e usa a cópia local no alinhamento experimental. O arquivo não é enviado à projeção ao vivo."),
            new HelpItem("Importar letra/legenda", "Importa TXT, LRC, SRT ou VTT em UTF-8, preserva o arquivo original no armazenamento comum e preenche a letra do teste somente quando a extração é integral e está dentro do limite seguro."),
            new HelpItem("Alinhar letra", "Envia o áudio local, a letra informada e o modelo selecionado ao mVocalToolkit. Se o modelo não estiver instalado, o serviço poderá baixá-lo após confirmação."),
            new HelpItem("Consultar tarefa", "Consulta o estado de um job de alinhamento mVocalToolkit pelo identificador retornado."),
            new HelpItem("Cancelar tarefa", "Solicita o cancelamento do job de alinhamento local selecionado."),
            new HelpItem("Verificar mVocalToolkit local", "Consulta o serviço local mVocalToolkit em 127.0.0.1:8765, identifica a versão, GPU e modelos anunciados para Portuguese. A existência de modelo Portuguese não garante precisão em canto brasileiro; é necessário benchmark antes de usar no palco."),
            new HelpItem("Preparar motor CTC (CPU)", "Instala turbo-lyrics v0.1.0 em um ambiente Python isolado, com PyTorch CPU. Reutiliza o checkpoint PT-BR já baixado pelo WhisperX, sem duplicar os pesos. O modelo é treinado em fala, não em canto; a precisão musical continua experimental."),
            new HelpItem("Verificar/Reparar motor CTC", "Refaz a instalação isolada e valida dependências, licença, versão e carregamento local do modelo em FP32 CPU. Não altera o ambiente WhisperX nem ativa atualizações silenciosamente."),
            new HelpItem("Selecionar vocal stem WAV", "Escolhe um arquivo WAV PCM contendo voz isolada. O usuário deve confirmar que é vocal stem; uma mixagem completa pode reprovar o gate de qualidade."),
            new HelpItem("Alinhar em modo sombra", "Executa o alinhamento CTC de letra conhecida sobre o vocal stem selecionado. Mostra gate, correspondência lexical, caminho do arquivo e tempos das palavras. O resultado é somente prévia, sempre NeedsReview, nunca modifica a timeline nem a projeção ao vivo. Preparação, importações e comparações CTC são exclusivas: aguarde ou cancele a operação ativa. Alterar a letra invalida a prévia anterior e exige novo alinhamento."),
            new HelpItem("Selecionar instrumental WAV", "Importa um arquivo WAV instrumental separado da referência vocal. O arquivo é copiado para o armazenamento local comum, identificado por SHA-256 e usado somente na comparação acústica diagnóstica; não é enviado à projeção."),
            new HelpItem("Camada vocal (principal/backing/ad-lib)", "Escolha a camada correspondente ao stem selecionado. Para backing vocal, selecione um WAV isolado dessa camada, escolha Backing vocal, alinhe e compare separadamente com o mesmo instrumental. As âncoras carregam identidade da camada e não são misturadas com as da voz principal."),
            new HelpItem("Ensaio local de letra com playback", "Depois de uma comparação vocal/instrumental comparável, use Ensaiar letra com playback (local). Reproduz o WAV em uma janela isolada, mostra linhas candidatas com antecedência de um segundo, use Reproduzir, Pausar e Reiniciar. Linhas sem âncoras da própria ocorrência não são exibidas. Não é projeção, não aprova o motor nem modifica a timeline ativa; refaça a comparação se alterar arquivos/letra/camada."),
            new HelpItem("Comparar vocal × playback", "Extrai características cromáticas temporais do vocal stem alinhado e do instrumental selecionado, vincula hashes, revisão da letra e proveniência das duas fontes e procura offsets por seção/estrofe. O resultado é apenas um candidato NeedsReview; não cria cues, não altera a timeline ativa e não projeta automaticamente. São necessários pelo menos dois segmentos identificados na letra, como [Verso] e [Refrão]."),
            new HelpItem("Verificar recursos disponíveis sem internet", "Faz uma inspeção local, sem acessar a internet e sem instalar nada. Verifica a presença de runtimes/modelos de chat GGUF, WhisperX, Turbo Lyrics, mVocalToolkit, ComfyUI, checkpoints de imagem e modelos Wan. O resultado indica pré-requisitos encontrados; não substitui teste real de inferência ou geração. A pasta de dados mostra onde os modelos locais são armazenados."),
            new HelpItem("Analisar compatibilidade", "Mostra arquitetura, identificador de CPU, processadores lógicos, memória disponível ao runtime e suporte a AVX/AVX2/FMA. A recomendação é indicativa; a GPU é verificada separadamente pelo ComfyUI."),
            new HelpItem("Estúdio de IA", "O Estúdio de IA organiza IA Musical, Pesquisa, Imagens, Vídeos, Projetos, Motores e Atualizações em uma navegação lateral com área central ampla. Os recursos são apresentados em português brasileiro."),
            new HelpItem("Preparar música", "Cole o link do YouTube para abrir a gravação no player e iniciar a preparação preventiva. A letra de outra gravação não pode ser associada automaticamente."),
            new HelpItem("Pesquisar biblioteca", "Procura título, intérprete, vídeo e texto da letra na biblioteca local do computador."),
            new HelpItem("Pesquisar na internet", "Abre a pesquisa no navegador integrado do Estúdio IA. Requer conexão com a internet."),
            new HelpItem("Pesquisar versões e melhorias", "Consulta as fontes de tecnologia cadastradas e mostra releases, commits, versões, datas e notas disponíveis. A consulta não instala nada."),
            new HelpItem("Verificar motor", "Consulta o estado do motor selecionado. A disponibilidade real depende de o adaptador e o runtime estarem instalados."),
            new HelpItem("Adicionar à fila de criação", "Registra a intenção de criação na sessão. A execução só fica disponível quando o motor real e um workflow aprovado estiverem instalados e verificados."),
            new HelpItem("Gerar / enviar para fila", "No painel Imagens, reserva primeiro a tarefa no histórico local e envia um workflow de texto para imagem ao ComfyUI local após verificar o serviço e selecionar um checkpoint instalado. Se o envio ficar sem confirmação, confira a fila e preserve o ID antes de repetir; nenhuma repetição automática. No painel Vídeos, a geração permanece bloqueada até o workflow Wan compatível estar verificado."),
            new HelpItem("Recuperar arquivo gerado", "Depois que uma geração de imagem ou vídeo terminar no ComfyUI local, consulta o histórico pelo identificador da tarefa, recupera os arquivos finais, valida o formato e a integridade e importa cópias para a pasta de anexos do Estúdio IA. Se a tarefa ainda não tiver terminado, aguarde e tente novamente. Novas recuperações preservam os vínculos já registrados; ao atingir o limite de 20 arquivos vinculados por tarefa, o histórico anterior permanece intacto."),
            new HelpItem("Atualizar histórico do Estúdio IA pelo celular", "A aba IA do controle remoto mostra apenas as contagens de tarefas ativas, envios incertos, concluídas, falhas e canceladas. Não expõe prompts, arquivos nem credenciais. Use o Windows para gerar, recuperar artefatos e reconciliar tarefas. Não há um motor independente no telefone."),
            new HelpItem("Atualizar histórico", "Na aba Projetos, consulta o histórico persistido de jobs de imagem e vídeo. Quando o ComfyUI estiver disponível, atualiza o estado dos itens pendentes/em execução e tenta recuperar envios incertos pelo identificador único da reserva, sem reenviar. Sem correspondência única, preserva o estado salvo; histórico limitado ou motor offline não provam que a tarefa deixou de executar."),
            new HelpItem("Cancelar pendente", "Remove somente um job que ainda está na fila pendente do ComfyUI. O Lyravoxen reconsulta a fila depois da solicitação para detectar se o job começou a executar; jobs em execução nunca usam interrupção global, evitando parar outros trabalhos."),
            new HelpItem("Recuperar arquivos", "Na aba Projetos, seleciona um job concluído e importa os artefatos finais validados para a pasta local de anexos. Os caminhos recuperados ficam registrados no histórico da tarefa."),
            new HelpItem("Repetir tarefa", "Cria uma nova execução para uma tarefa de imagem/vídeo concluída, falha ou cancelada, preservando prompt e modelo. A tarefa original e seus logs permanecem no histórico; o novo job recebe outro identificador."),
            new HelpItem("Baixar / salvar arquivo", "Selecione um artefato recuperado na lista e escolha onde salvar uma cópia no computador. O botão só é habilitado depois que o arquivo final foi recuperado. O nome e a extensão do resultado são preservados; o app não considera o simples envio à fila como geração concluída."),
            new HelpItem("Baixar e verificar artefato (sem ativar)", "Baixa para a pasta de preparação somente um artefato de release cuja origem HTTPS seja permitida e cujo SHA-256 publicado possa ser verificado. O arquivo não é executado nem ativado; instalação e rollback exigem validações posteriores."),
            new HelpItem("↻ Pesquisar atualizações na internet", "A consulta automática é feita quando há rede, fora da reprodução e do modo Offline; não baixa modelos nem altera motores. Abra Assistente IA > Atualizações ou o menu circular IA > Atualizações de tecnologias. O contador indica versões a revisar, não necessariamente atualizações instaláveis. A pesquisa manual inspeciona mais detalhes e não substitui o motor ativo."),
            new HelpItem("Aceitar para preparação", "Registra consentimento somente para revisar/preparar aquela versão. O botão Baixar e verificar artefato exige SHA-256. Dependências NuGet exigem nova compilação do aplicativo; versões upstream sem inventário instalado são candidatas, não upgrades comprovados. Nada é ativado automaticamente."),
            new HelpItem("Adiar esta versão", "Registra a decisão local para aquela revisão; outra revisão publicada volta a aparecer para análise. Você pode aceitar a versão adiada posteriormente no painel Atualizações."),
            new HelpItem("Salvar chave YouTube", "Salva a chave independente da YouTube Data API v3, protegida por DPAPI e somente neste computador. Essa chave permite pesquisar uma referência cantada; o limite local é de 20 buscas por dia UTC."),
            new HelpItem("Limpar chave YouTube", "Remove deste computador a chave YouTube protegida por DPAPI. A chave Gemini é independente e não é alterada por esta ação."),
            new HelpItem("Controle remoto", "No celular, o comando IA abre o assistente no computador. A navegação geral, a barra de endereço e as pesquisas são operadas na tela do Windows.")
        });

    private static readonly HelpPage NextSongHelp = new(
        "Próxima música",
        "Pesquise a próxima música (vídeo, letra, cifra) num navegador embutido e deixe-a preparada para tocar quando a atual terminar. Os atalhos YouTube, Google e Letras permanecem na coluna lateral, junto dos controles do navegador; a área grande do navegador continua sendo a área principal de pesquisa e a prévia permanece abaixo dos controles laterais.",
        new[]
        {
            new HelpItem("Pesquisar", "Faz a busca na aba de navegador aberta."),
            new HelpItem("Voltar / Avançar / Atualizar", "Controles de navegação, como num navegador comum."),
            new HelpItem("Copiar link", "Copia o endereço da página aberta."),
            new HelpItem("＋ Nova aba / Fechar aba", "Abre ou fecha abas de pesquisa."),
            new HelpItem("Atalhos de sites", "▶ YouTube, G Google, ♫ Cifra Club, V Vagalume, L Letras.mus.br, ♪ Ouvir Música e ✝ Harpa Cristã abrem direto na aba atual."),
            new HelpItem("Fila de próximas músicas", "A seta ao lado de Tocar próxima mostra um painel compacto numerado, com contador, título, estado, alça de arrastar e setas. Use o botão ▶ de uma faixa para tocar diretamente, ou arraste sobre outra linha para mudar a posição. A faixa offline ou em abertura permanece protegida; as demais podem ser reordenadas. Preparar outro pedido ou vídeo adiciona ao fim da fila, sem substituir a primeira. Adicionar link à fila usa o campo do YouTube em Ao vivo; Carregar YouTube continua uma ação direta. Subir, Descer ou arrastar alteram a ordem; Retirar da fila e Recuperar última música retirada permitem recuperar faixas online. A fila e a recuperação ficam salvas neste computador. A cópia offline já preparada fica protegida; itens adicionais com link podem ser enfileirados online, preservando o pedido offline. O celular usa a mesma fila. A próxima só sai após confirmação de reprodução; falha mantém a seleção."),
            new HelpItem("Tocar a próxima sozinha quando a música terminar", "Caixa de seleção no painel PRÓXIMA MÚSICA (também no celular). Ligada, quando a música atual termina sozinha o app espera 3 segundos e começa a próxima já preparada, com a letra. Fica desligada por padrão e a sua escolha é lembrada. Se você encerrar a música manualmente, ela não toca a próxima."),
            new HelpItem("🔎 Verificar letra / ✅ Confirmar letra", "Ao preparar a próxima, o painel mostra a miniatura e a prévia. Uma sincronização do catálogo com intérprete confirmado será carregada automaticamente ao tocar, sem clicar em Confirmar letra. Use Confirmar letra quando quiser guardar explicitamente uma versão ainda não aplicada; letra só em texto não roda sozinha. Verificar letra refaz a consulta."),
            new HelpItem("Preparar próxima", "Abra o vídeo desejado (não apenas a página de resultados) e prepare-o. Ao tocar, usa automaticamente tempos somente quando o VideoId de origem coincide exatamente com o VideoId do destino e os critérios de qualidade passam. Ficha equivalente de outra gravação ou resultado externo sem origem exata permanece em NeedsReview, sem aplicar cues; revise e salve uma ficha independente se necessário. A ficha original e os perfis Validated não são modificados. Se a gravação falhar, a ficha anterior permanece e a confirmação pode ser tentada de novo. Preparar outra música durante a abertura da anterior não apaga a nova próxima faixa. A próxima só é consumida quando o YouTube confirma reprodução ou a cópia local abre e inicia. Se a abertura falhar, a faixa permanece disponível para tentar novamente quando houver mídia elegível."),
            new HelpItem("🛡 Proteção do navegador", "Proteção ligada filtra domínios conhecidos de anúncios e rastreadores nas abas do navegador. O contador mostra regras carregadas e solicitações bloqueadas. O botão Permitir site (também identificado como Permitir neste site) cria uma exceção persistente para o domínio da aba atual. Para usar: abra o site, clique em Permitir site e recarregue a página. A proteção não garante bloquear anúncios servidos pelo próprio YouTube ou pela mesma origem do vídeo; alguns domínios do YouTube são permitidos para preservar pesquisa e reprodução.")
        });

    private static readonly HelpPage BibleHelp = new(
        "Bíblia",
        "A Central Bíblica aproveita a tela: os 66 livros começam no alto à direita; a versão bíblica fica acima da leitura dos versículos à esquerda. Com a aba Bíblia ativa, digite diretamente pelo teclado. Prefixos ambíguos mostram opções; um prefixo sem resultado limpa o campo para recomeçar. Pressione Enter para projetar a referência completa. Favoritos e Histórico aparecem em cartões compactos organizados em grade e são guardados neste computador.",
        new[]
        {
            new HelpItem("Versão bíblica / ↻", "O seletor fica acima do painel de leitura à esquerda. Escolha uma edição nativa autorizada, uma versão licenciada do Holyrics ou uma tradução local legada. A ARC 2009 nativa é priorizada quando uma única revisão autorizada está instalada. Nenhuma edição protegida é habilitada sem pacote e autorização verificados. ↻ atualiza as versões do Holyrics. A projeção Holyrics usa a versão selecionada; a leitura local continua identificada separadamente e pode ter diferenças de edição."),
            new HelpItem("Importar edição bíblica autorizada (+)", "Selecione o pacote JSON e a autorização editorial assinada. A confiança deve estar configurada pelo mantenedor, separadamente do pacote. Configuração inválida bloqueia o catálogo nativo; solicite revisão local ao mantenedor. Somente edições verificadas aparecem no seletor. Ausência, revogação ou vencimento não autorizam substituição. A leitura nativa usa os números e o texto da edição instalada sem consultar Holyrics. Os créditos aparecem na saída própria. A importação não pode ser iniciada pelo celular."),
            new HelpItem("Pesquisa por nome, sigla e iniciais", "Com a aba Bíblia ativa, comece a digitar em qualquer área não editável: o painel LOCALIZAÇÃO RÁPIDA aparece em primeiro plano. Aceita nome completo, abreviações e iniciais; por exemplo, SAM ou S A M mostra 1 Samuel e 2 Samuel, enquanto 1SM identifica 1 Samuel. Quando o resultado do livro é único, ele é selecionado automaticamente; se houver mais de um, use ↑/↓ e Enter. Digite o capítulo: após uma breve pausa o painel avança sozinho para Versículo. Digite o versículo e pressione Enter para localizar e projetar. Backspace corrige e Esc fecha. Enter continua disponível para avançar imediatamente."),
            new HelpItem("Pesquisa pelo teclado", "A digitação direta atualiza a grade enquanto você escreve. Prefixos únicos abrem o livro; prefixos ambíguos permanecem disponíveis; prefixos inválidos limpam o campo e restauram os 66 livros. Referências completas podem ser confirmadas com Enter."),
            new HelpItem("Capítulos e versículos", "Ao selecionar um livro, o campo e a lista de capítulos respeitam o total daquele livro. Se digitar um número acima do máximo, o Lyravoxen ajusta para o último capítulo disponível (por exemplo, 1 Timóteo 100 vira capítulo 6). Escolha um ou mais versículos na grade; a leitura completa aparece à esquerda e as seleções permanecem sincronizadas."),
            new HelpItem("Leitura e projeção", "Um único clique projeta no Holyrics ou na tela própria, conforme a versão escolhida. Não é necessário duplo clique nem botão adicional. A saída própria reutiliza a janela sem pausa fixa entre versículos. Os controles laterais avançam, voltam, projetam e limpam a Bíblia. A miniatura TELÃO PRÓPRIO é o espelho da janela nativa; pode ser recolhida. Não é retorno do Holyrics. Limpar a Bíblia local não fecha uma janela de letras musicais."),
            new HelpItem("Apresentação rápida do Holyrics", "A aba Bíblia (também pelo Controle Remoto) usa a apresentação bíblica normal do Holyrics, que substitui a apresentação anterior em vez de abrir um popup a cada versículo. Para evitar sobreposição, o Lyravoxen consulta GetCurrentQuickPresentation; quando existe uma apresentação rápida residual, utiliza CloseCurrentQuickPresentation e, se necessário, a limpeza das janelas visíveis Apresentação Rápida/Quick Presentation. Com estado vazio confirmado, não executa fechamento nem espera fixa. A janela principal do Holyrics não é fechada. A limpeza nativa é proteção adicional quando o token não permite consultar ou encerrar todas as apresentações. O foco do operador é preservado e Limpar telão encerra a projeção. A projeção de letras conserva o caminho existente."),
            new HelpItem("♥ Favoritos / ▤ Histórico", "Favoritar guarda ou remove a referência atual. O Histórico registra as referências selecionadas e projetadas, mais recentes primeiro. As duas listas usam cartões pequenos em grade, com várias referências por linha e sem rolagem horizontal. Duplo clique reabre a referência sem projetar automaticamente. Os atalhos são salvos no perfil local do Lyravoxen e permanecem após reiniciar."),
            new HelpItem("Prévia local e saída Holyrics", "Quando uma versão Holyrics está selecionada, o texto de conferência pode vir da tradução local Almeida 1911 ou de outra fonte local; isso não significa que seja a ARC SBB 2009. A saída de projeção usa a versão identificada na lista do Holyrics. Versões locais projetam pela tela própria."),
            new HelpItem("◀ Anterior / Próximo ▶", "Avança ou volta um versículo, atravessando capítulos quando necessário, e projeta a seleção."),
            new HelpItem("Atalhos do teclado", "→ / ←: próximo / anterior versículo (projeta)\n↑ / ↓: capítulo anterior / próximo (projeta o primeiro/último versículo)\nCtrl + → / ← ou PageDown / PageUp: capítulo\nCtrl + Shift + setas: livro anterior / próximo\nNo painel rápido: livro com resultado único e capítulo avançam automaticamente após breve pausa; ↑ / ↓ escolhe entre livros ambíguos; Enter confirma imediatamente cada etapa e projeta após o versículo; Backspace corrige; Esc fecha o painel. Fora dele, Esc limpa o telão.\nF2 / F3: versículo anterior / próximo"),
            new HelpItem("📱 Controle pelo celular", "A aba Bíblia do Controle sugere os nomes dos 66 livros, mostra a edição selecionada no computador e a referência efetivamente exibida na janela própria. Holyrics não tem retorno visual confirmado. Selecionar versão altera somente a escolha da edição; Projetar, versículo, capítulo e Limpar telão usam os mesmos comandos do Windows. A instalação de versões protegidas, chaves de confiança e arquivos de autorização permanece local.")
        });
}
