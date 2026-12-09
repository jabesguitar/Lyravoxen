# Registro de falhas e critérios de aceite — 09/12/2026

Issue central: https://github.com/jabesguitar/Lyravoxen/issues/159

Este registro deve ser lido em toda retomada do Lyravoxen Windows. A lista detalhada de defeitos, arquitetura, plano G0–G7 e critérios de aceite está no issue central.

## Prioridade máxima
1. Playback instrumental é o uso predominante (aprox. 99,9%, segundo o usuário). Encontrar a letra correta usando versões cantadas de referência e identificação da composição; não exigir voz na gravação de playback.
2. Identificar a faixa real que está tocando, inclusive transições de playlist/radio. Invalidar imediatamente a letra/cues da faixa anterior.
3. Sincronizar e pré-projetar blocos (exemplo: 4 linhas) aproximadamente 1 segundo antes da entrada vocal. Preparar o bloco seguinte antes do fim do atual; medir lead, drift, linhas perdidas/adiantadas/repetidas.
4. Não projetar sem identidade/letra/tempo confiáveis; mostrar NeedsReview em caso de dúvida.
5. Preservar as funções já aprovadas e identificar regressões antes de alterar código.

## Defeitos reportados
- Botão IA na barra Ao Vivo é atalho redundante; deve mostrar estado real da IA (inativo, preparando, analisando, alinhando, pronto, revisão, erro), não navegar para IA Musical.
- Estúdio IA comprimido e horizontal; workspace central deve ser amplo, navegação e controles laterais.
- Chat Local: área de conversa/compositor ampla; Enter envia, Shift+Enter quebra linha; falha de envio deve aparecer.
- Pesquisa: campo e resultados amplos, com controles laterais.
- Imagens/Vídeos: prompt e canvas/preview amplo e equilibrado; não usar barra horizontal gigante como área de trabalho.
- Projetos: histórico/fila persistentes, estado, logs, saída e repetição; não prometer persistência inexistente.
- Motores: localizar/instalar/verificar/atualizar com ações reais, licença, dependências, tamanho e compatibilidade. Restaurar/explicar Atualizações/Upgrade.
- Pedidos: rolagem estável, sem reconstruir cartões durante interação; botões clicáveis.
- Próxima Música, Cadastro de Letras e Ao Vivo: preparação, identidade, prévia e projeção precisam funcionar como um fluxo único.

## Regras de execução
- Primeiro feature/ai-sync-equipe-right; depois portar seletivamente para feature/ai-sync-original-left.
- Não alterar main, Android ou fazer merge.
- Não afirmar que compilar equivale a teste funcional. Registrar CI, testes automatizados e testes físicos separadamente.
- Score acústico permanece 92/100 até holdout independente e corpus real PT-BR.

## Capturas originais recebidas
11 arquivos: image(20261209-025534).png, image(20261209-025803).png, image(20261209-030026).png, image(20261209-030034).png, image(20261209-030040).png, image(20261209-030051).png, image(20261209-030100).png, image(20261209-030110).png, image(20261209-030123).png, image(20261209-030200).png e image(20261209-030223).png.
Duas capturas panorâmicas documentam a reclamação/conversa; as demais mostram o Estúdio IA, Chat, Pesquisa, Imagens, Vídeos, Projetos, Motores, Próxima Música e Cadastro/Ao Vivo.
**Limitação de anexação:** as capturas estão anexadas à conversa, mas a integração GitHub usada nesta sessão só permite arquivos de texto e issues; não oferece upload binário de imagem. Portanto, os binários ainda não estão no repositório. Não inventar links. Os nomes e a evidência visual ficam registrados para anexação posterior por upload autenticado.

