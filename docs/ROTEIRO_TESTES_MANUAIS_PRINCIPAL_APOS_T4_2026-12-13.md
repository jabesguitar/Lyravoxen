# Roteiro de validação manual — Lyravoxen Principal — após T4

**Gate:** executar somente depois de CI SUCCESS no commit final T4 e download dos três artefatos Windows. Usar primeiro o Portable ZIP em pasta nova; preservar a instalação anterior e os dados do usuário. Não testar sobre a pasta antiga.

## 1. Inicialização e interface Principal
- Abrir o Portable no Windows 10/11.
- Conferir logo, barra lateral, abas, botões superiores, modo claro/escuro e escala da janela.
- Abrir Assistente IA, Pedidos, Próxima Música e Biblioteca Offline; verificar se o conteúdo aparece e se não há janelas vazias.
- Em Pedidos, atualizar várias vezes sem alteração, editar um pedido, expandir/recolher cartões, rolar e remover um item; confirmar que o foco e os campos não se perdem e que a janela não pisca.
- Confirmar que nenhuma tela ou configuração da versão Equipe foi introduzida na Principal.

## 2. Holyrics e credenciais
- Abrir configuração do Holyrics e testar a conexão com a instalação existente.
- Confirmar que a configuração DPAPI antiga é lida sem erro JSON e que salvar novamente mantém o arquivo protegido para o usuário atual do Windows.
- Testar Gemini com a chave já existente, sem colar a chave no chat e sem ativar faturamento/compra de créditos.
- Testar YouTube Data API v3 com a chave existente; conferir o resultado do teste sem consumir a cota de busca do aplicativo.
- Reiniciar o Portable e confirmar persistência das credenciais e da opção automática Gemini.
- Desativar “Sincronizar automaticamente ao carregar uma música no Ao Vivo”; carregar outra música e confirmar que não ocorre chamada automática. O botão manual “IA · Sincronizar playback” deve continuar funcionando.
- Reativar a opção, carregar uma música e confirmar progresso/status. Se Gemini retornar 403 de indisponibilidade de free tier, não criar chaves repetidamente nem habilitar billing; registrar a mensagem e manter o caminho local.

## 3. Whisper e CPU
- Abrir Diagnóstico e iniciar reconhecimento Whisper.
- Conferir no relatório o AVX/AVX2, política/runtime selecionado, DLLs e dependências encontradas.
- Em CPU sem AVX2, confirmar se o runtime NoAvx carrega. Se falhar, salvar o relatório completo; não declarar compatibilidade com base apenas na DLL presente.
- Testar também a alternativa local Turbo-Lyrics/mVocalToolkit, sem internet quando o pacote estiver preparado.

## 4. T1–T3: Ao Vivo, Próxima Música e Pedidos
- Carregar vídeo no Ao Vivo e observar progresso Gemini quando a opção automática estiver ligada.
- Conferir que uma única fonte de alta confiança permanece em “Revisar”; duas fontes independentes concordantes podem chegar a “Pronta” apenas segundo os gates implementados.
- Confirmar que tempos previamente aprovados não são sobrescritos automaticamente.
- Testar sincronização manual, cancelamento/troca de música e persistência após reinício.
- Enviar um pedido pelo link público e confirmar recebimento, preparação de letra, estado de busca e retorno à fila.
- Testar Próxima Música e confirmar que a preparação não altera a música atualmente projetada.

## 5. T4: legendas, backing vocal, cortes e transposição
- Importar uma legenda SRT e uma VTT; conferir texto, timestamps, seções e estrofes.
- Selecionar um WAV isolado da voz principal, escolher “Voz principal”, executar CTC em modo sombra e comparar com o mesmo instrumental.
- Selecionar um WAV isolado de backing vocal, escolher “Backing vocal”, executar CTC e comparar separadamente com o mesmo instrumental.
- Confirmar que os IDs de seção/ocorrência exibem camadas distintas (layer-lead e layer-backing) e que a tentativa de misturar camadas numa mesma sessão é bloqueada.
- Conferir cortes por seção/estrofe e que segmentos da mesma camada permanecem monotônicos e sem sobreposição.
- Conferir métricas do comparador (mediana, P95, máximo e drift) e estado NeedsReview.
- Validar a busca cromática em todas as 12 transposições com os testes sintéticos do CI; depois, comparar com gravação autorizada em tom conhecido.
- Confirmar que nenhuma prévia altera a timeline ativa, projeta automaticamente ou substitui cues aprovados.

## 6. Evidência e retorno
- Anotar o resultado de cada item: passou, falhou ou não testado.
- Se houver falha, salvar o Relatório de Diagnóstico, logs da sessão e identificação do run/build utilizado.
- Não compartilhar chaves, tokens, senhas ou gravações sem autorização.
- O alinhamento acústico real só será considerado validado após comparação manual com gravação autorizada e referência independente; build, teste sintético e simulação não bastam.
