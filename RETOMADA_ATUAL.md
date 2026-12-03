# RETOMADA ATUAL — Lyravoxen Android / Desktop DeX

Atualizado em 03/12/2026, após correção da fixture de importação via ContentResolver.

## Repositório e ponto exato

- Repositório: https://github.com/jabesguitar/Lyravoxen
- Branch: `feature/android-foundation`
- HEAD atual: `b0990b546e813df371f130e5942e2fbbb6097776`
- Árvore Git: `f334726f46b1a88912dbb67efed146b491798ad6`
- Última execução auditada: [#230 — run 47171055581](https://github.com/jabesguitar/Lyravoxen/actions/runs/47171055581)
- Execução mais recente: [#232 — run 47172897808](https://github.com/jabesguitar/Lyravoxen/actions/runs/47172897808)
- #232 usa o HEAD atual; instrumentação estava em andamento na última consulta. APK ainda não confirmado.

## Regras invioláveis

1. Não alterar `main`, não fazer merge.
2. Não modificar Windows/PC, código desktop Windows ou workflows Windows.
3. Trabalhar somente em `feature/android-foundation`.
4. Manter minSdk 23; sem root e sem Shizuku.
5. Desktop Android independente do computador Windows.
6. Distinguir testes unitários, instrumentação em emulador e homologação física.
7. Não declarar build/APK aprovado sem conferir logs, XMLs e artifacts.
8. Corrigir somente causas comprovadas; registrar tudo em Markdown.

## Estado confirmado

### #209 — auditoria inicial

Run 47166127254, commit f88de1e13d045ad3d6a18aff55785279a5b89fea:
- compilação principal passou;
- 42/42 testes unitários;
- 9/11 instrumentados;
- falhas: provider de teste não exportado e lifecycle ActivityScenario;
- sem APK aprovado.

### #225 — novas funcionalidades

Run 47169465463, commit 089a14ba2905d255709e77e902a795874af63ad5:
- 45/45 testes unitários;
- 13/15 instrumentados;
- ACK 3/3 unitários;
- WorkManager 1/1 instrumentado;
- Keystore 3/3 instrumentados;
- OfflineRequestStore 9/10;
- Desktop lifecycle 0/1 naquela execução.
As duas falhas restantes eram o retorno de lifecycle e o diretório de cache da fixture.

### #230 — resultado posterior

Run 47171055581, commit 767248f78e4e01c9864f44725a50a323a1d6fe27:
- 45/45 unitários;
- 14/15 instrumentados;
- Desktop lifecycle passou 1/1 após ActivityManager.AppTask.moveToFront;
- WorkManager passou 1/1;
- Keystore passou 3/3;
- ACK passou 3/3;
- única falha restante: fixture de áudio não conseguia criar arquivo no cache do pacote de instrumentação.
- sem APK aprovado porque a instrumentação falhou.

## Última correção: fixture sem filesystem

A diferença de UID/contexto entre o app alvo e o pacote de instrumentação impediu gravar no cache do provider. Não insistir em mkdirs ou em permissões de filesystem.

Commits:
- `325804e25bfe6b4c235b6e30e1271255d8e8a36e`: provider recebe fixture por ContentProvider.call e guarda bytes em memória; openFile devolve pipe via ParcelFileDescriptor.
- `b0990b546e813df371f130e5942e2fbbb6097776`: teste configura/limpa fixture por IPC e chama importAudio com URI content://.

Isso mantém o teste no contrato real do ContentResolver (getType, OpenableColumns e openFile), sem DocumentsProvider/MANAGE_DOCUMENTS e sem dependência de cache compartilhado.

## Execuções recentes

| Build | Run | Situação |
|---|---|---|
| #228 | 47170049910 | Falha ao compilar androidTest por taskInfo nullable |
| #229 | 47170207184 | Mesma falha UNSAFE_CALL |
| #230 | 47171055581 | 45/45 unit; 14/15 instrumentados; uma falha de fixture |
| #231 | 47172840504 | Provider pipe sem o teste atualizado para chamar set fixture; execução intermediária |
| #232 | 47172897808 | Código completo atual; instrumentação em andamento na última consulta |

## Arquitetura já implantada

- WorkManager 2.11.2 e work-testing 2.11.2; minSdk23; limpeza periódica única de 24h, sem rede/UI; limpeza ao abrir preservada.
- RequestTokenVault com Android Keystore AES/GCM, chave não exportável, AAD, migração segura de plaintext e aviso se a migração falhar.
- RequestCommandAckPolicy exige ACK positivo exato de setnext para o videoId; não remove pedido por HTTP 200 genérico.
- Biblioteca Offline mantém arquivos no armazenamento privado e valida confinamento de paths.
- Media3 continua responsável pelo player e fila local.
- MainActivity declara resizeableActivity=true e screenOrientation=unspecified.

## Próximas ações obrigatórias

1. Verificar conclusão da #232, logs, XMLs e artifacts: https://github.com/jabesguitar/Lyravoxen/actions/runs/47172897808
2. Se falhar, identificar a causa no XML/log e corrigir somente ela.
3. Se passar, verificar os 45 unitários e 15 instrumentados, APK artifact, package, minSdk, ícone, tamanho e SHA-256.
4. Fazer smoke test no emulador, sem chamar isso de homologação física.
5. Adicionar teste do scheduler WorkManager único e compatibilidade API23 em ambiente adequado.
6. Continuar ACK/reconexão, fila Media3 e próxima música.
7. Completar teclado, mouse/trackpad, foco, atalhos, hot-plug, sleep/wake e múltiplos monitores.
8. Homologar em Samsung DeX/Android compatível com monitor e periféricos físicos.

## Risco técnico registrado

Logs D8/R8 mostram warnings não fatais ao reescrever metadata Kotlin 2.5.0 com R8 9.1.31 (AGP 9.1.1). Não mudar toolchain no meio da correção SAF; avaliar AGP 9.2.x/Gradle 9.4.1 em etapa isolada antes de release/minificação.

## Comando para a próxima conversa

CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX EXATAMENTE DO HEAD REAL DA BRANCH feature/android-foundation. NÃO RECOMECE E NÃO PEÇA EXPLICAÇÕES.

Repositório: jabesguitar/Lyravoxen
Branch: feature/android-foundation
HEAD: b0990b546e813df371f130e5942e2fbbb6097776

Primeiro leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e os documentos Android indicados. Depois consulte a execução #232 (run 47172897808), logs, XMLs, APK e artifacts. Se ainda estiver ativa, aguarde; se falhar, corrija somente a causa comprovada. Preserve main, Windows/PC e workflows Windows; não faça merge; mantenha minSdk23; sem root/Shizuku; diferencie emulador de homologação física. Continue as prioridades descritas neste arquivo e atualize todos os registros Markdown.
