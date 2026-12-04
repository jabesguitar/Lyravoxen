# CHECKPOINT — P0-03 / POLÍTICA DE DISPLAY EXTERNO / BUILD #285

**Data:** 04/12/2026 (UTC)  
**Branch:** `feature/android-foundation`  
**Último SHA de código:** `1ebc16dc364b73598bae701283ff720afce1d62b`  
**Último commit documental confirmado antes deste checkpoint:** `379b4c52563a9f3c99b93f7a3da9bad5e15e44ee`  
**Build em validação:** #285 / [run 47249677675](https://github.com/jabesguitar/Lyravoxen/actions/runs/47249677675)

## Estado confirmado
- Base verde anterior: build #283 / run 47247869781 / SHA `a309404e7e50a7ae0d32d99c4c20390ece1ac295`, SUCCESS, 59 testes unitários + 24 instrumentados = 83/83, zero falhas/erros/ignorados.
- APK anterior: artifact `15798450042`; SHA-256 interno `b3537e371175a2174737b4943e0036567fbfb7b2fe8aec34cb117fefc05029d2`. Reports artifact `15798560062`.
- #281/#282/#283 constam como SUCCESS nos SHAs próprios.
- A auditoria do branch comparando o SHA #283 com `feature/android-foundation` mostrou 45 commits à frente naquele momento; os arquivos de alteração retornados eram documentos de continuidade/roadmap. O SHA de código permaneceu #283 até a nova fatia P0-03.
- Código novo: `a41b6bff8b13fceeef2b69017f008fcbc74074bf` adiciona `ExternalDisplayLaunchPolicy.kt`.
- Teste novo: `1ebc16dc364b73598bae701283ff720afce1d62b` adiciona cinco testes unitários.
- Política: API 23–25 usa Presentation; API 26–28 pode tentar Activity com captura de falhas; API 29+ exige preflight positivo; ausência de feature ou recusa usa fallback.
- Run #285 foi localizada para o SHA de teste, mas continuava `in_progress` nas consultas mais recentes, sem logs/artefatos disponibilizados. Não afirmar CI verde nem aumentar percentual até o resultado final.

## Limite da implementação
A política é uma primeira fatia testável e ainda não está integrada ao `ExternalDesktopController`. A Activity externa, o estado process-scoped e a bridge de eventos continuam pendentes. Não remover a Presentation atual.

## Progresso visual — última base validada
Estimativa ponderada permanece **40% concluído / 60% restante**, sem incremento pela política aguardando CI.

```text
Global 40% concluído | 60% restante
P0 Estabilidade       50%  [█████-----]
P1 Fluxos essenciais  45%  [████▌-----]
P2 Paridade ampliada  23%  [██▎-------]
P3 Homologação física  0%  [----------]
```

Pesos: P0 40%, P1 35%, P2 15%, P3 10%. A fórmula e os critérios de saída estão em `docs/ANDROID_COMPLETION_ROADMAP.md`. Percentuais são estimativas de engenharia, não contagem de linhas de código.

## Próxima ação obrigatória
1. Verificar conclusão do run #285, jobs, logs, XMLs e artefatos.
2. Se falhar, identificar erro exato, corrigir e obter CI verde.
3. Se passar, atualizar contagem total e percentual apenas se critérios do roadmap forem satisfeitos.
4. Integrar política ao controller e implementar a Activity API26+ com estado compartilhado process-scoped/StateFlow e eventos tipados.
5. Manter Presentation API23–25 e fallback em recusas OEM/Android.
6. Testar lifecycle, background da MainActivity, hot-plug, remoção de display, uma única MediaSession/ExoPlayer e regressões.
7. Não alterar `main`, Windows/PC nem fazer merge. Nenhum aparelho físico foi homologado.

## Continuidade
O requisito de gráfico em toda etapa importante e passagem de conversa foi incorporado a `docs/CONTINUITY_AND_QUALITY_PROTOCOL.md`, roadmap, build index, paridade, plano de testes e memória cronológica. Sempre recalcular com evidências e mostrar também o percentual restante.

## Registro documental posterior
- A memória cronológica, protocolo, roadmap, build index, paridade e plano funcional receberam o requisito de gráfico de progresso por marco e passagem de conversa.
- `RETOMADA_ATUAL.md` foi atualizado no commit `421123f5d2252e35a8b0f3f75bfee580714a2f2f`, registrando o HEAD verificado antes da atualização (`b9a725b09fdf509f6288c77b61ba04281f92e812`) e o estado de #285.
- O checkpoint mantém 40% como última estimativa validada; não houve incremento por falta de CI final da política.
