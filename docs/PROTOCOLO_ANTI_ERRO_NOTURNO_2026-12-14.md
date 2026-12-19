## 19/12/2026 — prevenção de falso negativo UIA e regressão focal V171/V172
- V170 run 50437185952: compilação, 8 checks gate e worker de 4 frases PASS; falha UIA no Border EngineStatusPanel, sem pacote distribuído. V171 commit 1aecfa163ddd59974f0be0ffe36e7caa9208c044 run 50437513627 PASS: AutomationId em TextBlock acessível, seleção explícita da subaba, captura antes de asserções, 8 controles com geometria dentro da janela e prévia abaixo; pacote 17288254483, evidências 17288988452. Para próximos testes WPF, não depender de Border/Grid sem peer; verificar também visibilidade, ordem geométrica e estado inicial verdadeiro, guardar screenshot inclusive em falha. Não confundir aprovação visual com fluxo acústico real.
- V172 commit ce99ac38c59fe149216ba34766b6c3fa0fd3622b: teste focal sobre DLL já entregue V171, recuperação de perfil ausente que chega depois, rejeição de outra gravação e rascunho, retorno de cues, limiares inválidos V168, preservação dos bytes. Não recompilar produto nem repetir matriz integral. A2/A3 não são conclusivos sem evento real de player e aplicação segura.

## 19/12/2026 — Anti-erro da operação autônoma V167/V168
- Janela 19h30–21h50: 25.654 verificações controladas aprovadas, run 50402502803. Janela 22h–23h40: 1 commit V168, zero novos testes/compilações; janela não equivale a tempo efetivo de agente. Não houve reset do motor.
- Prevenção: medir tempo efetivo de agente e máquina separadamente; confirmar elegibilidade do executor padrão gratuito antes da rodada (repositório público), não bloquear toda engenharia por ausência de acesso a faturamento se a execução é comprovadamente gratuita; sem gasto autorizado. Cada rodada precisa produzir entrega verificável ou registrar bloqueio específico e alternativa. Não repetir matriz verde para inflar contagem. Planejar teste red/green e correção na mesma rodada. Não prometer execução contínua quando há só disparos horários.
- V169 A1: run 50435190883, quatro DLLs carregadas, modelo verificado, factory real CpuNoAvx, inferência de fala aprovada. AVX2/FMA desativados apenas no ambiente gerenciado; Windows 10 físico ainda pendente. Não declarar 9/9 por testes sintéticos.
- Operador autorizou explicitamente painel do motor acima da prévia no Ao Vivo e redução moderada da altura da prévia. Não alterar restante do layout nem funções aprovadas. Estados devem refletir evidências reais, nunca um selo verde fictício. Prioridade: integração operacional A2/A3; manter trava de letra errada e revisão acústica.

## Checkpoint #4101 e anti-erro aplicado ao solucionador — 14/12/2026
- #4101 terminal SUCCESS, SHA 34a4385af2e776d32450896f2b6b4efb39361193, run 49440695941, todos os jobs aprovados. FlaUI 152191367922: Whisper NoAVX/PT, PCM sintético publicado 4 âncoras erro 0 ms, WPF PASS. Artefatos ativos: instalador 16834010535, portátil 16833750842, x64 16834270045, checkpoint 16833890822. Não prova canto humano.
- Anti-erro aplicado ao código real do Solution Scout: upstream completed com skipped/neutral/conclusão ausente não pode ser verde; action_required/startup_failure/stale são falha; classificação distinta para falha FinalizeArtifact/CreateArtifact observada na #4056; erro de compilação concreto mantém prioridade. Regressões adicionadas ao CI existente, sem alterar workflow. Diagnóstico independente em Python isolado: reproduz falso verde anterior e verifica 12 cenários de estados; download do checkout falhou DNS raw.githubusercontent.com, não foi executada suíte completa local. CI pendente para a nova integração; não afirmar aceite.
- Proatividade: recuperar auditoria Railway fdc98134-6453-409e-8fc1-5a2d065cfba7 sem despertar VM e sem custo. Corrigir lacuna ainda presente no código atual, não repetir correções antigas. Manter máximo de ações úteis por rodada, recibos na issue #168, nenhuma contagem artificial. Agendamento existente continua limitado a uma vez por hora; 23h30 fechamento. Marco funcional 5/9, dependências corpus humano, trust e testes físicos preservadas. Sem mudanças de produto/UI/Remoto, gastos, novos agentes pagos, main/Equipe/Android/APK/DeX ou workflow.

# Protocolo anti-erro V3 + urgência — engenharia noturna de 14/12/2026

