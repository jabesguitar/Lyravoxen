# Lyravoxen Android — Direção visual do ambiente DeX

**Data:** 05/12/2026  
**Status:** direção visual inicial aprovada pelo usuário; escolha final entre temas pendente.  
**Escopo:** conceito visual, não implementação Android aprovada.

## 1. Referência-base preservada

O usuário aprovou a primeira prévia DeX (ondas abstratas suaves, azul-claro com verde-água, desktop limpo, dock inferior, painel de trabalho e área ampla de projeção). Essa direção permanece como referência-base do projeto e não deve ser descartada durante novas explorações.

A prévia foi gerada nesta conversa e está disponível no histórico. A imagem binária ainda não foi adicionada ao Git nesta atualização; este documento registra a direção e as decisões, sem fingir que o PNG foi commitado.

## 2. Três variações propostas

| Tema | Paleta | Personalidade | Status |
|---|---|---|---|
| Azul profundo / Titanium | azul-marinho, grafite, azul elétrico, turquesa | tecnológico, forte, contraste alto | proposta |
| Cristal / Aqua | azul-claro, ciano, verde-água, branco | universal, leve, claro e calmo | proposta |
| Aurora / Rose | rosa, lavanda, coral, azul-pastel | luminoso, delicado, acolhedor | proposta |

O tema original azul-claro/verde-água também permanece na família de opções. Os rótulos “masculino” e “feminino” usados durante a exploração são referências estéticas informais, não restrições: qualquer pessoa pode selecionar qualquer tema.

## 3. Estrutura visual comum

- Navegação lateral: Início, Letras, Próxima Música, Pedidos, Biblioteca Offline, Bíblia e Configurações.
- Área central de trabalho: busca, pastas/playlists, fila e histórico.
- Área de projeção: preview grande, texto legível e controles de tela.
- Controles de mídia: anterior, play/pause, próximo, volume e progresso.
- Status visíveis: áudio, projeção e biblioteca offline.
- Dock inferior e indicadores do sistema.
- Painéis arredondados, hierarquia tipográfica clara e animações discretas.
- Layout responsivo para monitor/TV, sem reduzir a interface a um telefone ampliado.

## 4. Princípios de produto

1. Temas são skins visuais; não alteram comportamento, dados ou permissões.
2. Preferência de tema deve persistir e poder ser alterada sem reiniciar a sessão de mídia.
3. Contraste e legibilidade têm prioridade sobre efeitos decorativos.
4. Fornecer modo claro/escuro e respeitar telas de baixa resolução e dispositivos modestos.
5. Não fixar uma opção como definitiva até o usuário escolher.

## 5. Plataforma DeX / multi-display

O conceito é um ambiente próprio do Lyravoxen, sem depender do Samsung DeX, Windows, Holyrics ou Rollerix.

- API 26+: considerar Activity em display secundário quando o display e o sistema permitirem.
- API 23–25: fallback com Presentation vinculada ao host; não prometer Activity independente nessas versões.
- Saída HDMI/USB-C/VGA depende de suporte físico do telefone, adaptador e modo de vídeo; USB-C por si só não garante vídeo.
- Não exigir root, Shizuku ou serviço pago.
- A experiência externa deve manter sessão de áudio e projeção coerentes com a tela principal.

## 6. Próxima decisão

Aguardar o usuário escolher o tema preferido ou aprovar uma combinação. Até lá, as quatro direções permanecem exploratórias. Não implementar tema ou alterar layout de produção com base apenas em mockup.

## 7. Artefatos

As imagens geradas para comparação permanecem no histórico desta conversa. Este commit contém o registro documental da direção; os arquivos PNG binários não foram incluídos no Git nesta atualização.


## Definição do layout real do aplicativo aberto no desktop — decisão de referência 05/12/2026

