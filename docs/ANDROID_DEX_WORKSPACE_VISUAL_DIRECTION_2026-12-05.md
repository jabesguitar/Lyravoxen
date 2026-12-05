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
