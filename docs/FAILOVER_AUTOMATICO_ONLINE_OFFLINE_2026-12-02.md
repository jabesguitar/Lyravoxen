> Protocolo: consulte `AGENTS.md` antes de continuar este registro.

# Failover automático online/offline — revisão técnica 02/12/2026

## Evidência
O relatório mostra que a reserva foi encontrada por VideoId e que a transição falhou em `BuildCurrentLyricsDraftCues()` dentro da captura do rascunho chamada por `PlayLocalAudio()`. Também registra `Cues=0` na faixa analisada. São duas condições distintas: a captura do editor não pode bloquear a troca; sem cues não há instantes para a letra avançar.

## Mudanças
- A captura do Cadastro passa por rotina protegida: registra exceções e permite que a reprodução continue com os cues salvos; rascunhos por música permanecem armazenados.
- Failover preserva os cues ativos quando disponíveis e mantém o vínculo da reserva offline.
- Monitor usa 2 s de buffering persistente ou 3 s sem avanço, usando eventos recebidos do player a cada 200 ms; a sonda HTTP é secundária.
- Retorno mantém o áudio local até o YouTube confirmar reprodução e posição alinhada.

## Limite de sincronização
Com `Cues=0`, o áudio pode continuar no arquivo local, mas não há tempos para avançar os blocos de letra. Não fabricar marcações nem alterar a ficha silenciosamente.

## Escopo e validação
Arquivos: LyricsEditor, MainWindow, MediaFailover, YouTubePlaybackHealthMonitor, Ajuda, timeline tests e continuidade. Sem alterações no layout, Controle remoto, Pedidos, fila, Biblioteca persistida, Bíblia ou Holyrics. A CI executará continuidade, offline tests, Help coverage, C# static, Worker/Playwright, build Windows, timeline e pacotes. Teste físico com queda/retorno de rede é obrigatório.

**Status:** alterações gravadas na branch nos commits `c9f3f057014aca416b11544010260c14866b66e7` e `469369ceba317cc1449c8143718cf288da567170`. Ainda não há execução do Actions associada a esses HEADs; build/testes e teste físico de rede continuam pendentes. Não mesclar em `main`.
