# Reconstrução visual — Cadastro de Letras (28/11/2026)

## Motivo
A versão anterior tinha recebido campos e barras novas, mas ainda reutilizava uma área de trabalho antiga. A solicitação do usuário era reconstruir toda a aba, não apenas acrescentar controles.

## Nova composição
- **Cabeçalho:** nome do Estúdio, indicador de salvamento, checkbox de sincronização e botão manual.
- **Metadados:** título, autor/compositor e intérprete; aviso CCLI/copyright aparece abaixo.
- **Faixa de ferramentas:** catálogo integrado, criação de cartões, cancelar/salvar, seletor de fonte externa, pesquisa web, importar, formato/exportar e repositório.
- **Área principal:** texto-fonte recolhido por padrão; roteiro de cartões em uma coluna; controle ao vivo, ações avançadas, reconhecimento, prévia e timeline na coluna lateral.

## Simplificação
- Uma única ação principal para pesquisa web.
- Texto-fonte escondido até ser necessário.
- Ações secundárias agrupadas em expansores.
- Cartões e prévia ganharam uma hierarquia mais clara.

## Auditoria de compatibilidade
Comparação do conteúdo antigo e novo de `ManualSyncTab`:
- Nomes de controles antigos ausentes: **0**.
- Nomes duplicados: **0**.
- Eventos de UI anteriores ausentes: **0**.
- O code-behind foi preservado.

A auditoria não substitui compilação WPF nem teste físico de projeção.

## Correções de build
- `System.Net.Http` adicionado em `LyricsCloudSyncService.cs`.
- Diretiva duplicada `System.Windows.Controls` removida de `MainWindow.LyricsEditor.cs`.

## CI e pendências
#1093 falhou com CS0246/CS0105. No #1097, o job auxiliar passou; Windows estava no `Build native adblock engine` quando consultado. A aprovação de WPF, timeline e pacotes permanece pendente.

A sync atual cobre letras associadas a vídeos do YouTube; MP3/WAV exclusivamente locais ainda não estão incluídos. Teste real com Holyrics/projetor e dois computadores ainda necessário.


## Diagnóstico complementar do CI #1097
A nova tela passou no job auxiliar: Help coverage, C# static checks, Worker, formulário e Playwright móvel foram aprovados. O job Windows passou Restore e cargo/adblock, mas o WPF falhou na etapa `dotnet publish` por falta de `System.IO` nos serviços e ambiguidade de `OpenFileDialog/SaveFileDialog`. Patch de namespaces/aliases foi preparado. A interface ainda aguarda uma compilação WPF verde.
