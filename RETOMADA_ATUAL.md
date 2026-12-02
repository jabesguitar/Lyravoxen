# RETOMADA PRIORITÁRIA — PRÉVIA FINAL DO CONTROLE REMOTO (01/12/2026)

**Status:** proposta visual refinada apresentada; aguardando aprovação final. Implementação ainda não iniciada.

- Repositório: `jabesguitar/Lyravoxen`.
- Branch: `feature/lyrics-structure-fast-sync`.
- Backup pré-layout: `backup/pre-remote-control-layout-2026-12-01-016f8dda`.
- Histórico específico: `docs/HISTORICO_CONTROLE_REMOTO_LAYOUT_2026-12-01.md`.
- Mockup final: `/mnt/data/a_high_detail_ui_mockup_two_modern_black_android.png`.

## Especificação consolidada
1. Cabeçalho só com “Lyravoxen”; retirar “CONTROLE REMOTO”; manter “REDE LOCAL”.
2. Quatro abas principais (Bíblia, Ao Vivo, Letras e Ajuda) numa única linha.
3. QR dos pedidos somente na aba Bíblia.
4. **Bíblia:** compactar um pouco; Versículo anterior/próximo na primeira linha; Capítulo anterior/próximo logo abaixo; preservar pesquisa, seletores, Projetar, Limpar telão e prévia.
5. **Ao Vivo:** área “No telão agora” maior; botões menores e mais próximos; manter navegação por frase, limpar telão, seek ±10 s, pausa/continuação e volume; funções secundárias em “Mais opções”.
6. **Letras:** subabas Preparar/Blocos/Sincronizar; os cartões mostram apenas número e letra, com paginação; manter sincronização e metadados internos intactos.
7. **Ajuda:** manter o conteúdo já aprovado; ajustar somente a localização das funções se necessário.

## Preservações obrigatórias
Não alterar semântica dos comandos remotos, player, áudio, volume, projeção, sincronização, Pedidos, fila, PIN, integração Holyrics ou contratos JSON/API. Não remover botões funcionais por suposição. Não mesclar em `main`.

## Próxima ação
Aguardar aprovação explícita deste mockup. Depois implementar exatamente o layout aprovado, registrar os commits, executar testes mobile/Worker/Help/C#/WPF, gerar novo Portable/instalador e solicitar teste manual no celular.

---
