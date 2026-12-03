# Continuidade Lyravoxen Android / Desktop DeX — Builds #209 a #232

**Atualizado:** 03/12/2026  
**Branch:** feature/android-foundation  
**HEAD:** b0990b546e813df371f130e5942e2fbbb6097776  
**Run atual:** [#232 — 47172897808](https://github.com/jabesguitar/Lyravoxen/actions/runs/47172897808)

## #230 — XML auditado

O relatório real de #230 confirmou:
- 45/45 testes unitários;
- 14/15 instrumentados;
- Desktop lifecycle 1/1 aprovado;
- WorkManager 1/1 aprovado;
- Android Keystore 3/3 aprovados;
- ACK 3/3 unitários aprovados;
- Biblioteca Offline 9/10.
A única falha restante foi a criação do arquivo de fixture no cache do pacote de instrumentação. Não houve APK aprovado.

## Correção atual do fixture

A tentativa de cacheDir + mkdirs não resolveu o isolamento entre os pacotes. A solução agora elimina filesystem compartilhado:
1. O teste envia bytes MP3 ao provider por `ContentResolver.call`.
2. O provider guarda o conteúdo em memória no processo do provider.
3. `getType` e `query` fornecem MIME e OpenableColumns.
4. `openFile` cria um pipe ParcelFileDescriptor e um thread grava os bytes.
5. O teste chama importAudio com o content URI e limpa a fixture via call.

Commits:
- `325804e25bfe6b4c235b6e30e1271255d8e8a36e` — provider pipe/IPC.
- `b0990b546e813df371f130e5942e2fbbb6097776` — teste configura e limpa fixture via IPC.

Essa fixture é um ContentProvider de teste, não um DocumentsProvider. Evita MANAGE_DOCUMENTS e dependência de cache compartilhado.

## Histórico recente

- #209 run 47166127254: 42/42 unit; 9/11 instrumentados.
- #212 run 47168470637: falha DocumentsProvider/MANAGE_DOCUMENTS e lifecycle.
- #214 run 47168684678: provider genérico; falha cache fixture e lifecycle.
- #217 run 47168951214: import RequestCommandAckPolicy ausente; corrigido.
- #222 run 47169316581: Worker implementado; duas falhas antigas.
- #225 run 47169465463: 45/45 unit; 13/15 instrumentados; Worker e Keystore aprovados.
- #227 run 47169521639: repetiu falhas antigas.
- #228 run 47170049910 e #229 run 47170207184: falha compileDebugAndroidTestKotlin por taskInfo nullable; corrigido em 767248f.
- #230 run 47171055581: 45/45 unit; 14/15 instrumentados; lifecycle corrigido, restou fixture cache.
- #231 run 47172840504: commit intermediário do provider pipe, antes da atualização do teste.
- #232 run 47172897808: HEAD atual, provider e teste usando IPC; instrumentação em andamento na última consulta.

## Regras e prioridades

Não tocar main, Windows/PC ou workflows Windows; não fazer merge; manter minSdk23; sem root/Shizuku; trabalhar apenas feature/android-foundation. Diferenciar emulador de homologação física.

Próximo passo: consultar #232 até conclusão, baixar XML/logs, confirmar 45 unitários/15 instrumentados, obter e inspecionar APK. Se falhar, corrigir apenas causa demonstrada. Depois seguir com scheduler WorkManager, API23, ACK/reconexão, Media3/fila/próxima música, teclado/mouse/foco/hot-plug/múltiplos monitores e homologação física DeX.
