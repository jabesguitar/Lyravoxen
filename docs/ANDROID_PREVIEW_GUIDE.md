# Prévia visual do Lyravoxen Android sem conectar o telefone

Data: 04/12/2026
Branch: feature/android-foundation

## Opção mais simples: Appetize

O Appetize executa um APK Android num dispositivo virtual dentro do navegador. A prévia serve para acompanhar interface e fluxos de toque sem instalar o APK no telefone nem conectar cabo/dock.

1. Abra https://appetize.io/upload.
2. Baixe o artifact APK da execução GitHub Actions desejada (por exemplo, a build #321).
3. Envie o arquivo app-debug.apk.
4. Inicie a sessão virtual e navegue no aplicativo.

Documentação:
- https://docs.appetize.io/
- https://docs.appetize.io/platform/app-management/uploading-apps/android

Observações:
- Disponibilidade, limites de sessão, autenticação e preço dependem do plano Appetize; verificar antes de uso prolongado.
- Um emulador no navegador não comprova compatibilidade com DP Alt Mode, HDMI, VGA, USB DisplayLink, firmware OEM, teclado/dock físico ou Activities em monitor secundário.
- Recursos que dependem de um display físico secundário precisam da CI instrumentada e, depois, homologação em hardware.
- Não enviar APKs internos ou dados privados para serviço de terceiros sem avaliar as regras de privacidade da organização.

## Alternativa: Android Device Streaming

Android Studio Device Streaming permite controlar dispositivos Android remotos a partir do Device Manager. É útil para testar diferenças entre fabricantes e versões quando houver aparelhos compatíveis disponíveis.

- https://developer.android.com/studio/run/android-device-streaming?hl=pt-BR
- Exige Android Studio e projeto/permissões do Firebase.
- Cotas gratuitas podem existir no plano Spark, mas uso além dos limites pode ter cobrança. Não tratar como serviço ilimitado ou necessário para o projeto.

## Preview por build (planejado, não integrado)

O workflow Android atual gera um artifact ZIP contendo app-debug.apk e outro ZIP com relatórios. A integração automática a Appetize exigiria conta, autorização e credenciais apropriadas; nenhuma credencial deve ser adicionada ao repositório. Até essa integração ser configurada, a publicação do artifact no GitHub é a fonte oficial de APK por build.

Para cada preview, registrar: número/run, SHA do commit, SHA-256 do APK, data de expiração do artifact e observação de que emulação não é homologação física.


## Estado 04/12/2026
CI #327 gerou APK debug no artifact `15810585950`; SHA-256 extraído `6a444653eb17872cb19d295c34da9032575e367e3abb2742e305c6f333130c1f`. Testes em API35 emulator, não hardware físico. Lote A ainda aguardava CI #331. Não apresentar este preview como desktop premium concluído ou compatibilidade física homologada.


## Status do preview — atualização 04/12/2026
#331 não gerou APK devido a erro de sintaxe no arquivo de teste. #332 valida a correção; não existe novo APK comprovado até o resultado final. Não distribuir o preview anterior como build do lote A.

## Regra de lotes
Atualizações de preview e UI devem ser agrupadas com funcionalidades relacionadas e testes, em vez de pequenas alterações isoladas. Um commit por lote e CI antes de considerar a entrega pronta.
