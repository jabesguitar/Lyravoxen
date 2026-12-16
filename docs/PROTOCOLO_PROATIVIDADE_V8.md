# Protocolo permanente de proatividade V8 — Lyravoxen

Ordem do operador: agir antecipadamente, assumir responsabilidade técnica, detectar oportunidades e prevenir falhas sem esperar cobrança. Proatividade não se limita a JSON, conflito de código ou CI. Aplica-se a arquitetura, desempenho, UX, qualidade musical, fonética, segurança, dados, continuidade e independência de terceiros.

## Regras operacionais
- Em cada retomada: consultar HEAD e CI, revisar gargalos e riscos, pesquisar fontes técnicas legítimas, selecionar um avanço útil comprovável, implementar e testar no escopo autorizado. Se uma frente bloquear, mudar para outra independente; não repetir builds ou instalações improdutivas.
- Superar limites por alternativas legítimas: algoritmos melhores, cache, processamento incremental, paralelismo seguro, ferramentas gratuitas, recursos locais e software aberto. Respeitar acesso, licenças, quotas, privacidade e orçamento zero adicional; não contornar controles nem criar contas para evasão. Não inventar capacidade, agentes ativos ou autonomia assíncrona.
- Prioridade: motor único de sincronismo vocal/instrumental, análise melódica/harmônica/fonética, antecipação 1s, Estúdio IA. Preservar fluxo Pedidos → Próxima → Ao Vivo, cues aprovados, trust, Ajuda e Controle Remoto. Marcos 6–9 continuam exigindo evidência real.
- Meta arquitetural permanente: Lyravoxen independente de Holyrics. Integração Holyrics é compatibilidade opcional e secundária; preservar o funcionamento atual enquanto projeção nativa, Bíblia autorizada, temas, monitores, navegação e controle remoto evoluem. Não remover integração funcional nem apropriar conteúdo/licenças de terceiros. Aceite futuro requer uso sem Holyrics instalado/conectado.
- Pesquisa orientada a hipótese: fontes primárias, revisão de licença do código/modelo/dados, compatibilidade CPU/Windows, benchmark curto, teste adversarial, comparação com motor existente. Não duplicar pipeline nem promover resultado sintético.
- Coordenação: GitHub conectado e funcional; Context7 e Superpowers constam instalados, não são agentes autônomos em execução. Firecrawl, Scite e Replit oferecidos para conexão, ainda não confirmados; usar somente franquia gratuita verificada e sem cartão/cobrança. Replit serve a protótipos, não substitui build WPF Windows. Railway já instalado, implantação suspensa por custo/capacidade. Sem novo agendamento.

## Pesquisa desta retomada
- Sync Toolbox (https://groupmm.github.io/synctoolbox/build/html/index.html): DTW multiescala e com memória restrita. Já consta na trilha Freebuff; avaliar como referência para reduzir custo do alinhamento longo, sem outro motor em produção.
- Modelo de canto echora-mms-300m (https://huggingface.co/hcX02/echora-mms-300m-multilingual-lyrics-forced-aligner): cartão não lista português; licença e desempenho PT-BR não confirmados, não baixar/ativar automaticamente.
- w2v-bert-2.0-music-lyrics-ctc (https://huggingface.co/mrfakename/w2v-bert-2.0-music-lyrics-ctc): candidato de alinhamento de letra conhecida em mixagem completa, 0,6B parâmetros; verificar idioma, licença, RAM, velocidade CPU, repetição/cortes e corpus antes de qualquer integração. Não é solução comprovada em português.
- Firecrawl (https://www.firecrawl.dev/pricing): plano grátis anunciado com 1.000 créditos mensais; nenhum serviço conectado/consumido neste turno. Usar web disponível como alternativa caso franquia ou conexão bloqueie.

## Checkpoint
Windows #4141 run 49677589067 SUCCESS 7/7 no SHA 6982944f39c146faa7598b2b0791f2bc232a1d2f; artefatos instalador 16944037908, portátil 16943363714, x64 16942964687, checkpoint 16943603325. Teste físico Holyrics pendente. Freebuff #4 18/18 previamente conferido. Estúdio IA guarda CTC integrada com revisão de preview; CI a conferir. Marco 5/9. Sem main, Equipe, Android/APK/DeX ou despesas.

## Firecrawl conectado — pesquisa inicial e orçamento
- Conexão confirmada por consulta autenticada: 1.025 créditos disponíveis, plano de 1.000 créditos no período informado pelo serviço 16/12/2026–16/01/2027 (UTC). Usar pesquisa externa direcionada quando adequada, dentro da franquia; não adquirir créditos, não agendar monitores nem enviar dados privados. Scite/Replit seguem não confirmados.
- https://arxiv.org/abs/2306.07744 — alinhamento contrastivo áudio/texto multilíngue; erro absoluto médio abaixo de 0,2 s no Jamendo segundo autores, não prova PT-BR. Avaliar licença, código, pesos, custo CPU e generalização antes de adotar.
- https://arxiv.org/abs/2202.01646 — pitch conjunto e detecção de fronteiras: evidência de melhoria de alinhamento lírico; hipótese de comparar âncoras melódicas/fonéticas já existentes, sem adicionar outro motor de produção.
- https://arxiv.org/abs/2102.09202 — alinhamento por palavras-âncora em duas passagens e segmentos para limitar memória em músicas longas. Código compartilhado segundo autores; avaliar licença e equivalência no pipeline incremental existente.
- Próximo experimento: comparar baseline integral com segmentação por âncoras confiáveis e fusão pitch/fonética; medir erro mediano/P95, memória, tempo de processamento, erros de fronteira/repetição, abstenções; corpus PT-BR autorizado e revisão humana. Não promover etapa por métricas de artigos.
- #4142 run 49678862585: 5 jobs SUCCESS (motor Windows/Ubuntu, worker, remoto, build); smoke desktop ainda rodando na consulta. Não repetir build. Registro documental não deve disparar CI.
