> Protocolo obrigatório: leia AGENTS.md, MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md antes de continuar.

# L2 — Evidências preliminares de licenças upstream

**Data:** 08/12/2026  
**Status:** coleta parcial; distribuição continua bloqueada para componentes ainda não revisados.

## Escopo

Foram consultados arquivos LICENSE em refs oficiais de repositórios upstream correspondentes às versões declaradas nos manifests da Equipe. O SHA informado é o blob GitHub do arquivo de licença consultado, não hash do pacote binário, wheel, DLL, crate ou modelo. Esta evidência não substitui a conferência do pacote exato restaurado/redistribuído, metadados SPDX, notices e dependências transitivas.

## Arquivos upstream encontrados

| Componente/versão declarada | Ref upstream consultada | Identificação no arquivo | Blob SHA da licença | Situação |
|---|---|---|---|---|
| Whisper.net 1.8.1 | [sandrohanea/whisper.net](https://github.com/sandrohanea/whisper.net/blob/1.8.1/LICENSE) | MIT | e04c158810e2f9ba197799f417611a8f6a6943bf | arquivo encontrado; pacote/runtime nativo pendente |
| .NET runtime 8.0.0 | [dotnet/runtime](https://github.com/dotnet/runtime/blob/v8.0.0/LICENSE.TXT) | MIT | 984713a49622a96da110443c15477613bc12656b | upstream encontrado; runtime self-contained e notices pendentes |
| adblock-rust 0.13.6 | [brave/adblock-rust](https://github.com/brave/adblock-rust/blob/v0.13.6/LICENSE) | MPL-2.0 | d0a1fa1482eea82e19510e7920cbe3a03e41f691 | arquivo encontrado; transitivas e embedded resources pendentes |
| llama.cpp b13077 | [ggml-org/llama.cpp](https://github.com/ggml-org/llama.cpp/blob/b13077/LICENSE) | MIT | e7dca554bcb802f98408383a864404e3aa4eacca | código upstream encontrado; pacote binário e dependências pendentes |
| faster-whisper 1.2.1 | [SYSTRAN/faster-whisper](https://github.com/SYSTRAN/faster-whisper/blob/v1.2.1/LICENSE) | MIT | 2d92330dc294fea86caf785fa626d22917850141 | arquivo encontrado; wheel/transitivas pendentes |
| CTranslate2 4.9.2 | [OpenNMT/CTranslate2](https://github.com/OpenNMT/CTranslate2/blob/v4.9.2/LICENSE) | MIT | aaa6a320e1facba1a794fdfe084ded21ee350c9b | arquivo encontrado; wheel/transitivas pendentes |
| ONNX Runtime 1.32.0 | [microsoft/onnxruntime](https://github.com/microsoft/onnxruntime/blob/v1.32.0/LICENSE) | MIT | 48bc6bb4996ac924359e8e28b9ae88970e5ed3fc | arquivo encontrado; wheel/transitivas pendentes |
| Transformers 4.57.6 | [huggingface/transformers](https://github.com/huggingface/transformers/blob/v4.57.6/LICENSE) | Apache-2.0 | 68b7d66c97d66c58de883ed0c451af2b3183e6f3 | arquivo encontrado; wheel/transitivas pendentes |
| PyTorch 2.15.0+cpu | [pytorch/pytorch](https://github.com/pytorch/pytorch/blob/v2.15.0/LICENSE) | arquivo LICENSE presente; revisão integral e SPDX pendentes | c23172f7aff0254e4f0f163fb2e6e355cbaec5f4 | não aprovado |

## Não confirmados nesta coleta

- Microsoft.Web.WebView2 1.0.2903.40: identificar licença do pacote NuGet e notices de redistribuição Microsoft.
- NAudio 2.2.1: tentativa de ref não encontrou arquivo verificável; buscar metadados NuGet e ref oficial correta.
- System.Speech 8.0.0: o LICENSE do dotnet/runtime é apenas pista de upstream; confirmar pacote NuGet e notices exatos.
- QRCoder 1.6.0: tentativa de ref não encontrou arquivo verificável; confirmar metadados NuGet e ref oficial correta.
- Whisper.net.Runtime e Whisper.net.Runtime.NoAvx 1.8.1: confirmar conteúdo dos pacotes nativos, proveniência e licenças de bibliotecas incorporadas.
- PyAV 18.1.1, NumPy 1.26.4, soxr 1.2.0, huggingface-hub 0.36.2, tokenizers 0.22.2 e demais wheels: coleta de metadados/licenças individuais pendente.
- Pesos/modelos Wav2Vec2 português, Qwen3-0.6B GGUF e Whisper ggml-base: licença dos pesos não foi estabelecida pelo código/runtime e permanece pendente.
- FFmpeg: configuração, versão e pacote exato instalados via Chocolatey não estão fixados no workflow de compatibilidade.
- uBlock Origin Lite Edge release 2026.1124.1811: licença upstream ainda precisa ser baixada/validada no artefato; workflow atual trata falha como warning, o que não pode ser critério de release.

## Regras para fechar L2

1. Confirmar que cada ref upstream corresponde ao artefato efetivamente instalado e empacotado.
2. Coletar metadados NuGet/PyPI/Cargo e grafo transitivo completo.
3. Separar licença de código, runtime nativo, modelo/pesos, dataset e codec.
4. Registrar SPDX, texto de licença, atribuições, notices e obrigações de redistribuição por versão e SHA-256 do artefato.
5. Não converter automaticamente MIT/Apache/MPL em aprovação de todo o pacote combinado.
6. Manter componentes não revisados como pending e impedir distribuição pública/comercial até análise completa.

## Próximos passos

- L2a: completar pacotes NuGet e Python ausentes com metadados oficiais e arquivos de licença.
- L2b: resolver licença e proveniência de todos os pesos/modelos.
- L3: fixar Cargo.lock, FFmpeg e configuração nativa; obter notices.
- L4: gerar SBOM e THIRD_PARTY_NOTICES a partir do publish real.
- L5/L6: integrar o resultado ao trust provider e gate de release.

**Conclusão parcial:** arquivos upstream MIT, MPL-2.0 e Apache-2.0 foram encontrados para parte das dependências. Nenhum componente ou pacote completo foi declarado aprovado para redistribuição.


## Evidência adicional de pesos/modelos — 08/12/2026

| Modelo efetivamente configurado | Ref fixada no código/workflow | Metadado upstream observado | Status |
|---|---|---|---|
| Qwen3-0.6B-Q4_K_M GGUF | Qwen/Qwen3-0.6B-GGUF, revision 8e42d41f70cb6c571f58c3f31bd9287b372d97cc | Model card da revisão fixada informa Apache-2.0; a página mostra o arquivo Q4_K_M na revisão | licença declarada pelo publisher; ainda obter/arquivar LICENSE e hash do arquivo baixado |
| Wav2Vec2 XLSR-53 PT | jonatasgrosman/wav2vec2-large-xlsr-53-portuguese, revision 634ac655299b | Model card informa Apache-2.0 e identifica Common Voice 6.1 como dados de treino/validação | licença do modelo declarada; dataset Common Voice e dependências adicionais continuam em revisão |
| Whisper ggml-base | sandrohanea/whisper.net, caminho classic/ggml-base.bin, URL resolve/v4 | Hugging Face marca repositório/artefato como model-specific; a documentação diz que licença dos pesos não é automaticamente a licença MIT do binding e aponta para OpenAI Whisper | pending até confirmar o aviso do arquivo na revisão v4 e preservar a atribuição/licença de origem |

Fontes consultadas:
- Qwen revisão exata: https://huggingface.co/Qwen/Qwen3-0.6B-GGUF/tree/8e42d41f70cb6c571f58c3f31bd9287b372d97cc
- Wav2Vec2 model card: https://huggingface.co/jonatasgrosman/wav2vec2-large-xlsr-53-portuguese (revisão usada no workflow: 634ac655299b)
- Whisper weights e distinção binding/model: https://huggingface.co/sandrohanea/whisper.net e https://huggingface.co/sandrohanea/whisper.net/blob/main/classic/ggml-base.bin
- O código de Whisper.net é MIT, mas o próprio publisher separa explicitamente licenças de modelos; não transferir MIT para todos os pesos.

Não foi feita redistribuição nem download de pesos nesta coleta. As licenças de datasets, corpus, language models e todos os artefatos individuais permanecem em revisão.


## L2a — metadados NuGet dos pacotes diretos (08/12/2026)

| Pacote exato | Licença/metadado da página NuGet | Observação |
|---|---|---|
| Microsoft.Web.WebView2 1.0.2903.40 | Licença Microsoft com condições de redistribuição semelhantes a BSD-3-Clause | Preservar copyright, condições e disclaimer em distribuição binária; não atribuir SPDX sem validar o texto integral. |
| NAudio 2.2.1 | MIT | NuGet declara dependências NAudio.Asio, Core, Midi, Wasapi, WinForms e WinMM em targets aplicáveis; cada pacote transitivo precisa entrar no SBOM. |
| QRCoder 1.6.0 | MIT | NuGet descreve dependências condicionais por target framework; confirmar o grafo efetivo do target net8.0-windows no restore. |
| System.Speech 8.0.0 | MIT | Metadado NuGet do pacote exato; preservar notices do pacote/runtime. |
| Whisper.net 1.8.1 | Código upstream MIT, pacote específico deve ser confirmado no pacote restaurado | Não confundir com licença dos pesos. |
| Whisper.net.Runtime 1.8.1 | Runtime nativo separado; pending para inventário interno | A página NuGet informa que o runtime CPU x86/x64 requer AVX, AVX2, FMA e F16C; NoAvx é indicado para CPUs sem AVX. |

Fontes NuGet oficiais consultadas:
- https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.2903.40/License
- https://www.nuget.org/packages/NAudio/2.2.1/License
- https://www.nuget.org/packages/QRCoder/1.6.0
- https://www.nuget.org/packages/System.Speech/8.0.0
- https://www.nuget.org/packages/Whisper.net/1.8.1
- https://www.nuget.org/packages/Whisper.net.Runtime/1.8.1
- https://www.nuget.org/packages/Whisper.net.Runtime.NoAvx/1.8.1

**Implicação U4:** a inclusão do pacote Whisper.net.Runtime.NoAvx na aplicação é um caminho real para CPUs sem AVX, mas a seleção correta precisa ser demonstrada em teste controlado/hardware antigo. O runtime padrão requer AVX, AVX2, FMA e F16C em x86/x64. O diagnóstico atual registra F16C em WhisperDiagnostics, porém o HardwareCapabilityProfile ainda não o expõe. Não afirmar fallback universal antes de validar a ordem de seleção do loader e um teste sem AVX real.


## L2b — extensão uBlock Origin Lite verificada no tag exato (08/12/2026)

- Repositório upstream: https://github.com/uBlockOrigin/uBOL-home
- Ref usada pelo workflow: 2026.1124.1811
- Arquivo upstream LICENSE encontrado no tag exato; SHA do blob Git: f288702d2fa16d3cdf0035b15a9fcbc552cd88e7.
- O texto é GNU GPL versão 3 (GPL-3.0). Não é licença permissiva. A extensão é baixada e copiada sem modificação para o diretório Extensions/uBOLite no publish.
- O workflow atual tenta baixar LICENSE para o diretório do pacote, mas converte falha em warning e segue o build. Isso é insuficiente para uma release: L6 deve tornar a ausência do arquivo um erro bloqueante, verificar a versão da extensão e registrar a origem/hash do ZIP e da licença. Revisar também se o pacote final preserva LICENSE e quais obrigações de distribuição/source correspondem ao pacote upstream exato.
- Não foi confirmado por inspeção do ZIP final que o LICENSE tenha sido incluído nos artefatos #3082/#3083; apenas a existência do arquivo upstream no tag foi confirmada. Estado de distribuição: pending até verificar pacote final.


## L2c — integridade do release Edge uBlock fixada por digest oficial (08/12/2026)

A API oficial de Releases do GitHub para tag 2026.1124.1811 informa:
- arquivo Edge: uBOLite_2026.1124.1811.edge.zip
- asset ID: 788304214
- tamanho: 9,127,340 bytes
- digest publicado: SHA-256 9f40380e26662ef755848106862dce7820c3f4541a21abc16778e5832a08b647
- LICENSE no tag: blob Git SHA-1 f288702d2fa16d3cdf0035b15a9fcbc552cd88e7, texto GPL-3.0.

O workflow deve comparar tamanho e SHA-256 do ZIP com os valores acima antes de extrair; exigir LICENSE no diretório extraído e validar que corresponde ao arquivo upstream fixado. Se qualquer verificação falhar, bloquear o pacote de release, não apenas emitir warning. Preservar os avisos GPL e registrar a origem/commit no THIRD_PARTY_NOTICES. A mudança no workflow foi pré-registrada como L6, mas ainda não foi aplicada para não cancelar os runs U4a em andamento.


## L2d — dataset de treinamento Wav2Vec2 / Common Voice (08/12/2026)

- O model card do Wav2Vec2 PT declara treino/validação com Common Voice 6.1.
- A documentação oficial Mozilla Common Voice informa que datasets de idioma são disponibilizados sob CC0-1.0, salvo exceção específica indicada para dataset de domínio. A página de direitos confirma a dedicação CC0 das gravações/textos.
- Fontes oficiais: https://common-voice.github.io/common-voice-docs/en/datasets/ e https://common-voice.github.io/common-voice-docs/en/datasets/data-rights/.
- Para este checkpoint, registrar a proveniência do dataset de treino como Common Voice 6.1 / pt / CC0-1.0 declarado pela política oficial; preservar a identificação no catálogo. A licença do modelo treinado continua sendo Apache-2.0 conforme metadata do publisher, sem substituir a licença do dataset.
- Ainda falta arquivar a página/metadata da versão histórica 6.1 e confirmar se algum subset/domain-specific usado pelo treinamento tinha licença diferente. Status dataset: provisoriamente CC0-1.0, pendente confirmação da revisão histórica exata.


## L2e — licença do peso Whisper base correlacionada por hash (08/12/2026)

- O peso ggml-base.bin usado pelo código tem tamanho 147,951,465 bytes e SHA-256 60ed5bc3dd14eea856493d334349b405782ddcaf0028d4b5df4088345fba2efe.
- A mesma combinação de tamanho/SHA-256 aparece no artefato ggml-base.bin do repositório ggerganov/whisper.cpp, cuja página do arquivo declara licença MIT.
- A página do mirror sandrohanea/whisper.net classifica o repositório como model-specific e esclarece que a licença MIT do binding não se aplica automaticamente a todos os modelos. Para o arquivo específico, a correlação pelo SHA com o mirror ggerganov fornece evidência MIT adicional; preservar o aviso original e a atribuição ao projeto Whisper.
- Fontes: https://huggingface.co/ggerganov/whisper.cpp/blob/fb5ed9369c26eaf08392504d8446da431e0fffb9/ggml-base.bin ; https://huggingface.co/sandrohanea/whisper.net/blob/main/classic/ggml-base.bin ; https://github.com/openai/whisper.
- Status: MIT declarado pelo mirror com bytes idênticos; confirmar o SHA no download real v4 no ambiente de build e arquivar a licença/NOTICE efetivamente aplicável antes de marcar approved.
