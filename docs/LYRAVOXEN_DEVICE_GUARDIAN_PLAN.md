# Lyravoxen Device Guardian — plano preventivo de proteção do aparelho

**Data:** 03/12/2026  
**Estado:** APROVADO PELO USUÁRIO EM 03/12/2026 — IMPLEMENTAÇÃO PROGRESSIVA AUTORIZADA  
**Projeto:** Lyravoxen Android / Desktop DeX  
**Branch:** feature/android-foundation  
**Compatibilidade-base:** minSdk 23; recursos avançados condicionados à API e ao hardware.

## Objetivo

Criar uma camada interna chamada **Lyravoxen Device Guardian** para adaptar a carga do aplicativo ao estado do celular durante sessões longas em monitor externo. O objetivo é reduzir risco de aquecimento excessivo, drenagem de bateria, pressão de memória, travamentos, perda de dados e desconexões.

O Guardian não deve prometer impedir aquecimento, substituir o gerenciamento térmico do Android, alterar clocks, controlar carregamento proprietário, desligar outros aplicativos ou exigir root/Shizuku. Ele toma decisões somente sobre recursos e tarefas do Lyravoxen e orienta o usuário quando o limite depende do hardware/sistema.

## Camadas propostas

### 1. Thermal Guard
- PowerManager thermal status API29+; fallback API23–28.
- Android 11/API30+: avaliar thermal headroom quando suportado, com baixa frequência e tratamento de NaN/indisponibilidade.
- Histerese para evitar alternância rápida de perfis.
- NORMAL, WARM, HOT, CRITICAL mapeados aos status oficiais, sem inventar temperaturas universais.
- WARM: reduzir animações, polling, efeitos e tarefas adiáveis.
- HOT: pausar trabalho não essencial, reduzir renderização pesada e avisar.
- CRITICAL: preservar dados e áudio essencial; interromper somente trabalho não essencial.
- Não tratar thermal headroom como temperatura física nem consultá-lo em loop.

### 2. Battery & Charging Guardian
- Monitorar nível, estado de carga e Battery Saver.
- Perfis Automático / Economia / Normal, com limiar configurável.
- Evitar wake locks permanentes, alarmes frequentes e polling redundante.
- WorkManager apenas para trabalho adiável/persistente; respeitar Doze/App Standby.
- Permitir escurecer a tela interna sem encerrar o desktop quando Android/hardware suportarem.
- Avisar sobre carga térmica durante carregamento; não tentar limitar corrente ou alterar tensão.
- Orientar carregador USB-C PD compatível, cabo/dock confiáveis, ventilação e evitar sol/superfícies que retenham calor.

### 3. Adaptive Rendering & GPU
- Avaliar Adaptive Refresh Rate (ARR) em Android 15 QPR1+ compatível; detectar suporte antes de usar.
- Em letras estáticas, evitar redraw contínuo e visualizador de áudio animado sem necessidade.
- Perfil econômico com transições reduzidas e taxa de atualização preferencial moderada quando suportada.
- Separar taxa do player de áudio da taxa de animação da interface.
- Perfis 1080p/60 e 720p/30 somente quando display e pipeline suportarem; não forçar modo não suportado.
- Consultar modos do display externo separadamente; ARR do painel do telefone não controla necessariamente o monitor externo.

### 4. Memory Guardian
- ComponentCallbacks2.onTrimMemory para liberar caches reconstruíveis quando UI ficar oculta ou sistema indicar pressão.
- Reduzir cache de imagens/miniaturas, buffers de preview e conteúdo WebView fora de uso.
- Evitar manter duas árvores Compose e superfícies pesadas sem necessidade.
- Limites explícitos de cache e carregamento sob demanda.
- Não usar System.gc() como estratégia rotineira.
- Persistir fila, letras, posição e estado para recuperação após morte de processo.