Os fundos/papéis de parede do desktop estão aprovados e não serão reabertos. A composição real do Lyravoxen aberto no ambiente desktop deve seguir o shell `DesktopWorkspace` já existente, que é o caminho preferencial quando Android/OEM permitem lançar uma Activity independente no display secundário.

### Layout canônico — DesktopWorkspace / ExternalDesktopActivity

1. **Barra superior:** marca Lyravoxen com ícone L, identificação DESKTOP SPACE, status/conexão do display e etiqueta ANDROID.
2. **Rail vertical esquerda:** ícones para Início, Aplicativos, Ao vivo, Letras, Próxima, Bíblia, Pedidos, Biblioteca Offline e Ajuda. A seção ativa fica destacada.
3. **Cabeçalho central:** título da área atual (Bem-vindo ao Desktop ou nome da seção), subtítulo e identificação de display externo.
4. **Atalhos de seção:** cartões horizontais para Ao vivo, Letras, Próxima e Bíblia, no topo da área de trabalho.
5. **Painel central principal:** ocupa a maior parte da largura (peso relativo 1,7); seu conteúdo muda com a seção selecionada. Em Ao vivo mostra estado remoto/projeção e comandos; em Letras mostra o bloco atual e navegação entre blocos; nas demais seções mostra os dados e ações correspondentes.
6. **Painel direito permanente “Agora / Reprodução”:** peso relativo 1,0; mostra faixa atual, estado de reprodução, botões anterior/play-pause/próxima e quantidade de faixas na fila. Este painel fica visível em todas as seções no shell canônico.
7. **Dock inferior:** botão Iniciar, atalhos rápidos das seções, atalho Aplicativos, faixa atual e status do Lyravoxen. O menu Iniciar abre busca e acesso às seções/aplicativos.
8. **Biblioteca de aplicativos:** abre dentro da área central e mostra aplicativos instalados em grade, com busca e lançamento quando o sistema permitir.

### Esquema da janela

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│ L [LYRAVOXEN / DESKTOP SPACE]                  ● STATUS              ANDROID │
├───────────┬─────────────────────────────────────────────┬───────────────────┤
│           │ SEU ESPAÇO DE TRABALHO                      │                   │
│  INÍCIO   │ Bem-vindo ao Desktop / seção selecionada    │                   │
│  APPS     │ [Ao vivo] [Letras] [Próxima] [Bíblia]       │                   │
│  AO VIVO  ├──────────────────────────────┬──────────────┤                   │
│  LETRAS   │ LYRAVOXEN / SEÇÃO            │ AGORA        │                   │
│  PRÓXIMA  │                              │ Reprodução   │                   │
│  BÍBLIA   │ Painel principal contextual  │ Faixa atual  │                   │
│  PEDIDOS  │ e conteúdo/ações da seção    │ ◀  ▶  ▶|     │                   │
│  OFFLINE  │                              │ Itens na fila│                   │
│  AJUDA    ├──────────────────────────────┴──────────────┤                   │
├───────────┴─────────────────────────────────────────────┴───────────────────┤
│ [Iniciar] [Ao vivo] [Letras] [Próxima] [Bíblia] [Apps]       faixa / status │
└─────────────────────────────────────────────────────────────────────────────┘
```

### Responsividade confirmada no código

`DesktopLayoutProfile` usa largura/altura lógica em dp para definir o perfil:
- Compacto: largura < 900 dp ou altura < 540 dp; rail com 58 dp no DesktopWorkspace e espaçamentos reduzidos.
- Expandido: largura ≥ 900 dp e < 1200 dp, altura ≥ 540 dp.
- Grande: largura ≥ 1200 dp e altura ≥ 540 dp.
- No DesktopWorkspace, rail é 58 dp em compacto e 76 dp em expandido/grande; o shell mantém o painel principal e o painel de reprodução, com tipografia e margens reduzidas em compacto.
- O perfil de Presentation legado usa política separada: rail de 208 dp em expandido e 232 dp em grande; em compacto troca rail por cabeçalho e chips. A área principal é limitada a 1800 dp.

### Diferença técnica atual que precisa ser eliminada

`ExternalDesktopController` prefere `ExternalDesktopActivity` quando o Android permite; essa Activity renderiza o `DesktopWorkspace` descrito acima. Se o lançamento de Activity independente não for permitido, o controller usa `Presentation` e injeta o conteúdo de `MainActivity`, que hoje tem outra composição (rail larga com Header + MainPanel, sem painel de reprodução permanente).

**Decisão de produto:** `DesktopWorkspace` é o layout canônico. A Presentation de fallback deverá ser alinhada a ele em uma etapa própria de paridade visual, para que usuários de aparelhos mais antigos não recebam uma interface diferente. Não declarar essa paridade já implementada.

### Papel de parede e identidade

- Usar os papéis de parede já aprovados como fundo do ambiente desktop; não alterar suas artes.
- Manter o shell do Lyravoxen em superfícies arredondadas azul-marinho/grafite, com acento ciano e contraste alto.
- A janela/app é o layout descrito acima; o papel de parede é o fundo atrás dele, não uma alternativa de navegação.
- Não acrescentar outra coluna, painel permanente ou nova navegação além da composição canônica sem nova decisão do usuário.

### Escopo e validação

A definição fixa a arquitetura visual real de referência, mas não significa que o shell foi redesenhado nesta PR de Save/Import. Ainda faltam testes físicos em HDMI/USB-C, teclado/mouse e hot-plug. O alinhamento do Presentation fallback será planejado como lote separado, sem bloquear a conclusão funcional do Lote B.


### Paleta atual do DesktopWorkspace (fonte: código)

A composição canônica atual usa estes tokens de cor em `ExternalDesktopController.kt`:
- Fundo do shell: `#071321`
- Superfície (topbar/rail/painéis): `#102338`
- Superfície elevada/controles: `#18334D`
- Destaque ciano: `#55D9E8`
- Texto principal: `#F2F7FC`
- Texto secundário: `#A5B8CA`

