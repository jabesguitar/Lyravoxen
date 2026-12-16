# Protocolo de repertório e distribuição — 16/12/2026
Operador reafirma YouTube como fonte principal, louvores de artistas conhecidos e menos conhecidos dos anos 1980, 1990, 2000–2026 (incluir 2010, 2011, 2012 e lançamentos 2026). Priorizar playback sem voz, instrumental sem voz, playback com backing vocal e cantado de referência, covers e tons distintos. Não concentrar aceitação em A Balada da Cruz; mantém somente como controle técnico histórico. Não confundir ano da gravação, composição ou publicação digital. Pesquisa YouTube primeiro, novos IDs por rodada, validação efetiva de tipo de áudio quando disponível; título/descrição não provam ausência de voz. Não publicar áudio/letras. E150: preservar player oficial integrado, registrar recusa, não reclassificar como sucesso, continuar outras faixas e correções legítimas.
## 20 links da matriz
| Grupo | Título de referência | Tipo informado (não aferido acusticamente) | YouTube |
|---|---|---|---|
| 1980 | Shirley Carvalhaes — Santo Amor de Deus | álbum cantado, controle; não faixa isolada | https://www.youtube.com/watch?v=WH5sut5WASI |
| 1990 | De Coração Pra Coração | playback, cadastro anterior | https://www.youtube.com/watch?v=j0dCk_abyCA |
| 1990 | Cassiane — Para Sempre | playback, cadastro anterior | https://www.youtube.com/watch?v=jOOwj-Ki4-Q |
| 1990 | Cassiane — Com Muito Louvor | playback MK | https://www.youtube.com/watch?v=DnTc_3RiVJw |
| 1990 | Cassiane — Com Muito Louvor | cantado | https://www.youtube.com/watch?v=yk72I2Jpj78 |
| 2001 | Shirley Carvalhaes — Harpa Cristã | playback, cadastro anterior | https://www.youtube.com/watch?v=EVdvQ2Jzy0Q |
| 2000 | Lauriete — Deus dos Deuses | playback, cadastro anterior | https://www.youtube.com/watch?v=-Y9X27gUJQ0 |
| 2010 | Bruna Karla — Advogado Fiel, Louvorzão | cantado ao vivo | https://www.youtube.com/watch?v=z6uompwi3Zk |
| 2011 | Aline Barros — Ressuscita-me | cantado MK | https://www.youtube.com/watch?v=zBj-UZuNlxs |
| 2012 | Shirley Carvalhaes — O Tempo de Cantar Chegou | playback, upload 2020 | https://www.youtube.com/watch?v=jyA2D_cTJcY |
| Harpa | Plena Paz 3 | instrumental | https://www.youtube.com/watch?v=NSeFBGOv_X8 |
| Harpa | Campeões da Luz 305 | instrumental | https://www.youtube.com/watch?v=awD0R5YION8 |
| Harpa | O Rei Está Voltando 547 | instrumental, tom alegado -1 | https://www.youtube.com/watch?v=gbekbIG-f5A |
| Harpa | Santo Santo Santo | violino e piano, cover | https://www.youtube.com/watch?v=dzpfSm0Xr2E |
| Harpa | Grandioso És Tu 526 | instrumental | https://www.youtube.com/watch?v=a9fpLCYz_CI |
| 2021 | Cassiane — Não Abro Mão | descrito com backing vocal | https://www.youtube.com/watch?v=WCfYHVDS-Sk |
| 2021 | Cassiane — Não Abro Mão | descrito sem backing vocal | https://www.youtube.com/watch?v=bv-FEq5ggeY |
| 2024 | Isadora Pompeo — Bênçãos Que Não Têm Fim | playback | https://www.youtube.com/watch?v=wdFYr8oaC8U |
| 2026 | Julliany Souza e Nívea Soares — Jesus É o Centro | playback oficial publicado 02/12/2026 | https://www.youtube.com/watch?v=LaE3F51IYeo |
| 2026 | Julliany Souza e Nívea Soares — Jesus É o Centro | cantado ao vivo | https://www.youtube.com/watch?v=tICXq7wcZRo |

Fontes complementares: https://atomicpapers.com.br/index.php/videos/discografia-dos-anos-80/120 ; https://music.apple.com/us/album/asas-do-vento/1101972750 ; https://www.youtube.com/watch?v=y0Z7sMuODlg (Asas do Vento oficial, reserva anos 80); https://music.amazon.com/albums/B01E0ZOZBU (álbum playback 1988, ainda localizar faixa individual no YouTube). Os anos acima representam repertório/versões, não garantem data original exata; confirmar em nova pesquisa. Não afirmar 1980 playback sem link individual confirmado.
## Execução e arquitetura
Matriz run https://github.com/jabesguitar/Lyravoxen/actions/runs/49921964442 , commit 76c683f2c283fbf231e6d1ea6758e84c3c2d97e6, quatro Windows simultâneos confirmados. 20 links, cinco por VM. Primeiro envio 49921831405 falhou antes de iniciar jobs devido geração YAML duplicada por substituição de string; corrigido e conferido. Usa aplicativo candidato com apenas lista de telemetria opt-in alterada, player original inalterado, valida inventário; testes de relógio, não acurácia acústica. Não afirmar resolução E150.
Kaggle Linux: WPF não roda nativamente, motor/serviços independentes podem ser executados simultaneamente (processos, notebooks conforme quotas), CPU quatro núcleos e GPU dual T4 confirmados por benchmarks anteriores. Não afirmar múltiplas VMs Windows no Kaggle. Melhor arquitetura: quatro instâncias Windows de aplicação completa via GitHub + workers Linux para áudio e inferência (sem custo contratado). Docs oficiais https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview e https://www.kaggle.com/docs/notebooks. CPU/GPU sessões até 12h, TPU 9h conforme docs, disponibilidade e quota variáveis. TPU pendente. Nenhuma sessão Kaggle nova disparada nesta rodada. Última rota ritmo/harmonia 49920981902: três controles passaram, original 0/19 novas propostas; não repetir foco Balada da Cruz. Marco 5/9, nenhuma mudança de produção.
