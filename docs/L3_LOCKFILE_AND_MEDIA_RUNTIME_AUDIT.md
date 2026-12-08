> Protocolo obrigatório: leia AGENTS.md, MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md antes de continuar.

# L3 — Auditoria de lockfiles, runtimes e codecs de mídia

**Data:** 08/12/2026  
**Status:** diagnóstico inicial; ainda sem alteração de dependências ou runtimes.

## 1. Objetivo

Fechar a reprodutibilidade dos componentes que participam do build e da execução offline do Lyravoxen. Cada componente deve ter versão imutável, origem, hash de artefato, grafo transitivo, licença, notices e plataforma/arquitetura de destino.

## 2. Evidências atuais

### Cargo / Rust — motor nativo de adblock

Arquivo: `native/adblock/Cargo.toml`.

- O manifesto declara `adblock = "0.13.6"` e features `embedded-domain-resolver`, `full-regex-handling`, `resource-assembler`.
- Não foi encontrado `native/adblock/Cargo.lock` versionado na árvore consultada.
- Workflow executa `cargo build --manifest-path native/adblock/Cargo.toml --release --target x86_64-pc-windows-msvc` sem `--locked`.
- Cache do Cargo é indexado por hash de Cargo.toml, sem Cargo.lock.

**Risco:** a resolução de transitivas pode variar ao longo do tempo dentro dos intervalos permitidos pelo Cargo. Builds antigos podem não ser reproduzíveis somente a partir do commit.

**L3a/L3b:** gerar Cargo.lock em toolchain controlada, revisar todas as dependências, guardar licença/versão/hash, commitar o lock, mudar build para `cargo build --locked` e ajustar cache para incluir Cargo.lock. Não atualizar versões de forma incidental.

### NuGet / .NET

- Desktop target: `.NET 8.0-windows`, WPF/Windows Forms; publish Windows x64 self-contained.
- Pacotes diretos observados: WebView2 1.0.2903.40, NAudio 2.2.1, System.Speech 8.0.0, QRCoder 1.6.0, Whisper.net/Runtime/Runtime.NoAvx 1.8.1.
- Não foi encontrado `Directory.Packages.props`, `packages.lock.json` ou lock NuGet versionado.
- Workflow executa `dotnet restore` sem `--locked-mode`.

**Risco:** as versões diretas são fixadas, mas o grafo transitivo restaurado não fica congelado por arquivo de lock versionado.

**L3a/L3b:** gerar `packages.lock.json` a partir de restore limpo e validado; revisar dependências transitivas e licenças; ativar `RestoreLockedMode`/restore em locked mode nos builds de release. Não copiar csproj entre Principal e Equipe; cada branch tem diferenças próprias.

### Python / Turbo-Lyrics

Arquivo: `src/Lyravoxen.Desktop/Services/turbo-lyrics-cpu-requirements.lock`.

- O lock lista versões de pacotes diretos e transitivos.
- Workflow instala pip fixado, instala o lock com `--no-deps`, executa `pip check` e valida versões via importlib.metadata.
- O lock não contém hashes SHA-256 dos wheels; a instalação não usa `--require-hashes`.
- Código Turbo-Lyrics é fixado no commit `6b5229ff22b2fb6b2d8b35b542c282f034aff8f2`.
- Checkpoint Wav2Vec2 PT é fixado na revisão `634ac655299b`.

**Risco:** versões fixadas reduzem deriva, mas não garantem que o wheel baixado seja o mesmo artefato auditado. Plataforma/ABI e índices de download também importam.

**L3a/L3b:** gerar hashes para cada wheel de Windows x64/CPython 3.11, definir origem/índice confiável e habilitar `--require-hashes`; revisar separadamente os wheels de Torch CPU, CTranslate2, ONNX Runtime, PyAV e dependências transitivas. Não introduzir hashes sem confirmar disponibilidade de todos os wheels para a plataforma alvo.

### FFmpeg / PyAV / codecs

- Workflow `.github/workflows/turbo-lyrics-windows-compat.yml` procura `ffmpeg`; se ausente, instala pacote Chocolatey `ffmpeg` sem versão explícita.
- Workflow registra apenas `ffmpeg -version`; não registra `-buildconf`, SHA-256 do pacote, DLLs vinculadas ou codecs habilitados.
- A etapa ocorre no workflow de compatibilidade Turbo-Lyrics. Não há evidência nesta auditoria de que o pacote Chocolatey seja copiado para o publish/installer principal.
- O lock Python contém `av 18.1.1` (PyAV), cujo wheel pode incluir componentes FFmpeg; confirmar o conteúdo efetivo do wheel e licenças/flags dos codecs.

**L3c:** registrar `ffmpeg -version` e `ffmpeg -buildconf`, inspecionar o wheel PyAV e o publish final; distinguir dependência exclusiva de CI, runtime instalado pelo usuário e binário redistribuído. Só então decidir se é necessário pin de FFmpeg no workflow e quais notices/obrigações aplicar. Não assumir LGPL/GPL sem configuração exata.

## 3. Plano de execução

| Lote | Entrega | Critério de aceite |
|---|---|---|
| L3a | Coleta de grafos reais NuGet/Cargo/Python e hashes dos artefatos | Manifesto completo e reproduzível anexado à CI |
| L3b | Cargo.lock + --locked; packages.lock.json + RestoreLockedMode; Python lock com hashes | Build limpo passa nas duas variantes e reproduz as versões |
| L3c | FFmpeg/PyAV buildconf, versão, DLLs e codecs | Matriz de distribuição e licença por artefato |
| L4 | SBOM SPDX/CycloneDX + THIRD_PARTY_NOTICES | Cada publish tem SBOM e notices completos |
| L5/L6 | Trust provider e gate de release | Pacote não é liberado com dependência/hash/licença/notice pendente |

## 4. Regras de segurança e continuidade

- Não alterar `main`.
- Não atualizar versões de dependências apenas para resolver warnings.
- Não copiar csproj, workflow ou layout de uma variante para a outra.
- Não inserir hashes inventados ou usar SHA de arquivo diferente.
- Não marcar licença aprovada com base somente no repositório do projeto.
- Não mudar o pacote final sem comparar tamanho, DLLs, recursos e testes de instalação.
- Toda alteração funcional deve ser pré-registrada nos arquivos de continuidade, seguida por commit e CI terminal nas duas variantes.

**Conclusão:** L3 está em diagnóstico. Os principais riscos são Cargo sem lock, NuGet sem lock versionado, Python sem hashes de wheel e FFmpeg sem versão/buildconf fixados no workflow de compatibilidade. Nenhuma dependência foi atualizada ou removida nesta etapa.