## Checkpoint #4099 e protocolo de urgência V3 — 14/12/2026
- #4099 terminal SUCCESS: produto 14aaeb298bbf9c2a9e627d65df45a6b145588b32, run https://github.com/jabesguitar/Lyravoxen/actions/runs/49412552733; FlaUI 152094966205: NoAVX português, PCM sintético publicado 4 âncoras / 0 ms e WPF PASS. Artefatos ativos: instalador 16818148651, portátil 16817863775, x64 16818777816, checkpoint 16818788414. Não é prova de canto real.
- Operador autorizou engenharia noturna ChatGPT das 20h30 às 23h30 America/Maceio, 14/12/2026, uma rodada por hora, fechamento às 23h30. Tarefa confirmada habilitada; não é workflow GitHub. Sem novas agendas, despesas ou agentes pagos. Retomar da fonte GitHub mesmo em nova conversa.
- Auditoria de falhas reais e protocolo anti-erro V3 permanente: docs/PROTOCOLO_ANTI_ERRO_NOTURNO_2026-12-14.md. Prioridade urgência: progresso funcional 5/9→6/9→7/9→8/9→9/9, não quantidade de builds. Verificar logs exatos, testes locais possíveis, diff/lease, preservação da Ajuda/Remoto, sem ciclos redundantes. 
- Novo detector estático de CS1597 em tests/csharp_lint.py, reproduz declaração exata da falha #4090 e oito fixtures. Sonda local Python de expressão regular passou 8/8; lint completo e compilação .NET não executados localmente, dependem de CI. Não altera produto nem workflows. Marco 5/9 permanece; corpus PT-BR, anotações, trust e testes reais ainda faltam.


## Auditoria observada (logs reais, não inferências de causa completa)
| Build | Run | Job | Evidência e prevenção |
|---|---:|---:|---|
| 4047 | 49203173908 | 151365647417 | CS0136 saved em MainWindow.xaml.cs; compilar e revisar escopo |
| 4051 | 49208049343 | 151380993234 / 151380993357 | 14F.1 artefato incremental unsigned/human review falhou Windows e Ubuntu; reproduzir contrato |
| 4056 | 49219213159 | 151417162015 | FinalizeArtifact recebeu HTML após cinco tentativas; infraestrutura, não refatorar produto |
| 4080 | 49377492078 | 151966765522 | Ajuda não documentava projeção imediata com um clique |
| 4082 | 49381181729 | 151980877458 | CS0136 catalog em TimelineTests |
| 4084 | 49385200408 | 151994261713 | Ajuda sem botão Preparar rascunho |
| 4085 | 49385994467 | 151997067243 | persistência de biblioteca e retorno de save falharam contrato |
| 4088 | 49389993661 | 152011279343 | paridade de integração/preservação de tempos |
| 4089 | 49390531563 | 152013205764 | paridade PrepareLocalAudioProfileAsync(video) |
| 4090 | 49392251301 | 152020279434 | CS1597 ; após accessor de PendingLyricsArchive |
| 4096 | 49404801232 | 152067419660 | PCM publicado: segment_alignment_abstained; #4097–4099 PASS cenário sintético corrigido |

## Regras operacionais
1. A cada rodada: hora local, AGENTS, memória, retomada, estado, issues 168/162, HEAD, runs, jobs, logs e artefatos. Não assumir que a rodada anterior ocorreu. Registrar recibo com ações e evidências.
2. Classificar falha de código, teste, contrato, infraestrutura ou permissão; revisar diff falho e correção. Em falha determinística corrigir causa e adicionar regressão, nunca rerodar sem mudança; em infraestrutura transitória comprovada, no máximo um retry controlado de jobs falhos do mesmo SHA, quando gratuito. Duas falhas equivalentes exigem mudar abordagem.
3. Pré-publicação: diff completo, call sites, partial classes, escopos C#, linked source csproj, XAML, Ajuda, Remoto, contratos. Executar localmente quando disponível csharp_lint, help_coverage, ai_layout_parity, gemini_auto_sync_toggle_contract_tests, continuity_guard, testes afetados e compilação .NET. Registrar comandos, resultados, exit codes, SHA. Sem SDK ou arquivos, indicar NÃO EXECUTADO, não simular.
4. Preservar limiares, provas negativas e políticas de revisão. Não modificar asserts para esconder falhas. Verificar red/green quando possível. Não confundir PCM sintético, mock ou CI verde com evidência de canto humano.
5. Uma integração principal por vez. Confirmar HEAD e run terminal, lease expected_sha, fast-forward, paths permitidos, ausência de outro escritor. Se CI ativo, candidato isolado e tarefa independente; não cancelar CI saudável. Sem commits vazios para gerar builds. Se divergência, reavaliar antes de publicar.
6. Priorizar caminho crítico, preparar tarefas independentes em paralelo quando disponíveis e úteis, reaproveitar agentes já concluídos. Nenhum agente novo com custo, sem tokens, compras, alteração de workflows ou main/Equipe/Android/APK/DeX, sem e-mail enviado nem mídia sem direitos.
7. Cada checkpoint terminal: SHA/run/attempt/jobs/artefatos, falha, causa, fix, teste e próximo bloqueio concreto. Manter último verde e candidatos rastreáveis. Às 23h30 somente fechamento e entrega; CI já iniciado pode concluir. Não fabricar quantidade de ações ou resultados. Não afirmar execução contínua entre rodadas.
8. Sem novo comando técnico do operador, seguir os trabalhos autorizados sempre que houver ação verificável. Se o recurso não está disponível, usar alternativa legítima gratuita ou registrar bloqueio externo. Não avançar marco sem evidência.

