# Rota de execução com datasets públicos — sem contato externo — 13/12/2026

## Nova conclusão operacional
Há uma base pública com pares reais de vocal solo + mix com acompanhamento, download aberto e licença CC BY 4.0: URSing (University of Rochester). A descrição oficial diz que cada uma das 65 músicas possui vocal solo isolado e mistura com acompanhamento, gravados com o cantor ouvindo o backing track. Registro Zenodo: https://zenodo.org/records/6404999. Arquivo data.zip (16.8 GB); licença CC BY 4.0. A lista de idiomas não está documentada na ficha consultada, portanto não assumir PT-BR.

## Bases complementares PT-BR sem solicitação por e-mail

### CoVox — OSF cgexn
- Artigo: https://link.springer.com/article/10.3758/s13428-025-02664-9
- Download: https://osf.io/cgexn/
- 1.320 gravações de 22 cantoras brasileiras, com seis melodias em português brasileiro, três estilos cantados e duas formas de fala; gravação AIFF lossless 24-bit/44.1 kHz.
- Inclui as letras originais e segmentos de seis canções brasileiras; artigo descreve gravações vocais solo.
- Consentimento dos participantes foi para uso não comercial/anônimo sob CC BY-NC-SA. Não usar em produção comercial nem para fins incompatíveis com a licença.
- Não contém instrumental correspondente separado. Serve para testes PT-BR de ingestão, canto, fonética, letra e extração de âncoras; não é par vocal/instrumental elegível por si só.

### URSing — par real
- Registro: https://zenodo.org/records/6404999
- Download aberto data.zip, 16.8 GB.
- 65 músicas; vocal solo isolado e mix com acompanhamento por música.
- CC BY 4.0 no registro Zenodo.
- A página de projeto indica exemplos de músicas em chinês e inglês; não há distribuição PT-BR confirmada.
- Uso recomendado: validar tecnicamente a transferência vocal→mix/acompanhamento e as métricas com áudio real pareado, mantendo resultado fora do gate PT-BR 6/9.

## Rota prática sem intervenção de terceiros
1. Usar URSing como corpus pareado aberto para verificar que o pipeline realmente lê vocal e mix correspondentes, extrai eventos, transfere âncoras e mede erro temporal. Respeitar atribuição CC BY 4.0 e termos dos arquivos.
2. Usar CoVox para exercitar o caminho PT-BR real de canto/letra e comparar estabilidade de âncoras entre seis melodias e múltiplas cantoras. Não inventar stems instrumentais; não combinar com um backing não correspondente.
3. Se o runtime mVocalToolkit autorizado já estiver acessível no ambiente do usuário, executar a mesma matriz de teste nele. Se não estiver, não substituir por um adapter fictício nem simular confiança de produção.
4. Reportar os resultados em duas trilhas separadas: URSing paired real audio (language not verified) e CoVox PT-BR vocal-only (non-commercial).
5. Continuar mantendo o marco 6/9 bloqueado até existir três pares PT-BR que atendam ao critério do projeto ou até o usuário aprovar formalmente uma alteração de escopo/critério. Não reinterpretar datasets para caber no gate.

## Limite do ambiente desta execução
O acesso GitHub desta sessão permite atualizar código/documentação e consultar Actions, mas não fornece um ambiente de download/processamento de 16.8 GB de áudio nem uma sessão Windows física/driver de áudio. Portanto, esta etapa registra a rota pública e a elegibilidade; não afirma que o ZIP foi baixado ou que o áudio foi processado. Para execução acústica real é necessário um executor com acesso aos arquivos e ao runtime — por exemplo, runner local/CI self-hosted autorizado, sem que o usuário precise contatar qualquer instituição.

## Fontes verificadas
- URSing Zenodo, licença e ficheiro: https://zenodo.org/records/6404999
- URSing projeto e estrutura vocal/mix: https://labsites.rochester.edu/air/projects/URSing.html
- CoVox artigo, idiomas, gravação, seis canções e licença: https://link.springer.com/article/10.3758/s13428-025-02664-9
