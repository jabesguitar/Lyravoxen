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
