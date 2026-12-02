# Planejamento dos scripts SQL

> Registro do planejamento original v0.7. Para a implementação atual, consulte `Implementacao.md`, os manuais revisados e o PDF v1.1.

Nenhum script executável foi criado nesta etapa. O modelo físico é a referência para a etapa 09. A criação será executada numa instância MySQL, com conta administrativa separada da conta do aplicativo.

| Arquivo previsto | Conteúdo e critério |
| --- | --- |
| 01_schema.sql | Criar nexus_paper, charset/collation, 19 tabelas InnoDB, colunas, tipos, defaults e PKs. |
| 02_constraints.sql | UQ, CHECK, índices de suporte e 28 FKs (23 simples + 5 compostas); criar chaves referenciadas antes das FKs; RESTRICT. |
| 03_seed.sql | Dados fictícios consistentes; perfis, usuários de demonstração com BCrypt, cadastros, vínculos, estoque e operações históricas. |
| 04_queries.sql | JOINs, agregações, consultas de dashboard/relatórios e verificações de integridade, somente leitura. |

Ordem de criação e dados: perfis → usuários → cadastros → produtos e estoque → associações e campanhas → pedidos e recebimentos → vendas e pagamentos → movimentações e auditoria conforme eventos. Respeitar dependências em cada transação; registrar estoque inicial por ajuste ou recebimento, nunca saldo sem movimento. Não desabilitar integridade para mascarar erros. Não incluir credenciais reais. DDL no MySQL não deve ser tratado como uma transação de negócio única; validar cada fase antes de prosseguir.

## Massa de demonstração planejada

| Tabela/grupo | Volume proposto |
| --- | --- |
| Perfis | 3 |
| Usuarios | 5 |
| Clientes | 30 |
| Categorias | 8 |
| Produtos e Estoque | 50 cada |
| Fornecedores | 10 |
| Vendas | 100 |
| PedidosCompra | 15 |
| Promocoes | 5 |
| Demais tabelas | Conforme vínculos e operações geradas |

Os quantitativos são metas de demonstração, não registros já inseridos. Incluir casos de saldo zero, baixo, normal, pagamento misto, venda sem cliente, desconto integral, venda cancelada, pedido aberto/parcial/recebido/cancelado e campanha vigente/agendada/encerrada/inativa. Usar nomes, documentos e contatos fictícios, hashes de credenciais de demonstração claramente identificadas. Não publicar dados pessoais reais.

## Consultas e verificações previstas

Conferir existência de 19 tabelas, PKs, 28 FKs, índices e CHECKs; produtos sem saldo (esperado zero); divergência entre saldo e soma assinada dos movimentos (zero); continuidade de saldo anterior/posterior; totais de itens versus cabeçalhos; pagamentos versus venda; recebimentos acima do solicitado; movimentações por origem; estoque baixo por SKU; vendas líquidas por período; cinco produtos por faturamento; pedidos pendentes; pagamentos por forma/status; auditoria por responsável. Consultas de relatório não devem multiplicar valores ao juntar itens e pagamentos (agregar separadamente antes de combinar). Validar EXPLAIN quando necessário.
