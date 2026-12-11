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

- Regra superior: desenvolver e executar testes funcionais exclusivamente em `feature/ai-sync-original-left` (Principal). Manter `feature/ai-sync-equipe-right` congelada até o encerramento integral do projeto. Não portar lote por lote nem duplicar build/suíte.
- Ao final, copiar a Principal para Equipe e mudar somente a posição da navegação lateral (botões, abas e ícones para o lado oposto). Na Equipe, fazer apenas revisão de diff/layout, compilação final e conferência dos artefatos; não repetir a suíte funcional da Principal.
- Não reintroduzir a versão/execução de IA offline retirada pelo usuário para economizar, nem baixar modelos/runtimes sem autorização expressa.
- Antes de cada lote, consultar `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/PRINCIPAL_FIRST_FINAL_EQUIPE_COPY_PROTOCOL.md`, os commits, runs, logs e artefatos. Reutilizar resultados verdes e ativos existentes; repetir testes somente por mudança real, regressão ou evidência insuficiente.
- Consultar `docs/REGISTRO_OPERACIONAL_PERMANENTE_AGENTES_E_TECNOLOGIAS_2026-12-11.md` e reutilizar agentes existentes quando ativos/autorizados. Não duplicar automações, não presumir execução contínua e não acionar serviços pagos sem aprovação.
- `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md` deve ser lido em conjunto com o protocolo Principal-first; em conflito, prevalece a cópia final da Equipe.
