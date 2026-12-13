# Auditoria upstream mVocalToolkit e caminho PT-BR — 13/12/2026

## Identificação upstream
- Repositório: https://github.com/Megageorgio/mVocalToolkit
- Commit examinado: 9d1a32cd7d2c0a6a9929c7ba46715a3b5a69bb30
- Versão informada: 0.1.6
- Licença do código: MIT.
- Catálogo interno: 53 entradas; a maioria dos modelos não declara licença individual suficiente para adoção comercial. Não baixar/usar pesos sem inspecionar licença específica e hash.

## Cobertura de alinhamento
O catálogo inspecionado apresenta três engines:
- SOFA: modelos para inglês, francês, chinês, japonês, coreano, russo e cantonês.
- HubertFA: chinês, japonês e inglês.
- TIFA: chinês, cantonês, japonês, inglês e russo.
- Português não aparece entre os idiomas de alinhamento do catálogo examinado.
- MCFL aceita português na tarefa de segmentação sem texto (/segment); isso não equivale a alinhamento de letra/transcrição e não fornece word timestamps de letra.
- O capability check resulta SupportsPortuguese=false para alinhamento no catálogo padrão; o gate fail-closed deve permanecer.

## Divergências de contrato corrigidas na Principal
A auditoria identificou dois problemas:
1. O serviço upstream usa o estado terminal done para job bem-sucedido, mas o adapter não o reconhecia e poderia continuar polling até timeout/cancelamento.
2. O upstream devolve model e engine no objeto result, enquanto o parser lia principalmente data.engine.model. Isso resultava em modelo n/d e rejeição do resultado; o fixture antigo refletia uma estrutura JSON divergente.

Correção integrada:
- Commit: f5597983c246bc9f8c7af9adc3f9570793d35f94
- MVocalToolkitAlignmentEngineAdapter reconhece done como sucesso, mantendo failed/running não aceitos.
- MVocalToolkitResultParser lê result.engine e result.model antes dos fallbacks.
- Fixture OfflineTests foi ajustada ao contrato upstream e verifica identidade do modelo/status done.
- O parser mantém identidade exata de áudio/letra/modelo, revisão humana e gates de confiança; não habilita produção nem remove revisão.
- Windows build #3959 / run 49066455511: SUCCESS 6/6; valida contrato/compilação/CI, não inferência acústica.

## Fiação e execução real ainda ausentes
- AutonomousAlignmentOrchestrator é instanciado apenas em MVocalToolkitTrustedHostComposition.cs:117; essa composição não tem chamador de produção no caminho auditado.
- MainWindow.AiStudioWorkspace.cs:316, 407, 518–536 chama o cliente diretamente para preview manual.
- OfflineAiCapabilityService.cs:52 apenas consulta o estado do serviço.
- Nenhum runtime mVocalToolkit foi iniciado nesta auditoria. Nenhum modelo foi instalado/baixado, nenhum hash/licença de modelo foi verificado e nenhuma inferência acústica foi executada.
- O agente relatou 539 linhas PASS em OfflineTests; o run #3959 é a validação CI observada. Não promover isso a gate musical.

## Alternativas de português pesquisadas
### Portuguese MFA — Hugging Face
- Modelo: https://huggingface.co/MontrealCorpusTools/portuguese_mfa
- A model card declara CC BY 4.0 e diz que alinha variedades de português brasileiro e europeu; tem viés melhor para português brasileiro.
- A model card o descreve como alinhador MFA de fala, sem garantia para canto sustentado, vibrato, melisma ou letra sobre acompanhamento.
- Uso possível: baseline experimental de fala/diálogo ou referência lexical PT-BR. Não é solução de produção para sincronismo musical.

### SOFA — Singing-Oriented Forced Aligner
- Repositório: https://github.com/qiuqiao/SOFA
- É desenhado para alinhamento de canto, mas os modelos listados no catálogo mVocalToolkit não cobrem português.
- Pesquisa futura possível: treinar/adaptar modelo PT-BR de canto com corpus autorizado e avaliação independente. Isso exige dados e anotação; não é desbloqueado automaticamente pelo checkpoint de fala MFA.

## Bloqueios reais dos marcos 6–7
- Falta alinhador/modelo de canto PT-BR com licença e hash verificados.
- Falta runtime de host legitimamente provisionado e trust anchor/signature do host quando aplicável.
- Faltam três gravações PT-BR distintas com pares vocais/instrumentais, direitos completos, letras autorizadas, dupla anotação cega e adjudicação.
- Falta holdout congelado e adjudicado para calibração.
- CI #3959 não executou mVocalToolkit real nem prova sincronismo acústico.

## Próxima ação técnica
1. Avaliar modelos de singing alignment em PT-BR e identificar checkpoint com licença compatível; comparar com MFA PT-BR speech-only sem promovê-lo a singing.
2. Provar o chamador de produção do TrustedHostComposition no caminho Principal, mantendo signer/trust fail-closed.
3. Usar stems CC BY-NC do ccMixter somente para ensaio interno não comercial com atribuição; manter áudio fora do GitHub e registrar hashes/metadata reais.
4. Não liberar production gating até existir modelo PT-BR de canto e ground truth humano adjudicado.
