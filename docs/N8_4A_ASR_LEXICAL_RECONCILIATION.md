> Protocolo: leia `AGENTS.md`, `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md` antes de continuar.

# N8.4a — Comparação lexical da transcrição ASR com a letra cadastrada

Data: 09/12/2026. Estado inicial: pré-registro; ainda não implementado.

## Pedido do usuário
Avançar o máximo possível na frente de voz/reconhecimento vocal do Lyravoxen, sem reiniciar lotes concluídos nem comprometer o que já funciona.

## Baseline confirmado
- N8.3 já possui worker Python offline-only para Qwen3-ASR-0.6B e cliente C# com revisão/package pinados, hash de áudio, hash de manifesto confiável, validação estrita do JSON, timeout/cancelamento e shadow-only.
- N8.4 ainda está bloqueado para instalação do runtime: `requirements-bootstrap.txt` contém somente o pin bootstrap `qwen-asr==0.0.6`; não existe lock transitive completo com hashes verificados. Não inventar hashes nem habilitar instalação.
- N8.5 exige harness real Windows CPU/offline e gravação cantada PT-BR autorizada; ainda não há evidência física.
- N8.6/N8.7 separação vocal continuam bloqueados até licença exata dos pesos e origem/dataset serem aprovados. Não distribuir pesos Demucs nem outros pesos não aprovados.
- N9.2 continua shadow-only; N9.3a já tem fixtures sintéticas não-zero, sem crédito de precisão acústica.

## Intenção desta subetapa
Adicionar um avaliador lexical puro e local que compare a transcrição textual de uma engine ASR com a letra cadastrada, preservando repetições e ignorando cabeçalhos de seção reconhecidos. Calcular contagens de correspondência, substituição, inserção e omissão, WER, CER, precisão e cobertura lexical.

O avaliador deve:
- ser independente de runtime Python, rede, GPU e modelos;
- normalizar acentos e caixa para comparação, sem reescrever o texto original;
- impor limites de tamanho/memória e retornar diagnóstico seguro quando excedidos;
- declarar sempre revisão humana obrigatória;
- nunca criar WordCue, timestamps, confiança acústica ou promover resultado à timeline/projeção.

## Arquivos planejados
- Novo: `src/Lyravoxen.Desktop/Services/AsrTranscriptComparisonService.cs`.
- Testes: `tests/Lyravoxen.OfflineTests/Program.cs`.
- Referência de compilação do harness: `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj`.
- Depois de CI aprovada na Equipe, portar seletivamente os mesmos arquivos/trechos para Principal.

## Não alterar
Qwen worker, dependências/model lock, seleção de engine, Whisper/WhisperX, mVocalToolkit, Turbo-Lyrics, orquestrador, cache, retry, cues/timeline ativa, sync manual, player, projeção, XAML/layout, controle remoto, biblioteca, fallback, main e Android.

## Aceite
- Testes de texto exato com refrão repetido e cabeçalhos.
- Testes separados de substituição, inserção e omissão.
- Normalização PT-BR de acentos.
- Transcrição vazia tratada como omissão total, não como sucesso.
- Limites de processamento testados.
- Todas as respostas permanecem `NeedsHumanReview=true` e `CanGenerateWordCues=false`.
- CI terminal SUCCESS primeiro na Equipe, depois na Principal; nenhum teste sintético será apresentado como validação de canto real.

## Dependências que continuam externas
Lock transitive com hashes reais, manifesto confiável de pesos/modelo, inferência Qwen real offline, corpus cantado PT-BR autorizado, anotações humanas independentes, licença do separador vocal e testes físicos i5/Xeon.
