# Lyravoxen Android/DeX — teste integrado único

Este roteiro foi preparado para uma única sessão de validação depois de montar o conjunto DeX, dock/HDMI, teclado e mouse. Não é necessário interromper a preparação para enviar testes parciais. Marque os itens durante uma sessão e envie todas as observações no final.

## Antes de conectar o DeX
- [ ] Baixar o artefato APK debug do Actions e extrair `app-debug.apk`.
- [ ] Instalar em Android 8.0/API 26 ou superior.
- [ ] Abrir o Lyravoxen e conferir ícone, abertura, tema e navegação.
- [ ] Na aba Letras, criar uma música de teste, salvar no aparelho, fechar/reabrir e confirmar que título/letra continuam salvos.
- [ ] Colar uma letra com parágrafos separados por linha em branco; conferir blocos e prévia.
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
- [ ] Se o Android não listar o monitor como display de apresentação, anotar modelo do aparelho, dock e modo de conexão. Isso é dependência do fabricante/ambiente, não falha que possa ser confirmada sem o hardware.

## Limites a considerar durante o teste
- A integração remota exige o Windows aberto e acessível na rede.
- O player Android usa o embed oficial do YouTube; anúncios e restrições do YouTube permanecem. Não extrai nem baixa áudio.
- Sincronização/estimativa e marcação temporal enviadas por comando são executadas pelo Windows conectado.
- A biblioteca local guarda metadados e letras, não arquivos de áudio protegidos.
- A Bíblia exige internet na primeira consulta; capítulos já consultados são guardados no cache privado do app.
- A saída Presentation depende de o Android/DeX expor um display secundário compatível.
- O APK atual é debug, não uma release assinada para distribuição pública.

## Como relatar o resultado em uma única devolutiva
Envie: modelo do celular, versão Android/One UI, modelo do dock/monitor, se usou DeX, quais itens falharam, o que esperava e o que aconteceu, além de capturas ou vídeo. Não precisa separar em várias conversas ou rodadas.
