# Lyravoxen Android — Guardian follow-up

Data: 05/12/2026. Branch: feature/android-foundation. Code commit: 42aaaa6a2426a210a0531881eea0a6e491a4617a.

## Lote A — diagnóstico de encerramentos

- ProcessExitDiagnostics.readLatest continua limitado, local e em Dispatchers.IO.
- CancellationException é repropagada para preservar cancelamento cooperativo.
- Falhas comuns usam fallback vazio.
- Testes novos cobrem cancelamento e fallback; reason mapping e privacidade permanecem.

## Lote B — Thermal Headroom OEM

- ThermalHeadroomPolicy interpreta valores finitos/não negativos.
- API35: thresholds OEM; fallback SEVERE 1.0 somente se o OEM omitir esse limiar.
- API36: listener de headroom atual/previsão/thresholds encapsulado em ThermalHeadroomRegistration e removido no stop.
- API30–34: leitura inicial única; API29 status listener; API23–28 sem chamadas térmicas.
- DevicePowerSnapshot recebe thermalPredictionStatus sem sobrescrever o status oficial.
- Histerese de 30s preservada; sem polling contínuo.

## Matriz de testes

| ID | Caso | Aceite |
|---|---|---|
| EXIT-CANCEL-01 | Coroutine cancelada | CancellationException repropagada |
| EXIT-FALLBACK-01 | Erro comum | fallback vazio sem crash |
| THERMAL-23-28 | API23–28 | sem chamadas térmicas |
| THERMAL-29 | API29 | status listener + histerese |
| THERMAL-30-34 | API30–34 | headroom inicial uma vez; fallback 1.0 |
| THERMAL-35 | API35 | thresholds OEM e fallback SEVERE parcial |
| THERMAL-36 | API36+ | listener atual/previsão/thresholds removido no stop |
| THERMAL-INVALID | null/NaN/Inf/negativo | sem pressão falsa |
| THERMAL-PARTIAL | mapa OEM parcial | preservar thresholds e fallback SEVERE |
| THERMAL-HYST-01 | aquecimento/resfriamento | entrada MODERATE+; saída após 30s |
| THERMAL-LIFECYCLE | start/stop/restart | sem duplicação/vazamento |
| THERMAL-MINSDK | API23 | tipo API36 isolado |

## Evidência anterior

CI #444 / run 47534524271 / SHA fa40a46907dcad17cc8b4f3aba686f3607bfbfdb: SUCCESS, 179/179 unitários + 78/78 instrumentados = 257/257. APK interno 17.732.050 bytes; SHA-256 ce63dfb0b0bec7e57402af6ba3b97e9603811b2fe6856d05e78850251db601a8. ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Emulador API35, Google APIs, x86_64.

CI #444 não valida arquivos térmicos posteriores. O commit 42aaaa6a aguarda sua própria CI. API36 permanece pendente até runner API36; teste condicionado não equivale a execução API36 em runner API35.

## Progresso funcional

Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. para meta mínima +5,00. Guardian não possui peso pré-registrado e recebe 0,00 p.p. P2-05B continua proposta +2,50 p.p. aguardando aprovação explícita.


## Runner API36 separado — preparação

Foi preparado no rascunho isolado draft/android-guardian-followup-2026-12-05 o workflow .github/workflows/android-api36-thermal.yml. Ele usa grupo de concorrência próprio (android-api36-thermal-{{ github.ref }}) para nunca cancelar a CI principal, compila o módulo e executa AndroidPowerMonitorInstrumentedTest em emulador API36. Inclui upload dos relatórios. O workflow ainda não foi integrado à branch principal; aguarda o fechamento da CI #445. A implementação do listener também foi ajustada no rascunho para degradar para o Thermal Status Listener quando o recurso opcional de headroom não estiver disponível, sem derrubar o monitor de bateria/status.


## Validação concluída — 05/12/2026

- Commit validado: `68e69510cef231c56919236535dcf4da5fdd669e`.
- CI #446 run 47536014715 SUCCESS: 188/188 unitários + 81/81 instrumentados API35; zero failures/errors/skipped; APK artifact 15939930819.
- APK interno 17.732.041 bytes; SHA-256 `7b8c54d813c808ca8649f07a12f76b854e0aea89264b45cbbe60997f0e76a928`; ABIs arm64-v8a, armeabi-v7a, x86, x86_64.
- API36 run 47536014906 SUCCESS: 4/4 instrumentados em Android 16/API36; reports artifact 15939573418.
- Correção do teste de cooldown validada; listener API36 é opcional e falha de registro não derruba o monitor base.
- Nota de cobertura: o teste API36 confirma execução da suíte e ausência de falha de lifecycle; não prova comportamento em cada OEM nem todos os eventos de callback em hardware físico.
- Este hardening não tem peso funcional pré-registrado e não gera crédito adicional na métrica.
