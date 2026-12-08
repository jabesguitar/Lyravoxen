> Protocolo obrigatório: leia `AGENTS.md`, `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md` antes de qualquer continuação.

# Histórico — Lyravoxen Equipe: navegação lateral à direita

## 02/12/2026 — Pré-registro

**Pedido aprovado pelo usuário:** criar uma versão separada chamada Lyravoxen Equipe, preservando integralmente a versão Principal. Na Equipe, mover a barra com as seis abas e o logotipo do lado esquerdo para o lado direito, mantendo as mesmas proporções e sem alterar funcionalidades.

**Decisão de arquitetura:** usar branch isolada `feature/equipe-layout-right-sidebar`, derivada de `feature/lyrics-structure-fast-sync`. A branch Principal não será modificada. Correções futuras deverão ser aplicadas às duas variantes, preservando a diferença de layout.

**Escopo permitido:** reposicionamento horizontal da barra lateral e logotipo; identificação separada dos artefatos da Equipe somente se não exigir alteração funcional. Não alterar dimensões, ordem, rótulos, estilos, navegação, handlers, áudio, player, sincronização, Bíblia, pedidos, biblioteca offline, controle remoto ou contratos.

**Arquivos previstos:** `src/Lyravoxen.Desktop/MainWindow.xaml`; `.github/workflows/windows-build.yml` e `installer/Lyravoxen.iss` apenas para nomear/produzir artefatos distintos, caso a inspeção confirme necessidade; este histórico, `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md`.

**Validação exigida:** revisão de diff para comprovar que somente a posição da barra foi alterada no XAML; testes da CI; build Windows e artefatos Equipe. O build não substitui teste visual manual no computador da equipe.

**Status:** pré-registro. Nenhum código alterado nesta etapa.


## Implementação inicial — 02/12/2026

- Branch criada: `feature/equipe-layout-right-sidebar`, sem tocar na branch principal.
- `MainWindow.xaml`: coluna lateral de 150 px movida da coluna 0 para a coluna 1; área de trabalho movida da coluna 1 para a coluna 0; borda vertical reposicionada para a borda interna esquerda da sidebar. Os seis botões e o logotipo permaneceram no mesmo painel, sem alterar medidas, margens, ordem, rótulos ou handlers.
- `Lyravoxen.Desktop.csproj`: AssemblyName passou a `LyravoxenEquipe`; Product e Description identificam a variante. Namespace e referências de projeto preservados.
- `installer/Lyravoxen.iss`: AppId exclusivo, diretório de instalação separado, nome Equipe, atalhos e inicialização apontando para `LyravoxenEquipe.exe`.
- `.github/workflows/windows-build.yml`: branch Equipe incluída no gatilho e no job Windows; artefatos e caminho do ZIP portátil diferenciados.
- Revisão pontual corrigiu os atalhos e a execução do instalador para usar o novo nome do executável, e o caminho do ZIP para o mesmo nome gerado.
- Commits de implementação: `283d075`, `54b36fa`, `903fc67`, `812fb5c`, `44fdc0d`, `e3b8466` (além dos três commits de pré-registro).
- **Validação:** diff do XAML confirma somente três alterações de layout; o código de navegação/funcionalidades não foi tocado. Nenhuma execução de CI foi encontrada associada ao último commit na consulta inicial. Compilação e testes ainda não confirmados.
- **Próxima ação:** obter CI verde para esta branch e verificar artefatos; depois realizar inspeção visual no PC. A Principal continua intocada.
