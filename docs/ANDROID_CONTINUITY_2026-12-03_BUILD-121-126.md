# Continuidade Android — builds #121 a #126

Data: 03/12/2026  
Branch: `feature/android-foundation`.

## Histórico das builds

| Build | Run ID | Commit | Resultado | Observação |
|---|---|---|---|---|
| #121 | `47027047082` | `1e17320128d584e9b4313e51403bbe1f8c34d6b8` | Falha | Tentativa de usar classes ViewTree owner como objetos estáticos; AndroidX atual requer extensões Kotlin |
| #122 | `47027130451` | `211a154557931a11815653a88a2c27dcd0280759` | Falha | Repetiu os imports incompatíveis; também incluía política/testes de atalhos |
| #123 | `47027356364` | `73d78d0aff7db9ef662a31c6fd1819bdc82882b1` | Falha | Corrigiu para extensões `setViewTreeLifecycleOwner` / `setViewTreeSavedStateRegistryOwner`, mas ficou um argumento antigo no construtor de Presentation |
| #124 | `47027678038` | `253d1893a3b5ef812179b0173266c4ec356492e3` | Sucesso | Lifecycle da Activity hospedeira e política de recuperação com teste |
| #125 | `47027795874` | `2ef36ad2577dda8dca1bb043c3c88087dda8a4d6` | Sucesso | Atalhos documentados na Ajuda; APK gerado |
| #126 | `47027990771` | `cce269622dc040edd9d960ed0585ebe638e257fa` | Falha | Faltou importar `LifecycleRegistry`; nenhum outro erro reportado |
| #127 | `47028141881` | `e6d4ba1a000546392854e40796c32596017e7bda` | Falha | Fechamento extra na lambda Compose encerrou escopo; gerou referências não resolvidas em cascata |
| #128 | `47028167120` | `758d7d4959f793a9881c13aaf1cf89ae0f98b59a` | Falha | Corrigiu fechamento do bloco, mas ainda faltava import `LifecycleRegistry` |

## Artefatos aprovados

- #124 artifact `15682715860`, 12.808.622 bytes, SHA-256 `8d19a949348ab239871d4d8bd2a2501067d6cf6063d3a2be50b2ca87a1b02ce9`, expira 17/12/2026.
- #125 artifact `15682765822`, 12.808.791 bytes, SHA-256 `015fce18c6ed9923c2da3bf82fc00993434c7c04ad864f3a8d8176745d28ea4f`, expira 17/12/2026.

## Próximos passos
1. Confirmar #126 e #128.
2. Verificar layout em 4:3, 16:9, high-density 720p e ultrawide.
3. Manter o teste físico como pendente até conectar monitores/docks reais.
4. Prosseguir com mais testes e compilações; sem alterações Windows/`main`.


## Atualização 03/12/2026

- #129 run `47028286193`, commit `14b826f86d43e0255e233c5dfb2c8b8418bb080d`: importa `LifecycleRegistry`; validação em andamento.
- #130 run `47028342107`, commit `cd162b9b1c472359c59eb371eb4f9ec393483042`: adiciona testes de layout ultrawide; validação em andamento.
- #131 run `47028383113`, commit `42f672ea0ff06b93fe0acec5387cbc3b6d25daca`: corrige texto/JSON do diagnóstico para diferenciar Presenter de Direct SDK; aguardando execução.


## Atualização posterior — 03/12/2026

- #129 `47028286193` falhou antes da compilação por HTTP 429 do Maven Central; registrado em `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-129.md`.
- #130 `47028342107` sucesso: testes ultrawide; artifact `15682428915`, SHA-256 `eaa8f98ba2777da5accad0e0bc68d1e989daf2b5a276925130a74f6f3d0c9f68`.
- #131 `47028383113` sucesso: diagnóstico diferencia Presenter e Direct SDK; artifact `15682346917`, SHA-256 `b3b0aaebf2e0d31d3a5ab1014c9b33b028ad54204481d8b80334bc9c801eaeac`.
- #132 run `47028835434`, commit `8e07b3e1235fd25ea4ab712a9c03ad0ec58bf030`: limita Gradle a dois workers para reduzir pressão/rate-limit; em andamento.