### 5. CPU & Workload Guardian
- Medir workloads antes de otimizar; avaliar PerformanceHintManager API31+ para informar duração-alvo.
- Android 16/API36+: avaliar SystemHealthManager CPU/GPU headroom se o aparelho suportar; tratar ausência/NaN.
- ADPF como referência, não dependência obrigatória de game engine.
- I/O, hashing, parsing e downloads em dispatchers adequados, com concorrência limitada.
- Evitar polling rápido, recomposição contínua, timers e atualizações sem mudança de estado.
- Não alterar clocks, governor, prioridades de sistema ou thermal daemon.

### 6. Storage & Data Integrity Guardian
- Verificar espaço livre antes de baixar/importar áudio; reservar margem e avisar armazenamento baixo.
- Download em arquivo temporário, validar tamanho/hash e renomear atomicamente no mesmo volume.
- Não apagar cópia antiga antes da nova ser validada e índice atualizado.
- Room/SQLite transacional, migrações versionadas e estado recuperável.
- TTL via WorkManager; evitar varredura integral repetida em recomposição.
- Token via Android Keystore; nunca gravar segredo em logs.
- Validar caminhos, biblioteca privada e SAF para acesso escolhido pelo usuário.

### 7. Connectivity & USB Guardian
- ConnectivityManager.NetworkCallback; fila local e retry exponencial com jitter.
- Diferenciar sem internet, servidor indisponível, timeout, autenticação e LAN indisponível.
- Não usar MAC/IP como identidade estável; Android restringe identificadores e redes mudam endereços.
- DisplayManager para displays adicionados/removidos e USB attach/detach quando aplicável.
- Solicitar permissões USB apenas ao conectar/selecionar acessório.
- USB-C não garante DisplayPort Alt Mode; OTG genérico não cria vídeo.
- DisplayLink somente após validar chipset, Presenter/driver, consumo e latência reais.

### 8. Session Continuity & Crash Recovery
- Persistir estado essencial antes de mudança de display/configuração e em alterações relevantes.
- Manter serviço de áudio apenas enquanto houver reprodução ou tarefa de mídia legítima.
- Reconstruir sessão ao reconectar monitor sem duplicar player, MediaSession ou observers.
- API30+: ApplicationExitInfo na próxima abertura para diagnosticar encerramento anterior.
- API36+: avaliar ProfilingManager para traces de ANR/OOM/startup, com privacidade e retenção mínima.
- Não usar foreground service genérico para manter desktop vivo artificialmente; respeitar tipos, permissões e limites.

### 9. Performance QA & Telemetry
- Macrobenchmark para startup, troca de seção, scroll e recuperação de display.
- Baseline Profiles para fluxos comuns, medidos em aparelho real.
- Perfetto/Android Studio Energy Profiler em sessões controladas.
- LeakCanary apenas em debug/teste.
- Diagnóstico local opt-in, sem enviar dados pessoais, letras, URLs privadas, tokens ou pedidos.
- Medir CPU, PSS, jank, frames, consumo estimado, thermal status e duração.
- Comparar baseline/econômico com mesmo aparelho, brilho, monitor, rede, áudio, dock e ambiente.

## Perfis propostos

| Perfil | Comportamento |
|---|---|
| Normal | Recursos normais, efeitos moderados, sincronização normal |
| Econômico | Menos animações/redraw, polling espaçado, cache menor, tarefas adiáveis |
| Térmico | Reduz carga não essencial, limita visualização pesada, informa estado |
| Crítico | Preserva dados e áudio essencial, suspende tarefas dispensáveis e orienta resfriamento |

A política atual de polling 20/60/90 s é uma primeira implementação, ainda pendente de CI no HEAD registrado. O Guardian amplia essa política, sem duplicar monitores ou criar motores concorrentes.

## Compatibilidade

