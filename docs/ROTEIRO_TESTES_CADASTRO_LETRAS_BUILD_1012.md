# Roteiro de testes — Cadastro de Letras e failover (build #1012)
**Branch:** `feature/lyrics-structure-fast-sync`  
**Código:** `c4524bb8ee1e3ee7ca754c135b25b5b1693f8fec`  
**Build:** [Windows build #1012](https://github.com/jabesguitar/Lyravoxen/actions/runs/46200679524) — os dois jobs passaram.  
**Instalador:** artifact `15285765963`  
**Pacote Windows:** artifact `15285732252`  
**Portátil:** artifact `15285339480`

> O CI comprovou compilação e testes automatizados. Ele não simulou a queda real da sua internet, o player WebView2 tocando no palco nem a projeção no Holyrics. Esses testes ainda precisam ser feitos no Windows.

## 1. Instalar a versão correta
1. Abra o workflow #1012 no GitHub.
2. Em Artifacts, baixe `Lyravoxen-Installer-Windows-x64` (instalação normal) ou `Lyravoxen-Windows-x64-portable` (sem instalar).
3. Feche todas as versões anteriores antes de abrir o build #1012.
4. Escolha uma música com letra sincronizada e também uma cópia MP3/WAV válida dessa mesma gravação na Biblioteca Offline.

## 2. Conferir Diagnóstico antes de qualquer teste offline
1. Carregue no YouTube a música que também existe na Biblioteca Offline.
2. Clique **Diagnóstico**.
3. Confirme **Cópia offline correspondente: SIM** e verifique o arquivo e a validade.
4. Se aparecer NÃO, corrija a correspondência do título/intérprete ou ID antes de testar a queda.

## 3. Verificar salvamento explícito nos controles legados
1. Abra a aba Controles manuais/Ao Vivo.
2. Adicione uma frase com tempo e texto.
3. Confira que a frase aparece no controle, mas a biblioteca não muda.
4. Vá ao Cadastro de Letras e confira o estado de alterações não salvas.
5. Clique **Salvar cadastro**, reabra a música e confirme a persistência.
6. Repita com Importar letra, Atualizar, Excluir e Mover.
7. Repita uma importação via controle remoto e a estimativa de tempos pelo celular. Nenhuma dessas ações da música atual deve gravar sem o botão Salvar cadastro no PC.
8. Em outro ensaio, faça uma alteração legada e descarte o rascunho; a ficha salva deve permanecer intacta.

## 4. Confirmar que o editor protege rascunhos pendentes
1. Abra Cadastro de Letras e altere o tempo de uma frase, sem salvar.
2. Tente editar pela lista antiga de frases.
3. O aplicativo deve avisar que existe rascunho pendente e impedir que o caminho antigo o sobrescreva.
4. Salve ou descarte o draft e repita. Não deve haver perda silenciosa de metadados, texto ou tempos.

## 5. Cartões e projeção
1. Desmarque **Projeção automática**.
2. Clique no corpo de um cartão (não no botão Marcar) e confira a projeção no Lyravoxen e no Holyrics.
3. Use ↑/↓ e ←/→ para navegar; no modo manual os blocos devem ser projetados.
4. Enter deve projetar; Space deve marcar; Ctrl+↑/↓ deve reordenar.
5. Ative o automático e confira a volta à sincronização por tempo.

## 6. Pesquisa com a música tocando e Continuar daqui
1. Deixe a música tocar.
2. Abra a pesquisa de letras, sem pausar.
3. Pesquise e importe texto/tempos. O player não deve parar, buscar nem voltar ao início.
4. Selecione o cartão que corresponde à frase atual e use **Continuar daqui**.
5. Confirme que a frase recebe o segundo atual e que a sequência segue dali em diante.
6. Verifique a prioridade Brasil; a classificação PT-BR continua sendo heurística, não prova país de origem.

## 7. Linha do tempo e ajustes
1. Selecione um cartão já temporizado. O slider abaixo da prévia deve ir ao segundo salvo.
2. Arraste com o mouse; confira que a prévia mostra original → simulado e os tempos seguintes.
3. Teste ←/→ (0,1 s), Shift+←/→ (0,5 s), Page Up/Page Down (1 s).
4. **Cancelar prévia** não deve mudar o cartão nem o draft.
5. **Aplicar ajuste** deve alterar o rascunho, não gravar definitivamente.
6. Teste Desfazer e confirme que o rascunho volta ao estado anterior.
7. Salve e reabra; o tempo só deve permanecer alterado depois do botão **Salvar cadastro**.
8. Teste Acelerar 1% e Desacelerar 1% com pelo menos duas frases posteriores já marcadas. A velocidade do áudio deve permanecer igual.

## 8. Troca de fonte preservando o rascunho
1. Reproduza online uma música com cópia offline válida.
2. No Cadastro de Letras, altere um tempo ou metadado e **não salve** ainda.
3. Derrube a internet sem pausar a música.
4. Aguarde a troca automática para o MP3/WAV; confira o segundo aproximado e a frase projetada.
5. Confira que o texto, título/intérprete e alteração temporária do editor continuam no rascunho.
6. Restaure a internet sem parar o áudio local.
7. Quando o YouTube reassumir, confira se o mesmo draft ainda está presente.
8. Agora clique **Salvar cadastro**, feche/reabra e confira a persistência do que você decidiu manter.
9. Repita a transição sem rascunho para validar o fluxo normal.

## 9. Testar buffering/stream parado com a sonda HTTP ainda respondendo
1. Deixe a reprodução online em andamento com uma cópia offline correspondente válida.
2. Faça uma condição de rede lenta/instável que deixe o player em buffering, se possível.
3. O monitor observa estado 3 (buffering) por 7 segundos ou ausência de avanço de tempo por 12 segundos; deverá tentar a reserva offline.
4. Confira a retomada no segundo atual e letra correspondente.
5. O CI validou os limites lógicos desse monitor, mas o tempo e a resposta em uma rede real precisam ser confirmados no computador.

## 10. Retorno e retomada offline
1. Com o áudio local tocando, restaure a internet.
2. O YouTube deve ser preparado no segundo atual e assumir apenas após confirmar que está tocando.
3. Se a retomada online falhar, o arquivo local deve continuar.
4. Toque uma faixa offline até ~00:30, pause/feche, reabra e selecione a mesma música. Deve retomar perto do último ponto.
5. Selecione a cópia offline da mesma faixa enquanto o YouTube já toca; ela deve ser vinculada como reserva sem reiniciar o player.

## 11. Diagnóstico e Relatório
- Antes do failover, clique **Diagnóstico** e confirme a cópia correspondente SIM.
- Logo após qualquer falha, clique **Diagnóstico** e depois **Relatório**.
- Cole aqui o texto copiado e informe música, segundo aproximado e frase projetada.

## 12. Registro dos resultados
Para cada item, marque Passou/Falhou/Não testado e anote o que ocorreu. Não considere validado por build verde sem executar a apresentação real.
