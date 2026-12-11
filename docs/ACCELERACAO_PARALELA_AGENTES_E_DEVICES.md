# Aceleração paralela — agentes e dispositivos

> Protocolo obrigatório: consulte primeiro [AGENTS.md](../AGENTS.md), depois [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md) e [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md). Este documento apenas distribui trabalho; não substitui as regras de segurança, continuidade e não regressão.

## Estado base — 11/12/2026
- Último gate confirmado: CI Windows build #3660, run `48807402606`, SHA `484530d7929c5764562c93dbc00e2d345416858c`, branch `feature/ai-sync-equipe-right`: SUCCESS 6/6.
- Serviços confirmados: testes de sincronismo Windows/Ubuntu, Playwright, cloud-worker, build/artefatos Windows e FlaUI Equipe.
- Não confundir compilação/testes sintéticos com precisão acústica real. Aceite 14E/14.3E depende de gravações PT-BR autorizadas, anotações independentes/adjudicação e holdout real.

## Divisão das tarefas paralelas

| ID | Agente sugerido | Escopo exclusivo | Arquivos/superfícies | Critério de pronto |
|---|---|---|---|---|
| P14F-A | Gemini CLI ou Copilot | Auditoria read-only da ligação shadow/preview | `VocalPlaybackShadowPreviewService`, `VocalReferenceSegmentBuilder`, MainWindow.AiStudioWorkspace.cs, testes | Mapa de chamadas reais, gates, cancelamento, sessão obsoleta, ausência de mutação de cues |
| P14D-A | Aider ou Cline/Roo | Auditoria read-only do benchmark | `run_validation_batch.py`, testes benchmark, workflow` | Comandos para i5/Xeon, cold/warm, 3 repetições e limites; sem inventar medições |
| P14.3D-A | Jules ou Copilot CLI | Auditoria read-only de alinhamento segmento vocal→instrumental | `PlaybackReferenceAlignmentService`, Mapper, ChromaSubsequenceAligner, testes` | Cobertura de repetição, transposição, ambiguidade, monotonicidade, offset/drift e abstenção |
| P14E-A | Qodo | Auditoria read-only de corpus/anotações | `AuthorizedSingingCorpusManifestValidator`, `SingingCorpusAnnotationCsvValidator`, evaluator/WhisperX` | Separar contratos estruturais de evidência acústica e listar falhas de teste reproduzíveis |
| REVIEW | CodeRabbit | Revisão independente de PR consolidado | Diff do PR, sem editar ou aceitar automaticamente | Relatório de bugs, regressões, segurança, escopo e testes ausentes |
| TEST | Qodo | Testes direcionados em arquivos diferentes do implementador | Apenas projeto de teste atribuído e autorizado | Testes executáveis, sem mocks como evidência de qualidade acústica |
| IMPLEMENT | Aider / Cline / Roo / Kilo Code | Implementação após as auditorias e pré-registro | Arquivos exclusivos, definidos por issue | Diff isolado, comando, saída e SHA; não fazer push concorrente |
| REVIEW-ALT | Gemini CLI | Segunda revisão do diff final | Somente leitura | Concordâncias/divergências documentadas com referência ao código |

Copilot Free, Gemini CLI, Aider, Cline, Roo Code, CodeRabbit, Qodo, Jules, Copilot CLI e Kilo Code são opções externas citadas pelo usuário. Nesta sessão não há credenciais/sessões conectadas verificáveis para esses agentes; portanto, as atribuições são prompts prontos, não execução alegada.

## Regras para evitar conflitos
1. Paralelizar auditoria/read-only em módulos independentes.
2. Não permitir que dois agentes editem o mesmo arquivo ou a mesma branch ao mesmo tempo.
3. Receber patch/PR, verificar branch e SHA-base, revisar diff e executar testes antes de aceitar.
4. Manter apenas um push por branch por vez; aguardar Actions terminal antes do próximo push devido ao `cancel-in-progress`.
5. Pré-registrar na memória e retomada antes de implementação. Fazer um commit documental e depois o commit de código consolidado.
6. Portar para `feature/ai-sync-original-left` apenas depois da variante Equipe verde, preservando layout Principal/esquerda.

## Comandos de validação
Executar apenas os caminhos confirmados no checkout:

```powershell
# C# offline tests
dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj

# Encontre primeiro o projeto real de testes de sync/mapper e execute:
dotnet test <caminho-confirmado>.csproj

# Confirmar a última CI
gh run view 48807402606 --repo jabesguitar/Lyravoxen

# Logs de uma CI específica
gh run view <RUN_ID> --repo jabesguitar/Lyravoxen --log
```

Para Python, usar os módulos realmente presentes e declarados no workflow. Não executar benchmark físico fora do hardware alvo e não reportar medição simulada.

## Prompts prontos

**Auditoria:** “Leia AGENTS.md, MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md. Trabalhe somente na branch e no escopo atribuído. Faça leitura somente; entregue branch/SHA-base, arquivos e linhas, testes existentes, lacunas e comandos dirigidos. Não edite nem faça push.”

**Implementação:** “Implemente apenas os achados reproduzíveis pré-registrados e atribuídos a você. Não toque em main, outra variante, Android/APK/DeX, UI/layout/XAML, player, cues ativos, projeção ou fallback. Rode somente testes dos arquivos alterados. Entregue diff, comandos, saída e SHA; não faça push enquanto houver outro agente trabalhando na branch.”

**Review:** “Revise o diff como revisor independente. Não implemente. Procure mudanças de comportamento fora do escopo, regressões, insegurança, contratos incompatíveis e testes ausentes. Não considere fixtures/CI como evidência de sincronismo musical real.”

## Bloqueios de agentes conhecidos
- OpenHands está implantado no Railway, mas o projeto Railway atual não tem `jabesguitar/Lyravoxen` conectado como fonte de serviço; a criação de automação foi recusada. A implantação do container não prova agente rodando.
- Tarefas Railway anteriores incluem `402 Payment Required` (limite do agente) e tentativas de push bloqueadas por credenciais. Patch em workspace local não é entrega ao GitHub.
- O GitHub connector desta sessão tem instalação para `jabesguitar` e executou operações documentais. Não há sessão de Copilot/Gemini/Aider/Cline/Roo/CodeRabbit/Qodo/Jules verificável aqui.
