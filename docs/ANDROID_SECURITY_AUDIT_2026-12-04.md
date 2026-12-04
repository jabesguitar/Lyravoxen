# Lyravoxen Android — Auditoria de segurança de controle remoto

**Data:** 04/12/2026  
**Branch:** `feature/android-foundation`  
**Escopo:** auditoria documental e plano Android-only; nenhuma alteração Windows/main.

## 1. Achados confirmados no código atual

### PIN salvo sem criptografia
- `MainActivity.kt` carrega `pc_pin` diretamente de SharedPreferences `lyravoxen_settings`.
- `saveSettings()` grava `pc_pin` em texto simples com `apply()`.
- O token administrativo de Pedidos já usa RequestTokenVault + Android Keystore, mas o PIN do controle remoto ainda não foi migrado.
- Impacto: extração do sandbox/backup indevido pode revelar PIN, dependendo do modelo de ameaça e estado do aparelho.

### PIN enviado na query string HTTP GET
- `RemoteControlClient.command()` monta `$base/api?pin=...` e aceita `http://` ou `https://`.
- O Manifest tem `usesCleartextTraffic="true"`.
- O PIN pode aparecer em URL, logs do servidor, logs de proxy/intermediários e sistemas de observabilidade. Em HTTP, também pode ser observado na rede local por quem tiver capacidade de captura.
- Isso corresponde à classe CWE-598 (Sensitive Query String) e à orientação RFC 9110 §17.9: URIs são destinadas a compartilhamento, não a guardar segredos; preferir corpo POST ou cabeçalho de autorização.

## 2. Evidência e referências

- Código: `android/app/src/main/java/com/lyravoxen/android/MainActivity.kt` (leitura e gravação de pc_pin).
- Código: `android/app/src/main/java/com/lyravoxen/android/data/RemoteControlClient.kt` (GET com pin na query).
- Código: `android/app/src/main/AndroidManifest.xml` (cleartextTraffic permitido).
- Android Keystore: https://developer.android.com/privacy-and-security/keystore
- CWE-598: https://cwe.mitre.org/data/definitions/598
- RFC 9110 §17.9: https://www.rfc-editor.org/rfc/rfc9110.html#section-17.9
- OWASP query-string exposure: https://owasp.org/www-community/vulnerabilities/Information_exposure_through_query_strings_in_url

## 3. Mitigação Android-only recomendada

1. Criar `RemoteControlPinVault` com AES/GCM e chave não exportável no Android Keystore.
2. Migrar `pc_pin` legado para `pc_pin_enc_v1` em Dispatchers.IO.
3. Remover texto legado somente após ciphertext ser gravado com `commit()` e verificado.
4. Carregar PIN de forma assíncrona; não ler SharedPreferences no Composable.
5. Não incluir PIN em logs, analytics, exceções ou relatórios.
6. Testes instrumentados: round-trip sem plaintext, migração legada, falha de chave, clear e restart.
7. Preservar UX atual: campo PIN continua aceitando o mesmo valor e o usuário não precisa redigitar se a migração funcionar.

Esta mudança Android-only pode ser implementada sem modificar o servidor Windows.

## 4. Risco de transporte — depende do servidor Windows

A correção completa da query string exige que o servidor Windows aceite um protocolo seguro compatível:
- POST com PIN no body ou Authorization header;
- TLS autenticado (ou pairing/chave de sessão local);
- rate limiting, backoff e rotação/revogação de PIN;
- não registrar credenciais nos logs;
- manter endpoint legado somente durante migração controlada.

**Restrição vigente:** o usuário determinou que Windows não deve ser alterado nesta fase. Portanto, não mudar o protocolo cliente nem prometer que criptografar o PIN no Keystore resolve a exposição durante o transporte. Implementar a proteção local agora; registrar a migração do protocolo como pendência dependente de autorização para mudança futura no servidor Windows.

## 5. Prioridade

- Alta: proteção local do PIN com Keystore e migração idempotente.
- Alta: inventário de SharedPreferences e remoção de leituras síncronas.
- Pendente por escopo: migrar GET query para POST/header e TLS com servidor Windows.


## 6. Mitigação local implementada na branch — CI pendente

- `RemoteControlPinVault.kt` implementa AES/GCM com chave não exportável no Android Keystore.
- Chave de preferência cifrada: `pc_pin_enc_v1`; alias dedicado: `lyravoxen.remote-control.pin.v1`; AAD vinculada ao package e à chave.
- Migração lê `pc_pin` legado e remove plaintext somente após ciphertext commit() bem-sucedido.
- Operações load/save/clear/hasLegacy serializadas por Mutex e executadas em Dispatchers.IO.
- MainActivity não lê mais `pc_pin` sincronicamente nem grava plaintext; carrega via LaunchedEffect, preserva edição durante a migração e persiste PIN com debounce de 600ms para não cifrar a cada tecla.
- Testes instrumentados adicionados: round-trip sem plaintext, migração legado e clear.
- Commits: a3432a8 vault; d60498b testes; 066d557 MainActivity integração; cff2b8b callbacks de edição; 76f80d6 Mutex; 0c88c06 debounce.
- Ainda sem Android CI/Gradle confirmado. O build #255 (commit 776d644) não cobre esta implementação.
- O transporte continua GET com PIN na query string e pode usar HTTP. A proteção local no Keystore não resolve o segredo em trânsito. A mudança completa exige endpoint compatível no Windows (fora do escopo atual); não afirmar que a exposição foi resolvida.
