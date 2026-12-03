# Continuidade Android — build #131 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `42f672ea0ff06b93fe0acec5387cbc3b6d25daca`

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47028383113
- Resultado: Kotlin/recursos + JUnit, assembleDebug e upload aprovados.
- Artifact: `15682346917`, 12.816.320 bytes.
- SHA-256: `b3b0aaebf2e0d31d3a5ab1014c9b33b028ad54204481d8b80334bc9c801eaeac`.
- Expira: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47028383113/artifacts/15682346917

## Mudanças validadas
- Diagnóstico diferencia DisplayLink Presenter (espelhamento) de DisplayLink Direct 2.1.0 (frames diretos sem root em ARM64/USB Host, com SDK e licença).
- Relatório JSON agora inclui estado explícito `integrationStatus=not_integrated`, versão Direct 2.1.0 e requisitos, sem alegar suporte ainda.
- Aviso informa que VID/nome do adaptador não prova driver, firmware, autorização USB nem saída funcional.

## Limites
- Nenhum binário Direct foi integrado. Licença de produção/redistribuição e custo ainda precisam de confirmação escrita.
- Sem teste físico de adaptador/monitor.


## Funcionalidade cumulativa presente neste APK

Este APK inclui também as mudanças aprovadas nas builds anteriores:
- Interface completa e interativa no monitor externo, com o mesmo estado Compose do telefone (Ao vivo, Letras, Próxima, Bíblia, Ajuda, biblioteca, áudio e controle remoto).
- Lifecycle próprio da Presentation e SavedStateRegistryOwner para o ComposeView; controller fecha/reabre conforme lifecycle da Activity hospedeira e não reabre após fechamento manual.
- Layout externo compacto/expandido por dp; sidebar em telas maiores, navegação superior em telas compactas, largura de conteúdo limitada a 1800dp em ultrawide.
- Atalhos F1–F5, PageUp/PageDown, Ctrl+setas e teclas de mídia; Ajuda lista os atalhos.
- Testes JUnit de atalhos, recovery/lifecycle e perfis 4:3/16:9/ultrawide.

## Próxima validação

- Build #132 valida a configuração Gradle com workers limitados a dois após HTTP 429 transitório do Maven Central.
- Teste físico continua pendente conforme `docs/ANDROID_DESKTOP_HARDWARE_TEST_PLAN.md`.
