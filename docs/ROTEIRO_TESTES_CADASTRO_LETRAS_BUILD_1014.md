# Roteiro de testes — Lyravoxen Windows build #1014

Workflow: https://github.com/jabesguitar/Lyravoxen/actions/runs/46206127793
Código: dfb008b03aba57fd46ae7947cbfcfd676a2aba0e
Resultado: dois jobs SUCCESS.

Artefatos:
- Instalador Windows x64: 15288415291
- Windows x64 portátil: 15288380272
- Pacote Windows x64: 15288320460

O CI comprovou compilação e testes automatizados. Os testes com áudio, rede, WebView2, telefone e Holyrics reais continuam necessários.

## 1. Instalar
1. Baixe o instalador ou portátil na seção Artifacts do workflow #1014.
2. Feche versões anteriores antes de executar.
3. Escolha uma música YouTube que tenha cópia MP3/WAV correspondente na Biblioteca Offline.

## 2. Diálogo Sim / Não / Cancelar
1. Abra uma música com letra salva e altere um campo sem salvar.
2. Pesquise uma letra diferente e selecione um resultado que substituiria o rascunho.
3. Sim: o rascunho deve ser salvo primeiro e depois o resultado pesquisado carregado.
4. Não: o rascunho deve ser descartado, a letra encontrada não deve ser aplicada e a tela atual deve permanecer.
5. Cancelar: o rascunho atual deve permanecer intacto e nenhuma substituição deve ocorrer.

## 3. Cancelar edição
1. Altere texto, intérprete ou tempo de cartão.
2. Clique Cancelar edição.
3. Confirme a operação.
4. Verifique que a última versão salva foi restaurada, sem gravar o rascunho descartado.
5. Confirme que a música não parou nem voltou ao início e que a frase projetada corresponde ao segundo atual.
6. Repita e escolha Não na confirmação interna; a edição deve continuar aberta.

## 4. Modo Automático
1. Carregue uma música com cues completos: a letra deve acompanhar os tempos salvos.
2. Em outra música, mantenha texto-fonte preenchido, mas deixe frases sem tempo.
3. Ative Modo automático durante a reprodução ou antes de iniciá-la.
4. O reconhecimento local incremental deve começar sem reiniciar a música.
5. Se não houver texto algum, pesquise/importa ou cole a letra primeiro; em seguida ative o Automático.

## 5. Modo Manual e navegação
1. Desative o Automático ou clique Modo manual.
2. Clique no corpo de um cartão; o bloco deve ser projetado.
3. Teste Anterior/Próximo e as setas do teclado.
4. No último cartão, Próximo deve ir ao primeiro; no primeiro, Anterior deve ir ao último.
5. Confirme a projeção no Lyravoxen e no Holyrics.

## 6. Editor e salvamento
1. Recolha/expanda o texto-fonte; por padrão deve iniciar recolhido.
2. Confira os cartões em lista vertical e a leitura sequencial.
3. Ajuste tempos com a linha do tempo, mouse e teclado.
4. Cancelar prévia não altera o draft; Aplicar altera o draft; Salvar cadastro persiste; Cancelar edição descarta e restaura o último salvo.

## 7. Controle remoto — aba Letras
1. Abra Controle pelo celular e selecione Letras.
2. Confira a música atual, o estado e os cartões.
3. Toque num bloco e verifique a projeção.
4. Alterne Automático/Manual.
5. Use Anterior/Próximo até ultrapassar os dois extremos da lista.
6. Confirme a navegação e a projeção no computador.

## 8. Pedidos — Offline
1. No celular, abra Ao vivo e a lista de pedidos.
2. Toque Offline em um pedido sem cópia.
3. No PC, aceite eventual confirmação do Lyravoxen.
4. Confirme a cópia no local da biblioteca/pedidos recebidos e confira a validade.
5. Confirme que o celular mostra Offline e que não inicia download duplicado de item já válido.

## 9. YouTube → offline
1. Antes do teste, clique Diagnóstico e confirme Cópia offline correspondente: SIM.
2. Deixe a música tocar por 30–60 segundos e anote o segundo e a frase.
3. Desconecte a internet sem pausar.
4. O monitor consulta a cada segundo; buffering contínuo de 3s ou ausência de avanço por 5s deverá acionar o fallback. A abertura do arquivo local ainda pode levar tempo adicional.
5. Verifique que áudio e letra continuam aproximadamente no mesmo segundo.

## 10. Offline → YouTube
1. Com o áudio local tocando, restaure a internet.
2. Observe as tentativas com backoff de 2/4/8/12 segundos.
3. O player YouTube só deve assumir quando confirmar estado playing e posição a até 1,5s do áudio local.
4. Se a confirmação falhar, o áudio offline deve continuar.
5. Registre se o YouTube conseguiu voltar e quanto demorou.

## 11. Diagnóstico e Relatório
Antes de failover, execute Diagnóstico e confirme o backup.
Depois de qualquer falha, execute Diagnóstico e depois Relatório. Cole o conteúdo aqui junto com música, segundo e frase projetada.

## 12. Resultado
Para cada teste, marque Passou/Falhou/Não testado. Não marque troca de fonte como validada apenas pelo CI: é necessário reproduzir o cenário real.
