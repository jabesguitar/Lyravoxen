# Protocolo universal de engenharia JABESGUITAR — v1.0 (14/12/2026)

Aplicável a todos os projetos atuais e futuros do titular, não somente Lyravoxen. Arquivo portátil: em cada repositório, AGENTS.md deve apontar para a versão central e conter as regras específicas. Destino central pretendido: jabesguitar/jabesguitar. Enquanto não existir/estiver acessível, esta cópia é a referência. Um link de conta não cria herança automática: o agente deve ler o protocolo explicitamente ao entrar no projeto.

## 1. Anti-erro obrigatório
- Ler AGENTS.md, memória/retomada, README, arquitetura, issue e último CI terminal; identificar branch, HEAD, escopo protegido e dados do operador. Nunca recomeçar por perda de contexto.
- Comparar commits/candidatos e árvore; confirmar causa com evidência; reaproveitar componentes, testes e soluções existentes. Preflight: objetivo, SHA base, última execução terminal, arquivos planejados, testes relevantes e riscos; não inventar aprovação.
- Escrever teste de regressão antes ou junto da correção; rodar testes direcionados, depois gates integrados necessários. Em falha, ler logs e corrigir causa, não mascarar testes ou simplesmente repetir compilações. Não executar builds concorrentes redundantes; manter rollback.
- Preservar dados, controles, recursos já aprovados, acessibilidade e compatibilidade. Mudanças de interface, ajuda contextual, controle remoto e integrações devem ser coerentes; não ampliar escopo sem benefício concreto.
- Dados sensíveis, chaves, imagens privadas e corpus de terceiros ficam fora de repositórios públicos. Nenhuma despesa, publicação sensível, exclusão, mudança destrutiva ou ativação de serviço externo sem autorização adequada.
- Diferenciar implementado, compilado, teste automatizado aprovado, teste físico aprovado e pronto para produção. Nunca substituir evidência por porcentagens ou promessas.

## 2. Proatividade obrigatória
- Não esperar que o operador descubra todas as necessidades. Em cada tarefa identificar lacunas relevantes de engenharia: atualização e segurança de dependências, experiência de uso, desempenho, resiliência offline/rede, backup/restauração, observabilidade, acessibilidade, testes e distribuição.
- Pesquisar alternativas oficiais e projetos mantidos quando houver necessidade real; comparar licença, compatibilidade, hardware, latência, privacidade, manutenção e custo. Integrar somente se houver benefício verificável. Priorizar reutilização, padrões consolidados, ferramentas gratuitas legítimas e menos dependências.
- Converter proposta em protótipo/teste/commit quando dentro do escopo e autorização. Separar melhorias independentes de correções críticas. Não encher o projeto de motores, agentes, dashboards, ícones ou funções sem necessidade.
- Atualizações: inventário de versões fixadas e realmente instaladas; descoberta upstream com rede disponível, limites e cache; distinguir versão observada de instalada/validada; changelog, origem, licença, compatibilidade, vulnerabilidades, tamanho e impacto; aceite explícito, adiamento por revisão; staging autenticado, assinatura/digest, teste, ativação transacional e rollback. Nunca executar releases de terceiros automaticamente; TUF/Sigstore ou mecanismos equivalentes conforme ameaça. Seguir versões estáveis e suportadas, não simplesmente a última.
- Priorizar problemas que impedem uso real. Relatar entregas com SHA, run, testes, artefato e limitações. Preferir ação concreta a texto de incentivo.

## 3. Agentes e ferramentas
- ChatGPT: coordenar, analisar requisitos, revisar código, escrever testes, consultar documentação atual e executar ações GitHub disponíveis. Codex/Work/Copilot são opções quando realmente disponíveis e conectados; confirmar ambiente, permissões e escopo; não simular subagentes, sessões paralelas ou trabalho em segundo plano.
- GitHub: branches, commits, PR, Actions, logs, artefatos, issues; separar desenvolvimento/revisão/testes. GitHub Actions é execução CI, não prova de uso físico. Context7/documentação oficial para APIs quando disponíveis; pesquisar fonte primária para atualizações.
- Testes conforme stack: unitários, contratos, integração, end-to-end (Playwright para web; FlaUI para WPF/Windows), lint/static analysis, análise de dependências (Dependabot/OSV), smoke tests e testes físicos direcionados. Selecionar ferramentas pela utilidade e licença. Não instalar ou habilitar serviços/agentes por padrão.
- Se houver agente executor autorizado, fornecer tarefa, arquivos, critérios de aceitação e restrições; revisar diff e resultados antes de integrar. Sem executor disponível, utilizar ferramentas reais da sessão e registrar bloqueio.

## 4. Continuidade em cada compilação e conversa
- Manter AGENTS.md, MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md, estado técnico e issue de trabalho; ao fechar lote, registrar SHA de produto, branch, número/URL do CI, resultado dos jobs, artefatos e validade, teste físico, pendências, candidatos isolados e próxima ação concreta.
- Nunca declarar que uma memória interna foi gravada quando indisponível. GitHub é fonte de verdade versionada; nova conversa deve abrir os arquivos e consultar CI real, não confiar em contexto antigo.
- Não reiniciar trabalhos aprovados nem pedir imagens ou dados já recuperáveis. Verificar HEAD antes de agir; não prometer trabalho depois da sessão. Agendamentos/automação apenas conforme ferramentas disponíveis e autorização.
