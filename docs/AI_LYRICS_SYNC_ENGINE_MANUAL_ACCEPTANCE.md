# Lyravoxen — Aceite manual final da IA de sincronização

Status: preparado; ainda não executado em hardware/equipamentos reais.
Branch: feature/ai-lyrics-sync-engine
Escopo: Windows Desktop. Não alterar Android/APK nem main.

## Pré-condições
- Usar o artefato Windows mais recente do CI verde da branch.
- Fazer backup da biblioteca e dos perfis de sincronização antes do teste.
- Confirmar que o modelo Whisper foi instalado com consentimento e verificação SHA-256.
- Ter uma faixa local MP3/WAV com letra e um perfil Validated de referência.
- Ter acesso ao destino de projeção local e ao Holyrics.

## Cenários obrigatórios

### 1. Inicialização e reprodução
- Abrir a versão portátil e o instalador em Windows 10/11.
- Confirmar que o player abre e reproduz normalmente.
- Carregar um link no Ao Vivo e verificar que a reprodução não espera a IA.
- Confirmar que projeção, pause, seek e avanço continuam respondendo durante a preparação.

### 2. Próxima música e fila
- Preparar a próxima faixa enquanto a atual toca.
- Enviar a mesma faixa por fila/remoto e confirmar que a tarefa é reutilizada, não duplicada.
- Promover uma faixa de Background/Request para NextTrack e confirmar prioridade atualizada.
- Avançar para a próxima e verificar que a preparação concluída é reaproveitada.

### 3. Pedidos, histórico, biblioteca e remoto
- Importar pedido pelo formulário/serviço e confirmar preparação automática.
- Adicionar URL e item da biblioteca pela interface remota.
- Reabrir faixa do histórico e confirmar que entra no mesmo coordenador.
- Abrir MP3/WAV local da biblioteca e confirmar fingerprint/perfil local.
- Verificar que conclusão atrasada de faixa anterior não altera a faixa atual.

### 4. Modos de rede
- Offline: desconectar a rede e preparar faixa sem chamadas externas.
- Offline com atualização forçada: confirmar que continua sem chamar catálogo.
- Hybrid: confirmar busca local primeiro e fallback online quando necessário.
- Online: confirmar consulta externa direta.
- Sem modelo Whisper: recusar primeiro download e confirmar que player continua disponível.

### 5. Modelos Whisper
- Fazer instalação inicial com consentimento explícito.
- Observar progresso percentual e bytes transferidos.
- Cancelar e tentar novamente.
- Confirmar verificação de tamanho e SHA-256.
- Colocar um arquivo de teste inválido no caminho de modelo e confirmar que é isolado como .corrupt.* e não usado.

### 6. Identidade de gravação e arranjo
- Reproduzir o mesmo arquivo local duas vezes e confirmar fingerprint exato estável.
- Reproduzir arquivo com ganho diferente e confirmar normalização.
- Usar uma versão transposta da mesma composição: assinatura temporal pode mostrar candidato; testar também progressão invertida e mudança uniforme de andamento/duração. Nunca aplica tempos automaticamente.
- Usar música de harmonia diferente e confirmar que não é promovida como perfil exato.
- Confirmar que perfil Validated de outro SHA-256 ou outra revisão da letra é recusado.

### 7. Alinhamento e aprovação
- Executar reconhecimento por palavra em gravação local permitida.
- Confirmar tempos originais do áudio, ordem das palavras, duração positiva e ausência de sobreposição excessiva (>80 ms).
- Confirmar que perfil fica NeedsReview.
- Tentar aprovar perfil com similaridade textual média abaixo de 90% e confirmar bloqueio.
- Tentar aprovar perfil com similaridade textual de palavra abaixo de 82% e confirmar bloqueio.
- Aprovar perfil elegível e confirmar que a amostra temporizada aparece antes da confirmação.
- Alterar letra ou áudio e confirmar que a revisão/fingerprint antigo não é aplicado.

