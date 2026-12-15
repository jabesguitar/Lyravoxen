> Protocolo obrigatório: consultar `AGENTS.md` antes de qualquer continuidade.

# Reconhecimento musical estrutural: referências gratuitas e candidatos locais

> Documento de engenharia. Descreve **candidatos** e referências técnicas publicamente
> disponíveis sem custo. Não contém medição acústica, corpus, anotação ou resultado de
> precisão. Não promove o projeto a 6/9.

## Referências verificadas (acesso gratuito)

### Sync Toolbox (referência técnica principal)
- Repositório: `groupmm/synctoolbox` (espelho de `meinardmueller/synctoolbox`), licença MIT.
- Artigo: Müller, Özer, Krause, Prätzlich & Driedger, *Sync Toolbox: A Python Package
  for Efficient, Robust, and Accurate Music Synchronization*, JOSS 6(64), 3434, 2021,
  DOI `10.21105/joss.03434`.
- Pipeline de áudio-áudio: `sync_audio_audio_simple.ipynb` (DTW com chroma) e
  `sync_audio_audio_full.ipynb` (pipeline completo: CENS/chroma-onset + MrMsDTW + alta resolução).
- Ideias reutilizáveis (reimplementação local leve, sem dependências pagas):
  - **CENS**: agregar pitch por classe (12 bins), limiar + normalização L1, quantização
    em degraus `[0.40, 0.20, 0.10, 0.05]`, suavização/downsample temporal, L2 final.
    Robustez a volume e a mudanças locais de andamento.
  - **Chroma onset / pitch onset** (Ewert, Müller & Grosche, ICASSP 2009): banco de
    filtros por nota MIDI, energia local, diferenciação com meia-retificação, picos com
    limiar local e deslocamento empírico de `-25 ms`. Enfatiza mudanças de nota, útil
    quando o arranjo muda.
  - **DTW / MsDTW / MrMsDTW / high-resolution**: correspondência temporal com custo
    tipicamente cosseno; MrMsDTW restringe memória e é adequado a faixas longas.
  - Métrica de custo cosseno entre vetores de chroma normalizados.

### Identificação de covers (CSI)
- **QMAX / DMAX** (Serra, Serra & Andrzejak, *Cross recurrence quantification for cover
  song identification*, New Journal of Physics, 2009; variação em Chen, Li & Xiao, 2017):
  similaridade agregada a partir de uma matriz de recorrência cruzada de HPCP/chroma.
  Referência de implementação: `albincorreya/ChromaCoverId` (HPCP 24 bins, CENS, qmax/dmax).
- **Shingles / alinhamento local de subsequências** (linha de Serra, Gómez & Fujishima):
  alinhar janelas curtas de chroma e agregar votos em matriz de similaridade deslocada;
  tolera introduções/intervalos diferentes e refrões deslocados.
- **da-tacos** (MTG, Apache-2.0): dataset aberto para CSI — referência de avaliação,
  **não** utilizado neste repositório (sem download/cópia de áudio).
- `urinieto/LargeScaleCoverSongId` (MIT), `furkanyesiler/acoss` (AGPL-3.0): referências
  de pipeline/benchmark. `CQTNet`, `TPPNet`, `bytecover`: abordagens supervisionadas que
  exigem corpus e treino; fora do escopo destes candidatos locais sem custo.

### Refrões repetidos e estrutura
- Matriz de auto-similaridade (SSM) de chroma/CENS: repetições aparecem como bandas
  paralelas à diagonal principal. A detecção de refrão pode ser formulada como
  consenso de *shingles* locais entre janelas distintas, com pontuação por cobertura
  e comprimento, sem exigir anotação humana.

## Candidatos propostos para implementação incremental em `candidate/opencode-night`

1. **Ritmo**: envelope de onset + histograma de intervalos entre onsets / tempograma
   leve; comparação por distância normalizada, invariante a deslocamento temporal.
2. **Intervalos melódicos**: sequência de pitch dominante por frame → diferenças
   semitonais mod 12 (ou 24 com direção), histograma normalizado; invariante a
   transposição e tolerante a troca de oitava.
3. **Estrutura/refrão**: SSM de chroma + agregação de shingles; extrair picos de
   recorrência fora da diagonal e estimar segmentos repetidos.
4. **Sincronização áudio-áudio**: DTW com janela conservadora sobre CENS/chroma-onset;
   MsDTW/MrMsDTW como extensões futuras (a janela conservadora já existe no projeto).
5. **CSI diagnóstico**: fusão transparente de qmax/dmax-like + histogramas rítmico e
   de intervalos. Saída é **sinal diagnóstico**, nunca veredito isolado de autoria.

## Implementação candidata em `candidate/opencode-night`

- `src/Lyravoxen.Desktop/Services/MusicRecognitionCandidateAnalyzer.cs` adiciona um
  extrator aditivo e isolado que reutiliza `TemporalChromaFrame`: preparação
  CENS-like (12 bins, L1, quantização, suavização, L2), novelty de onset,
  histograma de intervalos de onset normalizado pela mediana, histograma de
  intervalos melódicos mod 12 e self-similarity de segmentos com melhor rotação
  de pitch. A saída inclui `IsCandidate`, mas sempre `NeedsReview=true`.
- A detecção de segmento repetido é apenas um proxy diagnóstico de refrão:
  não há rótulo lírico, seção canônica, autoria ou veredito de cover. Assinaturas
  de intervalo do segmento repetido evitam que duas músicas diferentes sejam
  aproximadas apenas por ambas possuírem repetições.
- Nenhum cue, timeline, projeção, trust, UI, Ajuda ou Controle Remoto foi alterado.
  O motor chroma/DTW existente permanece intacto; este candidato não o substitui.
- Regressões sintéticas em `tests/PlaybackReferenceMapper.Tests/MusicRecognitionCandidateTests.cs`
  cobrem transposição global, escala de tempo, escala de amplitude, segmento
  repetido com transposição local, rejeição de material diferente, entradas
  vazias/malformadas, cancelamento e limite de frames.
- Estado real: revisão estática. Neste executor não há SDK .NET instalado, portanto
  `dotnet build` e a suíte C# **não foram executados**; nenhum resultado de
  compilação, CI ou acústica é afirmado. Marco funcional permanece 5/9.

## Regras de segurança e honestidade

- Sinais sintéticos gerados em memória servem apenas para testar invariâncias
  (transposição, deslocamento, escala de amplitude). Não são corpus nem evidência.
- Não fabricar corpus, anotações, hashes, medições de precisão ou logs de teste.
- Não instalar dependências, não pagar serviços, não baixar modelos/datasets.
- Nenhum candidato aqui promove 6/9: isso exige corpus PT-BR real autorizado,
  anotações humanas independentes, adjudicação, execução acústica medida,
  trust anchor/signer e revisão humana.
