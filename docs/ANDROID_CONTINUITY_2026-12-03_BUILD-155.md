# Continuidade — Build #155 — Robustez da inbox Pedidos

Data: 03/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47134476753
Commit: d5aa1e26a71fc0e6e3fca94eb980fbf540e4efca
Branch: feature/android-foundation

## Implementado
- Histórico de URLs vistas limitado a 1.000 entradas, mantendo janela de deduplicação de dois dias.
- Validação de URL HTTPS e token ao salvar configurações da aba Pedidos.
- Token e endereço inválidos são sinalizados sem gravar configuração inválida.

## Validação
- Compilação Kotlin e JUnit passaram.
- O step connectedDebugAndroidTest estava em execução no emulador API 35.
- O workflow desse commit ainda continha input incorreto de aceleração; validação instrumentada definitiva deve vir do #158.
- Resultado final e APK pendentes.

## Próximas etapas
1. Confirmar #158.
2. Testar inbox persistente após reinício do app e deduplicação.
3. Implementar botão salvar offline e limpeza automática por validade.


## Resultado final #155
- Compile e JUnit passaram.
- connectedDebugAndroidTest falhou antes de iniciar por boot do emulador, mesma causa do #154: input de aceleração incorreto e ausência de ANDROID_I_WANT_MY_TCG.
- Não foi executado teste de Presentation. Correção do ambiente aplicada no #158.
