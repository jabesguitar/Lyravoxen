# Suspensão persistente da letra por gravação — 14/12/2026

## Causa confirmada por inspeção
Mesmo VideoId pode conter ficha anteriormente contaminada. LoadVideoAsync, cópia offline e cache podem retornar os mesmos cues sem reconfirmar a composição. O identificador do vídeo não comprova a origem da letra. O relatório físico anterior mostrou 34 cues de música homônima; identificador exato ainda não recuperado. Não presumir causa histórica exata nem apagar a biblioteca.

## Entrega
- Menu circular IA: Suspender / liberar letra desta gravação. Confirmação explícita, ID exato e case-sensitive; gravação online/offline com o mesmo ID canônico. Registro local atômico com snapshot da ficha original, mantido após liberar.
- Bloqueio de projeção por frase, palavra, perfil e Holyrics para a gravação suspensa. Áudio não é interrompido. Ações de cadastro continuam disponíveis para correção manual; gravação deve ser liberada explicitamente depois de conferência. Nenhum outro VideoId é suspenso por título semelhante.
- Biblioteca e arquivo permanecem intactos ao suspender. A liberação é vinculada ao hash SHA-256 do texto e cues conferidos, inclusive metadados de revisão. Outra cópia antiga do mesmo VideoId continua bloqueada. Caches da identidade anteriormente suspensa nunca voltam a ser elegíveis. Arquivo de decisão corrompido não é substituído silenciosamente; bloqueia uso automático até recuperação.
- Pedidos, próxima e remoto não prometem sincronização para faixa suspensa; status separado de validação. Confirmação de próxima preserva metadados de confiança dos cues e não relata sucesso após SaveLibrary false.
- Testes de escopo, persistência, não mutação, snapshot, liberação e corrupção. CI e prova física pendentes. A suspensão depende de uma ação explícita; não demonstra reconhecimento acústico automático nem identifica todas as fichas contaminadas. Não publicar snapshots/áudio/credenciais.

## Teste físico necessário
Carregar gravação incorreta, suspender, verificar áudio contínuo e telões vazios; trocar para faixa não suspensa, reiniciar, voltar à gravação original e verificar bloqueio; corrigir e salvar ficha, conferir manualmente a letra e os tempos; liberar, carregar novamente. Exercitar cópia offline e controle remoto. Confirmar que ficha original permanece recuperável localmente.
