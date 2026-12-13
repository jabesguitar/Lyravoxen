# Catálogo de ferramentas de testes, áudio e skills — 10/12/2026

## Objetivo e regras
Catálogo de ferramentas para acelerar testes multiplataforma e avaliação acústica; registro para avaliação, não significa instalação ou aprovação automática.
- Auditar compatibilidade, manutenção, licença, dependências, segurança, custo, privacidade e suporte Windows antes de adotar.
- Priorizar open source/local. Serviços cloud pagos exigem aprovação.
- Compilação, mocks, adaptadores simulados e testes estáticos não provam sincronismo acústico funcional.
- Sincronismo só é promovido com gravações autorizadas, evidências reproduzíveis e métricas.
- Preservar regras atuais: não alterar main, não fazer merge, não misturar Principal/Equipe, não alterar Android/APK/DeX. Validar Equipe primeiro; portar seletivamente para Principal conforme protocolo.

## 1. Frameworks de teste e automação
| Ferramenta | Repositório | Aplicação |
|---|---|---|
| Appium | https://github.com/appium/appium | Automação de Android/iOS; candidato mobile |
| Maestro | https://github.com/mobile-dev-inc/Maestro | Fluxos E2E de UI Android/iOS |
| Playwright | https://github.com/microsoft/playwright | Navegadores, portais, páginas web e regressão visual |
| FlaUI | https://github.com/FlaUI/FlaUI | UI automation .NET para Windows, Win32, WPF, WinForms |
| WinAppDriver | https://github.com/microsoft/WinAppDriver | UI automation Windows por WebDriver; verificar manutenção |
| pytest | https://github.com/pytest-dev/pytest | Testes Python e harness de áudio |
| Detox | https://github.com/wix/Detox | E2E React Native; usar apenas se a stack for React Native |

## 2. Farms de dispositivos reais
| Plataforma | Link | Capacidades e observações |
|---|---|---|
| AWS Device Farm | https://docs.aws.amazon.com/devicefarm/ | Android/iOS físicos, execução automatizada em paralelo e acesso remoto; serviço comercial por uso |
| BrowserStack | https://www.browserstack.com/ | Catálogo extenso de dispositivos reais e automação; comercial |
| Sauce Labs | https://saucelabs.com/ | Teste manual e automatizado em dispositivos reais; comercial |
| Kobiton | https://kobiton.com/ | Acesso remoto e automação em aparelhos físicos; comercial |
| TestMu AI (LambdaTest) | https://www.testmuai.com/ | Navegadores e dispositivos reais/virtuais; planos e limites variáveis |
| Google Developer Device Platform | https://cloud.google.com/ | Device Run, streaming e catálogo; pré-GA na data da pesquisa |
| Firebase Test Lab | https://firebase.google.com/docs/test-lab/migrate | Legado em descontinuação; encerramento anunciado para 30/09/2027. Não criar dependência nova; planejar migração para Developer Device Platform |

## 3. Áudio, música, canto e sincronização
| Projeto | Repositório | Papel potencial | Observação |
|---|---|---|---|
| WhisperX | https://github.com/m-bain/whisperX | ASR, timestamps por palavra, alinhamento e diarização | Alinhamento de fala não garante alinhamento de canto; projeto com releases recentes |
| Montreal Forced Aligner | https://github.com/MontrealCorpusTools/Montreal-Forced-Aligner | Alinhamento forçado texto/áudio com modelos acústicos/fonéticos | Validar português brasileiro cantado, dicionário e modelos |
| Essentia | https://github.com/MTG/essentia | DSP, tonalidade, descritores, Music Information Retrieval | AGPL-3.0; revisão jurídica obrigatória antes de incorporação |
| madmom | https://github.com/CPJKU/madmom | Beat tracking e análise musical | Auditar manutenção, dependências e modelos |
| librosa | https://github.com/librosa/librosa | Espectrogramas, cromas, ritmo e features | Biblioteca de análise, não sincronizador pronto |
| Spotify Basic Pitch | https://github.com/spotify/basic-pitch | Estimativa/transcrição de notas | Complementar; não faz alinhamento lexical |
| pyannote.audio | https://github.com/pyannote/pyannote-audio | Segmentação e diarização de voz | Auditar licença/modelos e requisitos de acesso |
| SpeechBrain | https://github.com/speechbrain/speechbrain | Toolkit de fala e áudio | Avaliar tarefa específica e custo computacional |
| DTAIDistance | https://github.com/wannesm/dtaidistance | Dynamic Time Warping | Comparador temporal, não prova isolada de sincronismo |
| tslearn | https://github.com/tslearn-team/tslearn | DTW e séries temporais | Avaliar performance/integrabilidade |
| mir_eval | https://github.com/craffel/mir_eval | Métricas de avaliação MIR | Avaliação, não motor de produção |
| Demucs | https://github.com/facebookresearch/demucs | Separação vocal/acompanhamento | Repositório original informa manutenção limitada/encerrada |
| Demucs fork | https://github.com/adefossez/demucs | Fork a avaliar | Auditar atividade, compatibilidade e licença |
| stable-ts | https://github.com/jianfch/stable-ts | Estabilização de timestamps Whisper | Arquivado em 30/05/2026; não adotar como dependência central nova |

