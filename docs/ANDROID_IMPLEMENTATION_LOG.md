# Registro de implementação Android/DeX

## 2026-12-02 — primeira implementação da área de trabalho adaptativa

Branch: `feature/android-foundation`
Commit: `98fd65fe7bc209cb7be9943f8a63fe93a5bb8ad0`

### Implementado nesta etapa

- Substituída a tela única demonstrativa por uma estrutura adaptativa para celular e telas largas.
- Em telas largas, navegação lateral persistente e área principal de trabalho.
- Em telas estreitas, navegação horizontal por abas.
- Seções iniciais: Ao Vivo, Letras, Próxima Música, Bíblia e Ajuda.
- Cadastro de Letras contém área de edição e área Blocos.
- Em tela larga, área Blocos dispõe três colunas expansíveis para leitura visual de letras e seleção manual de um bloco.
- Próxima Música reserva a maior parte da área para pesquisa/navegação e mantém fila/ações em painel secundário compacto em telas largas.
- Ao Vivo apresenta prévia de projeção em área principal e controles separados.
- Tema claro/escuro mantido.

### Importante — limites desta entrega

Esta é a primeira implementação da estrutura visual e de interação local, não a portabilidade funcional completa. A seleção de bloco atualiza a prévia local; ainda não envia a apresentação a um monitor externo. Pesquisa de música, player, sincronização, Bíblia com textos licenciados/offline, terminais de rede e conexão de projeção ainda precisam ser ligados aos respectivos serviços e testados.

### Proteção do original

Somente `android/app/src/main/java/com/lyravoxen/android/MainActivity.kt` foi alterado nesta entrega, na branch Android. Nenhum arquivo da aplicação Windows foi modificado.

### Validação pendente

O workflow `Android APK build` está configurado para ser acionado por push nesta branch quando arquivos Android mudam. Confirmar no GitHub Actions se a compilação conclui; corrigir eventuais erros antes de distribuir o APK.
