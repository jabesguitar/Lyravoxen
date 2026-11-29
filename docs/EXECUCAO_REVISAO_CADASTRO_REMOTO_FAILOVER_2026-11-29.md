# Registro de execução — revisão do editor, controle remoto e failover
Data: 29/11/2026
Repositório: jabesguitar/Lyravoxen
Branch: feature/lyrics-structure-fast-sync
Código aprovado: dfb008b03aba57fd46ae7947cbfcfd676a2aba0e
Workflow: https://github.com/jabesguitar/Lyravoxen/actions/runs/46206127793
Resultado: Windows build #1014 — ambos os jobs SUCCESS.

## Continuidade
Esta etapa parte do build #1012, sem reiniciar o projeto e sem merge na main.

## Alterações implementadas

### Diálogo de alterações pendentes
Na substituição por letra encontrada:
- Sim: salva o rascunho atual e segue para a letra encontrada.
- Não: descarta o rascunho e cancela a substituição; não aplica a letra encontrada e mantém a tela atual.
- Cancelar: conserva o rascunho e continua a edição.

### Cancelar edição
Foi adicionado o botão Cancelar edição no Cadastro de Letras. Ele só fica habilitado quando há alterações pendentes. Com confirmação, restaura título, intérprete, texto, cartões e cues salvos, sem persistir o rascunho e sem parar ou reiniciar a música. A projeção é recalculada para o ponto atual com base nos cues salvos.

### Organização e modos do editor
- Texto-fonte recolhido por padrão.
- Cartões em lista vertical, largura total, para leitura sequencial.
- Ações e instruções distinguem Automático e Manual.
- Modo manual permite selecionar um cartão e projetá-lo imediatamente.
- Modo automático usa cues existentes; com texto-fonte e tempos faltando, inicia Whisper local incremental quando o modo é ativado ou a reprodução começa.
- Sem texto de letra, primeiro é necessário pesquisar/importar ou colar a letra.
- A pesquisa gratuita LRCLIB existente foi preservada.

### Navegação sem barreiras
Foi criada a função de navegação circular usada pelo desktop e pelo controle remoto. Próximo no último cartão volta ao primeiro; Anterior no primeiro volta ao último. Sem seleção inicial, as setas iniciam no primeiro/último. Testes unitários foram adicionados.

### Controle remoto — aba Letras
A página mobile ganhou terceira aba Letras, além de Bíblia e Ao vivo. Mostra música atual, modo, estado, prévia e cartões. Permite Auto/Manual, selecionar um bloco para projetá-lo e usar Anterior/Próximo circular.

Limite: a busca completa do catálogo LRCLIB no celular não foi adicionada nesta etapa. A aba móvel projeta os blocos atuais e mantém a ação existente para colar letra; a pesquisa do catálogo continua no editor do PC.

### Pedidos — comando Offline
Foi adicionado o botão Offline na lista móvel. Ele reutiliza ImportOfflineForRequest do desktop, com o mesmo fluxo existente de autorização/validade, sem criar outro baixador ou outra biblioteca. A conclusão do download deve ser confirmada no PC, pois pode surgir confirmação na janela principal.

### Failover e retorno ao YouTube
- Verificação a cada 1 segundo.
- Buffering contínuo a partir de 3 segundos.
- Ausência de avanço de posição a partir de 5 segundos.
- Retentativas de retorno online com backoff de 2, 4, 8 e 12 segundos.
- O player online precisa confirmar estado playing e posição dentro de 1,5 segundo da posição local.
- Só depois dessa confirmação o áudio local é pausado. Se o YouTube não confirmar, o arquivo offline continua tocando.

Esses limites reduzem o tempo de detecção, mas o tempo total ainda depende da abertura do arquivo local, WebView2 e rede real.

## CI #1014
O job cloud-worker-tests passou: biblioteca offline, Help coverage, C# static checks, Worker, formulário público e Playwright da página mobile.
O job build passou: ícone/splash, restore .NET, Rust e motor nativo, WPF, bundle nativo, uBlock Origin Lite, Test cue timeline, ZIP portátil, pacote Windows e instalador.

A suíte de timeline terminou com:
“Todos os testes de timeline, projeção, navegação sem barreira, referências bíblicas, voz, toque, biblioteca offline e saúde do player passaram.”

Artefatos:
- Instalador Windows x64: 15288415291
- Windows x64 portátil: 15288380272
- Pacote Windows x64: 15288320460

## Avisos de compilação
O WPF build passou, mas manteve warnings não bloqueantes: using System.Windows.Controls duplicado; warnings de nulabilidade CS8629/CS8602; chamadas assíncronas CS4014 não aguardadas. Registrar para limpeza técnica posterior.

## Validação manual ainda pendente
O CI não substitui os testes no computador do usuário. Ainda testar:
1. Sim/Não/Cancelar e permanência na aba atual.
2. Cancelar edição e restauração da letra salva.
3. Projeção manual no Holyrics.
4. Auto com texto existente e tempos faltando.
5. Aba Letras e navegação no telefone real.
6. Botão Offline do pedido e confirmação no PC.
7. Queda real de internet e retorno YouTube com mesma posição.
8. Diagnóstico e Relatório após qualquer falha.

Próxima etapa: instalar #1014 e seguir o roteiro BUILD_1014. Não reiniciar Etapa 1 nem mesclar na main.
