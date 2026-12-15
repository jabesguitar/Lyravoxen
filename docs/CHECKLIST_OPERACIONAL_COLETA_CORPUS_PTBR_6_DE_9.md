# Checklist operacional — coleta corpus PT-BR (6/9)

Somente para uso com material **próprio/autorizado**. Não coletar/commitar áudio ou dados privados.

1. **Direitos/consentimento (antes da captura)**
   - [ ] Permissão escrita do titular da obra/arranjo e do intérprete.
   - [ ] Escopo: uso interno de benchmark/diagnóstico; sem redistribuição.
   - [ ] Identificador de referência salvo (não público) + arquivo de evidência.
2. **Captura (mesma sessão)**
   - [ ] 3 músicas PT-BR distintas (identidades musicais diferentes).
   - [ ] Para cada uma: vocal WAV + instrumental/playback WAV da mesma sessão/take.
   - [ ] Registrar `recording_id`, `song_identity`, `arrangement_identity`, take, data.
3. **Letras**
   - [ ] Letra UTF-8 revisada (arquivo `.txt`) correspondente ao take.
4. **Anotação humana (2+1)**
   - [ ] 2 anotações independentes (pessoas/revisões distintas) em CSV (`word,start,end,section_id,occurrence_id,layer`).
   - [ ] 1 adjudicação final.
   - [ ] Sem copiar tempos entre anotadores; divergências resolvidas na adjudicação.
5. **Splits/holdout**
   - [ ] `train`, `calibration`, `holdout` todos presentes; nenhuma `songIdentity` vazando entre splits.
6. **Manifesto/validação local**
   - [ ] `preflight_authorized_corpus.py` => `preflight_ok`.
   - [ ] `make_authorized_corpus_manifest.py` (gera manifesto C#) + `validate_authorized_corpus_manifest.py`.
   - [ ] Guardar manifesto/relatórios localmente (redigidos). Não commitar corpus.
7. **Medição (bloqueio real)**
   - [ ] Rodar `Lyravoxen.BenchmarkRunner --holdout --corpus-root <root>` no Windows físico.
   - [ ] Guardar JSON/CSV/MD. Não enviar áudio.
8. **Trust/aceitação (separado)**
   - [ ] Trust anchor/signer provisionado + evidência assinada válida.
   - [ ] Revisão humana. Só então avaliar promoção 6/9.