## 4. Catálogos de skills para auditoria
- https://github.com/anthropics/skills
- https://github.com/openai/skills
- https://github.com/ComposioHQ/awesome-claude-skills
- https://github.com/VoltAgent/awesome-agent-skills

Categorias a procurar: Audio Signal Processing; Forced Alignment; Music Information Retrieval; Dynamic Time Warping; Singing Voice Analysis; Source Separation; Automated Mobile Testing; Desktop UI Automation; CI/CD Optimization; AI Model Evaluation. Skills não são modelos: só adotar após auditoria de instruções, versão, compatibilidade, dependências e segurança.

## 5. Esteira de validação proposta para Lyravoxen
1. CI de compilação e análise estática (.NET, Rust, Python).
2. Testes determinísticos de extratores, parser WAV/PCM, integridade de stems e chroma temporal.
3. Dataset versionado de gravações autorizadas, com metadados (origem, duração, sample rate, canais e condições).
4. Testes acústicos independentes comparando vocal de referência, playback instrumental e letra.
5. Métricas: mediana, P95, máximo, drift, cobertura, similaridade, confiança lexical/acústica e margem de ambiguidade.
6. Resultado explícito: aceitar / revisão humana / abster-se. Nenhum timestamp deve alimentar projeção sem validação acústica.
7. E2E de UI em desktop e mobile conforme arquitetura real; device farm quando houver build instalável.
8. Evidências: logs, vídeos, versão dos motores/modelos e resultado por dispositivo/fixture.

## 6. Adoção recomendada
- Baixo custo inicial: Playwright para páginas web, FlaUI para Windows/.NET, pytest para harness Python; Appium ou Maestro depois de confirmar stack móvel.
- Sincronismo: benchmark comparativo de WhisperX, MFA, librosa, madmom, DTW e mir_eval com gravações autorizadas; não substituir motores automaticamente.
- Dispositivos reais: prova de conceito com AWS Device Farm ou BrowserStack; comparar custo, cobertura, evidências e integração CI.
- Skills: selecionar uma por vez, fixar versão e escrever critérios de aceitação.

## 7. Diagnóstico dos CIs #3540 e #3541 — 10/12/2026
- Run 48628150431 / #3540 / commit 479620421899155cb0f115dd2718de393f3172b1: cloud-worker-tests passou; build falhou no passo Test cue timeline, teste “14.3B abstém quando duas subsequências igualmente fortes disputam top-1”.
- Run 48629001206 / #3541 / commit 1817ee560fd0ad10087169983cfdba48df7ec544: o mesmo teste continuou falhando após a alteração na margem.
- Restore, build .NET, engine Rust, validações de assets e bundle passaram. Não é falha geral de infraestrutura.
- Próxima ação: revisar formação/agrupamento dos candidatos temporais. Deduplicar variantes da mesma ocorrência sem descartar ocorrências temporalmente distintas; ocorrências distintas igualmente fortes devem resultar em abstenção. Criar testes de regressão para ambas as condições.

## 8. Integridade dos indicadores
Registrar somente resultados observados. Não atribuir percentuais funcionais sem teste real correspondente. Compilação, teste sintético, UI em emulador e execução em aparelho real são evidências diferentes. Fixture sintético não equivale a validação com gravação musical real.


## 9. Agentes de engenharia e orquestração paralela (pesquisa 11/12/2026)
| Ferramenta | Link | Uso potencial | Limites/controles |
|---|---|---|---|
| OpenAI Codex Cloud | https://help.openai.com/pt-br/articles/20001545-using-codex-cloud | tarefas isoladas em VMs cloud, edição e execução de testes; ambiente reutilizável | requer acesso/plano, repo conectado e ambiente configurado; revisar diffs/commits |
| Claude Code | https://code.claude.com/docs/en/overview | subagentes, sessões paralelas/background, auditoria e tarefas de engenharia | requer instalação/conta; limitar permissões e worktrees |
| GitHub Copilot coding agent | https://github.com/features/copilot | delegar issues e acompanhar sessões paralelas | recursos/agents dependem do plano e configuração |
| OpenHands Agent Canvas/SDK | https://github.com/OpenHands/OpenHands ; https://github.com/OpenHands/software-agent-sdk | orquestrar vários agentes self-hosted em Docker/VM/cloud; integra agentes ACP | exige infraestrutura, modelos, secrets e configuração próprios |

