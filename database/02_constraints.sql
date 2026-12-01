-- Nexus Paper | MySQL 8.4 LTS | Etapa 09.02
-- Executar em instalacao nova; nao executar novamente sobre dados existentes.
-- 02: UNIQUE, CHECK, indices e as 28 FKs.
USE `nexus_paper`;
SET NAMES utf8mb4;
SET SESSION time_zone = '+00:00';

ALTER TABLE `Perfis`
    ADD CONSTRAINT `uq_perfis_01` UNIQUE (`nome`);

ALTER TABLE `Usuarios`
    ADD CONSTRAINT `uq_usuarios_01` UNIQUE (`email`),
    ADD INDEX `idx_usuarios_01` (`id_perfil`),
    ADD INDEX `idx_usuarios_02` (`nome`),
    ADD CONSTRAINT `ck_usuarios_ativo` CHECK (ativo IN (0, 1));

ALTER TABLE `Auditoria`
    ADD INDEX `idx_auditoria_01` (`data_hora`),
    ADD INDEX `idx_auditoria_02` (`id_usuario`, `data_hora`),
    ADD INDEX `idx_auditoria_03` (`entidade`, `id_registro`);

ALTER TABLE `Clientes`
    ADD CONSTRAINT `uq_clientes_01` UNIQUE (`cpf`),
    ADD INDEX `idx_clientes_01` (`nome`),
    ADD CONSTRAINT `ck_clientes_ativo` CHECK (ativo IN (0, 1));

ALTER TABLE `Categorias`
    ADD CONSTRAINT `uq_categorias_01` UNIQUE (`nome`),
    ADD CONSTRAINT `ck_categorias_ativo` CHECK (ativo IN (0, 1));

ALTER TABLE `Produtos`
    ADD CONSTRAINT `uq_produtos_01` UNIQUE (`sku`),
    ADD CONSTRAINT `uq_produtos_02` UNIQUE (`codigo_barras`),
    ADD INDEX `idx_produtos_01` (`nome`),
    ADD INDEX `idx_produtos_02` (`id_categoria`, `ativo`),
    ADD CONSTRAINT `ck_produtos_ativo` CHECK (ativo IN (0, 1)),
    ADD CONSTRAINT `ck_produtos_custo` CHECK (preco_custo >= 0),
    ADD CONSTRAINT `ck_produtos_preco` CHECK (preco_venda > 0),
    ADD CONSTRAINT `ck_produtos_minimo` CHECK (estoque_minimo >= 0),
    ADD CONSTRAINT `ck_produtos_unidade` CHECK (unidade_medida IN ('UN','CX','PCT','M','KG'));

ALTER TABLE `Fornecedores`
    ADD CONSTRAINT `uq_fornecedores_01` UNIQUE (`cnpj`),
    ADD INDEX `idx_fornecedores_01` (`razao_social`),
    ADD INDEX `idx_fornecedores_02` (`nome_fantasia`),
    ADD CONSTRAINT `ck_fornecedores_ativo` CHECK (ativo IN (0, 1));

ALTER TABLE `FornecedorProduto`
    ADD INDEX `idx_fornecedorproduto_01` (`id_produto`, `ativo`),
    ADD CONSTRAINT `ck_fornecedorproduto_ativo` CHECK (ativo IN (0, 1)),
    ADD CONSTRAINT `ck_fornecedorproduto_custo` CHECK (custo_atual IS NULL OR custo_atual >= 0);

ALTER TABLE `Vendas`
    ADD INDEX `idx_vendas_01` (`data_venda`),
    ADD INDEX `idx_vendas_02` (`status`, `data_venda`),
    ADD INDEX `idx_vendas_03` (`id_cliente`, `data_venda`),
    ADD INDEX `idx_vendas_04` (`id_usuario`, `data_venda`),
    ADD INDEX `idx_vendas_05` (`cancelado_por`),
    ADD CONSTRAINT `ck_vendas_valores` CHECK (subtotal > 0 AND desconto >= 0 AND desconto <= subtotal AND total = subtotal - desconto AND total >= 0),
    ADD CONSTRAINT `ck_vendas_status` CHECK (status IN ('FINALIZADA','CANCELADA')),
    ADD CONSTRAINT `ck_vendas_cancelamento` CHECK ((status = 'FINALIZADA' AND cancelado_em IS NULL AND motivo_cancelamento IS NULL) OR (status = 'CANCELADA' AND cancelado_em IS NOT NULL AND motivo_cancelamento IS NOT NULL AND CHAR_LENGTH(TRIM(motivo_cancelamento)) > 0 AND cancelado_em >= data_venda));

