> Protocolo obrigatório: leia `AGENTS.md`, `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md` antes de qualquer continuação.

# Histórico — Lyravoxen Equipe: navegação lateral à direita

## 02/12/2026 — Pré-registro

**Pedido aprovado pelo usuário:** criar uma versão separada chamada Lyravoxen Equipe, preservando integralmente a versão Principal. Na Equipe, mover a barra com as seis abas e o logotipo do lado esquerdo para o lado direito, mantendo as mesmas proporções e sem alterar funcionalidades.

**Decisão de arquitetura:** usar branch isolada `feature/equipe-layout-right-sidebar`, derivada de `feature/lyrics-structure-fast-sync`. A branch Principal não será modificada. Correções futuras deverão ser aplicadas às duas variantes, preservando a diferença de layout.

**Escopo permitido:** reposicionamento horizontal da barra lateral e logotipo; identificação separada dos artefatos da Equipe somente se não exigir alteração funcional. Não alterar dimensões, ordem, rótulos, estilos, navegação, handlers, áudio, player, sincronização, Bíblia, pedidos, biblioteca offline, controle remoto ou contratos.

**Arquivos previstos:** `src/Lyravoxen.Desktop/MainWindow.xaml`; `.github/workflows/windows-build.yml` e `installer/Lyravoxen.iss` apenas para nomear/produzir artefatos distintos, caso a inspeção confirme necessidade; este histórico, `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md`.

**Validação exigida:** revisão de diff para comprovar que somente a posição da barra foi alterada no XAML; testes da CI; build Windows e artefatos Equipe. O build não substitui teste visual manual no computador da equipe.

**Status:** pré-registro. Nenhum código alterado nesta etapa.
