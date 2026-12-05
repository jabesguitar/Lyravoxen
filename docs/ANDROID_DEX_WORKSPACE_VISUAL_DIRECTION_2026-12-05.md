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


## Definição do layout real da janela do aplicativo — decisão de referência 05/12/2026

Os fundos/papéis de parede do desktop estão aprovados e permanecem inalterados. Esta seção define a composição da janela do Lyravoxen quando ela é aberta no monitor/ambiente desktop.

### Estrutura real existente no código Android

A implementação Android já contém uma composição desktop de duas colunas, em `MainActivity.kt`, dentro do conteúdo de `ExternalDesktopController`:

1. **Rail lateral esquerda:** marca LYRAVOXEN, identificação ANDROID • DESKTOP e navegação vertical para Ao vivo, Letras, Próxima, Bíblia, Ajuda, Pedidos e Biblioteca Offline. O seletor claro/escuro fica no rodapé da rail.
2. **Área de trabalho à direita:** ocupa o restante da janela, respeita largura máxima de conteúdo e apresenta o cabeçalho da seção seguido do `MainPanel`.
3. **Conteúdo contextual:** `MainPanel` troca o conteúdo principal conforme a seção. Não existe painel direito permanente de fila na composição atual; fila, player, prévia e controles pertencem às seções que os utilizam.
4. **Ao vivo:** conexão/estado, acesso à projeção externa e controles remotos.
5. **Letras:** biblioteca, player/fila local, sincronização por blocos, campos de título/intérprete/autor, letra e ações de envio.
6. **Próxima:** pesquisa e fila de próximas músicas.
7. **Bíblia, Pedidos e Biblioteca Offline:** suas telas ocupam a área de trabalho principal.
8. **Compacto:** em displays estreitos, o rail vira cabeçalho e chips horizontais de navegação; não tentar espremer a rail lateral.

### Regra visual definitiva para a referência

- Preservar a estrutura de duas colunas já implementada: rail fixa à esquerda + painel de trabalho à direita.
- Não acrescentar um painel lateral direito fixo sem nova decisão de produto.
- O papel de parede aprovado é o fundo externo da experiência; a janela do app usa superfícies próprias, arredondadas, com tema azul-marinho/grafite e acentos ciano (ou o tema escolhido pelo usuário futuramente).
- Em monitores largos, limitar a largura do conteúdo e manter margens/gutters consistentes; a implementação atual usa `DesktopLayoutProfile` para compact/wide e largura máxima de conteúdo.
- Manter a mesma sessão/estado do aplicativo entre o display principal e o secundário.
- A fila e controles de áudio são contextuais à seção Letras/Próxima, não uma coluna sempre visível.
- Não redesenhar nem remover recursos funcionais ao converter a referência visual em acabamento de UI.

### O que é e o que não é aprovado

A decisão acima fixa a arquitetura visual da janela. Não significa que um mockup ilustrativo seja a implementação final nem que os testes físicos HDMI/USB-C tenham sido feitos. Os fundos/papéis de parede estão aprovados; o acabamento fino de cores/skin permanece configurável e não deve atrasar o trabalho funcional Android.


### Dimensionamento responsivo confirmado no código

A política `DesktopLayoutProfile` define valores lógicos em dp:

| Perfil | Condição | Rail esquerda | Margem (gutter) |
|---|---|---:|---:|
| Compacto | largura < 900 dp **ou** altura < 540 dp | 0 dp | 8 dp |
| Expandido | largura ≥ 900 dp e < 1200 dp, altura ≥ 540 dp | 208 dp | 12 dp |
| Grande | largura ≥ 1200 dp e altura ≥ 540 dp | 232 dp | 20 dp |

A área principal é limitada a 1800 dp de largura. No perfil compacto, a rail é substituída pelo cabeçalho e chips horizontais. Esses limites já existem em `DesktopLayoutProfile.kt`; não são números propostos para uma implementação futura.

### Como o aplicativo realmente abre na tela externa

`ExternalDesktopController` tenta abrir primeiro uma Activity independente no display secundário quando Android/OEM permitem. Se o lançamento não for permitido, usa uma `Presentation` própria do Lyravoxen como fallback. Em ambos os casos o conteúdo é o mesmo shell desktop de duas colunas, compartilhando o estado do app. Portanto, não é uma janela flutuante com uma terceira coluna fixa; é a superfície/Activity do Lyravoxen ocupando o display secundário, ou a Presentation em tela externa.
