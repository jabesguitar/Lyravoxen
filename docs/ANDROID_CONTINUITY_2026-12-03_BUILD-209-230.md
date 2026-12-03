# Continuidade Lyravoxen Android / Desktop DeX — Builds #209 a #230

**Data:** 03/12/2026  
**Repositório:** jabesguitar/Lyravoxen  
**Branch:** feature/android-foundation  
**HEAD registrado:** 767248f78e4e01c9864f44725a50a323a1d6fe27  
**Último run:** [#230 — 47171055581](https://github.com/jabesguitar/Lyravoxen/actions/runs/47171055581)

## Objetivo deste checkpoint

Preservar o estado exato depois da auditoria de #209, correções SAF, ACK explícito dos Pedidos, WorkManager API 23, Android Keystore AES/GCM e novas verificações instrumentadas. O projeto continua Android-only nesta branch; Windows/PC, workflows Windows e main não foram modificados.

## Resultado inicial #209

A execução #209 (run 47166127254, commit f88de1e13d045ad3d6a18aff55785279a5b89fea) teve compilação principal aprovada, 42/42 unitários e 9/11 instrumentados. Falharam o provider de teste não exportado e o teste de lifecycle que aguardava CREATED. O APK não foi gerado.

O relatório XML foi baixado e conferido; os resultados não foram presumidos.

## Correções e commits principais

| Commit | Mudança |
|---|---|
| b48fc1f6428a3a3cb7091264ea9890c2f7fbd596 | Exportar fixture SAF de teste |
| 02f49fc60f5521b17550754779138e5bd876efc4 | Exercitar lifecycle em background |
| 20aeef444476b7e01e4a34fe34f083f525b4dec7 | Restaurar configuração anterior do display virtual |
| 3629983c7779507f627dc832fab1ee7e9eed7e3a | Trocar DocumentsProvider por ContentProvider de teste |
| 98b027c6774dd5f13a3023f85af799552af840c1 | Criar fixture no cache do provider |
| 23baee684bf0b8bde759de9fc2c3342a461fcf9a | Exigir ACK explícito antes de remover pedido |
| eca512bb4c56e57aa014a47131fee1e8eb9ee908 | Adicionar testes unitários do ACK |
| 520ce26bb5799fa4b88500da00c43ad86eb5b87e | Adicionar dependências WorkManager 2.11.2 |
| af0b8fd3db1ea71321494906eee256a12348caee | Implementar Worker e scheduler de limpeza |
| 22c1dfd1ffa58025d6b1222e357cff2e24e99238 | Testar limpeza em segundo plano |
| 9d05e8305b78f4b01c51f4fc59476c6a59a92600 | Implementar RequestTokenVault Android Keystore |
| 0cb20abed789953c3dc3c6f5527270b5438d875b | Persistir token apenas pelo cofre criptografado |
| 089a14ba2905d255709e77e902a795874af63ad5 | Testar criptografia/migração/clear |
| 6b3d2105a66764b0273bc9df3f4b28f5bb05a3e3 | Expor aviso quando migração plaintext não conclui |
| 9cf3642bd6d4d95f4818e33cebc5988ab63e854f | Trazer a mesma AppTask de volta ao primeiro plano |
| cd5882460b72fdc9d40f8aba22f8a8cefa022f9f | Criar diretório cache antes da fixture |
| 767248f78e4e01c9864f44725a50a323a1d6fe27 | Tratar taskInfo nullable |

## SAF / Biblioteca Offline

O erro de DocumentsProvider exigindo MANAGE_DOCUMENTS demonstrou que esse provider é protegido para uso do sistema. A fixture foi substituída por ContentProvider exportado e isolado em src/androidTest, implementando getType, OpenableColumns e openFile. Isso testa o contrato ContentResolver que a importação usa após seleção no file picker, sem tentar conceder permissão reservada ao sistema.

O arquivo de áudio de fixture passou a ser criado no cache do pacote de instrumentação, com mkdirs() antes de writeBytes. O código de produção da importação não teve suas validações relaxadas.

## ACK dos Pedidos

A rota Windows /api retorna HTTP 200 inclusive para recusas do handler. A regra Android anterior podia apagar pedido por resposta ambígua. Agora setnext remove apenas quando recebe a mensagem positiva exata para o videoId esperado. Três testes unitários cobrem sucesso, recusa e resposta ambígua. Em #225: 3/3 passaram.

Nenhum código Windows foi alterado.

## WorkManager

- `androidx.work:work-runtime-ktx:2.11.2` e `work-testing:2.11.2`.
- Compatível com minSdk 23.
- Worker executa purgeExpired() em Dispatchers.IO, sem rede e sem UI.
- Scheduler usa trabalho periódico único de 24 horas e ExistingPeriodicWorkPolicy.KEEP.
- A limpeza na abertura da biblioteca continua preservada.
- Em #225, o teste instrumentado do Worker passou 1/1.

## Android Keystore

RequestTokenVault implementa AES/GCM/NoPadding, IV de 12 bytes e tag de 128 bits com chave não exportável AndroidKeyStore. AAD vincula pacote e preferência. A senha antiga requests_token é migrada para ciphertext; plaintext só é removido depois de commit bem-sucedido. Se a migração falha, a senha antiga é mantida e a interface exibe aviso. O token deixou de usar rememberSaveable.

Em #225, os três testes instrumentados de round-trip, migração e clear passaram 3/3.

## Resultados XML confirmados em #225

- Unitários: **45/45**, sem falhas/erros/ignorados.
- Instrumentados: **13/15**.
- ACK: 3/3 unitários.
- WorkManager: 1/1 instrumentado.
- Keystore: 3/3 instrumentados.
- OfflineRequestStore: 9/10 instrumentados.
- ExternalDesktopController: 0/1 instrumentado.

As duas falhas restantes eram:
1. ActivityScenario não atingia RESUMED depois de mover tarefa para background.
2. Diretório cache do provider de teste não existia.

Essas causas foram tratadas nos commits 9cf3642, cd58824 e 767248f.

## Runs e resultados

| Build | Run | Estado |
|---|---|---|
| #209 | 47166127254 | Falhou: 42/42 unit; 9/11 instrumentados |
| #212 | 47168470637 | Falhou: provider DocumentsProvider e lifecycle |
| #214 | 47168684678 | Falhou: fixture cache e lifecycle |
| #217 | 47168951214 | Falha de import Kotlin, corrigida em 5b5f353 |
| #222 | 47169316581 | Falhou: duas falhas instrumentadas antigas; Worker passou |
| #225 | 47169465463 | 45/45 unit; 13/15 instrumentados |
| #227 | 47169521639 | Repetiu as duas falhas instrumentadas antigas |
| #228 | 47170049910 | Falha compileDebugAndroidTestKotlin por taskInfo nullable |
| #229 | 47170207184 | Mesma falha UNSAFE_CALL; corrigida em 767248f |
| #230 | 47171055581 | HEAD atual; compilação principal/unitária passou; instrumentação em andamento na última consulta |

Nenhum APK das execuções com falha de instrumentação deve ser tratado como artefato aprovado. #230 deve ser consultado novamente antes de qualquer declaração de sucesso.

## Aviso D8/R8

Os logs registram warnings não fatais de parsing/rewrite de Kotlin metadata 2.5.0 com R8 9.1.31 (AGP 9.1.1). A compilação prosseguiu, mas a compatibilidade precisa ser reavaliada antes de release/minificação. Não atualizar toolchain no mesmo passo sem matriz isolada. Avaliar AGP 9.2.x/Gradle 9.4.1 em etapa separada.

## Desktop Android / DeX

MainActivity declara resizeableActivity=true e screenOrientation=unspecified. Android 16 QPR3 fornece connected-display desktop windowing em dispositivos compatíveis; o sistema gerencia janelas redimensionáveis e input. Presentation/DisplayManager é saída de projeção de letras, não substituto do desktop windowing do sistema. Android 17 amplia per-display desktop windowing para displays elegíveis. Não usar APIs ocultas.

CI usa display secundário simulado. Isso não equivale a homologação física DeX/HDMI/USB-C/dock/monitor.

## Próxima ação

1. Verificar #230 até conclusão, baixar logs e XMLs.
2. Se falhar, corrigir apenas a causa comprovada.
3. Se passar, confirmar 45 unitários e 15 instrumentados, obter APK artifact, verificar package/minSdk/ícone/tamanho e SHA-256.
4. Fazer smoke test no emulador, identificado como validação de emulador.
5. Continuar scheduler WorkManager, API23, ACK/reconexão, fila Media3, hot-plug, teclado/mouse/foco e homologação física.

Consulte também `RETOMADA_ATUAL.md` para o comando completo de início da próxima conversa.


## Aditivo #230–#232 — 03/12/2026

#230 foi auditado: 45/45 unitários e 14/15 instrumentados. O teste de lifecycle Desktop passou 1/1; Worker 1/1, Keystore 3/3 e ACK 3/3 também passaram. A única falha foi o arquivo de fixture não poder ser criado no cache do pacote de instrumentação.

A tentativa mkdirs não resolveu o isolamento de UID/contexto. Commits 325804e e b0990b5 substituem o arquivo por fixture em memória configurada via ContentResolver.call e stream por pipe ParcelFileDescriptor. #232 (run 47172897808) contém a correção completa e estava em instrumentação na última consulta. Consulte o novo checkpoint `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-209-232.md` e `RETOMADA_ATUAL.md`.
