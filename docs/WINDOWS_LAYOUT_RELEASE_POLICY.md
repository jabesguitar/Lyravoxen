# Política obrigatória — versões Windows Principal e Equipe

> Antes de qualquer tarefa, leia `AGENTS.md`, `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md`. Esta política complementa as instruções normativas do repositório.

## Decisão aprovada pelo usuário

Toda alteração futura no Lyravoxen **Windows** deve preservar e manter duas versões oficiais, em paralelo:

1. **Principal / Original:** navegação e botões na lateral esquerda.
2. **Equipe:** navegação e botões na lateral direita.

“Principal” é o nome do produto/layout Original; **não significa a branch Git `main`**.

## Regra de implementação

- Uma correção, recurso, serviço, teste, configuração ou melhoria funcional aplicável ao produto Windows deve ser avaliada e integrada nas duas linhas oficiais: Principal e Equipe.
- Não entregar uma alteração funcional apenas em uma das versões, salvo impedimento técnico documentado ou autorização expressa do usuário.
- Manter os dois layouts aprovados. A integração funcional deve ocorrer sem redesenhar ou deslocar a interface.
- Preservar rigorosamente dimensões, alturas, larguras, margens, espaçamentos, proporções, alinhamentos, ordem, conteúdo e posicionamento dos controles de cada layout.
- Principal mantém a navegação à esquerda; Equipe mantém a navegação à direita. Não inverter nem uniformizar essas posições.
- Tratar cada XAML de layout como referência protegida. Não substituir o `MainWindow.xaml` de uma versão pelo da outra, nem copiar indiscriminadamente `MainWindow.xaml.cs` entre branches.
- Ao integrar código compartilhado, fazer portagem seletiva e revisar os diffs para garantir que nenhum dos dois layouts aprovados foi alterado visualmente.
- Se uma alteração exigir mudança visual ou estrutural, parar e pedir autorização antes de modificar o layout.
- Não misturar o trabalho Windows com Android, ArteMica, quizzes ou outros projetos.
- Não alterar a branch Git `main`, não fazer merge automático e não abrir/mesclar PR sem autorização explícita.

## Matriz obrigatória de entregáveis Windows

Cada ciclo de entrega deve gerar e verificar os quatro pacotes:

| Versão | Instalável | Portable |
|---|---|---|
| Principal / Original — lateral esquerda | `Lyravoxen-Principal-Installer-Windows-x64` | `Lyravoxen-Principal-Windows-x64-portable` |
| Equipe — lateral direita | `Lyravoxen-Equipe-Installer-Windows-x64` | `Lyravoxen-Equipe-Windows-x64-portable` |

Os nomes acima são os nomes-alvo padronizados dos artefatos. Se o workflow ainda publicar nomes diferentes, atualizar a configuração do workflow com escopo mínimo e verificar os nomes reais na execução; não declarar um pacote disponível antes de ele existir.

## CI, validação e publicação

1. Executar os testes e a compilação Windows nas duas branches/variantes.
2. Confirmar que os jobs necessários terminaram com sucesso para o SHA exato de cada variante.
3. Conferir os quatro artefatos na seção **Artifacts**, incluindo nome, tamanho, execução de origem e validade.
4. Verificar que instalável e portable correspondem à mesma revisão funcional de cada layout.
5. Revisar o diff dos arquivos de layout e confirmar que as geometrias aprovadas foram preservadas.
6. Registrar SHA, links das execuções, nomes/IDs dos artefatos, testes, falhas, pendências e próxima ação em `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md`.
7. Se uma variante falhar, não anunciar o conjunto como completo; corrigir e repetir a validação somente da variante afetada, sem perder a sincronização funcional.
8. Não inventar builds, hashes, percentuais, testes ou links. Teste manual no computador real continua separado da CI automatizada.

## Branches oficiais de trabalho nesta etapa

- Principal / Original: `feature/ai-sync-original-left`.
- Equipe: `feature/ai-sync-equipe-right`.

