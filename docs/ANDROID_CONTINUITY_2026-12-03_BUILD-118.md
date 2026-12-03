# Continuidade Android — build #118 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `ef4a1b39c14909f41f5c10873fd01bf8aa01c249`

## Resultado

<badge color="success">Build aprovada</badge>

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47025980823
- Run ID: `47025980823`
- Build: #118
- Job: Build Android APK — success.
- Etapa 1 — recursos/Kotlin/JUnit: sucesso.
- Etapa 2 — assembleDebug: sucesso.
- Etapa 3 — upload APK: sucesso.
- Artefato: `Lyravoxen-Android-APK-debug`
- Artifact ID: `15681382171`
- Tamanho: 12.788.741 bytes
- SHA-256: `879db1ae8b71849d26e7e02dc9fdac81e95ac94fd06a7ee55787f93c4a315731`
- Expira em: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47025980823/artifacts/15681382171

## Código validado nesta build

- `ComposeView(getContext())` usa o contexto de janela da própria Presentation. A correção substituiu o erro de tipo das builds #116 e #117.
- Seletor de monitor mantém ordem de preferência do Android e evita o display que já hospeda a Activity.
- Políticas puras para seleção/recovery e testes JUnit.
- ComposeView externo focalizável e com solicitação de foco inicial.
- Diagnóstico USB detecta indícios de DisplayLink por VID/nome sem afirmar que existe driver ou saída de vídeo; protege cálculo de dp contra densidade zero.
- Pipeline com grupo único por run_id para não substituir execuções pendentes.

## Interpretação correta

A #118 é uma build Android completa aprovada e contém as correções de compilação e testes automatizados acima. Ela **não** prova conexão física HDMI/DP, compatibilidade com DisplayLink, mouse/teclado físico, hot-plug real ou compatibilidade por modelo. Isso exige teste de hardware.

## Próxima etapa

- Auditar e validar o desktop nativo com dispositivos/monitores reais.
- Prototipar DisplayLink Direct 2.1.0 se a licença permitir distribuição de APK de produção sem custo impeditivo.
- Manter DP Alt Mode + Presentation como rota principal onde o hardware oferece vídeo nativo.
- Continuar preservando Windows e `main`.
