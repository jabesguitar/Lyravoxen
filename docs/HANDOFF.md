Lyravoxen - Memoria de continuidade (HANDOFF)

Ultima atualizacao: 13/12/2026

Regras do dono do projeto
NAO mexer na estrutura nem na ideia funcional do projeto.
NAO alterar workflows existentes sem avisar. Preferir criar arquivos novos.
O dono nao e programador: explicar em portugues simples ANTES de aplicar qualquer mudanca.
Economizar mensagens e tokens (plano gratuito).
Estado verificado em 13/12/2026
Repositorio publico: jabesguitar/Lyravoxen. Branch de trabalho: feature/ai-sync-original-left.
Aplicativo Windows (WPF, .NET 8): player do YouTube, janela de projecao, sincronizacao de letras e integracao com Holyrics.
O workflow "Windows build" roda a cada push: build, testes offline, testes Playwright, teste de interface (FlaUI) e geracao dos instaladores.
Problema encontrado: a etapa "Advance pre-registered Principal engineering queue" falhava com "Resource not accessible by integration" (token sem permissao de escrita). Foi contornado no commit "fix(ci): keep engineering queue pre-registered without blocked token" (compilacao #4030).
Compilacoes #4031 e #4032 falharam; a #4033 passou ("qualify WPF ComboBox in backing-vocal selector").
Existem avisos do compilador (nulabilidade e stackalloc em loop). Nao bloqueiam a compilacao.
Existe um checklist de aceitacao manual preparado no commit c96f1b7.
Workflow extra "Status log": somente leitura do projeto. Grava STATUS.md na branch status-log a cada ~15 minutos com as ultimas execucoes.
Ao retomar o trabalho
Ler README.md, a pasta docs/ e o STATUS.md da branch status-log.
Conferir as ultimas compilacoes e corrigir falhas pendentes.
Dizer ao dono o que entendeu e qual e o proximo passo, antes de alterar arquivos.
Registro de sessoes

(Acrescentar uma linha por sessao: data - o que foi feito - onde parou.)
