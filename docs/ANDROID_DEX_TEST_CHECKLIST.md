# Lyravoxen Android/DeX — teste integrado único

Este roteiro foi preparado para uma única sessão de validação depois de montar o conjunto DeX, dock/HDMI, teclado e mouse. Não é necessário interromper a preparação para enviar testes parciais. Marque os itens durante uma sessão e envie todas as observações no final.

## Antes de conectar o DeX
- [ ] Baixar o artefato APK debug do Actions e extrair `app-debug.apk`.
- [ ] Instalar em Android 6.0/API 23 ou superior.
- [ ] Abrir o Lyravoxen e conferir ícone, abertura, tema e navegação.
- [ ] Na aba Letras, criar uma música de teste, salvar no aparelho, fechar/reabrir e confirmar que título/letra continuam salvos.
- [ ] Colar uma letra com parágrafos separados por linha em branco; conferir blocos e prévia.
- [ ] No player local da aba Letras, selecionar vários MP3/WAV, confirmar a quantidade na fila, tocar, pausar, retomar, ir à faixa anterior/próxima e verificar o título atual.
- [ ] Com áudio tocando, minimizar o app, bloquear a tela e usar os controles de mídia da notificação/tela de bloqueio; confirmar continuidade e retorno ao app.
- [ ] Fechar e reabrir o app; confirmar que a fila SAF é restaurada sem duplicar ou reiniciar uma fila que já esteja ativa.
- [ ] Abrir Próxima Música, buscar um vídeo no YouTube e testar reprodução incorporada com um vídeo permitido.
- [ ] Abrir Bíblia, carregar livros, selecionar uma versão, abrir um capítulo e navegar; com internet disponível na primeira consulta.

## Preparar computador e rede
- [ ] Abrir o Lyravoxen Windows no computador (a versão Windows não precisa ser modificada).
- [ ] Abrir a opção Controle pelo celular e anotar endereço IP:porta e PIN.
- [ ] Conectar PC e celular à mesma rede Wi-Fi.
- [ ] Se necessário, permitir a porta do controle remoto no Firewall do Windows.
- [ ] No Android, aba Ao vivo, informar IP:porta e PIN; tocar Conectar/Atualizar estado.

## Testar integração Android → Windows
- [ ] Play/Pausa e Encerrar.
- [ ] Frase anterior/próxima, Limpar telão e Voltar ao automático.
- [ ] Colar um link de YouTube na aba Próxima; Preparar próxima, Trocar próxima e Tocar próxima.
- [ ] Adicionar à fila; alternar avanço automático.
- [ ] Testar seek ±10 s, volume ±10 e mute.
- [ ] Verificar letra da próxima, corrigir nomes, buscar pelo Vagalume (a chave precisa estar configurada no Windows), confirmar a letra.
- [ ] Enviar letra para música atual/próxima.
- [ ] Testar Estimar tempos e marcação por toque: Iniciar, Marcar estrofe, Desfazer, Finalizar/salvar e Cancelar.
- [ ] Na Bíblia, projetar referência/capítulo no computador e limpar o telão.

## Testar DeX e monitor externo
- [ ] Conectar dock/HDMI e iniciar Samsung DeX ou modo desktop compatível.
- [ ] Conferir painel lateral, fontes, proporção, rolagem e uso com teclado/mouse.
- [ ] Na aba Letras, confirmar três colunas quando houver largura suficiente.
- [ ] Na aba Ao Vivo, abrir o telão no monitor externo; selecionar diferentes blocos e verificar atualização; usar o mesmo botão para fechar.
- [ ] No desktop externo, conferir faixa atual e controles Anterior/Tocar-Pausar/Próxima; testar teclas multimídia e Ctrl+Setas/PageUp/PageDown.
- [ ] Validar a interface em 4:3 e 16:9, 720p e 1080p, com densidades distintas; observar se menu, rodapé, controles e letra permanecem visíveis sem cortes.
- [ ] Desconectar/reconectar o monitor e alternar estado de energia; confirmar que a Presentation inválida fecha e a nova tela é detectada novamente.
- [ ] Em dock DisplayLink Presenter, confirmar que o telefone espelha a tela; girar para paisagem e validar interface adaptativa ampla. Não tratar isso como segunda tela independente.
- [ ] Se o Android não listar o monitor como display de apresentação, anotar modelo do aparelho, dock e modo de conexão. Isso é dependência do fabricante/ambiente, não falha que possa ser confirmada sem o hardware.