## Pesquisa técnica pública inicial
- Essentia cover identification: HPCP/chroma, cross-similarity e subsequence alignment: https://essentia.upf.edu/tutorial_similarity_cover.html
- Cover detection combinando melodia dominante e chroma harmônico: https://lacuna.tiptreesystems.com/work/combining-musical-features-for-cover-detection/wrk_4b6a9d2d8b162659d203bcee0ce77479
- lrc_fix: Demucs + WhisperX + correspondência determinística: https://github.com/koehntopp/lrc_fix
- turbo-lyrics: alinhamento de letra conhecida e ASR em vocal stem com CTC: https://github.com/LoggeL/turbo-lyrics
- lyric-align: correspondência monotônica e abstenção quando a letra não corresponde: https://github.com/ijuinryukichi/lyric-align
Esses projetos são candidatos para auditoria de código/licença e benchmark; não estão aprovados nem integrados. Nenhuma busca dark web foi feita. A dark web não é fonte adequada para obter dependências/modelos confiáveis e verificáveis.

## Situação inicial da correção Pedidos
Run #3169 / 48216938947: cloud-worker-tests SUCCESS e build SUCCESS. Commits 0aecf94fef674b19b0687bd996bf21885e0c9d4c e 692f15d079efaa6ef8774f66a2e40a330d4aea42. Ainda falta teste manual da janela; CI não comprova que a oscilação foi eliminada.

## Mensagem original do usuário (transcrição integral recebida em 09/12/2026)

> Isso em registro, parece que eu tô devendo ter que repetir as mesmas coisas e nada acontece. Põe registro. Eu vou mandar ainda da ZIA que não tá nada que presta aqui
>
> Existe onde resiste para corrigir, pelo amor de Deus, você não fez nada. O botão IA que tá na aba ao vivo, ele serve pra eu ir pra aba musical, IA musical. Pra que serve isso? Era pra ser exemplo assim, esse botão que a IA inicial, esse botão que tem o nome IA na aba ao vivo, era ele pra ser um identificador de tipo ele tá rodando, mostrando que ele tá trabalhando, corrigindo letras. Era pra ser algo assim. Não pra ele ser um botão pra ir pra uma aba que já tem uma aba IA. Eu não poderia muito bem clicar na aba IA musical e ir pra essa aba, não? Tem que ter um botão lá em cima que não serve pra nada
>
> Estudo de memória, ponto de memória.
>
> Trabalhar aqui você não consegue ver a mensagem com Enter, na verdade a mensagem nem foi porque falhou, por exemplo. É um espaço pequeno. Eu já falei que esse nome Estúdio de Inteligência Artificial, ele pode ficar em cima dos ícones dentro da aba IA que tem em cima do IA musical, aí tem depois embaixo do chat local. Pesquisa, reduz esse espaço pra ele ficar um espaço necessário pra conversa, pesquisa, um espaço amplo. Não só nesse espaço, no espaço de chat local, no espaço de pesquisa, no espaço de gerar imagens, porque gerar imagem é uma barra gigante horizontal que não sei como é que você vai pesquisar. Geralmente ela é um quadrado simétrico maior que nem pesquisa. Copie as abas de próxima música e a aba de cadastro de letra que tem um espaço, por exemplo, cadastro de letra, tem um espaço gigante para os blocos na aba próxima música. Tem um espaço gigante para pesquisa do YouTube, pesquisa de letra. Sempre tem um espaço grande. É esse espaço que eu quero. E você usa os botões laterais Limite a design recrie, abra espaço Vídeo do mesmo jeito da imagem, não tem espaço pra nada. Nem funciona Pessoal, eu acho que é algo para o futuro, mas eu não sei o que tem aqui no projeto, não sei pra que serve. Motores. Aqui aparece um bocado de coisa, mas você não consegue nem apertar no botão pra localizar. Eu acho que abaixo de motores tinha uma outra opção que não aparece mais, que deveria ser, eu acho, do upload ou upgrade, sei lá. Não tem mais.
>
> Resista a tudo, todas as minhas reclamações, as falhas de layout, as falhas do que a gente pediu para a implementação, de sincronismo de música e letra projetada, as falhas da estrutura de IA Me responda sincero e resiste tudo: é possível fazer isso que eu estou pedindo ou não?
>
> Outra coisa, já que você não conseguiu, e eu pedi bastante tempo, você disse que tem tecnologias possíveis de ser feitas e não fez. Pode dar uma varredura, uma busca na dark web e trazer uma tecnologia que possa ajudar? Porque a dark web é mais ampla. Porque você não conseguiu fazer nada do que eu pedi. Eu não consegui pela aba pedidos fazer nada, até porque ela tá tremula. Eu não consegui enviar nada nela. Na aba de cadastro de próxima música, eu preparei, botei pra rolar, não foi. Na aba ao vivo eu colei o link e não foi, do mesmo jeito que tava ficou. E algumas coisas que funcionava já não funciona mais. O que será possível fazer?
>
> Mandei os prints aí de cada aba da IA pra você ver que não tem espaço pra nada. É um erro de layout. Mandei no final duas abas: a aba de próxima música que você vai ver que tem uma aba de pesquisa grande e ampla e os botões na lateral, bem como a aba de cadastro de letras tem um espaço grande e enorme com blocos. E tanto o nome do espaço como os botões tudo na lateral
>
> Existe tudo. Todas essas reclamações pra esse conserto. A prioridade é o sincronismo de letras com a música e a projeção pré, pré-projeção. Ela verifica pelo download, pelo link, já faz uma pré-captação um segundo antes de, rolando a música, um segundo antes da fala do cantor, já põe a letra em projeção. Por exemplo, nós temos na aba ao vivo a linha de projeção. Então ela põe quatro linhas, por exemplo, e termina essas quatro linhas. Ela põe quatro novas linhas. Essa é nossa prioridade. É isso, bem como na IA, se funcionar, hoje merda nenhuma, não presta pra bosta nenhuma. Vocês só fez merda, isso que vocês sabem fazer. Porque é uma vontade sua, uma incapacidade de fazer algo correto. O Claude fazia isso em segundos. Você leva horas mesmo assim, faz uma merda desgraçada. E erro de layout. Layout bosta que você também não tem capacidade de ter ser proativo e ver que os modelos funcionam de uma forma, os layouts de IA são um espaço e você vê e colocar o espaço horizontal gigante sem verticalidade nenhuma
>
> Todas as reclamações dentro do GitHub do começo pra toda vez você ver essa mensagem e ver o que precisa corrigir, gravar as imagens, gravar as mensagens que foram escritas. Pesquise a melhor tecnologia e implementa, pelo amor de Deus, não tem como dar pra aguentar você mais não. Faz um trabalho correto direito. O trabalho foi pra trás, veio de ir pra frente. Do primeiro dia que eu pedi pra incrementar essa ferramenta, você, só fezxrrmerda, não mexeu no que já estava feito.