Essas branches preservam os respectivos XAMLs de referência. Antes de qualquer implementação futura, verificar se continuam apontando para os layouts aprovados e consultar os documentos de continuidade. Não presumir que branches antigas ou `main` sejam bases equivalentes.

## Checklist obrigatório antes de encerrar qualquer alteração Windows

- [ ] Alteração funcional portada para Principal e Equipe, ou impedimento/escopo unilateral explicado e aprovado.
- [ ] Layout Principal preservado: lateral esquerda e geometria original.
- [ ] Layout Equipe preservado: lateral direita e geometria aprovada.
- [ ] Nenhuma alteração visual não autorizada em dimensões, margens, espaçamentos ou posições.
- [ ] Testes e build Windows verificados para ambas as variantes.
- [ ] Instalador Principal gerado e verificado.
- [ ] Portable Principal gerado e verificado.
- [ ] Instalador Equipe gerado e verificado.
- [ ] Portable Equipe gerado e verificado.
- [ ] Documentação de continuidade atualizada com evidências reais.
- [ ] Nenhum merge em `main` sem autorização explícita.

**Regra final:** o padrão de entrega do Lyravoxen Windows passa a ser sempre o par Principal + Equipe, cada um com instalador + portable. Uma entrega com apenas uma versão ou apenas um formato é parcial e deve ser identificada como tal.


## Regra absoluta de preservação do layout novo (07/12/2026)

1. O layout novo aprovado de cada variante é a única base de interface autorizada. Principal = feature/ai-sync-original-left; Equipe = feature/ai-sync-equipe-right.
2. Nenhuma alteração de layout é permitida sem solicitação explícita do usuário para mudança, renovação ou criação de layout. A integração de recursos não é autorização para redesenhar, substituir, restaurar ou alterar a geometria.
3. É proibido usar XAML ou painel antigo como base. Reutilizar o motor IA existente (serviços, modelos, processamento e contratos) e adaptar somente a camada de integração para os controles atuais.
4. Não recriar a IA nem recomeçar etapas concluídas. Mapear dependências, separar código funcional de UI obsoleta e portar seletivamente.
5. Integrar IA também ao controle remoto atual, preservando layout, navegação, comandos e áreas existentes. Não restaurar arquivos remotos antigos do branch IA.
6. Remover painel/arquivos antigos apenas após análise de referências e dependências. A remoção da UI obsoleta não pode apagar serviços/modelos úteis.
7. Dependências, preparação e inicialização devem ser incorporadas ao instalador/aplicativo. O usuário não deve depender de PowerShell ou configuração manual.
8. Registrar esta regra nos documentos RETOMADA_ATUAL.md e MEMORIA_CONTINUA.md e obedecê-la em todas as conversas/commits futuros.


## Portagem seletiva IA 14A.1 — 09/12/2026

A portagem da verificação WhisperX para `feature/ai-sync-original-left` não altera layout Principal, XAML, navegação ou controles. Não portar arquivos visuais da Equipe. Validar esta branch com CI própria após a portagem; nenhuma aprovação de sincronismo acústico é inferida.


## 09/12/2026 — Fechamento da portagem Principal 14A.1 / CI #3266

