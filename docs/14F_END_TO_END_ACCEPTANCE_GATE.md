# 14F — Gate integrado ponta a ponta (proposta operacional)

**Estado:** proposta; não executável até 14A–14E terem evidência real revisada.

Sequência: 14A validar origem/assinatura/licenças/hashes; 14B alinhar referência vocal autorizada e comparar com adjudicação; 14C identificar playback instrumental e transferir eventos/tempos com incerteza medida; 14D repetir em hardware suportado e registrar recursos/latência/fallback; 14E executar corpus/holdout pré-registrados com duas anotações/adjudicação; por fim repetir preparação, playback, seek/restart e projeção Holyrics em ambiente controlado com aceite humano.

Qualquer licença/trust ausente, hash divergente, áudio sem autorização, holdout contaminado, incompatibilidade, cobertura insuficiente, drift acima do limite pré-registrado ou timeline inválida => BLOCKED/LOW_EVIDENCE. Não corrigir timestamps manualmente para mascarar falhas.

Pacote final: manifests/hashes, versões, configuração, hardware, logs sem mídia/letra em claro, métricas por gravação, CI por SHA, artifacts, roteiro e aceite humano. CI verde não substitui teste acústico/físico. Esta especificação não é aprovação nem conclusão.
