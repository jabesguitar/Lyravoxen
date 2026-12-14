# Prova de carregamento Whisper NoAVX — 14/12/2026

Candidato isolado preparado sobre e9fbe6fc046ef869ec08590f3dfedcd223e131b6; não integrado enquanto #4070 estiver em execução.
O relatório do operador mostrou AVX sem AVX2/FMA e recusa ao carregar DLL. A presença de whisper.dll não prova que todas as dependências existem ou carregam.

## Evidência técnica
- Versão instalada 1.8.1: [targets NoAVX](https://github.com/sandrohanea/whisper.net/blob/1.8.1/runtimes/Whisper.net.Runtime.NoAvx/Whisper.net.Runtime.NoAvx.targets) lista quatro DLLs x64.
- [NativeLibraryLoader](https://github.com/sandrohanea/whisper.net/blob/1.8.1/Whisper.net/LibraryLoader/NativeLibraryLoader.cs) carrega GGML em ordem e emite mensagens específicas de depuração.
- [LogProvider](https://github.com/sandrohanea/whisper.net/blob/1.8.1/Whisper.net/Logger/LogProvider.cs) permite capturar mensagens por tentativa; [WhisperFactory](https://github.com/sandrohanea/whisper.net/blob/1.8.1/Whisper.net/WhisperFactory.cs) expõe GetSupportedLanguages sem modelo.
- NuGet 1.8.1: https://www.nuget.org/packages/Whisper.net/1.8.1

## Alterações
1. Rastrear as mensagens de carregamento, limitadas em tamanho e quantidade, e listar as dependências NoAVX no diagnóstico local.
2. Teste do artefato publicado: forçar CpuNoAvx via API da versão empacotada, exigir quatro DLLs, invocar GetSupportedLanguages e verificar pt e LoadedLibrary. Nenhum download, mudança de versão ou motor paralelo.
3. Encaixar na suíte FlaUI existente, sem novo workflow ou alteração visual.

Ainda não executado: o runner local não dispõe de .NET/Windows. A máquina de CI pode ter AVX2; forçar NoAVX verifica o runtime e API, não certifica CPU antiga nem inferência musical. Se falhar, investigar a dependência e o erro específico; não atualizar bibliotecas indiscriminadamente. Se passar, verificar no PC físico e confirmar alinhamento autorizado. P0 ficha contaminada ainda separado: ID idêntico não prova origem da letra; preservar biblioteca, evitar apagar ou bloquear indiscriminadamente fichas aprovadas. Marco 5/9 até evidência acústica.