- API23–28: bateria, Battery Saver quando disponível, ComponentCallbacks2, ConnectivityManager, WorkManager; sem Thermal API pública.
- API29: thermal status/listener.
- API30+: thermal headroom e ApplicationExitInfo.
- API31+: PerformanceHintManager.
- API35+ / Android 15: ARR somente em dispositivos com suporte.
- API36 / Android 16: ProfilingManager trigger-based e CPU/GPU headroom quando implementados pelo dispositivo.
- Toda API opcional exige Build.VERSION checks e fallback seguro.

## Riscos e limites

- Android/fabricante controlam temperatura e carregamento; apps comuns não têm API universal para limitar corrente/frequência.
- Thermal status é categoria, não leitura direta da temperatura da bateria/SoC.
- Sensor/headroom pode não existir ou retornar indisponível.
- Monitor externo aumenta carga de GPU/composição; DisplayLink pode acrescentar CPU.
- ARR depende de HAL/painel; não é universal.
- Economia não pode degradar sincronização de letra, áudio ou ACK.
- Redução agressiva de buffer pode causar falha de áudio.
- Doze e políticas de fabricantes podem atrasar tarefas.
- Diagnóstico/profiling exigem privacidade e espaço livre.

## Ordem recomendada de implementação

1. Concluir build e APK da fundação atual; não acumular mudanças sem CI.
2. Revisar monitor energético atual com histerese, headroom opcional e testes.
3. Memory Guardian via ComponentCallbacks2 e limites de cache.
4. Perfil econômico de UI e ARR com feature detection.
5. Storage Integrity: espaço livre, temporários, hash e rename atômico.
6. Connectivity/USB/Display lifecycle e recuperação idempotente.
7. ApplicationExitInfo e profiling opt-in conforme API.
8. Macrobenchmark/Baseline Profiles/Perfetto e medições físicas.
9. Homologar sessões longas em diferentes classes de SoC, RAM, Android, docks e monitores.

## Critérios de aceite

- Sem perda de áudio, fila, letra, pedido ou ACK em mudança de perfil.
- Sem loops/wakelocks desnecessários.
- Recuperação após remoção/reconexão do monitor.
- Sem crash quando API avançada não existe.
- Sem crescimento contínuo de memória em sessão longa.
- Sem corrupção se download/importação for interrompido.
- Melhoria evidenciada por métricas reproduzíveis; não prometer percentual sem medição.
- Telefone utilizável enquanto desktop externo permanece ativo em dispositivos compatíveis.

## Fontes oficiais

- ARR: https://developer.android.com/develop/ui/views/animations/adaptive-refresh-rate
- Android 16 performance/battery: https://developer.android.com/about/versions/16/features
- ComponentCallbacks2: https://developer.android.com/reference/android/content/ComponentCallbacks2
- Memória: https://developer.android.com/topic/performance/memory/manage-app-memory
- ProfilingManager: https://developer.android.com/topic/performance/tracing/profiling-manager/trigger-based-capture
- ProfilingManager API: https://developer.android.com/reference/android/os/ProfilingManager
- Baseline Profiles: https://developer.android.com/codelabs/android-baseline-profiles-improve
- Profiling methods: https://developer.android.com/topic/performance/tracing/choose-right-method
- USB-C Android CDD: https://source.android.com/docs/compatibility/17/android-17-cdd
- ADPF: https://github.com/android/games-samples/tree/main/agdk/adpf

## Aprovação

Este documento é uma proposta, não uma autorização para implementar todas as camadas. O usuário deverá aprovar os blocos; depois serão implementados por etapas, com commits, testes e atualização dos registros de continuidade.


## Atualização de aprovação e expansão anti-travamento — 03/12/2026

O usuário aprovou todas as camadas Device Guardian. A nova frente Freeze Guardian foi consolidada em `docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md`, incluindo proteção da main thread/ANR, Compose/UI, FrameTimeline/jank, continuidade de áudio Media3, desktop externo, concorrência/backpressure, vazamentos de memória e recuperação de falhas. O documento mestre também registra requisitos originais do usuário, estado real do build #238, correção Java da fixture e critérios de aceite. A implementação deve seguir a ordem definida no documento mestre, com CI entre etapas.
