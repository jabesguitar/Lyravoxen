# Plano mestre local — Estúdio IA e sincronização musical Lyravoxen

Leia primeiro [AGENTS.md](../AGENTS.md) e cumpra o protocolo de continuidade antes de qualquer alteração.

- Repositório: https://github.com/jabesguitar/Lyravoxen
- Branch desta variante: `feature/ai-sync-original-left` (Principal, navegação à esquerda).
- Plano complementar de lotes J0–J11: https://github.com/jabesguitar/Lyravoxen/blob/feature/ai-sync-equipe-right/docs/AI_STUDIO_MASTER_EXECUTION_PLAN.md
- Não copiar XAML da Equipe; paridade funcional exige preservar a navegação à esquerda e a geometria aprovada da Principal.
- Score musical permanece 92/100 até evidência acústica PT-BR real e aceite físico Windows/Holyrics.

## Estado de validação confirmado em 08/12/2026
- HEAD de código: `27cc39e828ddf45bfb97270053e9d8a3314cec9a`.
- Windows build #2951 / run `48000109735`: COMPLETED/SUCCESS; cloud-worker-tests e build aprovados.
- CPU compatibility #5 / run `48000109646`: COMPLETED/SUCCESS; checkpoint CTC PT-BR carregado em Windows CPU, FFmpeg/WAV decode e silêncio rejeitado.
- Artefatos #2951: Windows x64 `16141033141`; portable `16141720170`; installer `16141500904`.
- TurboLyricsLocalService e MVocalToolkitResultParser têm blobs idênticos aos da Equipe; preservar diferenças de UI, Help, parser/testes quando justificadas pelo layout e histórico.
- Teste CPU e CI não provam qualidade em canto PT-BR; falta corpus autorizado e validação física.

## Lote J12 pré-registrado — runtime transacional
- Substituir a criação destrutiva de venv final por ambiente staging exclusivo.
- Executar instalação, pip check, smoke-test do modelo e fingerprint antes de promoção.
- Fazer promoção com backup/rollback e manifesto transacional.
- Serializar upgrade/preparação e alinhamento para impedir substituição de ambiente em uso.
- Cobrir sucesso, staging inválido, falha de manifesto, rollback e cancelamento em testes offline.
- Arquivos planejados: TurboLyricsLocalService.cs, helper transacional, OfflineTests csproj/Program.cs. Ajuda apenas se estado/UX mudar.
- Não alterar XAML, layout, player ou timeline ao vivo.


## Lote J13 — dependências reproduzíveis e proveniência do runtime
- Usar os logs das execuções CPU compatibility Windows #6 e #7 como evidência de resolução real; extrair versões efetivamente instaladas, sem inferir versão apenas da faixa de dependência.
- Substituir faixas flutuantes por conjunto versionado e reproduzível para Python 3.11/Windows CPU; considerar dependências transitivas relevantes e compatibilidade do checkpoint.
- Gerar snapshot de dependências instalado (ex.: `pip freeze --all`) durante o staging e registrar SHA-256, versões, versão do Python, arquitetura, versão turbo-lyrics, commit upstream e revisão/hash do modelo no manifesto.
- Validar o snapshot antes da promoção; detectar runtime alterado/incompleto e oferecer reparar em staging sem apagar o motor ativo.
- Testar versões incompatíveis, dependência ausente, manifesto adulterado, upgrade com rollback e execução offline após instalação.
- Não elevar score musical: pinning/reprodutibilidade não demonstra precisão de canto.


## Lote J14 — recuperação após interrupção durante promoção
- Recuperar runtime/manifesto se o processo ou Windows for interrompido entre renomeações da promoção J12.
- Correlacionar diretório e manifesto `.rollback-<id>`; só restaurar pares completos e validar hashes/manifesto antes de marcar runtime preparado.
- Se o ativo estiver válido, preservar ativo e limpar backups órfãos somente após confirmação; se estiver incompleto, restaurar backup íntegro e mover restos para quarentena, sem apagar automaticamente.
- Não restaurar um diretório sem o manifesto correspondente; não escolher backup por nome apenas; nunca apagar a única cópia íntegra.
- Executar recuperação sob o mesmo gate que protege preparação e alinhamento; testes simulam interrupções antes/depois da troca do diretório, antes/depois do manifesto e durante limpeza.
- J14 depende de J12 aprovado nas duas variantes. Não alterar UI/layout nem timeline ao vivo.


## Evidência concreta para J13 — Windows CPU compatibility #6/#7
Ambas as execuções (#6 Equipe e #7 Principal) usaram Python 3.11.9 x64 e pip 26.3, resolveram o mesmo conjunto:
- torch 2.15.0+cpu; numpy 1.26.4; soxr 1.2.0
- faster-whisper 1.2.1; transformers 4.57.6; turbo-lyrics 0.1.0
- ctranslate2 4.9.2; onnxruntime 1.32.0; av 18.1.1
- huggingface-hub 0.36.2; tokenizers 0.22.2; safetensors 0.8.0
- protobuf 7.36.2; flatbuffers 25.12.19; fsspec 2026.9.0
- MarkupSafe 3.0.4; Jinja2 3.1.6; filelock 4.3.3; setuptools 84.2.1
- certifi 2026.11.20; charset-normalizer 3.5.3; colorama 0.4.6; idna 3.21; requests 2.34.2; urllib3 2.8.0
- mpmath 1.3.0; networkx 3.6.1; sympy 1.14.0; packaging 26.4; PyYAML 6.0.4; regex 2026.12.6; tqdm 4.70.1
Esta lista é o conjunto observado nos logs dos dois runners, não uma alegação de hash/wheel lock ainda. J13 deve materializar lock exato, verificar disponibilidade dos wheels e capturar `pip freeze --all`/SHA no manifesto.


## J12 concluído — CI e artefatos aprovados (08/12/2026)
- Código J12 Principal: `eb2c33356795b44776b48341b41412a585949a94`.
- Windows build #2957 / run `48002560845`: COMPLETED/SUCCESS; `cloud-worker-tests` e `build` SUCCESS. OfflineTests, C# static checks, Help coverage, parity, source assets, evaluator, Worker, formulário público e página remota móvel passaram.
- Artefatos Principal #2957:
  - Windows x64 ID `16142226537`, 88,077,696 bytes, SHA-256 `3d4a7e41313efa832d40b8a7a6ac0e35515809a0cc574259f2f65f3d87cdeacf`.
  - Portable ID `16141618192`, 88,075,769 bytes, SHA-256 `a382c5daaba03212057f05a6fe0ac4641ef2d169fc2f326fab193d0ae2075474`.
  - Installer ID `16142755793`, 62,600,897 bytes, SHA-256 `593dc48cef9cb94bfeb6abb427a66a201d7fe513ced45b4fd4c7f743963a058e`.
- CPU compatibility Principal #7 / run `48001586006`: COMPLETED/SUCCESS; modelo CTC PT-BR carregado, FFmpeg/WAV decode e silêncio rejeitado.
- J12: ambiente staging, smoke test antes da promoção, backup/rollback, manifesto transacional e gate compartilhado entre preparação/alinhamento implementados; fixture de testes corrigido; imports explícitos corrigidos. CI não substitui teste físico de atualização/rollback em PC real.
- Score musical permanece 92/100; não há corpus cantado autorizado nem benchmark adjudicado.
- Próximo: iniciar J13 (lock de dependências e proveniência) somente com versões observadas em #6/#7, sem atualizar versões por inferência.

