> **Protocolo obrigatório:** antes de qualquer trabalho, leia [AGENTS.md](../AGENTS.md), [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md), [histórico](HISTORICO_CADASTRO_LETRAS.md) e [escopo](ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md). Registre o próximo passo no GitHub antes de implementar.

# Controle remoto — pesquisa externa e colagem para gerar blocos

**Data:** 29/11/2026  
**Base de código:** `4aafc4f8ae2ccf95f17dde17e8b40872b0741105`  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Estado:** diagnóstico concluído; implementação ainda não iniciada.

## Pedido do usuário

O Controle deve permitir ao operador pesquisar a letra fora do Lyravoxen, copiar o texto encontrado, colá-lo em um campo da área **Letras** e gerar os blocos/cartões que serão conferidos e projetados na TV. O fluxo deve ser direto, sem cadastrar cartão por cartão.

## Diagnóstico no código-base

- A área remota `p-lyrics` já possui pesquisa online no LRCLIB, seleção de versão e importação de texto/tempos pelo fluxo `lyricssearch` / `lyricsuse`.
- Também existe um botão antigo de colagem na área remota. Ele abre o painel genérico `pastebox` e `sendPaste()` envia para o comando legado `lyricsnow`; não é uma ação explícita de importar texto diretamente para o rascunho atual do Estúdio e solicitar a geração de cartões.
- A bancada desktop já possui o caminho apropriado para importar texto em rascunho: `StageLyricsCatalogResult(...)` atualiza o texto-fonte, analisa a estrutura, chama `BuildLyricsCards_Click`, atualiza a lista/prévia e deixa as mudanças não salvas.
- Portanto, não é necessário duplicar a pesquisa LRCLIB nem criar outro parser. A lacuna é a colagem externa ligada ao editor estrutural atual e a apresentação clara desse fluxo no telefone.

## Implementação planejada

1. Preservar a pesquisa LRCLIB existente no Controle.
2. Adicionar em `p-lyrics` uma ação **Pesquisar em sites externos**, abrindo uma pesquisa web com Título + Intérprete. O operador copia manualmente uma letra de uma fonte à qual tenha acesso; não haverá scraping nem extração automática de sites.
3. Adicionar um campo de colagem visível na área Letras e a ação **Gerar blocos no editor**.
4. Criar o comando remoto dedicado `lyricspaste`. No computador, validar música carregada, tamanho/conteúdo e rascunho pendente; depois reutilizar `StageLyricsCatalogResult` com texto colado e zero tempos, preservando Título/Intérprete atuais e disparando o builder já existente.
5. A importação cria um rascunho; **não salva automaticamente** na biblioteca. O operador confere os cartões e usa **Salvar cadastro** quando estiver satisfeito.
6. Manter intacto o fluxo legado de colagem da aba Ao Vivo, a busca LRCLIB, a projeção, o player e as demais áreas.
7. Atualizar a Ajuda e os testes Playwright móveis para pesquisa externa, colagem exata, geração, proteção contra substituição de rascunho e ausência de salvamento automático.

## Proteção de dados e comportamento

- Se já houver alterações não salvas no Estúdio, a colagem remota não deve sobrescrevê-las silenciosamente; o controle deve orientar a salvar ou descartar primeiro.
- Título e Intérprete permanecem os campos de identidade; não substituir esses metadados pelo título de um resultado externo.
- A colagem conserva linhas e parágrafos, permite a geração automática já existente e mantém ação manual de regeneração.
- A pesquisa externa abre o navegador; o Lyravoxen não coleta conteúdo de terceiros em segundo plano. A responsabilidade de uso/licença da letra permanece com o operador.

## Arquivos previstos

- `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs` — UI e JavaScript somente na área `p-lyrics`.
- `src/Lyravoxen.Desktop/MainWindow.Remote.cs` — novo comando `lyricspaste`.
- `src/Lyravoxen.Desktop/MainWindow.LyricsEditor.cs` — importação segura no rascunho com builder existente.
- `src/Lyravoxen.Desktop/MainWindow.Help.cs` — Ajuda do novo fluxo.
- `tests/js/phone.test.mjs` — testes do fluxo móvel.
- `docs/CONTROLE_LETRAS_PESQUISA_EXTERNA_COLAGEM_2026-11-29.md` — escopo e validação.

## Fora do escopo

Próxima Música, player/transporte, biblioteca offline, Pedidos, Bíblia, temas, navegação global, integração compartilhada Holyrics/projeção e abas não relacionadas. Não fazer merge em `main`.

## Validação exigida

- Playwright: botão de busca externa abre a consulta do título/intérprete; colagem envia exatamente o texto e as quebras de linha; o texto vira rascunho/cartões; campo limpa somente após confirmação de sucesso; salvar/descartar continuam funcionando.
- CI completo: continuidade, Help coverage, C# static, Worker, formulário, Playwright, Build WPF, timeline, ZIP portátil, pacote Windows e instalador.
- Revisar a diff e confirmar que apenas os arquivos/áreas autorizados mudaram.
- O teste físico com projetor/Holyrics continua sendo uma validação separada; CI não o substitui.


## Implementação e validação final — 29/11/2026

**Estado:** IMPLEMENTADO E APROVADO PELO CI.  
**Commit:** [`9e6062b4c0a76a45fb0c1836f12340cc45a893e1`](https://github.com/jabesguitar/Lyravoxen/commit/9e6062b4c0a76a45fb0c1836f12340cc45a893e1)  
**Workflow:** [#46307559756](https://github.com/jabesguitar/Lyravoxen/actions/runs/46307559756) — ambos os jobs SUCCESS.

### Arquivos efetivamente alterados
- `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`
- `src/Lyravoxen.Desktop/MainWindow.Remote.cs`
- `src/Lyravoxen.Desktop/MainWindow.LyricsEditor.cs`
- `src/Lyravoxen.Desktop/MainWindow.Help.cs`
- `tests/js/phone.test.mjs`

### Resultados
- Playwright móvel: **140 ok, 0 falhas**.
- Cloudflare Worker: **54 ok, 0 falhas**.
- Formulário de pedidos: **25 ok, 0 falhas**.
- Serviço offline, Help coverage e C# static: SUCCESS.
- Restore, toolchain Rust, motor nativo, Build WPF, integração nativa, extensão oficial, timeline, ZIP portátil, pacote x64 e instalador: SUCCESS.
- **Artefatos publicados:** `Lyravoxen-Windows-x64` (ID `15329001716`, 86.7 MB); `Lyravoxen-Windows-x64-portable` (ID `15329085611`, 86.7 MB); `Lyravoxen-Installer-Windows-x64` (ID `15328602315`, 61.8 MB).
### Teste ainda pendente
Nenhum teste físico foi executado no aparelho do usuário ou no projetor/Holyrics real nesta sessão. O procedimento de aceite é: abrir Controle no celular, selecionar música no PC, pesquisar externamente, copiar a letra, colar, gerar blocos, revisar, salvar e conferir a projeção real.