## Anti-erro V4 — incidente de produtividade
## Checkpoint #4100 e incidente de produtividade da automação — 14/12/2026
- #4100 SUCCESS terminal, produto 391d06300ef9412d1342e383f63633d142af480e, run 49414434859; instalador 16819906652, portátil 16817734982, x64 16817854729, checkpoint 16819458063, não expirados. Detecção estática CS1597 passou no fluxo; não é prova de canto real.
- Auditoria ChatGPT às 22h41: rodadas 20h30, 21h30, 22h30 registradas como completed, durações aproximadas 18, 13 e 19 segundos. Último resultado admitiu nenhum commit, novo teste ou registro na issue #168. HEAD sem avanço desde antes das 20h30. Causa interna do agendador desconhecida; falha observada de produtividade, não ausência de disparo. V4 salvo no agendador, próximo horário 23h30 só fechamento; exige recibos início/fim e classificação explícita de entrega, bloqueio ou improdutividade. Não garante execução. 
- Ação de recuperação real: proteger retomada online contra corrida durante awaits da inicialização WebView e escrita do HTML. Identidade da gravação e sessão rechecadas, arquivo temporário exclusivo e troca apenas após validação, callback de timeout antigo não interfere com sessão nova. Ajuda atualizada; Remoto sem alteração de protocolo ou controles (status existente continua válido). Regressões estáticas adicionadas, execução C#/WPF ainda pendente no CI. Sem alteração de limiares ou promoção de cue.
- Prioridade 6/9: corpus autorizado PT-BR, anotações, trust e execução real. Sem despesas, main/Equipe/Android/APK/DeX ou novos workflows. Não inventar progresso.

Recibos obrigatórios: início (hora, HEAD, run, objetivo), final (HEAD inicial/final, commit/diff/teste ou diagnóstico novo verificável, links, bloqueio). Classificações ENTREGA_VERIFICADA, TRABALHO_PENDENTE_COM_EVIDÊNCIA, BLOQUEADA, IMPRODUTIVA. Agendamento completed não prova entrega. Não disparar build vazio para fabricar atividade. Se acesso GitHub write não existir, registrar bloqueio e produzir patch verificável quando possível. Fechamento 23h30 consolida sem iniciar novo lote.

## Incidente V10 — perda de registro de sugestão de laboratório
Operador informa sugestão feita cerca de duas semanas antes de 16/12, não em 14/12. Nome/data originais não recuperados. Não inventar nem atribuir a primeira sugestão à data de registro tardio. Prevenir: inventário permanente por categoria/estado/URL/evidência, referência obrigatória ao V10, pacote SHA e auditoria final. Reapresentar tecnologia existente como nova é retrabalho; consultar histórico e código antes de propor. Registrar correção em V9 e catálogo. Ver docs/PROTOCOLO_PRESERVACAO_CONHECIMENTO_V10.md.

## V11 — anti-redundância e falso negativo de teste
Ordem do operador: consolidar pedidos redundantes em vez de reimplementar; conciliar conflitos pelo objetivo e restrições. Não repetir testes sem hipótese nova. #4166: harness acionou Carregar YouTube sem pedir autoplay, enquanto LoadVideoAsync tem autoplay=false. Não concluir bloqueio do player apenas por relógio ausente. Corrigir diagnóstico explicitamente opt-in; fluxo normal inalterado. Ver docs/PROTOCOLO_ANTI_REDUNDANCIA_V11.md.


## Retomada 16/12/2026 — incidente noturno e delta de cobertura
[Incidente confirmado às 09h56](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7771402938): automação durou 16,7s, último CI #4173 7/7 às 01h43, sem novos runs após 01h40, sem prova de agentes externos. Não repetir disparo único + fila finita como autonomia contínua. Exigir executor persistente comprovado, sem custo. Delta: persistir proposta de frases faltantes do perfil exato em diário coverage-v1 content-addressed, revalidar ficha/perfil e bytes antes de construir rascunho, sem gravar cadastro nem alterar player; testes de idempotência, composição alterada e adulteração. Próximo: integrar revisão e salvamento existente com metadados de ocorrência; prova acústica real. 5/9 até evidência. #4173 SHA 5d31a683, laboratório 49719887645 4/4. CI novo pendente.
