# Continuidade Lyravoxen Android — etapa offline de Pedidos — 03/12/2026

HEAD no momento de criação deste registro: `be9139043e1b541f0a07c727efa93a5ad0bf941e`.

O Build #166 foi confirmado SUCCESS, com APK e reports publicados. A implementação de pedidos offline entrou depois disso e ainda requer CI no commit final; execuções #167–#169 estavam em andamento em commits intermediários. A validação final precisa ser pelo HEAD atualizado, não pelo sucesso #166.

Implementado no código:
- armazenamento privado de cópias offline em OfflineRequestStore;
- HTTPS-only para download direto de áudio, bloqueio de hosts YouTube/googlevideo, redirects limitados;
- limite de 100 MiB, .part temporário, SHA-256 e inspeção de assinatura MP3/WAV/M4A/OGG/FLAC/AAC;
- importação de áudio escolhido pela SAF;
- validade de 7/14/30 dias e metadados de expiração; purge apenas de cópias;
- integração inicial à aba Pedidos no telefone e Presentation, com Baixar offline, Importar MP3/WAV e pedido original preservado durante cópia/falha;
- testes puros da política de TTL, URLs, MIME e filename.

Riscos/limites:
- ainda não validado CI final/transferência em rede real;
- a limpeza está ligada ao ciclo de inicialização e precisa de agendamento periódico WorkManager ou chamada mais abrangente;
- biblioteca ainda precisa de uma tela dedicada, abrir/tocar arquivo com Media3, validade visível e remoção de cópia;
- arquivos app-private são apagados se o app for desinstalado;
- WorkManager periodic é inexato sob Doze (mínimo 15 min);
- a operação preexistente setnext pode remover pedido após retorno do PC; revisar ACK e respostas ambíguas sem modificar o caminho que já funciona sem testes;
- sem homologação física do desktop externo.

Commits da fatia: 32d7653, 3987558, b24509b, 46e1bef, b11d733, eac214a, be91390. Consultar a cadeia completa no GitHub.

Próximos passos:
1. Confirmar status do workflow no commit final e obter logs/artefatos.
2. Corrigir qualquer falha real da compilação/tests.
3. Acrescentar testes unitários/instrumentados do store.
4. Construir tela de biblioteca offline e integração com Media3.
5. WorkManager e cleanup por entrada.
6. Keystore, ACK seguro e fila/auto-advance.
7. Teste físico com dispositivo e monitor compatíveis.


---

# Continuidade Lyravoxen Android — Pedidos offline — correção UI #173

HEAD de código da correção: `8a1cc936dcd742d74cc4f65a7f30b25562993b47`.

Build #173 run `47150284691`, link https://github.com/jabesguitar/Lyravoxen/actions/runs/47150284691. Corrige `Unresolved reference savedOffline` em MainActivity.kt; a variável passou a ser declarada dentro do item da LazyColumn. Último estado consultado: ainda em setup Android SDK; nenhuma conclusão do compile/test/instrumentation/APK.

Builds #169/#170/#171 falharam pela mesma referência fora de escopo. #172 é anterior à correção e não serve para validar o novo estado.

A camada offline já foi escrita no código: OfflineRequestStore em filesDir, HTTPS-only, bloqueios YouTube/googlevideo, limite 100MiB, .part, SHA-256, magic-byte, SAF import, TTL 7/14/30, purge de cópias, botão Baixar offline/Importar áudio na RequestsScreen telefone e Presentation. Pedido original permanece durante a cópia e quando ocorre falha.

Próximo: confirmar #173; corrigir falhas reais; verificar os XML de testes; depois desenvolver painel de Biblioteca Offline/Media3, testes reais de armazenamento, cleanup periódico, ACK seguro e Keystore.

Somente feature/android-foundation; sem Windows/PC, main ou merge; minSdk23; emulador não é homologação física.

---

## Evidência CI #167/#168 (03/12/2026)
- #167 run 47149315886: 38 unitários +1 instrumentado SUCCESS; APK artifact 15747938570; reports 15748038465.
- #168 run 47149346464: 42 unitários +1 instrumentado SUCCESS; XML JUnit conferidos diretamente: 42/42, zero failure/error/skipped. APK artifact 15749180270; reports 15749605673.
- Esses builds validaram o módulo e a política offline em commits intermediários; não validaram a tela Pedidos integrada, que falhou nos #169–#171 por `savedOffline` fora do escopo.
- Correção no #173 commit 8a1cc936dcd742d74cc4f65a7f30b25562993b47; run 47150284691 ainda estava in_progress na última consulta.

---

### Build #173/#174 — correção do import ausente
- #173 run `47150284691` falhou em `MainActivity.kt:1230:101`: `Unresolved reference File`. A correção anterior tinha movido `savedOffline` para o escopo do item, mas faltava importar `java.io.File`.
- Commit de correção: `ff1801ceb2343869e305dfcf293e5edddb8725d8` — somente o import `java.io.File` foi adicionado em `MainActivity.kt`.
- Build #174 run `47151164052`, commit `ff1801c`; última consulta: checkout/JDK/SDK/Gradle SUCCESS, etapa compile in_progress, sem artefatos; instrumentation/APK pendentes.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47151164052
- Aguardar CI completo; não declarar aprovado com base em setup concluído.

---

