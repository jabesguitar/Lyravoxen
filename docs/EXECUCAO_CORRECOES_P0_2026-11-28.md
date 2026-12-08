# Registro cronológico — correções P0 do Cadastro de Letras e failover
**Data:** 28/11/2026  
**Repositório:** `jabesguitar/Lyravoxen`  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Build aprovado:** Windows build #1012  
**Workflow:** https://github.com/jabesguitar/Lyravoxen/actions/runs/46200679524  
**Código final validado:** `c4524bb8ee1e3ee7ca754c135b25b5b1693f8fec`

## 1. Ponto de partida
A retomada veio do Windows build #1010 (`3193571507f252787ab6ca722bb1933af00cc8d6`). A auditoria de 28/11 identificou três riscos prioritários:
1. alguns comandos legados e do controle remoto ainda gravavam letra/cues diretamente;
2. uma troca YouTube ↔ arquivo offline da mesma gravação podia recarregar cues salvos e descartar o rascunho atual;
3. a sonda HTTP do YouTube podia responder mesmo quando o player estivesse preso em buffering/sem avançar.

## 2. Execução por commit
### Commit `a47057d14dd12bd057c0f43d31bff30f4196aaa9`
- Adicionada a classe `YouTubePlaybackHealthMonitor`, com detecção de buffering contínuo por 7 segundos e ausência de avanço de posição por 12 segundos. Estados pausado, encerrado, não iniciado e erro limpam o monitor.
- O monitor passou a observar os eventos de estado e de tempo do player WebView2. Se a reprodução online está ativa e o monitor detecta travamento, o fluxo tenta assumir a cópia offline no ponto atual, usando a mesma rotina de failover já existente.
- Criada a captura de snapshot do editor: metadados, texto, cues, seções e ordem são copiados para `LyricsEditorDraft` antes das trocas de fonte.
- A troca YouTube → offline e o retorno offline → YouTube preservam o draft e usam seus cues ativos, sem recarregar o editor a partir da versão salva.
- Os comandos antigos de adicionar/importar/editar/excluir/mover frases passaram a preparar rascunho; a persistência foi retirada desses handlers.
- Adicionados testes determinísticos para início normal, buffering curto, buffering prolongado, retomada de progresso, posição parada e pausa.

### Correção complementar — commit `c4524bb8ee1e3ee7ca754c135b25b5b1693f8fec`
- O primeiro CI (#1011) apontou uma referência remanescente a `SaveCurrentFullLyrics()` em `MainWindow.RemoteLive.cs`. A falha foi legítima e bloqueou a compilação antes de gerar artefatos.
- O controle remoto ainda tinha dois caminhos de autosave: colar letra na música atual e estimar tempos. Ambos agora preparam o mesmo rascunho e orientam a usar **Salvar cadastro** no PC.
- O comando separado de guardar letra da próxima música continua sendo uma ação própria da fila/próxima música; não é o editor da música atual.

## 3. Validação CI — Windows build #1012
Resultado: **os dois jobs passaram**.

### Job `cloud-worker-tests`
- Teste da biblioteca offline: passou.
- Cobertura da Ajuda: passou.
- C# static checks: passou.
- Worker Cloudflare: passou.
- Formulário público: passou.
- Página remota mobile: passou.

### Job `build`
- Geração de ícone e splash: passou.
- Restore: passou.
- Toolchain Rust e motor nativo: passaram.
- Publicação WPF: passou.
- Bundle do motor nativo e uBlock Origin Lite: passou.
- `Test cue timeline`: passou, incluindo os novos testes de saúde do player.
- ZIP portátil, pacote Windows e instalador: gerados e enviados com sucesso.

O log dos testes contém a saída: “Todos os testes de timeline, projeção, referências bíblicas, voz, toque, biblioteca offline e saúde do player passaram.”

### Artefatos #1012
| Pacote | Artifact ID |
|---|---:|
| Instalador Windows x64 | `15285765963` |
| Pacote Windows x64 | `15285732252` |
| Windows x64 portátil | `15285339480` |

## 4. Verificações estáticas adicionais após o build
- `MainWindow.xaml.cs`: zero chamadas diretas a `PersistCurrentCues()`.
- `MainWindow.LyricsEditor.cs`: uma única chamada a `PersistCurrentCues()`, no fluxo de salvar o cadastro.
- `MainWindow.RemoteLive.cs`: nenhuma chamada direta a persistência de cues ou ao antigo helper de autosave.
- O método antigo `SaveCurrentFullLyrics` não permanece referenciado.
- A captura do draft está ligada às duas direções de failover.

## 5. O que está concluído e o que ainda depende do usuário
**Concluído no código e aprovado pelo CI:**
- caminhos de edição legados e do controle remoto passam a preparar rascunho;
- salvamento do cadastro fica centralizado no botão Salvar cadastro;
- snapshot do rascunho preservado durante a troca de fonte da mesma música;
- detecção automática de buffering/stream sem avanço integrada ao failover;
- testes unitários do monitor do player.

**Ainda não comprovado em uso real:**
- queda real de internet durante uma música do YouTube tocando no WebView2;
- buffering real com internet parcialmente funcional e troca para arquivo local;
- retorno à fonte online sem salto perceptível;
- manutenção da projeção no Holyrics durante as duas trocas;
- rascunho não salvo preservado em uma apresentação real;
- fluxo de salvar/descartar operado pela interface no computador do usuário.

O CI não consegue reproduzir a conexão, os arquivos locais e a instalação específica do Windows do usuário. Portanto, o build #1012 está aprovado tecnicamente, mas a validação de apresentação permanece pendente.

## 6. Próxima ação recomendada
Instalar o build #1012, seguir o roteiro `docs/ROTEIRO_TESTES_CADASTRO_LETRAS_BUILD_1012.md` e registrar cada cenário Passou/Falhou. Em especial, testar YouTube → offline → YouTube com uma letra em rascunho não salvo e conferir que ela permanece intacta.

## 7. Continuidade
- Não reiniciar Etapa 1.
- Não fazer merge na `main`.
- Manter a branch `feature/lyrics-structure-fast-sync`.
- Próximo checkpoint: resultado dos testes reais no Windows; usar Diagnóstico e Relatório imediatamente após qualquer falha.