## 10. Matriz de device farms e limites de aplicação
| Ferramenta | Link | Uso apropriado | Limite para este projeto |
|---|---|---|---|
| BrowserStack Automate | https://www.browserstack.com/docs/automate/playwright | Playwright em browsers/desktop OS; sessões paralelas | não substitui VM Windows com FlaUI para janela WPF nativa |
| BrowserStack App Automate | https://www.browserstack.com/docs/app-automate/appium/overview | Appium/Espresso/XCUITest/Maestro em aparelhos reais Android/iOS | requer pacote mobile e licenças de paralelismo; não aplicar ao escopo desktop atual |
| Sauce Labs Virtual Device Cloud | https://saucelabs.com/products/virtual-device-cloud | matrizes virtuais browser/OS em paralelo | conferir limites e preço do plano |
| Sauce Labs Real Device Cloud | https://saucelabs.com/products/mobile-testing/real-device-cloud | Android/iOS físicos, automação Appium/Espresso/XCUITest | não substitui teste nativo WPF |
| Google Developer Device Platform — Device Run | https://docs.cloud.google.com/developer-device-platform/device-run | Android físico/virtual e iOS físico; múltiplos dispositivos e shards | Preview/Pre-GA; validar região, quotas, API, custo e disponibilidade |
| Firebase Test Lab | https://firebase.google.com/docs/test-lab/migrate | matriz de testes Android existente | tratar migração para Developer Device Platform; não criar nova dependência estrutural |
| VMs Windows (Azure VM Scale Sets/DevTest Labs ou AWS EC2 Windows) | https://learn.microsoft.com/azure/virtual-machine-scale-sets/overview ; https://docs.aws.amazon.com/AWSEC2/latest/WindowsGuide/ | runners Windows independentes para FlaUI/WPF e testes nativos | custo/quotas; requer orquestração, licenças e artefatos seguros |

## 11. Paralelização sem perda de qualidade
- Playwright suporta workers locais e sharding em múltiplas máquinas com `--shard=x/y`; shards independentes podem executar em paralelo. Referências: https://playwright.dev/docs/test-sharding e https://playwright.dev/docs/test-parallel.
- Separar execução por tipo: (a) testes unitários/contratuais; (b) Windows nativo FlaUI; (c) browser E2E; (d) áudio/harness; (e) device farm mobile quando autorizado. Só paralelizar testes independentes e isolar diretórios/artefatos.
- O workflow Windows atual serializa runs por branch com `cancel-in-progress: false`; manter essa proteção para não cancelar uma CI ativa. Ganho de paralelismo deve vir de shards/runners dentro de uma execução ou de infraestrutura externa, não de pushes concorrentes.
- Para WPF, usar VMs Windows com FlaUI. BrowserStack/Sauce de navegador não são prova de execução do app desktop nativo.
- Para sincronismo, executar engines em paralelo apenas sobre o mesmo corpus autorizado, preservando versão/hash/proveniência e métricas independentes. Não fazer média cega nem reduzir thresholds.

## 12. Precedência e correção de registro
- Regra vigente: **Principal-first** em `feature/ai-sync-original-left`, portagem seletiva posterior para `feature/ai-sync-equipe-right`. Esta regra prevalece sobre qualquer texto anterior neste catálogo que diga “Validar Equipe primeiro”.
- Plano de execução, agentes, pré-requisitos, matriz de até cinco horas e critérios para medir a meta de aceleração: `docs/ACCELERACAO_PARALELA_AGENTES_E_DEVICE_FARMS_2026-12-11.md`.
- Não ativar serviços pagos, credenciais ou agentes externos sem acesso e autorização explícitos. Meta 80–90% é objetivo não medido; reportar somente ganho comprovado.

## 13. Agentes gratuitos/quota-compatíveis — verificação 11/12/2026

| Ferramenta | O que realmente oferece | Custo/limite verificado | Papel selecionado / restrição |
|---|---|---|---|
| OpenAI Codex (app/CLI local) | Agente de programação, edição, revisão e execução de testes em workspace local | Incluído no ChatGPT Go com uso limitado; Codex Cloud não está incluído no Go | Implementador principal auxiliar, em worktree local. Não prometer Cloud. https://help.openai.com/pt-br/articles/11369540-using-codex-with-your-chatgpt-plan |
| Antigravity CLI (`agy`) | Agente de terminal local, com agentes paralelos/background, subagentes, navegador, tarefas agendadas e contexto via AGENTS.md/GEMINI.md | Plano Individual gratuito com quota básica semanal significativa, sem número fixo de chamadas/dia; sem overage pago. Remote Agents em nuvem exigem Google AI Pro/Ultra | Auditor e subagentes em worktrees isolados; `agy usage` monitora quota; https://antigravity.google/docs/plans/ |
| CodeRabbit OSS | Revisão automatizada de pull requests e achados de qualidade/segurança | Revisões gratuitas para repositórios públicos após instalar a GitHub App; limites de uso aplicam-se | Revisor independente de PR; requer instalação do usuário; https://www.coderabbit.ai/oss |
| GitHub Copilot Free | Agente local/CLI e assistência no editor com uso limitado | Plano Free tem uso limitado; agente de nuvem/atribuição de tarefas não incluídos | Fallback local; não duplicar Codex; https://github.com/features/copilot/plans |
| Kilo Code | Cliente open-source para VS Code/JetBrains/CLI, agentes e modelos locais | Cliente gratuito; inferência pode ser cobrada. Rotas gratuitas ou Ollama/LM Studio podem evitar custo, conforme modelo e hardware | Reserva opcional, somente com modelo local/gratuito verificado; https://kilo.ai/pricing |
| Cline / Aider | Clientes open-source de codificação assistida | Cliente gratuito, inferência via API normalmente cobrada; local model pode ser sem custo de API | Não ativar sem rota de inferência gratuita/local; https://cline.bot/pricing ; https://aider.chat |
| Qodo | Revisão agentic de PR | Trial de 14 dias, sem plano gratuito permanente | Excluído por restrição de custo; https://www.qodo.ai/pricing/ |
| Huawei | Agente mencionado pelo usuário, notificações recebidas, mas não funcionou | Sem execução confiável demonstrada | Proibido até nova autorização do usuário |
| OpenHands/Railway | Agente auto-hospedado | Quota/tokens Railway esgotados/suspensos para este projeto | Excluído; não reativar |

