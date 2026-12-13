# Diretriz de produto — Conta, YouTube API e serviços integrados

Data: 13/12/2026
Branch de registro: `feature/ai-sync-original-left`
Status: DECISÃO DE PRODUTO REGISTRADA; implementação futura, não disponível ainda.

## Objetivo
A configuração de YouTube deve ser parte permanente do Lyravoxen distribuído, e não apenas um procedimento de teste ou uma exigência técnica apresentada a cada usuário. A experiência desejada é permitir que a pessoa instale o aplicativo, configure sua conta/serviços dentro dele e comece a pesquisar músicas sem precisar navegar manualmente por consoles externos sempre que possível.

## Organização funcional desejada
1. **Conta Google / conexão**: área dentro do navegador integrado do YouTube para orientar a conexão da conta Google. Login Google não cria nem habilita automaticamente uma chave de API.
2. **YouTube Data API v3**: integração de pesquisa oficial, com estado visível (não configurada, pronta, erro de autenticação/cota) e ação de testar conexão.
3. **Chave gerenciada pelo serviço Lyravoxen (padrão desejado)**: avaliar backend próprio que mantenha credencial no servidor, faça chamadas de pesquisa e aplique autenticação por usuário/instalação, limites, monitoramento, proteção contra abuso e gestão de cotas. Nunca embutir segredo central no executável.
4. **Chave própria opcional**: permitir que usuário avançado informe sua própria YouTube Data API key como alternativa, armazenada localmente com DPAPI CurrentUser. Não sincronizar nem copiar arquivo DPAPI entre computadores.
5. **Gemini independente**: manter a chave Gemini e sua configuração separadas da autenticação/YouTube.
6. **UX na aba do navegador YouTube**: apresentar conta/serviços, estado da API, botão para configurar/abrir credenciais oficiais quando necessário, campo opcional de chave própria, salvar/limpar e testar conexão. Evitar duplicar controles já existentes em Configurar Gemini; migrar ou oferecer um ponto único de entrada com compatibilidade.
7. **Multi-computador**: no modo de chave própria, cada computador/perfil Windows cadastra sua própria chave. No modo gerenciado, o usuário autentica no serviço Lyravoxen e recebe autorização do backend, sem distribuir segredo do servidor aos clientes.

## Requisitos, riscos e critérios antes de produção
- Validar termos e políticas atuais do Google/YouTube, requisitos de OAuth, uso permitido da API, limites e processo de verificação quando aplicável.
- Confirmar cota real disponível e custo operacional; a cota local de 20 buscas/dia atualmente implementada não substitui nem aumenta a cota Google.
- Implementar backend com segredo em armazenamento seguro, autenticação de cliente, rate limiting por usuário/instalação, telemetria sem registrar chaves, rotação/revogação e proteção contra abuso.
- Não alegar que login Gmail/Google habilita API ou gera credenciais automaticamente.
- Não distribuir chave central em appsettings, binários, repositório, logs ou instaladores.
- Exibir claramente qual modo está ativo (serviço Lyravoxen ou chave própria) e erros acionáveis.
- Testar em dois computadores Windows distintos, incluindo persistência, troca de conta, revogação, limites, falha de rede e recuperação.
- Só considerar o modo central pronto após teste de segurança, conformidade, carga/cotas e fluxo real ponta a ponta.

## Separação entre decisão e implementação
- **Decisão do usuário**: quer configuração integrada ao aplicativo, disponível para todos os usuários e em cada instalação; não quer obrigar o usuário comum a recorrer ao Google Cloud para criar chave.
- **Proposta técnica**: backend central gerenciado como padrão, chave própria opcional como fallback.
- **Ainda não implementado**: backend central, autenticação de usuários Lyravoxen, gerenciamento central de cotas e experiência completa de conexão.
- **Já existente no checkpoint #4013**: campo de chave YouTube separado da Gemini, armazenamento DPAPI local, contador local de 20 chamadas/dia UTC e pesquisa oficial YouTube Data API v3. Os atalhos de configuração abrem o Google Cloud; não criam a chave automaticamente.

## Escopo protegido
Trabalhar somente em `feature/ai-sync-original-left` para este fluxo. Não alterar `main`, branch Equipe, Android/APK/DeX. Não declarar a sincronização acústica real concluída por causa desta configuração.