## Histórico de reclamações recorrentes anteriores (retomado dos registros do projeto)
Esta seção evita tratar os problemas de 09/12 como eventos isolados. São defeitos/expectativas já relatados em etapas anteriores e devem entrar na regressão quando forem pertinentes:
- Sincronização manual já foi relatada como não funcional; não substituir nem quebrar o fluxo manual ao introduzir automação.
- Letra sincronizada incorretamente, reconhecimento de música por link do YouTube e busca interna de letras já foram problemas recorrentes.
- Prévia de projeção pequena, botões ocultos/grandes demais e navegação de Próxima Música ruim já foram reclamados; preservar o padrão amplo de pesquisa e editor em blocos.
- Integração Holyrics: projeção própria do Lyravoxen já ficou em branco em testes; usuário pediu que Lyravoxen interrompa a projeção Holyrics sem exigir ESC. Revalidar sem regressão.
- App já abriu links do YouTube externamente quando o requisito era abrir dentro do app.
- Problemas anteriores de salvamento, download bloqueado pelo Chrome, builds/compilação e manual sync devem continuar no histórico de regressão.
- Biblioteca Offline: download/importação, expiração configurável, reprodução offline, metadados e botão Baixar offline a partir de Pedidos são requisitos; não afirmar como concluídos sem teste.
- Próxima Música: preparar faixa seguinte sem interromper a atual, prévia/confirmar letra, avançar automaticamente conforme configuração.
- Preservar duas variantes Windows: Equipe com rail/botões à direita e Original/Principal com botões à esquerda. Não misturar projetos ArteMica ou quizzes.
- Requisitos de compatibilidade: Windows 10/11, CPU Intel i5 e Xeon, baseline sem GPU e sem instruções x86 não suportadas; não sacrificar CPU mais antiga por uma engine GPU-only.