### Regra operacional dos agentes
1. ChatGPT é o integrador e executor principal; Codex local implementa quando iniciado/conectado.
2. Antigravity CLI (`agy`) faz auditoria independente/subagentes sem escrever nos mesmos arquivos do Codex.
3. CodeRabbit revisa PRs quando instalado; não substituir testes ou revisão humana.
4. GitHub Actions é a fonte oficial de CI. Nenhum agente pode afirmar sucesso sem job/run observado.
5. Todos leem AGENTS.md e RETOMADA_ATUAL.md; Gemini usa GEMINI.md como import de AGENTS.md; Copilot recebe instrução curta para ler AGENTS.md.
6. Não ativar serviços pagos, API keys pagas ou quota Railway. Uma única tarefa de escrita por worktree/branch de cada vez.

## 14. Ferramentas de anotação/validação acústica — atualização 11/12/2026

| Ferramenta | Uso | Status |
|---|---|---|
| ELAN | Duas anotações independentes em tiers alinhados; export EAF; o conversor do repo agora importa EAF | Selecionado para anotação humana; EAF importador passou #3779 |
| Sonic Visualiser | Inspeção de waveform/espectrograma e camadas temporais; export CSV/TSV | Selecionado para inspeção; não é motor de alinhamento |
| Montreal Forced Aligner `portuguese_mfa` | Alinhamento preliminar de português brasileiro/europeu, licença CC-BY-4.0 | Candidato comparativo; não aprovado para canto até benchmark real |
| WhisperX / mVocalToolkit / Qwen3-ASR / chroma-DTW | Engines e features já existentes no projeto | Reutilizar; não duplicar ou substituir sem benchmark |

Referências oficiais: https://www.mpi.nl/tools/elan/docs/manual/Pref_Introduction.html ; https://sonicvisualiser.org/doc/reference/5.2.1/en/ ; https://huggingface.co/MontrealCorpusTools/portuguese_mfa


## 15. Corpora externos PT-BR — pesquisa 11/12/2026

| Corpus | Conteúdo e utilidade | Direitos/acesso | Decisão |
|---|---|---|---|
| CoVox (2025, Max Planck) | 1.320 vocalizações de 22 cantoras; seis melodias brasileiras; três estilos de canto, duas condições de fala; letras em PT-BR e vocalizações /lu/. Útil para alinhamento vocal em canto e robustez de estilo. Não traz timestamps de palavras prontos nem instrumental de playback. | Consentimento escrito para compartilhamento anônimo não comercial; CC BY-NC-SA. https://osf.io/cgexn/ | Candidato para pesquisa não comercial somente; não usar no produto/distribuição comercial nem redistribuir sem compatibilidade de licença. Ainda não baixado. |
| MSingers / UFRGS (SBCM 2017) | 114 arquivos, dez excertos corais brasileiros, quatro vozes, mixdown, tracks vocais individuais, partituras e pitch tracks pYIN; WAV 44,1 kHz/24-bit. Útil para pitch tracking, voice assignment e comparação de stems. Não fornece alinhamento lexical e não inclui instrumental playback separado. | Artigo aponta http://inf.ufrgs.br/~rschramm/projects/msingers/; disponibilidade atual e licença/consentimento dos áudios não confirmados. | Somente candidato; não baixar/usar até confirmar acesso e direitos. |

Regra: corpus de pesquisa não substitui corpus autorizado para produto. Não confundir CC de artigo com licença das gravações. CoVox e MSingers não validam transferência de referência vocal para instrumental por si só.


### Correção de atualização — 11/12/2026
O antigo Gemini CLI deixou de servir contas individuais gratuitas em 18/06/2026. A alternativa individual gratuita atual é Antigravity CLI (`agy`), com quota básica semanal e sem quantidade fixa de chamadas/dia. Gemini CLI permanece para licenças empresariais Code Assist e API/Vertex pagos; não usar como agente gratuito. Não confundir Antigravity CLI local com Remote Agents em nuvem, que exigem Google AI Pro/Ultra. Referências: https://developers.googleblog.com/an-important-update-transitioning-gemini-cli-to-antigravity-cli/ ; https://antigravity.google/docs/plans/ ; https://antigravity.google/docs/cli/commands/usage/

