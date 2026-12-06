# COMANDO DE RETOMADA — LYRAVOXEN IA DE SINCRONIZAÇÃO

Copie o bloco abaixo para iniciar a próxima conversa. Este comando continua o trabalho existente; não autoriza recomeçar nem substituir decisões anteriores.

---

CONTINUE O PROJETO LYRAVOXEN — MOTOR IA DE SINCRONIZAÇÃO DE LETRAS. NÃO RECOMECE.

Repositório: https://github.com/jabesguitar/Lyravoxen  
Branch exclusiva: `feature/ai-lyrics-sync-engine`  
Escopo desta frente: Windows Desktop / motor IA de letras e sincronização.

## Regras obrigatórias

1. Antes de alterar código, leia os documentos listados abaixo e consulte o histórico da branch.
2. O GitHub é a fonte da verdade. Confira HEAD real, commits, status da branch, CI e artefatos antes de qualquer ação.
3. Não alterar `main`; não fazer merge automático; não misturar com Android/APK/DeX/PhoneBox.
4. Não iniciar a independência do Holyrics/Rolyrics nesta frente. Existe um comando separado em `COMANDO_INICIO_INDEPENDENCIA_HOLYRICS.md`; só iniciar quando o usuário usar esse comando.
5. Não recomeçar, não remover implementações, não repetir etapas concluídas e não considerar sugestões aprovadas sem confirmação.
6. Trabalhar em lotes grandes e coerentes, preservando qualidade, testes, logs e compatibilidade. Não remover testes nem enfraquecer gates para fazer CI passar.
7. Não inventar percentuais. O único cálculo oficial é a checklist ponderada, com pesos somando 100.
8. Ao concluir cada lote, atualizar checklist, progresso, handoff e histórico Markdown no GitHub. Registrar erros, causa, correção, testes e CI.
9. Responder em português brasileiro. Priorizar pt-BR sem traduzir letras silenciosamente; preservar original, idioma, versão e metadados.
10. Não declarar 100% antes de evidência funcional e aceite real.

## Documentos para leitura obrigatória

- `RETOMADA_ATUAL.md`
- `MEMORIA_CONTINUA.md`
- `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`
- `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`
- `docs/AI_LYRICS_SYNC_ENGINE_HANDOFF.md`
- `docs/AI_LYRICS_SYNC_ENGINE_SPEC.md`
- `docs/AI_AUTOMATIC_PREPARATION_QUICK_GUIDE.md`
- `docs/AI_LYRICS_SYNC_ENGINE_MANUAL_ACCEPTANCE.md`
- `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md`
- `HISTORICO_LYRAVOXEN_8.md`
- `docs/CONTINUITY_AND_QUALITY_PROTOCOL.md` (se existir nesta branch)

Se algum caminho não existir, registre e localize o documento equivalente; não invente conteúdo.

## Estado funcional registrado ao fim da conversa anterior

<badge>92/100</badge> O percentual é baseado na checklist ponderada, não em estimativa livre.

Último código validado integralmente:
- Commit de código: `5730e9754f7bc4618997e44f0c16e6207a452988`
- CI Windows #1846 — Run ID `47688160561` — completed / success.
- Restore, Build, Test cue timeline, ZIP portátil, instalador Windows e uploads concluídos.
- O HEAD da branch pode ter commits de documentação posteriores. Sempre consultar o HEAD real antes de trabalhar.

### Capacidades concluídas e preservadas

- Coordenador compartilhado, deduplicação, fila/prioridade e workers limitados.
- Políticas Offline/Hybrid/Online e descoberta local-first.
- Cache persistente, proveniência, status por faixa e integração das rotas de entrada.
- Fingerprint SHA-256 local; assinatura cromática e DTW servem apenas para candidatos, nunca para aplicação automática.
- Perfis locais exigem identidade exata, revisão de letra, confiança, timeline válida e aprovação humana.
- Perfil YouTube sem arquivo local usa caminho separado: mesmo ID, duração dentro de 0,5 s, composição e revisão exatas, gates 90%/82% e aprovação manual. Não há fallback por título/artista ou outro ID. ID+duração não é hash criptográfico do áudio.
- WordCue, relógio absoluto e destaque de palavra em projeção local.
- Holyrics: Quick Presentation com um slide por palavra, frase preservada e palavra ativa em StyledText ciano/negrito; ActionGoToIndex atualiza por timestamps de áudio local e YouTube. Exige Holyrics API Server Local v2.23+ para slides; ActionGoToIndex é permissão opcional; fallback para projeção por frase se não houver suporte.
- Backend opcional WhisperX: worker Python/CPU, protocolo JSON v1, offline em runtime, sem download automático, timeout/cancelamento, integração para áudio local, score acústico separado da cobertura lexical, falha segura e resultado sempre NeedsReview.
- Guia de setup WhisperX: `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md`.

### Pontos ainda não concluídos

- 6 pontos de alinhamento musical real: instalar/configurar modelo WhisperX pt e executar em gravações autorizadas de canto pt-BR; comparar timestamps palavra a palavra com referência manual independente; avaliar refrões repetidos, ad-libs, backing vocals, pausas instrumentais, pronúncia e mudanças de andamento. Não alegar precisão sem esse teste.
- 2 pontos de aceite físico: testar artefato Windows em PC real, Holyrics, projeção, pause/seek/retomada e desempenho. O usuário fará esse aceite em seu equipamento.
- Portanto, 8 pontos permanecem. A checklist atual pode mudar após novas validações; sempre reler o arquivo e recalcular.

## Próxima execução

1. Conferir HEAD atual de `feature/ai-lyrics-sync-engine`, último CI, artefatos e se há regressões após o commit de código validado.
2. Conferir que os documentos de continuidade refletem 92/100 e CI #1846.
3. Avançar primeiro no teste real do backend WhisperX com modelo pt local e áudio autorizado. Se o ambiente/modelo ou a gravação não estiverem disponíveis, não simular validação: preparar roteiro, harness e pedir somente o insumo essencial ao usuário.
4. Medir erro absoluto mediano/P95, palavras omitidas/duplicadas, deslocamento entre refrões, CPU/RAM e duração. Definir limiar de aceite com evidência, sem inventar.
5. Corrigir os problemas encontrados sem substituir timestamps bons por alinhamento ruim; manter fallback ASR e NeedsReview.
6. Atualizar checklist somente pelos subitens comprovadamente implementados e testados.
7. Quando o motor atingir 100% de implementação validada, entregar o artefato Windows e a lista curta de testes físicos restantes. Não marcar os 2 pontos físicos sem o usuário testar.

Ao final da próxima conversa, atualizar novamente os arquivos de continuidade e gerar o próximo comando de retomada.

---

FIM DO COMANDO.
