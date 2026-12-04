# RETOMADA ATUAL — DATASTORE UI INTEGRATION / BUILD #280
**Atualizado:** 04/12/2026 (UTC; 03/12 à noite no Brasil)  
**Branch exclusiva:** `feature/android-foundation`  
**Último commit de código:** `80b282c2c404c7b668fa6401dd3c67a40d2cf30a`  
**Build atual:** #280 / run [47246454914](https://github.com/jabesguitar/Lyravoxen/actions/runs/47246454914) — `in_progress` na última consulta.  
**Último CI concluído:** #276 / run [47244688745](https://github.com/jabesguitar/Lyravoxen/actions/runs/47244688745) — SUCCESS no SHA `df2d97fa797840f8db41db303228238377b2ccc6`; APK e relatórios publicados. #276 valida DataStore 1.2.1/minSdk23 e NÃO valida a migração posterior da MainActivity.

## Estado real da etapa
- DataStore Preferences 1.2.1 está no Gradle; 1.3.0 foi rejeitado por exigir minSdk24. minSdk 23 permanece.
- `AndroidSettingsRepository` implementa Flow, defaults/validação de TTL 7/14/30, SharedPreferencesMigration com allow-list explícita de sete preferências e APIs suspend.
- Teste instrumentado já cobre migração das sete chaves, preservação das quatro chaves dos cofres Keystore, defaults, TTL inválido e escritas concorrentes.
- MainActivity foi migrada para o repository: removeu acessos diretos a SharedPreferences `lyravoxen_settings`; lê via Flow/produceState; aguarda hidratação antes de exibir workspace; persiste configurações por coroutines/DataStore.
- URIs e rótulo de áudio são preservados. PIN/token e seus ciphertexts continuam nos cofres Android Keystore. Biblioteca JSON, pedidos/ACKs, Offline/SAF e Media3 continuam separados.
- Commits da integração: `f58d70e50e5d3b8e930e773940ce826193abc1cb`, `b369a9d2b1cc0bd275ef845b5f175f37b61cce8b`, `c13c9d95415822b93da226cdf2e63500409b6d1b`, `80b282c2c404c7b668fa6401dd3c67a40d2cf30a`.
- Busca no MainActivity após a migração não encontrou `getSharedPreferences`, `prefs.get*` ou `prefs.edit`.
- A integração NÃO está aprovada ainda: build #280 precisa concluir SUCCESS, com testes e APK. Não usar #276 como aprovação de código posterior.

## Próxima ação imediata
1. Acompanhar #280 / run 47246454914 até conclusão.
2. Se falhar, ler logs reais, corrigir apenas a causa específica e aguardar novo CI.
3. Se passar, inspecionar relatórios XML unitários/instrumentados e confirmar APK artifact/SHA; revisar diff e comportamento de hidratação/persistência.
4. Atualizar este checkpoint e `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e `docs/ANDROID_BUILD_INDEX.md` com resultado final, contagens e artefatos.
5. Depois, avançar para a próxima tarefa técnica já documentada: observabilidade/robustez do DeX externo e Guardian (FrameHealthMonitor para janela externa, thermal headroom/OEM thresholds, memória/ANR e Activity externa API26+ com Presentation fallback API23–25), em etapas pequenas com CI próprio.

## Decisões e limites permanentes
- Produto atual desta branch: Android APK / Android Desktop DeX. O usuário esclareceu que esta etapa não é para alterar o aplicativo Windows/Desktop.
- Não alterar `main`, não tocar fontes ou workflows Windows, não fazer merge.
- Preservar minSdk 23; sem root, Shizuku ou APIs/serviços pagos.
- Preservar áudio/MediaSession/Media3, fila, letras e sincronização, Bíblia, pedidos/ACKs, biblioteca offline e permissões SAF.
- Não considerar proposta aprovada sem confirmação do usuário; não considerar código aprovado sem CI verde correspondente.
- CI/emulador não equivale a homologação física. DP Alt Mode depende do aparelho/cabo/display; DisplayLink Direct permanece bloqueado por licença pública que não autoriza claramente runtime/redistribuição comercial sem confirmação escrita. Não integrar SDK/binaries sem resolver licença e autorização.

## Continuidade de produto recuperada
**Requisitos originais/confirmados pelo usuário:** APK Android leve e gratuito, compatível com aparelhos antigos (incluindo minSdk23); layout Android adaptativo e tipografia legível; modo DeX-like independente do Windows/Holyrics/Rollerix quando o hardware/Android permitir; áudio e projeção estáveis; biblioteca offline com expiração; pedidos online/offline; preservação de funcionalidades existentes; sem APIs pagas; reconhecimento de letras local/gratuito quando viável; metadados de música digitados pelo usuário não devem ser sobrescritos pelo título do YouTube.

**Decisões técnicas aprovadas/mandatórias:** branch isolada Android; minSdk23; MediaSession/Media3 como serviço único; Keystore para PIN/token; DataStore apenas para sete preferências simples; SAF grants preservados; nenhuma alteração Windows/main/merge.

**Propostas técnicas ainda condicionadas/pendentes:** ExternalDesktopActivity independente API26+; fallback Presentation API23–25; MediaRouter como fonte preferencial apenas após testes; thermal headroom e thresholds OEM; Memory Guardian; Macrobenchmark/Perfetto/Baseline Profile; testes físicos HDMI/USB-C/DeX; eventual DisplayLink só após licença.

**Implementado e CI validado em commits anteriores:** armazenamento offline/SAF, fila e MediaSession, Pedidos/ACK, RemoteControlPinVault e RequestTokenVault em seus SHAs aprovados, ThermalGuard/FrameHealth/JankStats em SHAs específicos com CI registrado. Cada aprovação é limitada ao SHA indicado nos registros históricos; não extrapolar para commits posteriores.

**Não homologado fisicamente:** continuidade da tela externa com telefone em uso, DP Alt Mode em cada aparelho, áudio prolongado sob carga, consumo térmico/memória em aparelhos low-end e compatibilidade real com docks/TVs.

---
