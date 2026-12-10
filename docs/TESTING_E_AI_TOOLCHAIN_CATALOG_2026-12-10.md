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
