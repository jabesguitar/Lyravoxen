> Antes de qualquer trabalho, leia AGENTS.md, MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md. Este plano complementa as regras normativas do repositório.

# Plano de lotes — Sistema de Atualização do Estúdio IA

Data: 11/12/2026
Branch inicial: feature/ai-sync-equipe-right
Paridade obrigatória: feature/ai-sync-original-left
Escopo: Windows x64; não alterar main, Android/APK/DeX, layouts ou pipeline musical de produção.

## Estado confirmado
- #3728 / run 48850250636, SHA 719cb81a204d1d92dab0a2df86b46f21cf6d4bab: COMPLETED / SUCCESS.
- Seis jobs verdes: Sync Ubuntu, Sync Windows, Cloud Worker, Playwright, Windows build e FlaUI Equipe.
- Artefatos Equipe: Windows x64 ID 16556619804; portable ID 16558486745; installer ID 16557831440.
- AiEngineUpdateCatalogService consulta releases/commits GitHub e snapshots Hugging Face. Download GitHub exige HTTPS e digest SHA-256 publicado; vai para EngineStaging e não executa nem ativa.
- TechnologyEngineRegistry, PersistentTechnologyEngineRegistry e AtomicRuntimePromotion existem, mas TUF/Sigstore, download HF por arquivo/LFS, instalação isolada, health check e promoção integrada ao painel continuam pendentes.
- Painel Atualizações lista catálogo e permite selecionar/baixar artefato com digest; não anunciar que instala upgrades.

## Lotes pré-registrados — executar sequencialmente

### U1 — Integridade e segurança do staging (primeiro)
- Validar formato SHA-256 antes do download; nomes confinados à pasta staging; impedir path traversal e colisões concorrentes.
- Usar arquivo temporário exclusivo e limpeza garantida em cancelamento/falha; preservar limite 2 GiB, HTTPS e allowlist.
- Testar digest inválido, nome malicioso, cancelamento, falha HTTP, concorrência, hash incorreto, parcial removido e arquivo íntegro.
- Aceite: OfflineTests + CI Ubuntu/Windows + build Equipe. Depois portar seletivamente para Principal e validar independentemente.

### U2 — Catálogo HF com integridade por arquivo
- Consultar árvore/snapshot imutável; distinguir Git LFS de metadados.
- Exigir SHA-256 LFS, tamanho, licença e revisão imutável por arquivo necessário.
- Criar manifesto de staging por arquivo; nunca baixar modelo multi-GB sem confirmação explícita.
- Bloquear download se metadados/licença estiverem incompletos.

### U3 — Manifesto de engine e compatibilidade
- Ampliar manifesto com arquitetura, SO, CPU/AVX, RAM/VRAM/disco, runtime, idiomas/tarefa, licença SPDX, origem, revisão, hashes, dependências e faixa de versão do app.
- Resolver compatibilidade antes do download; bloquear downgrade silencioso e mudança de licença.
- Manter pins por projeto e relatório reproduzível.

### U4 — Proveniência e atualização assinada
- Implementar TUF root/targets/snapshot/timestamp, rotação/expiração de chaves, anti-rollback e política fail-closed.
- Verificar Sigstore/Cosign quando o upstream publicar identidade/proveniência verificável.
- SHA-256 confirma integridade em relação ao digest recebido, não autenticidade do publicador.
- Testes negativos de assinatura, expiração, rollback, chave desconhecida e metadados adulterados.

### U5 — Instalação isolada e extração segura
- Staging por engine/versão; validar tamanho, caminhos, symlinks, arquivos esperados e manifesto.
- Bloquear zip-slip/path traversal, links perigosos, arquivos inesperados e scripts arbitrários.
- Nunca executar README, post-install, custom node ou executável baixado sem adapter aprovado.

### U6 — Health check, promoção e rollback
- Adapter específico por runtime; instalação em diretório versionado isolado.
- Smoke test, versão, dependências e health check antes da promoção.
- Usar AtomicRuntimePromotion; preservar versão anterior e manifesto como par; rollback verificável.
- Falha não pode afetar motor ativo nem binário principal do Lyravoxen.

### U7 — Painel Atualizações e fila de tarefas
- Exibir canal Stable/Beta/Experimental, versões, changelog, compatibilidade, licença, origem, espaço e risco.
- Atualização automática só notifica; instalação sempre explícita e nunca interrompe job ativo.
- Download pausável/cancelável, progresso real, logs, retry, reparar/desinstalar e limpeza com contagem de referências.
- Não redesenhar rail nem geometria dos layouts.

### U8 — Paridade Principal/Equipe e entrega
- Portar seletivamente cada lote nas duas branches oficiais.
- Preservar Principal à esquerda e Equipe à direita; nunca copiar XAML entre variantes.
- Validar CI e quatro artefatos (Principal installer/portable, Equipe installer/portable) nos SHAs exatos.
- Revisar diffs protegidos e registrar evidências.

## Regras
1. Fechar cada lote com testes/evidências antes do seguinte; pré-registro não significa aprovação.
2. Não empilhar pushes enquanto Actions estiver ativa; workflow usa cancel-in-progress.
3. Não alterar main, não fazer merge, não tocar Android/APK/DeX.
4. Não instalar/executar automaticamente modelos, runtimes ou custom nodes.
5. Não declarar instalação concluída quando só houve consulta ou download para staging.
6. Não alterar engine musical ativa, cues, player, scheduler ou projeção nesta frente.
7. Portar para Principal seletivamente, preservando diferenças legítimas.

## Estado
- U1 pré-registrado; implementação ainda não iniciada neste checkpoint.
- U2–U8 pré-registrados; aguardam gates anteriores.
- Nenhum lote concluído sem CI e artefatos exigidos.