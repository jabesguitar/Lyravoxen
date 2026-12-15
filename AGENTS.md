## Checkpoint #4110 e integração seletiva do Copilot 14M.4 — 15/12/2026
- #4110 terminal SUCCESS 7/7, SHA 23073cab2385cbdc8f3bcb53a384bf687afbedd3, run 49458016327. Artefatos: Lyravoxen-Principal-CI-Checkpoint 16842196305; Lyravoxen-Principal-Installer-Windows-x64 16841916014; Lyravoxen-Principal-Windows-x64 16841915896; Lyravoxen-Principal-Windows-x64-portable 16841716370. PCM/JSON integrados, sem prova acústica humana.
- Copilot PR #171 7f4dd2a99a44158489452c6afd5f1859423ef401 divergiu 1 ahead/3 behind da base; os dois arquivos de código/testes foram comparados integralmente com ancestral comum e estavam intactos na base atual. Portagem seletiva preserva PCM/JSON e documentação nova. Limites 512/4096 frames e cancelamento do matcher legado; três regressões; testes locais relatados pelo Copilot, CI integrado pendente. Não altera timeline, critérios de aceitação, Ajuda ou Remoto. PR #170 permanece separado.
- OpenCode concluiu auditoria e propôs gerador de manifesto, ponte JaCRC e documentação; orientado a entregar diffs como texto, sem alterações locais/privadas. Não confirmar atividade instantânea. Marco 5/9; três pares autorizados, anotações humanas, adjudicação e validação real continuam pendentes. Sem custos/agendas/áreas protegidas.

### Protocolo anti-erro — pré-voo de permissões (ordem do operador, 15/12/2026)
Antes de emitir comandos a agentes, conferir escopo, branch, efeitos e permissões reais. Usar operações mínimas e separadas por nível de autorização; não usar --prune, force ou limpeza ampla desnecessários. Não repetir operação negada, não declarar aprovação inexistente nem contornar proteções. Operações já permitidas seguem sem confirmação redundante; se houver aprovação técnica obrigatória, identificar a pendência e executar outra tarefa independente permitida. Agrupar somente aprovações compatíveis quando a plataforma permitir. Preservar dados privados, worktrees, áreas protegidas e limites gratuitos. Instruções de tarefa não equivalem a aprovação técnica. Referência: issue #168, comentário 7722778754.

## Checkpoint #4109 e lote acústico PCM/JSON — 15/12/2026
- #4109 terminal SUCCESS 7/7, SHA 1b8ebcf727693a937690a07a73b731dca0804630, run 49457041573. Logs Ubuntu 152244547953 e Windows 152244548089 confirmaram invariância pt-BR/en-US com tempos fracionários. Artefatos: Lyravoxen-Principal-Windows-x64-portable 16841865178; Lyravoxen-Principal-Installer-Windows-x64 16841576410; Lyravoxen-Principal-Windows-x64 16841460647; Lyravoxen-Principal-CI-Checkpoint 16841136534. Sem prova acústica humana.
- Lote combinado 0187b44ae5e30ac03061372d44b078ce3eedcf40: valida GUID PCM extensível e tamanho da extensão/bits; rejeita membros JSON duplicados nos dois consumidores de evidência. Seis paths de implementação/teste/documentação e quatro de continuidade; fixtures novas ainda pendentes no CI, sem alteração de cues, limiares, UI, Ajuda ou Remoto. Não reescreve evidências históricas.
- Copilot #170 f33c1bc permanece em revisão; sessão nova tentou fetch --prune novamente após negação; preservar aprovações e usar fetch específico sem prune. Não repetir operação negada. OpenCode não confirmado em execução atual. Marco 5/9, corpus humano autorizado e avaliação real pendentes. Sem custos, agendamentos ou alterações protegidas.

## Checkpoint #4108 e identidade acústica invariante — 15/12/2026
- #4108 terminal SUCCESS 7/7, SHA dcc9e2c86c7c00caf92fce99eeb60290279a31a7, run 49455715085. Artefatos: Lyravoxen-Principal-CI-Checkpoint 16841495162; Lyravoxen-Principal-Installer-Windows-x64 16840253083; Lyravoxen-Principal-Windows-x64-portable 16839969430; Lyravoxen-Principal-Windows-x64 16839719716. Sem prova acústica humana.
- Candidato a45292f53bc0598049ebc7c5c408c260b9870253: corrige formatação de tempos fracionários na identidade dos eventos acústicos por FormattableString.Invariant. Teste pt-BR/en-US exige mesmos IDs, JSON e hash com tempos fracionários. Sem alteração de critérios, cues, layout, Ajuda ou Remoto; artefatos antigos não reescritos. Revisão estática efetuada; .NET ausente no executor ChatGPT, teste novo pendente CI.
- Copilot #170 publicou f33c1bc, revisão 7722552915 solicita impedir exclusão de arquivo substituído após reinício e proteger referências equivalentes por caminho. Manter draft, sem duplicação. OpenCode local identificado no clone Antigravity; não confirmar atividade atual nem expor dados privados. Marco 5/9; pares humanos autorizados e anotações/avaliação real continuam bloqueios. Sem gastos, agendamentos ou áreas protegidas.

## Checkpoint #4107 e integridade do manifesto WhisperX — 15/12/2026
- #4107 terminal SUCCESS 7/7, SHA 8a19a18ae9e188763464d5cee36bd00e4b410e29, run 49454206979. Artefatos: Lyravoxen-Principal-Windows-x64-portable 16840270908; Lyravoxen-Principal-Windows-x64 16840066357; Lyravoxen-Principal-Installer-Windows-x64 16840036747; Lyravoxen-Principal-CI-Checkpoint 16838498883. Proteção do intake aprovada no CI, não comprova canto humano.
- Candidato 3d7ed0eaa1dfc0e56849b3278fd0bce32fa2608d: rejeita destino de manifesto dentro do cache WhisperX antes de carregar modelo ou criar diretórios; preserva atualização de manifesto externo exigida pelo PowerShell/app. Dois testes direcionados incluídos e documentação. Diff revisado; testes novos ainda NÃO executados localmente, CI pendente. A proteção é de contenção por caminho resolvido, não garantia contra hardlinks ou mutações concorrentes. Nenhuma mudança de UI, Ajuda, Remoto ou contrato do app neste lote de diagnóstico.
- OpenCode instalado, captura mostrou 4 chamadas Shell e execução ativa; diretório exibido jabes/modo Build não confirma isolamento. Repositório público, orientar pesquisa isolada sem dados locais privados; agente não confirmado ativo neste instante. Copilot PR #170 segue draft, último SHA 3c2e78d, sem integrar. Marco 5/9; corpus autorizado, anotações humanas e avaliação real permanecem bloqueios. Sem custos, agendas ou escopos protegidos.

## Checkpoint #4106 e candidato de integridade do corpus — 15/12/2026
- #4106 terminal SUCCESS 7/7, SHA 8d6c082b0ab8859226c9925eb2c8ec53b17cbc02, run 49451499408. FlaUI 152228593706: Whisper NoAVX/PT, PCM sintético 4 âncoras, max_error_ms=0, sem promoção de timeline, WPF PASS. Artefatos ativos: instalador 16838451381, portátil 16838208201, x64 16839105605, checkpoint 16838745913.
- Candidato bb3c550d37581febc5e013a6c28b18ccab185d61: CLI de intake cria relatório exclusivamente com open('x'), sem substituir entradas privadas ou relatórios anteriores. Dois testes novos, documentação e pré-voo. Teste local isolado da primitiva aprovou criação e cinco colisões/aliases (arquivo, hardlink, symlink, symlink pendente, relatório); suíte completa ainda pendente no CI. Sem alteração de critérios acústicos, interface, Ajuda ou contrato remoto neste lote exclusivamente CLI.
- Copilot #170 permanece isolado; operador rejeitou staging que poderia incluir alterações não autorizadas da Bíblia. Não duplicar nem integrar. Proatividade: OpenCode Desktop em instalação pelo operador, não confirmar agente ativo sem evidência; demais ferramentas em avaliação. Marco 5/9, corpus humano autorizado e avaliação real pendentes. Sem custos, novos agendamentos, main/Equipe/Android/APK/DeX.

## Checkpoint #4105 e proteção contra sonda obsoleta — 14/12/2026
- #4105 terminal SUCCESS, SHA 56970593e8a477a6f5cc97e516310f02990e7b72, run 49450513219; todos os sete jobs aprovados, incluindo continuity_guard, build e FlaUI. Artefatos ativos: instalador 16838111655, portátil 16838256311, x64 16838246329, checkpoint 16837679700. Corrigida falha de pré-voo #4104; não prova canto humano.
- Integração candidata c979de5066909bf82c3a9e3d12a36e63da22a768: captura identidade e sessão antes de sondas assíncronas e revalida antes de efetivar troca offline; após pauseVideo descarta transição antiga se faixa/sessão mudou. Ajuda e verificações estruturais incluídas. Diff revisado; testes desta alteração ainda pendentes CI; interleaving WPF físico não comprovado. Remoto preservado.
- Copilot #170 continua draft, SHA 7e596d052cc41af534aaf44414e7c4724a7240c4; operador mostrou execução de TimelineTests e alterações ainda locais do agente. Aguardar publicação para revisão, não duplicar. Codex sem candidato confirmado; Antigravity cota esgotada. Marco 5/9. Sem custos adicionais ou escopos protegidos. Próxima ação: validar CI novo, revisar PR #170 quando SHA mudar, atacar bloqueio de corpus acústico real autorizado.

## Checkpoint #4104 e correção de pré-voo — 14/12/2026
- #4104 terminal FAILURE SHA 784ba12f0ca1c80009b835ce822a4f12666a62f2, run 49449852075. Jobs Windows/Ubuntu sync e remoto PASS; cloud-worker-tests 152220315418 falhou na etapa Check project continuity protocol com "preflight: missing, invalid or protected planned paths". Build/FlaUI skipped. Último verde #4103 SHA 3316125db8325b369082f94a3eaf12e9ba836344, instalador 16834253138. Não promover #4104.
- Causa confirmada por leitura de tests/continuity_guard.py e record: regex de proteção rejeitou docs/REGISTRO_EQUIPE_ENGENHARIA_2026-12-14.md pelo segmento EQUIPE no nome. Documento de colaboração, não a área protegida, já publicado no SHA falho. Não editar esse arquivo nem relaxar regex. Record novo descreve apenas o diff corretivo sobre #4104; histórico de identidade de gravação preservado. Guard agora informa caminhos rejeitados com repr e limite, adiciona casos negativos de colisão e tipo inválido. Revisão estática realizada; suíte completa Python no checkout e CI ainda não executadas para novo SHA. Antes de publicar, conferir nomes com mesma regra; não voltar a criar nomes com segmentos protegidos. 
- Copilot PR #170 continua draft; revisão solicitada, aguardar novo SHA e verificar. Antigravity cota esgotada, Codex sem entrega confirmada. Marco 5/9 sem falsa promoção. Sem despesas ou mudanças em escopos protegidos.

## Checkpoint #4103 e equipe colaborativa — 14/12/2026
- #4103 terminal SUCCESS, SHA 3316125db8325b369082f94a3eaf12e9ba836344, run 49444038632; instalador 16834253138, portátil 16834223748, x64 16834604416, checkpoint 16834659784, todos ativos. Jobs de testes Windows/Ubuntu, build, FlaUI, remoto e checkpoint aprovados; não prova canto humano.
- Candidato 924279e9859f4b44051fa5208333eb8e08ba17d4: impede associação automática e gravação cruzada quando IDs explícitos de YouTube divergem, preserva fallback único sem ID; quatro regressões e Ajuda, Remoto usa lógica compartilhada. Diff revisado, testes C# do candidato ainda pendentes do CI. Integração somente fast-forward com lease da base verde.
- Memória permanente dos colaboradores, limites e divisão de trabalho: docs/REGISTRO_EQUIPE_ENGENHARIA_2026-12-14.md. Copilot PR #170 draft, commit 7e596d052cc41af534aaf44414e7c4724a7240c4, candidato de persistência de Pedidos recebido e revisado; comentário de revisão 7721546004, pendências de tratamento de falhas nos call sites e regressões. Não mergear automaticamente. Antigravity instalado e repo local clonado, Starter Quota esgotada até 21/12/2026 23h30:32 conforme tela do operador. Codex Cloud recebeu instrução preparada; execução/entrega ainda não confirmada. Não afirmar onze agentes ativos sem evidência. ChatGPT integrador único, GitHub fonte de verdade, Actions validação. Nenhuma compra, credencial publicada, tarefa Railway paga ou alteração main/Equipe/Android/APK/DeX. Marco 5/9 permanece.

## Checkpoint #4102 e persistência transacional — 14/12/2026
- #4102 terminal SUCCESS, SHA ec6c42ea0d3cf4e5d02c68cae8608a2808a31425, run 49442754955, todos os jobs aprovados. Solution Scout 19 testes reais passaram em job 152196086071, incluindo falso verde e FinalizeArtifact. Artefatos: instalador 16835265907, portátil 16834557059, x64 16834852506, checkpoint 16834387577. Sem prova de canto real.
- Próximo lote: corrige falsa confirmação de salvamento do ponto de reprodução. Antes, posição de objeto compartilhado era alterada antes de SaveLibrary e erro ainda avançava throttle; agora transação restaura posições antigas em falha/exceção, só atualiza snapshot separado após sucesso, novo throttle isolado por referência, reinício em zero preservado. Mantém critérios de associação existentes. Ajuda atualizada; Remoto mantém mesmos controles e usa método corrigido. Não muda cues, motor, player ou layout. Oito casos C# de regressão e verificações de integração adicionados; NÃO EXECUTADOS localmente (sem .NET/checkout), CI pendente. Proatividade: continuar tarefas independentes durante CI, não disparar builds vazios. Marco 5/9, corpus humano e aceite físico pendentes.

## Checkpoint #4101 e anti-erro aplicado ao solucionador — 14/12/2026
- #4101 terminal SUCCESS, SHA 34a4385af2e776d32450896f2b6b4efb39361193, run 49440695941, todos os jobs aprovados. FlaUI 152191367922: Whisper NoAVX/PT, PCM sintético publicado 4 âncoras erro 0 ms, WPF PASS. Artefatos ativos: instalador 16834010535, portátil 16833750842, x64 16834270045, checkpoint 16833890822. Não prova canto humano.
- Anti-erro aplicado ao código real do Solution Scout: upstream completed com skipped/neutral/conclusão ausente não pode ser verde; action_required/startup_failure/stale são falha; classificação distinta para falha FinalizeArtifact/CreateArtifact observada na #4056; erro de compilação concreto mantém prioridade. Regressões adicionadas ao CI existente, sem alterar workflow. Diagnóstico independente em Python isolado: reproduz falso verde anterior e verifica 12 cenários de estados; download do checkout falhou DNS raw.githubusercontent.com, não foi executada suíte completa local. CI pendente para a nova integração; não afirmar aceite.
- Proatividade: recuperar auditoria Railway fdc98134-6453-409e-8fc1-5a2d065cfba7 sem despertar VM e sem custo. Corrigir lacuna ainda presente no código atual, não repetir correções antigas. Manter máximo de ações úteis por rodada, recibos na issue #168, nenhuma contagem artificial. Agendamento existente continua limitado a uma vez por hora; 23h30 fechamento. Marco funcional 5/9, dependências corpus humano, trust e testes físicos preservadas. Sem mudanças de produto/UI/Remoto, gastos, novos agentes pagos, main/Equipe/Android/APK/DeX ou workflow.

## Checkpoint #4100 e incidente de produtividade da automação — 14/12/2026
- #4100 SUCCESS terminal, produto 391d06300ef9412d1342e383f63633d142af480e, run 49414434859; instalador 16819906652, portátil 16817734982, x64 16817854729, checkpoint 16819458063, não expirados. Detecção estática CS1597 passou no fluxo; não é prova de canto real.
- Auditoria ChatGPT às 22h41: rodadas 20h30, 21h30, 22h30 registradas como completed, durações aproximadas 18, 13 e 19 segundos. Último resultado admitiu nenhum commit, novo teste ou registro na issue #168. HEAD sem avanço desde antes das 20h30. Causa interna do agendador desconhecida; falha observada de produtividade, não ausência de disparo. V4 salvo no agendador, próximo horário 23h30 só fechamento; exige recibos início/fim e classificação explícita de entrega, bloqueio ou improdutividade. Não garante execução. 
- Ação de recuperação real: proteger retomada online contra corrida durante awaits da inicialização WebView e escrita do HTML. Identidade da gravação e sessão rechecadas, arquivo temporário exclusivo e troca apenas após validação, callback de timeout antigo não interfere com sessão nova. Ajuda atualizada; Remoto sem alteração de protocolo ou controles (status existente continua válido). Regressões estáticas adicionadas, execução C#/WPF ainda pendente no CI. Sem alteração de limiares ou promoção de cue.
- Prioridade 6/9: corpus autorizado PT-BR, anotações, trust e execução real. Sem despesas, main/Equipe/Android/APK/DeX ou novos workflows. Não inventar progresso.

## Checkpoint #4099 e protocolo de urgência V3 — 14/12/2026
- #4099 terminal SUCCESS: produto 14aaeb298bbf9c2a9e627d65df45a6b145588b32, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49412552733; FlaUI 152094966205: NoAVX português, PCM sintético publicado 4 âncoras / 0 ms e WPF PASS. Artefatos ativos: instalador 16818148651, portátil 16817863775, x64 16818777816, checkpoint 16818788414. Não é prova de canto real.
- Operador autorizou engenharia noturna ChatGPT das 20h30 às 23h30 America/Maceio, 14/12/2026, uma rodada por hora, fechamento às 23h30. Tarefa confirmada habilitada; não é workflow GitHub. Sem novas agendas, despesas ou agentes pagos. Retomar da fonte GitHub mesmo em nova conversa.
- Auditoria de falhas reais e protocolo anti-erro V3 permanente: docs/PROTOCOLO_ANTI_ERRO_NOTURNO_2026-12-14.md. Prioridade urgência: progresso funcional 5/9→6/9→7/9→8/9→9/9, não quantidade de builds. Verificar logs exatos, testes locais possíveis, diff/lease, preservação da Ajuda/Remoto, sem ciclos redundantes. 
- Novo detector estático de CS1597 em tests/csharp_lint.py, reproduz declaração exata da falha #4090 e oito fixtures. Sonda local Python de expressão regular passou 8/8; lint completo e compilação .NET não executados localmente, dependem de CI. Não altera produto nem workflows. Marco 5/9 permanece; corpus PT-BR, anotações, trust e testes reais ainda faltam.

## Checkpoint terminal #4098 e recuperação de agente — 14/12/2026
- #4098 SUCCESS, run 49409904459, produto 4d7255643a193be126db1f6e5e67026b686ced40, todos os jobs verdes; FlaUI 152085271739 confirma NoAVX português, PCM sintético 4 âncoras max_error_ms=0.0 e WPF. Artefatos ativos: instalador 16816559495, portátil 16817194315, x64 16817029287, checkpoint 16816784265. Sem prova física/acústica de canto; runner pausado ainda não compilado.
- Recuperado diff real de task Railway 1098fda9-89bf-4d8c-a35e-d093be595074 (13/12) em resultado arquivado, sem acordar VM. Quatro blobs de base idênticos; patch aplicado com contexto e revisado. Candidato 9820dd96d6b7f3f59b8267f6ad161a93f6c4d8fe, dois commits sem divergência: Qwen3 forced alignment opcional, oito arquivos exatos e versão upstream Apache-2.0 verificada, validação estrita de tempos e manifestos, sem instalação de modelo. API C# não chama timestamps e nenhum cue/projeção alterado; Ajuda e Remoto do produto preservados, sem anunciar função indisponível.
- Verificação independente no executor: blobs correspondem ao GitHub; após restaurar fixture bootstrap ausente, 18 testes com mocks OK, schema JSON válido, py_compile exit 0. Nenhuma inferência real, alinhador upstream speech-only; não prova canto PT-BR. CI será nova execução de integração, não build vazio. Evidência docs/QWEN3_ALIGNER_AGENTE_RECUPERADO_4098.md.
- Railway trial conectado, quota US$5 atingida; automações desativadas, sem novos agentes/cobrança. Rotas alternativas gratuitas em docs/ROTA_AGENTES_SEM_CUSTO_2026-12-14.md. Reutilizar resultados reais de agentes já concluídos antes de iniciar novos. Não pedir token ao operador. Gmail rascunho não enviado. 
- Marco funcional 5/9. Prioridade 6/9 corpus PT-BR autorizado, anotações, adjudicação, runtime e execução reais. Sem main/Equipe/Android/APK/DeX, custos ou agenda.