## 13. Links diretos verificados para ativação — 12/12/2026
Objetivo: reduzir a intervenção do usuário a login/autorização inicial, sem exigir contratação de planos caros. Os links abaixo foram conferidos em fontes oficiais; disponibilidade de quota e recursos pode variar por conta/região.

### Agentes de engenharia
| Ferramenta | Cadastro/instalação direta | Custo/limite confirmado | Papel no Lyravoxen |
|---|---|---|---|
| OpenAI Codex | https://chatgpt.com/codex ; https://help.openai.com/pt-br/articles/11369540-using-codex-with-your-chatgpt-plan | Incluído no ChatGPT Go com limites; Codex Cloud não incluído no Go. Usar app/CLI local, não prometer Cloud. | Implementador local primário auxiliar; worktree isolado e AGENTS.md. |
| Google Antigravity | https://antigravity.google/download ; CLI docs: https://antigravity.google/docs/cli/getting-started | CLI/IDE download disponível; autenticação Google e quota do plano aplicável. Remote Agents em nuvem exigem plano Google AI Pro/Ultra conforme documentação. | Auditoria e tarefas auxiliares/subagentes em workspace isolado. |
| CodeRabbit OSS | https://github.com/apps/coderabbitai ; https://www.coderabbit.ai/oss | Revisões para repositórios públicos após instalação/autorização da GitHub App; sujeito a limites OSS. | Revisor independente de PR; não implementar código. |
| GitHub Copilot Free | https://github.com/features/copilot/plans | US$0; 2.000 completions/mês e uso limitado de chat/agente; sem cloud agent incluído no Free. | Alternativa local leve, não duplicar papel do Codex. |
| OpenHands self-hosted | https://github.com/OpenHands/OpenHands ; https://hub.openhands.dev/pricing | Open source self-hosted gratuito, mas requer máquina/VM e modelo/backend; não inclui inferência gratuita. Plano Teams comercial. | Orquestração opcional somente fora de Railway suspenso, sem custos de modelo. |

### Anotação e análise acústica — gratuitas/open-source
| Ferramenta | Download/documentação | Papel |
|---|---|---|
| ELAN | https://archive.mpi.nl/tla/elan | Anotação independente de áudio em tiers e exportação EAF; o importador EAF já existe no avaliador do projeto. |
| Sonic Visualiser | https://sonicvisualiser.org/download.html | Inspeção visual, espectrogramas e marcação de eventos musicais; não é sincronizador automático. |
| Montreal Forced Aligner | https://montreal-forced-aligner.readthedocs.io/ ; https://github.com/MontrealCorpusTools/Montreal-Forced-Aligner | Alinhamento forçado como baseline comparativo; validar modelo PT-BR em canto antes de qualquer adoção. |
| WhisperX | https://github.com/m-bain/whisperX | ASR/alinhamento auxiliar; timestamps de fala não provam alinhamento de canto. |
| librosa | https://librosa.org/ ; https://github.com/librosa/librosa | Features/áudio, chroma e análise para benchmark. |
| mir_eval | https://github.com/mir-evaluation/mir_eval | Métricas e avaliação MIR, não engine de produção. |

### Ordem mínima de ativação para o usuário
1. Entrar no Codex com a conta ChatGPT já existente; não comprar plano adicional para começar.
2. Instalar Antigravity para Windows e entrar com conta Google; selecionar quota gratuita/individual e nunca habilitar cobrança/overages.
3. Instalar CodeRabbit no repositório público e autorizar somente o acesso necessário a pull requests.
4. ELAN e Sonic Visualiser são downloads locais gratuitos; não exigem contratação de plano.
5. Não instalar/ativar OpenHands no Railway atual; self-hosted só será considerado se houver máquina local disponível e modelo de custo zero.

### Política de acesso e segurança
- Nunca colar tokens, senhas ou chaves privadas no chat, em issues ou no repositório.
- Autorizar apenas o repositório Lyravoxen e permissões mínimas. Agentes escritores devem usar worktrees/branches isoladas; nunca dois escritores no mesmo arquivo/branch.
- Não pagar assinatura, créditos, overages, device farm ou API key sem aprovação expressa do usuário.
- Ferramentas são candidatas até conexão e execução observada; instalar não significa agente ativo.
- Fontes oficiais consultadas em 12/12/2026: OpenAI Help Center, Google Antigravity Docs/Download, GitHub Copilot Plans, CodeRabbit OSS, OpenHands Pricing, ELAN MPI e Sonic Visualiser.

## 16. Registro operacional confirmado dos agentes — 12/12/2026

