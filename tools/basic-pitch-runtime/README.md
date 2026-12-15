# Basic Pitch runtime local — diagnóstico, não projeção

Primeira integração parcial da contribuição Mistral Vibe, recuperada do patch enviado pelo operador. O worker lê um JSON de stdin e devolve um JSON de notas CSV, versão, duração, hashes de modelo/áudio e contagem. A execução usa explicitamente o ONNX verificado por SHA-256 e exige CPUExecutionProvider. Não instala nada no produto nem registra cues; cliente C# e fixtures humanas permanecem em auditoria na branch candidata.

Instalar somente em venv de diagnóstico:
```sh
python -m pip install -r tools/basic-pitch-runtime/requirements-bootstrap.txt
python -m pip check
python tools/basic-pitch-runtime/verify_model.py
python tools/basic-pitch-runtime/test_basic_pitch_runtime.py --require-inference
```

Sem dependências, os testes de contrato podem rodar sem --require-inference (smokes de inferência podem ser pulados). O CI exige inferência real. O áudio sintético do smoke não certifica canto humano nem transferência vocal/instrumental. Nenhum serviço contratado; uso offline após instalação de dependências. Modelo Basic Pitch Apache-2.0; preservar licenças/NOTICE. Os quatro CSVs humanos do patch não são publicados nesta integração, enquanto a proveniência e os testes são revisados.
