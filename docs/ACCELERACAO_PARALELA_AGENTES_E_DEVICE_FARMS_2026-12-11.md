# Plano de aceleração externa e execução paralela — 11/12/2026

## Objetivo operacional
Reduzir o tempo de ciclo de engenharia e validação em direção à meta solicitada de **80–90% de aceleração**, sem reduzir cobertura, thresholds, segurança, precisão acústica ou critérios de aceite. A meta não é resultado medido: só poderá ser declarada atingida após comparar tempo de baseline e tempo paralelo, com mesma cobertura e evidências.

**Janela de planejamento solicitada:** concluir o máximo de trabalho interno em menos de meio dia (alvo de até 4–5 horas de trabalho ativo). Isso não garante conclusão integral do sincronismo acústico, porque 14A/14B/14E dependem de trust anchor do fornecedor, adapter/credenciais legítimos e gravações PT-BR autorizadas com anotações independentes; 14D depende de hardware físico; 14F depende dos gates anteriores e aceite humano.

## Checkpoint obrigatório — não reiniciar
- Repositório: `jabesguitar/Lyravoxen`.
- Branch ativa: `feature/ai-sync-original-left` (Principal-first).
- Último commit de código confirmado: `b64a1381017e04c342af1dc0b97b1c813fe9ab1d`.
- CI #3645 / run `48755777089`: **SUCCESS 6/6**. Jobs aprovados: sync Windows, sync Ubuntu 24.04, Cloud Worker, Playwright Remote Control/form, Windows build com testes offline/Qwen3/Rust AdBlock/pacotes e smoke UI Principal/FlaUI.
- Resultado certifica somente os gates automatizados executados. Não certifica sincronismo acústico real, qualidade PT-BR adjudicada, trust anchor de fornecedor, medição física em i5/Xeon ou aceite Holyrics.
- Reutilizar código, artefatos e gates já certificados; não reconstruir o projeto nem repetir testes verdes sem mudança ou motivo documentado.
- Manter score acústico 92/100 até holdout real adjudicado. Não criar percentual de conclusão sem métrica.

## Arquitetura de aceleração: executar em paralelo, integrar com controle

### Faixa 1 — agentes de engenharia independentes
Ferramentas candidatas, não instaladas nem autorizadas automaticamente:
1. **OpenAI Codex Cloud** — tarefas em workspaces isolados e reutilizáveis; pode editar, executar comandos e testes; tarefas cloud podem continuar com o computador desligado. Usar uma tarefa por lote isolado, com ambiente .NET 8, Rust, Python 3, Node 22 e dependências do repo. Fonte: https://help.openai.com/pt-br/articles/20001545-using-codex-cloud
2. **Claude Code** — subagentes e sessões paralelas/background; bom para auditoria de contratos, análise de logs e revisão independente. Fonte: https://code.claude.com/docs/en/overview
3. **GitHub Copilot coding agent / Copilot app** — delegação de tarefas paralelas e revisão integrada ao GitHub; agentes Claude/Codex no GitHub dependem de elegibilidade/plano e configuração do repositório. Fontes: https://github.com/features/copilot e https://blog.github.com/changelog/2026-02-04-claude-and-codex-are-now-available-in-public-preview-on-github/
4. **OpenHands Agent Canvas + Software Agent SDK** — alternativa open source/self-hosted para orquestrar múltiplos agentes em workspaces locais, Docker, VM ou cloud; integra Codex, Claude Code, Gemini e agentes ACP. Fontes: https://github.com/OpenHands/OpenHands e https://github.com/OpenHands/software-agent-sdk

**Distribuição proposta (tarefas sem sobreposição de arquivos):**
- Agente A: auditoria independente 14A/14B — trust provider, trust anchor, adapter elegível, licença e critérios fail-closed; não criar trust anchor fictício.
- Agente B: auditoria 14C — proveniência, canonical artifact, hashes, identidade de sessão, monotonicidade e testes negativos; sem mexer no player/cues.
- Agente C: auditoria 14D — plano de benchmark i5/Xeon e reutilização do sampler existente dos lotes 61–63; não duplicar sampler.
- Agente D: auditoria do pipeline de testes — matriz paralela, dependências entre gates, cache e sharding; sem enfraquecer gates.
- Agente E: preparação 14E/14F — validar harness/manifests e checklist de aceite; não inventar corpus nem aprovar fixture como áudio real.

