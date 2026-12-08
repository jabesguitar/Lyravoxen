# CHECKPOINT DE CONTINUIDADE — 08/12/2026 — PBOX-6W + PARIDADE WINDOWS→DeX

## Estado confirmado diretamente no GitHub

- Repositório: https://github.com/jabesguitar/Lyravoxen
- PRs Android #138–#144 permanecem abertas, draft e sem merge; não alterar main nem Windows.
- PR #138 PBOX-6R, HEAD `924ec19e6c3929aaa4061a023cb0f98198b97db8`: CI #906 / run `47848018112` SUCCESS. A falha #902 citada em um checkpoint anterior foi superada por correções e validação posterior. #906 validou 356 unitários +125 instrumentados =481/481, APK e relatórios publicados. SHA do APK registrado no comando anterior: `7bac7d34de00ada2115c601a1e38b3b21d7c365425559edc3fb504deb3bc6430`.
- PR #139 PBOX-6S / CI #908 SUCCESS: 359 unitários +125 instrumentados =484/484; APK 18.027.907 bytes; SHA-256 `35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59`.
- PR #140 PBOX-6T / CI #909 SUCCESS: 366 +125 =491/491; APK 18.027.911 bytes; SHA-256 `e6724dc2c3be25cede329cfee56d7315303e53f3154ae199cbfaff0651e8bba1`.
- PR #141 PBOX-6U / CI #910 attempt 2 SUCCESS: 369 +125 =494/494; APK 18.027.910 bytes; SHA-256 `32e7c34736943d61dc7626c71b4d4cde7718120046e17621b3c68bacb3c9a464`.
- PR #143 PBOX-6V / CI #912 SUCCESS: 369 +126 =495/495; APK 18.027.909 bytes; SHA-256 `9f7ee88b6c6e8750227d86cc9384a1f8a073708f310e86707fffb860076db783`.
- PR #144 PBOX-6W / branch `feature/android-phonebox-pbox6w-active-staging-leases`, HEAD `6eb02fb7ed3b546a1f0800ecbd3eab3221f895f5`: CI #913 / run `47857030547` SUCCESS. XMLs auditados localmente: 496 unitários em 63 XMLs +126 instrumentados =622/622, zero failures/errors/skips. APK artifact `16077347082`, APK interno 18.027.903 bytes, SHA-256 `9184f811fd6a7010c416e8147dccc3e9e1104e2fda1f94bab93da4e6e8d83291`. Reports artifact `16078080985`; ZIP SHA-256 `82b31185eb9633d53fa300527ab0f088ba6b667fe50adfa97fc6f78900b14289`. APK ZIP SHA-256 `64752f64dbecf3f94d79e6fbd28969a11128398fbd2333a1ca8f53fa841e3eec`.
- #144 implementa registry de leases process-wide para staging privado PhoneBox: criação/registro, promoção/liberação, exclusão e sweep serializados; sweep ignora URI ativo de outra instância de painel. O processo não usa Activity separada em outro processo; se isso mudar, revisar para coordenação cross-process antes de permitir sweep.

## Próxima prioridade técnica — sincronização Windows → Android DeX

A auditoria da branch Windows `feature/ai-sync-equipe-right` identificou o commit `36ce1a22a0532e1944239c4afc31b1ba969c0edb` (08/12/2026): **J23 — match repeated lyrics by section occurrence and layer**. O Windows acrescentou `SectionId`, `OccurrenceId` e `Layer` a `WordCue`, e o comparador usa identidade completa + token normalizado para não cruzar refrões repetidos nem voz principal/backing. Se uma linha usar identidade, todos os cues precisam ter section_id, occurrence_id e layer. Sem identidade, preserva-se comparação legada por token. O comparador é diagnóstico, não alinha áudio nem aprova automaticamente sincronização.

O Android atual tem `LyricTimingPolicy.kt` para blocos, mas não contém `WordCue`, validador de timeline nem comparador equivalente. Portanto J23 é um gap real a portar, não algo já implementado. Próximo lote proposto: `SYNC-J23`, em branch Android separada baseada no HEAD validado #144; portar modelo/validador/comparador/indexador lexical de forma Kotlin, com testes para refrões repetidos, camadas vocais, dados incompletos, fallback legado, limites e revisão humana. Não alterar a versão Windows.