Esses valores descrevem o código atual, não uma aprovação separada de cada tom. Os papéis de parede aprovados permanecem independentes e serão usados como fundo do ambiente na etapa de integração visual; não declarar os PNGs já embutidos no APK.


## Expansão confirmada — catálogo universal de aplicativos Android — 05/12/2026

O usuário confirmou que deseja abrir aplicativos Android externos dentro da experiência Desktop Space, não apenas as seções internas do Lyravoxen. Exemplos expressos: YouTube, navegador Google/Chrome, WhatsApp e demais aplicativos lançáveis disponíveis no aparelho. A intenção é catálogo geral, sem lista fixa.

**Correção da auditoria:** já existe infraestrutura funcional parcial no código: `InstalledAppCatalog`, `DesktopLaunchableApp`, `ExternalDisplayAppLauncher`, e integração de `ExternalDesktopActivity` com `DesktopWorkspace`. O Manifest já declara uma consulta de pacotes limitada ao intent MAIN/LAUNCHER, sem QUERY_ALL_PACKAGES. A Activity carrega catálogo em IO, limita cache de ícones conforme perfil de desempenho e tenta abrir no display externo com ActivityOptions quando permitido.

**Limite atual:** abrir um aplicativo em display secundário depende de suporte Android/OEM e política de segurança. WindowManager do Android controla as janelas externas; o Lyravoxen não pode embutir arbitrariamente a interface de qualquer app em Compose. Quando a tentativa externa não é suportada/bloqueada, a UI atual informa isso; fallback integrado para abrir no display principal mantendo o desktop externo ainda precisa ser projetado e testado.

Plano e critérios completos: `docs/ANDROID_DEX_UNIVERSAL_APP_LAUNCHER_PLAN.md`. Lotes propostos DEX-APP-1 a DEX-APP-4. Não declarar funcionalidade homologada em aparelhos físicos ainda.
