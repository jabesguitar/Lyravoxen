# Comando de retomada — Lyravoxen Android

Copie o texto abaixo para iniciar a próxima conversa:

---

Continue o projeto **Lyravoxen Android** no repositório https://github.com/jabesguitar/Lyravoxen, branch `feature/android-foundation`.

**Atue com máxima capacidade de análise, engenharia, pesquisa e execução. Acelere o desenvolvimento sem sacrificar qualidade.** Não fique apenas em planos: leia os arquivos atuais, investigue, implemente, teste, corrija, execute novamente a CI e registre resultados reais. Use o máximo útil da conversa e, ao se aproximar do limite, prepare um checkpoint completo e o próximo comando de retomada.

## Regras obrigatórias
1. Antes de qualquer alteração, confira o HEAD atual da branch e leia:
   - `RETOMADA_ATUAL.md`
   - `MEMORIA_CONTINUA.md`
   - `docs/CONTINUITY_AND_QUALITY_PROTOCOL.md`
   - `docs/ANDROID_ACCELERATED_DELIVERY.md`
   - `docs/ANDROID_COMPLETION_ROADMAP.md`
   - `docs/ANDROID_BUILD_INDEX.md`
   - `docs/ANDROID_FEATURE_PARITY.md`
   - `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`
   - `docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md`
   - `docs/ANDROID_EXTERNAL_DESKTOP_UI_MIGRATION.md`
   - `docs/ANDROID_ARCHITECTURE_OPEN_SOURCE_RESEARCH_2026-12-04.md`
2. Trabalhe exclusivamente em `feature/android-foundation`. Não alterar `main`, não fazer merge e não misturar a versão Windows.
3. Não adicionar API paga, telemetria externa, SDK proprietário ou custo sem autorização explícita. Não reduzir testes, não ignorar falhas e não declarar sucesso sem evidência.
4. Preserve minSdk 23 e compatibilidade com aparelhos modestos. Uma única `LocalAudioService` / MediaSession / ExoPlayer. A UI externa usa MediaController; nunca criar player separado.
5. Use Android nativo/AndroidX e projetos open source de referência. Audite licença, manutenção, API mínima, ABI, tamanho, consumo e segurança antes de adotar qualquer dependência.
6. Separe fatos implementados, propostas, testes pendentes e decisões que exigem aprovação do usuário.
7. Depois de cada lote de código, aguarde a CI completa antes de outro lote, para evitar cancelar execuções.
8. Atualize os registros GitHub com commits, SHA, logs, testes, artefatos, erros, soluções, progresso e pendências. Nunca diga que salvou algo sem efetivamente gravar no GitHub.
9. Mostre progresso global e por fase em percentuais e gráficos. Não invente percentuais. O último valor global validado registrado é 42%; a meta de curto prazo do usuário é ultrapassar 65% com trabalho real.
10. Ao final, entregue um comando completo para a conversa seguinte.

## Ponto de partida registrado em 04/12/2026
- Últimas builds aprovadas: #316 (95/95) e #317 (98/98). #317 run `47258413538`, SHA `1a0bbde1b3283f79baa43b5cfe5fa98390044396`.
- Resultado #316: 71 testes unitários + 24 instrumentados = 95/95 aprovados; APK debug gerado; artefatos expiram em 18/12/2026.
- APK extraído SHA-256: `3924c41bbea395f061da12e0737cce46cb46c0c77db8f691f3b766dff733c6f2`.
- Último lote de código validado: `1a0bbde1b3283f79baa43b5cfe5fa98390044396`.
- Build #317: run `47258413538`, SUCCESS; 74 unitários + 24 instrumentados = 98/98. APK debug extraído SHA-256 `e899b3ffbf6c6c049fda5c1a9b9ab07493c5dc5e19488980ebc4e1d894a62d5a`.
- Próximo código commit: `50e6576862e9e108e7f23b4267718ffef8d6ea27`.
- Build #318: run `47259530600`, em andamento; DevicePowerRepository e PowerMonitorLeaseCounter compartilham um único monitor entre MainActivity, ExternalDesktopActivity e LocalAudioService durante playback.
- HEAD documental nesta atualização: verificar a branch antes de editar; não assumir que este SHA permanece atual.

