# Continuidade — Build #150 — CloudRequests Android

Data: 03/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47133343319
Commit: 75ca54f7e1d13160f9b9440387e8e5a7614d83b1
Branch: feature/android-foundation

## Implementado
- Cliente Android HTTPS para o Cloudflare Worker original: /ping e /pedidos?v=.
- Parser de mensagem #LYRA Base64/JSON e texto simples com links e grupo.
- Inbox local persistente, deduplicação por ID cloud e URL, polling automático de 20 s e backoff exponencial até 5 min.
- Timeout de conexão 6 s e leitura 12 s.

## Validação
- Kotlin compilou; JUnit concluiu 36 testes, com 2 falhas novas em CloudRequestsTest.
- Falhas: payload #LYRA produziu 1 item em vez de 2; URL incompleta https:// foi preservada como texto cru.
- Relatório artifact 15737497209.
- Sem APK aprovado; etapas instrumentadas e assemble foram ignoradas após falha unitária.

## Correção planejada
- Incluir implementação JVM de org.json no classpath de testes.
- Diferenciar URL incompleta de mensagem livre sem URL.
