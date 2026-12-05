# PBOX-6C-B — auditoria de cleartext e segurança do transporte

Data: 05/12/2026  
Base: PR46 PBOX-6C design / branch feature/android-phonebox-pbox6c-local-transport  
Estado: auditoria técnica; nenhum listener ou transporte de arquivos implementado.

## Resultado da auditoria

### 1. Manifest Android
Arquivo: android/app/src/main/AndroidManifest.xml

- A aplicação declara android:usesCleartextTraffic="true" no elemento application.
- A permissão INTERNET está habilitada.
- Não foi encontrado network_security_config.xml no caminho padrão consultado.
- Essa configuração permite tráfego HTTP em escopo amplo e não deve ser tratada como autorização de segurança para PhoneBox.

### 2. Serviço de pedidos Cloudflare
Arquivo: android/app/src/main/java/com/lyravoxen/android/data/CloudRequests.kt

- DEFAULT_BASE_URL usa https://lyravoxen-pedidos.ferkt319.workers.dev.
- normalizeBaseUrl rejeita qualquer esquema diferente de HTTPS.
- O cliente usa HttpURLConnection, mas somente depois da validação HTTPS.
- A normalização não autoriza HTTP em LAN.

### 3. Controle remoto do Windows
Arquivo: android/app/src/main/java/com/lyravoxen/android/data/RemoteControlClient.kt

- O cliente aceita baseAddress iniciando com http:// ou https://.
- O PIN é colocado no parâmetro de consulta pin da URL /api.
- A chamada usa GET e HttpURLConnection.
- Consequências: em HTTP, o PIN e os argumentos de comando podem trafegar sem criptografia; query strings podem aparecer em logs de servidor, proxy e diagnóstico. A proteção por PIN não equivale a confidencialidade ou autenticação mútua do transporte.
- O campo da interface oferece exemplo http://192.168.0.10:5280, portanto HTTP local é uma compatibilidade existente e não pode ser removida sem revisar o servidor Windows e o fluxo de pareamento.

### 4. YouTube
- Os URLs de embed e pesquisa construídos pela tela Próxima Música usam https://www.youtube.com.
- O player não baixa nem extrai áudio.

## Decisão de segurança

PBOX-6C-B fica bloqueado para implementação de listener/transferência até existir uma estratégia que não degrade a compatibilidade atual nem exponha PINs.

Não fazer:
- não abrir socket/listener com a configuração global de cleartext atual;
- não assumir que RFC1918, SSID ou estar no mesmo Wi-Fi autentica o peer;
- não enviar PIN/token em query string para um novo protocolo;
- não usar TLS com certificado autoassinado sem validação de identidade/fingerprint dos dois lados;
- não alterar usesCleartextTraffic para false sem testar o controle Windows e inventariar todos os endpoints HTTP;
- não migrar o protocolo Windows sem revisão do código servidor correspondente e testes de compatibilidade.

## Plano obrigatório antes do transporte

1. Localizar e auditar o endpoint /api no código Windows: validação do PIN, armazenamento, logs, CORS/origens, métodos aceitos e respostas.
2. Projetar pareamento explícito entre Android e Windows com segredo de uso único, expiração curta, revogação e confirmação de fingerprint.
3. Definir canal TLS com autenticação mútua ou alternativa criptográfica equivalente, sem confiar apenas em endereço IP/SSID.
4. Retirar credenciais da query string no protocolo revisado, usando cabeçalhos/canal autenticado; manter compatibilidade com clientes antigos somente durante migração controlada.
5. Auditar todos os usos de HTTP no Android antes de restringir cleartext globalmente; considerar Network Security Config com exceções mínimas e documentadas apenas se indispensáveis.
6. Revalidar o cliente Windows e o Android com testes de regressão e testes de rede.
7. Somente depois implementar PBOX-6C-C: consentimento por sessão, um peer, limites de tamanho, backpressure, staging privado, SHA-256, fsync e promoção atômica.
8. Restringir operações a cópias gerenciadas pelo app. Nunca apagar arquivos originais do usuário.

## Limites do que foi comprovado

Esta auditoria é baseada nos arquivos Android acima. O código servidor Windows ainda precisa ser inspecionado para confirmar como o PIN é validado e se há outros endpoints HTTP. Não afirmar que todo o tráfego do produto está auditado até essa inspeção terminar.

## Próximas tarefas

- [ ] Inspecionar o endpoint Windows /api e os mecanismos de PIN.
- [ ] Inventariar todas as URLs HTTP/HTTPS e chamadas de rede em Android e Windows.
- [ ] Desenhar protocolo de pareamento autenticado e compatível.
- [ ] Adicionar testes de regressão para cliente Android e servidor Windows.
- [ ] Só então remover ou restringir cleartext e liberar implementação de transporte.
