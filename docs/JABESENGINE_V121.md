# V121 • Revisão das bordas das primeiras estrofes

Laboratório CPU em Python 3.12 com FFmpeg. Sem alteração do aplicativo. O fluxo V120 continua disponível. A partir de tools/jabesengine/candidates, usar pastas locais 1, 36 e 3 nas condições de V120. Manter mídias, letras, anotações e saídas em volume privado fora do Git. Usar diretórios de saída novos.

```sh
python v120_review.py small base 1 36 3
python stems121.py 1 36 3
python vocal121.py model 1 36 3 > ctc.out
python bind121.py > inputs.json
python edge121.py small ctc.out base trial 1 36 3
python full121.py 1 36 3 > full.jsonl
python audit121.py trial full.jsonl
python regression121.py base trial .
python cross121.py trial 1 36 3
python variations121.py 1 36 3
```

Usar sempre os mesmos arquivos no lote. O manifesto local registra hashes, sem assinatura. O modelo small é o da V117. Para model usar jonatasgrosman/wav2vec2-large-xlsr-53-portuguese, revisão 634ac655299bcdc46c83bc01da9bab52d2987e4f. Dependências principais em requirements-v121.txt. Instalar Torch CPU 2.8, torchaudio 2.8 e torchvision 0.23 antes. Para Basic Pitch instalar o pacote 0.4.0 sem dependências adicionais e usar o modelo ONNX. Em Linux fornecer compilador C e configurar o soundfont MuseScore General de partitura se necessário.

Apenas uma lacuna inicial ou final por par pode receber proposta nova. A decisão usa contraste da voz separada com playback e ordem invertida, estabilidade em duas janelas, evidência da mistura e uma borda CTC. O diagnóstico recover121.py usa alinhamento local WhisperX e pode discordar. Não usar como árbitro automático. stable-ts é diagnóstico auxiliar. Nenhum resultado libera projeção. Avaliar com revisores cegos pelo protocolo V120.

Teste de desenvolvimento em três pares com a mesma base instrumental. A cobertura candidata passou de 16 para 18 em 18, com os 16 intervalos preservados. A comparação de cromagramas percorreu três faixas completas. Os testes de alteração de tom e velocidade usam transformação digital. OLTW ainda apresenta deriva. O teste Windows usa somente rótulos de controle na janela original. Faltam todas as ocorrências da letra, covers reais, validação externa e aferição do player em campo.
