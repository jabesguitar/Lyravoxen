# CHECKPOINT — correção do teste multi-display e CI acelerada
Data local: 03/12/2026
Branch: feature/android-foundation
Código antes do workflow batch: a867daa362c079843ad4513f8f53ba827f58974d

## Fatos confirmados
- #284 SUCCESS 83/83 e #285 SUCCESS 88/88.
- #300/#301 Kotlin compile SUCCESS, mas instrumentação falhou porque o teste exigia Presentation em vez de aceitar a nova Activity independente.
- Teste instrumentado adaptado para Activity ou Presentation, baseado no estado real do processo.
- Activity expõe estado de frame tracking para teste.
- Controller faz fallback para Presentation se Activity não for observada em 5 segundos e memoriza rejeição até o display desconectar/reconectar.
- Workflow Android alterado para concorrência por ref e cancel-in-progress=true, cancelando builds obsoletas.

## Próxima ação
Aguardar o run novo do HEAD; validar unit tests, instrumentação e APK. Não reduzir cobertura. Migrar o MainPanel completo depois da validação.

Progresso global permanece 40% até CI verde; sem homologação física.
