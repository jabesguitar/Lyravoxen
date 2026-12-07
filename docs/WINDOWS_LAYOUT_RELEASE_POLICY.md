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
