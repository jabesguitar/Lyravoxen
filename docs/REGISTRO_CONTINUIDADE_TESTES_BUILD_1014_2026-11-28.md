# Registro de continuidade — testes do build #1014 e solicitações seguintes

**Data do registro:** 28/11/2026  
**Projeto:** Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Último build existente e aprovado:** Windows #1014  
**Workflow:** https://github.com/jabesguitar/Lyravoxen/actions/runs/46206127793  
**Código do build:** `dfb008b03aba57fd46ae7947cbfcfd676a2aba0e`  
**Estado:** não houve alteração de código nesta etapa de conversa; foi feita auditoria do #1014 e organizada a lista de testes.

## 1. Histórico confirmado no GitHub
Já existem os registros:
- `MEMORIA_CONTINUA.md`
- `RETOMADA_ATUAL.md`
- `docs/EXECUCAO_CORRECOES_P0_2026-11-28.md`
- `docs/ROTEIRO_TESTES_CADASTRO_LETRAS_BUILD_1014.md`

O registro atual complementa esses arquivos e não substitui o histórico anterior.

## 2. O que já está implementado no build #1014
- Diálogo de alterações pendentes com opções Sim / Não / Cancelar.
- Botão **Cancelar edição**, para restaurar o último cadastro salvo sem salvar o rascunho.
- Editor com modos automático e manual.
- Modo manual com cartões projetáveis e navegação circular.
- Controle remoto com aba **Letras**, estado da música, cartões, projeção e troca de modo.
- Pedidos no controle remoto com botão **Offline**, ligado ao importador do computador.
- Failover YouTube → arquivo local com limiar de buffering de 3 s ou ausência de avanço por 5 s.
- Retorno offline → YouTube com confirmação de reprodução e posição, timeout de 12 s e tentativas com intervalos 2/4/8/12 s.

## 3. Testes a executar no build #1014
### A. Cadastro de Letras
1. Altere uma letra sem salvar e tente substituir por uma letra pesquisada.
2. **Sim:** deve salvar o cadastro atual e depois aplicar a letra pesquisada.
3. **Não:** deve descartar o rascunho anterior e cancelar a substituição, sem mudar indevidamente de tela.
4. **Cancelar:** deve manter o rascunho anterior intacto.
5. Altere texto, intérprete e tempos; clique **Cancelar edição** e confirme. A última versão salva deve voltar, sem reiniciar a música.
6. Teste o modo automático com tempos salvos.
7. Teste o modo automático com letra sem tempos, durante música tocando.
8. No manual, clique em um cartão e teste Anterior/Próximo, incluindo passar do último para o primeiro e vice-versa.
9. Confirme que a projeção chega ao Lyravoxen e ao Holyrics.

### B. Controle remoto
10. Abra o controle pelo celular e entre na aba **Letras**.
11. Projete cartões pelo celular; teste modo automático/manual e Anterior/Próximo circular.
12. Na aba Ao vivo, em Pedidos, toque **Offline** em um pedido sem cópia.
13. Confirme no computador o diálogo/importação, aguarde o fim e confira arquivo e validade. Um item já offline válido não deve baixar novamente.

### C. Troca online/offline
14. Antes de desconectar, execute Diagnóstico e confirme **Cópia offline correspondente: SIM**.
15. Toque uma música online, anote o segundo e a frase; desconecte a internet sem pausar.
16. Confira se muda para o arquivo local em menos tempo, mantendo segundo e letra.
17. Reconecte a internet e confira se o YouTube volta no ponto atual sem interrupção nem salto.
18. Anote o tempo de troca para offline e o tempo de retorno para online.
19. Se falhar, execute Diagnóstico e depois Relatório; guarde o texto completo.

## 4. Solicitações novas — ainda não implementadas após o build #1014
- Redesenho mais simples do Estúdio de Letras, com duas telas/áreas claras: Automático e Manual.
- No diálogo, confirmar em uso real o comportamento de Não; o objetivo do usuário é descartar o rascunho sem abrir inesperadamente a aba Letras.
- Revisar reconexão ao YouTube: no teste real do usuário, várias tentativas não conseguiram reassumir a reprodução.
- Reduzir mais o atraso percebido na troca para offline, atualmente relatado como aproximadamente 10–15 s.
- Revisar o fluxo completo de sincronização automática com Whisper e o manual, incluindo pesquisa/importação e projeção.

**Importante:** nesta conversa, o código foi apenas inspecionado. As alterações propostas para simplificar o editor e acelerar/reparar o failover ainda não foram gravadas nem compiladas. Não considerar esses itens concluídos.

## 5. Pacotes do build #1014
- Instalador Windows x64 — Artifact ID `15288415291`
- Windows x64 portátil — Artifact ID `15288380272`
- Pacote Windows x64 — Artifact ID `15288320460`

Acesse os artefatos pela página do workflow #1014:
https://github.com/jabesguitar/Lyravoxen/actions/runs/46206127793

## 6. Próxima ação
Executar os testes 1–19 no build #1014. Depois, usar o resultado e o Relatório para implementar a próxima correção, sem reiniciar o projeto, sem misturar a branch com a main e registrando o próximo marco em Markdown.