ALTER TABLE `ItensVenda`
    ADD CONSTRAINT `uq_itensvenda_01` UNIQUE (`id_venda`, `id_produto`),
    ADD CONSTRAINT `uq_itensvenda_02` UNIQUE (`id_item_venda`, `id_produto`),
    ADD INDEX `idx_itensvenda_01` (`id_produto`),
    ADD INDEX `idx_itensvenda_02` (`id_promocao`, `id_produto`),
    ADD CONSTRAINT `ck_itensvenda_valores` CHECK (quantidade > 0 AND preco_unitario > 0 AND subtotal > 0 AND subtotal = ROUND(quantidade * preco_unitario, 2) AND desconto >= 0 AND desconto <= subtotal AND total_item = subtotal - desconto);

ALTER TABLE `Pagamentos`
    ADD INDEX `idx_pagamentos_01` (`id_venda`),
    ADD INDEX `idx_pagamentos_02` (`forma_pagamento`, `data_pagamento`),
    ADD CONSTRAINT `ck_pagamentos_valor` CHECK (valor > 0),
    ADD CONSTRAINT `ck_pagamentos_forma` CHECK (forma_pagamento IN ('DINHEIRO','PIX','CARTAO_CREDITO','CARTAO_DEBITO')),
    ADD CONSTRAINT `ck_pagamentos_dinheiro` CHECK ((forma_pagamento = 'DINHEIRO' AND valor_recebido IS NOT NULL AND troco IS NOT NULL AND valor_recebido >= valor AND troco = valor_recebido - valor) OR (forma_pagamento <> 'DINHEIRO' AND valor_recebido IS NULL AND troco IS NULL)),
    ADD CONSTRAINT `ck_pagamentos_status` CHECK ((status = 'CONFIRMADO' AND estornado_em IS NULL) OR (status = 'ESTORNADO' AND estornado_em IS NOT NULL AND estornado_em >= data_pagamento));

ALTER TABLE `PedidosCompra`
    ADD INDEX `idx_pedidoscompra_01` (`status`, `data_pedido`),
    ADD INDEX `idx_pedidoscompra_02` (`id_fornecedor`, `data_pedido`),
    ADD INDEX `idx_pedidoscompra_03` (`id_usuario`),
    ADD INDEX `idx_pedidoscompra_04` (`cancelado_por`),
    ADD CONSTRAINT `ck_pedidoscompra_total` CHECK (valor_total >= 0),
    ADD CONSTRAINT `ck_pedidoscompra_status` CHECK (status IN ('ABERTO','PARCIALMENTE_RECEBIDO','RECEBIDO','CANCELADO')),
    ADD CONSTRAINT `ck_pedidoscompra_previsao` CHECK (data_previsao IS NULL OR data_previsao >= data_pedido),
    ADD CONSTRAINT `ck_pedidoscompra_cancelamento` CHECK ((status <> 'CANCELADO' AND cancelado_em IS NULL AND motivo_cancelamento IS NULL) OR (status = 'CANCELADO' AND cancelado_em IS NOT NULL AND motivo_cancelamento IS NOT NULL AND CHAR_LENGTH(TRIM(motivo_cancelamento)) > 0 AND cancelado_em >= data_pedido));

ALTER TABLE `ItensPedidoCompra`
    ADD CONSTRAINT `uq_itenspedidocompra_01` UNIQUE (`id_pedido`, `id_produto`),
    ADD CONSTRAINT `uq_itenspedidocompra_02` UNIQUE (`id_item_pedido`, `id_pedido`, `id_produto`),
    ADD INDEX `idx_itenspedidocompra_01` (`id_produto`),
    ADD CONSTRAINT `ck_itenspedidocompra_valores` CHECK (quantidade > 0 AND custo_unitario >= 0 AND subtotal = ROUND(quantidade * custo_unitario, 2));

ALTER TABLE `RecebimentosCompra`
    ADD CONSTRAINT `uq_recebimentoscompra_01` UNIQUE (`id_recebimento`, `id_pedido`),
    ADD INDEX `idx_recebimentoscompra_01` (`id_pedido`, `data_recebimento`),
    ADD INDEX `idx_recebimentoscompra_02` (`id_usuario`),
    ADD INDEX `idx_recebimentoscompra_03` (`data_recebimento`);