## Checkpoint terminal #4097 — 14/12/2026
- SUCCESS confirmado no run 49407407342 / produto 2493b3e19bd427b47e21caa365514e24e10e2472, todos os jobs concluídos. FlaUI 152077298140: PASS Whisper NoAVX e português nativo; PASS published PCM sintético → extrator Windows real → DTW → 4 âncoras não assinadas, max_error_ms=0.0, sem promoção de timeline; WPF iniciou. Artefatos não expirados: instalador 16817096973, portátil 16816097134, x64 16815244589, checkpoint 16815654765. Não é prova de canto humano ou teste físico.
- Candidato 22d779c1db5a6e80a5ba647acc94773b6ad8b351, dois commits sobre base verde sem divergência, integra bloqueio do relógio online durante retomada, status no remoto e Ajuda, e classificação diagnóstica do runner (exit 5 para medição insuficiente). Revisão textual feita; CI e compilação do runner ainda pendentes. Nenhuma autorização para alterar workflow pausado do runner.
- Operador autorizou Railway, exclusivamente alternativas sem custo. Conector Railway funcional, projeto Lyravoxen Night Engineering encontrado. Limite de agentes US$ 5 atingido, uso de agentes US$ 5,01, conta trial; Railway confirma que não há faturamento em plano pago nesta conta. Duas automações existentes desativadas. Execuções anteriores falharam com HTTP 402 e falta de escrita GitHub. Não aumentar limites, ativar automações ou iniciar novas tarefas pagas. Não divulgar credenciais. Agente externo não despachado nesta sessão.
- GitHub público e runners padrão gratuitos conforme documentação oficial. Antigravity Individual gratuito com cota semanal é alternativa a verificar na conta/app; Aider + modelo local sem chamada paga é alternativa dependente de hardware. Não confundir instalação com execução real. Detalhes e três tarefas independentes em docs/ROTA_AGENTES_SEM_CUSTO_2026-12-14.md.
- Gmail conectado: rascunho acadêmico para fonUFAL criado, não enviado; sem contratação. A dependência de corpus/consentimento/anotação permanece.
- Marco funcional 5/9; preparar 6/9 sem inventar evidência. Sem main/Equipe/Android/APK/DeX, despesas ou agendamentos.

