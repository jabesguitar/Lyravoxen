# Lyravoxen Android/DeX — plano de paridade funcional

Data: 2026-12-02
Base Android existente: `feature/android-foundation`
Referência funcional Windows: `feature/equipe-layout-right-sidebar` (commit 2fbc85281e878100668e9f9e36a9da18f16299fb)

## Decisão de produto

Android/DeX é uma nova edição do Lyravoxen, não um aplicativo simplificado com funcionalidades removidas. A versão Windows permanece intacta. A implementação Android deve portar os fluxos e regras funcionais existentes e adaptar a apresentação às telas de celular e desktop.

A identidade visual pode ser modernizada, mas a ordem, agrupamento, hierarquia e posição relativa dos controles devem permanecer familiares aos operadores Windows, especialmente nas áreas Ao Vivo, Próxima Música, Cadastro de Letras e Bíblia.

## Requisitos confirmados pelo usuário

- Preservar a versão Windows pronta; não alterar seus arquivos para desenvolver Android.
- Reaproveitar comportamento e regras já existentes no repositório, não apenas desenhar telas parecidas.
- Android acessível a aparelhos modestos: perfil Lite reduz efeitos, animações, imagens simultâneas e consumo, sem remover funcionalidades.
- Layout adaptável: celular, tablet, monitor externo e janelas desktop/DeX.
- Saída de projeção própria, independente do Holyrics, para monitor principal e terminais independentes na rede local.
- Pesquisa e reconhecimento de letras sincronizadas sem dependência do Holyrics/Rolyrics.
- Cadastro de letras preservando metadados digitados, estrutura de blocos e três colunas no editor em telas largas.
- Próxima Música deve aproveitar a área de navegação hoje desperdiçada, preservando fluxo preparar próxima / tocar próxima.
- Bíblia com catálogo amplo, busca rápida, atalhos, histórico, seleção de tradução e download offline apenas quando a licença permitir.
- Exibir prévias visuais por tela e coletar aprovação antes de consolidar mudanças visuais relevantes.

## Mapeamento de paridade com Windows

| Área Windows | Comportamento a portar | Adaptação Android/DeX |
|---|---|---|
| Ao Vivo | player, letra atual/próxima, fila, estado, comandos, sincronização | mesma hierarquia; toque no celular; mouse/atalhos no DeX |
| Próxima Música | navegador/pesquisa, verificação antecipada de letra, preparar próxima, tocar próxima, fila | navegador com área útil maior; fila lateral em desktop e painel inferior/aba em celular |
| Cadastro de Letras | metadados, análise de estrutura, cartões, marcação manual, sincronização, revisão/rascunho e salvar | cartões responsivos; três colunas quando houver largura; editor de uma coluna em celular estreito sem mudar a ordem lógica |
| Bíblia | digitação rápida de referência, livro/capítulo/versículo, navegação, histórico, projeção | seletor rápido; leitura local; saída externa independente |
| Biblioteca/Pedidos | biblioteca, offline, fila e pedidos conforme fluxos existentes | Room + armazenamento de mídia com política de expiração e permissões Android |
| Ajuda/Configurações | opções, fontes, backup e diagnóstico | equivalentes Android e diagnóstico de hardware/saída externa |

## Regras de implementação visual

1. Usar os nomes e a ordem das áreas do Windows como referência principal.
2. Não trocar a ordem dos controles por conveniência do framework.
3. Em celular, manter a ordem e agrupar controles secundários em painéis recolhíveis; não apagar funções.
4. Em telas largas, restaurar a composição em colunas e painéis do operador.
5. Cadastro de letras: três colunas a partir de largura suficiente; cartões compactos, sem grandes espaços vazios.
6. Próxima Música: navegador ocupa a área central; fila e ações permanecem em painel lateral quando houver largura.
7. Lite: desativar efeitos pesados e limitar pré-carregamento visual, mantendo lógica e funções.