### 7B. Forced alignment local WhisperX

Use o guia `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md`. Esta etapa é obrigatória para fechar os 6 pontos restantes de alinhamento musical:
- Instalar Python/WhisperX e o modelo pt localmente; verificar versão, licença do software e licença do modelo separadamente.
- Preparar/cachear o modelo explicitamente antes do teste; depois confirmar que a execução do app permanece offline e não tenta baixar nada.
- Usar gravação de canto pt-BR autorizada, com letra revisada. Incluir refrão repetido, ad-libs, backing vocals, pausas instrumentais, pronúncia não padrão e variação de andamento.
- Executar pelo menos três faixas representativas; comparar os tempos palavra a palavra com referência manual independente.
- Registrar erro absoluto mediano e P95, palavras omitidas/duplicadas, palavras deslocadas entre refrões, CPU, RAM e tempo total. Não inventar um limite de aprovação sem registrar primeiro a referência e concordar com o critério.
- Confirmar que resultados continuam NeedsReview, que AlignmentScore acústico não é confundido com cobertura lexical e que qualquer saída inválida/timeout mantém o rascunho ASR original.
- Testar modelo ausente, caminho inválido, timeout e cancelamento ao fechar/abandonar a tarefa.

### 8. Projeção
- Confirmar destaque palavra a palavra na projeção local para perfil Validated exato.
- Testar pause, seek para frente, seek para trás e retomada.
- Confirmar envio de cues por frase ao Holyrics sem tela vazia ou perda da letra.
- Com Holyrics API Server Local v2.23+ e permissão opcional ActionGoToIndex, confirmar a sequência QuickPresentation palavra a palavra descrita abaixo; se não houver suporte, confirmar fallback para frase.
- Confirmar que a projeção palavra a palavra do Holyrics só é ativada com WordCue Validated e permissão opcional ActionGoToIndex; falhas devem retornar à projeção por frase.

### 9. Desempenho e estabilidade
- Repetir em PC mais modesto (Xeon/Intel antigo, se disponível).
- Confirmar que o limite de workers e o processamento por streaming não travam a reprodução.
- Observar uso de memória durante faixa longa.
- Deixar preparação em background e continuar operando as abas do aplicativo.

## Registro do resultado

Para cada cenário, anotar: PASSOU / FALHOU / NÃO TESTADO, Windows/build, dispositivo/CPU, faixa usada (sem compartilhar conteúdo protegido), modo de rede, etapa, mensagem de erro e evidência/log.

## Critério de aceite

A IA não pode interromper a reprodução, aplicar perfil por semelhança aproximada, sobrescrever perfil Validated com resultado inferior, fazer rede em Offline ou apresentar alinhamento experimental como sincronismo validado.

Os pontos reservados à validação manual só podem ser marcados como concluídos depois que estes cenários forem executados em hardware real e projeção física.


## Holyrics word-by-word acceptance

Run this only on a real Windows PC connected to the target Holyrics installation.

1. Use Holyrics API Server Local v2.23 or newer and configure the existing required permissions. Grant ActionGoToIndex as an optional permission for word-slide navigation.
2. Load a song with a manually reviewed and Validated word-level profile. Do not use an unreviewed ASR/WhisperX draft.
3. Start local audio and repeat with a YouTube video whose exact source profile is Validated.
4. Confirm Holyrics shows the complete current phrase, with the active word highlighted in cyan/bold, advancing in time with the audio.
5. Confirm that phrase changes do not overwrite the word-slide presentation, and that playback end closes the Quick Presentation.
6. Switch to manual projection and confirm it overrides automatic word slides.
7. Remove ActionGoToIndex permission or use an older Holyrics API version and confirm phrase-level fallback still works without disabling the rest of Holyrics integration.
8. Record the Holyrics version, connection mode, timing drift, missed words, flicker, and any API errors. Do not mark physical acceptance complete until these checks pass on the user's PC.