Cada agente trabalha em branch/worktree isolada, entrega relatório, diff, comandos, logs e SHA. Nenhum agente faz merge, altera `main`, muda branch da Equipe, ou altera Android/APK/DeX, UI/layout, player, scheduler, cues/timeline ativos, projeção/Holyrics, sync manual ou fallback. Um integrador revisa conflitos, executa gates afetados e registra evidência. Não executar agentes concorrentes sobre os mesmos arquivos.

### Faixa 2 — testes em paralelo fora da fila única do GitHub
**A. Windows desktop nativo (WPF):**
- Manter FlaUI como automação nativa existente.
- Provisionar runners Windows independentes em VMs (Azure VM Scale Sets / Azure DevTest Labs ou AWS EC2 Windows), cada um com checkout isolado e mesma versão do build.
- Executar grupos independentes: smoke UI, navegação/controles, áudio/IO, instalação/upgrade e performance. Coletar vídeo, logs, dumps, versão do SO, CPU/RAM, resultado e SHA.
- BrowserStack/Sauce não substituem VM Windows para testar a janela WPF nativa. A device farm de browser não é prova de execução nativa do desktop.

**B. Web e navegadores:**
- Playwright já está instalado no fluxo existente. Usar sharding `--shard=x/y` e workers dimensionados pela capacidade do executor; separar Chromium, Firefox e WebKit e matrizes de viewport/locale.
- BrowserStack Automate suporta Playwright em browsers/desktops e execução paralela; usar para páginas web e controles web, não para afirmar teste de WPF nativo.
- Fontes: https://playwright.dev/docs/test-sharding ; https://playwright.dev/docs/test-parallel ; https://www.browserstack.com/docs/automate/playwright

**C. Android/iOS em device farms (somente quando o pacote mobile aplicável existir; não iniciar escopo Android nesta fase):**
- Google Cloud **Developer Device Platform — Device Run**: substituto estratégico a avaliar para Firebase Test Lab; executa testes em dispositivos Android físicos/virtuais e iOS físicos, com múltiplos `--device`, sessões assíncronas e shards. Está em Preview/Pre-GA; validar disponibilidade, região, quotas e custo. Fonte: https://docs.cloud.google.com/developer-device-platform/device-run
- **BrowserStack App Automate**: aparelhos Android/iOS reais, Appium/Espresso/XCUITest/Maestro e sessões paralelas; exige plano/licenças paralelas. Fonte: https://www.browserstack.com/docs/app-automate/appium/overview
- **Sauce Labs**: Virtual Device Cloud e Real Device Cloud, automação paralela em combinações browser/OS e dispositivos móveis. Conferir preço e paralelismo contratado antes de usar. Fontes: https://saucelabs.com/products/virtual-device-cloud ; https://saucelabs.com/products/mobile-testing/real-device-cloud
- **Firebase Test Lab**: já consta do catálogo; evitar nova dependência estrutural enquanto a migração para Developer Device Platform estiver em curso. Fonte: https://firebase.google.com/docs/test-lab/migrate

### Faixa 3 — engenharia de áudio e avaliação
- Reutilizar WhisperX, mVocalToolkit, Qwen3-ASR, Whisper.NET, FFmpeg, librosa, DTW/chroma e serviços existentes listados em `RETOMADA_ATUAL.md`; não instalar cópias paralelas antes de medir uma lacuna.
- Harness de benchmark deve executar engines elegíveis em paralelo sobre o mesmo áudio autorizado, com versões e hashes registrados; comparar timestamps/token, cobertura, confiança lexical/acústica, drift, mediana/P95/máximo e abstenção. Não fazer média cega nem escolher engine por velocidade sem precisão.
- Reutilizar `tools/whisperx-aligner/run_validation_batch.py` e seu sampler psutil existente dos lotes 61–63; não duplicar coletor.
- Corpus e chaves não podem ser enviados ao repo público sem autorização. Sem corpus, executar apenas preparação do harness e manter o gate BLOCKED.