ALTER TABLE `ItensRecebimentoCompra`
    ADD CONSTRAINT `uq_itensrecebimentocompra_01` UNIQUE (`id_recebimento`, `id_item_pedido`),
    ADD CONSTRAINT `uq_itensrecebimentocompra_02` UNIQUE (`id_item_recebimento`, `id_produto`),
    ADD INDEX `idx_itensrecebimentocompra_01` (`id_recebimento`, `id_pedido`),
    ADD INDEX `idx_itensrecebimentocompra_02` (`id_item_pedido`, `id_pedido`, `id_produto`),
    ADD CONSTRAINT `ck_itensrecebimentocompra_quantidade` CHECK (quantidade_recebida > 0);

ALTER TABLE `Estoque`
    ADD CONSTRAINT `uq_estoque_01` UNIQUE (`id_produto`),
    ADD CONSTRAINT `ck_estoque_saldo` CHECK (quantidade_atual >= 0);

ALTER TABLE `MovimentacoesEstoque`
    ADD CONSTRAINT `uq_movimentacoesestoque_01` UNIQUE (`id_item_venda`, `tipo`),
    ADD CONSTRAINT `uq_movimentacoesestoque_02` UNIQUE (`id_item_recebimento`),
    ADD INDEX `idx_movimentacoesestoque_01` (`id_produto`, `data_movimentacao`, `id_movimentacao`),
    ADD INDEX `idx_movimentacoesestoque_02` (`data_movimentacao`),
    ADD INDEX `idx_movimentacoesestoque_03` (`id_usuario`),
    ADD INDEX `idx_movimentacoesestoque_04` (`id_item_venda`, `id_produto`),
    ADD INDEX `idx_movimentacoesestoque_05` (`id_item_recebimento`, `id_produto`),
    ADD CONSTRAINT `ck_movimentacoesestoque_tipo` CHECK (tipo IN ('ENTRADA_COMPRA','SAIDA_VENDA','ESTORNO_VENDA','AJUSTE_ENTRADA','AJUSTE_SAIDA')),
    ADD CONSTRAINT `ck_movimentacoesestoque_quantidades` CHECK (quantidade > 0 AND saldo_anterior >= 0 AND saldo_posterior >= 0),
    ADD CONSTRAINT `ck_movimentacoesestoque_saldos` CHECK ((tipo IN ('ENTRADA_COMPRA','ESTORNO_VENDA','AJUSTE_ENTRADA') AND saldo_posterior = saldo_anterior + quantidade) OR (tipo IN ('SAIDA_VENDA','AJUSTE_SAIDA') AND saldo_posterior = saldo_anterior - quantidade)),
    ADD CONSTRAINT `ck_movimentacoesestoque_justificativa` CHECK (tipo NOT IN ('AJUSTE_ENTRADA','AJUSTE_SAIDA') OR (observacao IS NOT NULL AND CHAR_LENGTH(TRIM(observacao)) > 0));

ALTER TABLE `Promocoes`
    ADD INDEX `idx_promocoes_01` (`ativo`, `data_inicio`, `data_fim`),
    ADD CONSTRAINT `ck_promocoes_ativo` CHECK (ativo IN (0, 1)),
    ADD CONSTRAINT `ck_promocoes_desconto` CHECK (tipo_desconto IN ('PERCENTUAL','FIXO') AND valor_desconto > 0 AND (tipo_desconto <> 'PERCENTUAL' OR valor_desconto <= 100)),
    ADD CONSTRAINT `ck_promocoes_periodo` CHECK (data_fim > data_inicio);

ALTER TABLE `PromocaoProduto`
    ADD INDEX `idx_promocaoproduto_01` (`id_produto`, `ativo`),
    ADD CONSTRAINT `ck_promocaoproduto_ativo` CHECK (ativo IN (0, 1));