## Lote 31 — preparo da validação manual independente

O protocolo e avaliador estão em `docs/WHISPERX_MUSICAL_VALIDATION_PROTOCOL.md` e `tools/whisperx-aligner/evaluate_alignment.py`. Use pelo menos três faixas autorizadas pt-BR, anotadas independentemente. Para refrões, registrar cada ocorrência com section_id/occurrence_id; anotar backing vocals e ad-libs como camadas separadas. Medir omissões/extras, erro absoluto mediano/P95 de timestamps, CPU, RAM e duração. A amostra sintética do avaliador não é evidência de precisão. Sem áudio real e referência independente, registrar NÃO TESTADO e manter 6 pontos pendentes.

## Registro obrigatório de execução WhisperX pt-BR

Preencher uma cópia local deste bloco por gravação autorizada. Não commitar áudio, letra integral protegida ou dados pessoais.

- ID anonimizado da gravação:
- SHA-256 do áudio local:
- Duração / formato / sample rate:
- Autorização de uso confirmada:
- Identificador e revisão da letra:
- Python / WhisperX / PyTorch / FFmpeg:
- Identificador, origem, versão/hash e licença do modelo de alinhamento pt:
- Verificação offline: PASS / FAIL / NÃO EXECUTADA
- Repetição da execução (1 ou 2):
- CPU média (%):
- RSS RAM final (MB; não é pico):
- Duração do worker (s):
- Palavras referência / previsão / pareadas / omitidas / extras:
- Erro absoluto início mediana/P95 (ms):
- Erro absoluto fim mediana/P95 (ms):
- Erro absoluto ponto médio mediana/P95 (ms):
- Refrões: section_id / occurrence_id e falsos cruzamentos:
- Camadas: lead / backing / ad-lib e erros de atribuição:
- Pausas instrumentais / palavras inventadas:
- Pronúncia, melismas, palavras sustentadas e mudanças de andamento:
- Fallback / timeout / cancelamento / erros:
- Estado final do perfil: deve continuar NeedsReview até aprovação humana.
- Observações independentes e decisão: PASS / FAIL / NÃO TESTADO.

Não usar zeros para campos não medidos. Usar NÃO MEDIDO. Uma execução não representa aprovação do conjunto; repetir conforme o protocolo e registrar todas as faixas.

## Aceite físico Windows/Holyrics

Registrar em máquina real:
- Windows build e hardware/CPU/RAM:
- versão do Lyravoxen e SHA do build:
- versão do Holyrics/API Server:
- conexão local/permissões ActionGoToIndex:
- áudio local e vídeo YouTube testados separadamente:
- deriva temporal observada, palavras perdidas, flicker e atraso:
- fallback para frase após retirar permissão:
- encerramento da Quick Presentation no fim:
- projeção manual substitui a automática:
- resultado final e evidência: PASS / FAIL / NÃO TESTADO.



## Pacote indicado para o aceite manual — atualizado 2026-12-06

Usar o artefato do Run #2332 / `47728745464`, branch `feature/ai-lyrics-sync-engine`, HEAD documental `19a013c81506198d1687f32cd39d50c1de2b7540` e código `0a33b0218f3e26391e6d9f3a22ff84543575fef3`.

- Preferencial: instalador Windows x64, Artifact ID `16021320963`.
- Alternativa: aplicação Windows x64, Artifact ID `16020557142`.
- Alternativa portátil: ZIP, Artifact ID `16020267588`.
- Run #2332 está completed/success; Build, Test cue timeline, setup PowerShell, assets WhisperX, ZIP, Inno Setup e uploads passaram.
- Antes de executar teste acústico, preparar ambiente/modelo pt com consentimento e internet, conferir licença e espaço livre, executar OfflineVerify e manter relatórios/áudios fora do Git. O app e o worker continuam NeedsReview.

O pacote está pronto para instalação. Os resultados acústicos e físicos continuam NÃO TESTADOS até execução no PC do usuário.