## Atualização de retomada — 03/12/2026 — Builds #206–#209 e correção SAF

### Estado consultado nesta sessão
- HEAD antes desta atualização: `cb5c8b58e33a64ea24b0869a80d8eb23cadc0124`.
- Branch: `feature/android-foundation`.
- Build #174 (run `47151164052`, commit `ff1801ceb2343869e305dfcf293e5edddb8725d8`) confirmado SUCCESS completo: compile, 42 testes unitários, 1 teste instrumentado de Presentation/display secundário em emulador API35, APK e reports publicados. APK artifact `15748084880`; reports `15750330952` (ver docs/ANDROID_CONTINUITY_2026-12-03_BUILD-174.md).
- O HEAD evoluiu depois de #174; não usar o commit #174 como HEAD atual.

### Falhas posteriores verificadas
- #206 run `47162696191`, commit `17a3f33505d52d59b0c503cadc9b0b6631f4de2e`: compilação principal passou, mas instrumentação falhou em `replacingCopyNeverDeletesAnIndexedFileOutsidePrivateRoot`. Erro: ContentResolver import não identificou o fixture como áudio suportado.
- #207 run `47164333106`, commit `9249fd90c21052eac9a16d6dba84d488ad8918e0`: compilação falhou em `compileDebugAndroidTestKotlin`; `OfflineTestAudioProvider` não implementava `queryRoots(projection)`.
- #208 run `47164480446`, commit `cb5c8b58e33a64ea24b0869a80d8eb23cadc0124`: mesma falha de assinatura de queryRoots; D8 também emitiu avisos de incompatibilidade de reescrita de metadata Kotlin/R8 durante dexing de teste. Falha primária explícita continuou sendo `ABSTRACT_CLASS_MEMBER_NOT_IMPLEMENTED`.

### Correção enviada nesta sessão
- Commit `f88de1e13d045ad3d6a18aff55785279a5b89fea` — `fix(androidTest): implement SAF provider root query contract`.
- Arquivo alterado: `android/app/src/androidTest/java/com/lyravoxen/android/data/OfflineTestAudioProvider.kt`.
- Implementada assinatura `queryRoots(projection: Array<out String>?)` e construção da linha de raiz segundo as colunas pedidas.
- Provider permanece isolado em `src/androidTest`; nenhum critério de validação ou código de produção foi relaxado.
- Workflow #209 run `47166127254` criado para commit `f88de1e13d045ad3d6a18aff55785279a5b89fea`. Na primeira consulta estava queued; é obrigatório confirmar seu status final, logs e artifacts antes de declarar a correção aprovada.

### Próximas ações
1. Acompanhar #209 até conclusão. Confirmar compile + unitários + connectedDebugAndroidTest + assemble + APK + reports; inspecionar XMLs, não apenas badge SUCCESS.
2. Se a falha SAF persistir, inspecionar manifest de androidTest/provider authority e comportamento ContentResolver.getType/query para a URI de teste; corrigir somente o fixture.
3. Inspecionar contagem atual esperada: 42 unitários e 11 instrumentados (10 OfflineRequestStore + 1 Presentation/display), confirmando XML real.
4. Validar Biblioteca Offline e o fluxo SAF em Android 15/API35; isso ainda é teste em emulador, não homologação física.
5. Depois da validação, implementar WorkManager cleanup API23 (intervalo periódico mínimo 15 min; inexato sob Doze), preservando purge ao iniciar/abrir.
6. Migrar token de Pedidos para Android Keystore com fallback reversível; mapear ACK antes de alterar.
7. Não mexer em `main`, Windows/PC ou workflows Windows. Não fazer merge. Manter minSdk 23.


## Atualização 03/12/2026 — ACK, limpeza e token

- O ACK de setnext agora é estrito: somente a resposta positiva exata associada ao videoId esperado remove o pedido local. Resposta HTTP 200, mensagem desconhecida, recusa ou ID diferente mantém o item. Três testes unitários passaram em #225.
- WorkManager 2.11.2 (API23) agenda uma limpeza única periódica de 24h; worker chama OfflineRequestStore.purgeExpired em IO sem rede e sem UI. A limpeza existente na abertura da biblioteca permanece. Teste instrumentado do Worker passou 1/1 em #225.
- RequestTokenVault migra requests_token plaintext para AES/GCM via Android Keystore. Só remove a preferência antiga depois do commit do ciphertext; se falhar, mantém valor antigo e interface avisa. 3 testes instrumentados passaram em #225.
- Resultado XML #225: 45/45 unitários, 13/15 instrumentados; falhas remanescentes eram lifecycle e diretório cache da fixture, não ACK, Worker ou Keystore.
- Próximo passo: confirmar #230 (run 47171055581) para validar as duas correções instrumentadas e obter APK. Não declarar APK aprovado antes de assembleDebug/upload e inspeção do artifact.


## Fixture ContentResolver — 03/12/2026

#230 passou no teste de lifecycle e manteve Worker/Keystore/ACK aprovados; restou uma falha de filesystem na fixture. A fixture de áudio agora é transmitida por IPC: ContentResolver.call configura um ByteArray no provider; openFile entrega bytes por pipe ParcelFileDescriptor. Isso remove a dependência do cache do pacote de teste e mantém o contrato getType/OpenableColumns/openFile. Commit 325804e + b0990b5. Aguardando #232.
