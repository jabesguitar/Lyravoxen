> **Protocolo obrigatório:** antes de alterar qualquer arquivo, leia [AGENTS.md](../AGENTS.md), [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md), [HISTORICO_CADASTRO_LETRAS.md](HISTORICO_CADASTRO_LETRAS.md) e [ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md](ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md). Registre a intenção no GitHub antes de implementar.

# Estado atual — Cadastro de Letras

**Data:** 29/11/2026  
**Branch:** feature/lyrics-structure-fast-sync  
**Backup anterior:** backup/pre-cadastro-rebuild-2026-11-29 (SHA b0b1d25582753c13bac8ff884c1e50014fe6a7d0)

## Objetivo ativo
Substituir a interface de três etapas rejeitada por uma bancada única, mais direta, em que Título + Intérprete localizam a música, letra original e sequência ficam no mesmo contexto e seleção/prévia/projeção são imediatas. Preservar dados e serviços existentes; atualizar somente Remote Letras e RegisterHelp.

## Implementado nesta rodada (CI #1148 aprovado)
- ManualSyncTab convertida em uma página de trabalho. A letra original fica à esquerda; sequência, prévia e projeção ficam à direita; salvar/cancelar permanece sempre visível.
- Pesquisa principal conectada a Título + Intérprete, reutilizando o método LRCLIB e as escolhas existentes de importar texto ou letra com tempos. A pesquisa alternativa está recolhida em Mais opções.
- Ao Vivo e Cadastro exibem somente Título e Intérprete como campos de identificação. Autor/Compositor foi ocultado, mas MusicComposerBox e LyricsComposerNameBox continuam vinculados e ocultos para preservar dados existentes/importados.
- Ferramentas avançadas continuam disponíveis em expansores: fontes e arquivos, Whisper local, marcação, ajustes temporais, timeline e sincronização. Não foram removidas.
- RegisterHelp reescrita para a bancada única, pesquisa por dois campos, sequência, Auto/Manual, projeção, atalhos, rascunho/salvamento e operação móvel.
- Remote Letras mostra título/intérprete, permite selecionar/projetar, navegar, repetir/mover, salvar/descartar e marcar o início do bloco selecionado enquanto há música tocando.
- Teste Playwright do controle remoto atualizado para marcar o bloco selecionado e verificar disponibilidade do botão.

## Pesquisa comparativa concluída
- FreeShow Quick Lyrics: colagem em um campo, agrupamento por [Verse]/[Chorus], auto assignment e limite de linhas por slide.
- OpenLP: texto-fonte/seções separados da ordem de execução, repetição por referência.
- ProPresenter Reflow: texto e slides ajustados em contexto, dividir/combinar slides com atalhos.
- Quelea: ordem de seções separada, drag/drop, setas, Espaço para mover o item ao vivo; licença GPL-3.0 confirmada.
- EasyWorship, WorshipTools, SongSelect, Letras.mus.br e Holyrics mantêm análise/limitações registradas no relatório de pesquisa.
- Código GPL/proprietário de terceiros não foi copiado; foram adaptados princípios de fluxo.

## CI e validação
- CI-base #1118: SUCCESS nos dois jobs e três artefatos gerados antes desta remodelagem.
## CI #1148 — validação concluída
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/46225101430
- Commit validado: 71c9add2e0b60a4ada9ced01d49d760e37332220.
- Jobs cloud-worker-tests e build: SUCCESS.
- Continuidade: SUCCESS; serviço de mídia offline: SUCCESS; Help coverage: SUCCESS (Ajuda cobre todos os botões); C# static: SUCCESS; Worker: 54 ok, 0 falhas; formulário público: 25 ok, 0 falhas; Playwright mobile: 124 ok, 0 falhas.
- Windows: motor nativo Rust, Build WPF, Test cue timeline, ZIP portátil, upload Windows x64, upload portable, criação e upload do instalador: SUCCESS.
- Artefatos: Windows x64 15296001299 (86,692,378 bytes); portable 15296225365 (86,686,360 bytes); installer 15295762465 (61,828,824 bytes).
- O primeiro Playwright da rodada #1147 teve uma única falha por manter uma expectativa antiga de exibir Autor/Compositor no telefone. A asserção foi corrigida para exigir somente intérprete e a reexecução #1148 passou com 124/124.
- **Teste manual do usuário:** pendente para 30/11/2026. Testar com música real, projetor/Holyrics, teclado, marcação móvel, salvar/cancelar e ajuste temporal. O CI não substitui essa validação.

## Limites conhecidos que permanecem
- Whisper continua sendo reconhecimento incremental local durante playback, não forced alignment integral antecipado.
- Identificação automática de seções é heurística e exige revisão onde houver ambiguidade.
- Sync cloud ainda cobre cadastros associados a vídeos YouTube; fichas MP3/WAV puramente locais permanecem fora da sincronização.

## Próxima ação
O CI e os três pacotes estão aprovados. No próximo teste manual, conferir a usabilidade da bancada, busca por título/intérprete, teclas, projeção/Auto/Manual, marcação remota, salvamento/cancelamento e integração Holyrics. Registrar qualquer correção após o retorno do usuário.

## Nova etapa de usabilidade — 29/11/2026
- Captura do usuário identificou ausência visual da lista de blocos, navegação por setas sem foco previsível e prévia horizontal pequena.
- Backup criado: `backup/pre-block-navigation-preview-2026-11-29` (`cef9e90ab9739a465afbf421d334a28d599c02dc`).
- Em andamento: reservar altura para lista, mostrar cartões individualmente sem agrupamento colapsável, prévia 4:3/quase quadrada com anterior/próximo lateral, foco explícito no mouse e atalhos de navegação/salvamento.
- Código/CI desta etapa ainda pendentes; áreas protegidas permanecem fora do escopo.


## Complemento de escopo — Remote Letras
- Adicionar pesquisa LRCLIB online no telefone com Título + Intérprete, prévia dos resultados e importação de texto ou de letra temporizada para o rascunho.
- Fluxo remoto: selecionar cartão projeta; marcar início do cartão selecionado durante a reprodução; salvar/descartar permanece explícito.
- Implementação e testes remotos ainda pendentes.
