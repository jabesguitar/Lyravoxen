# Continuidade — Build #154 — Parser de Pedidos corrigido

Data: 03/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47134219758
Commit: 9ae91f77e4c9e8c7426c81ff41d7ab18302e0179
Branch: feature/android-foundation

## Correções
- Adicionada dependência testImplementation org.json:json:20240303 para que testes JVM usem implementação real de JSONObject/JSONArray.
- Parser passou a diferenciar prefixo HTTP/HTTPS incompleto de mensagem livre sem URL.
- Os testes #LYRA e URL inválida que falhavam em #150–#153 foram corrigidos.

## Validação
- Compilação Kotlin e JUnit passaram.
- O step connectedDebugAndroidTest estava em execução no emulador API 35.
- O workflow desse commit ainda continha o input incorreto de aceleração; não considerar o teste instrumentado concluído.
- APK e resultado final aguardando o fim do run.

## Próximas etapas
1. Confirmar teste instrumentado com workflow corrigido #158.
2. Adicionar teste de persistência e deduplicação da inbox.
3. Integrar download offline e política de expiração.


## Resultado final #154
- Compile e JUnit passaram.
- connectedDebugAndroidTest falhou antes de iniciar por boot do emulador: input de aceleração incorreto, KVM inacessível e TCG não habilitado.
- Erro: Software CPU emulation (-accel off) is not supported; timeout waiting for emulator to boot.
- Não foi executado teste de Presentation. Correção do ambiente aplicada no #158.