### Papéis definidos para Lyravoxen (Principal-first)
| Agente/ferramenta | Papel definido | Estado comprovado nesta sessão | Regra de uso |
|---|---|---|---|
| ChatGPT (esta conta) | Coordenador técnico, auditor de continuidade, integrador e executor via GitHub conectado | Ativo nesta conversa; acesso GitHub confirmado | Não alegar execução local ou trabalho em segundo plano após o fim da sessão. |
| CodeRabbit | Revisor independente de PRs e qualidade | Instalado no GitHub para jabesguitar/Lyravoxen; tela mostrou Automatic reviews = Enabled, Incremental review = Enabled e Code guidelines = Enabled; Auto approvals = Disabled | Revisar PRs; não implementar nem aprovar automaticamente. Confirmar reviews reais quando houver PR elegível. |
| OpenAI Codex (app/CLI local) | Implementador auxiliar, execução de testes locais e alterações em worktree isolada | Pendente: página de download foi aberta; autenticação e workspace local ainda não foram comprovados | Só considerar ativo após app instalado, login ChatGPT e abertura do repositório na branch feature/ai-sync-original-left. |
| Google Antigravity | Auditor independente/subagentes em worktree separada | Bloqueado: aplicativo abriu, mas a conta Google exibiu mensagem de inelegibilidade etária (requisito 18+ e idade verificada). Não autenticado nem operacional | Não contornar restrição, não usar conta de terceiro nem Enterprise SSO sem elegibilidade real. |
| GitHub Actions | CI oficial e fonte de status de build/testes | Integrado ao repositório; #3779 é o último sucesso funcional previamente verificado | Reportar run, SHA, jobs e artefatos; CI não comprova sincronismo acústico real. |
| Railway/OpenHands | Nenhum papel operacional no momento | Suspenso pelo limite de quota/token; automações desativadas | Não reativar nem gastar créditos sem autorização expressa. |

### Protocolo de colaboração
1. A colaboração é coordenada pelo ChatGPT, mas cada ferramenta externa precisa de autenticação e acesso próprios. Registrar uma ferramenta no catálogo não cria conexão técnica nem execução autônoma.
2. Até Codex autenticar, ChatGPT executa ações possíveis via GitHub MCP; CodeRabbit revisa PRs conforme configuração confirmada. Antigravity permanece indisponível.
3. Quando Codex estiver ativo, atribuir-lhe uma tarefa de escrita por vez em worktree local baseada em feature/ai-sync-original-left. Não permitir dois escritores no mesmo arquivo/branch.
4. CodeRabbit atua como revisor, nunca como aprovador automático. O usuário mantém aprovação de alterações e merges.
5. Não afirmar execução simultânea até haver tarefa, conexão, saída e evidência verificadas para cada agente.
6. Não prometer execução contínua entre conversas. Automatizações futuras exigem configuração explícita e serviço habilitado.
7. Restrições imutáveis: não alterar main, não fazer merge, não alterar Android/APK/DeX, não tocar Equipe congelada, não mudar layout/player/projeção/fallback sem necessidade demonstrada e autorização.

### Próxima ação técnica
Rastrear os call sites de AcousticAnchorCandidateProducer, SignedAcousticAnchorPairEvidenceTrustProvider e VocalToInstrumentalAnchorMapper; verificar o ponto de entrada do Assistente IA e identificar o bloqueio concreto de trust anchor/signer externo. Não criar outro mapper/evaluator. Sem signer confiável e corpus PT-BR autorizado, manter abstenção/revisão humana e score acústico 92/100.

## 12/12/2026 — Integração do artefato acústico no orquestrador incremental
- Alteração funcional na Principal: VocalPlaybackIncrementalSessionOrchestrator agora chama o AcousticAnchorCandidateProducer existente após extrair os dois fluxos de chroma, em vez de recalcular o alinhamento por um caminho separado.
- O orquestrador calcula SHA-256 dos arquivos vocal e instrumental antes e depois da extração; se qualquer arquivo mudar durante a extração, o resultado é ABSTAINED com audio_file_changed_during_extraction.
- O resultado incremental expõe CandidateEvidence (artefato unsigned), e o mapa PlaybackReferenceMapper é construído a partir dos candidatos existentes. Mantidos o binding de sessão/revisão, a exigência mínima de quatro âncoras e NeedsReview; nenhum WordCue, projeção ou aplicação automática é criada.
- Teste existente de sessão incremental ampliado para verificar o artefato unsigned e a abstenção quando o arquivo muda durante extração. Fixtures são placeholders/sintéticas, não gravações musicais reais.
- Commits: código 7fc0c2fd0374a8cac991b9ce66a69fb2c0e5b116; teste  d636f64f401295648f9e0948509366eeb17e3e5b; teste de mutação 8af12ded48db420080d664ca1077485b8be28051; correção de compilação 60d25c0ea0a4a1a577f350fd2d0161662259dd24.
- CI #3780 falhou por duas causas observadas: continuity_guard rejeitou marcadores ausentes em AGENTS/MEMORIA (corrigidos nos commits documentais 0925310 e memória atual) e compilação encontrou referência inexistente PlaybackReferenceMapper.MinimumAnchorCount (corrigida usando o mínimo efetivo 4 no commit 60d25c0). #3781 usou SHA anterior e também falhou pelas mesmas causas; #3782 foi cancelada pela fila de concorrência ao chegar commit mais novo.
- CI #3783 / run 48917261349 no SHA 60d25c0 estava IN_PROGRESS no último checkpoint; continuity_guard já passou e os quatro jobs de teste estavam executando. Aguardar resultado terminal antes de fechar esta etapa.
- Limites: esta integração é do serviço incremental, não integração da UI Assistente IA. O SignedAcousticAnchorPairEvidenceTrustProvider e VocalToInstrumentalAnchorMapper ainda não recebem evidência assinada do caminho de produção; não há signer/trust anchor de produção. Próxima etapa exige provisionamento host de chave pública confiável e assinatura por engine/worker independente, reutilizando trust anchors 14A já existentes. Sem isso, manter abstenção e revisão humana.
- Score acústico permanece 92/100; CI e fixtures não são validação acústica real. Último sucesso funcional antes desta alteração era #3779.

