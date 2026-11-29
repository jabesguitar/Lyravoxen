# RETOMADA PRIORITÁRIA — NOVA BANCADA DE LETRAS (29/11/2026)

## Objetivo ativo
Nova interface de uma página após a tela de três etapas ter sido rejeitada. Título + Intérprete são os únicos campos visíveis; texto original, sequência, prévia e projeção ficam juntos. Manter salvamento explícito e ferramentas avançadas acessíveis em painéis recolhidos. Remote Letras e Ajuda acompanham.

## Backup e base
- Backup: backup/pre-cadastro-rebuild-2026-11-29
- SHA: b0b1d25582753c13bac8ff884c1e50014fe6a7d0
- CI-base #1118 SUCCESS antes da nova remodelagem.
- Branch ativa feature/lyrics-structure-fast-sync; não mesclar em main.

## Implementado nesta rodada
- MainWindow.xaml: bancada única, pesquisa por título/intérprete, Composer oculto em Ao Vivo/Cadastro sem perder dados, sequência + prévia + Auto/Manual, Save/Cancel e avançados recolhidos.
- MainWindow.LyricsEditor.cs: navegação anterior/próximo e busca de título/intérprete encaminhada ao catálogo já existente.
- MainWindow.Help.cs: RegisterHelp atualizado.
- Remote: ação de marcar início do bloco selecionado, somente em reprodução e com seleção; marcação permanece no draft.
- RemoteControlServer.js e phone.test.mjs atualizados para o novo comando.
- Relatório de pesquisa, arquitetura e escopo atualizados.

## Próxima ação
1. Executar CI completo e ler logs de qualquer falha.
2. Revisar Help coverage e testes mobile; corrigir o que falhar antes do build final.
3. Conferir diff contra o backup, sem invadir áreas protegidas.
4. Entregar artefatos Windows, portable e installer após CI verde.
5. Manter teste manual com Holyrics/projetor e música real como pendente para o usuário amanhã.

## Pendências e limitações
- Novo CI ainda não concluído.
- Teste manual do usuário não executado.
- Whisper é incremental durante playback; parser de seções é heurístico.
- Sync cloud não cobre arquivos MP3/WAV puramente locais.

## Documentos de referência
docs/STATUS_ATUAL_CADASTRO_LETRAS.md; docs/PLANO_REMODELAGEM_CADASTRO_LETRAS_2026-11-29.md; docs/PESQUISA_REFERENCIAS_CADASTRO_LETRAS.md; docs/ARQUITETURA_NOVO_CADASTRO_LETRAS.md; docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md; docs/HISTORICO_CADASTRO_LETRAS.md.