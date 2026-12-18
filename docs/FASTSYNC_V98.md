# FastSync — laboratório de 17/12/2026

A janela V95 terminou. As três auditorias terminaram. O operador quer trabalhar em conjunto até solicitar uma nova automação. Somente nessa ocasião abrir a caixa de horários, se ainda faltarem data, início e fim. Usar America/Fortaleza. Nenhum agendamento recorrente foi criado.

## Evidências

- [V95](https://github.com/jabesguitar/Lyravoxen/actions/runs/50166652584) em 12 intervalos de dez minutos, 3.648 verificações controladas aprovadas. Pré-teste separado com 304. O executor esperou entre lotes.
- [V96](https://github.com/jabesguitar/Lyravoxen/actions/runs/50166950971) chamou V92 por engano. A ausência do relatório produziu só um aviso.
- [V97](https://github.com/jabesguitar/Lyravoxen/actions/runs/50192588571) corrigiu a chamada e exige o relatório completo. O par MEC do Hino Nacional apresentou 6/8 âncoras. Coral bruto 0/4, após subtração 1/4, instrumental 0 falsos acertos exatos. A quarta frase foi estimada entre 42,44 e 46,04 s. Sem validação temporal independente. O teste de áudio real é separado do executor controlado.
- V98 em laboratório local, comparação das mesmas 12 sementes com 320 casos por lote. O detector original aceitou 48 trechos truncados. A variante experimental exige suporte em pelo menos dois dos três segundos de verificação e reduziu os erros para 0/3.840. A variante ainda precisa ser testada em áudio real. O detector compartilhado original permanece intacto.
- Marco 5/9. Pendentes validação gospel com referência independente, reprodução na VM e projeção progressiva antecipada no aplicativo.

## Próxima janela autorizada

No diretório tools/jabesengine/candidates executar test_v98_window.py e gerar a definição com `python v98_window.py generate INICIO_ISO FIM_ISO` usando datas com deslocamento explícito. Revisar a duração e a disponibilidade gratuita antes de publicar a saída em .github/workflows/fastsync-request.yml na branch lab/kaggle-bootstrap-v1 perto do início (até 15 minutos antes). O push dispara a janela uma vez. Verificar o ID da execução e configurar auditorias separadamente. O gerador sozinho não agenda nem dispara nada.

A V98 divide até 24 horas em blocos sequenciais de até quatro horas. Cada lote inicia a cada dez minutos antes do fim exclusivo e soma 304 controles existentes e 16 casos acústicos sintéticos novos. O teste de oito horas usou relógio simulado e executou 15.360 verificações. Conferir todos os artefatos e atrasos no GitHub na primeira janela real. Ausências, atrasos além do intervalo e casos incompletos reprovam o bloco. O executor espera entre lotes. Não contabilizar esses casos como músicas, inferências ou avanço funcional.
