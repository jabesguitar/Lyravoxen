# Política de execução paralela e memória de validação — Lyravoxen

Atualizado em 12/12/2026. Branch: `feature/ai-sync-original-left`.

## Paralelismo confirmado
O workflow `.github/workflows/windows-build.yml` executa em paralelo:
1. Cloud Worker/Offline: continuity guard, testes offline, Help coverage, C# lint, parity, assets, WhisperX, Qwen3 worker e Cloudflare Worker.
2. Playwright: formulário público e página remota mobile.
3. Sync Engine Ubuntu 24.04.
4. Sync Engine Windows latest.

O job `build` aguarda os quatro gates e executa testes offline Windows, inferência local Qwen3, Rust AdBlock, publicação Windows e artefatos. O smoke FlaUI Principal é gate posterior.

O workflow usa `concurrency.group: lyravoxen-${{ github.ref }}` e `cancel-in-progress: false`. Na mesma branch há um run ativo e um pendente; pushes adicionais podem substituir o pendente. Portanto, não fazer rajadas de commits para simular fila de comandos.

## O que adiantar enquanto a compilação está ativa
- Auditoria read-only do call graph, trust, estado de runtime e documentação.
- Análise dos logs e evidências do run em execução.
- Preparar o próximo lote em objetos Git sem mover a branch.
- Atualizar um único conjunto de documentos no marco terminal.
- Executar testes independentes apenas quando tiverem grupo de concorrência próprio e não disputarem os mesmos recursos.
- Não iniciar build paralelo na mesma branch.

## Workflows independentes
`.github/workflows/turbo-lyrics-windows-compat.yml` tem grupo próprio `turbo-lyrics-windows-${{ github.ref }}` e dispara por alterações em arquivos específicos do Turbo-Lyrics ou por workflow_dispatch. Pode correr em paralelo com Windows build quando o diff realmente altera esses arquivos.
Não há ação de dispatch de workflow exposta na conexão GitHub usada nesta sessão; portanto, não registrar como se fosse possível enfileirar chamadas manuais via MCP. O workflow declara workflow_dispatch no YAML, mas execução manual requer endpoint/ação com permissão adequada.

## Regra anti-repetição
- Índice obrigatório: commit SHA + run ID + job + suíte/plataforma.
- Não repetir suíte verde no mesmo SHA.
- Reexecutar somente após mudança relevante, falha corrigida, plataforma faltante, novo cenário distinto ou evidência anterior insuficiente.
- Docs-only commits são ignorados pelo gatilho push do Windows build (`paths-ignore: *.md, **/*.md`); agrupar registros documentais e não gastar uma compilação só para atualizar Markdown.
- Não usar benchmark hospedado para alegar desempenho em Intel i5/Xeon físico. Benchmark precisa registrar hardware, versão, dataset, baseline, latência, CPU e memória.

## Checkpoint de validação
- #3912, run `49028758110`, SHA `207913fb9fb5ade59f92d2ad2f8ced03befee1f1`: SUCCESS 6/6.
- #3913, run `49029254007`, SHA `89b87d3d25494554c52264d89368904d13c3c10f`: SUCCESS 6/6.
- #3914, run `49030104495`, SHA `d95a88241f0af6f809a43430ec0de4815c26f7d0`: SUCCESS 6/6.
- #3914 artefatos: instalador 62,800,884 bytes; portátil 88,366,272 bytes; pacote Windows 88,368,610 bytes.
- #3911 foi falha Help coverage, corrigida e validada em #3912.
- FIO-2 Projetos IA concluído. FIO-3 requer instância ComfyUI/modelos reais e execução prática local.
- Score acústico oficial 92/100; não houve nova medição PT-BR autorizada/adjudicada.

## Próximos lotes
1. FIO-3: validação prática ComfyUI real, quando host local disponível.
2. 14C.4.5: call path AI Studio/Preparação fail-closed, UNSIGNED/NeedsReview sem trust externo.
3. 14B: extração e associação acústica vocal→instrumental.
4. 14A: trust anchor/signer externo legítimo.
5. 14E: corpus PT-BR autorizado, dupla anotação, adjudicação e holdout.
6. 14D: benchmark físico Intel i5/Xeon.
7. 14F: aceite ponta a ponta playback/seek/restart/projeção/Holyrics.
8. IA integrada: runtime Qwen3/WhisperX e diagnóstico sem alterar layouts.
