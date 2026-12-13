# Fila de execução de engenharia — Principal — 13/12/2026

Branch exclusiva: `feature/ai-sync-original-left`.
Fonte de verdade: este repositório. Não alterar `main`, Equipe, Android/APK/DeX.
Regra de execução: concluir o lote atual, aguardar sua compilação Windows e os testes obrigatórios, registrar artefatos e só então avançar o próximo lote de código. O workflow `Windows build` dispara automaticamente em cada push de código desta branch; arquivos Markdown são ignorados pelo gatilho de build. A concorrência da branch serializa execuções, mas mantém apenas um run pendente; portanto não empilhar pushes de código sem aguardar o run anterior para não substituir uma execução pendente.

## Estado de execução

| Lote | Escopo | Estado |
|---|---|---|
| R1 | Evitar reconstrução de UI em refresh idêntico e reutilizar cartões de pedidos sem alteração | Código enviado; CI em andamento no run 49155774269 |
| R2 | Testes de contrato de cache por ID, mudanças parciais, remoção e preservação de estado; smoke visual WPF | Pré-registrado |
| R3 | Auditoria e correção da navegação Principal, barra lateral, botão IA e identidade/logo, sem copiar XAML da Equipe | Pré-registrado |
| R4 | Auditoria funcional do Estúdio IA: módulos, progresso/cancelamento, declarações honestas de motores disponíveis e fluxos locais gratuitos | Pré-registrado |
| R5 | Integração da preparação musical com Ao Vivo, revisão fail-closed e evidência de áudio real | Pré-registrado; não declarar sincronização acústica validada sem gravação autorizada |
| R6 | Regressão integrada, build Windows, portable ZIP e instalador, inventário de artefatos e roteiro manual | Gate final antes de devolver ao usuário para testes |

## Checkpoints e compilações preservadas

- Build #49154260016: SUCCESS; artefatos publicados.
- Build #49154506415: SUCCESS; artefatos publicados.
- Lote R1 commit inicial: `8d17413fc438db3299987e191481dfaced68d3ba`.
- R1 ajuste de fingerprint: `72e189f1f5920cf3669a487dbf0a4a29b8a32bf7`.
- R1 código atual de cache por cartão: `ff4837dc2e5ebb5f333dff796071a6db8a101dda`.
- Run de validação do cache por cartão: `49155774269` (estado observado: IN_PROGRESS).

## Critérios para liberar testes manuais

1. CI Windows, Ubuntu, Worker, Playwright e smoke visual da Principal em SUCCESS.
2. Artefatos Windows x64, portable e instalador presentes, com IDs/links registrados.
3. Nenhum erro de build/lint; testes adicionados para as novas garantias de UI.
4. Roteiro de teste manual curto com foco em abrir/fechar Pedidos, receber pedido, alterar estado de workspace, bloquear/desbloquear IP, remover pedido e preservar scroll/foco.
5. Teste manual de áudio/sincronização continua obrigatório e separado: CI não prova precisão acústica.
