# RETOMADA ATUAL — Lyravoxen: projeção automática e identificação de Pedidos (30/11/2026)

## Objetivo ativo
Fazer qualquer vídeo tocar com a sincronização já salva, sem exigir preparação prévia pela aba Pedidos/Próxima música, e separar título/intérprete do remetente em Pedidos.

**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Commit funcional validado:** `295605fa6cc5c395b272c336c4201017be7e1185`  
**Backup prévio:** `backup/pre-auto-sync-requests-metadata-2026-11-30-3a41b18`  
**Histórico detalhado:** [docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md](docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md)

## Mudanças funcionais concluídas
- Carregamento direto procura metadados do vídeo mesmo sem preparação prévia.
- Procura uma única ficha com cues temporizados na Biblioteca ou arquivo permanente.
- Usa snapshot apenas na reprodução atual; a ficha salva original não é alterada.
- Correspondência ambígua ou metadados não confiáveis não forçam letra.
- Pedidos separa intérprete (`Artist`) do grupo/remetente (`Group`) e preserva título original em `SubmittedName`.
- Campos editados manualmente não são sobrescritos pela identificação automática.
- Cartão separa INTÉRPRETE e PEDIDO POR; botões têm contraste reforçado nos estados hover/pressionado/foco/desabilitado.

## CI #1333 — SUCCESS
- [Execução Windows build #1333](https://github.com/jabesguitar/Lyravoxen/actions/runs/46481720581) — ambos os jobs SUCCESS.
- Portable: [ID 15408916136](https://github.com/jabesguitar/Lyravoxen/actions/runs/46481720581/artifacts/15408916136).
- Windows x64: [ID 15408826281](https://github.com/jabesguitar/Lyravoxen/actions/runs/46481720581/artifacts/15408826281).
- Instalador: [ID 15407986384](https://github.com/jabesguitar/Lyravoxen/actions/runs/46481720581/artifacts/15407986384).

## Refinamento pendente na CI #1334
- Normalização cobre “tom alto/alto(a)” e “tom baixo/baixo(a)”.
- Lista de intérpretes conhecidos é copiada para array antes do await de metadados.
- Cartão mostra “TÍTULO INFORMADO” quando o original difere do identificado.
- Timeline tests cobrem “tom alto” e “um tom acima”.

## Validação física ainda necessária
- [ ] Iniciar diretamente uma música com sincronização salva sem preparar em Pedidos e conferir projeção automática.
- [ ] Testar gravação diferente da mesma música com ficha salva única.
- [ ] Testar caso ambíguo: nenhuma letra incorreta deve ser projetada.
- [ ] Pedidos: conferir título, intérprete, pedido por e título original enviado.
- [ ] Verificar rótulos dos botões pressionados/desabilitados.
- [ ] Testar integração física com Holyrics/projetor.

CI não substitui teste físico. Não mesclar em `main` antes desses testes.

## Próxima ação
Validar a execução #1334 após corrigir este marcador, obter os artefatos mais recentes e testar no Windows a reprodução direta com sincronização salva, os metadados de Pedidos e a projeção real/Holyrics.