## 09/12/2026 — Portagem seletiva de integridade, sem aceite musical

A CI #3265 Equipe passou e a subetapa 14A.1 foi portada seletivamente para a branch Original. A portagem apenas verifica integridade local de manifesto/worker/pesos. As reclamações de sincronização real continuam abertas até executar gravações autorizadas e transferir referência vocal para playback instrumental. Não interpretar o build como quarta tentativa funcional aprovada.


## 09/12/2026 — Fechamento da portagem Principal 14A.1 / CI #3266

- Branch `feature/ai-sync-original-left`; commit funcional `26c5f40486eb90251022345221b7ee42c88cd635`; CI #3266 / run 48240268699 COMPLETED / SUCCESS (cloud-worker-tests SUCCESS; Windows build SUCCESS).
- Artefatos Principal publicados e verificados: Windows x64 ID 16254103122, 88,188,542 bytes, SHA-256 `4937688547c57d95f8cfda642c5b8072556671f73b67dff3be9ccd07015094cd`; portable ID 16254113202, 88,186,433 bytes, SHA-256 `d660341837bbfa987d45f6c7541bdf0b00b00ff87c8be557e32d7518b60efb22`; installer ID 16254547587, 62,670,844 bytes, SHA-256 `9bff42df852f584d921c772477c6023ec9af27ff295149c6dd38fc5efff020f0`.
- Portagem seletiva 14A.1 Equipe→Principal validada. Diff do commit de código contém somente: novo `WhisperXRuntimeAttestationValidator.cs`, inclusão no csproj de testes, testes C#/Python e atualização de `verify_model.py`/PowerShell. Nenhum XAML/layout/asset visual foi alterado; Principal permanece à esquerda.
- Logs Windows e Cloud confirmam os quatro testes 14A.1: manifesto válido, pesos alterados, worker alterado e diretório vazio. Os testes não executam alinhamento de áudio cantado.
- Avisos não bloqueantes: CS8604 em `ProjectionWindow.xaml.cs:113,120,146`; CS8602 em `MainWindow.AiSyncProfiles.cs:154` e `MainWindow.xaml.cs:1186,1516,1531,1539,1798,1833`; CS4014 em `MainWindow.HolyricsWordSlides.cs:90,125` e `MainWindow.xaml.cs:2965,3262,4701`; CS8629 em `MainWindow.LyricsEditor.cs:985`; CS8604 em `LyricEngineShadowComparisonService.cs:72`; CA2014 em `WaveAudioMetadataReader.cs:49,62`; Node punycode/url.parse e Node 20 deprecation; Inno Architecture `x64` deprecation. Nenhum erro fatal.
- N7 permanece shadow-only com adapters de teste; D1 usa WAV/stems sintéticos; N6 continua bloqueando promoção sem trust provider confiável. A CI não contém gravação PT-BR autorizada nem comparação vocal→instrumental real.
- A aceitação real anterior continua pendente (issue #159 e failure register). Não considerar o sucesso de build como resolução das três tentativas frustradas. Nenhuma porcentagem declarada.
- Próxima ação técnica: 14A.2 — trust provider independente, licença/proveniência e benchmark/holdout; depois adapter acústico real. 14B — mapa de subsequência de alta resolução vocal→instrumental. 14C — inspeção visual/manual Principal/Equipe. 14D — matriz física. 14E — gravações autorizadas e anotações independentes.
