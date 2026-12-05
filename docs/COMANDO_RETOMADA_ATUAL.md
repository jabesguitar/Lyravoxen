# RETOMADA LYRAVOXEN ANDROID — COMANDO INTEGRAL
Copie para iniciar a próxima conversa sem recomeçar.

```text
CONTINUE LYRAVOXEN ANDROID DO CHECKPOINT GITHUB MAIS RECENTE. NÃO RECOMECE.

REPO https://github.com/jabesguitar/Lyravoxen
BRANCH feature/android-foundation
Somente APK Android. Não alterar main, não fazer merge, não trabalhar na versão Windows/PC.

Primeiro leia docs/ANDROID_CHECKPOINT_ATUAL.md, este comando, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md e docs/ANDROID_USER_REQUIREMENTS_MASTER.md. Consulte HEAD e CI #438.

CI #437 SUCCESS: https://github.com/jabesguitar/Lyravoxen/actions/runs/47527424315
SHA 9a12ade710e89c0f5585eda660916b5553b65ec7; 172/172 unitários + 68/68 instrumentados = 240/240.
APK 17.715.672 bytes; SHA-256 2c0fffb05c59efde0ce539da4d6cbacf70ca7cbd2a60ca56b4e525fede2be76f.
ABIs arm64-v8a, armeabi-v7a, x86, x86_64.

CI #438: https://github.com/jabesguitar/Lyravoxen/actions/runs/47528324754
SHA a2b87a3e51ca87e9d8866a18194b4743696bd2f9. Estava QUEUED. Aguardar e conferir logs, XMLs, testes e APK. Não enviar código enquanto ativa.
Mudanças: reserva síncrona do ID ao salvar, trava saves simultâneos, geração do rascunho impede callback antigo de restaurar ID após troca, carregar fila limpa pasta; dois testes unitários da geração.

P2-06 ainda sem crédito até CI #438 e integridade adicional.

PENDÊNCIA CRÍTICA: saveSong() em CI #438 ainda monta SavedSong dentro da coroutine lendo estados Compose depois. Troca rápida de rascunho pode salvar dados B sob ID A. Próxima correção deve construir snapshot imutável completo antes de scope.launch e gravar esse snapshot. Remover mensagens de sucesso imediatas nos três callsites que hoje mascaram erro/trava. Testar troca de rascunho durante save sem misturar metadados/letra/pasta/URI.
 Risco de áudio: localAudioUris é compartilhado entre fila/player Media3 e SavedSong.audioUris. Nova música/carregamento de fila podem herdar URIs anteriores. Não limpar cegamente porque pode interromper player/fila. Separar fila global e áudio vinculado à música ou obter decisão explícita. Testar A com áudio, nova B sem herdar A, fila sem herdar A, reabrir A com seus URIs.

PROGRESSO: global 59,75%; crédito desta conversa 0,00 p.p. até agora. Meta obrigatória +5,00 p.p. reais, sem estimativa ou crédito por planejamento.

PRÓXIMO LOTE DUPLO P2-05A:
A) AndroidLibraryStore: substituir readAll permissivo por readAllStrict em all/save/delete/merge; validar JSON root/objetos/IDs/timestamps/cues; preservar raw byte a byte quando corrompido; exportBackup e mergeBackup com Mutex/Dispatchers.IO, resultado added/updated/unchanged e commit verificado. UI mostra erro de leitura.
B) SAF CreateDocument(application/json) e OpenDocument, ContentResolver em IO, validação completa antes de mutação, feedback, aviso de áudio como referência URI. Testar corrupção local, backup inválido, ausência de mutação, empate (local vence), import mais novo, metadados/URIs, export/import/cancelamento.
Codec JSON v1 e cinco testes existentes; não recriar. Acrescentar teste de empate.
Depois endurecer PreparedNextSongStore em lote separado (fallback emptyList/mapNotNull silencioso).

REGRAS: lotes duplos; nunca push durante CI (cancel-in-progress); Kotlin/Compose/Material3/JDK17/minSdk23; sem root/Shizuku/APIs pagas; priorizar aparelhos antigos; preservar ABIs quando suportadas; manter Media3, letras/cues, metadados manuais, biblioteca offline, Pedidos/ACK, Device Guardian, Freeze Guardian, desktop independente/multi-display e receptor Web local. USB-C/HDMI/VGA/USB/Ethernet dependem do hardware. DisplayLink Direct não aprovado sem licença/custo.
Atualizar checkpoint e comando no GitHub após gates reais, com commits confirmados. Ao final, gerar novo comando integral de retomada.
CONTINUE DO ESTADO REAL.
```