A auditoria do commit Windows também confirmou workflow Windows build #2998 / run `48089131301` SUCCESS na branch `feature/ai-sync-equipe-right`, SHA `36ce1a22...`. A branch `feature/ai-sync-original-left` tem SHA `dd2412780f4f813c9d511c7ce34844ceb496a000`. Continuar comparando as duas variantes e cada commit posterior ao marco de criação do DeX.

## Regra permanente Windows → DeX, solicitada pelo usuário

1. Toda mudança funcional, correção, recurso, fluxo, serviço, modelo, tecnologia ou melhoria que entrar na versão Windows depois da criação do DeX deve ser auditada e portada para Android DeX quando tecnicamente aplicável — inclusive mudanças que o usuário não repetir individualmente no chat.
2. Manter inventário por commit Windows: SHA, arquivos, comportamento, equivalente Android, lacuna, branch/PR Android, testes, CI, APK e homologação física.
3. O DeX mantém shell/layout Android próprio quando ele for melhor. Se reutilizar conceitos visuais ou fluxos do Windows, usar exclusivamente o **layout Windows novo**, nunca o layout antigo.
4. Preservar os dois layouts Windows novos (Principal/Original com navegação à esquerda e Equipe com navegação à direita) como fontes funcionais; não impor ao DeX geometria WPF. Adaptar ao shell DesktopWorkspace/DeX já preparado quando oferecer melhor UX, multi-display e desempenho.
5. O recurso chamado MyA pelo usuário também entra nessa regra de paridade; seu nome/contrato técnico deve ser localizado no commit Windows, sem presumir o significado.
6. Esta regra não autoriza alterações na versão Windows. A tarefa é portar para Android.

## Pesquisa tecnológica e engenharia reversa responsável

- Pesquisar repositórios open-source, documentação, issues, benchmarks e arquitetura pública no Brasil e internacionalmente antes de escolher tecnologias relevantes para DeX, multi-display, entrada, áudio, sincronização, reconhecimento local e PhoneBox.
- Fazer engenharia reversa somente sobre código/formatos/protocolos públicos e legalmente acessíveis; não copiar código proprietário, contornar proteções ou usar material sem licença compatível.
- Priorizar licença permissiva/compatível, execução local/gratuita, baixo consumo de RAM/CPU/bateria e compatibilidade Android API 23; não introduzir API paga, root ou Shizuku obrigatório.
- Não adotar GPL/AGPL ou dependência copyleft que imponha obrigações incompatíveis sem análise e aprovação explícita.
- Medir latência, memória, CPU, tamanho APK, estabilidade e comportamento em hardware modesto antes de promover uma tecnologia a produção.

## Regras operacionais permanentes

- Android: minSdk 23, targetSdk 35 (target superior apenas como experimento documentado); manter TLS 1.2/1.3, mTLS, pin SHA-256, AndroidKeyStore, consentimento explícito, SAF não destrutivo, integridade e recibo.
- Não alterar `main`; não fazer merge; manter PRs draft até autorização expressa; não tocar Windows durante trabalho Android.
- Não cancelar nem sobrescrever CI ativa; cada run valida somente o SHA exato.
- Não contar commits, documentação, testes repetidos ou CI verde isoladamente como pontos funcionais.
- Progresso funcional global permanece 62,25%, meta registrada 75,00%, gap 12,75 p.p.; DeX sem percentual oficial aprovado. Recalcular somente com pesos oficiais e gates.
- Homologação física em telefones, USB-C/HDMI/dock, mouse/teclado, Wi-Fi/Ethernet e OEM permanece separada da validação de emulador.

## Continuidade sem mensagem de retomada separada

