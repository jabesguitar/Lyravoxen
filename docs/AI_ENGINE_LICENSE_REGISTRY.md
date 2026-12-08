> Protocolo obrigatório: leia `AGENTS.md`, `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md` antes de continuar.

# Registro de licenças de engines, runtimes e modelos — Lyravoxen

Atualizado: 08/12/2026

## Objetivo

Manter o Lyravoxen utilizável sem custo obrigatório de API/serviço pago e impedir distribuição de componentes, runtimes ou pesos sem direito de uso/redistribuição compatível. "Gratuito", "open source", "disponível no GitHub" e "pode baixar" não significam automaticamente permissão para incorporar ou redistribuir.

## Política obrigatória

- Separar licença do código, licença dos pesos/modelos, licença de datasets, licença do runtime, licença de codecs e termos de serviço online.
- Registrar URL oficial/origem, versão imutável, commit/tag, hash SHA-256, licença SPDX ou texto integral, aviso de atribuição, modificações, obrigações de source offer/relocatable linking e permissão de redistribuição.
- Registrar eventuais restrições comerciais, pesquisa, uso por organização, uso de outputs, território ou campo de uso.
- Não baixar, instalar, executar, atualizar ou distribuir componente com licença desconhecida/ambígua até revisão.
- Não inferir a licença dos pesos a partir da licença do repositório de código.
- Manifestos devem ser verificáveis por trust provider independente; a engine não pode atestar a própria identidade/licença como única fonte de confiança.
- Preservar notice files, LICENSE, THIRD_PARTY_NOTICES e instruções para código-fonte quando aplicável.
- Revalidar licença quando versão, build, pesos, dependência ou opção de compilação mudar.
- Para ofertas online, registrar API, limites, custo, credencial e termos; não tornar serviço pago ou remoto obrigatório.
- Nenhum bypass de licença, DRM, autenticação ou restrição de redistribuição.

## Campos mínimos do catálogo

| Campo | Descrição |
|---|---|
| component_id | Identificador estável e único |
| component_type | Código, runtime, modelo, dataset, codec, driver ou serviço |
| version | Versão/tag/commit imutável |
| source_url | Origem oficial |
| code_license | Licença do código |
| weights_license | Licença separada dos pesos, se aplicável |
| dataset_license | Licença/proveniência dos datasets, se aplicável |
| redistribution | Permitida, condicionada, proibida ou não confirmada |
| commercial_use | Permitido, condicionado, proibido ou não confirmado |
| obligations | Notices, oferta de fonte, linking, attribution etc. |
| sha256 | Hash do artefato exato |
| manifest_signature | Assinatura/attestation verificável por trust provider |
| review_status | pending, approved, restricted, rejected |
| reviewer/date | Identificação da revisão técnica/jurídica e data |
| runtime_requirements | CPU, OS, RAM, GPU/backend e dependências |
| offline_capable | Se funciona sem conexão |
| online_dependency | Se existe dependência online e qual finalidade |

## Componentes a inventariar

1. Whisper / WhisperX / faster-whisper / CTranslate2 e respectivos runtimes.
2. Qwen3-ASR e demais modelos ASR, com licença separada dos pesos.
3. Separadores vocais e modelos associados (por exemplo, modelos usados para gerar vocal stems).
4. mVocalToolkit, Turbo-Lyrics e demais avaliadores/alinhadores.
5. FFmpeg, codecs e configuração exata de compilação (LGPL/GPL/nonfree).
6. .NET runtimes, bibliotecas nativas, CUDA/ROCm/DirectML ou outros backends.
7. uBlock Origin Lite e extensões/recursos redistribuídos.
8. Qualquer modelo visual, de chat, áudio ou embedding incluído no produto.
9. Scripts, assets, fontes, ícones e conteúdo de terceiros.

## Regras específicas de FFmpeg

FFmpeg informa que a distribuição padrão é LGPL 2.1 ou posterior, enquanto componentes opcionais GPL podem alterar as obrigações para o conjunto compilado. A configuração real (flags, bibliotecas habilitadas, linking, modificações e dependências transitivas) deve ser arquivada. Verificar os requisitos oficiais atuais em https://ffmpeg.org/legal.html e os textos de licença do release exato.

## Regras de atualização

- O usuário pode iniciar atualização online; pacote offline deve continuar utilizável com as versões locais verificadas.
- Atualizador baixa apenas artefatos aprovados, verifica assinatura/hash, licença/manifesto, versão e compatibilidade antes de ativar.
- Instalação transacional com rollback; nunca substituir a última versão funcional antes da validação.
- Atualização não pode rebaixar licença/restrição nem ampliar permissões por inferência.
- Se licença/assinatura estiver indisponível, manter a versão instalada e informar o motivo.

