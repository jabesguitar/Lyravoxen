# Atualizações consentidas — primeiro lote funcional, 14/12/2026

Pedido: quando houver internet, descobrir versões novas das tecnologias, informar alterações e permitir aceite/adiamento. Protocolo universal em docs/JABESGUITAR_ENGINEERING_PROTOCOL.md.

## Implementação deste lote
- Reutiliza AiEngineUpdateCatalogService (GitHub/Hugging Face, 14 fontes e 5 modelos) e o painel Atualizações existente.
- Verificação automática de metadados em intervalo de 30 s, somente se rede disponível, modo não Offline, sem reprodução/abertura de faixa. Consulta integral bem-sucedida no máximo a cada 24 h; tentativas parciais com intervalo mínimo de 1 h na sessão. Requisições serializadas, sem downloads automáticos, cancelamento no fechamento.
- Modelos Hugging Face: automático consulta revisão imutável, manual inspeciona árvore e hashes. GitHub: release ou SHA imutável. Dependências diretas NuGet: inventário do Lyravoxen.deps.json e versão estável do endpoint oficial; ausência de inventário não vira versão fictícia. Não cobre todas as dependências transitivas e executáveis externos ainda.
- Decisões por identidade de versão/origem/digest, persistidas localmente por substituição atômica. Adiar a revisão não bloqueia futura revisão; aceitar é consentimento para preparação, não instalação. Download exige decisão e SHA-256; mantém staging. NuGet exige reconstrução do app, não troca DLLs.
- Contador de revisões no Assistente IA, atalho no menu circular existente, Ajuda atualizada. Sem modal sobre projeção nem motor extra.
- Testes de versão numérica, revisão antiga, digest alterado, decisão persistida, corrupção de arquivo. Teste de interface a executar via FlaUI.

## Limite deliberado
Ativação/rollback automáticos ainda não implementados. Um release upstream não é necessariamente compatível; antes de instalar: manifesto confiável/assinado, licença, compatibilidade, health checks por motor, transação/rollback e aceitação física. Para segurança e procedência, considerar TUF (https://theupdateframework.io/) e orientação oficial NuGet (https://learn.microsoft.com/nuget/api/package-base-address-resource). Não confundir hash publicado com assinatura independente. Sem despesa ou mudança de workflows.
