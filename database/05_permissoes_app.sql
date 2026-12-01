-- Nexus Paper | Etapa 09.03 | Execute com a conta administrativa.
-- Crie primeiro a conta em uma consulta separada:
-- CREATE USER 'nexus_app'@'127.0.0.1' IDENTIFIED BY RANDOM PASSWORD;
-- Guarde a senha retornada somente em configuracao privada local.
-- Se a conta ja existe, confira seus privilegios antes de continuar.

GRANT SELECT ON `nexus_paper`.* TO 'nexus_app'@'127.0.0.1';
GRANT INSERT, UPDATE ON `nexus_paper`.`Usuarios` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT, UPDATE ON `nexus_paper`.`Clientes` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT, UPDATE ON `nexus_paper`.`Categorias` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT, UPDATE ON `nexus_paper`.`Produtos` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT, UPDATE ON `nexus_paper`.`Fornecedores` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT, UPDATE ON `nexus_paper`.`FornecedorProduto` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT, UPDATE ON `nexus_paper`.`Promocoes` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT, UPDATE ON `nexus_paper`.`PromocaoProduto` TO 'nexus_app'@'127.0.0.1';
GRANT DELETE ON `nexus_paper`.`Clientes` TO 'nexus_app'@'127.0.0.1';
GRANT DELETE ON `nexus_paper`.`Categorias` TO 'nexus_app'@'127.0.0.1';
GRANT DELETE ON `nexus_paper`.`Fornecedores` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT ON `nexus_paper`.`Auditoria` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT ON `nexus_paper`.`Vendas` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT ON `nexus_paper`.`ItensVenda` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT ON `nexus_paper`.`Pagamentos` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT ON `nexus_paper`.`PedidosCompra` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT ON `nexus_paper`.`ItensPedidoCompra` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT ON `nexus_paper`.`RecebimentosCompra` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT ON `nexus_paper`.`ItensRecebimentoCompra` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT ON `nexus_paper`.`Estoque` TO 'nexus_app'@'127.0.0.1';
GRANT INSERT ON `nexus_paper`.`MovimentacoesEstoque` TO 'nexus_app'@'127.0.0.1';
GRANT UPDATE (status, cancelado_em, cancelado_por, motivo_cancelamento) ON `nexus_paper`.`Vendas` TO 'nexus_app'@'127.0.0.1';
GRANT UPDATE (status, estornado_em) ON `nexus_paper`.`Pagamentos` TO 'nexus_app'@'127.0.0.1';
GRANT UPDATE (status, cancelado_em, cancelado_por, motivo_cancelamento) ON `nexus_paper`.`PedidosCompra` TO 'nexus_app'@'127.0.0.1';
GRANT UPDATE (quantidade_atual) ON `nexus_paper`.`Estoque` TO 'nexus_app'@'127.0.0.1';

SHOW GRANTS FOR 'nexus_app'@'127.0.0.1';
