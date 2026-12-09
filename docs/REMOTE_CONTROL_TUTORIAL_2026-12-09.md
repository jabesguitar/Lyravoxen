# Tutorial do Controle Remoto — Lyravoxen

Atualizado em 09/12/2026. Este documento é o roteiro de uso e validação do Controle Remoto. A Ajuda dentro do aplicativo também deve permanecer sincronizada com este conteúdo.

## 1. Preparar a conexão
1. Abra o Lyravoxen no computador Windows.
2. Abra o painel Controle Remoto e aguarde o servidor local iniciar.
3. Use o QR code ou o endereço IP local e a porta exibidos pelo aplicativo.
4. Conecte o celular à mesma rede Wi-Fi do computador.
5. Abra o endereço no navegador do celular e informe o PIN exibido no computador.
6. Se não conectar, confirme Wi-Fi, IP/porta, PIN e se o firewall do Windows permite a conexão na rede privada. Não exponha a porta do controle remoto à internet pública.

## 2. Abas do celular
- **Bíblia**: localizar referência e projetar somente após confirmar a ação.
- **Ao vivo**: acompanhar o telão, controlar a próxima música, pedidos, fila e comandos de reprodução suportados.
- **Letras**: revisar letra, blocos e sincronização conforme os comandos disponibilizados pelo desktop.
- **Sincronização**: consultar o estado do motor musical executado no PC. Não é uma segunda IA no celular e não abre a IA geral.
- **Ajuda**: consultar este fluxo e os comandos disponíveis.

## 3. Sincronização musical
O PC é a autoridade de processamento. O celular consulta o mesmo snapshot de sessão e revisão do motor desktop:
- sessão/faixa e revisão;
- etapa atual (identificação, letra, referência vocal, alinhamento, validação acústica e fila de projeção);
- progresso ponderado real;
- estado Ready, NeedsReview, Failed ou Cancelled;
- permissão explícita para projeção.

O painel remoto não deve calcular outro percentual. Não deve mostrar 100% antes da conclusão de todas as etapas. Somente Ready, 100% e CanProject=true podem liberar projeção. NeedsReview, falha, cancelamento ou ausência de sessão bloqueiam projeção automática. A reprodução no PC não pode depender do celular nem da rede remota.

**Estado de implementação:** o painel de status remoto e o contrato de snapshot foram adicionados no Lote 10A. A conexão do produtor real do motor/orquestrador com PublishRemoteAiSyncStatus ainda depende da integração do motor. Enquanto não estiver conectado, o painel informa que aguarda o motor desktop; isso não é prova de sincronização ativa. O usuário ainda não realizou o primeiro teste funcional do controle remoto.

## 4. Outros controles e segurança
- PIN é exigido para acessar comandos locais.
- Pedidos têm limite de envio por aparelho e podem ser bloqueados no desktop.
- Download offline remoto aceita validade suportada e apresenta retorno no cartão do pedido.
- Não compartilhe PIN ou endereço de rede com pessoas não autorizadas.
- O remoto não deve ignorar gates de direitos, identidade, confiança ou validação acústica.

## 5. Diagnóstico
- **Página não abre**: confira se o Lyravoxen está aberto, mesma rede Wi-Fi, IP e porta atuais.
- **PIN recusado**: confira o PIN exibido no computador; não reutilize PIN antigo depois de renová-lo.
- **Sem atualização**: toque em Atualizar estado; se não houver sessão, o painel deve indicar que aguarda o motor.
- **Celular desconectou**: reconecte à rede e atualize a página; o playback no PC deve continuar independente.
- **Estado NeedsReview**: revise a letra, gravação e correspondência no PC. Não force projeção automática.
- **Estado Failed/Cancelled**: veja o log no PC, corrija o problema e execute novamente.

## 6. Teste de aceite real
1. Confirmar primeiro a função no Windows/PC.
2. Gerar artefato Windows com a versão remota correspondente.
3. Conectar celular e PC à mesma rede privada.
4. Acessar com PIN e validar as cinco abas.
5. Iniciar uma preparação musical no PC e comparar o status do celular com o status desktop para a mesma sessão/revisão.
6. Confirmar que estados parciais não projetam; NeedsReview, Failed e Cancelled não projetam; somente Ready validado libera cues.
7. Testar perda e retorno de Wi-Fi sem interromper o playback no PC.
8. Registrar modelo do aparelho, navegador, versão do app, resultado, falhas e evidência.

CI verde e teste desktop não substituem este teste real no celular.