- Branch `feature/ai-sync-original-left`; commit funcional `26c5f40486eb90251022345221b7ee42c88cd635`; CI #3266 / run 48240268699 COMPLETED / SUCCESS (cloud-worker-tests SUCCESS; Windows build SUCCESS).
- Artefatos Principal publicados e verificados: Windows x64 ID 16254103122, 88,188,542 bytes, SHA-256 `4937688547c57d95f8cfda642c5b8072556671f73b67dff3be9ccd07015094cd`; portable ID 16254113202, 88,186,433 bytes, SHA-256 `d660341837bbfa987d45f6c7541bdf0b00b00ff87c8be557e32d7518b60efb22`; installer ID 16254547587, 62,670,844 bytes, SHA-256 `9bff42df852f584d921c772477c6023ec9af27ff295149c6dd38fc5efff020f0`.
- Portagem seletiva 14A.1 Equipe→Principal validada. Diff do commit de código contém somente: novo `WhisperXRuntimeAttestationValidator.cs`, inclusão no csproj de testes, testes C#/Python e atualização de `verify_model.py`/PowerShell. Nenhum XAML/layout/asset visual foi alterado; Principal permanece à esquerda.
- Logs Windows e Cloud confirmam os quatro testes 14A.1: manifesto válido, pesos alterados, worker alterado e diretório vazio. Os testes não executam alinhamento de áudio cantado.
- Avisos não bloqueantes: CS8604 em `ProjectionWindow.xaml.cs:113,120,146`; CS8602 em `MainWindow.AiSyncProfiles.cs:154` e `MainWindow.xaml.cs:1186,1516,1531,1539,1798,1833`; CS4014 em `MainWindow.HolyricsWordSlides.cs:90,125` e `MainWindow.xaml.cs:2965,3262,4701`; CS8629 em `MainWindow.LyricsEditor.cs:985`; CS8604 em `LyricEngineShadowComparisonService.cs:72`; CA2014 em `WaveAudioMetadataReader.cs:49,62`; Node punycode/url.parse e Node 20 deprecation; Inno Architecture `x64` deprecation. Nenhum erro fatal.
- N7 permanece shadow-only com adapters de teste; D1 usa WAV/stems sintéticos; N6 continua bloqueando promoção sem trust provider confiável. A CI não contém gravação PT-BR autorizada nem comparação vocal→instrumental real.
- A aceitação real anterior continua pendente (issue #159 e failure register). Não considerar o sucesso de build como resolução das três tentativas frustradas. Nenhuma porcentagem declarada.
- Próxima ação técnica: 14A.2 — trust provider independente, licença/proveniência e benchmark/holdout; depois adapter acústico real. 14B — mapa de subsequência de alta resolução vocal→instrumental. 14C — inspeção visual/manual Principal/Equipe. 14D — matriz física. 14E — gravações autorizadas e anotações independentes.

 
## 10/12/2026 — portagem de testes diagnósticos para Principal

A portagem Equipe→Principal de 14.3A–14.3C e dos harnesses FlaUI/Playwright é exclusivamente de serviços de diagnóstico, testes e workflow. Não copiar nem alterar XAML, geometria, navegação esquerda, player, projeção ou outras áreas. Principal permanece em `feature/ai-sync-original-left`; Equipe permanece em `feature/ai-sync-equipe-right`. Validar ambos os workflows e os artefatos próprios antes de declarar paridade. Toda função de operador aplicável ao celular deve permanecer acessível no Controle Remoto, com Ajuda/tutoriais atualizados.


## REGRA SUPERIOR APROVADA PELO USUÁRIO — CÓPIA FINAL, NÃO PARALELISMO (11/12/2026)

Esta seção substitui a regra anterior de implementar/testar em paralelo nas duas variantes e os checklists de paridade por lote. O usuário confirmou que a Equipe foi originalmente criada como cópia da Principal, mudando somente os botões da navegação lateral de um lado para o outro, procedimento já realizado e compilado anteriormente.

1. Desenvolver e validar exclusivamente na Principal (feature/ai-sync-original-left).
2. Congelar a Equipe (feature/ai-sync-equipe-right) até o encerramento de todos os lotes e testes da Principal.
3. No fechamento, copiar a Principal completa para a Equipe e alterar exclusivamente a lateral: posição dos botões, abas e ícones passa para o lado oposto. Todo o resto deve permanecer funcional e visualmente equivalente.
4. Não portar lote por lote, não executar duas CIs funcionais, não repetir a suíte Principal na Equipe.
5. Na Equipe, após a cópia final, realizar somente revisão de diff/layout, compilação final e verificação dos artefatos de entrega.
6. Esta regra tem precedência sobre qualquer instrução anterior deste arquivo que exija duas implementações, duas suítes ou quatro artefatos a cada ciclo intermediário.
7. Não alterar main, não fazer merge e não tocar Android/APK/DeX.

Detalhes e checklist: docs/PRINCIPAL_FIRST_FINAL_EQUIPE_COPY_PROTOCOL.md.
