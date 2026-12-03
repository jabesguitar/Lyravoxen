# Continuidade — Build #152 — Atalhos Pedidos

Data: 03/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47133535363
Commit: ef38204a11898be4615173c7309fdee68435804a
Branch: feature/android-foundation

## Implementado
- Atalho Ctrl+6 e F6 para abrir Pedidos no desktop externo.
- Atualizada a ajuda para indicar F1–F6 e Ctrl+1–6.
- Documentada a matriz de paridade com o projeto original.
- Workflow recebeu a primeira tentativa de configuração de aceleração do emulador.

## Validação
- Kotlin compilou; JUnit concluiu 36 testes, 2 falhas herdadas de CloudRequestsTest.
- Relatório artifact 15739411032.
- Não houve execução instrumentada nem APK por causa da falha unitária.
- A tentativa de aceleração usou nome de input incorreto; correção definitiva está no build #158.

## Próxima ação
Corrigir #LYRA/JSON e URL inválida antes de considerar a aba Pedidos homologada.