## Protocolo de aceleração orientado à entrega — 14/12/2026
- Comunicação ao operador: somente marcos funcionais 5/9 → 6/9 → 7/9 → 8/9 → 9/9 como progresso; CI/commits ficam no registro técnico. Não exigir prova de urgência nem repetir perguntas já respondidas.
- Caminho crítico: 6/9 três pares humanos PT-BR autorizados, anotações independentes/adjudicação e execução acústica real; 7/9 calibração e holdout mensurado, sem vazamento; 8/9 benchmark físico i5/Xeon; 9/9 aceite Principal/Holyrics, incluindo Pedidos→Próxima→Ao Vivo, seek/restart/trocas e projeção com antecipação de 1 s. Manter critérios históricos.
- Durante CI, trabalhar no bloqueio funcional prioritário. Agrupar correções relacionadas; não emitir build vazio, nem cancelar execução saudável. Um escritor na Principal com lease; candidatos isolados, integração somente após base verde e revisão. Para cada dependência externa registrar responsável, ação, evidência exigida e estado. Ao falhar duas vezes pelo mesmo motivo, investigar causa e mudar abordagem, nunca baixar limiar.
- Agentes: consultar capacidade e conexão real antes de delegar; cada tarefa independente recebe SHA de base, objetivo, escopo, critérios de saída, teste reproduzível e diff recuperável. Exigir identificador real de execução e resultado; auditor não escreve. Não simular agentes nem iniciar cobranças/agendamentos. Railway existe em registro histórico, mas plugin não conectado nesta sessão; recuperar acesso para verificar tarefas existentes, sem criar duplicatas.
- Corpus: priorizar aquisição em paralelo com engenharia; pesquisar fontes novas por licença e idioma, preservar YouTube como plataforma principal, mas separar reprodução online de prova acústica. MUSDB18/MedleyDB não confirmam três pares PT-BR com todos os direitos; OnAir CC BY-SA 4.0 merece triagem de idioma/letra/consentimento, ainda não elegível (https://github.com/sevagh/OnAir-Music-Dataset). Não baixar/reutilizar sem verificar autorização aplicável. Gmail não conectado; contato acadêmico/produção já rascunhado em docs/PACOTE_CONTATO_CORPUS_PTBR_MARCO_6_DE_9_2026-12-13.md; envio depende de conexão/autorização, não foi realizado.
- Correção independente no BenchmarkRunner: código 5 para medição não comparável, preserva relatórios; lote holdout não contabiliza como concluída. Self-test negativo acrescentado, C# não executado. Publicação do runner segue pausada; não alterar workflow sem autorização. Candidato inclui proteção do relógio de retomada online 633aa73c, ainda sem CI; base Principal 2493b3e (#4097 em andamento na última leitura). Sem alteração de main/Equipe/Android/DeX, gastos ou agendamentos. Marco permanece 5/9.

## Continuidade 14/12/2026 — #4096 falhou no teste acústico publicado; correção de fronteira PCM
- #4096 (49404801232), produto ecb17d20c5e473cc6a7d92825afd4948c9775edd, terminal FAILURE: 6/7 jobs aprovados; build/empacotamento, Sync Windows/Linux, Cloud Worker, Playwright e checkpoint verdes. FlaUI 152067419660: Whisper NoAVX passou; PublishedAcousticSmoke falhou antes de abrir WPF, reason=segment_alignment_abstained. Artefatos deste build existem, mas não são recomendados: installer 16814054714, portátil 16815747139, x64 16814069490, checkpoint 16814799979. Último verde #4095.
- Causa provável reproduzida numericamente: início da janela calculado por end - 4096/24000 retorna 1.9999999999999998 em vez de 2.0. A seleção por sobreposição inclui indevidamente a primeira janela do segundo segmento no primeiro, comprometendo a janela/ordem de playback. Corrigir início pelo índice inteiro de amostras antes da divisão, sem afrouxar score, margem, janela, rejeição de silêncio ou exigência de quatro âncoras. Smoke agora verifica fronteiras exatas e exibe diagnósticos individuais. CI Windows ainda necessário para confirmar causa e resultado; Python confirmou aritmética e similaridade aproximada, não execução C#.
- Não promover 5/9 nem afirmar prova humana. Preservar repertório, identidade YouTube, Ajuda/Remoto (sem alteração de interface ou contrato externo neste lote), sem main/Equipe/Android/DeX, gastos, workflows ou agendamentos. Próximo: conferir novo CI e, se verde, avançar para corpus humano autorizado.

## Continuidade 14/12/2026 — #4095 aprovado / próximo lote
- #4095 (49403287834), commit ac440431dd231409c0cc95ee11075b743b40ea88, terminou success. Artefatos: instalador 16815551197, portátil 16815706221, Windows x64 16814991581, checkpoint 16814417164.
- Controle remoto Playwright: 170 aprovados; bridge JS com API simulada aprovado. Coorte externa: 8/8 erro 150, inclusive controle oficial M7lc1UVf-VE; zero reprodução comprovada. Não atribuir isso automaticamente a indisponibilidade no PC do operador, nem repetir sondagem como se fosse evidência acústica.
- Novo lote: smoke do DLL publicado com WAV sintético +3 semitons e silêncio inicial; exige âncoras independentes e não promove timeline. Validação Python auxiliar não equivale a execução C#. Relógio/estado do iframe agora exige identidade efetiva via getVideoUrl; bloqueia divergência e protege retomadas assíncronas. CI pendente.
- Repertório: 23 vídeos e 2 playlists originais, mais 7 candidatos musicais independentes e 1 controle; 5/9 permanece até prova acústica humana autorizada. YouTube continua prioridade; não alterar main/Equipe/Android/DeX, não contratar serviços ou inventar agentes.

## 14/12/2026 — #4094 verde; YouTube como plataforma prioritária e correção de sessões
#4094 terminal SUCCESS, produto 6ad7c4749b7bced267864167ccca753525ee0fcb, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49400552892; installer 16813451575, portable 16814330371, x64 16814350368, checkpoint 16813596302. Windows/Linux validaram correções C# de janela e silêncio. Diagnóstico externo job 152048879777: 23 links, zero reprodução comprovada, 10 erro 150 e 13 playback não confirmado (ver log), zero verificação visual/acústica. Operador prevê ~90% de uso YouTube; manter integração oficial como prioridade. Preservar os 23 links + duas playlists no manifesto original. Novo manifesto de avaliação independente: sete vídeos musicais em cinco grupos de composição (Há Uma Saída, Imagine, Harpa 526, Deus dos Deuses, O Escudo) e controle de infraestrutura M7lc1UVf-VE da documentação oficial. Não chamar isso holdout acústico: direitos/visual e gravação não confirmados; não usar para ajustar limiares. Sonda externa agora usa coorte nova por padrão no CI para evitar repetir 23 bloqueios; manifesto anterior testável pela CLI. Código 101/150 e autoplay são distintos, nenhum contorno de restrições. Candidato 3d7abdc87ec0cdde9346eb6064b22abd0d301104: ponte JS terminaliza sessão após erro, impede eventos tardios e reporta autoplay bloqueado; desktop invalida sessão, fecha documento online na transição local (inclusive retorno online falho), não sobrescreve falha ao voltar do await de histórico, mantém próxima offline indisponível e remoto reconhece seleção offline. Ajuda atualizada. JS real extraído e executado com API fake no executor: 6 verificações passaram, sem prova de mídia. Novo teste Node integrado ao job existente; C# pendente. Mantidos critérios, main/Equipe/Android, gastos, workflows e agendamentos intactos. 5/9 até prova humana autorizada.

## 14/12/2026 — #4093 verde; stress gospel e duas correções acústicas
#4093 SUCCESS, produto c451db66ece5f39c23f36e959dd84be88d5f70e7, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49399109797; installer 16811849703, portable 16812204188, x64 16812378090, checkpoint 16812068757. Playwright 170 ok; todos 12 players oficiais retornaram erro 150 (incorporação não permitida), zero reprodução e prova visual/acústica. Não confundir CI verde com canto real. Operador forneceu mais 11 vídeos únicos, dois repetidos deduplicados e 2 playlists: 23 vídeos + 2 playlists, com metadados declarados de transposição (-1/-2/-3/-4), covers violino/piano e gravações antigas; direitos e letras na tela não verificados. Integrado candidato 3e74ebe3e05456bed17d35163f8523e24a61af8f: restringe início da DP à janela ANTES de otimizar, evita descartar ocorrência válida; silêncio isolado fora da ocorrência não rejeita a faixa inteira, mas não permite caminho atravessar lacuna; referência e alvo totalmente silenciosos rejeitados. Mantém proteção de projeção. Regressões C# -4..+4 semitons, janela, silêncio, ainda pendentes CI. Modelo reduzido Python executado (9/9 shifts, silêncio introdutório score 1, silêncio interno .875, janela restrita .875). Experimento separado PCM sintético original, timbre/vibrato e andamento diferentes: 9/9 transposições, P95 15,3–16,5 ms em 11 fronteiras, negativo custo .4834 vs .0064–.0097; resolução 32 ms, não são letras ou voz humana; script tools/whisperx-aligner/gospel_stress_pcm.py. Ver docs/STRESS_GOSPEL_TRANSPOSE_COVERS_2026-12-14.md. Sem agente externo despachável neste ambiente, usar CI e execução independente sem simular; Copilot cloud exige plano elegível e não contratar. Sem main/Equipe/Android, novos workflows ou agendamentos. Marco 5/9 até áudio humano PT-BR autorizado e validação. Próxima ação confirmar CI e medir motor completo em arquivos autorizados, não repetir probes vazios como prova acústica.

## 14/12/2026 — #4092 verde; repertório gospel do operador no laboratório virtual
#4092 terminal SUCCESS, produto d450b8a9fe254b0af506f50fe4d54d7627351dd7, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49396493740. Installer 16813060197, portable 16812845520, x64 16812007006, checkpoint 16810139105. Operador forneceu 12 links (3 pares voz/playback, álbum Poemas, Faraó ou Deus, Harpa 570/3/305/304) e pede verificar letras na tela antes da prova acústica. Manifesto tests/js/gospel_repertoire.json, sonda oficial IFrame com relógio e identidade em Chromium no job Playwright existente; rede/player externo bloqueado não vira sucesso nem falha do produto, cada caso registra estado. Nenhum download, OCR, captura de áudio ou promoção. Capturas opcionais para revisão visual local, não anexadas automaticamente. Hino 304 associado a karaokê pelo autor da página https://www.joanir.com/2019/10/harpa-crista-304.html; não verificado por frames. Todos os casos mantêm visual e direitos unverified. TimelineTests usa os três pares reais de IDs com cues sintéticos para provar que não se copiam tempos aprovados entre gravações. Álbum precisa de identidade por segmento antes de mapear letras, não validar por VideoId sozinho. Executor local sem DNS YouTube nem Chromium; novo CI necessário. Nenhum resultado de reprodução ou sincronismo real alegado. 5/9 permanece; sem main/Equipe/Android, alteração de workflow, despesas ou agendamentos.

## 14/12/2026 — proatividade aplicada: laboratório gospel e transição confirmada
Base verde #4091 (72135504090f2c32c380e574541523222a41dec1, checkpoint documental; produto 81f147b8f2f193cfb74130af3bdfe2c03077e98f). Operador reforça autonomia para localizar repertório, testar em VM, corrigir todos os bloqueios e coordenar tecnologias sem depender de pesquisa manual dele. Integrados sete arquivos do candidato b5b002c0b0d4680b4e4a333ec50b2d1258db747b, revisados sem sobreposição com checkpoint: preservar seleção nova, rollback da confirmação, invalidar prévias antigas, consumir próxima somente quando player está Playing ou áudio local MediaOpened, inclusive fallback; Ajuda/Remoto e lint atualizados. CI integral pendente. Laboratório ceee6a1265777da65e715742243490fdfb8e8100 integrado como ferramenta de diagnóstico separada, sem modificar motor de produção ou workflow: teste Linux executado e aprovado (1 unittest, caminho positivo e 5 rejeições); dois WAV sintéticos, +3 semitons, 5 fronteiras, mediana 24 ms e P95 29,6 ms em ambos métodos, sem ganho de ataques neste cenário; resolução 64 ms. Não prova canto humano. Repertório Harpa 39/545, Raridade e A Casa É Sua; WorshipCommons dois pares em português identificados com permissão não lucrativa, direitos de desenvolvimento e PT-BR ainda não confirmados. Detalhes docs/LABORATORIO_PARES_GOSPEL_2026-12-14.md. DNS externo indisponível no executor local; não houve download de música nem prova acústica humana. Sem ferramenta de acesso Tor ou executor de subagentes independente, não simular. Usar pesquisa pública, CI Windows/Linux, FlaUI e Playwright; não contornar acesso/licença, não alterar main/Equipe/Android/workflows nem criar agendamentos ou gastos. Marco 5/9; prioridade uma música real autorizada e depois três pares PT-BR, anotação independente, holdout e validação. Próximo: confirmar CI deste lote e avaliar arquivos autorizados com benchmark, sem promover automaticamente.

## 14/12/2026 — #4091 verde; prioridade acústica 6/9 e evidência experimental
#4091 terminal SUCCESS, produto 81f147b8f2f193cfb74130af3bdfe2c03077e98f, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49393242768. Artefatos disponíveis: installer 16808094655, portable 16811040564, x64 16810616614, checkpoint 16809799416. Operador exige destravar o motor real, não acumular compilações. Auditoria: consenso é diagnóstico, produtor acústico não assina, mapper exige evidência e não promove; faltam execução vertical real, corpus PT-BR autorizado, calibração e teste físico. Candidato acústico 6ed4f9a272f837ea134730bfb93c4f2a1e0ee3af, branch candidate/acoustic-baseline-gate6-4091, experimento local com áudio sintético e DTW: chroma P95 53 ms, chroma+ataques 7 ms, 11 fronteiras, +3 semitons e andamento variável; controle negativo custo maior, sem confiança calibrada. Não é canto nem prova de produção. Pesquisa Sync Toolbox, LyricsAlignment-Multilingual, MPB Corpus e CoversBR (dados NC). Ver docs/DESTRAVAR_GATE6_BASELINE_ACUSTICO_2026-12-14.md no candidato. DNS de áudio externo e .NET local indisponíveis. Próximo: comparar baseline/nativo em uma música real autorizada, depois três pares com anotação/holdout; manter integração Pedidos/Próxima/Ao Vivo, Ajuda/Remoto e critérios. Candidato de transição b5b002c0b0d4680b4e4a333ec50b2d1258db747b permanece isolado, revisar antes de integrar; não desviar prioridade para builds vazios. Marco 5/9, sem nova prova física. Sem main/Equipe/Android/gastos/agendamentos.

## 14/12/2026 — #4090: contrato offline aprovado; corrigir sintaxe de PendingLyricsArchive
#4090 terminal FAILURE, produto b88c4b5e5c5f5bdd22d5246638a2ea7cc41867d7, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49392251301. Cloud Worker (incluindo ai_layout_parity), Sync Windows/Ubuntu, Playwright e checkpoint SUCCESS; build falhou na etapa Build, CS1597 LibraryFolder.cs L48, ponto e vírgula excedente após propriedade automática PendingLyricsArchive. FlaUI skipped. Remover somente o ponto e vírgula; preservar tipo nullable, intenção durável e serialização. Novo CI integral necessário; última verde #4087 installer 16807762422. Durante CI, candidato de transição rebaseado a743960dd2860811f19997d1a711f121f10b0590 e aprofundado ddade86afd9069c5c7d1fc4cc70047da0963e645 (candidate/next-track-transition-4090): preservar seleção nova, rollback de confirmação, invalidar prévia antiga, consumir próxima somente após Playing ou MediaOpened inclusive fallback, Ajuda/remoto e guardas estáticas. Candidato não compilado, não promover até base verde e rebase conferido. 5/9 permanece sem prova acústica autorizada ou teste físico novo. Protocolos ativos; sem main/Equipe/Android, gastos/agendamentos.

## 14/12/2026 — #4089: contrato offline deve seguir MediaOpened
#4089 terminal FAILURE, produto 616815048635970d7129502347dd399fd9c38886, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49390531563. Sync Windows/Ubuntu, Playwright e checkpoint SUCCESS; Cloud Worker falhou em ai_layout_parity.py (L103: chamada antiga PrepareLocalAudioProfileAsync(video); em MainWindow.xaml.cs). Build/FlaUI skipped. A chamada foi movida para MainWindow.MediaFailover.cs por 7a5f1fd, após MediaOpened, seek, play e duração real, com guarda de gravação offline e retenção de letra. Atualizar contrato estático com sequência ordenada e proibição de chamada prematura no arquivo antigo; não alterar comportamento, Ajuda/remoto ou reduzir gate. Verificação localizada dos oito pontos e ausência de chamada antecipada aprovada; CI integral obrigatório. Último produto verde #4087, installer 16807762422. Candidato becc0cca8d040e5442742b8fb8c604b264412883 (Pedidos→Próxima→Ao Vivo) ainda isolado; revisar sobre base atual e integrar somente após CI verde. Protocolo anti-erro/aceleração, continuidade, proatividade, Ajuda e Controle Remoto vigentes. Marco funcional 5/9; corpus acústico autorizado/teste físico ainda não comprovados. Sem main/Equipe/Android, gastos ou agendamentos.

## 14/12/2026 — #4088: corrigir mensagem de preservação, sem alterar gate
#4088 terminal FAILURE, produto 00e8bc86b7cbbd6286f362325431ce84d4ec7574, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49389993661. Sync Windows/Ubuntu e Playwright aprovados; Cloud Worker passou Ajuda, lint e contrato Gemini, falhou ai_layout_parity.py exclusivamente no literal "tempos de frase existentes foram preservados". Build Windows/FlaUI não executados. Restaurar mensagem explícita no código, não enfraquecer teste. Último produto verde #4087 instalador 16807762422. Candidato de transição Pedidos→Próxima→Ao Vivo becc0cca8d040e5442742b8fb8c604b264412883, branch candidate/next-track-transition-4088: guarda de confirmação tardia, preview desatualizada, rollback da próxima e Ajuda/remoto. Não promovido; após CI da correção terminal verde, conferir rebase e integrar. Marco real 5/9; sem prova acústica autorizada ou teste físico novo. Continuar trabalho útil durante CI, sem compilações vazias, main/Equipe/Android, custos ou agendamentos.

## 14/12/2026 — Protocolo anti-erro e aceleração: continuidade útil até o limite da sessão
Determinação do operador: executar sucessivamente o máximo de ações úteis possíveis durante a conversa, sem parar para pedir decisões técnicas já autorizadas. GitHub deve refletir trabalho real: enquanto CI executa, preparar e revisar lote independente; ao terminar, registrar evidências e artefatos, corrigir falha ou integrar candidato revisado, sempre um escritor Principal e lease sobre HEAD. Não criar builds vazios, duplicados, loops artificiais, nem interpretar atividade CI como progresso funcional. Não afirmar trabalho assíncrono inexistente, não contornar limites, não alterar cron/workflows para manter indicador ativo. Parar somente por bloqueio real, risco fora do escopo ou limite da sessão; deixar próximo comando/commit documentado. Protocolo anti-erro: conferir contratos e dependências, testes de regressão, rollback, identidade e efeitos no player, Ajuda e Controle Remoto a cada lote; não enfraquecer gates. Sem autorização nova para gastos, main/Equipe/Android ou agendamentos.
#4087 terminal SUCCESS, produto 1217665578ee6e48f124fb7bcf5adc4d3d8ba9aa, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49388148192; instalador 16807762422, portable 16807278666, x64 16806099508, checkpoint 16806434791. Integração candidata 7a5f1fd412612830bededd30c8a9ad6d8987eb44 revisada (16 arquivos): intenção durável de arquivo para VideoId exato, recuperação com CAS sem sobrescrever revisão divergente; perfis exatos gravam antes de novos cues/realce; preparação offline após MediaOpened e duração real, compositor correto; Ajuda/remoto e regressões. Publicar após verificação de base e CI novo. Não é transação multiprocesso; replay automático não cobre áudio local legado. Sem prova acústica nova, 5/9 mantido. Próximo: reforçar caminho Pedidos→Próxima→Ao Vivo e tratar bloqueios reais da prova acústica autorizada.

## 14/12/2026 — #4086 aprovada; integração funcional do sincronismo
#4086 terminal SUCCESS, produto 5eee6a73e839306614eba5fa4b35ff5a23da4c32, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49386583332; instalador 16806734083, x64 16806971706, portable 16808000254, checkpoint 16806538318. Todos os gates automatizados aprovados. Ainda sem teste físico/acústico novo; 5/9 funcional preservado. Candidato integrado 3ffe6c56fd0290ca154e8a29a4d0069b4b7329a7: aprovação de perfil revalida gravação, texto, revisão, duração e cache do áudio depois de awaits; preserva cues se SaveLibrary falhar; geração Holyrics impede sequência antiga de assumir depois de revisão; limpa realce antigo após gravação efetiva; Ajuda/remoto e regressões estáticas. Comparação confirmada de nove arquivos, sem alterações de player base, workflows ou branches protegidas. Publicar com lease sobre HEAD verificado e CI novo. Priorizar continuidade sem espera ociosa, transação biblioteca/arquivo e prova de áudio autorizada, sem promover candidatos sem evidência. Não alterar main/Equipe/Android; sem gastos, novo agendamento ou agentes simulados.

## 14/12/2026 — #4085 reprovada por contrato estático anterior ao rollback
#4085 run https://github.com/jabesguitar/Lyravoxen/actions/runs/49385994467, produto cb48766c7d6654859b0538626242a0e7b0c8b748, terminal FAILURE. Ajuda e csharp_lint passaram; contrato Gemini falhou em literal antigo (if (libraryPersisted) ArchiveCurrentLyrics(); / return libraryPersisted;). Código novo retorna false após rollback e true só após SaveLibrary; atualizar teste para exigir ordenação real da gravação, rollback, saída false, histórico, arquivo e true, sem relaxar a proteção. Último produto aprovado #4083. Candidato funcional separado 7d23826f59cb6ca5a01cdf16bc9f0b2c565c8a78 (candidate/word-projection-revision-4085) protege geração/entrega Holyrics e invalida realce antigo após revisão, Ajuda/remoto e teste estático. Não integrar antes de CI da correção terminal verde e rebase conferido. Sem prova acústica nova, 5/9 permanece. Prioridade funcional, não números de compilação. Sem main/Equipe/Android/custos/agendamentos.

## 14/12/2026 — sequência funcional sem espera ociosa: salvar sem comprometer o Ao Vivo
#4084 terminal FAILURE, produto ba958f80c38a4a4666cfa276f9cbd23840da63f7, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49385200408. Cloud Worker falhou exclusivamente em cobertura de Ajuda: rótulo Preparar rascunho ausente; demais gates posteriores não executados. Corrigida a Ajuda sem relaxar teste. Último instalador aprovado 16805388856 (#4083). Candidato funcional 0643f3b4f8d73d77ca28d638fc665cd8000a000e: snapshot reversível de ficha/duplicatas/pastas e cues para falha de SaveLibrary, restauração das mesmas referências, rascunho mantido, histórico só após sucesso, Ajuda e remoto atualizados e regressão. Não é transação biblioteca+arquivo permanente; falha do arquivo após biblioteca bem-sucedida permanece próxima frente. Sem teste físico novo, 5/9 permanece. Operador pede avançar sucessivamente sem espera ociosa; priorizar implementação útil e aproveitamento de CI sem builds redundantes. Registrar todo terminal. Sem main/Equipe/Android, custos ou novos agendamentos. Próximo: CI deste lote, persistência do arquivo e proteção do perfil palavra a palavra após revisão, prova acústica autorizada.

## 14/12/2026 — prioridade funcional exclusiva do operador e revisão seletiva utilizável
#4083 terminal SUCCESS, produto 9ac53ea7805356ee74f6080d3fb722f2a822e308, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49383097091; installer 16805388856, x64 16804837970, portable 16804412899, checkpoint 16804898029, todos disponíveis. Registro técnico apenas: operador exige comunicação focada no progresso funcional 5/9→6/9→7/9→8/9→9/9, não em quantidade de jobs ou compilações. Priorizar implementação do caminho real Pedidos→Próxima→Ao Vivo, corrigir gargalos de utilização antes de novas melhorias periféricas, não pedir detalhes técnicos ao operador. Proatividade máxima dentro do escopo e ferramentas reais, sem afirmar execução assíncrona ou contorno de limites. Preservar main/Equipe/Android, custos e agendamentos.
Lote integrado 5ef2e8d1acb2236444364477bb8fdb50d74046ce (corpus JSON estrito, confiança bíblica, recuperação de artefatos), acrescido de ação funcional 66c331b85ac3182708fb4b71159604cf64640023: menu IA Revisar correções de tempo, diferenças frase/segundos, seleção explícita, revalidação do diário antes/depois, rascunho isolado no Cadastro de Letras, preservação de cues ao vivo e flags NeedsReview. Bloqueios de troca de mídia, nova proposta, reprodução, suspensão e edição pendente; Ajuda local/remota. Não é aprovação automática, transação biblioteca+arquivo nem teste físico. Regressão estática adicionada. Novo CI obrigatório; marco 5/9 permanece até evidência acústica real com corpus autorizado, dupla anotação, adjudicação e holdout. Não repetir testes físicos já provados, mas o último conhecido foi reprovado. Não há executor externo de agentes observado. Próximo: verificar novo CI terminal, testar fluxo real numa música autorizada, resolver persistência de correção e completar evidência gate 6. Documento docs/REVISAO_SELETIVA_OPERADOR_2026-12-14.md.

## 14/12/2026 — #4082 FAILURE, correção cirúrgica e caminho crítico 6/9
#4082 terminal 5 SUCCESS, 1 FAILURE, 1 SKIPPED, produto b6b97ef2b0591ab5b868dc480959e07233c769b5, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49381181729. Cloud Worker, Playwright, Sync Windows, Sync Ubuntu e checkpoint SUCCESS. Build job 151980877458, etapa Test cue timeline: CS0136 Program.cs L62, variável local catalog colide com variável top-level L876; renomear somente a variável local para installedBibleCatalog e suas duas referências; manter assertions, fixtures e código de produto intactos. FlaUI skipped. Último verde #4081 7/7, instalador 16803386876. Novo CI obrigatório; nenhum novo teste físico/acústico comprovado.
Operador reforçou aceleração: priorizar P0/6/9; frentes independentes (sincronismo, Bíblia, Estúdio IA), revisão de colisões de integração, Ajuda/Controle Remoto para alterações de produto e registro de todo terminal. Mudança exclusiva no teste não requer alteração de UI/controle remoto. Sem reduzir gates, gastos, agendamento ou alterações main/Equipe/Android. 5/9 permanece: três pares vocais/instrumentais PT-BR autorizados, letras autorizadas, dupla anotação independente, adjudicação, holdout e avaliação real ainda necessários. Não simular agentes. Reaproveitar kit de intake e documentação existentes; não repetir compilações sem correção.

## 14/12/2026 — #4081 aprovada e protocolo Ajuda/Controle Remoto obrigatório
#4081 terminal SUCCESS 7/7, SHA 5a840028f6b0f96c75fc2b0f50c061b6aa131667, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49378145818; instalador 16803386876, x64 16802229448, portable 16802324256, checkpoint 16801669489. #4080 falhou no contrato literal da Ajuda; corrigido sem relaxar teste. Teste físico/acústico não realizado, 5/9 permanece. Nova ordem do operador: toda função/alteração/correção em qualquer aba/frente exige Ajuda contextual, geral e pesquisável atualizada; revisão e implementação dos comandos/estados necessários do Controle Remoto, mesma lógica/motor desktop; documentar pré-requisitos, erros, proteção, atalhos, recuperação, offline, restrições e limites. Operações sensíveis permanecem locais quando não há contrato remoto seguro; justificar nas duas ajudas. Gate obrigatório: help_coverage, csharp_lint, Playwright e testes pertinentes, sem promover se regressão. Protocolo versionado docs/PROTOCOLO_AJUDA_CONTROLE_REMOTO.md. Lote candidato: Bíblia autorizada com store assinado, catálogo/importação, ARC prioritária quando autorizada, leitura exata e créditos; controle remoto mostra edição selecionada e saída própria real separadamente, seleção explícita sem projetar, não oferece falso retorno Holyrics; Estúdio IA reconcilia envios por identidade única sem reenviar, remoto mostra apenas contagens; sincronismo diário verificado e compare-and-swap do arquivo permanente, sem aplicar automaticamente. Candidatos 4976969ed55a2f161fb81378b3bc62e5fd86a45a, 0a665619ef67aea7dcf2f899353264e0116f0186, 80fa278b5b9190ff2531134845c8c051a24dd8b2. Integração mescla somente sobreposições Ajuda e TimelineTests, preserva #4081. Novo CI obrigatório; nenhuma tradução moderna/licença real, aplicação transacional biblioteca+arquivo, inferência ou teste de culto confirmados. Sem main/Equipe/Android, despesas, agendamento ou agentes inexistentes.

## 14/12/2026 — #4079 aprovada e aceleração em três frentes
#4079 terminal SUCCESS 7/7, produto ca6b02a7fe69baca5e20efaf8ab3d6cf30aaa91f, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49373960791. Artefatos: installer 16801282210, x64 16801951077, portable 16800133769, checkpoint 16800998038. Teste físico/acústico ainda pendente. Operador ordena continuar sem novas confirmações ordinárias, até os limites reais de cada sessão; registrar todos resultados terminais, aproveitar CI para tarefas independentes, manter um único escritor Principal. Não afirmar execução contínua após a sessão nem agentes inexistentes; sem custos ou novos agendamentos. #4079 não eleva 5/9.
- Estúdio IA candidato ced0842a7fea50abf31dba8aa4866328f99f11b0: reserva persistente antes de chamar ComfyUI, ID vinculado, envios incertos protegidos, retenção de tarefas ativas e logs/artefatos. Testes OfflineTests; sem execução real do motor.
- Bíblia candidato 9675075d53442ba1d7c845b78672db9b52a21d21: layout lateral e miniatura VisualBrush da saída própria, velocidade local sem atraso fixo, seleção não contígua/ausente bloqueada e limpeza local não fecha janela musical. Ajuda atualizada. Compatibilidade Holyrics preservada; não é espelho externo. Traduções modernas/licenças e importador ainda pendentes, teste físico de layout/latência necessário.
- Sincronismo candidato 759b3707c3fbc323c7d8b109324be2c2e31a299d: diário imutável v2, ficha original completa e evidência para revisão/rollback, identidade exata de vídeo/áudio e duração real; nenhum tempo aplicado automaticamente. Regressões sintéticas.
Revisão de escopo: somente colisão na Ajuda, dois blocos mesclados. Não alterar main, Equipe, Android, player musical ou workflow. Novo CI requerido. Próximos lotes: pacote bíblico instalado com aprovação verificada e integração; sincronismo transação revisada e corpus real; Estúdio IA recuperação de estado incerto e arquivos. Nenhuma licença, benchmark, uso em culto ou geração real confirmada.

Integração candidata bf2cd6f1206c4fdd1f363fc16e12555de74a327d, ramo candidate/parallel-integration-4079. CI novo pendente. Próxima ação: verificar execução terminal, registrar 7 jobs/artefatos se aprovados ou corrigir erro real antes de promover. 

## 14/12/2026 — ordem permanente: aceleração em frentes paralelas
Operador determina que Bíblia, sincronismo e Estúdio IA são frentes distintas: bloqueio externo de uma não paralisa as demais. Desenvolver em branches candidatas isoladas, cada frente com arquivos, critério, regressão e evidência próprios; integrar lotes coerentes numa única escrita Principal após revisão/CI anterior terminal. Não modificar main, Equipe ou Android. Usar Codex/agentes se executor real autorizado estiver disponível; nesta sessão nenhum executor de subagentes foi encontrado, somente GitHub MCP e Actions, não simular execução. Não iniciar novas automações, gastos ou builds concorrentes. 5/9 acústico permanece até evidência real.
Base #4078 014e88bc54db3184eec3ead8f31e25cc2c5c78c3, run 49372379076: na última observação, Cloud Worker, Sync Windows/Ubuntu, Playwright e build SUCCESS; FlaUI em progresso. Última terminal verde #4077. Candidatos publicados, ainda não compilados/integrados na Principal: Estúdio IA 3163753715167c15ec0f4a154ecc997832710c0c (prefixo de stream fragmentado sem perda de bytes/hash, regressão OfflineTests); Sincronismo b1830d686a3873067025482bdffcf9a55c2db3ce (coalescência da última revisão em voo e eliminação de reaproveitamento de tarefa terminal, testes); Bíblia 455d61bf5a4d5c7c456e0a588561a504b5ca70e9 (leitura por números explícitos e intervalo completo, regressões). Branches candidate/studio-attachment-stream-4078, candidate/sync-audit-revision-4078, candidate/bible-native-chapter-4078. Próximo: confirmar CI #4078, revisar candidato integrado e compilar uma vez, depois teste físico. Próximas entregas por frente: sincronismo persistência transacional e corpus autorizado; Estúdio IA preservar jobs ativos/persistência pré-submissão e runtime real; Bíblia importador autorizado, miniatura e saída nativa. Licenças de traduções modernas ainda indisponíveis; não bloquear engenharia das outras frentes. Não declarar teste real nem disponibilidade plena. Ajuda/remoto/layout permanecem protegidos; candidatos não mudam interação visível.

Candidato integrado 8a3862e4596670de50f610a3eb093e298bb78582; ramo candidate/parallel-integration-4078. A revisão de escopo encontrou apenas sobreposição no Program.cs do TimelineTests, mesclada preservando ambos os blocos. Não publicar antes de confirmar CI terminal, conferir HEAD e realizar gate de integração.

## 14/12/2026 — ordem vigente: Bíblia independente, ARC prioritária e fidelidade editorial (#169)
Operador aprovou as dez propostas: monitor universal, barras laterais adequadas a cada aba, navegação ampliada, inteligência preventiva, autodiagnóstico, modo culto seguro, recuperação de sessão, desempenho adaptativo, manutenção permanente e modernização visual após estabilidade. Recuperar espaço acima/abaixo e não uniformizar botões à força. Independência autorizada SOMENTE na Bíblia; preservar música, playback, IA, main, Equipe e Android.
**Catálogo nativo desejado:** ARC 2009 (padrão quando autorizada e verificada), ACF 2011, ARA 1993, ARA com Strong, NVI, NVT, KJA e BKJ/KJF 1611 em português; NAA complementar proposta, não substituir a ARA. Identificar revisão exata de cada edição. Retirar versões históricas, Bíblia Livre, Bíblia Portuguesa Mundial e outras abertas não solicitadas do futuro catálogo nativo; não apagar cache nem inutilizar a operação existente antes da migração validada. Nunca confundir a ARC histórica com a edição SBB 2009. Strong: indexação e léxico em painel de estudo; não inserir números no telão por padrão nem inventar associação entre palavras e originais.
**Gate de fidelidade:** fonte autorizada da edição, licença de armazenamento/projeção/distribuição conforme uso, manifesto de origem, hash esperado obtido de fonte independente, UTF-8 estrito, identidade de livro/capítulo/versículo explícita, preservar texto, pontuação e numeração; validar ausência de substituição, lacunas e casos de versificação; comparar amostras com edição oficial e executar teste físico. Não usar IA para reescrever Escrituras, baixar cópias sem licença, contornar DRM ou falsificar certificados. Buscar autorização institucional gratuita, sem despesas ou aceite contratual em nome do operador não autorizado. Não confundir cadastro, API, cache ou hash com licença ou fidelidade comprovada.
**Projeção:** janela nativa externa em modo Estender, reutilizar frame sem atraso fixo de 110ms para capítulos carregados, miniatura 16:9 real da saída nativa e controles laterais compactos; teste p95 clique→frame alvo <100 ms (não garantia), foco/DPI/1366×768/1920×1080, limpeza sem afetar música, troca Bíblia/música, controle remoto e Ajuda. Holyrics musical intacto; opção bíblica antiga apenas durante migração. Independência total requer corpus autorizado offline e teste real.
Base #4077 terminal SUCCESS, SHA 7ed2d60576bcaf4f10922a95309ea89e14873e32, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49368037785. Não alterar contador acústico 5/9. Não disparar builds redundantes, não simular agentes; preservar escopo e checkpoints.

## 14/12/2026 — protocolo de aceleração e proatividade aplicada (ordem permanente)
- O operador define a intenção e os critérios de uso; o executor investiga lacunas e alternativas, escolhe a solução tecnicamente mais sólida e executa melhorias ordinárias autorizadas, sem exigir que o usuário proponha a implementação. Não transformar sugestões em mero relatório: registrar hipótese, evidência, decisão, teste e resultado real.
- Priorizar caminho crítico de uso real. Trabalhar em paralelo somente em tarefas independentes (auditoria, pesquisa de corpus licenciado, revisão e preparação de testes); um único escritor por branch e nenhum CI redundante/concorrente. Usar agentes/Codex efetivamente acessíveis, com contratos de tarefa, revisão do diff e evidências; se não houver executor, declarar a limitação e continuar com ferramentas reais. Não simular agentes ou prometer trabalho fora da sessão.
- Em todo projeto avaliar manutenção durável: atualização consentida e rollback, segurança, acessibilidade, estabilidade, performance, recuperação de dados, logs úteis, compatibilidade, offline, integração e testes reais. Priorizar ferramentas gratuitas legítimas, fontes primárias, componentes existentes e dependências mantidas; não instalar motor redundante nem ativar serviço, gasto, publicação privada ou agenda sem autorização.
- Sincronismo: reutilizar sem nova busca a gravação realmente validada na mesma identidade/revisão; legado sem prova é candidato à verificação antecipada. Confirmar duração/arranjo, comparar por ocorrência, preservar partes corretas, corrigir somente divergência comprovada em versão transacional com rollback. Se composição errada ou evidência insuficiente, não promover candidata. Uma verificação preliminar não equivale a prontidão. Não confundir antecedência de projeção com tempos cadastrados.
- Lyravoxen: priorizar Pedidos → Próxima → Ao Vivo, motor único, controle remoto e Ajuda viva, sem alteração de main/Equipe/Android/APK/DeX. O marco 6/9 exige corpus autorizado, dupla anotação, adjudicação e holdout; não aumentar contador por CI. Protocolo geral em docs/JABESGUITAR_ENGINEERING_PROTOCOL.md; repositório central jabesguitar/jabesguitar não acessível nesta sessão (404 e somente Lyravoxen listado).

## 14/12/2026 — ordem permanente: continuidade autônoma e correção seletiva
Operador autoriza avançar sem pedir confirmação para etapas ordinárias de engenharia, testes, builds, correções e registros dentro do escopo Principal. Não interromper por mera fila/CI: usar o intervalo para tarefas independentes, testar, corrigir e retomar após resultado terminal; não disparar builds redundantes nem retroceder sem causa. Somente decisões de extrema relevância, destrutivas, gastos, dados privados ou mudança de escopo protegido exigem ordem expressa. Usar agentes reais quando disponíveis, sem simular. A sessão não é execução infinita; continuidade versionada obrigatória, sem promessa de trabalho fora dela.
Sincronismo existente NÃO é presumido correto por estar salvo. Correto e validado: preservar sem nova busca desnecessária; antigo sem prova: conferir gravação/composição/revisão; divergências comprovadas: reparar somente as partes erradas, preservar integralmente texto, tempos, metadados e ocorrências corretas; erro generalizado: nova versão separada; letra de outra composição: não projetar, procurar identidade correta; incerteza: abster e buscar evidência independente. Não confundir antecipação de 1s da projeção com timestamps da música. Usar motor único, Pedidos → Próxima → Ao Vivo excepcionalmente. Não apagar fichas nem sobrescrever trecho bom; persistir versão, evidência, revisão e rollback. Sem áudio autorizado, não afirmar prova acústica nem promoção automática.

## 14/12/2026 — #4073 aprovada, integração de proteção indireta e auditoria seletiva
#4073 SUCCESS 7/7; produto f3af9b9d9bc71fdc4fe7d3053ba52dc7f9bda223; run https://github.com/jabesguitar/Lyravoxen/actions/runs/49359523326; instalador 16796025612, x64 16795331559, portable 16795191713, checkpoint 16794462632; validade 14/03/2027 18:23 UTC. Integração do candidato 03a6e5b5dce84ca1a512069c0ca1de7910659a8f, sem reescrever histórico nem alterar main/Equipe/Android. Novo lote: SavedTimelineSelectiveRepair compara sequência integral de tokens/ocorrências aos WordCue de perfil Validated exato e preserva frases dentro de 0,35s; divergências >=0,75s geram proposta não aplicada, intervalo intermediário incerto. Limiares diagnósticos conservadores, não calibrados; sequência divergente/incompleta, dados inválidos ou cruzamento de tempos preservados impedem proposta. Ao Vivo consulta perfil quando duração conhecida mesmo com cues; offline audita antes de enriquecer projeção por palavra. Candidato local privado com hash original, perfil, revisão e mudanças, sem alterar a biblioteca, sem enviar dados. Ajuda e regressões sintéticas adicionadas. Próxima etapa: execução CI, triagem, revisão de persistência/rollback e aplicar seletivamente apenas com evidência qualificada, integrar preparação antecipada e remoto; nenhum caso real avaliado ainda. Não atribuir novo marco 6/9. Sem executor de subagentes nesta sessão; revisão e testes via ferramentas reais.

## 14/12/2026 — protocolo universal Jabesguitar e atualização consentida
Operador determina ação concreta, protocolo anti-erro e proatividade reutilizáveis em todos os projetos; consulta automática de atualizações ao conectar à internet, decisão aceitar/adiar, sem desatualização silenciosa. Referência portátil: docs/JABESGUITAR_ENGINEERING_PROTOCOL.md. Destino central pretendido jabesguitar/jabesguitar ainda não existe no acesso atual; conector não oferece criação de repositório. Não confundir cópia neste projeto com política de conta ou memória interna gravada. Build #4070 (49353775788, produto e9fbe6fc046ef869ec08590f3dfedcd223e131b6): 7/7 jobs concluídos com sucesso, incluindo FlaUI e Playwright; teste físico e acústico ainda não realizado. Candidato NoAVX 5ae1acb706ca8a1594b1e5c7699e41949b9d6b4d ainda isolado. Catálogo atual possui pesquisa manual de 14 fontes GitHub e 5 modelos HF, staging SHA-256 sem ativação. Ampliar com descoberta automática leve, persistência, revisão de versão e consentimento, preservando motor ativo e modo offline. Sem instalar ou atualizar motores sem teste/compatibilidade/rollback. Não usar contagem 9/9 como substituto de entrega real.

## 14/12/2026 — checkpoint de correções compactas, Ajuda e remoto (#168)

Candidato completo encadeado `43b61c159006989f3ef5d003d2657ca1f0a88d60`, contém b973767 e anteriores (não reaplicar em duplicidade). 1d746c2911fd6442393f8604d374a19133f2a1a3 concentra os três controles IA em botão circular de 38 DIP, sem barra/texto horizontal, menu preserva acesso Assistente IA, sincronismo manual e configuração/teste Gemini, anel dentro do botão anima somente durante processamento (não fila/terminal). Ajuda contextual de Próxima música corrigida por identidade da aba, busca de assunto dentro das seções expansíveis, passos/estados, explicações de Pedidos, remoto e proteção de letra. 43b61c159006989f3ef5d003d2657ca1f0a88d60 acrescenta ao JSON remoto um resumo informativo separado do estado de validação, para Ao Vivo e Próxima música, diretamente da mesma fila; página móvel mostra ambos e Ajuda móvel atualizada. Campo opcional mantém contrato legado; não altera CanProject, não libera candidatos, não inicia motor separado. Testes de cobertura Ajuda e contrato remoto escritos, ainda não executados. 1 botão e 1 spinner conferidos por contagem estática, não prova WPF. Candidato não integrado nem compilado. Verificar teclado, foco, menu, geometria, estados ativos/inativos, ajuda de todas as abas, fluxo remoto e PIN antes de aceitar. Preservar ícones e funções restantes nesta etapa; redesign global posterior. Ainda faltam P0 cadastro errado para mesmo ID, runtime Whisper e prova acústica real. Base #4069 permanece; 5/9, teste físico reprovado. Nenhuma automação, nenhum executor de subagentes disponível, nenhuma despesa; pausa de novas builds respeitada. Ao retomar, comparar HEAD e candidato, revisão e preflight V2 antes de integração autorizada; não começar do zero. Todos os arquivos de produto alterados permanecem no candidato isolado, não na versão instalada.

## 14/12/2026 — ordem permanente: interface compacta, remoto e Ajuda viva (#168)

Ordem expressa do operador: preservar os controles e funcionalidades aprovados, eliminar redundância VISUAL dos controles Gemini/chave/teste e sincronizar playback (não remover capacidades necessárias), esconder detalhes de provedor em configuração/diagnóstico, reutilizar a ação compacta de IA existente quando possível. Indicador circular do tamanho do botão redondo original, animação apenas enquanto a IA estiver realmente trabalhando, sem barra horizontal longa, sem deslocar outros controles. Ícones discretos, coerentes e legíveis, sem emojis decorativos excessivos; recuperar o espaço útil antigo e manter layout Principal lateral esquerdo. Modernização visual completa é etapa posterior, não autorização para redesenhar agora.

Controle remoto é parte integrante e protegida do produto: manter fluxo de pedidos, preparação, reprodução, projeção e controle já aprovado; qualquer alteração permanente deve ter paridade funcional onde aplicável, status fiel ao motor único, sem duplicar motores, sem permitir que candidato não validado projete. Ajuda integrada deve acompanhar TODA alteração permanente: instruções curtas por tarefa, passos claros, exemplos, seções expansíveis, explicação dos estados/erros e como recuperar; evitar texto longo repetitivo, incluir controle remoto e as três entradas (Pedidos → Próxima música → Ao Vivo). Testar ajuda e remoto junto com o produto, preservar acesso atual.

Proatividade autorizada para pesquisar e utilizar ferramentas públicas legítimas gratuitas e tecnologias úteis, sem custos extras, sem agendamento sem pedido expresso, sem alegar agentes inexistentes. Solicitar cadastro gratuito apenas se indispensável e explicar finalidade. Não insistir em tecnologias sem evidência de benefício. Continuidade obrigatória: manter checkpoint com base verde #4069 (6d62c8b), teste físico reprovado, 5/9, candidato encadeado b9737676664e5aaa36d109ff01b8712a3ae1fd4e, candidato corpus efc376e isolado, próximos passos P0 identidade/cadastro contaminado, runtime, interface/remote/help, prova acústica real. Não iniciar do zero nem confundir verificações estáticas com teste funcional. Pausa anterior de novas builds mantida até decisão explícita; não modificar workflows/Equipe. 

## 14/12/2026 — proatividade aplicada à recuperação do produto (#168)

Usuário determinou recuperar layout e funções anteriores, modernização futura separada mantendo espaço útil, iniciativa técnica sem exigir que ele invente soluções. Registro de recuperação: docs/RECUPERACAO_PRODUTO_E_PROVA_ACUSTICA_2026-12-14.md. Causa concreta Pedidos: fingerprints ignoravam status de IA/letra, impedindo refresh visível. Candidato encadeado b9737676664e5aaa36d109ff01b8712a3ae1fd4e inclui layout 28cef85, identidade/ACK ee5ab3a, status por pedido/Próxima a87e09f e proteção contra iniciar consultas no fingerprint. Revisão estática 11/11 predicados, não compilado/testado no Windows, não integrado. DTW/transposição/chroma já existentes: comparar com Librosa/Sync Toolbox (MIT código) em vez de duplicar motor. Ambiente sem dotnet, sem áudio autorizado, DNS download indisponível; sem nova compra, sem cadastro obrigatório, sem agentes fictícios. Pausa de builds e automação mantida, marco 5/9, teste físico reprovado. Próximos: corrigir cadastro contaminado e runtime, prova de uma música real, recuperação coesa e teste físico. Não modernizar/recriar layout antes de recuperar estabilidade. Preservar dados e checkpoints.

## 14/12/2026 — DIRETRIZ DO OPERADOR: fluxo real e recuperação sem reinício

Prevalece sobre prioridades de entrada anteriores: **Pedidos → Próxima música → Ao Vivo (entrada excepcional)**. Preparar imediatamente ao receber link permitido e identificável. Recomendação técnica separada: respeitar prazo da música já tocando sem deixar fila pesada bloquear palco; mesma fila/motor, não duplicar. Objetivo: letra correta com antecedência de 1 s em reprodução vocal/instrumental, versões/tom/arranjo quando validados. Não garantir todo link, toda gravação ou tempo de processamento sem medida. Preservar funções e área útil já aprovadas; prioridade P0 de identidade e regressões. Plano, fontes técnicas e checkpoint integral: docs/DIRETRIZ_OPERACIONAL_SYNC_2026-12-14.md. #4069 verde mas teste físico reprovado; 5/9. Candidatos ee5ab3a (inclui 28cef85) e efc376e isolados. Sem novas builds ou automações; próxima ação de engenharia: recuperar P0/P1 e provar uma execução musical real, sem reinício nem mais commits periféricos. Nenhuma mudança funcional nesta atualização.

## ORDEM VIGENTE — REGRESSÕES DE PRODUTO REPROVADAS NO TESTE FÍSICO (14/12/2026)

Preservar todas as funções e layout já aprovados; não sacrificar espaço útil de nenhuma aba por IA. Fixar controles de palco, status compacto circular com espaço estável. Prioridade P0: jamais projetar letra de composição homônima errada; falha de identidade deve abster e preservar cadastro, não usar tempos incertos. Tratar regressões físicas antes de declarar marco /9; CI verde não equivale a teste funcional. Corrigir no Principal sem tocar Equipe. Pausa de novas builds mantida até nova autorização, sem automação. Registro detalhado no estado/memória e issue #168.

## ORDEM VIGENTE — TESTES REAIS ANTES DE NOVAS BUILDS (14/12/2026)

Usuário solicitou parar a sequência de compilações e avançar à execução real 6/9. Usar #4069 verde como base estável, preservar candidatos isolados, não disparar novas builds nem integrar mudanças de produto até nova autorização; não alterar workflows ou cancelar CI existente. Priorizar entrada privada de corpus, anotações independentes, adjudicação, execução Principal e relatório real. Não pular aceite 6/9 para 7/9, não contar testes sintéticos. Nenhuma automação sem pedido específico.

## PROTOCOLO ANTI-ERRO — PREVENÇÃO PROATIVA DE PAUSAS E RETRABALHO (14/12/2026, #168)

Ordem permanente do usuário: enquanto houver trabalho útil, seguro e autorizado no turno, executar em vez de pedir novo comando. Não confundir uma atualização intermediária com encerramento. Este protocolo vale para qualquer modelo/conta/executor; não pressupõe causa interna comum entre chats. Nenhum agendamento, monitor ou automação sem pedido expresso. CI normal permanece.

| Risco recorrente a prevenir | Ação obrigatória |
|---|---|
| Encerrar após leitura de CI ou relatório, sem ação disponível | Antes de encerrar, conferir fila e executar próximo lote seguro; se CI ativa, revisar candidato isolado ou desbloqueio real. |
| Perguntar novamente o que já foi autorizado | Ler ordem vigente, estado e issue; executar diretamente no escopo. |
| Perder patch ou repetir trabalho na troca de conversa | Persistir SHA base, SHA candidato, paths, testes e próxima ação; conferir HEAD e reaplicar somente diff não incorporado com lease. |
| Contar jobs, fixtures, documentação ou builds como avanço /9 | Manter gate de evidência real, indicar dependência concreta, priorizar obtenção/execução do corpus. |
| Ficar preso em pesquisa repetida de fontes já rejeitadas | Consultar inventário antes de pesquisar; buscar somente nova evidência ou rota comprovadamente distinta; se não houver, trabalhar lacuna de execução relevante. |
| Fazer polling sem ganho, repetir build verde ou criar commits para aparentar atividade | Usar tempo de CI para trabalho independente; sem loop artificial, sem reexecutar gates verdes, sem publicação concorrente. |
| Prometer agentes, testes ou continuidade sem executor | Conferir ferramenta, licença/custo, resultado e SHA; executar diretamente se agente indisponível; não inventar execução. |
| Perder contexto por limite de resposta, cota ou falha de ferramenta | Gravar checkpoint incremental verificável antes de limite; distinguir bloqueio de dados, ferramenta, CI, autorização ou limite técnico. |
| Acumular correções periféricas e atrasar o marco principal | Para cada lote explicitar qual requisito /9 aproxima; preservar o caminho de produto, reduzir escopo e evitar reestruturações desnecessárias. |
| Publicar em HEAD obsoleto ou com CI ativa | Reconciliar CI e parent, validar diff, pré-voo V2, um escritor e expected_sha; não forçar. |

**Gate de encerramento interativo:** registrar ação efetivamente executada, evidência, último código verde, candidato recuperável, bloqueio real e próxima ação específica. Se há ação útil disponível no tempo/recursos do turno, executá-la antes de finalizar. Se plataforma encerrar o turno, não alegar que segue trabalhando; retomar pelo link da build e memória quando usuário enviar nova mensagem. Não prometer atingir o limite total da conversa nem gastar contexto artificialmente. Não usar automação como substituto. Respeitar custo adicional zero, segurança e áreas protegidas.

## ORDEM VIGENTE — SEM AGENDAMENTO NÃO SOLICITADO; FOCO NOS MARCOS /9 (14/12/2026)

- Ordem expressa mais recente: NÃO criar, sugerir como substituto da execução atual, ativar ou reativar monitoramento, tarefa programada ou automação ChatGPT sem solicitação explícita específica do usuário. A tarefa horária 14h–23h foi desativada e relida como pausada, sem execução; as demais tarefas estavam desabilitadas. Qualquer registro anterior sobre automação ativa é histórico, não autorização. Isso não desliga a CI normal do GitHub.
- Trabalhar diretamente durante os turnos, sem aguardar autorização redundante; usar agentes somente com executor real confirmado e sem custo adicional. Se indisponíveis, executar diretamente. Aproveitar CI ativa para leitura e preparação isolada; um escritor, sem cancelar CI ou fazer push concorrente. Não prometer atividade fora do turno, nem esgotar recursos por trabalho artificial. Ao atingir limite da sessão, preservar checkpoint recuperável e próximo passo.
- Comunicação centrada em 5/9 → 6/9 → 7/9 → 8/9 → 9/9. Jobs/compilações são evidência de engenharia, não marcos funcionais, e devem ficar em registro técnico conciso. Prioridade absoluta: três pares reais PT-BR autorizados, letras, consentimento, anotação dupla independente, adjudicação, holdout e execução acústica real. Não substituir por testes sintéticos, não baixar material de direitos incertos. Não contar avanços artificiais.
- Retomada por link da última build: conferir HEAD real, issue #168/#162, estado, memória e candidatos já preparados, reconciliar CI e continuar sem repetir etapas. Janela noturna relatada pelo usuário: 01h50–11h, com lacunas de publicação e erros; não inferir causa sem recibos. Uma nova janela só será criada quando o usuário pedir expressamente.

## PROTOCOLO ANTI-ERRO — CONTINUIDADE ENTRE CONVERSAS E ENTREGA DO MARCO 6/9 (14/12/2026)

Ordem expressa do usuário: prazo crítico, prosseguir sem solicitar comando redundante, usar agentes gratuitos realmente disponíveis e registrar todo progresso verificável no GitHub. Não encerrar voluntariamente o turno após mero relatório se ainda há ação útil e segura no escopo; executar o próximo lote autorizado, com uma única publicação de código por CI ativa. Se houver CI ativa, fazer leitura independente e preparar diff isolado; se houver bloqueio externo, priorizar o desbloqueio real em vez de multiplicar testes sem utilidade. Não esperar Codex (cota esgotada segundo usuário), não comprar créditos, não reativar serviços pagos.

- O ponto de retomada oficial é o HEAD real, último SHA de código verde, issue #168 e docs/LYRAVOXEN_CURRENT_STATE.md; manter também MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md. Uma nova conversa pode começar pelo link da última build, confirmar HEAD/CI e ler estes arquivos; não depender do histórico do chat. Registrar início, ação, paths, diff, testes, commit/run e próxima ação com bloqueio explícito antes de encerrar. Não registrar credenciais, áudio ou letras privadas.
- A sessão interativa tem limites e não executa indefinidamente fora de turno. Não prometer continuidade ininterrupta nem agentes sem executor real. A tarefa horária criada anteriormente para 14/12/2026 foi pausada por ordem expressa posterior, antes de qualquer execução registrada. Não criar nem ativar agendamentos sem solicitação específica. Não duplicar nem sobrepor escritores; usar apenas recursos sem custo extra.
- Prioridade funcional: fechar 6/9 com três pares PT-BR reais autorizados, direitos/consentimento, anotações humanas independentes e adjudicação, holdout e execução acústica real. Não alterar o critério, inventar dados ou contar CI. Sem corpus elegível, trabalhar nas lacunas de execução e aquisição lícita; não declarar 6/9 por testes sintéticos. Proteger main, Equipe, Android/APK/DeX e trust fail-closed.

## PROTOCOLO ANTI-ERRO — CONTINUIDADE, RECIBOS E RECUPERAÇÃO (14/12/2026)

Complemento obrigatório ao monitoramento verificável e V2; não altera a autorização de horários nem cria automação. Incidente #168: ausência de publicação entre 03h37 e 08h05 e após 08h31, apesar de agendamento 02h02–10h52. Histórico detalhado vazio; causa da interrupção não comprovada.

- Cada ciclo iniciado deve registrar recibo verificável na fila existente #168 (ou no registro do lote): ID quando disponível, hora prevista/real UTC e local, executor, HEAD, run, estado, objetivo, lease e próxima ação. Ao encerrar, registrar resultado terminal ou bloqueio, evidência e checkpoint recuperável. Não publicar heartbeat como commit de produto; agrupar registros no comentário do lote quando possível.
- Dois intervalos programados sem recibo de execução constituem alerta de continuidade, não prova de falha do scheduler. Usar cadência efetivamente suportada; não assumir que uma configuração de 10 minutos garante execução nessa frequência. Em ciclos sem código novo, distinguir CI ativa, trabalho isolado, bloqueio externo, falha de ferramenta, limite/quota e execução não verificável.
- Em retomada, reconciliar recibos, fila, HEAD e CI terminal; recuperar patch já preservado, checar parent e integridade, não repetir lote aprovado. Sem recibos ou acesso ao executor, informar lacuna e retomar o próximo lote seguro; não inventar motivo, não reativar automação encerrada nem sobrepor escritores. Monitor independente somente se autorizado, disponível e sem custo adicional; não prometer watchdog externo sem provisionamento confirmado.
- Antes de terminar a janela, persistir ponto de retomada, diff recuperável quando houver, testes, resultados, bloqueios, próximo passo e relatório final verificável. Se a janela terminar sem recibo final, classificar fechamento como não verificado. Não criar build artificial, não cancelar CI, não relaxar confiança nem promover evidência unsigned.

## PROTOCOLO ANTI-ERRO — MONITORAMENTO VERIFICÁVEL (14/12/2026)

Ordem explícita do usuário: reativar e aplicar o protocolo anti-erro, auditar o próprio monitoramento, não depender do mesmo mecanismo que deixou a fila parada. A janela noturna pretendida de 01h40–10h40 (America/Maceio) NÃO foi autorizada para ativação neste momento; aguardar comando explícito para programá-la. Este protocolo complementa V2 e é obrigatório para todos os executores.

- Separar tarefa habilitada, agendamento, execução observada, verificação de CI, ação executada e resultado. Após criação/atualização, reler configuração, cadência, próximo horário e escopo; conferir histórico e recibo de execução. Nunca alegar monitoramento contínuo, polling em minutos, agentes ativos ou avanço automático sem evidência; automação horária não responde imediatamente ao CI. Sem confirmação, classificar como não verificado. Não prometer trabalho em background de chat.
- Em cada retomada, conferir HEAD, últimos runs reais, timestamps UTC/local, jobs, artefatos e última execução efetiva da automação. Se CI terminal sem ação, investigar causa, registrar atraso/escopo/limite, corrigir manualmente se autorizado. Se falha de código, ler log do job/step, corrigir causa, não promover candidato dependente nem repetir mesmo SHA. Não interromper CI ativa. Não confundir log de falha com aceite.
- Pré-push adversarial inclui escopo de variáveis C# (parâmetros, foreach, pattern, out, lambdas, blocos externos), assinatura e retorno, callers, testes e linked-source; executar compilador quando disponível. Se indisponível, declarar revisão estática, não alegar compilação local. Guard textual complementa, não substitui compilador. Não enfraquecer gates.
- Monitor de fila deve ser finito e trabalhar somente candidatos revisados, com lease, um escritor e limite de custo zero; revalidar configuração e resultado efetivo. Se notificação/execução atrasada, reportar a limitação; alternativa por evento somente se conector e permissões reais forem confirmados. Não adicionar PAT, segredo, workflow com auto-push ou serviço pago para contornar limites. Não reativar tarefas antigas contra instrução mais recente. Sempre registrar ação, SHA, run, conclusão e bloqueio no checkpoint/memória, manter 5/9 até prova musical real. 

## 13/12/2026 — Protocolo permanente de colaboração, custo adicional zero e entrega

Ordem do usuário: usar proativamente skills, agentes, pesquisa de repositórios e engenharia reversa lícita; recuperar Estúdio IA sem reconstruir; priorizar sincronismo; registrar avanços, decisões, tecnologias, agentes, protocolos e pendências no GitHub em toda retomada. Não contratar serviços, comprar créditos ou modelos, habilitar faturamento ou infraestrutura cobrada. Plus já contratado não autoriza cobrança extra. Respeitar licenças e cotas. Ao atingir limite gratuito, parar esse provedor e usar alternativa local/permitida.

- Superpowers e Context7 conectados pelo usuário nesta conta. Consultadas referências públicas oficiais https://github.com/obra/superpowers e https://github.com/upstash/context7 . Usar diagnóstico sistemático, documentação versionada, verificação antes de declarar conclusão, delegação isolada e testes proporcionais. O catálogo de ferramentas desta sessão ainda não expôs chamadas específicas dos plugins nem executor de subagentes; não alegar execução de agentes/skills específicas sem evidência. Usar Context7 diretamente assim que suas chamadas estiverem disponíveis.
- Codex: https://chatgpt.com/codex ; apenas uso incluído no plano, sem créditos extras. Aider local é alternativa candidata. Não reativar Railway/OpenHands remoto bloqueado por quota nem Huawei/Hawaii. Não introduzir serviços pagos no aplicativo.
- Reutilizar quatro perfis existentes em .agents/agents/: continuity-auditor, audio-benchmark-auditor, test-regression-auditor, trust-security-auditor. Delegação exige executor conectado, ID da tarefa, SHA, escopo, workspace, custo/licença, evidência e resultado. Um integrador/escritor; auxiliares read-only ou diff isolado; sem push concorrente, merge ou mudança de main/Equipe/Android/APK/DeX.
- Tarefa Codex preparada (não executada): auditar read-only no SHA verde mais recente, após confirmar Actions, o fluxo AiPreparationCoordinator, caller vocal→instrumental, identidade/cache, independência de fontes, prioridade/cancelamento, clock, projeção e testes existentes; retornar paths, lacuna mínima e proposta de validação real. Não alterar arquivos nem reexecutar testes verdes. Auditoria UI separada: selecionar Assistente IA, conferir FlaUI, branding e layout, sem redesenhar. Não inventar outro motor.
- Sincronismo é caminho crítico; criação visual não bloqueia sua entrega. Ao Vivo > Próxima Música > Pedidos, um coordenador, antecedência 1 segundo, 1–10 linhas, ocorrências sem duplicação indevida, preservar tempos aprovados, revisão/abstenção quando identidade/consenso insuficientes. Nenhuma promessa de precisão para todas as músicas sem evidência.
- Registrar decisões no roadmap existente e checkpoint/memória, não criar fases artificiais. Tecnologias candidatas só entram após benefício mensurável, versão/hash, licença do código/pesos, ausência de cobrança obrigatória, teste de hardware real e fallback. Engenharia reversa somente de código/interfaces autorizadas, sem contornar DRM ou acessos. Não publicar letras, áudio privado ou credenciais.

> Protocolo obrigatório de agentes: este arquivo é a primeira leitura. O checkpoint operacional atual é `docs/LYRAVOXEN_CURRENT_STATE.md`; confirmar o HEAD e Actions antes de confiar em qualquer snapshot histórico.

## PROTOCOLO ANTI-ERRO E PROATIVIDADE V2 — obrigatório (13/12/2026)

Esta seção reforça, não substitui, as regras existentes. Em conflito operacional, prevalecem a ordem explícita mais recente do usuário, o escopo autorizado e o estado observado no GitHub. Não reabrir os marcos históricos apenas porque há documentação antiga.

1. **Pré-voo com evidência antes de editar:** conferir branch/HEAD real, Actions recentes (SHA, run, conclusão, jobs, logs e artefatos), última versão verde, estado compacto, AGENTS, memória, fila e inventário de símbolos/call sites/testes. Se não houver acesso, declarar a lacuna e não inventar. Registrar objetivo, causa comprovada ou hipótese rotulada, ativos reaproveitados, paths planejados, plano de testes e evidências no registro `LYRAVOXEN_PREFLIGHT_V2` do estado compacto.
2. **Anti-repetição:** identificar cada teste por cenário, SHA, ambiente e resultado. Reutilizar evidência verde do mesmo escopo; não pedir ao usuário nem disparar novamente um teste já concluído sem causa. Repetir somente por diff que afete cobertura, regressão comprovada, ambiente distinto necessário, resultado inconclusivo ou falha transitória demonstrada. Distinguir rerun manual desnecessário de gates automáticos do novo SHA; não desabilitar gates para economizar.
3. **Anti-solução duplicada:** pesquisar implementação, contratos, testes, dependências, projetos linked-source e call sites antes de propor novo motor, workflow ou agente. Reutilizar/estender primeiro. Só criar alternativa com insuficiência demonstrada, licença, compatibilidade e critério mensurável.
4. **Proatividade com limites:** diante de bloqueio, coletar log/erro real, buscar causa e alternativas oficiais/open source, avaliar custo/licença/hardware, escolher menor solução reversível; trabalhar nas frentes independentes read-only enquanto CI roda. Não pedir permissão para ações já autorizadas; não contratar serviços nem iniciar agentes não conectados. Um escritor; auxiliares auditam isoladamente e entregam evidência, não commits concorrentes.
5. **Pré-push e revisão adversarial:** conferir diff completo, tipos/APIs e eventos contra SDK real, build/testes direcionados quando disponíveis, preservação de testes/fixtures legados, lista de paths e exclusões. Não tocar main, Equipe, Android/APK/DeX, credenciais, dados locais ou telas estáveis; qualquer ajuste transversal deve ter necessidade objetiva e preservar comportamento. Não forçar push, não apagar histórico.
6. **Uma execução coerente:** validar lease do HEAD, conferir ausência de CI ativa, agrupar correção + regressão necessária em um commit de implementação. Registrar pré-voo em Markdown antes do código conforme protocolo original (Markdown não dispara Windows build). Não disparar compilação apenas para status/documentação; não multiplicar lotes nem tarefas que não bloqueiam a entrega.
7. **Falha:** não repetir sem diagnóstico. Ler etapa/log de causa raiz; corrigir somente o necessário; se for falha transitória comprovada no mesmo SHA, rerun apenas do job falho quando suportado. Não enfraquecer teste nem mascarar erro. Se mesma falha reaparecer, revisar hipóteses/contrato antes de novo push.
8. **Aceite:** distinguir implementado, publicado, CI em execução, CI aprovado e aceite real. Consultar SHA/run terminal, jobs e artefatos; CI/fixtures não são sincronismo musical. Não elevar 5/9 por correções de UI/CI. Não abrir novas fases por melhorias opcionais. Registrar próximo bloqueio e ação concreta no estado compacto, mantendo memória cronológica.
9. **Controle automatizado:** evoluir `tests/continuity_guard.py` (já integrado ao CI), sem criar segundo sistema. Validar registro estruturado e casos negativos; é um controle de consistência, não prova de que agente consultou fontes. Revisão de escopo, logs e evidência continuam obrigatórias.
10. **Relato curto e verificável:** CONFERE = ação, arquivos/SHA, run e resultado real, 5/9 enquanto não houver nova prova, bloqueio e próximo passo. Nenhuma promessa de atividade fora da sessão sem automação confirmada.

# Protocolo obrigatório de comunicação e colaboração — 12/12/2026

## CHECKPOINT OPERACIONAL ATUAL — 12/12/2026 (supersede estados históricos abaixo)

- Branch: `feature/ai-sync-original-left` (Principal). HEAD atual antes deste registro: `789418339f04ab5b63c20ddc7a55303cd54332b6`; último código funcional validado: `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`.
- Execuções baseline 1–5/9 concluídas: (1) #3925 / run `49037683517` / SHA `b41affb0e985b99732a593497a3d56677ed76aab` SUCCESS; (2) loader 14B.1b — #3929 / run `49039392877` / SHA `04bf97111eb2fe51d1058f98234cac79be954bf4` SUCCESS; (3) trust host fail-closed — #3930 / run `49040118408` / SHA `291dae0d7ca7fc1a49cbbfbb416d91a991e128dc` SUCCESS; (4) mapper assinado review-only — #3931 / run `49040755164` / SHA `7076df637aa8e551bfb659d4ca96c690859d41f3` SUCCESS; (5) diagnósticos por ocorrência — #3932 / run `49041425508` / SHA `0d0369e6b3c8f833b82019e496b6d2fe2304fb15` SUCCESS. Cada run foi terminal e 6/6.
- Execuções 6–9 pendentes: (6) primeiro alinhamento real em corpus PT-BR autorizado; (7) calibração/holdout com erros medidos; (8) benchmark físico Intel i5 e Xeon; (9) aceite ponta a ponta Principal/Holyrics.
- Busca da Library por WAV/MP3/FLAC/M4A/OGG nesta retomada não encontrou arquivos de áudio. Issue #162 atualizada com o resultado e com o requisito de três pares vocal/instrumental, letras, direitos/consentimento, duas anotações independentes, adjudicação e holdout. Nenhum áudio foi baixado ou publicado.
- CoVox não substitui os pares de transferência vocal→instrumental e sua licença CC BY-NC-SA é não comercial; MSingers ainda carece de confirmação de licença e do formato de par equivalente. Não presumir elegibilidade.
- A UI Principal já produz diagnóstico unsigned via `VocalPlaybackIncrementalSessionOrchestrator`; o mapper e a composição host-side confiáveis permanecem deny-all até manifesto/signer e trust anchor legítimos provisionados. Não contornar essa fronteira.
- Score acústico permanece 92/100; CI/fixtures não contam como sincronismo real. Não aumentar o total de nove execuções nem declarar 6/9 sem a execução real.
- Próxima ação executável sem dados: preparar intake privado/reprodutível e verificar formatos/identidades; assim que corpus elegível estiver disponível, executar 6, medir, corrigir e então 7–9. Hardware real continua necessário para 8.


- Responder ao usuário em português brasileiro, com objetividade e foco na execução. Ação primeiro; evitar rodeios, explicações longas, promessas e status narrativo sem resultado.
- Em cada progresso, encerrar a atualização com **CONFERE**: ação executada, arquivos/commit, CI/run e resultado realmente observado, contador 0/9–9/9 e próximo bloqueio concreto.
- Distinguir validação parcial de CI terminal. Não contar execução antes de todos os gates pertinentes e logs finais serem conferidos.
- Não pedir novo comando ou autorização para a sequência já autorizada. Continuar enquanto houver ação segura e útil.
- Não afirmar que agentes externos estão ativos sem sessão real observável. Preparar agentes no repositório não equivale a tê-los executando.
- Colaboração multiagente: um único implementador escreve na branch autorizada; agentes auxiliares são revisores/auditores read-only. Não permitir commits concorrentes nem edição dos mesmos arquivos.
- Incorporar críticas do usuário como regra operacional: reduzir retrabalho, não duplicar motores/testes, reutilizar implementação existente e não expandir o escopo de entrega.


## 13/12/2026 — Comando de produto: automação automática de letra para playback — prioridade máxima

- Estado inicial informado/confirmado: Windows build #3982 (run `49118428030`, SHA `fd66ca93d321fa09679a6b638aad6ca2f75f3712`) e #3983 (run `49119349562`, SHA `7f6ed541d27c456c7316fe910e4c71af19b46c9a`), ambos SUCCESS. Os dois commits alteram somente `tools/Lyravoxen.BenchmarkRunner/Program.cs`; não contam como alteração funcional de produto.
- Usuário determina pausar Benchmark Runner, holdout e certificação agora. Não abrir, executar ou evoluir esses fluxos até nova instrução explícita. Manter arquivos, corpus, assinaturas e demais marcos 6–9 intactos.
- Objetivo de produto: ao carregar link no Ao Vivo, confirmar a Próxima música ou receber pedido, automatizar identificação de título/intérprete, busca da biblioteca e LRCLIB/fontes já integradas e, quando necessário, alinhamento via Gemini. Para playback, obter tempos no instrumental e projetar cada bloco 1,0 segundo antes, respeitando 1–10 linhas por bloco. Música atual tem prioridade sobre preparação e pedidos.
- Estados de UI obrigatórios: Procurando, Sincronizando, Conferindo, Pronta ou Revisar. Sem letra encontrada, tentar a versão cantada e manter Revisar. Guardar a versão anterior e persistir resultados por VideoId. Controles manuais permanecem como emergência.
- Critério de confiança: "Pronta" exige duas fontes independentes concordantes com diferença máxima de 1,5 s. Resultado único, sem letra, identidade ambígua, sem áudio/playback matching, ou sem confiança independente fica "Revisar". Nunca rotular execução de benchmark/CI como aceite acústico.
- Segredos Gemini: chave em arquivo local sob LocalApplicationData, nunca em código, GitHub, logs, commits ou backup remoto. Campo de configuração e ação Testar devem validar sem expor a chave.
- Ordem de gatilhos: Ao Vivo > Próxima música > Pedidos; enfileirar/serializar trabalho de baixa prioridade e cancelar ou invalidar resultados obsoletos ao trocar a faixa.
- Escopo de edição autorizado: somente layout/splash existentes (não fazer neste lote), timeline/projeção e fluxo de produto na Principal desta branch. Não alterar `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX nem layout Equipe.
- Criado backup de branch antes das alterações: `backup/pre-gemini-live-automation-2026-12-13`, apontando para o HEAD anterior à implementação.
- PRs em rascunho, sem merge; só afirmar revisão externa quando houver resultado observável. ChatGPT é o único escritor. Não afirmar que Codex/Claude/Antigravity/Railway foi executado sem evidência na sessão.
- Cada lote exige alteração de código de produto em `src/`, uma compilação e registro do resultado. A existência de APIs Gemini ou configuração local não prova alinhamento de áudio. Nunca remover fail-closed, trust anchors ou exigir menor do que duas fontes independentes.

## 11/12/2026 — Reutilizar trust anchor existente (não criar segundo trust store)

- O repositório já possui o contrato de trust de engines 14A: `SignedAlignmentEngineTrustProvider` e `MVocalToolkitTrustedHostComposition.TryCreate(... hostPublicTrustAnchors ...)` recebem anchors públicos provisionados pelo host, validam manifestos assinados, hashes, licenças, validade e revogação.
- `SignedAcousticAnchorPairEvidenceTrustProvider` recebe o mesmo tipo de mapa `IReadOnlyDictionary<string,string>` de chaves públicas confiáveis. Portanto, **reutilizar a mesma origem host-provisioned de 14A**; não criar um segundo trust store, nova PKI ou serviço de chaves equivalente.
- A lacuna continua sendo: não há trust anchors de produção provisionados (documento 14A confirma), e `AcousticAnchorCandidateProducer` não assina o artefato. É necessário que um engine/worker confiável emita assinatura sobre o artefato e que o host já confie legitimamente na chave desse engine.
- O caminho mínimo futuro é estender o worker/engine independente que já tenha manifesto 14A confiável para assinar sua própria evidência acústica; o host passa a mesma chave pública ao provider de evidência e ao trust de engine. Não permitir que o app assine seus próprios candidatos e os apresente como evidência independente.
- Reusar o que já existe: contrato de manifesto 14A, hostPublicTrustAnchors, SignedAlignmentEngineTrustProvider, MVocalToolkitTrustedHostComposition, AcousticAnchorEvidenceArtifactValidator, SignedAcousticAnchorPairEvidenceTrustProvider e VocalToInstrumentalAnchorMapper. Não duplicar nenhum desses componentes.
- Critério para seguir: manifesto real assinado por autoridade legítima + trust anchor provisionado pelo host + worker independente capaz de assinar o artefato produzido a partir dos dois WAVs + teste real com gravação autorizada. Até lá, mapper deve abster-se.

## 11/12/2026 — Auditoria objetiva do bloqueio de confiança vocal → instrumental

- `AcousticAnchorCandidateProducer.ProduceFromFrames` chama `PlaybackReferenceAlignmentService.AlignSegments` e produz um artefato **não assinado**, com reason `candidate_artifact_requires_external_signature_and_human_review`. O próprio produtor declara que não assina confiança, não cria `WordCue` e não autoriza projeção.
- `SignedAcousticAnchorPairEvidenceTrustProvider` não cria nem descobre uma chave confiável: seu construtor exige um dicionário `trustedPublicKeysBase64` fornecido pelo chamador, valida chaves ECDSA e verifica assinatura/expiração/revogação.
- `VocalToInstrumentalAnchorMapper.Map` bloqueia sem provider confiável e exige pelo menos três âncoras com proveniência assinada, sessão consistente, hashes dos dois áudios e monotonicidade. Quando aceita, retorna somente `MappedForReview`; nunca aplica automaticamente.
- O teste `AcousticAnchorEvidenceContractTests` gera uma chave ECDSA efêmera chamada `test-ephemeral` em memória. Isso prova o contrato criptográfico, não existe signer/keystore de produção.
- A UI Principal chama `VocalPlaybackIncrementalSessionOrchestrator` para o fluxo diagnóstico vocal→instrumental e exibe artefato UNSIGNED/NeedsReview. Não chama `VocalToInstrumentalAnchorMapper.Map/MapWithArtifact` com evidência assinada nem instancia `MVocalToolkitTrustedHostComposition`/`AutonomousAlignmentOrchestrator` confiável; portanto a transferência continua diagnóstica, não uma integração confiável de produção. Não afirmar que cues/projeção estejam habilitadas.
- Bloqueio real: falta decidir e implementar uma origem de confiança legítima (signer independente + provisionamento de chave pública confiável ou um processo explícito de enrollment local). Não colocar chave privada no repositório, não confiar automaticamente em chave autogerada, não reutilizar chave de teste e não reduzir a exigência para fazer a UI parecer funcional.
- Opção técnica para avaliação, ainda **não aprovada/implementada**: worker de evidência separado, com chave privada protegida pelo Windows CNG/DPAPI e public key fingerprint pinning/enrollment explícito. Isso comprovaria integridade/proveniência local, mas não equivaleria a validação acústica independente; para independência acústica ainda é necessário comparar engines/âncoras reais e revisão humana.
- Próximo passo seguro: pesquisar uma raiz de confiança compatível com execução offline, documentar ameaças/rotação/revogação e propor o menor desenho que preserve abstenção. Não criar outro mapper nem chamar fixture sintética de prova.

## 11/12/2026 — Registro integral da origem do retrabalho (relato do usuário)

- O usuário afirma que esta é a **segunda vez que o projeto é montado**, e atribui ao assistente os retornos indevidos ao início. Registrar como relato e reclamação explícita do usuário, não apagar nem suavizar.
- Falhas apontadas: o assistente não foi proativo na pesquisa de tecnologias/agentes; o usuário precisou trazer nomes de ferramentas e tecnologias; testes e implementações foram duplicados entre Principal e Equipe; decisões anteriores de manter Equipe congelada e copiá-la somente ao final não foram respeitadas de forma consistente; isso gerou retestes, retrabalho e reinícios.
- Responsabilidade operacional do assistente: antes de cada ação, consultar branch, retomada, memória, AGENTS e inventário do código; verificar se trabalho/serviço/teste já existe; preservar commits e evidências; não recomeçar do zero; não pedir ao usuário que redescubra ferramentas.
- Regra de layout: Principal é a única implementação e fonte de verdade. Equipe permanece congelada; no encerramento, copiar a Principal seletivamente para Equipe e alterar somente o lado/posição dos botões conforme a decisão do usuário. Não manter duas suítes ou motores equivalentes.
- Regra de lote: não inventar novos números de fase/lote para prolongar a engenharia. Só abrir trabalho quando houver bloqueio de entrega reproduzível; consolidar e encerrar o que já atende ao critério.
- Regra de confiança: o usuário pode propor tecnologias/agentes, mas o assistente deve pesquisar alternativas por iniciativa própria. Nenhuma ferramenta candidata vira ativa sem instalação/conexão, execução observada e evidência. Nenhuma sugestão do assistente vira decisão do usuário sem confirmação.
- A finalidade deste registro é impedir repetição dos erros que, segundo o usuário, causaram a segunda reconstrução.

## 11/12/2026 — Ferramentas auxiliares: elegibilidade real, agente Huawei e execução isolada

- O usuário relatou que o agente **Huawei** enviou notificações, mas não funcionou, e determinou que não fosse usado. A grafia “Hawaii” em mensagens/transcrições anteriores refere-se ao mesmo nome, não a outro agente. Não usar Huawei/Hawaii até nova autorização expressa.
- O usuário autorizou agentes auxiliares quando gratuitos ou dentro de cotas já autorizadas; ChatGPT continua como executor principal. Agentes auxiliares devem atuar em auditoria, pesquisa, revisão, segurança, testes e documentação, sem editar simultaneamente os mesmos arquivos.
- **Codex**: o plano ChatGPT Go inclui acesso limitado ao Codex; Codex Cloud não está incluído no Go. Não prometer tarefas Cloud. Quando iniciado pelo usuário no app/CLI local do Windows, usar worktree isolado e ler AGENTS.md automaticamente. Referência: https://help.openai.com/pt-br/articles/11369540-using-codex-with-your-chatgpt-plan
- **Antigravity CLI (`agy`)**: candidato prioritário de agente auxiliar gratuito para contas Google individuais. O plano Individual tem quota básica significativa, renovada semanalmente (não há número fixo público de solicitações/dia); suporta agentes paralelos em background, subagentes, navegador, tarefas agendadas e CLI local no Windows 10/11. `agy usage` consulta a quota. Usar apenas a quota gratuita, sem overages pagos; Remote Agents em nuvem exigem Google AI Pro/Ultra. O Antigravity carrega automaticamente AGENTS.md e GEMINI.md; este arquivo GEMINI.md importa as regras canônicas. Referências: https://antigravity.google/docs/plans/ ; https://antigravity.google/docs/cli/commands/usage/ ; https://antigravity.google/docs/rules/ ; https://antigravity.google/download
- **CodeRabbit OSS**: revisor independente de PRs; reviews gratuitas em repositórios públicos, incluindo este repo público, após instalação/autorização da GitHub App. Não é implementador e não está ativo até a instalação. Referência: https://www.coderabbit.ai/oss
- **GitHub Copilot Free**: pode oferecer agente/CLI local com uso limitado; Copilot cloud agent e atribuição de tarefas em nuvem não estão incluídos no plano gratuito. Tratar como fallback, não duplicar o papel do Codex. Referência: https://github.com/features/copilot/plans
- **Aider, Cline e Kilo Code**: clientes open-source/gratuitos, mas inferência pode ser cobrada. Só usar com modelo local ou rota explicitamente gratuita e limite de custo zero. Não inserir API keys pagas. Referências: https://github.com/Aider-AI/aider ; https://cline.bot/pricing ; https://kilo.ai/pricing
- **Qodo**: não tem plano gratuito permanente; trial de 14 dias seguido de planos pagos. Excluir da rotina por não atender à restrição de custo. Referência: https://www.qodo.ai/pricing/
- **Railway/OpenHands**: suspensos para Lyravoxen por decisão do usuário devido ao limite de tokens/quota; não reativar nem criar automações.
- Padrão de colaboração selecionado: ChatGPT integra e controla escopo; Codex local implementa quando estiver efetivamente conectado; Antigravity CLI (`agy`) executa pesquisa/auditoria com subagentes em modo read-only por padrão ou tarefas isoladas em worktrees separados; CodeRabbit revisa PR quando instalado; GitHub Actions fornece CI oficial. Nunca permitir dois agentes escritores sobre o mesmo arquivo/branch ao mesmo tempo. Nenhum agente é considerado ativo antes de conexão, execução observável e evidência.
- Não exigir do usuário que escolha ferramentas técnicas a cada etapa. O assistente pesquisa, compara custo/licença/limites, seleciona opções compatíveis e só pede a ação humana indispensável para login/instalação/autorização que não pode executar por conta própria.

## 11/12/2026 — Continuidade reforçada, reclamação do usuário e política de ferramentas

### Reclamação e responsabilidade do assistente
O usuário reiterou sua indignação com a reconstrução repetida do projeto, falta de proatividade, dependência das ideias/ferramentas trazidas por ele, duplicação de testes Principal/Equipe, retrabalho e sequência de lotes sem encerramento. A reclamação inclui que o usuário precisou identificar tecnologias, agentes e procedimentos que deveriam ter sido pesquisados pelo assistente. Isso deve ser tratado como requisito permanente de condução e qualidade, não como um pedido para gerar mais checklists ou fases.

### Decisões do usuário que permanecem vinculantes
- Não reiniciar o Lyravoxen nem repetir trabalho aprovado.
- Desenvolver e validar somente em `feature/ai-sync-original-left`; `feature/ai-sync-equipe-right` permanece congelada até a cópia final da Principal, mudando exclusivamente a posição da navegação lateral.
- Não tocar `main`, Android/APK/DeX, layouts protegidos, player, timeline/cues ativos, projeção ou fallback sem necessidade comprovada e autorização.
- Não duplicar serviços, engines, adapters, testes ou pipelines entre Principal e Equipe.
- Não usar Railway/OpenHands neste projeto enquanto a suspensão por limite de tokens/custo permanecer vigente. Não reativar automações, criar novas execuções ou consumir essa quota sem autorização explícita.
- Não usar Hawaii. Não alegar que agentes externos estão trabalhando sem tarefa ativa, acesso ao repositório, branch/workspace isolado e evidências.
- Assistente é o executor principal nesta sessão: pesquisar, auditar, implementar/revisar, ler logs, corrigir e registrar. Agentes externos são auxiliares apenas quando realmente conectados e elegíveis; nunca transferir ao usuário a obrigação de descobrir ferramentas.
- Distinguir sempre pedido/decisão do usuário, proposta do assistente ainda não aprovada e implementação efetivamente verificada.

### Ferramentas e tecnologias — estado real, não presumido
- GitHub MCP está conectado para ler e atualizar a branch autorizada; GitHub Actions executa os gates oficiais. Actions é CI, não agente autônomo de programação.
- Codex Cloud é candidato prioritário para tarefas de codificação em workspace isolado/reutilizável; não está confirmado como conectado nesta sessão. Não declarar execução nem presumir elegibilidade do plano. Configurar somente quando a integração estiver disponível e o ambiente do repositório puder ser publicado.
- GitHub Copilot Coding Agent é candidato para issues/PRs isolados; não está confirmado como conectado/elegível nesta sessão.
- Claude Code, Kilo Code, Cline, Aider e OpenCode são candidatos catalogados, não workers ativos. Gemini CLI antigo não é a opção gratuita individual desde 18/06/2026; não o confundir com Antigravity CLI (`agy`). Não instalar, pagar ou conceder credenciais sem consentimento e verificação de custo/limite.
- OpenHands SDK/Agent Server é uma alternativa técnica para orquestração self-hosted; a infraestrutura Railway existente está suspensa para este projeto, então não iniciar sua utilização por esse caminho.
- Ferramentas de áudio já catalogadas devem ser reutilizadas antes de adicionar dependências: WhisperX, MFA (validar PT-BR cantado), mVocalToolkit, Qwen3-ASR, Whisper.NET, FFmpeg, librosa, DTW/chroma, mir_eval e sampler psutil existente. Não reintroduzir stable-ts arquivado; revisar licença AGPL antes de Essentia.
- Para reduzir retrabalho: inventário de símbolos/serviços/testes antes do patch; testes específicos do diff; reutilizar gates verdes; paralelizar somente tarefas independentes em workspaces isolados; nenhuma redução de thresholds/cobertura.

### Correção do mapa vocal → instrumental
- `VocalToInstrumentalAnchorMapper` já existe e mapeia `WordCue` para revisão; `AcousticAnchorCandidateProducer` e `SignedAcousticAnchorPairEvidenceTrustProvider` também existem.
- A interface Principal executa atualmente o caminho diagnóstico de chroma/segmentos, mas não chama o caminho com evidência assinada e trust provider.
- A lacuna é integração da rota existente, não criação de outro mapper, outro serviço equivalente ou outra suíte.
- O mapper exige pelo menos três âncoras com evidência independente, hashes vinculados aos dois WAVs e provedor que confie na assinatura. Sem trust anchor externo legítimo, deve bloquear/abster-se. Chave autoassinada local não pode ser apresentada como confiança independente.
- Manter NeedsReview; nunca aplicar automaticamente cues à timeline/projeção ativa.

### Critério de encerramento e anti-expansão
Não criar novos números de lotes/fases por descoberta acessória. Uma pendência só entra no caminho crítico se bloquear um dos critérios de entrega já definidos em AGENTS.md. Após os critérios de software, congelar funcionalidades e passar para validação operacional/aceite, registrando dependências externas objetivas (corpus autorizado, trust anchor, anotações independentes, holdout e hardware). Não inventar percentuais; score acústico permanece 92/100 até avaliação real.

## 11/12/2026 — Correção obrigatória de condução: anti-retrabalho e fechamento

### Reclamação registrada do usuário
O usuário relata que o projeto foi reconstruído pela segunda vez por falhas de continuidade e condução do assistente; que precisou trazer ferramentas, tecnologias e ideias que deveriam ter sido pesquisadas proativamente; que houve duplicação de testes entre Principal e Equipe, retrabalho e revalidações sem necessidade; e que a sequência de lotes 14, 15, 16, 17 parecia não terminar. A ordem original da Equipe é cópia final da Principal, mudando somente a posição da navegação lateral. Esta reclamação é um requisito permanente de processo, não uma solicitação para abrir mais lotes.

### Protocolo vinculante a partir deste registro
1. **Não reiniciar nem replanejar o projeto do zero.** Antes de qualquer ação, ler este checkpoint, AGENTS.md, os registros de continuidade, o histórico de commits e os gates já aprovados.
2. **Principal única durante o desenvolvimento:** somente `feature/ai-sync-original-left`. A branch `feature/ai-sync-equipe-right` permanece congelada até a cópia final da Principal; não portar nem testar cada lote nas duas variantes. Na cópia final, mudar somente a posição da navegação lateral.
3. **Uma implementação e uma fonte de testes para a lógica compartilhada.** Não criar cópias de testes/serviços só para Principal e Equipe. Testes de layout são específicos; testes do motor compartilhado são executados uma vez na Principal.
4. **Inventário obrigatório antes de codificar.** Pesquisar símbolos, serviços, adapters, runners, fixtures, testes, workflows, documentos, commits e artefatos existentes. Se o ativo já existe e passou no gate correspondente, reutilizá-lo. Nova implementação equivalente é proibida sem prova de insuficiência.
5. **Testes proporcionais ao diff.** Executar primeiro o teste direcionado à alteração. Executar dependências afetadas e a CI consolidada somente nos marcos de integração/aceite. Em falha, ler o log e corrigir a causa raiz; não repetir testes verdes nem reiniciar toda a suíte por conveniência. Reexecutar apenas job falho quando a falha for transitória e o código não mudou.
6. **Sem expansão automática do escopo.** Não criar novos números de lotes, fases, checklists ou tecnologias para manter o projeto em andamento. Uma pendência só entra no caminho crítico se bloquear um critério de entrega definido abaixo. Melhorias opcionais ficam fora do caminho de entrega.
7. **Critérios de encerramento do desenvolvimento Principal:** (a) build e artefatos Windows x64/portable/installer; (b) inicialização e smoke UI Principal; (c) fluxo de sincronização real ligado ao caller do produto, sem adapters simulados contados como execução real; (d) validação acústica em gravações PT-BR autorizadas com referência independente, duas anotações e holdout, incluindo mediana/P95/máximo/drift/cobertura/abstenções; (e) transferência vocal→instrumental demonstrada; (f) teste operacional em ambiente real autorizado. O item (a)-(b) permite começar teste controlado do pacote; não prova (c)-(f).
8. **Fechamento não significa inventar requisitos.** Se os critérios de software estiverem atendidos, congelar novas funcionalidades e entregar para execução/aceite. Se faltar corpus, autorização, anotação ou hardware, registrar como dependência externa objetiva, sem transformar isso em uma série infinita de lotes de código.
9. **Agentes e ferramentas só contam quando executaram.** Antes de delegar, confirmar repositório, branch, permissões, workspace isolado e tarefa. Exigir diff, comandos, logs e resultado. Não alegar que agente está ativo sem tarefa em execução. Não usar Hawaii.
10. **Responsabilidade do assistente:** pesquisar e selecionar ferramentas compatíveis sem exigir que o usuário as descubra; reduzir retrabalho; distinguir requisito do usuário de sugestão; não pedir comandos para ações que já estejam autorizadas; não prometer atividade após o encerramento da sessão.

### Situação técnica confirmada nesta retomada
- #3778 / run `48908231943` / commit `c42e344f1060def5d9fcbca7d0fde767bd56d482`: **SUCCESS**, status terminal concluído, 6/6 jobs (Sync Ubuntu, Playwright, Sync Windows, Cloud Worker, build Windows e FlaUI Principal).
- Artefatos publicados: Windows x64 `16588165394`; installer `16588135424`; portable `16587134563`. SHA-256: x64 `a9aa5e8aa3b4d2e8faf9c61d1f0081957b89000891b826b033424b013b59e975`; installer `f253f7556d9ebe4021f2b8e0d7761b6560484f7493aef8453d38838d22b1d80e`; portable `6c7c93b4ef960ec69af7e0d9e7f7c6ad436be10e3349cd77a0433590b103a55e`.
- #3778 conclui a validação automatizada de 14E.2c. O teste agora espera o código de erro específico `instrumental_duplicate_content_hash`. Isso confirma validação de manifesto/CI; não prova sincronismo acústico real.
- #3775–#3777 foram corrigidos por expectativas de teste que não correspondiam ao comportamento real do validador: asset ausente retornava `vocal_asset_unreadable`; hash duplicado retornava `instrumental_duplicate_content_hash`. Evitar novas asserções especulativas; inspecionar resultado real antes de fixar expectativa.
- A auditoria do validador mostrou que `RightsReference` e `ConsentReference` são atualmente verificados apenas como campos não vazios. Isso não constitui trust anchor nem prova documental de direitos. Não abrir outro lote só para acrescentar campos artificiais; a evidência real deve vir de corpus autorizado e documentação verificável.
- Score acústico continua 92/100. Nenhum aumento por CI verde.
- Estado do agente: o projeto Railway `Lyravoxen Night Engineering` contém serviço OpenHands implantado de `dektionstudio/railway-template-images`, branch `main`, sem conexão comprovada ao repositório Lyravoxen. As automações Railway de engenharia Principal-first e auditoria Equipe estão desativadas. Portanto, nenhum agente externo está comprovadamente executando agora; não declarar o contrário. Hawaii continua proibido.
- Próxima ação operacional: tratar o pacote Principal do #3778 como build disponível para teste controlado; consolidar somente lacunas de execução real já identificadas, sem abrir novas fases artificiais. Equipe permanece congelada.

# Lyravoxen — instruções obrigatórias para agentes

**Este arquivo é a primeira leitura obrigatória em qualquer tarefa deste repositório.** Não comece a investigar, propor alterações, editar código, responder sobre o estado ou executar tarefas com base apenas em memória da conversa.

## 1. Protocolo de continuidade — executar antes de qualquer trabalho

Leia nesta ordem:
1. `AGENTS.md` (este arquivo).
2. `.github/copilot-instructions.md`, quando a tarefa envolver agente Copilot.
3. `MEMORIA_CONTINUA.md` — memória cronológica completa e decisões antigas.
4. `RETOMADA_ATUAL.md` — estado compacto mais recente e próxima ação.
5. `docs/RETOMADA_CONTINUIDADE_LYRAVOXEN_2026-12-01.md` — protocolo de retomada e proteção contra reinício de contexto; consultar sempre que existir.
6. `docs/HISTORICO_CADASTRO_LETRAS.md` — histórico técnico/funcional do cadastro de letras.
7. `docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md` — escopo aprovado para o trabalho atual.
8. Outros arquivos/relatórios/roteiros indicados pela retomada.

Se algum arquivo obrigatório não existir ou estiver indisponível, registre a lacuna e não invente o seu conteúdo.

## 2. Registro obrigatório antes de progresso

Antes de qualquer alteração de código, configuração, workflow, teste ou documentação que represente progresso:
1. Registre no histórico o pedido do usuário, a intenção desta etapa, a área que será alterada e os arquivos planejados.
2. Atualize a retomada com a etapa em andamento, pendências e próxima ação.
3. Atualize a memória contínua sem apagar ou reescrever o histórico anterior.
4. Faça o commit desses registros no GitHub **antes** do commit de implementação.

Após cada marco importante, registre resultados reais, arquivos/commits tocados, testes executados, erros, soluções, pendências e próximo passo. Nunca diga que registrou algo sem verificar o commit/arquivo no GitHub.

Todo Markdown novo ou substancialmente atualizado neste projeto deve começar com uma chamada curta para este protocolo, apontando para `AGENTS.md`; preserve o texto e os links históricos.

## 3. Escopo estrito e proteção contra regressões

- Uma solicitação para reconstruir uma aba não autoriza reescrever o aplicativo inteiro.
- Para a reconstrução do Cadastro de Letras, altere somente a aba `ManualSyncTab`, o código/serviços dedicados exclusivamente a ela, a área **Letras** do controle remoto, a página de Ajuda correspondente, testes diretamente ligados a essas funções e a documentação de continuidade.
- Não altere a aba **Próxima Música**, o player geral, biblioteca offline, Pedidos, temas, Bíblia, projeção geral, integração Holyrics compartilhada, navegação global ou outras abas. Se uma dependência exigir alteração fora do escopo, explique a necessidade e isole o menor diff possível antes de editar.
- Preserve tudo o que funciona. Não remova ou altere funções existentes por conveniência; só reorganize/substitua a experiência do Cadastro de Letras conforme a solicitação.
- Não mescle a branch de trabalho em `main` sem ordem explícita do usuário.
- Prefira mudanças pequenas, reversíveis e revisáveis. Compare a diff e os arquivos protegidos antes de concluir.

## 4. Requisitos do novo Estúdio de Letras

O usuário rejeitou a aba atual como complexa/disfuncional e determinou uma reconstrução do zero **desta aba**, não do Lyravoxen inteiro. Não tratar o layout anterior como aprovado.

Referências que devem ser pesquisadas e comparadas antes de projetar:
- FreeShow
- OpenLP
- ProPresenter
- EasyWorship
- WorshipTools Presenter
- CCLI SongSelect
- Letras.mus.br
- Holyrics

Pesquise primeiro documentação pública e código aberto. Diferencie:
- projeto open source e sua licença;
- aplicativo gratuito, mas proprietário;
- serviço/catálogo de conteúdo licenciado;
- site de letras sem licença de reutilização do conteúdo.

Reutilize código somente de repositórios públicos com licença compatível, preservando avisos/atribuições e obrigações da licença. Para software/serviços proprietários, use apenas pesquisa de comportamento e padrões de interação; não copie código, recursos protegidos, marca ou conteúdo protegido.

A experiência deve ser simples para operador durante culto/apresentação, com fluxo principal claro e progressivo: localizar/obter letra → organizar versos, refrão e repetições → sincronizar/projetar → revisar e salvar. Não exponha dezenas de botões simultaneamente. Não invente funcionalidades que não sejam viáveis/testáveis.

## 5. Controle remoto e Ajuda

- Toda função nova do Cadastro de Letras que seja utilizável/necessária pelo operador no telefone deve ter equivalente coerente na área Letras do controle remoto; não redesenhe ou altere outras áreas do controle.
- Atualize a Ajuda do Lyravoxen sempre que um fluxo, rótulo ou comportamento do Cadastro de Letras mudar.
- O controle móvel e a Ajuda fazem parte dos critérios de aceite da mesma mudança; não deixe para uma fase indefinida.

## 6. Qualidade e critério de conclusão

Não considerar trabalho concluído apenas porque o XAML parece compilável.
Exigir:
- build Windows completo;
- testes unitários/de integração do modelo, estrutura, importação/exportação, execução e sincronização relacionados ao editor;
- teste da página remota móvel;
- validação de Help coverage;
- revisão de diff para confirmar que abas/serviços não relacionados ficaram intactos;
- artefatos Windows/portable/installer gerados;
- roteiro claro dos testes manuais restantes, especialmente projeção Holyrics.

Se um build falhar, leia o log e corrija a causa exata. Não esconda falha com commit cosmético ou reinicialização desnecessária.

## 7. Regra de autoria e decisão

Identifique sempre:
- **Pedido do usuário**;
- **Sugestão do agente**;
- **Decisão aprovada**;
- **Decisão pendente/rejeitada**.

Uma sugestão do agente não vira requisito aprovado sem confirmação do usuário. Em dúvida, mantenha-a como proposta. Nunca apresente teste não executado ou recurso não implementado como concluído.


## 8. Regra permanente — Principal única durante desenvolvimento; Equipe por cópia final

**Regra superior aprovada pelo usuário em 11/12/2026.** Esta seção substitui as regras anteriores de desenvolvimento e testes em paralelo nas duas variantes. Leia também docs/PRINCIPAL_FIRST_FINAL_EQUIPE_COPY_PROTOCOL.md.

- O aplicativo foi originalmente criado como uma única versão Principal. A Equipe foi criada depois como cópia, mudando somente os botões da navegação lateral de um lado para o outro. O usuário confirma que essa cópia e compilação final já foram realizadas anteriormente.
- Durante TODO o desenvolvimento, implementar e validar exclusivamente em feature/ai-sync-original-left (Principal).
- Manter feature/ai-sync-equipe-right congelada até que todos os lotes e testes da Principal estejam concluídos.
- Não portar lote por lote, não implementar duas variantes em paralelo e não executar duas suítes/builds funcionais repetidos.
- Ao final, copiar a Principal concluída para a Equipe e alterar exclusivamente a posição da navegação lateral: abas, ícones e botões passam para o lado oposto. Não mudar funções, serviços, conteúdo, dimensões, proporções ou demais elementos.
- Após a cópia, executar na Equipe somente revisão de diff/layout, compilação final e verificação dos artefatos de entrega. Não repetir a suíte funcional completa já aprovada na Principal.
- Não alterar main, não fazer merge automático e não tocar Android/APK/DeX.
- Esta regra prevalece sobre checklists, comandos, documentos e instruções históricas que peçam implementação, portagem, CI ou testes funcionais duplicados nas duas variantes.

## REGRA PERMANENTE DE PROTEÇÃO DO QUE JÁ FUNCIONA — PRIORIDADE IA/SINCRONISMO (09/12/2026)

**Prioridade máxima do projeto:** tecnologias de IA ligadas à sincronização musical; integração funcional entre engines; aba Assistente IA / abas de IA e seus fluxos reais de execução, diagnóstico, comparação e validação. A implementação deve avançar pelo maior número de lotes possível por ciclo, sem sacrificar segurança, testes, licenças nem qualidade.

### Regra de não regressão — obrigatória antes de cada lote

1. **Não mexer no que está funcionando.** Nenhum lote pode substituir, remover, desativar, reconfigurar ou alterar comportamento aprovado de uma engine, serviço, aba, tela, integração, fluxo ou recurso existente sem necessidade técnica demonstrada e autorização expressa do usuário.
2. Antes de codificar, registrar no plano/retomada: (a) comportamento funcional atual que deve permanecer; (b) arquivos/serviços/API que serão tocados; (c) componentes explicitamente fora do escopo; (d) compatibilidade e efeitos colaterais previstos; (e) testes de regressão que demonstrarão que o comportamento antigo continua funcionando.
3. Implementações novas devem ser **aditivas e isoladas** sempre que possível: adapter/engine/plugin/pipeline novo, feature flag ou modo shadow, contrato versionado, diagnósticos claros e fallback para a rota estável já existente.
4. **Não substituir a engine principal nem mudar a seleção ativa por conveniência.** Não alterar prioridade, pesos, ordem, provider, modelo, runtime, licença ou configuração de uma engine existente sem evidência comparativa, gate de qualidade aprovado e autorização explícita.
5. Nunca remover fallback estável, modo offline, funcionamento local, armazenamento, histórico, sincronismo manual, operação atual da aba IA ou integração já validada para introduzir uma nova tecnologia. A rota anterior deve continuar disponível até a nova rota provar equivalência ou superioridade em testes relevantes.
6. Testes obrigatórios antes da implementação e após cada lote: baseline da rota atual; contrato/API; testes unitários/offline; integração/worker; regressão de UI/abas e build **somente na Principal**. A Equipe permanece congelada e não recebe portagem nem suíte por lote; recebe a cópia final e somente compilação/verificação de entrega. Para sincronismo musical, testar identidade exata de áudio/letra, PT-BR, palavras repetidas/seções, monotonicidade temporal, confiança lexical separada da acústica, mediana/P95/drift e holdout independente. Teste sintético não equivale a validação acústica real.
7. Se o diff alterar comportamento funcional existente não necessário ao lote, **parar e reduzir o escopo**; não aceitar o patch até o comportamento ser preservado. Em caso de dúvida, manter o comportamento atual e criar caminho novo em paralelo.
8. Não considerar sugestão do assistente como aprovação. Qualquer troca de engine/tecnologia, remoção de recurso ou mudança de comportamento requer confirmação expressa do usuário.
9. Alterações de Bíblia/Holyrics, taskbar, UI geral ou outros subsistemas ficam subordinadas à prioridade IA/sincronismo. Não podem atrasar, alterar ou quebrar engines, aba Assistente IA, abas de IA ou pipeline de sincronismo. Só tratar correção transversal se houver dependência comprovada e patch mínimo isolado.
10. Preservar o layout Principal durante o desenvolvimento. A Equipe permanece congelada; no encerramento, copiar a Principal e alterar exclusivamente a lateral (botões/abas/ícones) para o lado oposto, conforme docs/PRINCIPAL_FIRST_FINAL_EQUIPE_COPY_PROTOCOL.md.

### Checklist de autorização e proteção pré-implementação

- [ ] Baseline atual capturado e comportamento aprovado enumerado.
- [ ] Mudança nova isolada/aditiva; nenhum recurso atual removido ou desativado.
- [ ] Fallback e modo offline preservados.
- [ ] Engines existentes continuam configuradas e disponíveis.
- [ ] Plano de rollback e logs sem segredos preparados.
- [ ] Testes de regressão relacionados escolhidos e executáveis.
- [ ] Principal validada; Equipe congelada até a cópia final (sem testes/portagens duplicados por lote).
- [ ] Escopo e diferenças registrados na retomada e memória antes do commit funcional.

**Regra de aceite:** se não for possível demonstrar que o comportamento que já funciona foi preservado, o lote não está aprovado para implementação/merge. Preferir não implementar a arriscar regressão.

**Regra de continuidade:** a cada retomada, ler esta regra antes de executar qualquer lote. Não assumir aprovação implícita de mudanças propostas pelo assistente.


## 12. Aceleração paralela externa — leitura e execução obrigatórias

- Plano operacional: `docs/ACCELERACAO_PARALELA_AGENTES_E_DEVICE_FARMS_2026-12-11.md`.
- Catálogo: `docs/TESTING_E_AI_TOOLCHAIN_CATALOG_2026-12-10.md`.
- Em toda nova sessão, antes de iniciar trabalho, ler os dois documentos e verificar o checkpoint em `RETOMADA_ATUAL.md`. Não reiniciar o projeto.
- O GitHub é a fonte da verdade e o ledger de tarefas/evidências, mas não deve ser o único executor nem depender de uma única fila de CI. Sempre que houver integrações autorizadas, distribuir tarefas independentes por agentes/workspaces externos e testes por shards/runners paralelos.
- Agentes candidatos prioritários: OpenHands Automation + Agent Server/SDK (dispatcher persistente por schedule/webhook/evento), Codex Cloud, Claude Code e GitHub Copilot coding agent. Testes: Playwright workers/sharding, BrowserStack para web/mobile, VMs Windows independentes com FlaUI para WPF; Google Developer Device Platform Device Run/Sauce Labs somente no escopo mobile autorizado.
- **Persistência real exige configuração:** agente/serviço instalado, credenciais autorizadas, secrets, runner/VM e dispatcher ativo. Não afirmar que agentes continuam trabalhando entre conversas se isso não estiver configurado e confirmado. Se estiver ausente, informar o bloqueio e não simular execução.
- Cada tarefa externa precisa de escopo isolado, branch/worktree própria, arquivos delimitados, saída com diff, comandos, logs, SHA e artefatos. Integrador revisa antes de incorporar. Proibido merge automático ou acesso de escrita a `main`.
- Não disparar serviços pagos sem aprovação. Nunca armazenar tokens ou dados privados no Git.
- Meta solicitada de redução de ciclo: 80–90%. Perseguir com paralelismo real e medir contra baseline com a mesma cobertura; não prometer percentual não medido nem reduzir qualidade para alcançá-lo.
- Preservar as restrições de escopo e a regra Principal-first já definidas neste arquivo e em `RETOMADA_ATUAL.md`.


## 13. Registro operacional persistente de agentes e toolchain (11/12/2026)

- Leia obrigatoriamente `docs/REGISTRO_OPERACIONAL_PERMANENTE_AGENTES_E_TECNOLOGIAS_2026-12-11.md` em toda retomada, antes de delegar tarefas ou solicitar qualquer configuração ao usuário.
- O registro contém o inventário Railway/OpenHands, automação existente, modelo, trigger, permissões, bloqueio de escrita GitHub, IDs de tarefas, resultados verificáveis, patches ainda não publicados, tecnologias catalogadas e procedimento para projetos novos.
- Não duplicar automações ou agentes antes de consultar os existentes. Não afirmar conexão de BrowserStack/Sauce/Device Run/Codex/Claude Code/Copilot sem verificação atual.
- Registro histórico substituído pelo estado confirmado em 12/12/2026: automações Railway desativadas, quota/tokens indisponíveis e OpenHands suspenso. Não reativar, não recuperar tarefas antigas e não consumir créditos sem autorização expressa.
- Atualizar este registro, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md` após cada marco real.


## REGRA SUPERIOR DO USUÁRIO — PRINCIPAL ÚNICA DURANTE O DESENVOLVIMENTO (11/12/2026)

Esta regra substitui a seção 8 deste arquivo e qualquer política/checklist antigo que exija desenvolvimento, portagem ou testes duplicados nas duas variantes. Consultar docs/PRINCIPAL_FIRST_FINAL_EQUIPE_COPY_PROTOCOL.md.

- Implementar e testar todos os lotes exclusivamente em feature/ai-sync-original-left (Principal).
- Manter feature/ai-sync-equipe-right congelada até a conclusão integral do projeto.
- A Equipe é uma cópia da Principal criada originalmente depois do aplicativo. Ao final, copiar a Principal concluída para a Equipe e mudar somente a posição dos botões/abas/ícones da navegação lateral para o lado oposto. Não alterar funções, serviços, conteúdo, proporções ou demais layouts.
- Não portar nem testar cada lote nas duas branches. Não executar build/suíte funcional duplicados.
- Após a cópia final, executar somente revisão de diff/layout, compilação final e verificação dos artefatos da Equipe; reutilizar os resultados funcionais já validados na Principal.
- Registrar esta precedência em todos os novos comandos de retomada e instruções de agentes.
- O usuário informou que retirou a versão/execução de IA offline para economizar. Não reintroduzir IA offline, downloads de modelos ou runtimes sem nova autorização expressa.
- Reutilizar o catálogo e registro de agentes existentes; não duplicar agentes/automação, não presumir conexão ou execução sem evidência, e não repetir tarefas concluídas.


## 15. Matriz operacional de agentes (12/12/2026)
- ChatGPT: coordenador técnico nesta conversa, integrador e executor das operações permitidas via GitHub conectado. Não é processo persistente em background e não controla apps locais sem conexão explícita.
- CodeRabbit: instalado para jabesguitar/Lyravoxen; configuração observada: Automatic reviews ON, Incremental review ON, Code guidelines ON, Auto approvals OFF. Papel: revisão independente de PR; confirmar execução real quando houver PR elegível.
- Codex local: papel previsto de implementação/testes em worktree isolada; pendente de comprovação de instalação, login e abertura do workspace local.
- Antigravity: não operacional nesta conta Google; tela indicou inelegibilidade etária/idade não verificada. Não contornar. Só reconsiderar após elegibilidade legítima.
- GitHub Actions: CI oficial; último sucesso funcional conhecido #3779 (dd529a1). Build verde não é prova acústica.
- Railway/OpenHands: suspensos por limite de quota/tokens; não reativar.
- Não chamar ferramenta de agente ativo até autenticação, acesso, tarefa executada e saída observável. Não prometer execução entre conversas. Nunca alterar main, fazer merge, mexer em Android/APK/DeX ou na Equipe congelada.
- Próxima prioridade: integrar a evidência acústica unsigned ao fluxo incremental existente, preservando revisão humana; depois conectar a assinatura somente por signer externo confiável e trust anchor host-provisioned. Sem signer confiável e gravações autorizadas, manter abstenção e score acústico 92/100.

## 12/12/2026 — Matriz operacional unificada de agentes e delegação independente (precedência atual)

### Inventário e estado confirmado
| Ferramenta/agente | Papel permitido no Lyravoxen | Estado atual | Trabalho independente permitido |
|---|---|---|---|
| ChatGPT (esta conta) | Coordenador, arquitetura, auditoria, implementação/revisão via GitHub conectado e integração final | Ativo nesta conversa; GitHub MCP disponível | Conduzir tarefas de código nesta sessão; registrar SHA, diff, testes e CI. Não é worker persistente após o fim da conversa. |
| OpenAI Codex App/CLI local | Implementador auxiliar e subagentes locais; edição/testes em worktrees separadas | Instalado no Windows conforme confirmação do usuário; falta entrar com a conta ChatGPT e selecionar a pasta/repositório local. Ainda não há execução/diff do Codex observável nesta sessão. | Depois do login: auditar e implementar tarefas independentes em worktree própria, ler AGENTS.md e trabalhar exclusivamente na Principal. Não tocar nos arquivos/branch que o integrador estiver alterando. |
| CodeRabbit OSS | Revisão independente de PRs, qualidade e segurança | GitHub App instalada/configurada no Lyravoxen; Automatic reviews, Incremental review e Code guidelines ON; Auto approvals OFF. Nenhuma revisão de PR deste lote foi observada. | Revisar PR/diff elegível quando houver PR; não implementar nem aprovar automaticamente. |
| Google Antigravity / CLI agy | Auditoria read-only e subagentes locais em worktrees isoladas | App instalado/aberto, mas autenticação bloqueada por elegibilidade etária/idade não verificada da conta Google; não operacional. | Nenhuma tarefa até a elegibilidade ser resolvida legitimamente. Não contornar. |
| GitHub Actions | Executor de CI, testes paralelos e artefatos | Integrado e executando normalmente | Rodar gates automatizados; não é agente de codificação. |
| Playwright / FlaUI | Automação de testes web e WPF | Playwright nos workflows; FlaUI no gate de desktop Windows | Executar testes nos escopos existentes; não atribuir autoria de código. |
| GitHub Copilot Free | Assistência local alternativa | Plano/IDE/repo não confirmados como conectados; cloud coding agent não presumido | Só considerar após confirmação de instalação e login. Não duplicar tarefa do Codex. |
| Claude Code | Subagentes/auditoria independente | Não instalado/autenticado/conectado nesta execução | Candidato futuro; não afirmar ativo. |
| OpenHands / Railway Cloud Agent (Claude Sonnet 5.5) | Orquestração externa histórica | Suspenso para Lyravoxen por decisão do usuário, automações desativadas e limite de uso/HTTP 402; não executar | Excluído até autorização expressa e quota verificada. Não criar automação duplicada. |
| Aider, Cline, Kilo Code, OpenCode | Clientes alternativos de codificação | Não conectados; inferência pode gerar custo | Não ativar sem rota de modelo gratuito/local e aprovação do usuário. |
| Descript | Ferramenta de vídeo conectada ao Drive | Conexão existente, mas sem tarefa pertinente à engenharia de sincronismo | Não despachar tarefa neste projeto. |
| Huawei/Hawaii | — | Excluído por instrução anterior do usuário | Não utilizar nem reativar. |
| Automação ChatGPT Lyravoxen — Continuous Engineering | Continuidade agendada | HABILITADA; recorrência horária; prompt atualizado em 12/12/2026 para execução de engenharia concreta, lotes sequenciais e correções operacionais do usuário. Última execução registrada terminou às 16:28Z; a próxima é limitada e depende do agendamento. | Reutilizar a automação existente; não duplicar. Confirmar cada run pelo registro. Não afirmar que a sessão interativa continua ativa quando o indicador para. |

### Delegação independente — usar quando o executor estiver autenticado
- Codex — Worker de integração de UI (primeira tarefa de escrita): localizar a entrada real da aba Assistente IA Principal e desenhar/implementar o wiring mínimo para iniciar/acompanhar VocalPlaybackIncrementalSessionOrchestrator; não alterar XAML/layout visual, player, timeline ativa, cues ou projeção; não inventar áudio extractor; primeiro devolver call graph e proposta de diff. Se o call graph exigir UI/XAML ou mudança de comportamento protegida, parar e reportar antes de editar.
- Codex subagente A — auditoria de trust 14A (read-only): rastrear hostPublicTrustAnchors, SignedAlignmentEngineTrustProvider, MVocalToolkitTrustedHostComposition e SignedAcousticAnchorPairEvidenceTrustProvider; apontar como o mesmo trust source pode ser reutilizado; não criar trust store/chave.
- Codex subagente B — auditoria de signer/worker (read-only): identificar worker/engine independente existente apto a assinar o artefato acústico, contratos, processo de provisionamento e lacunas; não gerar nem inserir chave privada.
- Codex subagente C — auditoria de testes/harness (read-only): verificar se os projetos de teste incluem todos os serviços linked-source necessários, detectar outros projetos que compilam o orquestrador e preparar matriz mínima de gates.
- CodeRabbit: revisão independente do PR/diff depois que Codex ou ChatGPT abrir uma PR de revisão sem merge; auto approvals permanecem desligados. Não usar PR para alterar main nem fazer merge.
- ChatGPT integrador: conferir cada relatório, impedir sobreposição de arquivos, consolidar um patch por rodada, executar CI terminal e decidir aceite. A autoria externa só é reconhecida com tarefa identificável, diff, logs e SHA.
- Agentes lógicos A–E do plano de aceleração são papéis de trabalho, não cinco workers conectados. Só promovê-los a agentes ativos se houver executor autenticado e evidência da execução.

### Sequência de execução para reduzir retrabalho
1. Corrigir a referência linked-source do projeto TimelineTests (commit atual 6647963) e aguardar CI #3786 terminal.
2. Depois do gate verde, fazer auditoria read-only da chamada/UI Principal e dos trust anchors existentes, sem editar arquivos sobrepostos.
3. Codex autenticado executa primeiro o wiring mínimo em worktree própria; subagentes só fazem auditorias read-only independentes.
4. ChatGPT revisa o diff e CodeRabbit faz revisão independente via PR; nenhum merge automático.
5. Ligar signer externo apenas se existir autoridade legítima, provisionamento host e engine/worker independente; até lá abstenção e NeedsReview.
6. Validar com gravações PT-BR autorizadas, duas anotações independentes, adjudicação e holdout antes de alterar score 92/100.
7. Não prometer execução contínua após o fim da sessão; não iniciar serviços pagos nem Railway/OpenHands suspensos.

### Ativação do Codex local (usuário confirmou instalado)
- Página direta: https://chatgpt.com/codex
- No aplicativo local: escolher Sign in with ChatGPT, entrar com a mesma conta desta conversa e concluir o retorno do navegador.
- Abrir a pasta/repositório local do Lyravoxen; conferir a branch ativa feature/ai-sync-original-left antes de delegar.
- Dar ao Codex a tarefa de ler AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, este catálogo e o plano de aceleração antes de tocar no código.
- O Codex local usa o workspace da máquina; a conexão local não significa que o ChatGPT consiga controlar o desktop. A conta Go tem uso limitado do Codex; Codex Cloud não está incluído no Go. Não usar API key nem habilitar cobrança adicional para esta ativação.


## Correção operacional expressa do usuário — 12/12/2026
- O usuário não deve ser obrigado a gerenciar a sequência técnica, repetir comandos, identificar o próximo lote ou resolver problemas criados por execução duplicada do assistente.
- Desenvolver e executar testes funcionais exclusivamente em `feature/ai-sync-original-left`; Equipe congelada até cópia final. Não repetir lote, teste ou build em ambas.
- Diagnosticar logs/assertions antes de corrigir; uma correção de causa raiz e somente a regressão necessária. Não enfraquecer critérios nem reiniciar trabalho concluído.
- O indicador de execução da conversa é a referência de atividade desta sessão. Quando parar, não alegar que esta sessão continua pensando, enviando comandos ou interagindo com GitHub. Distinguir execução agendada por evidência do registro de run.
- Continuar automaticamente dentro da janela efetiva de execução e do escopo autorizado; reportar fatos, commits, CI e bloqueios, sem promessas de execução infinita.


## REGRA CRÍTICA DE CONTINUIDADE E PREVENÇÃO DE RETRABALHO — OBRIGATÓRIA
Esta seção é uma barreira de execução, não uma recomendação.

### Antes de QUALQUER retomada, alteração ou nova compilação
1. Ler primeiro `docs/LYRAVOXEN_CURRENT_STATE.md` e confirmar a branch HEAD real no GitHub.
2. Consultar os runs mais recentes do GitHub Actions dessa branch e identificar o último SHA efetivamente validado, o run terminal mais recente, jobs, etapas e logs de falha. Não presumir que o último commit é o último commit verde.
3. Conferir `docs/EXECUTION_QUEUE_LYRAVOXEN_COMPLETION_2026-12-12.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e issue #162 para distinguir histórico, estado atual e pendências.
4. Consultar os registros de testes por nome/cenário/ID. Não repetir teste, lote, benchmark ou compilação já aprovado no mesmo SHA/escopo. Só repetir quando uma mudança de código afetar a cobertura, houver regressão demonstrada, ambiente diferente necessário ou resultado anterior inconclusivo; registrar a justificativa.
5. Antes de alterar, verificar todos os call sites, projetos que compilam o arquivo, inclusões explícitas de `Compile Include`, namespaces, referências e dependências entre assemblies. Um serviço existente no projeto Desktop não está automaticamente disponível em todos os projetos de teste.
6. Preservar chamadas e fixtures legados. Revisar o diff completo para garantir que novos testes foram ADICIONADOS, não substituíram chamadas antigas. Conferir contagem/nomes de testes antes e depois.
7. Agrupar alterações dependentes em um único commit coerente. Não fazer pushes sequenciais de partes incompletas que possam cancelar workflows ou produzir estados intermediários inválidos.
8. Antes de enviar, executar revisão estática do diff e validar coerência de compilação dos projetos afetados. Se não for possível executar localmente, declarar isso e usar CI como gate sem antecipar sucesso.
9. Depois do push, esperar o workflow correspondente ao SHA final chegar a estado terminal; ler jobs e logs. Não iniciar outro push de código na mesma branch enquanto o workflow serializado estiver ativo, salvo correção emergencial explicitamente necessária e documentada.
10. Atualizar este protocolo/estado compacto, fila cronológica e issue #162 com SHA, run, jobs, resultado, falha raiz, correção e próxima ação. Registrar testes já aprovados para não repeti-los.

### Erros já cometidos que NÃO PODEM se repetir
- Nunca remover/substituir uma chamada de teste legado ao adicionar teste novo.
- Nunca afirmar que um run está verde antes de consultar conclusão e jobs.
- Nunca enviar commits fragmentados de uma mesma alteração dependente quando isso cria runs cancelados/intermediários.
- Nunca afirmar que falta componente antes de pesquisar a implementação existente e seus call sites.
- Nunca referenciar tipo/constante de assembly ausente no projeto de teste consumidor.
- Nunca repetir testes verdes sem mudança relevante ou justificativa objetiva.
- Nunca deixar a última compilação e seu SHA/run fora do registro compacto de retomada.
- Nunca misturar branches, layouts ou frentes proibidas.

### Alerta de risco ao usuário
Se uma solicitação, restrição, estratégia ou sequência de execução puder atrasar, cancelar, invalidar ou tornar insegura a entrega, interromper somente a ação arriscada e alertar em destaque:
`ATENÇÃO — ISTO PODE ATRASAR OU INVALIDAR O TRABALHO`
Explicar a causa técnica e propor a alternativa mais rápida e segura. Não fazer perguntas rotineiras nem transferir ao usuário decisões de engenharia que cabem ao responsável técnico.

### Critério de conclusão
Uma etapa só é considerada concluída quando o código está publicado na branch autorizada, o SHA exato tem CI terminal aprovado nos gates pertinentes, os testes não foram substituídos/removidos e os registros de retomada foram atualizados. CI sintético não equivale a validação acústica real.


## Regra obrigatória: quadro curto de progresso e contagem fixa


## PROTOCOLO DE ACOMPANHAMENTO — CONTAGEM FIXA DE EXECUÇÕES (12/12/2026)
- A cada avanço, mostrar ao usuário somente o quadro curto: total planejado, concluídos e conferidos (com lote, SHA, número/link do GitHub Actions e resultado terminal), pendentes numerados e próximo lote.
- Uma execução é um lote coerente com um commit de código e CI terminal conferida. Sublotes, subtarefas, testes individuais e jobs paralelos não aumentam o contador.
- Não marcar concluído por código escrito, commit publicado ou CI ainda em andamento. Só fechar após examinar o run terminal, jobs/logs pertinentes e confirmar o SHA exato.
- Não repetir lotes concluídos sem mudança relevante. Se houver correção, vinculá-la ao lote correspondente e registrar causa/resultado, sem esconder trabalho adicional nem inflar a contagem com sublotes.
- Não aumentar o total silenciosamente. Se surgir trabalho realmente novo fora do escopo dos nove itens, identificar o motivo e atualizar o total e o quadro antes de contá-lo como obrigação.
- O usuário não quer explicações de engenharia macro nem listas extensas de sublotes. Relatórios de progresso devem ser curtos, objetivos e focados no que foi conferido e no que falta.
- Contagem baseline: 9 execuções planejadas para validação do sincronismo Principal; 6 até o primeiro teste real. Estado conferido em 12/12/2026: 5 execuções concluídas e conferidas; execução 6 bloqueada por dependência externa de corpus PT-BR autorizado; 3 pendentes. Nenhuma gravação sintética/online substitui os pares reais consentidos.
- Quadro oficial (atualizar a cada progresso):
  1. [CONCLUÍDA] Corrigir ordem serializada do ground truth + regressão — commit `b41affb0e985b99732a593497a3d56677ed76aab`; Windows build #3925 / run `49037683517` SUCCESS 6/6, logs e artefatos conferidos.
  2. [CONCLUÍDA] Loader opt-in 14B.1b com hash físico/JSON estrito/duração WAV — código `67f1420001ed12ac029652cb74b8b8aa04968ab6`, import de produção corrigido em `04bf97111eb2fe51d1058f98234cac79be954bf4`; CI #3929 / run `49039392877` SUCCESS 6/6, offline tests, build Desktop, três artefatos e FlaUI conferidos.
  3. [CONCLUÍDA] Composição host-side mVocalToolkit e trust 14A/14C.4.5 — commit `291dae0d7ca7fc1a49cbbfbb416d91a991e128dc`; CI #3930 / run `49040118408` SUCCESS 6/6, regressões para chave revogada, manifesto ambíguo, runtime ausente e PT-BR indisponível; UI continua fail-closed sem anchor legítimo.
  4. [CONCLUÍDA] Integração candidate-only vocal→instrumental com mapper — commit `7076df637aa8e551bfb659d4ca96c690859d41f3`; CI #3931 / run `49040755164` SUCCESS 6/6. Artefato canônico, assinatura ECDSA host, trust provider e `MapWithArtifact` produziram apenas `MappedForReview`; rejeição sem trust provider e após adulteração de bytes confirmada.
  5. [CONCLUÍDA] Harness por seção/ocorrência — commit `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`; CI #3932 / run `49041425508` SUCCESS 6/6. Relatório validado com onset/offset, P95/máximo, drift, omissões e ocorrências extras.
  6. [BLOQUEADA EXTERNA] Corpus PT-BR real mínimo: faltam pelo menos três pares de gravações vocal/instrumental autorizadas, letras correspondentes, evidência de direitos/consentimento, duas anotações independentes por gravação, adjudicação e holdout. O repositório contém apenas fixture sintética; não fabricar nem buscar áudio protegido para substituir autorização.
  7. [PENDENTE] Calibração baseada em resultados reais e holdout.
  8. [PENDENTE — HARDWARE] Benchmark físico Intel i5 e Xeon.
  9. [PENDENTE] Aceite Principal playback/seek/restart/cues/projeção/Holyrics.
- Último checkpoint fechado: Windows build #3932, run `49041425508`, SUCCESS 6/6, SHA `0d0369e6b3c8f833b82019e496b6d2fe2304fb15`. Execuções 1/9 a 5/9 concluídas. Harness por ocorrência validado; primeiro teste acústico real aguarda corpus PT-BR autorizado (execução 6/9).
- Escopo excluído da contagem: FIO-3/ComfyUI, Android/APK/DeX e portagem posterior para Equipe.


## Regra operacional obrigatória — lote completo e continuidade sem retrabalho

- Executar **um lote completo por vez**, agrupando no mesmo commit todas as correções tecnicamente relacionadas, suas regressões necessárias e os registros de continuidade correspondentes.
- Não dividir uma correção dependente em sublotes/commits fragmentados; não abrir subtarefas artificiais para inflar progresso.
- Antes de editar, consultar o HEAD real da branch autorizada e os workflows mais recentes. Usar o estado do GitHub como fonte de verdade, não repetir cegamente um arquivo de retomada antigo.
- Não retestar cenários já verdes no mesmo SHA/escopo. Repetir somente quando o código alterado afetar a cobertura, houver regressão concreta, ambiente adicional indispensável ou execução anterior inconclusiva.
- Nunca iniciar build concorrente na mesma branch enquanto o workflow do commit atual estiver ativo. Aguardar o estado terminal e conferir todos os jobs pertinentes antes do próximo lote.
- Manter um único fluxo de escrita na branch Principal; preservar branches/layouts excluídos. Atualizar os registros compactos e cronológicos no mesmo lote, sem sobrescrever histórico.
- Considerar o lote concluído somente com commit completo na branch autorizada e CI terminal aprovada no SHA exato. Testes sintéticos e CI não contam como sincronismo acústico real.


## Continuidade — lotes completos e desempenho do alinhamento segmentado

- Um lote completo por vez, com alterações relacionadas, regressões e documentação agrupadas; sem fragmentação em sublotes.
- Não repetir cenários verdes sem mudança de código que os afete. Não iniciar build concorrente; aguardar CI terminal e conferir o SHA exato.
- Ao retomar, verificar diretamente branch HEAD, runs recentes e issue #162; não usar checkpoint antigo como substituto do estado real.
- Preservar a Principal em `feature/ai-sync-original-left`; não alterar main, Equipe, Android/APK/DeX, layouts, cues ativos ou projeção.
- Lotes defensivos/performance não elevam o contador acústico 5/9. 6/9 exige corpus PT-BR vocal/instrumental autorizado, anotações independentes, adjudicação e holdout.

 
## 13/12/2026 — lote 14B.2: cancelamento cooperativo do produtor acústico

- HEAD base antes do lote: `60e06b23152c0d31ed457f6933961715f1dd06be` (Principal).
- CI #3948 / run `49055409821`: SUCCESS 6/6; Turbo-Lyrics Windows CPU #28 / run `49055409858`: SUCCESS. O carregamento do checkpoint PT-BR em CPU comprova preparação do runtime, não precisão de canto.
- O AI Studio já transmite CancellationToken diretamente para `LocalAudioFingerprintService.ExtractTemporalChromaFrames` via `VocalPlaybackIncrementalSessionOrchestrator`. A lacuna auditada era a API pública `AcousticAnchorCandidateProducer.ProduceFromAudioFiles`, cujo delegate legado não recebia token.
- Implementado no lote: preservar a assinatura legada e adicionar `ProduceFromAudioFilesWithCancellation`, que encaminha o mesmo CancellationToken para cada extração; `OperationCanceledException` permanece propagada e não é convertida em resultado de bloqueio genérico.
- Testes novos no harness OfflineTests: token recebido pelo extractor, cancelamento durante a primeira extração impede iniciar a segunda, e token previamente cancelado não chama o extractor. A compatibilidade legada continua coberta.
- A regressão de duração ausente do parser Turbo-Lyrics foi consolidada no método de teste existente em OfflineTests; removida a cópia redundante de testes do projeto TimelineTests.
- Nenhum novo agente externo foi acionado nesta sessão; somente GitHub MCP/Actions observados. Railway/OpenHands permanece suspenso.
- O progresso funcional permanece 5/9 (55,56%) e score acústico 92/100. O 6/9 ainda exige três pares PT-BR vocal/instrumental autorizados, letras, duas anotações independentes, adjudicação e holdout. Não contar CI como prova musical.


## 13/12/2026 — 14B.2.1: regressões de cancelamento e CI #3949

- Código de produção 14B.2: commit `0c98000b2dad3ad14f7a58b19fdebd9740a1072f`; método `ProduceFromAudioFilesWithCancellation` mantém o método legado e encaminha o token ao extractor.
- Windows build #3949 / run `49056185097`: terminal SUCCESS 6/6; Sync Windows, Sync Ubuntu, Cloud Worker/Offline, Playwright, Build Principal, TimelineTests, três artefatos e FlaUI passaram. Artefatos: x64 `16651498852`, portable `16651533772`, installer `16652016107`.
- A revisão do lote detectou que o commit 14B.2 precisava de testes explícitos para o token-aware path. Cobertura acrescentada no harness OfflineTests existente: token entregue ao delegate, cancelamento durante a primeira extração impede a segunda, token previamente cancelado não chama o delegate; caminho legado permanece testado.
- O CI #3950 / run `49056845642` confirmou a cobertura: SUCCESS 6/6. 14B.2.1 está validado.
- Não foram iniciados agentes auxiliares nesta sessão; Railway/OpenHands permanece suspenso. Nenhuma gravação privada foi baixada ou publicada.
- Progresso funcional 5/9 (55,56%), score acústico 92/100. A barreira 6/9 continua sendo corpus PT-BR autorizado com vocal + instrumental, letras, dupla anotação, adjudicação e holdout.


## 13/12/2026 — 14C.1: cobertura mínima por ocorrência

- #3953 / run `49058331487`: SUCCESS 6/6 no commit `e54c640e26b5c131c55e17c6d5e17d4a283a2248`; Cloud Worker, Sync Windows/Ubuntu, Playwright, Build Principal, timeline, três artefatos e FlaUI passaram.
- Artefatos #3953: x64 `16652752481`, portable `16652603335`, installer `16652314879`.
- O contrato de ground truth agora rejeita ocorrências com menos de duas âncoras, alinhado ao requisito do mapper. A fixture válida foi ampliada para quatro pares, duas âncoras por ocorrência. O teste 14C cobre explicitamente a distribuição inválida 2+1.
- A centralização dos limites foi concluída no commit `7d6f8e330a7c2e2597b8cfe2c87931d2103b0a13`: mínimo global, mínimo por ocorrência e máximo são constantes compartilhadas pelo mapper e pelo contrato.
- CI #3952 / run `49058188879` falhou no Cloud Worker porque uma fixture antiga do loader ainda tinha 2+1; corrigida em `e54c640e`, sem relaxar a validação de produção.
- 14B.2.1 / #3950 / run `49056845642`: SUCCESS 6/6; cancelamento durante extração, cancelamento prévio e compatibilidade legada passaram em OfflineTests.
- 14B.3 / #3951 / run `49057512548`: SUCCESS 6/6; CTC agora vincula resultado ao SHA-256 do WAV e bloqueia alteração do arquivo durante a execução. Turbo-Lyrics Windows CPU #29 / run `49057512540`: SUCCESS, com modelo carregado, FFmpeg decodificando WAV e controle negativo de silêncio rejeitado.
- Agentes externos não foram iniciados nesta sessão; Railway/OpenHands permanece suspenso.
- 5/9 (55,56%) e score 92/100 permanecem. 6/9 depende de três pares PT-BR vocal/instrumental autorizados, letras, dupla anotação, adjudicação e holdout.


## 13/12/2026 — checkpoint após #3954

- HEAD Principal: `7d6f8e330a7c2e2597b8cfe2c87931d2103b0a13`; #3954 / run `49059048607`: SUCCESS 6/6; artefatos x64 `16652900421`, portable `16652833771`, installer `16652677593`.
- O limite de âncoras por ocorrência foi centralizado em `VocalToInstrumentalAnchorMapper.MinimumAnchorsPerOccurrence`; o contrato de ground truth reutiliza também `MinimumAnchorCount` e `MaximumAnchorCount`. O lote 14C.1 está validado.
- #3953 validou o fixture de loader com duas âncoras por ocorrência. #3952 falhou apenas com o fixture antigo 2+1; nenhum critério de produção foi relaxado.
- #3950 validou cancelamento token-aware; #3951 validou SHA-256 e bloqueio de alteração do WAV durante CTC; #28 e #29 validaram runtime Turbo-Lyrics Windows CPU, FFmpeg e rejeição do controle negativo de silêncio.
- Pesquisa de corpus: XIM Audio anuncia 2.006 pares acapella/instrumental, com direitos comerciais para modelos vocais/separação e avaliação mediante solicitação; não publica a distribuição por idioma. É candidato para pedir amostra e confirmar PT-BR/preço/licença por faixa, ainda não autorizado nem obtido. DAMP-VSEP está excluído por restrição de uso em produto; CoVox não tem instrumental e é NC-SA; Database II não tem stems e não teve licença de produto confirmada.
- Sem gravações elegíveis na Library/anexos. Nenhuma sessão nova de agente externo foi iniciada; Railway/OpenHands permanece suspenso.
- Contador funcional 5/9 (55,56%), score 92/100. O 6/9 segue condicionado a três pares PT-BR vocal/instrumental autorizados, letras, dupla anotação, adjudicação e holdout.


## 13/12/2026 — Lote de checkpoint #3954 e transição para validação externa

- Run confirmado diretamente em Actions: Windows build #3954 / run `49059048607`, commit de código `7d6f8e330a7c2e2597b8cfe2c87931d2103b0a13`, branch `feature/ai-sync-original-left`, status terminal `completed/success`. Jobs observados: cloud-worker-tests, Sync Engine Ubuntu, Playwright, Sync Engine Windows e build Windows Principal (inclui OfflineTests, TimelineTests, verificação de assets/worker, timeline, empacotamento e FlaUI smoke). Todos SUCCESS.
- Artefatos do run consultados via API: Windows x64 `16653231437` (88,383,950 bytes; SHA-256 do ZIP `7d9fc28fed5fd07aca9e862b5df693d5f8a7f42f707b8f536249699d6b69bf5b`), portable `16653291235` (88,379,287 bytes; SHA-256 do ZIP `68afd127ea50a096691075a15e9cfe24b98c3c196eb70900d47fee909c299042`) e installer `16652689515` (62,814,023 bytes; SHA-256 do ZIP `d3ccd5cb98f44db2e897a71c85aae53fc91a931a7d311138a8ce46d81b1b4a43`). Todos não expirados. Os IDs encontrados no endpoint de artefatos são a referência desta consulta.
- 14C.1: `VocalInstrumentalGroundTruthContract` reutiliza `MinimumAnchorCount`, `MinimumAnchorsPerOccurrence` e `MaximumAnchorCount` de `VocalToInstrumentalAnchorMapper`; o contrato exige no mínimo duas âncoras por ocorrência. #3953/#3954 SUCCESS; fixture antiga 2+1 corrigida em #3953 sem reduzir critério de produção. #3952 permanece registrado como falha apenas de fixture.
- #3950 confirmou cancelamento cooperativo no produtor; #3951 confirmou SHA-256 do WAV durante CTC e bloqueio de alteração; Turbo-Lyrics Windows CPU #29 executou modelo PT-BR/FFmpeg e rejeitou silêncio. Esses testes confirmam contratos/runtime, não a precisão de canto.
- Auditoria do código confirmou produtor de candidatos unsigned/candidate-only, orquestrador incremental com hashes/proveniência e cancelamento, mapper `MappedForReview`, e artefato sujeito a validação externa/assinatura. Os testes existentes já cobrem adulteração byte-level, replay cross-session, substituição de hash/evento/timestamp/ocorrência/margem e cobertura incompleta. Não duplicar esses testes nem criar um segundo extrator/mapper/harness.
- **Transição de entrega:** desenvolvimento de suporte 1–5/9 permanece concluído. O próximo marco 6/9 não é desbloqueável por mais fixtures ou compilações: requer pelo menos três pares PT-BR vocal/instrumental autorizados, letras correspondentes, prova de direitos/consentimento, duas anotações independentes por gravação, adjudicação e holdout. Trust anchor/manifesto/signer legítimo do fornecedor também precisa ser provisionado pelo host; não criar chave, assinatura ou gravação artificial.
- Dependências seguintes, em ordem: 6/9 execução acústica em corpus autorizado; 7/9 calibração e holdout com métricas medidas; 8/9 benchmark físico Intel i5 e Xeon; 9/9 aceite Principal/Holyrics em playback/seek/restart/troca de faixa/projeção. Não aumentar contador/score por CI, build, fixtures ou pacote.
- Pacote #3954 está pronto para instalação e teste controlado pelo usuário. Nenhum áudio privado foi baixado ou enviado ao GitHub. Nenhum agente externo novo foi iniciado; Railway/OpenHands continua suspensa.
- Resultado funcional permanece 5/9 (55,56%); score acústico 92/100.


## 13/12/2026 — Novo contador TESTE REAL (T1–T4)
- A certificação acústica histórica permanece **5/9**. Marcos 6/9, 7/9, 8/9 e 9/9 ficam **CERTIFICAÇÃO PAUSADA**, não concluídos e não recontados.
- Novo contador operacional independente: **TESTE REAL — 4 etapas**. T1: Ao Vivo inicia Gemini ao carregar um novo link, com progresso/status visível, chave local e teste Gemini, instalador para teste do usuário. T2: uma fonte com confiança alta pode projetar automaticamente com aviso Revisar; duas fontes concordantes indicam Pronta; opção de desligar; jamais substituir tempos aprovados. T3: automação de Próxima música e Pedidos, busca de referência vocal via YouTube Data API oficial dentro da cota gratuita e modelo multimodal atual com vídeo. T4: leitura de legenda/destaque, âncoras de back vocal e acompanhamento instrumental ao vivo pelo comparador existente, incluindo 12 tons e detecção de cortes.
- T1 implementação: LoadVideoAsync agenda o fluxo Gemini após concluir o carregamento de uma faixa nova no Ao Vivo, somente quando há chave DPAPI local. A rotina existente já publica fases de progresso e preserva cues aprovados quando a validação independente não confirma. A chave e o teste Gemini existentes permanecem locais; nenhuma credencial foi adicionada ao repositório.
- Baseline T1: #3991 / run 49126955715, SHA 68f0d17ba2361982d0f92259c9798fd1f3fe9379, SUCCESS; build Windows, instalador, ZIP portátil, FlaUI, sync Windows/Ubuntu, cloud e Playwright passaram. Artefato instalador Lyravoxen-Principal-Installer-Windows-x64 id 16681816889; validade até 2027-03-13.
- Backup pré-T1: backup/pre-real-test-T1-20261213, apontando para SHA 68f0d17ba2361982d0f92259c9798fd1f3fe9379.
- T1 só pode ser marcado concluído após CI terminal verde no SHA T1 e teste real do usuário com chave Gemini configurada localmente. T2–T4 ainda não implementados nesta etapa. Testes sintéticos/build não são prova de precisão acústica.
- Proteções: somente feature/ai-sync-original-left; não alterar main, Equipe, Android/APK/DeX, layout, player ou cues aprovados. Recursos gratuitos; chave nunca no GitHub. Um build por etapa; sem concorrência na branch.
- Próxima ação: conferir CI da etapa T1 e, se verde, avançar T2 sem alterar cues aprovados; T3/T4 seguem em sequência.


## T2 — projeção provisória de alta confiança — 13/12/2026
- Implementada política independente: candidato de uma fonte só é projetado em estado Revisar quando tem ao menos duas linhas válidas e todas com confiança reportada ≥ 0,85. O aviso permanece visível e os cues continuam NeedsReview=true; não é aprovação nem evidência acústica.
- Proteção fail-safe: se existir qualquer cue já aprovado ou manual, nenhum candidato Gemini substitui a linha do tempo atual; candidato é arquivado para comparação.
- Testes offline adicionados para alta confiança, baixa confiança, cobertura mínima, tempos aprovados e tempos manuais. Build #3993 (7c8f381) foi SUCCESS, 5/5 jobs; instalador #3993 disponível.
- T2 ainda requer teste funcional no PC com música nova, sem tempos prévios, para confirmar projeção e revisão na interface.


## T3 — seleção do modelo de vídeo — 13/12/2026
- O seletor Gemini deixou de usar o primeiro modelo Flash retornado pela API. Agora prioriza modelos estáveis multimodais atuais, com gemini-3.8-flash primeiro, e exclui variantes image-only, Live, TTS e transcrição no fallback.
- Testes offline cobrem preferência pela versão atual, fallback e rejeição de variantes incompatíveis. A API de modelos ainda só confirma generateContent; compatibilidade real de vídeo é confirmada pela chamada de vídeo no uso real.
- O fluxo Próxima música/Pedidos já converge para LoadVideoAsync ao iniciar a faixa preparada, disparando a mesma preparação automática do Ao Vivo. A busca ampliada via YouTube Data API oficial ainda depende de chave YouTube separada e permanece pendente; não reutilizar nem publicar a chave Gemini.


## Checkpoint de avanço — 13/12/2026 — T1/T2/T3/T4
- T1: código de execução automática ao carregar vídeo, progresso visual e diálogo de chave Gemini com DPAPI/teste de conexão. Build #3993 SUCCESS. Teste operacional com chave real ainda depende do computador do usuário.
- T2: regra de projeção provisória para música nova: no mínimo duas linhas, confiança reportada ≥0,85 em todas, estado NeedsReview=true; aprovação manual exigida. Cues já aprovados/manuais são protegidos e nunca substituídos pelo candidato. Testes unitários adicionados. Build #3995 SUCCESS; jobs Windows/Ubuntu, Cloud Worker, Playwright, build e smoke UI FlaUI SUCCESS.
- T3: seleção de modelo prioriza gemini-3.8-flash e fallback estável, evitando modelos image-only/Live/TTS/transcribe. Testes unitários adicionados. Próxima música e pedido preparado convergem para LoadVideoAsync e disparam o mesmo caminho automático quando a faixa passa a tocar. Busca ampliada via YouTube Data API oficial ainda não está integrada: requer chave própria, armazenamento local DPAPI e limite diário; nunca usar chave Gemini como chave YouTube.
- Build #3996 para commit ca800945: jobs de testes Windows/Ubuntu, Cloud Worker e Playwright SUCCESS; build Windows SUCCESS e artefatos publicados: Installer id 16685286997, Portable id 16685223340, Windows x64 id 16684728662. Smoke UI FlaUI ainda em execução neste checkpoint.
- T4 — auditoria honesta: existem serviços de alinhamento vocal→instrumental e avaliação acústica, mas o orquestrador incremental declara explicitamente shadow-only e não altera cues nem projeta. O mapper exige pares de âncoras com proveniência confiável/assinada; não há ainda trust anchor de produção provisionado nem corpus de gravações autorizadas anotadas para aceitação real. Também não foi localizada integração de transposição de áudio para 12 tons nem detecção de cortes em execução ao vivo. Não ativar promoção automática nem declarar T4 concluída sem esses pré-requisitos e testes físicos.
- Mantidos main, layout Equipe e Android/APK/DeX intocados. Histórico de certificação antiga permanece 5/9; T1–T4 são trilha paralela de validação e não alteram a contagem antiga.
