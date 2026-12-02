# Manual do usuário — revisão acadêmica v1.1

Roteiro baseado nos controles e fluxos presentes no código consolidado. Consulte as 16 capturas reais fornecidas pela equipe em [Capturas do sistema](screenshots/README.md). As imagens ilustram os módulos, mas não substituem a homologação dos fluxos.

## Acesso e navegação

Entre com e-mail e senha. O menu lateral apresenta módulos conforme o perfil: administrador (todos), caixa (dashboard, PDV, próprias vendas e clientes), estoquista (dashboard, cadastros comerciais, compras e estoque). Use Sair da conta para encerrar a sessão. O dashboard abre com indicadores do perfil e botão Atualizar.

## Cadastros

- Clientes: Novo cliente, Editar, Ativar/inativar e Excluir quando sem histórico. Pesquise nome, CPF ou contato.
- Produtos: Novo produto, Editar e Atualizar. Selecione uma categoria e combine com a busca de nome, SKU ou código de barras. Limpar filtros retorna à lista integral. Na edição, informe nome, categoria, SKU, unidade, preços, mínimo e status. Produto novo tem estoque zero. Inativação equivale à exclusão lógica; não apague histórico.
- Categorias: Nova categoria, Editar, Ativar/inativar, Excluir quando sem vínculos. Categoria com produtos ativos não pode ser inativada.
- Fornecedores: Novo fornecedor, Editar, Produtos vinculados, Excluir quando permitido. Alteração de status na edição; CNPJ obrigatório. Vínculo permite informar código externo e custo.
- Usuários: Novo usuário, Editar/redefinir senha. Informe nome, e-mail, perfil, status e senha quando necessário. O último administrador ativo é protegido. Inativação preserva histórico.

## Estoque e movimentações

Abra Estoque, consulte saldos e mínimo; use as ações de ajuste para entrada ou saída com quantidade e justificativa. Saldo negativo é bloqueado. Consulte Movimentações para ver tipo, origem, responsável e saldos anterior/posterior. O histórico é somente leitura.

## PDV e vendas

No Ponto de venda, pesquise por nome, SKU ou código de barras; selecione uma categoria ativa para restringir os resultados e clique Buscar. Enter busca e pode adicionar o único resultado; duplo clique seleciona um item. Adicione quantidade, selecione cliente opcional, revise o carrinho. Altere quantidade, remova ou limpe quando necessário. Promoções válidas são calculadas automaticamente. Pagamento (F9) abre diálogo com PIX, crédito, débito e dinheiro recebido. Confira total e troco e confirme os valores externos antes de concluir. O estoque é reduzido na transação. Vendas permite consultar por período/status, detalhes e cancelamento integral por administrador com justificativa, devolução e estorno administrativo. Não há integração bancária.

Atalhos do PDV: F2 pesquisa, F4 cliente, F6 quantidade, F8 remover, F9 pagamento. Enter confirma a seleção; Tab navega pelos campos. Nenhum atalho dispensa validações.

## Compras e recebimentos

Em Compras/recebimentos, clique Novo pedido, selecione fornecedor ativo e produtos vinculados, informe quantidades e custos e confirme. O pedido não altera estoque. Receber mercadorias permite indicar quantidades pendentes que chegaram, documento e observação. Confirme somente após conferência. Recebimentos parciais atualizam o saldo e status. Cancelar pedido exige justificativa e só é permitido antes do primeiro recebimento. Detalhes/histórico mostra itens e recebimentos. Não é possível cancelar um recebimento confirmado nesta versão.

## Promoções

Administrador cria ou edita campanha percentual/fixa, período e produtos vinculados. O maior desconto válido é aplicado no PDV, sem acumular. Condições de campanha já usada são protegidas; desative quando necessário. Não há combos/kits.

## Relatórios e auditoria

Em Relatórios escolha o tipo, o período quando aplicável e Consultar. O relatório de vendas mostra registros e total das vendas válidas. Oito relatórios: vendas, produtos vendidos, estoque, movimentações, compras, recebimentos, pagamentos e clientes. Não há exportação PDF/Excel do aplicativo. Auditoria permite consulta por período e busca; o histórico não pode ser editado. Configurações apresenta identificação e teste de conexão.

Em falha com resultado de transação indeterminado, confira o histórico antes de tentar novamente, inclusive valores pagos/devolvidos externamente. Não use esta aplicação como sistema fiscal ou bancário.