## Bíblia: estratégia de catálogo e licença

O repositório Projeto-Euaggelion/biblia.data lista ARC, ACF, ARA, NVI, NVT, KJA, KJF, NAA e outras traduções; o próprio catálogo distingue traduções de domínio público das que pertencem a editoras. Não se deve assumir que a licença MIT do software autoriza redistribuir todos os textos bíblicos.

Implementar:
- catálogo de traduções com sigla, nome, editora/fonte, licença, disponibilidade, modo offline e atribuição exigida;
- importador para pacotes bíblicos em formatos estruturados compatíveis (JSON, SQLite, Zefania XML), validando versão e licença;
- download offline apenas para traduções com redistribuição/download permitido ou por fonte/editor autorizado;
- para NVI, ARC, NVT, KJA, ARA e ACF, manter suporte de seleção/importação e integração com fonte licenciada/autorizada; não embutir textos protegidos sem permissão;
- não apresentar uma tradução aproximada como se fosse a edição solicitada.

Referência de catálogo: https://github.com/Projeto-Euaggelion/biblia.data
Referência de corpus público/licenças: https://github.com/Projeto-Euaggelion/biblia.publica

## Pesquisa e sincronização musical independentes

Portar a lógica já existente de:
- identificação segura de título/intérprete sem sobrescrever metadados confirmados;
- busca na biblioteca local antes de fontes remotas;
- consulta LRCLIB para letras sincronizadas quando houver correspondência confiável;
- verificação antecipada da próxima música;
- confirmação da versão/intérprete antes de aplicar letra candidata;
- marcação manual sequencial por cartões;
- rascunho/revisão sem interromper a sincronização que está no ar;
- sincronização automática/local quando o dispositivo e a mídia permitirem.

LRCLIB é uma fonte externa sem chave obrigatória, mas impõe identificação de cliente e limites de uso; tratar erros 429/Retry-After e manter cache local. Não prometer cobertura universal: quando não houver letra sincronizada, oferecer cadastro manual e fontes adicionais compatíveis.

## Projeção e terminais independentes

- Criar motor de apresentação próprio.
- Separar interface do operador e conteúdo projetado.
- Usar saída de tela externa Android quando o dispositivo/hardware suportar; a saída HDMI depende de suporte de vídeo do aparelho/adaptador.
- Oferecer receptor de projeção na rede local para terminais independentes, com pareamento seguro e reconexão.
- Holyrics permanece integração opcional de compatibilidade, nunca requisito para a edição Android.

## Compatibilidade e qualidade

- Definir minSdk após spike técnico e matriz de aparelhos; não declarar suporte universal antes de testar.
- Preferir componentes nativos leves, cache controlado, paginação e carregamento sob demanda.
- Testar celular básico, RAM baixa, resolução baixa, Android antigo suportado, tablet, monitor externo, teclado/mouse e rede local.
- Testar cada fluxo funcional com testes unitários e instrumentados; compilar APK debug em CI antes de qualquer release.
- APK debug para testes; assinatura release somente com credenciais protegidas do proprietário.

## Etapas

1. Auditoria de paridade e especificação (este documento).
2. Prévia e aprovação das telas adaptadas à disposição Windows.
3. Implementar shell adaptativo e navegação preservando ordem.
4. Portar Ao Vivo e player/estado.
5. Portar Próxima Música e pesquisa de letras.
6. Portar editor de letras, cartões, três colunas e sincronização.
7. Portar Bíblia, catálogo/licenças, importação e offline.
8. Implementar projeção externa e receptores independentes.
9. Implementar perfil Lite, testes em hardware e APK.
10. Só depois avaliar a independência do Windows, em trabalho separado.

## Limites desta etapa

Este documento registra os requisitos e o mapeamento. Não declara funcionalidades Android concluídas, não altera a versão Windows e não incorpora textos bíblicos protegidos. A prévia visual é conceitual e precisa ser validada em implementação e em aparelhos reais.