## Limites a considerar durante o teste
- A integração remota exige o Windows aberto e acessível na rede.
- O player Android usa o embed oficial do YouTube; anúncios e restrições do YouTube permanecem. Não extrai nem baixa áudio.
- Sincronização/estimativa e marcação temporal enviadas por comando são executadas pelo Windows conectado.
- A biblioteca local guarda metadados e letras; o player local mantém referências SAF e permissões persistentes para arquivos escolhidos pelo usuário, sem copiar os arquivos para a pasta privada nem baixar áudio do YouTube.
- A Bíblia exige internet na primeira consulta; capítulos já consultados são guardados no cache privado do app.
- A saída Presentation depende de o Android expor um display secundário compatível; DisplayLink Presenter é uma rota de espelhamento e requer dock DisplayLink genuíno. USB-C/OTG sozinho não garante saída de vídeo.
- O APK atual é debug, não uma release assinada para distribuição pública. O CI executa testes JUnit de fila, mas isso não substitui os testes físicos acima.

## Como relatar o resultado em uma única devolutiva
Envie: modelo do celular, versão Android/One UI, modelo do dock/monitor, se usou DeX, quais itens falharam, o que esperava e o que aconteceu, além de capturas ou vídeo. Não precisa separar em várias conversas ou rodadas.


## Atualização de teste — responsividade e teclado

O CI #81 passou com o novo modo compacto do desktop externo. Durante o teste, comparar 4:3 e 16:9, 720p e 1080p, incluindo escala de densidade diferente; verificar se a barra inferior, player, menu lateral e letra não se sobrepõem. Com teclado, setas simples devem mover foco entre controles; Ctrl+Setas e PageUp/PageDown devem avançar/retroceder blocos. Teclas multimídia controlam a fila de áudio.


## Checklist de display externo — atualização 04/12/2026
- [x] Identificar no relatório #416 a divergência entre display ativo ID 3 e ID esperado pelo teste ID 2.
- [x] Corrigir o teste para capturar `ExternalDesktopSessionStore.activeDisplayId` depois da abertura e acompanhar esse display real (commit `02c89bc3aa5332eab4e0c64cd5572d408af2a4ba`).
- [ ] Aguardar CI #417, run `47459288843`, e confirmar instrumentação completa sem falhas.
- [ ] Testar hot-plug real, HDMI/DP Alt Mode, sleep/wake, mudança de resolução/densidade e teclado/mouse nos aparelhos físicos suportados.
- Observação: emulador e teste de software não comprovam compatibilidade física universal.


## Atualização de qualidade — CI #417 verde; cobertura restaurada para #418 — 04/12/2026

- CI #417 / run `47459288843` / SHA `02c89bc3aa5332eab4e0c64cd5572d408af2a4ba`: SUCCESS técnico. XMLs: 132 unitários + 63 instrumentados = 195/195, zero failures/errors/skipped. O teste de display secundário passou após acompanhar o ID real da Activity/controller.
- APK #417 artifact `15906599442`, ZIP 16.942.991 bytes, SHA-256 ZIP `27f3afccb3d71640a09dfdc6caa28f78abbe94aa34d89c21529728924c5f13a9`; APK interno 17.650.127 bytes, SHA-256 `c9ecbe951befabc6f646cadda2da709b8889cf467154c8061565fe38d01f516c`. Reports artifact `15906509878`, ZIP 367.310 bytes, SHA-256 `2b1b7aa250f1bf8b75a8d7e9df4e98ad04e3180363379ccdc1699e4f72a49fe3`.
- Auditoria comparativa detectou redução involuntária da suíte unitária: `ExternalDesktopSessionStoreTest` caiu de 12 para 2 testes porque o arquivo existente foi substituído. #417 não será tratado como gate final de qualidade, apesar do status SUCCESS.
- Correção de cobertura no commit `6e53234f6b7f5e65dd96e036431a1b213ddcd07e`: restaurados os 12 testes originais e adicionados 2 novos casos (liberação do lease de frame ao fechar a Activity correspondente; Activity antiga não pode limpar uma sessão mais nova). A classe agora contém 14 testes.
- CI #418 / run `47460285870` valida o commit de restauração; estado inicial QUEUED. Esperado após restauração: 144 unitários + 63 instrumentados = 207, sujeito à contagem real dos XMLs. APK e hashes ainda pendentes.
- A correção de display está validada em #417, mas o aceite final do conjunto de testes fica condicionado a #418. Não creditar pontos funcionais por correções de teste/CI.
- Progresso funcional oficial permanece **53,75%**. Meta mínima desta conversa **56,50%**; faltam **2,75 p.p.**. P1-03 e P1-04 permanecem pré-registrados em +2,25 p.p. cada, ainda 0,00 creditado.
- Próxima ação: fechar #418 e inspecionar XMLs/APK/hash. Só então integrar os blobs preparados de P1-03/P1-04 em um lote vertical.
