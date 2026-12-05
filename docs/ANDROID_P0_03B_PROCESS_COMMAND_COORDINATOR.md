# P0-03B — consumidor de comandos Android com ciclo de vida do processo

Status: implementação draft, ainda sem CI verde. Branch `draft/android-p0-03-command-coordinator`.

## Mudança proposta/implementada nesta branch

- `LyravoxenApplication.onCreate()` inicia `DesktopCommandCoordinator` dentro de `LyravoxenAppGraph`.
- O coordinator usa `CoroutineScope(SupervisorJob() + Dispatchers.Default)`; não armazena Activity, View, Context de UI, Intent, PIN ou lambda Compose.
- O coordinator é o único consumidor de `ExternalDesktopActionBus`; a MainActivity não chama mais `consumeNext` em um loop.
- A MainActivity apenas coleta `pendingCommands`, resolve o handler da interface/domínio existente e responde com o Job resultante.
- ACK só acontece depois de `Job.join()` e se o Job não foi cancelado. Em destruição/recriação de Activity, job cancelado ou handler sem resposta libera o envelope; o coordinator tenta novamente com backoff limitado.
- SharedFlow replay=1 mantém no máximo um comando em trânsito enquanto não existe collector; o coordinator é serial e só recebe o próximo depois de ACK.
- `ExternalDesktopCommandReadiness` ganhou geração por sessão. Cada novo MainActivity chama `beginActivitySession()`; waiters antigos são acordados e redirecionados para as novas portas de readiness. O collector verifica readiness de novo antes de executar, para não usar snapshots Compose vazios após recriação.
- Testes adicionados: comando permanece claimed até Job terminar; readiness de sessão nova invalida gate antigo e waiters acompanham a geração nova; teste instrumentado verifica identidade do coordinator no AppGraph.

## Garantias e limites

- Garantia é process-scoped/at-least-once dentro do processo Android, não durabilidade após process death. O bus continua em memória.
- Handler real ainda roda em `rememberCoroutineScope()` da MainActivity. O coordinator controla entrega/ACK, mas não moveu todas as operações de Requests/Offline/Bíblia/RemoteControl para serviços de domínio independentes.
- Se a Activity for destruída durante um handler, o Job é cancelado, o envelope é liberado e poderá ser executado novamente. Portanto operações precisam continuar idempotentes ou confirmar armazenamento antes de ACK.
- A UI pode não estar presente; um comando fica pendente até a próxima MainActivity coletar e completar readiness.
- Não criar segundo ExoPlayer/MediaSession; áudio permanece exclusivamente no LocalAudioService.
- Não prometer persistência do bus após morte do processo. Próximo lote deve migrar operações de domínio para coordinator e usar DesktopRepository/StateFlow como estado process-scoped, mantendo efeitos de UI (open URL/SAF) em canal tipado.

## Validação exigida

- Unitários: ACK após Job sucesso; manter envelope enquanto Job está ativo; release em Job cancelado; reentrega após Activity recreation; readiness generation reset; retry/backoff sem busy loop.
- Instrumentados: ActivityScenario.recreate com comando pendente; Activity destruída antes de responder; novo Activity recebe novamente; readiness de Requests/Offline/Remote; nenhum duplicate player/session.
- CI integral, XMLs unitários/instrumentados, APK/hash/ABIs do mesmo SHA. Não remover assertions para obter verde.
