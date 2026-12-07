# Pesquisa técnica — aperfeiçoamento do alinhamento de canto pt-BR

Data da pesquisa: 07/12/2026. Escopo: motor IA de sincronização musical do Lyravoxen para Windows, com CPU e compatibilidade com máquinas Intel/Xeon. Esta pesquisa não autoriza substituir o motor atual nem creditar pontos de precisão sem avaliação acústica real.

## Estado atual do Lyravoxen

- Worker local WhisperX com alinhador fixado em `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`.
- Letra conhecida é enviada como referência ao forced alignment; resultado é validado, permanece NeedsReview e não é aplicado sem revisão/validação.
- O worker retorna `score` CTC por palavra; o cliente C# mantém esse valor separado da similaridade lexical global.
- O protocolo de aceite exige três gravações cantadas pt-BR autorizadas, letras exatas, anotações independentes, repetição e métricas de cobertura, omissões/extras, erro temporal, mediana/P95, drift e recursos.

## Candidato prioritário: turbo-lyrics

Repositório: https://github.com/LoggeL/turbo-lyrics

O projeto apresenta uma pipeline de alinhamento de letras cantadas em stem vocal e saída compatível com WhisperX. A licença do código é MIT; o projeto declara checkpoints CTC permissivamente licenciados Apache-2.0, incluindo a família `jonatasgrosman/wav2vec2-large-xlsr-53-*` para português. O código usa PyTorch, faster-whisper, Transformers, NumPy e soxr.

Técnicas que merecem um benchmark controlado:
1. VAD por energia em janelas curtas para localizar regiões vocais.
2. Empacotamento das regiões cantadas em janelas de inferência, preservando o mapeamento para o relógio original.
3. Uma passagem CTC compartilhada por música, em vez de recalcular emissões por segmento.
4. Alinhamento de referência com curinga entre linhas para absorver introduções, instrumentais, ad-libs e repetições que não constem na letra fornecida.
5. Ajuste dos finais das palavras ao último frame vocal, evitando que uma palavra se estenda por uma pausa instrumental.
6. Gate de qualidade que rejeita alinhamentos forçados ruins em vez de sempre devolver uma resposta aparentemente válida.

Limites da evidência publicada: os benchmarks apresentados pelo autor são de uma música ao vivo em alemão, com medições em Apple M5 Pro e AMD Ryzen 7 8845HS. O projeto relata boa repetibilidade e erro baixo nesse conjunto próprio, mas isso não demonstra qualidade em português brasileiro, em Windows, em Xeon antigo ou em gravações de louvor. A licença do pacote não substitui a licença individual dos pesos.

Decisão: candidato para execução em *shadow mode* após preparar stems vocais e o conjunto pt-BR autorizado. Não substituir WhisperX nem instalar como dependência padrão antes de comparar as mesmas faixas e letras contra referência humana independente.

## Candidato de separação vocal: turbo-roformer / BS-RoFormer

Repositório: https://github.com/LoggeL/turbo-roformer

O código é MIT, mas os pesos do modelo são fornecidos por terceiros e têm termos próprios; o repositório informa que não redistribui os pesos. A implementação anuncia caminho rápido CPU em Linux x86-64 com AVX512-BF16. Em Windows e em CPUs sem esse conjunto de instruções, usa caminho PyTorch FP32 sem benchmark de velocidade publicado. A medição divulgada de 4:12 em CPU Ryzen 7 8845HS não pode ser projetada para Intel mais antigo ou Xeon diferente.

Decisão: não empacotar pesos nem tornar essa separação padrão. Primeiro validar licença dos pesos, compatibilidade Windows, consumo de RAM/tempo e se a separação preserva consoantes e sílabas. Separação pode remover ruído instrumental, mas também pode deformar a voz.

## Arquitetura experimental recomendada

Comparar, por faixa, as seguintes saídas com a mesma referência humana:
- A: WhisperX atual sobre mix original (baseline).
- B: WhisperX atual sobre stem vocal isolado.
- C: turbo-lyrics sobre o mesmo stem vocal.
- D: se houver modelo de separação com licença e Windows compatíveis, comparar a separação alternativa sem mudar o alinhador.

Registrar modelo e hashes, versão do worker, origem do stem, licença, hardware, CPU/RAM/tempo, cobertura, omissões/extras, mediana/P95 de início/fim/ponto médio, drift e estabilidade entre execuções. A avaliação deve isolar section_id, occurrence_id e layer. Não calibrar thresholds olhando somente a própria saída do motor.

## Segurança de aplicação

- WhisperX permanece como fallback até a alternativa superar o baseline no conjunto pt-BR.
- Toda alternativa começa desativada e em modo sombra; não altera cues de reprodução.
- Perfis continuam NeedsReview até revisão humana.
- Não aplicar score CTC como probabilidade calibrada; sua distribuição deve ser comparada empiricamente com erro temporal.
- Não baixar pesos automaticamente sem consentimento, hash, licença e armazenamento identificado.
- Não adicionar gravações, letras protegidas, stems ou dados pessoais ao Git.

## Próxima execução que depende de material real

São necessários três áudios autorizados, distintos musicalmente, com letras revisadas e anotações temporais independentes. Para testar separação vocal, fornecer também stems ou autorizar processamento local de cópias. Sem esses materiais, CI consegue validar o software e os contratos, mas não consegue determinar se a sincronização cantada ficou mais precisa.
