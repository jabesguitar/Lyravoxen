

## 04/12/2026 — Memory Guardian C2 planejado após CI #336

- CI #335 valida ComponentCallbacks2 process-scoped e DevicePowerPolicy MEMORY_PRESSURE; CI #336 valida patches atômicos de estado.
- Próxima integração: MutableSharedFlow de trim events com replay, LruCache de Drawable limitado por iconCacheEntries, Semaphore limitado por maxConcurrentVisualTasks, app drawer com loadIcon lazy apenas para itens visíveis.
- UI_HIDDEN deve limpar cache reconstruível; RUNNING_LOW/MODERATE/CRITICAL reduz cache conforme severidade; onLowMemory esvazia cache. Nunca apagar arquivos do usuário, letras, fila ou dados persistentes.
- DesktopPerformanceProfile deve ser detectado uma vez por Activity/sessão, sem polling de thermal headroom. A pressão transitória não muda o tier-base nem reduz fontes/canvas.



## 04/12/2026 — CI #335 aprovada / Memory Guardian inicial

- ComponentCallbacks2 process-scoped está implementado em DevicePowerRepository e validado pela CI #335 (98 unit +25 instrumented).
- RUNNING_MODERATE/LOW/CRITICAL e níveis de background relevantes ativam pressão transitória. UI_HIDDEN é diferenciado como sinal de liberação de caches, mas a liberação efetiva ainda não está conectada.
- Recuperação é verificada ao adquirir lease com lowMemory=false e >=512 MiB. O estado é preservado em updates de bateria/temperatura.
- DevicePowerPolicy MEMORY_PRESSURE ajusta polling de Pedidos para 60s; THERMAL_GUARD mantém prioridade com 90s.
- DesktopPerformancePolicy/Profile aceitam o sinal, porém o app drawer/Compose ainda precisa consumir cache/concorrência/preload na prática.



## 04/12/2026 — Memory Guardian process-scoped (commit 5869a1c)

- DevicePowerRepository registra uma única instância de ComponentCallbacks2 no applicationContext; sem polling contínuo e sem Activity/View retida.
- RUNNING_MODERATE/LOW/CRITICAL e níveis de background relevantes ativam pressão transitória. UI_HIDDEN é distinguido como sinal para liberar caches, não prova de pressão. onLowMemory ativa o guard.
- Estado de memória é preservado quando AndroidPowerMonitor publica bateria/temperatura. A recuperação é verificada em aquisição de lease, com lowMemory=false e pelo menos 512 MiB disponíveis.
- DevicePowerPolicy adiciona MEMORY_PRESSURE (poll de Pedidos 60s) e mantém THERMAL_GUARD prioritário (90s). Áudio, ACKs e dados não são cancelados.
- DesktopPerformancePolicy/Profile aceitam o sinal de trim sem alterar o tier-base. Integração de cache/UI e teste instrumentado do callback permanecem pendentes; CI #335 valida a implementação atual.

# Estratégia de energia, temperatura e desempenho — Lyravoxen Android / DeX

Atualizado em 03/12/2026. Branch: feature/android-foundation. minSdk 23 preservado.

## Implementado nesta etapa

- DevicePowerPolicy.kt: política pura NORMAL / BATTERY_SAVER / THERMAL_GUARD.
- AndroidPowerMonitor.kt: monitora bateria, carregamento, Battery Saver e status térmico.
- MainActivity.kt: inicia/encerra monitor conforme lifecycle e ajusta polling de Pedidos.
- DevicePowerPolicyTest.kt: cinco testes unitários.
- androidTestImplementation kotlin-stdlib 2.5.0: runtime explícito no APK instrumentado.

Política atual:
- NORMAL: polling de Pedidos 20 s.
- BATTERY_SAVER: 60 s quando Battery Saver ativo ou bateria <=20% sem carregar.
- THERMAL_GUARD: 90 s quando thermal status >= MODERATE (Android value 2).
- Nível de bateria desconhecido não é tratado como baixo.
- Carregamento desativa a condição automática de bateria baixa.
- Proteção térmica tem prioridade.

## Próximas camadas

1. Seletor Automático / Economia / Normal, persistido e visível nas configurações.
2. Reduzir animações, efeitos decorativos e atualizações não essenciais no modo econômico.
3. Adiar tarefas não essenciais em background; preservar áudio solicitado, ACKs e sincronização ao vivo.
4. Exibir diagnóstico de bateria, perfil ativo e estado térmico sem expor temperatura física.
5. Testes instrumentados de lifecycle, Battery Saver e callbacks térmicos.
6. Medir consumo e temperatura em aparelhos reais, comparando baseline e modo econômico.
7. Testar 720p/1080p, monitor, Wi-Fi, áudio e dock/Power Delivery.

