# 14A — Trust independente para engines de alinhamento

**Branch de desenvolvimento:** `feature/ai-sync-original-left` (Principal)
**Estado:** auditoria concluída; implementação criptográfica ainda pendente; promoção permanece bloqueada.

## Diagnóstico confirmado no HEAD c8f830d

1. `AutonomousAlignmentOrchestrator` já exige `IAlignmentEngineTrustProvider` não nulo e `IsTrusted(...)` verdadeiro para elegibilidade. Ausência do provider exclui a engine.
2. A interface não tem implementação de produção identificada. O adapter fornece `CodeSha256` e `ModelSha256`; esses valores podem ser autodeclarados e não constituem atestação.
3. `WhisperXRuntimeAttestationValidator` recalcula hashes do diretório de modelo e do script worker e compara com manifesto local. O próprio código delimita corretamente que isso é integridade local, não assinatura de origem, licença aprovada ou precisão acústica.
4. O trust provider da calibração N6 também é uma interface injetada; sem raiz independente, a política permanece BLOCKED.

## Contrato exigido para fechar 14A

Um manifesto assinado por uma autoridade independente deve vincular, no mínimo:

- schema e identificador do emissor/chave, validade temporal e política de revogação;
- engine ID, versão, origem imutável (release/tag/commit) e hash do payload de código/runtime efetivamente instalado;
- model ID, revisão imutável, hash dos bytes efetivamente instalados e origem do download;
- licença SPDX do código e dos pesos/modelo, referência da evidência de licença e status de redistribuição;
- worker/adapter hash, plataforma/arquitetura suportada e versão do manifesto.

A assinatura deve cobrir uma serialização canônica versionada do manifesto. O verificador deve validar assinatura, chave confiável, validade/revogação, identidade exata e hashes recalculados localmente. Qualquer campo ausente, chave desconhecida, assinatura inválida, hash divergente, licença pendente ou manifesto expirado deve retornar deny/abstain com reason code estável.

## Separação de responsabilidades

- Integridade local: hash calculado dos bytes instalados.
- Proveniência/autenticidade: assinatura verificada por chave pública provisionada fora do pacote de engine.
- Licença: evidência documental por artefato exato; assinatura não substitui análise jurídica/licença.
- Qualidade acústica: benchmark/corpus independente; trust não é score musical.

Não fixar chave pública fictícia nem gerar assinatura de teste como se fosse confiança de produção. O verificador pode aceitar trust anchors injetados pelo host; testes usarão chaves efêmeras exclusivamente para provar o protocolo. A configuração de produção deve permanecer deny-all enquanto não houver chave legítima provisionada por processo revisado.

## Critérios de teste

- assinatura válida + identidade e hashes exatos → trusted no teste isolado;
- assinatura alterada, payload alterado, chave desconhecida ou chave removida → untrusted;
- engine/version/model/revision/hash divergentes → untrusted;
- licença ausente/NOASSERTION/pending → untrusted;
- manifesto expirado ou revogado → untrusted;
- ausência de trust store/provider → deny-all;
- rotação de chave deve suportar sobreposição controlada e revogação sem aceitar manifests antigos revogados.

## Dependências externas que impedem conclusão

1. Autoridade/owner legítimo para emitir os manifests e operar a chave privada de assinatura.
2. Trust anchor público obtido por canal independente e provisionado no host/release process.
3. Inventário dos hashes reais dos runtimes, workers e modelos baixados no ambiente de instalação.
4. Fechamento de licenças pendentes por artefato exato.

Até esses itens existirem, 14A fica **AUDITED / BLOCKED**, engines não são promovidas e o score acústico permanece 92/100. Fixtures criptográficas futuras não serão evidência de confiança de produção.

## Próxima ação técnica

Implementar o verificador de manifesto assinado e testes com chaves efêmeras, mantendo a implementação de produção sem trust anchor (deny-all). Em seguida avançar para os gates 14B/14C somente quando houver engine real e gravação PT-BR autorizada; preparar 14D/14E como protocolos de medição e corpus, sem inventar hardware ou gravações.