## Matriz proposta de execução rápida (alvo de planejamento; não é promessa)
| Janela | Trabalho paralelo | Saída verificável |
|---|---|---|
| 0–30 min | verificar acessos, contas, quotas, secrets e preparar workspaces isolados | checklist de pré-requisitos e limites reais |
| 30–90 min | agentes A–E em tarefas não sobrepostas; auditoria do pipeline | relatórios e diffs isolados |
| 60–150 min | shards Playwright + testes de contrato em runners independentes; iniciar VM Windows se acesso disponível | relatórios por shard/OS, logs e vídeos |
| 120–210 min | benchmark local das engines já instaladas sobre amostras autorizadas disponíveis; medição i5/Xeon se hardware disponível | CSV/JSON com mediana/P95/máximo/RTF/CPU/RAM |
| 180–270 min | revisão humana dos diffs, integração sequencial por lote, executar apenas gates impactados | commits separados, CI terminal e evidência |
| 240–300 min | atualizar estado, lacunas externas e próximos passos | checkpoint reproduzível no GitHub |

As janelas podem sobrepor-se; não somar durações como se fossem execução sequencial. Limites de paralelismo dependem de CPU, RAM, quotas, plano, disponibilidade de dispositivos, credenciais e custo. Não disparar serviços pagos sem aprovação explícita.

## Skills e instruções a avaliar
- Repositórios de skills já catalogados: https://github.com/anthropics/skills ; https://github.com/openai/skills ; https://github.com/ComposioHQ/awesome-claude-skills ; https://github.com/VoltAgent/awesome-agent-skills
- OpenHands public skills/extensions: https://github.com/OpenHands/extensions
- Skills prioritárias: .NET/C# testing; Playwright; FlaUI/Windows UI Automation; Appium/Maestro; CI/CD optimization; audio signal processing; forced alignment; Music Information Retrieval; DTW; model evaluation; secure code review.
- Nenhuma skill deve ser executada automaticamente só por ter sido encontrada. Fixar versão/commit, revisar instruções e scripts, auditar licença, permissões, rede, segredos e dependências. Não permitir que skill externa altere escopo protegido.

## Pré-requisitos externos que o usuário precisa disponibilizar/autorizar
- Conta/credenciais e plano de BrowserStack ou Sauce Labs, se escolher device/browser cloud comercial.
- Projeto Google Cloud, faturamento/quotas/API habilitada para Device Run, se escolher essa rota.
- Acesso a VM Windows remota ou runners próprios para executar FlaUI em WPF.
- Acesso habilitado ao Codex Cloud, Claude Code ou Copilot coding agent conforme plano/conta; nenhum desses acessos é presumido.
- Trust anchor/manifesto legítimo do fornecedor e adapter licenciado/autêntico para 14A/14B.
- Gravações vocais e instrumentais PT-BR autorizadas, separadas por música/arranjo, com duas anotações independentes e adjudicação para 14E.
- Acesso físico ao Intel i5 e Xeon para 14D e aceite humano de Holyrics para 14F.

## Critérios de sucesso da aceleração
- Tempo de ciclo medido antes/depois em mesma classe de alteração e cobertura.
- Número de tarefas/shards realmente simultâneos e taxa de utilização.
- 100% dos gates obrigatórios mantidos; nenhuma redução de threshold ou exclusão de testes para acelerar.
- Taxa de falhas/regressões e tempo de retrabalho não podem piorar.
- Todo resultado externo precisa de SHA do código, versão do runner/OS, configuração, logs e artefatos.
- A meta de 80–90% só será declarada quando a medição demonstrar redução comparável; caso contrário registrar o ganho real.

## Correção de precedência
A regra atual é **Principal-first** em `feature/ai-sync-original-left`; depois de validação integral, portar seletivamente para `feature/ai-sync-equipe-right`. Qualquer texto antigo do catálogo que diga “Equipe primeiro” está superado por esta regra.

## Próxima ação
Primeiro consolidar este plano no branch Principal; depois preparar um lote de infraestrutura sem alterar o produto: inventariar os testes independentes e configurar execução paralela/sharding e exportação padronizada de evidências. Só então delegar mudanças de código a agentes com acessos confirmados.
