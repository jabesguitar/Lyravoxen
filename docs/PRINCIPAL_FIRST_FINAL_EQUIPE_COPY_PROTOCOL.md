# Protocolo definitivo — Principal única, cópia final para Equipe

> Leitura obrigatória: AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, este protocolo e o registro operacional de agentes. Esta decisão expressa do usuário prevalece sobre instruções históricas contraditórias.

## Decisão aprovada pelo usuário

O aplicativo foi originalmente criado como uma única versão: Principal. A versão Equipe foi criada posteriormente como cópia da Principal, mudando apenas o posicionamento dos botões da navegação lateral. O usuário já realizou esse procedimento anteriormente: ao final de uma etapa, foi feita uma compilação da cópia Equipe alterando os botões da lateral de um lado para o outro. Não existe justificativa para manter dois ciclos de implementação e validação durante o desenvolvimento.

### Regra obrigatória
- Desenvolver exclusivamente na branch feature/ai-sync-original-left (Principal).
- Implementar e validar todos os lotes funcionais exclusivamente na Principal.
- Não implementar em paralelo, portar lote por lote, compilar repetidamente ou executar a mesma suíte na Equipe durante o desenvolvimento.
- Manter feature/ai-sync-equipe-right congelada, preservando sua versão/layout atuais até o fechamento.
- Quando TODO o escopo estiver concluído e validado na Principal, copiar a Principal para a Equipe.
- Na cópia final, mudar somente a navegação lateral necessária à identidade Equipe: posição dos botões, abas e ícones passa para o lado oposto. Preservar tamanhos, funções, conteúdo, serviços, comportamento e demais elementos. Não redesenhar o aplicativo.
- A Equipe deve ter as mesmas funcionalidades e o mesmo código funcional da Principal. A única diferença intencional é a posição/organização lateral de botões, abas e ícones.
- Depois da cópia, executar apenas revisão de diff/layout, compilação final e verificação de integridade dos pacotes da Equipe. Não repetir a suíte funcional completa já aprovada na Principal.
- Não gerar artefatos intermediários da Equipe por lote. Gerar os artefatos Equipe somente na entrega final.
- Não alterar main, não fazer merge e não tocar Android/APK/DeX nesta frente.

## Precedência sobre comandos antigos

Esta decisão substitui qualquer instrução histórica que diga desenvolver/testar cada lote nas duas branches, portar Equipe↔Principal a cada lote, exigir paridade de CI completa nas duas branches durante o desenvolvimento ou executar build e suíte duplicados por variante. Preservar o histórico e as evidências antigas; corrigir os comandos operacionais para que agentes futuros não retomem a estratégia antiga.

## Velocidade e não retrabalho

Antes de qualquer lote:
1. Ler os registros e o último checkpoint do GitHub.
2. Consultar branch, SHA, commits, runs, logs e artefatos existentes.
3. Identificar o que já está implementado e validado; reutilizar sem repetir.
4. Definir lacuna real, menor patch, arquivos afetados e critério de aceite.
5. Executar somente testes novos ou gates realmente impactados; reutilizar resultados verdes anteriores quando aplicáveis.
6. Não criar implementações, parsers, adapters, samplers, serviços, agentes, automações ou testes equivalentes sem demonstrar que o existente é insuficiente.
7. Não disparar CI adicional só para repetir teste verde, nem empilhar commits que cancelem/substituam execuções.
8. Registrar falhas, causa, correção e o que deliberadamente não foi refeito.

Não enfraquecer critérios: velocidade não autoriza declarar validação acústica real com fixtures sintéticas.

## Agentes e ferramentas

- Consultar primeiro docs/REGISTRO_OPERACIONAL_PERMANENTE_AGENTES_E_TECNOLOGIAS_2026-12-11.md e docs/TESTING_E_AI_TOOLCHAIN_CATALOG_2026-12-10.md.
- Reutilizar agentes, serviços, automações e tarefas existentes. Verificar estado e permissões antes de delegar; não cadastrar agentes duplicados nem pedir ao usuário para repetir configurações registradas.
- Priorizar agentes gratuitos/sem custo adicional quando disponíveis e autorizados. Serviços pagos exigem aprovação expressa.
- Railway/OpenHands: infraestrutura e automação foram registradas, mas o bloqueio de escrita GitHub da integração deve ser respeitado. Não afirmar que um agente publicou código sem commit verificável.
- Codex Cloud, Claude Code e GitHub Copilot coding agent são opções catalogadas, não presumir conexão/atividade sem verificação.
- Agentes podem trabalhar em tarefas independentes e workspaces isolados; integração deve ser revisada na Principal. Nenhum agente deve alterar main ou Equipe durante o desenvolvimento.
- Não prometer execução em background entre conversas sem run/serviço ativo confirmado.

## IA offline e custo

O usuário informou que retirou a versão/execução de IA offline para economizar recursos/custos. Não reintroduzir, reinstalar, baixar modelos, ativar runtimes ou aumentar consumo de IA offline como parte automática dos lotes. Só reconsiderar mediante solicitação expressa. Não apagar o histórico de implementações existentes.

## Escopo técnico preservado

- Repositório jabesguitar/Lyravoxen; GitHub é a fonte da verdade.
- Principal: feature/ai-sync-original-left.
- Equipe: feature/ai-sync-equipe-right, congelada até a cópia final.
- Não alterar main, não fazer merge, não misturar projetos, não tocar Android/APK/DeX.
- Preservar funcionalidades estáveis, player, scheduler, timeline/cues ativos, projeção/Holyrics, sync manual e fallback, salvo autorização expressa e necessidade demonstrada.
- Compilação, testes sintéticos, mocks ou adapters simulados não provam sincronização acústica real.
- Sincronismo real exige gravações autorizadas, evidências independentes, avaliação PT-BR e métricas reproduzíveis.
- Não inventar percentuais, resultados, tempos, agentes ativos, artefatos ou aprovações.

## Checklist de encerramento

- [ ] Todos os lotes implementados na Principal.
- [ ] Testes funcionais/automatizados necessários aprovados na Principal.
- [ ] Falhas e pendências reais registradas; nenhuma validação simulada declarada como real.
- [ ] Revisão final de diff e integridade da Principal.
- [ ] Copiar a Principal concluída para a branch Equipe.
- [ ] Alterar exclusivamente a navegação lateral para o lado oposto: botões, abas e ícones.
- [ ] Confirmar funcionalidades, serviços, conteúdo e comportamento idênticos.
- [ ] Compilar a Equipe uma vez para entrega e conferir seus artefatos.
- [ ] Não repetir na Equipe a bateria funcional completa da Principal.
- [ ] Atualizar RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e este protocolo com SHAs, runs, artefatos e resultado.

## Histórico da decisão

- 02/12/2026: o usuário determinou preservar a Principal e fazer a Equipe como espelho, mudando somente botões/logo para a direita; foi registrada a criação da Equipe por cópia e o fluxo Principal primeiro, Equipe no fechamento.
- 10/12/2026: o usuário reiterou expressamente: desenvolver/testar somente Principal e, ao terminar todos os lotes/testes, copiar para Equipe alterando apenas navegação lateral/botões/ícones.
- 11/12/2026: o usuário voltou a corrigir o fluxo, lembrando que a cópia final e mudança de lado dos botões já haviam sido executadas anteriormente e exigindo que a instrução constasse nos comandos e registros permanentes.
- Esta é uma instrução do usuário, não sugestão do assistente. Não solicitar nova confirmação para seguir este fluxo.
