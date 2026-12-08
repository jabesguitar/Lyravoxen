# Atualizar acervo — especificação técnica e de direitos

Data: 08/12/2026  
Branch de trabalho: `feature/ai-sync-original-left`

## Objetivo de produto

Exibir somente um botão principal: **Atualizar acervo**. A operação é manual, iniciada pelo usuário; não haverá atualização periódica automática dos hinários.

Ao clicar:
1. Consultar fontes locais autorizadas disponíveis (Holyrics e integração Louvor JA, conforme API/dados licenciados).
2. Comparar por identificador externo estável e, como fallback, identidade normalizada de título + autor/intérprete.
3. Calcular fingerprint SHA-256 do conteúdo textual e metadados de autoria/direitos.
4. Inserir itens novos; atualizar somente itens cujo fingerprint de origem mudou.
5. Nunca apagar fichas existentes, pastas, áudios, letras locais ou sincronizações.
6. Não substituir rascunhos do editor nem dados manuais mais recentes sem preservar uma cópia/estado anterior.
7. Exibir resumo final: inseridos, atualizados, iguais, ignorados por direitos/fonte indisponível e erros por fonte.

## Holyrics

A documentação oficial da API Server do Holyrics define:
- `GetSongs` (v2.21.0+): lista de músicas.
- `GetLyrics` / `GetSong` (v2.19.0+): ficha completa de uma música por ID.
- O objeto `Lyrics` possui `id`, `title`, `artist`, `author`, `copyright`, `slides[].text`, `slides[].slide_description`, `order`, e metadados de modificação em versões recentes.

Fonte: https://github.com/holyrics/API-Server

A implementação deve pedir permissão para `GetSongs` e `GetLyrics` separadamente e explicar ao usuário como habilitá-las no token local. Não deve assumir que as permissões atuais de projeção já incluem leitura do acervo.

## Louvor JA

Foi localizado um exportador comunitário que lê o arquivo local `C:\Program Files (x86)\Louvor JA\config\database.db` e consulta a tabela `MUSICAS` com `id`, `nome`, `album`, `url_instrumental`. Esse esquema não demonstra que o banco expõe as letras. O exportador gera VBS para abrir uma música pela API `/api/open-song`; isso é um comando de reprodução, não uma API documentada de leitura do texto.

Fonte de referência: https://github.com/corugo/LouvorJA-API-Exporter

Portanto, não afirmar que a integração Louvor JA importa letras até haver um endpoint oficial de leitura ou formato de exportação autorizado que contenha o texto. A descoberta da base local pode identificar a instalação e os metadados, mas não deve fabricar letras nem fazer engenharia reversa destrutiva no banco.

## Hinários e direitos

Nenhum dos cinco hinários tem, nesta auditoria, uma licença geral verificada que autorize coletar, empacotar e redistribuir o conjunto integral de letras dentro do Lyravoxen.

- Harpa Cristã: há afirmações de domínio público para letras tradicionais individuais. Porém, fontes públicas consultadas não autorizam scraping em massa; uma fonte consultada permite compartilhar letras individuais para uso não comercial e proíbe coleta automatizada massiva. Importar apenas textos cuja situação de domínio público e edição tenham sido verificadas individualmente, ou arquivos fornecidos pelo usuário com licença explícita.
- Cantor Cristão: há hinos antigos em domínio público, mas há traduções/adaptações protegidas. A elegibilidade deve ser por obra/versão, não pelo nome do hinário.
- Hinário para o Culto Cristão: novas letras/traduções e adaptações exigem autorização específica. Não importar lote integral sem licença.
- Novo Cântico: o site encontrado disponibiliza EPUB/PDF, mas não concede licença geral para reempacotar letras no aplicativo. Não fazer scraping nem copiar a coleção.
- Hinário Adventista: os termos da CPB reservam direitos sobre o conteúdo e restringem o compartilhamento da plataforma multimídia. Não importar/redistribuir a coleção sem autorização da CPB.

Referências:
- Lei 9.610/1998 — perguntas frequentes do Ministério da Cultura: https://www.gov.br/cultura/pt-br/assuntos/direitos-autorais/perguntas-frequentes/perguntas-frequentes
- Harpa Com Jesus — termos: https://harpacomjesus.com.br/legal/termos/
- BibleSlide — catálogo com verificação por hino: https://bibleslide.org/hymns/pt/
- Hinologia Cristã — observação sobre novas traduções do Hinário para o Culto Cristão: https://www.hinologia.org/hinarios-brasileiros-joaquim-junior/
- Novo Cântico — FAQ: https://novocantico.com.br/ajuda.html
- CPB — termos do Novo Hinário Adventista: https://novohinario.cpb.com.br/igreja/termo-de-uso.html

## Política obrigatória de importação de hinários

- Aceitar somente arquivos/datasets com licença explícita que permita uso no aplicativo, ou arquivos individuais cujo domínio público/autorizações tenham sido documentados.
- Guardar por item: hinário, número, título, autor, compositor, tradutor, fonte, URL, licença/declaração, data de verificação e fingerprint.
- Se a fonte não informar licença suficiente, marcar como **Pendente de autorização** e não copiar o texto para o acervo.
- Não tratar acesso gratuito, ausência de cobrança, projeto aberto ou repositório público como licença de redistribuição.
- Atualização dos hinários ocorre somente quando o botão for clicado.

## Segurança de dados e sincronização

- A importação é transacional: validar e preparar o lote antes de persistir.
- Nunca apagar itens ausentes na fonte (fontes podem estar temporariamente incompletas).
- Deduplicar primeiro por `SourceSystem + SourceItemId`; fallback por chave normalizada de título + autor/intérprete + hinário.
- Se fingerprint for igual, contar como “já em dia” e não gravar.
- Se mudou, atualizar somente campos pertencentes à origem; preservar IDs internos, pastas, referências a mídia, tempos manuais, histórico e dados de reprodução. Quando letra mudar e existirem tempos locais, preservar a versão anterior e sinalizar revisão de sincronização.
- Persistir via gravação temporária + backup + substituição atômica.
- Resultado deve ser claro: “X novas, Y atualizadas, Z sem alteração, W pendentes de autorização; nenhuma música removida”.

## Pendências técnicas

1. Implementar GetSongs/GetLyrics no cliente Holyrics e validar permissões.
2. Importar slides do Holyrics mantendo ordem, repetições, descrições, autoria e copyright.
3. Determinar formato/API de leitura de letras do Louvor JA; o exportador localizado só prova acesso à tabela de metadados e endpoint de abertura de música.
4. Definir contrato de fonte/licença por hinário antes de distribuir qualquer corpus.
5. Adicionar testes unitários de idempotência, atualização por fingerprint, não exclusão, preservação de tempos e rollback em falha.
6. Adicionar um único botão na barra principal e um resumo final da operação.

## Estado de implementação

Especificação e auditoria de fontes concluídas. Implementação de código ainda não validada; não declarar a funcionalidade pronta até CI Windows e testes específicos.