## 12/12/2026 — CI de recuperação e checkpoint de validação
- #3780 e #3781: falhas históricas deste patch, não sucesso. #3780/3781 apontaram (a) continuidade quebrada em arquivos de memória/AGENTS, restaurada no commit 092531087f6258cb8e82a53efc632e2fdeb84b93 e correção de MEMORIA; (b) referência inexistente a PlaybackReferenceMapper.MinimumAnchorCount, corrigida no 60d25c0; (c) cancelamento de sessão preemptado pela verificação de arquivo, corrigido em 1ff4cbb; (d) testes de guarda usavam caminhos fictícios, ajustados para arquivos temporários reais em 4780688.
- #3783 falhou por causa do caso de cancelamento após extração vocal; #3784 também usou fixture antiga e falhou no mesmo teste. Não reexecutar esses SHAs antigos.
- #3785 / run 48917531322 / SHA 47806881990129b1b0545b20f5daaac2f2f2cb31: no último checkpoint, cloud-worker-tests SUCCESS (19 steps), sync-engine-tests Windows SUCCESS (7 steps), Ubuntu SUCCESS (7 steps); Playwright public form passou, teste mobile remoto ainda estava em execução. Build/desktop smoke dependem da conclusão dos jobs.
- A etapa de evidência unsigned agora passou em Windows e Ubuntu junto com as regressões de cancelamento, stale revision e mutação de arquivos. Isso é evidência de testes automatizados sintéticos/contratuais, não de áudio musical real.
- Próxima lacuna técnica não é outro mapper: localizar e integrar a sessão incremental à tela Assistente IA Principal e, depois, ligar MapWithArtifact ao signer independente confiável usando os trust anchors 14A host-provisioned já existentes. Não criar segundo trust store. Nenhuma chave privada deve entrar no app/repositório. Sem gravações autorizadas + anotação independente + signer confiável, não elevar score acústico 92/100 nem liberar projeção.
- Agentes: CodeRabbit configurado (revisão automática habilitada, sem PR analisado ainda); Codex pendente de autenticação e abertura do workspace local; Antigravity bloqueado por elegibilidade da conta Google; ChatGPT coordena apenas nesta conversa/GitHub conectado. Não há execução multiagente simultânea comprovada.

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
| Automação ChatGPT Lyravoxen — avanço noturno | Continuidade agendada | PAUSED/DISABLED, prompt antigo; não está executando | Não duplicar nem presumir execução. Só reconfigurar após autorização específica. |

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

### Tarefas read-only pré-criadas para Codex local (12/12/2026)
- Issue #164 — call graph da integração Assistente IA Principal → sessão vocal/instrumental: https://github.com/jabesguitar/Lyravoxen/issues/164
- Issue #165 — auditoria de trust 14A, hostPublicTrustAnchors e signer independente: https://github.com/jabesguitar/Lyravoxen/issues/165
- Issue #166 — grafo de compilação/linked sources e cobertura de testes: https://github.com/jabesguitar/Lyravoxen/issues/166
- As três issues são auditorias read-only independentes e sem sobreposição de arquivos. Podem ser executadas por subagentes Codex em paralelo depois do login local; nenhuma foi atribuída a um agente externo nem iniciada automaticamente pelo ChatGPT. Entregas exigidas: paths/linhas, SHA, logs, comandos e gaps verificáveis.

### Correção de escopo UI — 12/12/2026
- MainWindow.AiStudioWorkspace.cs já chama o VocalPlaybackIncrementalSessionOrchestrator na comparação vocal→instrumental e apresenta diagnóstico e revisão humana. Não delegar tarefa para recriar essa integração.
- Lacuna restante: diagnóstico do EvidenceArtifactSha256/assinatura/confiança e integração ao mapper assinado existente, condicionada a signer independente e hostPublicTrustAnchors legítimo. Não criar novo botão/layout nem segundo fluxo.

