# Identidade efetiva do vídeo — proteção contra troca interna do iframe

A sessão do WebView não é identidade suficiente: um vídeo relacionado pode ser carregado dentro do mesmo player. O JavaScript envia a URL efetiva via getVideoUrl(), sem preencher artificialmente com a URL solicitada. O host exige correspondência exata antes de aceitar estado/relógio, avançar fila, persistir posição ou projetar. Ausência de identidade não confirma reprodução. Divergência invalida a sessão e mantém a fila; retorno online divergente mantém áudio local. Retomadas antigas não podem confirmar sessão nova após awaits.

Regressão JavaScript usa o código real com API simulada, incluindo troca de URL. Não constitui prova de reprodução nem de sincronismo humano. A validação C# e UI depende de CI.
