# Proposta P2-05B — backup portátil com mídia incorporada

**Estado:** proposta técnica registrada; aguarda aprovação explícita do usuário.  
**Peso proposto:** +2,50 pontos percentuais globais.  
**Crédito atual:** 0,00 p.p.  
**Dependência:** P2-05A (backup JSON com referências URI) concluído e validado.

## Objetivo

Complementar o backup JSON leve do P2-05A com um arquivo portátil que também carregue os bytes dos áudios locais. O P2-05A continua sendo um backup pequeno de metadados e referências URI; este pacote seria separado para migração entre aparelhos ou restauração quando as URIs antigas não forem acessíveis.

## Escopo proposto

- Arquivo ZIP versionado com manifesto, biblioteca JSON e arquivos de mídia.
- Manifesto associa cada URI de origem a um caminho interno, MIME type, tamanho e SHA-256.
- Deduplicação de mídia por hash para não armazenar duas vezes o mesmo áudio.
- Exportação por SAF e ContentResolver com streaming em blocos, sem carregar arquivos grandes inteiros na memória.
- Importação para diretório privado do app, com URIs locais novas e remapeamento dos SavedSong.audioUris.
- Validação de versão, IDs, tamanho, hash, quantidade de entradas e caminho seguro antes de alterar a biblioteca.
- Staging temporário e publicação atômica; falha ou cancelamento não pode deixar biblioteca parcialmente atualizada.
- Feedback de progresso, cancelamento, espaço insuficiente, URIs sem permissão e arquivos inválidos.

## Segurança e compatibilidade

- Rejeitar caminhos absolutos, segmentos '..', entradas duplicadas e arquivos fora do diretório esperado (zip-slip).
- Conferir hash e tamanho de cada mídia antes da publicação.
- Consultar espaço disponível antes da restauração e impor limites configuráveis compatíveis com aparelhos de entrada.
- Não usar APIs pagas, nuvem, serviços externos, root ou Shizuku.
- Preservar a única MediaSession/ExoPlayer Media3 existente.
- Não alterar o comportamento nem o formato URI-only do P2-05A.

## Testes de aceitação propostos

- Round-trip de biblioteca com uma e várias faixas, inclusive URI repetida/deduplicada.
- Metadados manuais, autor, intérprete, letras, cues, lead offset e pastas preservados.
- Hash errado, ZIP truncado, versão desconhecida, path traversal e IDs duplicados rejeitados sem mutação.
- URI de origem sem permissão reportada sem produzir backup parcial.
- Cancelamento durante exportação/importação sem deixar arquivos ou biblioteca em estado parcial.
- Restauração gera URIs locais reproduzíveis pelo Media3.
- Teste de espaço insuficiente e rollback de staging.

## Contabilidade

O peso de +2,50 p.p. é uma proposta para pacote funcional distinto do P2-05A; não altera o percentual global e não está aprovado até confirmação do usuário. Só poderá receber crédito após implementação, testes unitários/instrumentados integrais, APK e SHA-256 do mesmo commit. Se aprovado e validado, somado a P2-06 (+1,00) e P2-05A (+1,50), alcançaria +5,00 p.p. nesta conversa sem recontar P1-03/P1-04/P1-05 já aceitos.



## Fechamento CI #443 — 05/12/2026

- CI #443 / run 47533063797 / SHA ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab SUCCESS: 177 unitários + 76 instrumentados = 253/253, zero failures/errors/skipped.
- APK interno 17.732.048 bytes; SHA-256 27da09d6c30a7f0ed88edb824074cae27ad747df34cb500110cdfe7d97ba3fa9. APK artifact 15938154594; reports 15938955224.
- P2-05A +1,50 p.p. aprovado; P2-06 +1,00 p.p. aprovado. Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 para a meta mínima.
- P1-03/P1-04/P1-05 são históricos já creditados (#421/#435), não recontar.
- P2-05B continua proposta não aprovada, +2,50 p.p. propostos, 0,00 creditado. Só iniciar implementação após confirmação do usuário. Objetivo: ZIP portátil com manifesto, bytes de áudio, hash SHA-256, deduplicação, SAF, staging/rollback, validação zip-slip e remapeamento de URIs para armazenamento privado.
- Próximo comando: pedir confirmação para P2-05B; se autorizado, executar em dois lotes, sem APIs pagas/root/Shizuku, preservando Media3/MediaSession única, validar testes completos e APK do mesmo SHA.
