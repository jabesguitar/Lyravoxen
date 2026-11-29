# Guia de uso — Estúdio de Letras

## Organização da nova tela

1. **Cabeçalho:** estado do salvamento, ativação opcional da sincronização e botão Sincronizar agora.
2. **Metadados:** título, autor/compositor e intérprete em campos separados.
3. **Faixa de ferramentas:** pesquisa LRCLIB, criar cartões, cancelar, salvar, escolher fonte externa, pesquisar na web, importar e exportar.
4. **Área principal:** texto-fonte recolhido e roteiro de cartões à esquerda; controle ao vivo, prévia da projeção e timeline à direita.

## Fluxo recomendado

1. Carregue a música na aba Ao vivo.
2. Confira título, autor/compositor e intérprete.
3. Pesquise uma letra, cole o texto ou importe um arquivo.
4. Clique em **Criar cartões** e revise as seções, repetições e ordem.
5. Escolha **Modo automático** para usar tempos existentes/reconhecimento incremental ou **Modo manual** para marcar cada início.
6. Ajuste a timeline pela prévia, use Aplicar ajuste ou Cancelar prévia.
7. Clique em **Salvar cadastro** para persistir. Cancelar edição restaura a última versão salva.

## Fontes e formatos

Fontes: Busca ampla, Cifra Club, Vagalume, Letras.mus.br, Letras.com, Harpa Cristã, Hinoteca, CCLI SongSelect, Hymnary, Open Hymnal, catálogo público/CC0 e repositório gospel.

Importação: OpenLyrics XML, OpenSong XML, CCLI SongSelect USR/BIN/TXT, LRC, SRT, TXT e JSON público/CC0.

Exportação: OpenLyrics XML, LRC, SRT e TXT. OpenLyrics preserva blocos e ordem; LRC/SRT exportam os tempos existentes. Tempos ausentes não são inventados.

SongSelect exige conta/licença válida e download oficial pelo assinante. Guardar CCLI/copyright no cadastro não concede licença de uso.

## Sincronização entre instalações — escopo atual

A sincronização atual envia cadastros salvos associados a vídeos do YouTube, usando o mesmo endereço HTTPS do Worker e ADMIN_TOKEN. O polling automático é de 5 minutos; o botão manual executa uma rodada imediata. Não envia áudio, caminhos locais nem rascunhos. Fichas de MP3/WAV exclusivamente locais ainda não são sincronizadas.

O controle remoto móvel é diferente da sincronização cloud entre instalações.



## Diagnóstico recente de compilação
A compilação #1097 identificou namespaces IO ausentes nos serviços de intercâmbio/sincronização e colisão entre os diálogos WinForms/WPF. O patch acrescenta `System.IO` e aliases explícitos para os diálogos WPF. Aguarde o CI seguinte antes de instalar a versão.
