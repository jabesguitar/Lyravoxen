# Lyravoxen V438-P35 — 28/12/2026

Este ramo (`lyravoxen-v438-p35-2026-12-28`) guarda o **código-fonte** da versão V438-P35 do Lyravoxen, a mesma usada para gerar o app portátil de 28/12/2026.

## O que tem aqui
- Código do app desktop (`src/Lyravoxen.Desktop`) e dos testes.
- Motor de sincronismo LS-56: antecipação de 0 a 0,50 s (padrão 0,35 s), atraso do Holyrics reduzido para 0,01 a 0,15 s, projeção provisória imediata para música sem cadastro, atualização de cofre parcial e limpeza de prefixo de instrumento no título.
- Bíblia por voz v2 (LS-57): 695/695 testes de texto. No corpus real do culto: 76/171 exatos, 2/71 falsos positivos em fala comum e 0/22 em música.

## O que NÃO está aqui (está no zip portátil)
- O programa pronto (`Lyravoxen.exe` self-contained).
- O runtime acústico/OCR (python + tesseract, cerca de 918 MB), os modelos Vosk e o cache da Bíblia.
- O `library.json` com as músicas cadastradas e os áudios de teste do culto.

O zip portátil `Lyravoxen-Portatil-2026-12-28.zip` fica na Área de Trabalho e em `OneDrive\Lyravoxen` do computador do Fernando.

## Observações
- O arquivo `tests/Lyravoxen/OfflineTests/Program.cs` não foi enviado, porque já existe um arquivo vazio chamado `tests/Lyravoxen` no repositório.
- A documentação completa e a linha do tempo estão no Box, na pasta "Modificações feitas pela Grok".
