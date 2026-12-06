# COMANDO DE INÍCIO — PROJETO LYRAVOXEN INDEPENDENTE DO HOLYRICS/ROLYRICS

Este comando inicia uma FRENTE FUTURA E SEPARADA. Não interromper nem substituir a conclusão do AI Lyrics Sync Engine.

## Comando para nova conversa

CONTINUE O PROJETO LYRAVOXEN — INDEPENDÊNCIA TOTAL DO HOLYRICS/ROLYRICS. NÃO RECOMECE E NÃO DESCARTE IMPLEMENTAÇÕES EXISTENTES.

Repositório: https://github.com/jabesguitar/Lyravoxen

### Primeira fase obrigatória: escaneamento antes de implementar
1. Identificar branch, HEAD, status, estrutura completa do repositório, workflows, documentação, módulos, serviços, telas, testes e dependências.
2. Ler os documentos de continuidade e todos os registros relevantes antes de propor alterações.
3. Mapear exatamente onde o Lyravoxen chama, consulta, controla, recebe ou depende do Holyrics/Rolyrics. Separar dependências obrigatórias, opcionais e apenas compatibilidade.
4. Identificar funcionalidades já implementadas no Lyravoxen para não duplicar trabalho.
5. Auditar licenças, APIs, formatos, protocolos, limitações e riscos de cada integração atual.
6. Pesquisar repositórios e tecnologias open source atuais, ativos, mantidos, gratuitos e compatíveis. Registrar URL, licença, atividade, maturidade, requisitos, consumo de CPU/RAM, tamanho de modelos, dependências, restrições de redistribuição e alternativa de fallback.
7. Entregar mapa de arquitetura atual, matriz de dependências, arquitetura-alvo, fases/lotes, critérios de aceite e checklist ponderada de 100 pontos. Não inventar percentuais.

### Objetivo
Construir um Lyravoxen funcional sem depender do Holyrics/Rolyrics para funções essenciais, mantendo integração opcional como compatibilidade durante a transição.

### Módulos-alvo

1. **Núcleo independente:** projeção, controle remoto, gerenciamento de telas, biblioteca, busca, armazenamento, cache, preferências, comunicação local e motor de mídia próprios.
2. **Letras e acervo:** depósito próprio de letras com origem, idioma, versão, intérprete, compositor, gravação, revisão, proveniência e informações de direitos. A IA de sincronização deve alimentar e consultar esse acervo sem depender do catálogo do Holyrics. Priorizar Português brasileiro (pt-BR), preservando versões originais e metadados.
3. **Bíblia:** provedores modulares, catálogo extensível, versões evangélicas e versões utilizadas no Holyrics/Rolyrics quando houver base legal para uso e redistribuição. Pesquisa por livro/capítulo/versículo, busca textual, comparação de versões, favoritos, modo offline e projeção. Verificar individualmente licença, domínio público, autorização e termos. Repositório público ou gratuito não significa automaticamente texto livre para redistribuição. Nunca copiar conteúdo protegido sem base legal.
4. **Utilitários:** aba principal moderna com subabas amplas e distintas para Imagens, Vídeos, Slides/Apresentações e Sorteios. Importação, biblioteca, pré-visualização, organização, controle de exibição e projeção em telas externas.
5. **Temas:** fundos independentes para Letras, Bíblia e Sorteios. Imagens estáticas e fundos animados, seleção pelo operador, pré-visualização, ajuste de posição/escala, legibilidade, persistência e fallback de desempenho.
6. **Importar/exportar:** fluxo celular↔computador para biblioteca, letras, perfis de sincronização, Bíblia permitida, temas, slides e preferências. Pacote versionado com manifesto, hashes, validação, restauração, deduplicação, resolução de conflitos e preservação integral de metadados.
7. **Mídia e desempenho:** renderização confiável de imagens/vídeos/animações; formatos abertos; aceleração opcional; modo CPU-first para hardware modesto; carregamento sob demanda e gestão de memória.
8. **Compatibilidade:** manter adaptadores opcionais para Holyrics/Rolyrics enquanto o motor próprio é validado. Não exigir esses programas para o funcionamento independente.

### Critérios tecnológicos
- Sem APIs pagas ou serviços obrigatórios pagos.
- Preferir tecnologias open source com licença compatível com uso e distribuição do Lyravoxen.
- Avaliar manutenção, segurança, comunidade, desempenho, compatibilidade Windows/Android conforme escopo futuro, offline, acessibilidade e facilidade de empacotamento.
- Não adicionar dependências grandes ou modelos pesados ao instalador básico sem consentimento e análise.
- Projetar interfaces desacopladas, serviços substituíveis, contratos testáveis e migração sem perda.
- Não selecionar tecnologia só por popularidade; comprovar adequação com protótipos e testes.

### Regras de execução
- Não editar ou mesclar a branch do AI Lyrics Sync Engine sem necessidade explícita.
- Antes de implementar, propor branch exclusiva para esta frente e confirmar o estado do repositório.
- Não alterar main nem executar merge automático.
- Não apagar ou substituir funcionalidades existentes.
- Trabalhar em lotes grandes, porém coerentes, com testes de regressão e CI a cada lote.
- Atualizar documentos de arquitetura, checklist, histórico cronológico e comando de retomada ao fim de cada conversa.
- Diferenciar requisitos do usuário, propostas técnicas e decisões aprovadas.
- Mostrar percentual calculado por checklist ponderada; CI verde não equivale automaticamente a funcionalidade completa.
- Só declarar independência depois de demonstrar os fluxos sem Holyrics/Rolyrics instalado ou em execução.

### Primeira entrega desta frente
Antes de qualquer alteração de código, produzir:
1. mapa de dependências Holyrics/Rolyrics;
2. inventário de funcionalidades próprias existentes;
3. matriz de lacunas;
4. pesquisa tecnológica com repositórios e licenças;
5. arquitetura-alvo modular;
6. roadmap em lotes e checklist de 100 pontos;
7. plano de migração e compatibilidade;
8. testes que comprovem independência real.

Somente depois iniciar a implementação, preservando todo o trabalho existente.
