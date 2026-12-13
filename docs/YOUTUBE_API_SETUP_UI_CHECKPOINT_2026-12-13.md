# Ajuste de configuração da YouTube Data API — 13/12/2026

- Branch exclusiva: `feature/ai-sync-original-left`.
- Commit de produto: `81dfdb7c0d795353946a447889b105a2e94572c0`.
- Arquivo alterado: `src/Lyravoxen.Desktop/MainWindow.xaml.cs`.
- A janela Configurar Gemini já possuía campo separado para a chave YouTube, salvamento local e proteção DPAPI por usuário/Windows. O ajuste acrescenta atalhos visíveis:
  - **ⓘ Criar chave YouTube** → Google Cloud Console / APIs e serviços / Credenciais.
  - **Ativar YouTube API** → página da YouTube Data API v3 no Google Cloud.
- Os atalhos abrem o navegador padrão; não fazem login, não criam credenciais automaticamente e não enviam a chave. O usuário cria a chave no Google Cloud e cola no campo YouTube do aplicativo.
- A chave fica vinculada ao perfil Windows deste computador via DPAPI CurrentUser. No PC da igreja, é necessário gerar/usar uma chave disponível para aquele ambiente e cadastrá-la novamente no aplicativo; não copiar o arquivo DPAPI entre computadores.
- Evidência do usuário: a página Google Cloud exibida mostra botão **Desabilitar API** e estado **Ativado** para YouTube Data API v3. Portanto, a API está habilitada no projeto atualmente selecionado. Ainda falta criar a credencial (a própria página informa “Criar credenciais”).
- O erro HTTP 401 da URL `api.github.com/repos/.../actions/artifacts/.../zip` é resposta de autenticação do GitHub REST para download sem autorização; não indica falha da build nem da YouTube API. Baixar o artefato pela página Actions do GitHub, com sessão autenticada, em Actions → execução #4013 → Artifacts → `Lyravoxen-Principal-Windows-x64-portable`.
- CI ainda precisa ser observado para o commit `81dfdb7`; não declarar compilação aprovada até run terminal e jobs pertinentes confirmados.
- Não alterados: `main`, branch Equipe, Android/APK/DeX.
- Próximo passo: confirmar CI do commit, baixar novo Portable após publicação, testar abertura dos dois atalhos, cadastrar chave YouTube e realizar busca real. 