ALTER TABLE `Usuarios` ADD CONSTRAINT `fk_usuarios_01`
    FOREIGN KEY (`id_perfil`) REFERENCES `Perfis` (`id_perfil`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `Auditoria` ADD CONSTRAINT `fk_auditoria_02`
    FOREIGN KEY (`id_usuario`) REFERENCES `Usuarios` (`id_usuario`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `Produtos` ADD CONSTRAINT `fk_produtos_03`
    FOREIGN KEY (`id_categoria`) REFERENCES `Categorias` (`id_categoria`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `FornecedorProduto` ADD CONSTRAINT `fk_fornecedorproduto_04`
    FOREIGN KEY (`id_fornecedor`) REFERENCES `Fornecedores` (`id_fornecedor`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `FornecedorProduto` ADD CONSTRAINT `fk_fornecedorproduto_05`
    FOREIGN KEY (`id_produto`) REFERENCES `Produtos` (`id_produto`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `Vendas` ADD CONSTRAINT `fk_vendas_06`
    FOREIGN KEY (`id_cliente`) REFERENCES `Clientes` (`id_cliente`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `Vendas` ADD CONSTRAINT `fk_vendas_07`
    FOREIGN KEY (`id_usuario`) REFERENCES `Usuarios` (`id_usuario`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `Vendas` ADD CONSTRAINT `fk_vendas_08`
    FOREIGN KEY (`cancelado_por`) REFERENCES `Usuarios` (`id_usuario`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `ItensVenda` ADD CONSTRAINT `fk_itensvenda_09`
    FOREIGN KEY (`id_venda`) REFERENCES `Vendas` (`id_venda`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `ItensVenda` ADD CONSTRAINT `fk_itensvenda_10`
    FOREIGN KEY (`id_produto`) REFERENCES `Produtos` (`id_produto`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `ItensVenda` ADD CONSTRAINT `fk_itensvenda_24`
    FOREIGN KEY (`id_promocao`, `id_produto`) REFERENCES `PromocaoProduto` (`id_promocao`, `id_produto`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `Pagamentos` ADD CONSTRAINT `fk_pagamentos_11`
    FOREIGN KEY (`id_venda`) REFERENCES `Vendas` (`id_venda`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `PedidosCompra` ADD CONSTRAINT `fk_pedidoscompra_12`
    FOREIGN KEY (`id_fornecedor`) REFERENCES `Fornecedores` (`id_fornecedor`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `PedidosCompra` ADD CONSTRAINT `fk_pedidoscompra_13`
    FOREIGN KEY (`id_usuario`) REFERENCES `Usuarios` (`id_usuario`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `PedidosCompra` ADD CONSTRAINT `fk_pedidoscompra_14`
    FOREIGN KEY (`cancelado_por`) REFERENCES `Usuarios` (`id_usuario`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `ItensPedidoCompra` ADD CONSTRAINT `fk_itenspedidocompra_15`
    FOREIGN KEY (`id_pedido`) REFERENCES `PedidosCompra` (`id_pedido`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `ItensPedidoCompra` ADD CONSTRAINT `fk_itenspedidocompra_16`
    FOREIGN KEY (`id_produto`) REFERENCES `Produtos` (`id_produto`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `RecebimentosCompra` ADD CONSTRAINT `fk_recebimentoscompra_17`
    FOREIGN KEY (`id_pedido`) REFERENCES `PedidosCompra` (`id_pedido`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `RecebimentosCompra` ADD CONSTRAINT `fk_recebimentoscompra_18`
    FOREIGN KEY (`id_usuario`) REFERENCES `Usuarios` (`id_usuario`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `Estoque` ADD CONSTRAINT `fk_estoque_19`
    FOREIGN KEY (`id_produto`) REFERENCES `Produtos` (`id_produto`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `MovimentacoesEstoque` ADD CONSTRAINT `fk_movimentacoesestoque_20`
    FOREIGN KEY (`id_produto`) REFERENCES `Produtos` (`id_produto`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `MovimentacoesEstoque` ADD CONSTRAINT `fk_movimentacoesestoque_21`
    FOREIGN KEY (`id_usuario`) REFERENCES `Usuarios` (`id_usuario`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `MovimentacoesEstoque` ADD CONSTRAINT `fk_movimentacoesestoque_27`
    FOREIGN KEY (`id_item_venda`, `id_produto`) REFERENCES `ItensVenda` (`id_item_venda`, `id_produto`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `MovimentacoesEstoque` ADD CONSTRAINT `fk_movimentacoesestoque_28`
    FOREIGN KEY (`id_item_recebimento`, `id_produto`) REFERENCES `ItensRecebimentoCompra` (`id_item_recebimento`, `id_produto`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `PromocaoProduto` ADD CONSTRAINT `fk_promocaoproduto_22`
    FOREIGN KEY (`id_promocao`) REFERENCES `Promocoes` (`id_promocao`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `PromocaoProduto` ADD CONSTRAINT `fk_promocaoproduto_23`
    FOREIGN KEY (`id_produto`) REFERENCES `Produtos` (`id_produto`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `ItensRecebimentoCompra` ADD CONSTRAINT `fk_itensrecebimentocompra_25`
    FOREIGN KEY (`id_recebimento`, `id_pedido`) REFERENCES `RecebimentosCompra` (`id_recebimento`, `id_pedido`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
ALTER TABLE `ItensRecebimentoCompra` ADD CONSTRAINT `fk_itensrecebimentocompra_26`
    FOREIGN KEY (`id_item_pedido`, `id_pedido`, `id_produto`) REFERENCES `ItensPedidoCompra` (`id_item_pedido`, `id_pedido`, `id_produto`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;
