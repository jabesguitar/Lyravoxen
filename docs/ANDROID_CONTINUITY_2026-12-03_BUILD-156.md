# Continuidade — Build #156 — Recuperação após queda de rede

Data: 03/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47134690742
Commit: 5f794e1fd659bf509948819c05ffd6db03cee0b5
Branch: feature/android-foundation

## Implementado
- ConnectivityManager.NetworkCallback observa redes com NET_CAPABILITY_INTERNET.
- Ao surgir rede, dispara nova tentativa de sincronização da inbox cloud.
- Ao perder a última rede com INTERNET, informa que a fila local continua salva e será sincronizada quando a conexão voltar.
- A retentativa temporizada com backoff permanece como fallback.

## Validação
- Compilação Kotlin e JUnit passaram.
- connectedDebugAndroidTest ficou em execução usando a configuração de emulador ainda incorreta; não considerar instrumentação aprovada.
- O callback inicial capturava URL/token/auto-sync do primeiro composition. Isso foi corrigido no #157.

## Próximas etapas
1. Validar callback com rede disponível após salvar configurações.
2. Testar persistência e deduplicação após perda de rede/reinício.
3. Confirmar workflow KVM/TCG no #158.


## Resultado final #156
- Compile e JUnit passaram.
- Instrumentação não iniciou porque o runner usou -accel off sem ANDROID_I_WANT_MY_TCG=yes; log terminou em timeout waiting for emulator to boot.
- Nenhum teste Presentation foi executado nesse run. Correção KVM/TCG e diretório está no #158/#159.
