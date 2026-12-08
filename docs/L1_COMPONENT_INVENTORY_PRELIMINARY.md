> Protocolo obrigatório: leia AGENTS.md, MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md antes de continuar.

# L1 — Inventário preliminar de componentes e artefatos

**Data:** 08/12/2026  
**Escopo:** evidências observadas na branch Equipe; confirmar diferenças e repetir a coleta na Principal antes de declarar inventário comum.

## 1. Estado e limitações

Este documento é um inventário preliminar de manifests e configurações versionadas. **Não é SBOM completa, parecer jurídico, nem aprovação de redistribuição.** Não foram baixados artefatos de terceiros nesta etapa. Nenhum componente recebe status `approved` com base apenas no nome do pacote, no repositório público ou na licença declarada pelo projeto principal.

## 2. Aplicação .NET e dependências NuGet diretas

O projeto desktop declara `.NET 8.0-windows`, WPF e Windows Forms. O workflow principal publica Windows x64 com `--self-contained true`.

Pacotes diretos observados em `src/Lyravoxen.Desktop/Lyravoxen.Desktop.csproj`:

| Componente | Versão declarada | Papel | Situação L1 |
|---|---:|---|---|
| Microsoft.Web.WebView2 | 1.0.2903.40 | WebView/Edge | pending |
| NAudio | 2.2.1 | áudio | pending |
| System.Speech | 8.0.0 | reconhecimento/fala Windows | pending |
| QRCoder | 1.6.0 | QR code | pending |
| Whisper.net | 1.8.1 | binding Whisper | pending |
| Whisper.net.Runtime | 1.8.1 | runtime nativo Whisper | pending |
| Whisper.net.Runtime.NoAvx | 1.8.1 | runtime CPU baseline | pending |

O projeto `Lyravoxen.Offline` não declara PackageReference direto. Os projetos de teste também não declaram pacotes NuGet diretos nos csproj inspecionados.

**Lacunas:** não foi encontrado `packages.lock.json`, `Directory.Packages.props` ou lock NuGet versionado na árvore examinada. Versões diretas fixadas não equivalem a grafo transitivo fechado. Coletar `project.assets.json`/SBOM a partir de restore real e publicar versão/hash/licença de cada pacote transitivo.

## 3. Dependência Rust — bloqueador de anúncios nativo

Manifesto `native/adblock/Cargo.toml`:
- crate `lyravoxen-adblock` versão 0.1.0, edição 2021, declara MPL-2.0 e `publish = false`;
- dependência `adblock` declarada como versão `0.13.6`, `default-features = false`, features `embedded-domain-resolver`, `full-regex-handling` e `resource-assembler`;
- workflow compila DLL para `x86_64-pc-windows-msvc`.

**Lacuna crítica:** não foi encontrado `native/adblock/Cargo.lock` versionado. A restrição Cargo `0.13.6` permite resolução sem lock e não prova o conjunto exato de transitivas usado em builds futuros. Criar e revisar Cargo.lock em lote próprio, com validação de diff e CI, antes de afirmar builds reprodutíveis. A licença MPL-2.0 do crate próprio não determina a licença de `adblock` nem das dependências transitivas.

## 4. Dependências Python / Turbo-Lyrics

Lock versionado em `src/Lyravoxen.Desktop/Services/turbo-lyrics-cpu-requirements.lock`, alvo CPython 3.11 / Windows x64. Versões declaradas incluem:

- pip 26.3; setuptools 84.2.1;
- torch 2.15.0+cpu; numpy 1.26.4; soxr 1.2.0;
- faster-whisper 1.2.1; transformers 4.57.6; ctranslate2 4.9.2;
- onnxruntime 1.32.0; av 18.1.1; huggingface-hub 0.36.2; tokenizers 0.22.2;
- typing-extensions 4.16.0; safetensors 0.8.0; protobuf 7.36.2; flatbuffers 25.12.19;
- fsspec 2026.9.0; MarkupSafe 3.0.4; Jinja2 3.1.6; filelock 4.3.3; certifi 2026.11.20;
- charset-normalizer 3.5.3; colorama 0.4.6; idna 3.21; requests 2.34.2; urllib3 2.8.0;
- mpmath 1.3.0; networkx 3.6.1; sympy 1.14.0; packaging 26.4; PyYAML 6.0.4; regex 2026.12.6; tqdm 4.70.1.

O código Turbo-Lyrics é instalado a partir do commit imutável `6b5229ff22b2fb6b2d8b35b542c282f034aff8f2`. O workflow de compatibilidade baixa checkpoint português `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`, revisão `634ac655299b`, com arquivos de configuração/tokenizer e `pytorch_model.bin`.

**Lacunas:** o lock fixa versões, mas não hashes SHA-256 dos wheels, URLs de origem por pacote ou metadados SPDX; confirmar licença dos pesos separadamente da licença do código Turbo-Lyrics e de cada pacote Python. O checkpoint de alinhamento não tem hash do arquivo validado registrado no workflow. O workflow instala FFmpeg via Chocolatey sem versão/hash fixados.

