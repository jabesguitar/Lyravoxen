# RETOMADA_ATUAL — Lyravoxen Android / Desktop DeX
Atualizado: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva Android: `feature/android-foundation`
HEAD confirmado durante esta atualização: `be9139043e1b541f0a07c727efa93a5ad0bf941e`
Branch default `main` não alterada. Nenhum merge feito. Projeto/Workflows Windows não alterados.

## Estado real de CI
- Build #165: SUCCESS — 38 testes JVM + 1 instrumentado (39/39).
- Build #166: SUCCESS — run `47145048035`, commit `2334ee1e7da3e4f5780af1ebc4a24c3e97b04d39`; APK e relatórios publicados. Digest APK artifact ZIP: `sha256:cfef0957941b2fe7621b8819c1ebc84223c9da2232b56989f57c1379cf4633e7`.
- Builds #167–#169 estão/estavam em execução em commits intermediários e sem artefatos na consulta.
- Build #170 foi disparado por hardening subsequente. **Consultar run/HEAD final; não assumir status**.
- Código da etapa offline evoluiu após as execuções #167–#169; exigir CI de um commit que contenha todo o estado final.
- Artefatos #165/#166 expiram em 17/12/2026.

## Implementado mais recentemente no código (ainda não homologado)
- `OfflineRequestStore.kt`: downloads de áudio HTTPS direto para diretório privado, limite 100 MiB, timeouts, máximo 5 redirects, SHA-256, arquivo temporário .part e rename após validação.
- Bloqueia YouTube/youtu.be/googlevideo, URLs com userinfo e HTTP sem TLS.
- Confere MIME/assinatura de MP3, WAV, M4A/MP4, OGG, FLAC, AAC; não aceita HTML como áudio pelo simples MIME genérico.
- Importação de arquivo local pelo Storage Access Framework; cópia final fica privada ao app.
- TTL permitido 7/14/30 dias, default 14; metadata savedAt/expiresAt e purge de cópias expiradas.
- `RequestsScreen`: controles TTL, Baixar offline e Importar MP3/WAV no shell telefone e Presentation; sucesso/falha preserva pedido original. Inbox só sai por ação explícita Descartar (com a regra preexistente de preparo remoto ainda requerendo revisão de ACK).
- Idempotência para cópia não vencida do mesmo requestId.
- Testes da política offline adicionados.

## Próxima ação obrigatória
1. Consultar HEAD da branch e Actions para localizar run referente a `be9139043e1b541f0a07c727efa93a5ad0bf941e` e confirmar conclusão.
2. Se falhar, obter logs do job, corrigir somente erros reais e registrar cada tentativa. Não deixar #167–#169 intermediários substituir validação do HEAD final.
3. Expandir testes de store (arquivo temporário, falha de stream, limite, MIME/assinatura, substituição, purge e metadados) e instrumentar armazenamento real.
4. Implementar painel de Biblioteca Offline: lista, tocar via Media3, validade restante, remover cópia, reassociar ao pedido.
5. Avaliar WorkManager compatível API23 para cleanup periódico; periodic work mínimo 15 min e não é pontual sob Doze. Limpar também ao iniciar/abrir Pedidos.
6. Revisar ACK/preparar próxima para impedir perda de pedidos em respostas ambíguas.
7. Portar token do serviço Pedidos para Android Keystore.
8. Continuar player local Media3, auto-advance e fila.
9. Prosseguir testes de foco/teclado/mouse/hot-plug e testes físicos por modelo/cabo/dock.

## Regras invioláveis
- Trabalhar apenas em `feature/android-foundation`.
- Não alterar `main`, não fazer merge, não modificar Windows/PC ou workflows Windows.
- minSdk 23 preservado; sem root, Shizuku ou API privilegiada como requisito.
- Não declarar teste físico a partir de emulador.
- Registrar o resultado real de CI e toda alteração/pendência em Markdown.
- DisplayLink Direct permanece dependente de autorização escrita de licença/redistribuição/custo.
- USB Host não prova DP Alt Mode/saída de vídeo.

## Documentos de continuidade
Leia antes de continuar:
- `RETOMADA_ATUAL.md`
- `MEMORIA_CONTINUA.md`
- `docs/ANDROID_PROJECT_CONTEXT.md`
- `docs/ANDROID_ARCHITECTURE.md`
- `docs/ANDROID_IMPLEMENTATION_LOG.md`
- `docs/ANDROID_BUILD_INDEX.md`
- `docs/ANDROID_FEATURE_PARITY.md`
- `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-165.md`
- `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-166.md`

## COMANDO PARA PRÓXIMA CONVERSA
```text
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX NO ESTADO REAL DO GITHUB. Repo jabesguitar/Lyravoxen, branch feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md e os registros BUILD-165/166. Consulte HEAD e GitHub Actions primeiro. HEAD documental desta retomada: be9139043e1b541f0a07c727efa93a5ad0bf941e, mas confirme o HEAD atual. Build #165 e #166 SUCCESS; #166 run 47145048035, artefato APK 15747560955, digest sha256:cfef0957941b2fe7621b8819c1ebc84223c9da2232b56989f57c1379cf4633e7. Implementada no código, pendente CI final: OfflineRequestStore privado, arquivos HTTPS de áudio direto, bloqueio YouTube/googlevideo/HTTP, limite 100MiB, magic-byte + SHA256, importação SAF, TTL 7/14/30 dias, botão baixar/importar na RequestsScreen em telefone e Presentation; nunca remover inbox durante cópia/falha. Próxima ação: localizar e validar run que contém o commit final be9139043e1b541f0a07c727efa93a5ad0bf941e; #167-#169 são execuções intermediárias. Corrigir com logs; depois ampliar testes de armazenamento e criar painel Biblioteca Offline/integração Media3. Prosseguir com Keystore para token, ACK seguro, fila/auto-advance, reconexão e UX teclado/mouse. NÃO alterar Windows/PC, main, workflows Windows, não fazer merge. Manter minSdk 23. Registrar todas as mudanças/testes/erros e CI nos Markdown. Diferenciar CI/emulador de homologação física. Não declarar HDMI/DP sem teste por modelo.
```