## Próximas ações técnicas
1. Consultar build #317 até conclusão; baixar artefatos e extrair XMLs; registrar contagens e hashes.
2. Se #317 falhar, diagnosticar a causa exata e corrigir sem remover testes.
3. Próximo lote P0: consolidar `DesktopRepository` / `DesktopUiState` process-scoped, reducer central e updates por domínio, impedindo sobrescrita de snapshots obsoletos entre MainActivity e ExternalDesktopActivity.
4. Adicionar testes de concorrência entre áudio, letra e workspace; usar coleta lifecycle-aware e manter a fonte de estado disponível mesmo quando MainActivity estiver STOPPED.
5. Criar `DevicePowerRepository` process-scoped com um único AndroidPowerMonitor, StateFlow e leases/ref-count para MainActivity, ExternalDesktopActivity, Presentation e LocalAudioService durante playback; não duplicar listeners e não interromper áudio.
6. Aplicar política térmica/energia a tarefas não essenciais, sem atrasar playback, comandos ao vivo ou ACK de segurança.
7. Migrar por fluxos verticais: Letras/workspace, Bíblia, Pedidos, Offline, Próxima e controle remoto.
8. Executar Macrobenchmark/Baseline Profile apenas depois de adicionar módulo e jornadas estáveis; usar JankStats/Perfetto e homologar em aparelhos físicos.
9. Manter matriz de hardware: Moto G7 Play, Moto G9 Play, Moto G32, Redmi Note 13 e Samsung antigo a identificar. Confirmar ABI, USB Host e DP Alt Mode por modelo exato.
10. DisplayLink Direct v2.0.0 é proprietário/fechado e ARM64-only; não integrar sem licença/custo confirmados por escrito. Presentation/Activity em display Android real é rota primária; receptor Web local é alternativa de rede.

## Pesquisa e comandos
Use os repositórios e fontes registrados em `docs/ANDROID_ARCHITECTURE_OPEN_SOURCE_RESEARCH_2026-12-04.md`, incluindo Android performance samples, adaptive-apps-samples, AOSP multi-display, AndroidX Media3, ScreenMaster e Digi Secondary Display. Consulte também os comandos GitHub CLI, Gradle, adb, Perfetto, dumpsys e diagnósticos de ABI/USB documentados nesse arquivo.

**Continue imediatamente a partir do status real da build #317; não reinicie etapas concluídas e não encerre apenas com recomendações.**


## Atualização de continuidade — Build #318

Última build aprovada: #318, run `47259530600`, SHA `50e6576862e9e108e7f23b4267718ffef8d6ea27`; 78 unitários + 24 instrumentados = 102/102. APK extraído SHA256 `14ba772ee84ea9c2006a04fb352557638a9a23d6dab2ee6a6d93eca4ca469a5f`. Próximo lote: hardening transacional de AndroidPowerMonitor.start() com rollback/retry; depois DesktopRepository/DesktopUiState e updates por domínio.


## Atualização — lote #319

Último commit de código `1dc91b409f69e9cc308e509fb30edd4d4191cd48`; run `47260568004` em andamento. Contém start transacional de AndroidPowerMonitor, rollback de listeners/receiver, teste instrumentado de retry real e teste unitário de retry do lease manager. Consultar resultado antes de avançar.


## Atualização — Build #319

Última build aprovada: #319, run `47260568004`, SHA `1dc91b409f69e9cc308e509fb30edd4d4191cd48`; 79 unitários + 25 instrumentados = 104/104. APK extraído SHA256 `dedd4d277b73ce33885ba86f210554f52e1073e0dfcd3e4ecc1bc518cb35ee91`. Próximo lote: DesktopRepository/DesktopUiState process-scoped, patches por domínio e proteção contra snapshots obsoletos; teste simultâneo de áudio, letra e workspace.
