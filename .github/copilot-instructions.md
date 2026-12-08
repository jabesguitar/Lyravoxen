# Instruções para GitHub Copilot — Lyravoxen

**Antes de qualquer ação, leia integralmente [`AGENTS.md`](../AGENTS.md).** É a fonte normativa deste repositório.

Para tarefas de continuidade, leia também `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md`, `docs/HISTORICO_CADASTRO_LETRAS.md` e `docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md`. Não conclua nada por histórico resumido isolado.

Obrigatório:
- Registrar pedido, intenção e próxima etapa em Markdown no GitHub antes de alterar código.
- Atualizar memória, retomada e histórico a cada marco, sem apagar cronologia.
- O objetivo ativo é reconstruir do zero somente o Cadastro de Letras rejeitado pelo usuário.
- Preservar a aba Próxima Música e todas as demais áreas não autorizadas.
- Pesquisar FreeShow, OpenLP, ProPresenter, EasyWorship, WorshipTools Presenter, CCLI SongSelect, Letras.mus.br e Holyrics; verificar licenças e não copiar material proprietário.
- Refletir mudanças pertinentes na área Letras do controle remoto móvel e na Ajuda.
- Rodar build/testes relevantes, inspecionar logs e revisar diff antes de afirmar conclusão.
- Não mesclar em `main` sem autorização explícita.

- Em toda tarefa Windows, cumprir `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`: manter Principal/Original (lateral esquerda) e Equipe (lateral direita), portar mudanças funcionais para ambas e preservar rigorosamente cada geometria aprovada.
- O pacote de entrega Windows exige quatro artefatos verificados: Principal instalável + portable e Equipe instalável + portable. Nunca declarar entrega completa com apenas uma variante.
