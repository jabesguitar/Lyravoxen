# COMANDO DE RETOMADA — LYRAVOXEN ANDROID
Copie o comando abaixo para iniciar uma nova conversa sem recomeçar.

```text
CONTINUE LYRAVOXEN ANDROID EXATAMENTE DO CHECKPOINT GITHUB MAIS RECENTE. NÃO RECOMECE E NÃO REPITA ETAPAS CONCLUÍDAS.

REPOSITÓRIO: https://github.com/jabesguitar/Lyravoxen
BRANCH: feature/android-foundation
TRABALHO EXCLUSIVO: APK Android. Não modificar main, não fazer merge, não trabalhar no app Windows/PC.

PRIMEIRA AÇÃO OBRIGATÓRIA:
1. Ler docs/ANDROID_CHECKPOINT_ATUAL.md e este comando.
2. Ler RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md e docs/ANDROID_USER_REQUIREMENTS_MASTER.md.
3. Consultar o HEAD real da branch e o estado atual da CI #437 antes de qualquer alteração.

CHECKPOINT:
- Último commit de código: 9a12ade710e89c0f5585eda660916b5553b65ec7.
- CI #437: https://github.com/jabesguitar/Lyravoxen/actions/runs/47527424315
- SHA que a #437 deve validar: 9a12ade710e89c0f5585eda660916b5553b65ec7.
- #437 estava IN_PROGRESS quando o checkpoint foi escrito. Se ainda ativa, NÃO enviar código. Se concluída, conferir jobs, logs, XMLs, contagem exata de unitários/instrumentados, artifacts e APK SHA-256. Se falhar, corrigir a causa real sem remover assertions e gerar nova CI.
- CI #436 SUCCESS: 169/169 unitários + 66/66 instrumentados = 235/235; APK gerado e verificado. APK 17.715.663 bytes, SHA-256 7051799fd858a9686e3856f3c7f0f87e78873a32944923425fef3433f85a7ef7.
- CI #435 SUCCESS: 230/230; P1-05 fila local aprovada +1,50 p.p.

ALTERAÇÕES P2-06 NO COMMIT 9a12ade:
- loadPreparedNextSong limpa editingSavedSongId ao carregar música da fila.
- deleteSavedSong encerra a edição se excluir a música atualmente carregada, chamando startNewSong; excluir outra música preserva edição atual.
- Política SavedSongIdentityPolicy cobre transições após carregar fila e excluir música.
- Três unitários e dois instrumentados cobrem troca da fila, exclusão da música ativa, criação de novo registro e ausência de sobrescrita/ressurreição.
- P2-06 ainda NÃO está creditado até CI integral verde + APK verificado.

PROGRESSO:
- Global oficial: 59,75%.
- Nesta conversa: +6,00 pontos percentuais reais, meta mínima +5,00 já cumprida.
- P2-06: potencial +1,00 p.p., ainda 0,00 até gate completo.
- P2-05A: potencial +1,50 p.p., ainda 0,00.
- Nunca inventar percentuais, arredondar, contar planejamento, commit isolado, build parcial ou APK inexistente.

PRÓXIMO LOTE DUPLO — P2-05A:
A) AndroidLibraryStore: exportBackup/mergeBackup, Mutex, Dispatchers.IO, leitura estrita para all/save/delete/mergeBackup, sem fallback emptyList em mutações; JSON local corrompido deve abortar e preservar string byte a byte; commit SharedPreferences verificado. Testar inválido, IDs duplicados/vazios, corrupção local, ausência de mutação parcial, timestamp igual (local vence), mais novo, merge e preservação.
B) SAF/UI: CreateDocument(application/json) para exportar; OpenDocument para importar; ContentResolver em IO; validar todo JSON antes de mutar; status de sucesso/erro/cancelamento; avisar que áudio é referência URI, não blob. Instrumentados de export/import/merge/cancelamento/arquivo inválido.
O codec LibraryBackupCodec JSON v1 e cinco testes unitários já existem; não recriar.
Após P2-05A, em lote separado, endurecer PreparedNextSongStore.readAll que hoje tem fallback permissivo emptyList e pode apagar fila corrompida.

REGRAS TÉCNICAS E DE EXECUÇÃO:
- Lotes duplos: duas tarefas relacionadas, implementar e validar separadamente.
- Não fazer push enquanto CI ativa porque workflow android-build.yml usa cancel-in-progress.
- Android/Kotlin/Jetpack Compose/Material3/JDK17/minSdk23.
- Sem root, Shizuku ou APIs pagas; priorizar aparelhos antigos e leves.
- Preservar arm64-v8a, armeabi-v7a, x86 e x86_64 quando suportados.
- Manter Media3, metadados manuais, letras/cues, pastas, fila local, offline, Pedidos/ACK, Device Guardian, Freeze Guardian, modo desktop independente/multi-display e receptor Web local.
- USB-C/HDMI/VGA/USB/Ethernet dependem de suporte de hardware; não prometer universalidade. DisplayLink Direct não está aprovado sem licença/custo confirmados.
- Atualizar checkpoint e comando no GitHub depois de cada gate real, com commits confirmados. Ao final de cada conversa, entregar comando completo para retomada.
```
