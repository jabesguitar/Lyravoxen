# Continuidade — Build #151 — Aba Pedidos Android

Data: 03/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47133449337
Commit: ea7a706011130cc00ca7a6f300a737ca39ba62e0
Branch: feature/android-foundation

## Implementado
- Nova aba Pedidos no shell Compose e na Presentation externa.
- Configuração do endereço Worker e token, sincronização automática, teste de conexão e atualização manual.
- Lista local persistente e ações abrir, copiar, descartar, preparar próxima e adicionar à fila remota.
- Atalhos F6/Ctrl+6 para a nova aba.

## Validação
- Kotlin compilou; JUnit concluiu 36 testes, 2 falhas em CloudRequestsTest (mesmas falhas de #150).
- Relatório artifact 15739555901.
- Não houve APK nem teste instrumentado aprovado porque o workflow parou na falha JUnit.

## Pendências
- Corrigir testes #LYRA/JSON e URL inválida.
- Integrar download offline com biblioteca e expiração 7/14/30 dias.
- Importar conversas WhatsApp, formulário LAN e QR.