## 5. Runtime e modelos de IA locais

### Whisper

`WhisperModelManager.cs` fixa modelo base em:
- origem: `https://huggingface.co/sandrohanea/whisper.net/resolve/v4/classic/ggml-base.bin`;
- tamanho esperado: 147,951,465 bytes;
- SHA-256: `60ed5bc3dd14eea856493d334349b405782ddcaf0028d4b5df4088345fba2efe`.

O hash/tamanho ajudam a verificar integridade do arquivo, mas não comprovam licença ou redistribuição. Confirmar a licença do modelo/weights e a cadeia de runtime Whisper.net.

### Qwen3 / llama.cpp local chat

`LocalChatRuntimeService.cs` fixa:
- llama.cpp release `b13077`, pacote CPU x64 Windows, tamanho declarado 25,640,500 bytes e SHA-256 `19dacdc381efc6791e5100e12ffa7708591a4c2ef22fac3149d135e0e036df26`;
- modelo `Qwen3-0.6B-Q4_K_M.gguf`, repo `Qwen/Qwen3-0.6B-GGUF`, revisão `8e42d41f70cb6c571f58c3f31bd9287b372d97cc`, SHA-256 `b0638f08417a2d3c8652760462eb5407c6e30173cf9608ad0820757a281eea0e`.

A presença de hash/revisão fixa integridade/identidade, não licença. Confirmar separadamente licença do código llama.cpp, pacote binário específico, quantização e pesos Qwen3, inclusive avisos e limitações de uso.

## 6. Extensão Web e FFmpeg

- Workflow Windows baixa uBlock Origin Lite para Edge release `2026.1124.1811`. O workflow tenta buscar o arquivo upstream `LICENSE`, mas captura falha como warning e segue o build. Isso não satisfaz o requisito de redistribuição: L2/L6 devem tornar o aviso não bloqueante em falha de licença num gate bloqueante para release.
- Workflow de compatibilidade Turbo-Lyrics instala FFmpeg por Chocolatey quando não existe no runner; não fixa versão do pacote, hash do instalador, configuração de build ou conjunto de codecs. A etapa é teste de CI, não prova que o FFmpeg está incluído no instalador final. Auditar o uso e os artefatos separadamente.
- A licença do FFmpeg depende da configuração e componentes compilados; não inferir LGPL/GPL sem obter `ffmpeg -buildconf`, versão, bibliotecas vinculadas e notices da distribuição efetiva.

## 7. Assets, build e artefatos

O publish principal é Windows x64 self-contained. A CI gera:
- pasta de aplicação Windows x64;
- ZIP portable;
- instalador Inno Setup.

O run Equipe #3082 (48184125619) gerou app x64 artifact 16228452151, portable 16229345329 e installer 16226889056. Os tamanhos/IDs são evidência de artefatos gerados, não hashes criptográficos dos pacotes. Calcular SHA-256 dos arquivos baixados e preservar manifestos de build antes de release pública.

Assets próprios versionados incluem ícone SVG/ICO/PNG e scripts de splash. A auditoria de fontes, ícones incorporados, imagens, conteúdo de terceiros e notices de recursos ainda não foi concluída.

## 8. Bloqueadores para aprovação de redistribuição

1. Grafo transitivo NuGet e hashes de pacotes não coletados.
2. Cargo.lock ausente; grafo transitivo Rust não congelado.
3. Lock Python sem hashes de wheels e sem catálogo SPDX completo.
4. Licenças de pesos Whisper, Wav2Vec2/PT, Qwen3 e demais modelos não confirmadas nesta auditoria.
5. Licença e configuração exata de FFmpeg não coletadas.
6. Licença upstream da extensão não é bloqueante no workflow atual.
7. SBOM do publish/installer/portable e SHA-256 dos artefatos ainda não produzidos.
8. Revisão de fontes, assets, notices, modelos opcionais e dependências baixadas por atualizador pendente.

## 9. Próximos lotes

- **L2:** coletar metadados oficiais e licenças das versões exatas e de todos os pesos/modelos.
- **L3:** fixar e auditar Cargo.lock, FFmpeg, runtimes nativos, linking e codecs.
- **L4:** gerar SBOM CycloneDX/SPDX e THIRD_PARTY_NOTICES com origem, versão, licença e hash.
- **L5:** ligar status de licença ao trust provider sem permitir que a própria engine ateste a própria aprovação.
- **L6:** tornar bloqueante o gate de release para licença/hash/notice ausente; não bloquear o desenvolvimento local sem necessidade.
- **U2b:** portagem Principal em CI.
- **U2c/U3/U4:** GPU opcional, orçamento de memória por engine e CPU fallback depois de U2b duplo.

**Status:** L1 parcialmente executado (manifests e configuração observados); inventário final e revisão de licenças pendentes. Não houve alteração funcional nem mudança no score de sincronismo musical.