## Tecnologias e referências

- PowerManager: Battery Saver, getCurrentThermalStatus (API 29+), getThermalHeadroom (API 30+) e listeners térmicos (API 29+). Headroom não deve ser consultado continuamente; pode retornar NaN sem suporte.
- PerformanceHintManager (API 31+): informa ao sistema a duração-alvo de workloads; não controla clocks nem substitui proteção térmica.
- Android Adaptive Performance Framework: amostra oficial Google com monitoramento térmico e ajuste de workload/frame rate.
- Media3 MediaSessionService: manter áudio iniciado pelo usuário em segundo plano.
- WorkManager: trabalho adiável e persistente, não substitui sincronização em tempo real.

Fontes:
- https://developer.android.com/reference/android/os/PowerManager
- https://developer.android.com/reference/android/os/PerformanceHintManager
- https://developer.android.com/topic/performance/background-optimization
- https://developer.android.com/about/versions/17/changes/bg-audio
- https://github.com/android/games-samples/tree/main/agdk/adpf

## Limites de engenharia

Um app comum não controla diretamente CPU/GPU/clocks e não pode garantir que o aparelho nunca aqueça. O Android e o fabricante mantêm o controle térmico final. HDMI/DP Alt Mode, brilho, rede, codec, carregamento e DisplayLink podem elevar consumo. Não manter wakelocks permanentes nem desabilitar proteções térmicas. DisplayLink exige hardware genuíno e validação própria.

## Critérios de aceite

- Sem perda de fila, letra, estado ou ACK ao alternar perfis.
- Sem crash em API 23–28; nesses aparelhos o monitor térmico fica indisponível.
- Sem regressão no Media3 em segundo plano.
- Redução mensurável de trabalho não essencial antes de throttling severo.
- Nenhum percentual de economia divulgado sem medições repetíveis.


## Expansão proposta: Lyravoxen Device Guardian

Proposta registrada em 03/12/2026; ainda não aprovada para implementação. Documento completo: [docs/LYRAVOXEN_DEVICE_GUARDIAN_PLAN.md](LYRAVOXEN_DEVICE_GUARDIAN_PLAN.md). Inclui Thermal Guard com histerese/headroom opcional, Battery & Charging Guardian, Adaptive Rendering/ARR, Memory Guardian, CPU/workload hints, Storage Integrity, Connectivity/USB Guardian, Session Recovery, Perfetto/Macrobenchmark/Baseline Profiles. Manter minSdk23 e feature detection; não controlar clocks/corrente, não prometer evitar todo aquecimento. O usuário ainda decidirá quais blocos aprova.

## 2026-12-03 — aprovação e integração com Freeze Guardian

O usuário aprovou todas as camadas Device Guardian. A estratégia energética passa a operar em conjunto com o Freeze Guardian, documentado em docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md. A política deve preservar áudio/MediaSession, fila, letras, Pedidos/ACKs e desktop externo antes de reduzir animações, previews, polling ou tarefas adiáveis.

A proteção anti-travamento inclui main-thread/ANR (StrictMode em debug e I/O fora da UI), Compose tracing, FrameTimeline/Perfetto, Macrobenchmark/Baseline Profiles, limites de concorrência/backpressure, lifecycle do Media3 separado da Activity, continuidade de áudio e recuperação idempotente do display externo. Nenhuma dessas camadas deve ser presumida pronta apenas por constar no plano: cada uma exige implementação, testes, CI e medição física.

Build #238 foi auditada e falhou em 1/15 instrumentados por NoClassDefFoundError kotlin.jvm.internal.Intrinsics no provider de teste. O provider Kotlin foi substituído por Java nos commits 4a9996f e 9fa3e47; a nova CI ainda precisa confirmar a correção.


## 04/12/2026 — Tier-base e pressão transitória
LITE/BALANCED/PREMIUM descreve capacidade sustentada do hardware. Memória disponível/lowMemory e thermal status não reclassificam o tier; reduzem temporariamente cache, preload, concorrência e trabalho não essencial. Android recomenda ComponentCallbacks2.onTrimMemory para sinais de memória, evitando polling repetitivo de getMemoryInfo. Commit A1 22250d2 aguarda CI.