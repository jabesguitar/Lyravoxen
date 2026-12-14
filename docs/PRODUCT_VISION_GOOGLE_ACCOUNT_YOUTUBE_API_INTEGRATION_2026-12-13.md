## 13/12/2026 — Ordem de produto: projeção progressiva, salvamento automático e conta multi-dispositivo

**Estado verificado:** Windows build [#4046](https://github.com/jabesguitar/Lyravoxen/actions/runs/49200505653), código b443c3cb171e5f7e1ad7dfa926bca52b79cea20d, completed/success, 7/7 jobs. Artefatos observados não expirados: x64 16712885739, portable 16712193121, installer 16711704764, checkpoint 16712169787. HEAD documental anterior e52a43cfb50bd37b7785039f723ce79f4d864beb. Não repetir #4046. Não confundir CI com validação musical real; marco 5/9 inalterado. Não reabrir benchmark/holdout/certificação pausados sem nova ordem.

### Requisitos explícitos do usuário
- Preparar automaticamente desde a chegada do link no Ao Vivo, Próxima Música ou Pedidos; começar antes do play sempre que possível, sem exigir marcação manual, sem atrasar playback por preparação integral. Prioridade Ao Vivo > Próxima Música > Pedidos; Gemini é opcional, motor híbrido transparente; manter demais ideias anteriores de sincronismo e Estúdio IA.
- Projetar cada bloco de 1–10 linhas (três é só exemplo) exatamente 1,0 s antes do início cantado da primeira palavra do bloco, segundo o relógio real da gravação; limitar início a zero quando necessário. Recalcular ao alterar tamanho dos blocos, seek/restart, troca de faixa e versão; preservar ocorrências e repetições legítimas, pausas e introduções. Não confundir linha individual com bloco.
- Consumir prefixo incremental suficientemente validado, não esperar conclusão integral; publicar snapshots monotônicos por gravação/revisão, sem trocar tempos já aprovados arbitrariamente. Validar identidade e evidência independente para cada bloco promovido; sem evidência, manter revisão/abstenção, não projetar conjectura. Nenhum contorno de trust, nenhuma simulação de áudio. Não interromper reprodução nem exibir letra errada quando o buffer de blocos válidos terminar; preservar controles de emergência.
- Botão IA circular existente representa progresso real da música relevante, independentemente do provedor; indeterminado quando não houver denominador real. Estados distintos para preparação, prefixo utilizável, processamento restante, validação final, persistência, conclusão, revisão/erro/cancelamento. Círculo cheio somente após todos os blocos validados e persistência local confirmada; upload separado, com pendência/erro próprios. Não apresentar 100% em falha de disco ou resultado parcial.
- Salvar automaticamente biblioteca, letra, cues, blocos, ocorrências, identidade composição/gravação/versão, fontes, confiança, versão de motor e revisões; reaproveitar somente correspondência validada, preservar revisão anterior e retomar trabalho interrompido sem promover resultado incompleto. Preservar também arquivos/projetos do Estúdio IA, repertórios/pastas, histórico, fundos e preferências portáveis, mídias autorizadas; separar preferências de hardware e segredos locais.
- Conta Lyravoxen autenticada por e-mail (ex.: Google ou fluxo de verificação equivalente); mesmo usuário em PC de casa e igreja deve receber biblioteca e arquivos privados sem refazer sincronismo. Login verificado, não mera string de e-mail; funcionamento offline, fila persistente, sincronização após reconexão e status independente. DeX/celular futuro com mesmo contrato, sem editar Android/APK/DeX agora.
- Exportação/importação de pacote portátil versionado, incluindo dados e mídias autorizadas; planilha/CSV opcional para inventário, não fonte de verdade. GitHub apenas código/memória de engenharia, nunca dados pessoais, letras/áudio sem licença ou chaves.

### Auditoria e decisão técnica (proposta, não implementação)
- Reutilizar AiPreparationCoordinator, AiPreparationStatusFeed, PreparationResultCache, CueTimeline e políticas de consenso/mapper existentes. #4046 trouxe status tipado, não comprova buffer incremental de produto nem círculo completo persistido. Auditar relógio e agrupamento antes de alterar XAML ou scheduler; manter controles e layout aprovados.
- Reutilizar LyricsCloudSyncService e MainWindow.LyricsCloudSync.cs: já transferem letra, cues, seções, ordem de ocorrências, ajustes e revisões; timer 40 s, pull/push por HTTPS/token compartilhado de Pedidos, cursor local, por VideoId não offline. Não é autenticação por conta nem sincronização de todos os arquivos. Isolar identidades de conta/workspace, cursores e filas por conta; não distribuir ADMIN_TOKEN como credencial de usuário. Reutilizar contrato de revisões com controle de concorrência, preservação de conflitos e upload idempotente, sem sobrescrever versão ativa durante culto.
- BackupService já cria ZIP local a partir de library.json, histórico, preferências, pedidos, fontes, Media e ProjectionBackgrounds; opção de pasta OneDrive. Ainda não cobre todos os perfis/cache/projetos. Auditar allowlist tanto na exportação quanto na restauração (hoje restauração verifica caminho sob root mas não limita tipos de arquivo permitidos), tamanho/hash/schema, staging e rollback; não transportar DPAPI, chaves, tokens, cookies, dados pessoais de pedidos sem opção/consentimento, executáveis ou modelos licenciados sem autorização. Nunca publicar backup no GitHub.
- Proposta local-first: manter armazenamento/backup atual e adaptar, não criar segundo motor nem escolher fornecedor obrigatório agora. Avaliar pasta privada de nuvem escolhida pelo usuário como opção de transporte; para login automático real, autenticação e armazenamento por usuário com isolamento servidor, quotas, revogação, exportação/remoção, TLS, consentimento e proteção de conflitos. Sem cobrança adicional, billing ou contratação. Se não houver infraestrutura gratuita adequada, entregar portabilidade local primeiro; não prometer nuvem ilimitada.
- Preparar por etapas: (1) mapear caminhos existentes para bloco, relógio, cache e persistência; (2) corrigir primeira lacuna comprovada com testes de prefixo e conclusão após save; (3) ampliar exportação segura e importação interoperável; (4) autenticação e sincronização privada reaproveitando infraestrutura existente, depois de verificação de custo/licença/segurança; (5) teste real de dois PCs e retomada offline. Não expandir fila artificialmente; manter Estúdio IA independente e prioridade de projeção.
- Aceite: blocos de 1, 3 e 10 linhas, início zero, pausas/repetições, seek, troca de vídeo, atraso de motor, cancelamento, erro de disco e recuperação; prefixo validado só, versão final durável e indicador verídico. Latência primeira projeção/total medidas em hardware real, sem promessa universal em segundos. Portabilidade: dois PCs com mesma conta, contas diferentes isoladas, concorrência/rede offline/reconexão/revogação, pacote corrompido, exclusão de segredos. CI sintético não substitui aceite real.
- Escopo: exclusivamente feature/ai-sync-original-left; main, Equipe, Android/APK/DeX intocados. Registro documental, sem mudança funcional, sem nova build por Markdown. Próximo código somente após pré-voo e lease do HEAD, um escritor e revisão de gates existentes.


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