- Issue #167 — implementação Codex, após CI #3786 terminal: acrescentar hash/produtor/método e estado UNSIGNED no texto diagnóstico já existente do AI Studio; sem novo botão/layout/mapper, sem assinatura simulada, sem aplicação à timeline: https://github.com/jabesguitar/Lyravoxen/issues/167
- Fila Codex consolidada: #164–#166 auditorias read-only independentes; #167 única tarefa de escrita delimitada, bloqueada até a CI #3786 terminar e até Codex estar autenticado.

### Comando inicial pronto para Codex local — usar após Sign in with ChatGPT
Abra o workspace local do Lyravoxen na branch feature/ai-sync-original-left e envie:

> Leia AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/TESTING_E_AI_TOOLCHAIN_CATALOG_2026-12-10.md e docs/ACCELERACAO_PARALELA_AGENTES_E_DEVICE_FARMS_2026-12-11.md antes de agir. Use o maior esforço de raciocínio disponível sem habilitar API paga/overages. Execute em paralelo três subagentes READ-ONLY e worktrees isoladas para as issues #164, #165 e #166. Não editem arquivos, não compartilhem worktree e devolvam relatório com paths/linhas, SHA, comandos, logs e bloqueios. Aguarde CI #3786 terminal. Depois que os relatórios forem revisados, execute a issue #167 como única tarefa de escrita, em worktree própria e sem sobreposição com outros agentes. Não altere main, não faça merge, não toque feature/ai-sync-equipe-right, Android/APK/DeX, XAML/layout, player, timeline/cues ativos, projeção/Holyrics ou fallback. Não crie mapper, evaluator, trust store, signer ou chave fictícia. Preserve NeedsReview/abstenção. Antes de terminar, rode os testes proporcionais, revise o diff e entregue commit SHA e logs.

Não iniciar #167 antes de #3786 terminar. Não presumir que subagentes foram executados só porque a instrução foi escrita; exigir resultados observáveis.

## Auditoria de agentes e codecs — 13/12/2026

**Execução observada nesta sessão**
- Quatro tarefas auxiliares Claude Sonnet 5.5 em Railway automation, todas sem escrita: (1) inventário de runtimes/codecs/corpus; (2) auditoria de testes 14B/14C e cobertura; (3) trust/security 14A; (4) revisão independente do commit 1a138948 e orçamento 14F.14/14F.15.
- Os três auditores concluíram sem alterações; o quarto executou localmente `dotnet run` em `tests/PlaybackReferenceMapper.Tests` e confirmou 14F.14/14F.15 sem falhas. A revisão independente calculou 24.072 leituras esperadas versus limite 24.148 para N=24.000 e dois segmentos.
- O ChatGPT permaneceu integrador principal e realizou o único commit de código desta rodada. Os relatórios foram registrados nas issues #164–#166; #167 foi encerrada porque o diagnóstico unsigned já estava implementado.
- Não confundir agentes de auditoria com agentes de implementação: nenhum deles editou, commitou ou fez push. Permissão de escrita do runner não foi testada.

**Codecs, engines e runtimes confirmados no repositório**
- Desktop: NAudio 2.2.1; Whisper.net e runtimes 1.8.1.
- WhisperX worker: `tools/whisperx-aligner/align.py`; modelo `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`.
- Setup Windows: Python 3.11, PyTorch CPU, WhisperX, psutil e FFmpeg via winget (`Gyan.FFmpeg`). O repositório não fixa versão de FFmpeg, WhisperX ou torch.
- AI Studio recebe vocal stem e instrumental como WAV PCM. FLAC é rejeitado pelo validador de WAV. A importação não faz transcodificação automática.
- Não há adapters de Demucs, UVR ou MFA em `src`/ `tools`; esses motores só aparecem como possibilidades em documentos. Não instalar pesos sem licença por checkpoint.
- VM auxiliar dos agentes: Python 3.12.3, .NET e Node; sem ffmpeg/ffprobe, whisperx, torch, demucs, mfa, cargo ou sox; 2 CPUs e RAM não mensurável. Não usar essa VM para benchmark 14D ou validação acústica.
- A execução real de WhisperX/FFmpeg deve ocorrer em Windows x64 provisionado pelo setup já existente; runners hospedados não substituem i5/Xeon físicos.

**Corpus e autorização**
- CoVox: CC BY-NC-SA, vocalizações PT-BR, sem playback instrumental pareado confirmado.
- MSingers: mixdown/stems SATB, mas licença e correspondência com instrumental de playback não confirmadas.
- Team BRAPA Public Corpus: listado com Custom ToS e link de Google Drive com login; não há confirmação de pares vocais/instrumentais. Contato público: contato@teambrapa.com.br.
- Nenhum corpus público atende ao gate de três pares PT-BR vocal/instrumental autorizados, letras, direitos/consentimento, duas anotações independentes, adjudicação e holdout.
