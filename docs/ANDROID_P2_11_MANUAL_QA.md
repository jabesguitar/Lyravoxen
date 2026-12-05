# P2-11 — homologação manual de exportação do diagnóstico

Data: 05/12/2026  
Branch de preparação: `draft/android-p2-11-privacy-hardening`  
Este checklist não foi executado em aparelho físico; marcar somente após teste real.

## Teste da interface SAF
1. Instalar o APK gerado pelo CI do mesmo SHA do PR.
2. Abrir Lyravoxen > Ajuda/Diagnóstico.
3. Atualizar o relatório; confirmar que a prévia mostra apenas diagnóstico local já existente.
4. Selecionar **Exportar diagnóstico seguro**.
5. No seletor do Android, escolher Downloads ou outro provedor compatível e salvar como `lyravoxen-diagnostico.json`.
6. Confirmar a mensagem de sucesso e abrir o arquivo pelo gerenciador de arquivos.
7. Confirmar JSON válido, `schemaVersion=1`, `privacy` flags falsas para conteúdo/credenciais/rede/IDs/URIs.
8. Voltar ao app, iniciar nova exportação e cancelar o seletor; confirmar mensagem de cancelamento e ausência de arquivo parcial.
9. Repetir com outro provider (Drive/arquivos OEM, se instalado) e verificar falha amigável se provider não retornar stream ou negar escrita.

## Inspeção obrigatória do conteúdo
- Deve conter só fabricante/marca/modelo/versão/SDK sanitizados, capacidades/contagem USB, dados técnicos de display sem nomes, bateria/economia/thermal, métricas de frames com source/availability e no máximo 10 razões fixas/contadores de saída de processo.
- Não pode conter PIN, token, IP, URL, conteúdo de pedidos, título/intérprete/letra/cues, nomes de arquivo, URIs, serial USB, nome bruto USB, nome de display, build ID, argumentos, trace ou descrição de crash.
- Confirmar que nenhuma informação é enviada automaticamente para rede/telemetria.

## Compatibilidade e lifecycle
- API23–28: abrir Ajuda/exportar; histórico ApplicationExitInfo deve ficar indisponível sem crash; exportar relatório mesmo sem essa seção.
- API29+: testar Downloads/MediaStore e provider SAF.
- Alternar para outra aba e voltar; reabrir Ajuda e copiar relatório deve continuar funcionando.
- Abrir seletor, cancelar e retornar; Activity deve manter estado e não travar.
- Testar dispositivo de pouca memória e tela externa; exportação não pode interromper áudio/MediaSession.
- Confirmar que frameHealth só aparece como available se monitor real foi inicializado, e a origem diz `main_activity_window`.

## Evidência a registrar
- Modelo/variante do aparelho e versão Android (não serial/IMEI).
- SHA-256 do APK instalado e run/artifact de origem.
- Provider usado, destino escolhido, resultado de salvar/cancelar.
- Resultado da inspeção do JSON (não anexar arquivo que contenha informação sensível sem revisão).
- Falhas observadas e passos para reproduzir.

## Estado
Pendente até execução manual pelo usuário em aparelhos reais. CI API35 não substitui essa homologação. Não creditar P2-11 por este checklist.

### Cópia para área de transferência
- Usar **Copiar diagnóstico seguro** e colar em editor local; confirmar que o texto copiado é o mesmo schema allow-listed do arquivo exportado.
- Não usar nem reintroduzir cópia direta do JSON bruto `AndroidDisplayDiagnostics`, pois contém build ID, deviceName/serial USB e nomes de display para diagnóstico local.


## Estado de CI automatizada — 05/12/2026

- CI #450 / SHA `d4d7d02e39db28d552750c76ac626907f5c52594` SUCCESS: 278/278; APK interno SHA-256 `99039eaf74e52fbdcafe994af264fbab437047517b5cab042d3822294398cee8`.
- CI #451 / SHA `bb03a5f38895cf2504c98a1702922b1bf401a2d3` em andamento na última consulta; contém teste UI de clipboard seguro. O manual QA deste arquivo segue pendente e não é substituído pelo emulador.
