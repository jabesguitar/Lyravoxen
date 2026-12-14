# Candidato — transição Pedidos/Próxima/Ao Vivo
Base 00e8bc86b7cbbd6286f362325431ce84d4ec7574. Confirmação tardia do player consome somente a faixa que realmente abriu; seleção nova preservada. Verificação de prévia invalida resultados antigos e respeita suspensão após await. Confirmação da próxima faz rollback de ficha e pastas em erro de SaveLibrary, protege duplicatas com tempos. Ajuda/remoto e guardas estáticas. Não compilado ainda. Sem alteração do motor acústico, 5/9 mantido; validar após #4088.


Revisão sobre base b88c4b5e5c5f5bdd22d5246638a2ea7cc41867d7: seis arquivos do candidato não colidem com a correção #4089. Ajuste adicional: a próxima offline direta permanece na fila até MediaOpened iniciar a reprodução, com referência à ficha atual e à seleção ainda preparada e verificação do caminho. Falha de arquivo/decodificação ou troca de mídia limpa a intenção pendente sem consumir a fila. Ajuda desktop/remota e guarda estática. A confirmação online da reserva offline ainda requer revisão específica; não declarar fluxo inteiramente aprovado. CI e teste físico pendentes; não promover antes de #4090 verde.


Segunda revisão: evento ready não consome mais próxima online. Apenas estado Playing da sessão atual, ou MediaOpened da cópia local correspondente, confirma a seleção. Fallback conserva identidade original da seleção, mesmo se a ficha de reprodução é uma cópia; erros e troca de mídia limpam intenção pendente sem consumir seleção nova. Ajuda/remoto e contratos estáticos atualizados. Ainda sem CI ou teste físico do candidato.
