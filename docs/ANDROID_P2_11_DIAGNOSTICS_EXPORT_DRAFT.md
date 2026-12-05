# P2-11 — Exportação local de diagnóstico técnico (rascunho)

Data: 05/12/2026  
Branch isolada: `draft/android-p2-11-diagnostics-export-2026-12-05`  
Base: `64a15e7f92cd110f42026ca83243f0ee9f902267`  
Último commit do rascunho: `c6dc1564af0d084ce544ec455d31d5d61f05bf83`

## Objetivo

Permitir que o usuário gere e salve, por escolha explícita via Android Storage Access Framework (SAF), um JSON técnico para suporte. Nenhum relatório é enviado automaticamente; o usuário escolhe o destino e controla o compartilhamento.

## Implementação preparada nesta branch

- `AndroidSupportDiagnostics`: agrega somente campos de allow-list a partir do diagnóstico de display/USB, `DevicePowerSnapshot`, `FrameHealthSnapshot` e histórico limitado de `ProcessExitDiagnostics`.
- `HelpScreen`: adiciona `CreateDocument("application/json")`, escreve via `ContentResolver.openOutputStream` em `Dispatchers.IO`, trata cancelamento e falha do provedor; mantém o botão existente de copiar relatório.
- `FrameHealthMonitor.snapshot()`: expõe snapshot em memória sem polling adicional; Activity guarda a última amostra quando sai de foreground.
- Testes unitários para exclusão de campos identificáveis e conteúdo de usuário; teste instrumentado para a redução do relatório real do dispositivo.

## Política de privacidade — allow-list

Permitidos: fabricante/marca/modelo, versão Android e SDK; USB Host e quantidade de periféricos; capacidades e métricas de display sem nomes; estado de bateria/economia/temperatura; contadores agregados de frames; no máximo 10 registros resumidos de encerramento de processo (tempo, razão, status, PSS/RSS e importância).

Proibidos: PIN, tokens, IP/endereço de rede, URL de Pedidos, conteúdo de pedidos, títulos/intérpretes/letras/cues, nomes de arquivos, URIs de áudio/arquivo, serial USB, nome bruto de dispositivo USB, nome de display, build ID, argumentos, descrição e traces de encerramento.

A implementação usa allow-list e não depende apenas de remoção de chaves proibidas. O relatório não inclui uploads, telemetria ou conexão externa.

## Testes e gates ainda pendentes

- Executar `:app:processDebugResources :app:compileDebugKotlin :app:testDebugUnitTest`.
- Executar `:app:connectedDebugAndroidTest` em API 35.
- Testar exportação SAF real: destino válido, provedor sem output stream, cancelamento, erro de escrita e arquivo JSON íntegro.
- Confirmar que cancelar a coroutine propaga `CancellationException`.
- Auditar que nenhum conteúdo sensível é exibido no novo arquivo.
- Gerar APK do mesmo SHA validado e verificar Manifest, tamanho, hash e ABIs.
- Revisar a experiência em Android 6+ e aparelhos de baixa memória.

## Status e contabilização

Este é um rascunho isolado para preparação enquanto a CI #446 e a validação API 36 #1 estão em execução na branch principal. Nenhuma alteração foi integrada à branch principal. Nenhum percentual foi creditado ou pré-registrado. O pacote só pode ser considerado concluído após revisão, testes integrais e APK do mesmo SHA. A sugestão permanece proposta técnica, não aprovação de escopo pelo usuário.

## Regra de fila

Não enviar código para `feature/android-foundation` enquanto qualquer CI Android dessa branch estiver ativa. Esta branch isolada pode receber preparação e revisão; sua integração só ocorre após as execuções atuais encerrarem e seus resultados serem auditados.


## Correções adicionais enfileiradas após revisão estática

- Captura de frames agora usa provider `FrameHealthMonitor.snapshot()` no instante do export, evitando snapshot salvo no último `onStop`: commit `b773b8d33c904ba8ed52c2717815eb5212f42c6f`.
- Escrita SAF extraída para `AndroidSupportDiagnosticsWriter`, sempre em `Dispatchers.IO`, com teste de UTF-8/fechamento, stream nulo, erro de provider e propagação de cancelamento: commit `c5513e52ba9cc78ee441b2b06965c35a724de192`.
- Esta branch continua isolada; PR #15 ainda executa CI sobre head anterior `b96fec81...`. Aguardar run #47536818016 terminar antes de atualizar o PR.

- Test instrumentado adicional: grava e relê JSON via URI real de `MediaStore.Downloads` usando `ContentResolver.openOutputStream` em API29+, verificando conteúdo integral; commit `2e6c79e0955dd183f40e7704e7d7d4d57b023903`.


## Reconciliação e evidências — atualização 05/12/2026

Esta seção substitui os status anteriores de “pendente”/“snapshot no onStop” acima.

### Correções finais preparadas
- HelpScreen recebe provider e consulta snapshot no instante do export; somente disponibiliza métricas se `FrameHealthMonitor.start(window)` confirmou monitorização ou `stop()` confirmou amostra. Quando indisponível, `frameHealth.available=false`; quando disponível, `source=main_activity_window`.
- Writer SAF em `AndroidSupportDiagnosticsWriter`: abre o destino e grava em `Dispatchers.IO`, fecha o stream, propaga IOException e CancellationException.
- Reason de encerramento é derivado do código numérico por tabela fixa; texto arbitrário de reasonLabel não é exportado.
- Manufacturer/brand/model/androidRelease e strings de display são limitados e passam por allow-list de caracteres, removendo Unicode invisível/bidi.
- Testes unitários cobrem campos proibidos, limites, motivo estável, Unicode invisível, UTF-8/close, stream nulo, falha do provider e cancelamento.
- Teste instrumentado grava e relê JSON integral via URI real de MediaStore Downloads/ContentResolver.

### Gates já aprovados
- CI #447 / run `47536818016` / SHA `b96fec81ca5e1fc5ccb7334ed1ce0dee72744f82`: 190 unitários +82 instrumentados API35 =272/272, zero falhas/erros/skipped. APK interno 17.748.436 bytes, SHA-256 `2e0322888662cf6b70ef417d9a361e1848ed1df438637e93a2c6511709243905`.
- CI #448 / run `47537861565` / SHA `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`: 194 unitários +83 instrumentados API35 =277/277, zero falhas/erros/skipped. Teste MediaStore/ContentResolver passou. APK interno 17.748.435 bytes, SHA-256 `87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6`; ABIs arm64-v8a, armeabi-v7a, x86, x86_64.
- Artifacts #448: APK `15939549853`, reports `15940047651`.

### Gate do hardening atual
- PR #15 head `f03651e30f27f1408bdae9ce6d61086df3ff497a`.
- CI #449 / run `47538735229` está validando esse head; última consulta: em execução após setup do SDK e início da compilação. Aguardar resultado e auditar XMLs/APK do mesmo SHA.

### Contabilização e limitações
- P2-11 continua sem peso pré-registrado e sem crédito. Não somar percentual por documentação, branch, PR ou CI até haver critério aprovado antes da aceitação e aprovação explícita do usuário.
- O teste MediaStore valida ContentResolver/openOutputStream e integridade do conteúdo; não substitui teste manual do seletor SAF com provedores OEM diferentes. Cancelamento do picker é tratado por callback nulo, mas a experiência com múltiplos providers ainda requer homologação manual.
- Não há telemetria/upload; o usuário escolhe o destino.