## Estado

Este documento define política e esquema de inventário. Não certifica que todos os componentes atuais foram auditados. Cada item precisa receber uma ficha de licença e hash antes de ser marcado como aprovado para redistribuição.

## Lotes propostos

- L1: listar todos os binários, bibliotecas, modelos, pesos, fontes e extensões incluídos nos artefatos Windows.
- L2: coletar manifests e licenças oficiais das versões exatas.
- L3: auditar flags de FFmpeg e dependências transitivas.
- L4: preencher catálogo e THIRD_PARTY_NOTICES automaticamente a partir de inventário revisado.
- L5: integrar o gate de licença ao trust provider usado pelo orquestrador.
- L6: CI bloqueia pacote com componente sem licença aprovada, hash ou notice obrigatório.

Estado dos lotes: planejados, ainda não executados. Este registro não é parecer jurídico; itens complexos devem receber revisão especializada antes de distribuição pública/comercial.



## L1 — evidências iniciais de inventário (08/12/2026)

Foram inspecionados os manifests atuais da variante Equipe:
- `src/Lyravoxen.Desktop/Lyravoxen.Desktop.csproj`: Microsoft.Web.WebView2 1.0.2903.40; NAudio 2.2.1; System.Speech 8.0.0; QRCoder 1.6.0; Whisper.net, Whisper.net.Runtime e Whisper.net.Runtime.NoAvx 1.8.1.
- `native/adblock/Cargo.toml`: crate próprio `lyravoxen-adblock` declara MPL-2.0; dependência `adblock` 0.13.6 com features embedded-domain-resolver, full-regex-handling e resource-assembler. A licença do crate direto não resolve automaticamente as licenças transitivas.
- `turbo-lyrics-cpu-requirements.lock`: Python 3.11 / Windows x64; inclui torch CPU, faster-whisper, CTranslate2, onnxruntime, PyAV e dependências transitivas com versões fixadas. O comentário fixa origem do Turbo-Lyrics em commit 6b5229ff22b2fb6b2d8b35b542c282f034aff8f2.
- Workflow baixa uBlock Origin Lite Edge release 2026.1124.1811 e tenta incluir LICENSE.txt; a própria etapa apenas emite warning se não conseguir baixar a licença.
- `tests/asset_integrity.py` verifica presença de assets/worker e DLL whisper.dll, mas não constitui inventário de licença.

**Status jurídico/técnico:** todos os itens acima permanecem `pending` até coletar licenças oficiais das versões exatas, dependências transitivas, hashes dos artefatos, notices e condições de redistribuição. Não inferir licença de pesos/modelos pelo pacote de código. O build atual ainda não prova quais pesos de modelos são empacotados em cada artefato.

**Próximo passo L1:** gerar SBOM/inventário a partir de publish Windows e locks efetivos (NuGet assets, Cargo.lock, Python lock e conteúdo dos artefatos), com hashes SHA-256 e origem, sem ativar/download de componentes novos.


## L1 — evidências iniciais de inventário (08/12/2026)
Manifests Equipe inspecionados:
- csproj: Microsoft.Web.WebView2 1.0.2903.40; NAudio 2.2.1; System.Speech 8.0.0; QRCoder 1.6.0; Whisper.net/Runtime/Runtime.NoAvx 1.8.1.
- Cargo.toml: crate próprio lyravoxen-adblock declara MPL-2.0; dependência adblock 0.13.6 com features embedded-domain-resolver, full-regex-handling e resource-assembler. Licenças transitivas não foram resolvidas.
- lock Python: CPython 3.11 / Windows x64, torch CPU, faster-whisper, CTranslate2, onnxruntime, PyAV e transitivas com versões fixadas; Turbo-Lyrics aponta para commit 6b5229ff22b2fb6b2d8b35b542c282f034aff8f2.
- workflow baixa uBlock Origin Lite Edge 2026.1124.1811 e tenta incluir LICENSE.txt; falha gera warning.
- asset_integrity.py verifica assets/worker/DLL, não licenças.
Todos os itens permanecem pending até coletar licenças oficiais exatas, transitivas, hashes, notices e direitos de redistribuição. Não inferir licença dos pesos a partir do código. Ainda não foi confirmado quais pesos estão no pacote final.
Próximo passo L1: gerar SBOM/inventário a partir do publish e locks efetivos, com SHA-256 e origem, sem baixar componentes novos.
