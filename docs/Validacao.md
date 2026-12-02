# Validação local antes da apresentação

## Evidências já recebidas

- Restauração e compilação dos cinco projetos com êxito no Windows.
- 35 testes unitários aprovados, zero falhas e zero ignorados (registro de `Validar-Projeto.cmd` enviado pela equipe).
- 16 capturas reais da interface, incluindo login e módulos da sessão administrativa ([galeria](screenshots/README.md)).

## Registro de homologação funcional — 01/12/2026

Responsável pelo repositório e pela submissão acadêmica: **Samuel Pereira De Souza (RA 924112804)**.

A equipe informou aprovação dos 23 itens abaixo, sem pendências. Este registro reproduz a confirmação recebida; não representa uma nova execução independente nem comprovação individual de cada operação. A versão exata do servidor MySQL e logs individuais não foram fornecidos.

| Item | Resultado informado |
|---|---|
| Login | Aprovado |
| Permissões | Aprovado |
| Logout | Aprovado |
| Clientes | Aprovado |
| Produtos | Aprovado |
| Categorias | Aprovado |
| Fornecedores | Aprovado |
| Usuários | Aprovado |
| Filtros | Aprovado |
| Estoque | Aprovado |
| Estoque baixo | Aprovado |
| PDV | Aprovado |
| Pagamento | Aprovado |
| Baixa automática | Aprovado |
| Estoque insuficiente | Aprovado |
| Cancelamento | Aprovado |
| Compras | Aprovado |
| Recebimentos | Aprovado |
| Promoções | Aprovado |
| Dashboard | Aprovado |
| Histórico | Aprovado |
| Relatórios | Aprovado |
| Auditoria | Aprovado |

**Total: 23 aprovados / 23; nenhuma pendência funcional informada.**

## Cenários adicionais para regressão e conferência

Reexecute `Validar-Projeto.cmd` se houver alteração no código. Não avance para a apresentação se houver erros de compilação ou testes falhando. A lista abaixo detalha os resultados esperados para uma futura regressão; não atribui aprovação independente a cada condição de borda ou cenário concorrente.

| Cenário | Resultado esperado |
|---|---|
| Inicialização com a configuração existente | Abre login, sem recriar banco |
| Login inválido / inativo | Acesso negado |
| Login dos três perfis | Menus e indicadores de acordo com permissões |
| Logout | Sessão encerrada, volta ao login e registra auditoria |
| Clientes / categorias / fornecedores | Criar, consultar, editar, inativar, excluir somente sem vínculos |
| Usuários | Criar, editar, redefinir senha, preservar último admin |
| Produtos | Criar com saldo zero, impedir SKU duplicado e unidade incompatível |
| Produtos / categoria | Selecione categoria, combine busca por SKU/nome, limpe filtros; produtos de outras categorias não aparecem |
| PDV / categoria | Login como caixa, selecione categoria ativa e busque; não expõe custos |
| Estoque | Entrada, saída, justificativa e saldo anterior/posterior |
| Estoque insuficiente | Saída rejeitada, sem gravação parcial |
| Promoção | Ativar campanha vinculada e conferir melhor desconto válido |
| Venda sem cliente | Finalizar com saldo suficiente |
| Pagamento misto | PIX, cartão, dinheiro e troco corretos |
| Pagamento insuficiente | Rejeitar, conservar carrinho |
| Venda finalizada | Itens, pagamentos e movimentações coerentes |
| Cancelamento | Estorno integral, estoque restituído, sem novo cancelamento |
| Pedido de compra | Produto vinculado ao fornecedor; não altera saldo |
| Recebimento parcial / integral | Entrada de estoque e transição de status |
| Recebimento acima do pendente | Rejeitar, sem alterações |
| Relatórios | Dados e períodos coerentes com o banco |
| Auditoria | Login, logout, cadastros, vendas, compras e estoque registrados |
| Falhas e concorrência | Sem estoque negativo ou persistência parcial; não repetir commit incerto |

Depois, execute as consultas de integridade de `database/04_queries.sql` no Workbench e confira se não existem divergências. Use uma base fictícia de teste e anote os resultados. As capturas reais já estão em `docs/screenshots/` e no README principal; adicione evidências complementares de operações críticas, se necessário.

A compilação e os 35 testes unitários foram demonstrados para a v1.1. A homologação funcional do checklist de 23 itens foi confirmada pela equipe em 01/12/2026. Preserve essa distinção entre evidência de execução e resultado declarado. Se houver alterações, registre a data, máquina, versão do MySQL e resultados de regressão; não marque automaticamente cenários adicionais de concorrência e falhas como executados.
