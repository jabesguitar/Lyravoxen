# Continuidade Lyravoxen Android — etapa offline de Pedidos — 03/12/2026

HEAD no momento de criação deste registro: `be9139043e1b541f0a07c727efa93a5ad0bf941e`.

O Build #166 foi confirmado SUCCESS, com APK e reports publicados. A implementação de pedidos offline entrou depois disso e ainda requer CI no commit final; execuções #167–#169 estavam em andamento em commits intermediários. A validação final precisa ser pelo HEAD atualizado, não pelo sucesso #166.

Implementado no código:
- armazenamento privado de cópias offline em OfflineRequestStore;
- HTTPS-only para download direto de áudio, bloqueio de hosts YouTube/googlevideo, redirects limitados;
- limite de 100 MiB, .part temporário, SHA-256 e inspeção de assinatura MP3/WAV/M4A/OGG/FLAC/AAC;
- importação de áudio escolhido pela SAF;
- validade de 7/14/30 dias e metadados de expiração; purge apenas de cópias;
- integração inicial à aba Pedidos no telefone e Presentation, com Baixar offline, Importar MP3/WAV e pedido original preservado durante cópia/falha;
- testes puros da política de TTL, URLs, MIME e filename.

Riscos/limites:
- ainda não validado CI final/transferência em rede real;
- a limpeza está ligada ao ciclo de inicialização e precisa de agendamento periódico WorkManager ou chamada mais abrangente;
- biblioteca ainda precisa de uma tela dedicada, abrir/tocar arquivo com Media3, validade visível e remoção de cópia;
- arquivos app-private são apagados se o app for desinstalado;
- WorkManager periodic é inexato sob Doze (mínimo 15 min);
- a operação preexistente setnext pode remover pedido após retorno do PC; revisar ACK e respostas ambíguas sem modificar o caminho que já funciona sem testes;
- sem homologação física do desktop externo.

Commits da fatia: 32d7653, 3987558, b24509b, 46e1bef, b11d733, eac214a, be91390. Consultar a cadeia completa no GitHub.

Próximos passos:
1. Confirmar status do workflow no commit final e obter logs/artefatos.
2. Corrigir qualquer falha real da compilação/tests.
3. Acrescentar testes unitários/instrumentados do store.
4. Construir tela de biblioteca offline e integração com Media3.
5. WorkManager e cleanup por entrada.
6. Keystore, ACK seguro e fila/auto-advance.
7. Teste físico com dispositivo e monitor compatíveis.