Quando o usuário enviar somente a última compilação/log:
1. Identificar automaticamente repositório, PR, branch, SHA, run ID e workflow no GitHub.
2. Ler este checkpoint, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, fila, métrica, roadmap, build index, matriz Windows→DeX, plano de testes e comando de retomada.
3. Consultar HEAD e Actions atuais; não presumir que o número enviado ainda é o mais recente.
4. Distinguir código validado de commits documentais e de branches empilhadas.
5. Retomar do primeiro bloqueador real, sem pedir ao usuário para redigir outro comando ou repetir contexto.
6. Executar lotes independentes e o maior número de ações seguras possível enquanto houver capacidade; não cancelar builds ativos nem inventar progresso.
7. Antes do limite prático da conversa, atualizar os registros no GitHub e inserir o comando completo no próprio `RETOMADA_ATUAL.md` e `docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md`. Informar explicitamente quando o limite máximo desta conversa for alcançado.
8. O usuário só precisa enviar a última compilação; a contextualização e a retomada devem ser feitas a partir do GitHub.

## Próximas ações

1. Criar lote Android `SYNC-J23` empilhado sobre o HEAD validado #144, portando identidade de ocorrência/camada e comparação diagnóstica com testes.
2. Auditar e portar as demais mudanças Windows recentes das branches Principal e Equipe, incluindo MyA após localizar seu contrato.
3. Retomar os lotes DeX de entrada, hotplug, multi-display, shell e integração, preservando DesktopWorkspace.
4. Atualizar documentação e evidências após cada gate; não encerrar no primeiro CI verde.
5. Preparar uma única bateria final de homologação física, sem pedir instalações repetidas em cada lote.

**Estado do checkpoint:** documentação baseada em evidências verificadas; SYNC-J23 ainda não implementado nem aprovado por CI.



## Resultado terminal — SYNC-J23 / PR #145 / CI #914 — 08/12/2026

- Run #914 / ID `48094839798`: COMPLETED / SUCCESS; SHA `fe267a4cdce225dedf28fd2e61080be521e8a02f`.
- XMLs auditados diretamente do artifact `16185035298`: 64 XML unitários =379 testes; 1 XML instrumentado =126 testes; total 505/505, 0 failures, 0 errors, 0 skipped.
- APK artifact `16183114354`: ZIP 17.349.584 bytes; APK interno 18.060.679 bytes; SHA-256 APK `d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475`; SHA-256 ZIP `71946f52c61c24a2910e85c560c0f0c1791d9f67af4dc50df5c32332cfc79e8b`.
- Reports ZIP SHA-256 `ff6126cd146e7fa81c883ef25ea8403dde8acae0e3b31762fd0f4b4275bd52a0`.
- Este gate valida a fundação J23 e o APK, não a precisão de sincronização em áudio cantado nem a integração com engine real. Homologação acústica/física permanece pendente.

## Falha encontrada e correção rastreada — AI-02

- CI #916 / run `48096054810`, SHA `42f6a2e41a4724ee3e8dbcce5bdd5512c0567ab0`: FAILURE em 1 de 385 testes unitários. A compilação Kotlin passou; falhou `VocalAlignmentComparisonServiceTest.normalizesAccentedPortugueseAndRejectsMultipleWords` na asserção de token com separador de pontuação.
- Causa: normalização já preservava separadores como espaços para paridade com Windows, mas a validação ainda não rejeitava espaço gerado pela normalização.
- Correção enviada: exigir `token.contains(' ')` além de whitespace original; aplicada em PR #146 commit `769dbdc199489c1b448210261c673c4cdd587484` e repetida no ramo empilhado PR #147 commit `3381e6460bad1dd51f408434c7931068cb11ac46`.
- Runs #918 (PR #146, SHA #769dbd) e #919 (PR #147, SHA #3381e6) iniciados; aguardar resultados terminais. Não tratar #916 como aprovado nem esconder a falha.
- PR #145 permanece base validada; a correção de paridade de pontuação está no follow-up #146/#147. Não mesclar PR #145 isoladamente antes de resolver a pilha completa.

## Estado de pilha atual

- PR #145 SYNC-J23: CI #914 SUCCESS 505/505; APK auditado.
- PR #146 AI-02: branch `feature/android-ai-corpus-integrity-j21`, HEAD atualizado após correção #769dbd; run #918 em andamento.
- PR #147 AI-03: branch `feature/android-ai-runtime-safety-j19-j20`, HEAD #3381e6; run #919 em andamento.
- Runs antigos #915/#916/#917 validam SHAs anteriores; não usar como validação dos HEADs atuais.
