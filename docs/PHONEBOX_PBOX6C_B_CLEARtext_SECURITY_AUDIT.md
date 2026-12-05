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


## Auditoria complementar — servidor Windows (somente leitura)

Arquivo inspecionado: src/Lyravoxen.Desktop/Services/RemoteControlServer.cs, incluindo Start, LocalUrls, HandleAsync e o JavaScript da página móvel.

### Achados confirmados
- O servidor abre TcpListener em IPAddress.Any, portanto escuta em todas as interfaces disponíveis, não somente loopback ou uma interface escolhida.
- LocalUrls anuncia endereços IPv4 com esquema http:// e a porta ativa (padrão 5280, com tentativa de até dez portas).
- O servidor implementa HTTP diretamente sobre NetworkStream; não há TLS neste caminho.
- A rota /api exige PIN, mas o lê da query string; o browser cliente chama /api?pin=...&c=...&a=....
- As rotas /audio e /qr.png também recebem PIN na query string.
- O PIN é armazenado no localStorage da página móvel.
- As páginas / e /pedido são servidas sem PIN. /pedido/enviar não exige PIN; aplica limite de seis envios por minuto por IP e passa payload e IP ao RequestHandler.
- O controle usa GET para comandos e argumentos, inclusive textos que podem ser longos. O parser do servidor aceita apenas GET e faz ParseQuery.
- O servidor possui timeout de 45 segundos para as rotas comuns e streaming separado para /audio.
- Não foi comprovada neste trecho autenticação de peer, criptografia de transporte, CSRF/origin binding ou isolamento de interface. Não assumir que a presença do PIN compensa a ausência de TLS.

### Consequências e compatibilidade
- Restringir somente o cliente Android não resolve a exposição: o servidor Windows continua oferecendo HTTP em todas as interfaces e os clientes web locais existentes dependem dessas rotas.
- Mudar /api para cabeçalho ou POST exige atualização coordenada do RemoteControlClient Android e do JavaScript embutido no servidor Windows; não fazer migração unilateral.
- /pedido e /pedido/enviar podem ser uma funcionalidade local deliberada de recebimento de pedidos, mas precisam ser consideradas no modelo de ameaça e na decisão de interface/consentimento.
- Não modificar o servidor Windows nesta etapa; a auditoria apenas leu o código para evitar quebrar o protocolo existente.

### Requisitos adicionais para a migração segura
1. Inventariar quem inicia RemoteControlServer e em quais estados de tela/sessão; confirmar se ele pode ficar ativo sem o usuário abrir o controle.
2. Definir binding configurável e explícito por interface, em vez de IPAddress.Any indiscriminado; preservar funcionalidade apenas quando o usuário optar por habilitar o controle.
3. Criar pareamento explícito e de uso único; PIN curto não pode ser o único fator de confiança nem permanecer em query string.
4. Projetar TLS com certificado/identidade estável ou chave efêmera pareada e fingerprint confirmada no Android e Windows. Considerar rotação/revogação e recuperação após reinstalação.
5. Separar endpoints públicos de pedidos locais das rotas de controle autenticadas; exigir decisão explícita sobre exposição e rate limiting dos pedidos.
6. Migrar em duas fases coordenadas: servidor Windows compatível com o protocolo novo e Android atualizado; só depois retirar protocolo legado e restringir cleartext.
7. Testar rede local com captura de tráfego, credenciais em logs, replay, origem não autorizada, desconexão, revogação e dispositivos Android antigos.
8. Manter a interface de controle Windows funcionando durante a transição, sem alterar a versão Windows nesta etapa sem aprovação específica.

## Estado da auditoria
A auditoria agora cobre o cliente Android e o servidor Windows de controle remoto. Ainda não é um inventário completo de toda a rede do produto (por exemplo, todos os serviços e endpoints auxiliares). PBOX-6C-B continua sendo bloqueio preventivo e documentação; nenhum listener PhoneBox foi criado.
