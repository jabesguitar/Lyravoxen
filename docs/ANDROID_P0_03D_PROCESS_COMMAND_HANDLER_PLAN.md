# P0-03D — extração gradual dos handlers de comando para serviços de processo

Status: PROPOSTA TÉCNICA / NÃO APROVADA PARA IMPLEMENTAÇÃO  
Data: 05/12/2026  
Base arquitetural observada: PR #17 P0-03A e PR #18 P0-03B.

## Objetivo

Reduzir a dependência de MainActivity/Compose para executar comandos do desktop externo, mantendo o coordinator process-scoped, a UI atual, o ACK após conclusão real e a reentrega em caso de cancelamento/falha. A extração deve ser incremental: nenhum handler deve ser movido apenas por estética se ele depende legitimamente de estado visual ou de navegação.

## Estado atual conhecido

- P0-03A criou LyravoxenApplication/LyravoxenAppGraph com stores, repositórios, executores e readiness compartilhados durante a vida do processo.
- P0-03B criou DesktopCommandCoordinator no processo. Ele consome ExternalDesktopActionBus, mantém no máximo um envelope em voo e entrega PendingDesktopCommand ao coletor da Activity atual.
- MainActivity ainda mantém o when(command) que resolve pedidos/offline/Bíblia/controle remoto usando lambdas e estado Compose.
- O bus é at-least-once somente durante a vida do processo; não prometer recuperação após process death. Persistência durável é um projeto separado.
- P0-03C adiciona recuperação de falha e evita capturar Error fatal, ainda em CI no momento desta proposta.

## Classificação proposta dos comandos

### Candidatos a serviço process-scoped (sem necessidade de navegação visual)
- RefreshOfflineLibrary: purgeExpired + allStrict em IO, atualizar estado de repositório.
- SaveRequestOffline: validar registro e usar OfflineRequestStore/serviço de importação, sem capturar Activity.
- RemoveOfflineCopy: remover arquivo e metadados de forma transacional.
- PlayOfflineCopy: pedir ao serviço Media3/MediaSession para tocar a cópia, com resultado verificável.
- RemoteControl: delegar ao RemoteControlCommandExecutor, sem depender de callbacks Compose.

### Comandos que precisam de coordenação com estado de UI
- OpenRequest: atualizar seleção/rota para abrir o pedido.
- PrepareRequestAsNext e AddRequestToQueue: validar entidade e emitir evento/estado para a fila visual ou serviço de fila.
- LoadBibleBooks, LoadBibleChapter, SelectBibleVersion: mover acesso de dados para BibleRepository/service; a UI apenas observa estado e navegação.
- Qualquer comando de seleção de workspace deve alterar estado compartilhado do DesktopRepository/ExternalDesktopSessionStore, não manter referência a Activity.

## Arquitetura proposta

1. Definir DesktopCommandResult tipado (Completed, NotFound, RetryableFailure, Rejected) para evitar null ambíguo como sucesso/falha.
2. Criar DesktopCommandService no AppGraph, com dependências explícitas de stores/repos/Media3/remote executor e CoroutineScope de processo.
3. Criar um reducer de estado de sessão para navegação e ações que precisam de UI; o serviço não armazena Activity, View, Context de tela ou callback Compose.
4. A Activity atual observa StateFlow/SharedFlow e apresenta mudanças; operações de domínio retornam resultado e não dependem da existência de tela quando não necessário.
5. Coordenador mantém a semântica de um comando em voo. ACK somente após o serviço confirmar conclusão durável ou a sessão de UI confirmar a operação exigida.
6. Em cancelamento de Activity, somente comandos ainda dependentes de UI são liberados; comandos de serviço process-scoped continuam sob o coordinator e não devem duplicar execução.
7. Idempotência por envelope/command ID deve ser avaliada antes de retry de ações com efeito externo (download, escrita/remoção de arquivo, envio remoto). Não presumir que todas as operações são idempotentes.

## Sequência incremental sugerida

- Lote A: inventariar cada branch do when(command), classificar efeitos colaterais, dependências e política de retry; criar tabela de contrato.
- Lote B: extrair apenas RefreshOfflineLibrary para serviço de processo e testar Activity recreation, readiness, erro de store e ausência de duplicidade.
- Lote C: extrair SaveRequestOffline/RemoveOfflineCopy com transação, rollback e integridade dos arquivos.
- Lote D: delegar RemoteControl a RemoteControlCommandExecutor e testar ACK/timeout/falha.
- Lote E: migrar Bíblia e navegação para repositórios + estado compartilhado, preservando UX.
- Cada lote tem PR draft e CI própria; não misturar com PR #18/#19 sem dependência explícita.

## Testes e critérios de aceitação

- ActivityScenario.recreate não cria outro coordinator nem duplica handlers.
- Comando aguardando UI é reentregue à nova Activity sem ACK prematuro.
- Comando de serviço não depende de Activity estar STARTED.
- Job bem-sucedido só recebe ACK após completar; Job cancelado ou falho não recebe ACK e é reentregue.
- Exceções recuperáveis são reportadas; CancellationException propaga; Error fatal não é absorvido.
- Efeitos colaterais não duplicam após retry; testar idempotência/command ID.
- Nenhuma alteração em Media3/MediaSession, metadados, fila, Pedidos, Bíblia ou arquivos offline sem teste de regressão.
- Nenhuma afirmação de durabilidade após morte do processo enquanto o bus continuar apenas em memória.

## Aprovação e métrica

Esta é uma proposta de arquitetura, não uma decisão aprovada. Não implementar, não mesclar e não atribuir peso funcional até confirmação do usuário e pré-registro de critérios/peso. P0-03A/B/C e este plano não geram pontos automaticamente por commits ou CI.


## Inventário source-backed atualizado — 05/12/2026

A leitura do código do PR #19 (SHA `234dd229a3f04b7da0b7ca8fd4dc2138d894a68f`) foi consolidada em `docs/ANDROID_P0_03D_HANDLER_INVENTORY_AUDIT.md`, incluindo handlers de Requests, Offline, Bíblia e Remote Control, dependências de Compose, limites Media3/SAF, riscos de ACK/idempotência e sequência incremental. Esse inventário é preparação documental. O status desta proposta permanece **NÃO APROVADA PARA IMPLEMENTAÇÃO**; aguardar confirmação explícita.
