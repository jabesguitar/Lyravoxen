> Antes de qualquer tarefa, leia AGENTS.md, MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md.

# Revalidação 14B.1 — tentativa 3

- CI #3284 / run 48311800931: cloud-worker-tests SUCCESS; build Windows SUCCESS; assets/payload SUCCESS; Test cue timeline FAILED na assertion intro/outro.
- Causa raiz: ValidateSegments atualizava previous ends antes de avaliar identidade, fazendo comparação com o próprio segmento e rejeitando toda transição.
- Correção do validador em 5fcec2c5a5e03a75f48df40acf2f7b91b4d22d8b e restauração das guardas mapped/unmapped em bacb9d0d536c671c263c41e16a1efe007d146784.
- Arquivo correto: src/Lyravoxen.Desktop/Services/VocalToInstrumentalMapValidator.cs. Arquivo duplicado incorreto removido.
- Fixture introAndOutroDifferent mantém vocal 40s/playback 50s no chorus; teste negativo de transição sem gap preservado.
- Disparar/revalidar TimelineTests, cloud-worker-tests e build Windows na cabeça da branch.
- Não declarar 14B.1 validado se Test cue timeline não concluir SUCCESS.
> Antes de qualquer tarefa, leia AGENTS.md, MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md.

# Revalidação 14B.1 — tentativa 4

- CI #3287 / 48312976961: cloud SUCCESS, build Windows SUCCESS, payload SUCCESS; timeline passou gaps/occurrences/monotonicidade/hash/identidade, falhou somente no fixture de bounds.
- `vocalMapVocal.DurationSeconds` é 180s, mas `anchorOutOfBounds` usava 175s; isto não está fora da duração. Próximo ajuste exclusivo de teste: 175→185s.
- Manter a regra de produção `anchor.TimeSeconds < recording.DurationSeconds` sem tolerância indevida.
- HEAD atual também inclui restauração das regras mapped/unmapped em bacb9d0; fazer a próxima CI depois do fixture para validar conjunto completo.
- Não declarar 14B.1 validado sem `Test cue timeline` SUCCESS.


# Retry após CI #3288 — fixture de cross-occurrence

- #3288 / 48314266288 / SHA fc6c1b5: cloud, build e payload SUCCESS; timeline passou até anchor bounds, falhou em cross-occurrence porque helper `Pair` usa mesma ocorrência nos dois lados.
- `SameMusicalIdentity` já compara ocorrência; corrigir somente fixture/helper para que uma âncora vocal `chorus-01` seja pareada com playback `chorus-02` no MESMO par.
- Não alterar produção. Reexecutar CI integral após a correção.


# Após CI #3288 — fixture cross-occurrence corrigido
- #3288: cloud/build/assets SUCCESS; timeline falhou só na expectativa cross-occurrence porque Pair usava a mesma ocorrência em ambos os lados.
- Commit 1430d242 adiciona PairWithIdentity e caso real vocal chorus-01 -> playback chorus-02. Produção intacta.
- Próximo passo: CI integral do HEAD.


# Estado após CI #3289 — 09/12/2026
- #3289 / 48315522471 / COMPLETED SUCCESS; SHA 1430d242f5413608e14602c2c4aead22e56cb50c.
- cloud-worker-tests 23/23; Windows build 32/32; Test cue timeline SUCCESS; três artefatos Equipe verificados: 16290814414, 16290214633, 16292121517.
- 14B.1 pode ser considerado estruturalmente concluído.
- Próxima etapa é 14B.2 shadow-only: framewise chroma + subsequence alignment, mantendo produção isolada. Sem autorização para alterar cues/projeção.


## Final terminal status — CI #3289
- COMPLETED / SUCCESS; cloud 23/23, Windows 32/32.
- Artifacts verified: 16290814414, 16290214633, 16292121517.
- 14B.1 structurally validated, not acoustically validated.


# 14B.2 — pre-registro de serviço matcher (shadow only)
- Novo arquivo puro C# `src/Lyravoxen.Desktop/Services/ArrangementSubsequenceMatcher.cs`.
- Testes adicionados ao TimelineTests explicitamente no csproj.
- Nenhum pacote externo, nenhum runtime UI, nenhum cue/projeção/persistência.


# Resultado #3296
- Cloud SUCCESS 23 steps; Windows build/assets SUCCESS; Test cue timeline falhou no compile CS0019 (Program.cs linhas 1546/1548: `.Count` em array).
- Próxima correção: `.Length`, expected playback start frame 16; runtime matcher ainda não executado.


# CI #3297
- Cloud SUCCESS; Windows Build/payload SUCCESS; timeline test falhou somente no cenário de ocorrências repetidas ambíguas. Primeiros dois casos 14B.2 passaram.
- Corrigir matcher para reter múltiplos peaks em posições distintas por shift e abster quando margem espacial baixa. Não considerar o lote concluído.


# 14B.2 — matcher multi-peak
- #3297: dois casos passaram; repeated occurrence falhou. Atualizado para multi-peak por shift e margem de localizações distintas (c359c4f, a2d08d6). Nova CI necessária.


# Após #3299
- O matcher passou subsequence, transpose, ambiguous repeat, silence e NaN. Assertion de timestamp regressivo precisa comparar com reason code `reference_timestamps_invalid_or_not_strict`. Frame limit/cancelation pendentes.
