-- Nexus Paper | MySQL 8.4 LTS | Etapa 09.02
-- Executar em instalacao nova; nao executar novamente sobre dados existentes.
-- 01: DDL, 19 tabelas e PKs. Nao apaga bancos existentes.
CREATE DATABASE `nexus_paper` CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE `nexus_paper`;
SET NAMES utf8mb4;
SET SESSION time_zone = '+00:00';

CREATE TABLE `Perfis` (
    `id_perfil` INT NOT NULL AUTO_INCREMENT,
    `nome` VARCHAR(50) NOT NULL,
    `descricao` VARCHAR(255) DEFAULT NULL,
    PRIMARY KEY (`id_perfil`)
) ENGINE=InnoDB;

CREATE TABLE `Usuarios` (
    `id_usuario` INT NOT NULL AUTO_INCREMENT,
    `id_perfil` INT NOT NULL,
    `nome` VARCHAR(150) NOT NULL,
    `email` VARCHAR(254) NOT NULL,
    `senha_hash` VARCHAR(255) COLLATE utf8mb4_0900_as_cs NOT NULL,
    `ativo` BOOLEAN NOT NULL DEFAULT 1,
    `criado_em` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `atualizado_em` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (`id_usuario`)
) ENGINE=InnoDB;

CREATE TABLE `Auditoria` (
    `id_auditoria` INT NOT NULL AUTO_INCREMENT,
    `id_usuario` INT NOT NULL,
    `acao` VARCHAR(50) NOT NULL,
    `entidade` VARCHAR(80) NOT NULL,
    `id_registro` VARCHAR(100) DEFAULT NULL,
    `descricao` TEXT NOT NULL,
    `data_hora` DATETIME NOT NULL,
    PRIMARY KEY (`id_auditoria`)
) ENGINE=InnoDB;

CREATE TABLE `Clientes` (
    `id_cliente` INT NOT NULL AUTO_INCREMENT,
    `nome` VARCHAR(150) NOT NULL,
    `cpf` CHAR(11) DEFAULT NULL,
    `telefone` VARCHAR(20) DEFAULT NULL,
    `email` VARCHAR(254) DEFAULT NULL,
    `endereco` VARCHAR(300) DEFAULT NULL,
    `ativo` BOOLEAN NOT NULL DEFAULT 1,
    `criado_em` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `atualizado_em` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (`id_cliente`)
) ENGINE=InnoDB;

CREATE TABLE `Categorias` (
    `id_categoria` INT NOT NULL AUTO_INCREMENT,
    `nome` VARCHAR(100) NOT NULL,
    `descricao` VARCHAR(255) DEFAULT NULL,
    `ativo` BOOLEAN NOT NULL DEFAULT 1,
    PRIMARY KEY (`id_categoria`)
) ENGINE=InnoDB;

CREATE TABLE `Produtos` (
    `id_produto` INT NOT NULL AUTO_INCREMENT,
    `id_categoria` INT NOT NULL,
    `nome` VARCHAR(150) NOT NULL,
    `descricao` VARCHAR(500) DEFAULT NULL,
    `codigo_barras` VARCHAR(40) DEFAULT NULL,
    `sku` VARCHAR(50) NOT NULL,
    `unidade_medida` VARCHAR(5) COLLATE utf8mb4_0900_as_cs NOT NULL DEFAULT 'UN',
    `preco_custo` DECIMAL(12,2) NOT NULL DEFAULT 0,
    `preco_venda` DECIMAL(12,2) NOT NULL,
    `estoque_minimo` DECIMAL(12,3) NOT NULL DEFAULT 0,
    `ativo` BOOLEAN NOT NULL DEFAULT 1,
    `criado_em` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `atualizado_em` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (`id_produto`)
) ENGINE=InnoDB;

CREATE TABLE `Fornecedores` (
    `id_fornecedor` INT NOT NULL AUTO_INCREMENT,
    `razao_social` VARCHAR(200) NOT NULL,
    `nome_fantasia` VARCHAR(150) DEFAULT NULL,
    `cnpj` CHAR(14) NOT NULL,
    `telefone` VARCHAR(20) DEFAULT NULL,
    `email` VARCHAR(254) DEFAULT NULL,
    `endereco` VARCHAR(300) DEFAULT NULL,
    `ativo` BOOLEAN NOT NULL DEFAULT 1,
    `criado_em` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `atualizado_em` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (`id_fornecedor`)
) ENGINE=InnoDB;

CREATE TABLE `FornecedorProduto` (
    `id_fornecedor` INT NOT NULL,
    `id_produto` INT NOT NULL,
    `codigo_fornecedor` VARCHAR(80) DEFAULT NULL,
    `custo_atual` DECIMAL(12,2) DEFAULT NULL,
    `ativo` BOOLEAN NOT NULL DEFAULT 1,
    PRIMARY KEY (`id_fornecedor`, `id_produto`)
) ENGINE=InnoDB;

CREATE TABLE `Vendas` (
    `id_venda` INT NOT NULL AUTO_INCREMENT,
    `id_cliente` INT DEFAULT NULL,
    `id_usuario` INT NOT NULL,
    `data_venda` DATETIME NOT NULL,
    `subtotal` DECIMAL(12,2) NOT NULL,
    `desconto` DECIMAL(12,2) NOT NULL DEFAULT 0,
    `total` DECIMAL(12,2) NOT NULL,
    `status` VARCHAR(20) COLLATE utf8mb4_0900_as_cs NOT NULL,
    `cancelado_em` DATETIME DEFAULT NULL,
    `cancelado_por` INT DEFAULT NULL,
    `motivo_cancelamento` VARCHAR(500) DEFAULT NULL,
    PRIMARY KEY (`id_venda`)
) ENGINE=InnoDB;

CREATE TABLE `ItensVenda` (
    `id_item_venda` INT NOT NULL AUTO_INCREMENT,
    `id_venda` INT NOT NULL,
    `id_produto` INT NOT NULL,
    `id_promocao` INT DEFAULT NULL,
    `quantidade` DECIMAL(12,3) NOT NULL,
    `preco_unitario` DECIMAL(12,2) NOT NULL,
    `subtotal` DECIMAL(12,2) NOT NULL,
    `desconto` DECIMAL(12,2) NOT NULL DEFAULT 0,
    `total_item` DECIMAL(12,2) NOT NULL,
    PRIMARY KEY (`id_item_venda`)
) ENGINE=InnoDB;

CREATE TABLE `Pagamentos` (
    `id_pagamento` INT NOT NULL AUTO_INCREMENT,
    `id_venda` INT NOT NULL,
    `forma_pagamento` VARCHAR(24) COLLATE utf8mb4_0900_as_cs NOT NULL,
    `valor` DECIMAL(12,2) NOT NULL,
    `valor_recebido` DECIMAL(12,2) DEFAULT NULL,
    `troco` DECIMAL(12,2) DEFAULT NULL,
    `data_pagamento` DATETIME NOT NULL,
    `status` VARCHAR(20) COLLATE utf8mb4_0900_as_cs NOT NULL,
    `estornado_em` DATETIME DEFAULT NULL,
    PRIMARY KEY (`id_pagamento`)
) ENGINE=InnoDB;

CREATE TABLE `PedidosCompra` (
    `id_pedido` INT NOT NULL AUTO_INCREMENT,
    `id_fornecedor` INT NOT NULL,
    `id_usuario` INT NOT NULL,
    `data_pedido` DATETIME NOT NULL,
    `data_previsao` DATETIME DEFAULT NULL,
    `status` VARCHAR(24) COLLATE utf8mb4_0900_as_cs NOT NULL DEFAULT 'ABERTO',
    `valor_total` DECIMAL(12,2) NOT NULL,
    `observacao` VARCHAR(500) DEFAULT NULL,
    `cancelado_em` DATETIME DEFAULT NULL,
    `cancelado_por` INT DEFAULT NULL,
    `motivo_cancelamento` VARCHAR(500) DEFAULT NULL,
    PRIMARY KEY (`id_pedido`)
) ENGINE=InnoDB;

CREATE TABLE `ItensPedidoCompra` (
    `id_item_pedido` INT NOT NULL AUTO_INCREMENT,
    `id_pedido` INT NOT NULL,
    `id_produto` INT NOT NULL,
    `quantidade` DECIMAL(12,3) NOT NULL,
    `custo_unitario` DECIMAL(12,2) NOT NULL,
    `subtotal` DECIMAL(12,2) NOT NULL,
    PRIMARY KEY (`id_item_pedido`)
) ENGINE=InnoDB;

CREATE TABLE `RecebimentosCompra` (
    `id_recebimento` INT NOT NULL AUTO_INCREMENT,
    `id_pedido` INT NOT NULL,
    `id_usuario` INT NOT NULL,
    `data_recebimento` DATETIME NOT NULL,
    `documento_referencia` VARCHAR(80) DEFAULT NULL,
    `observacao` VARCHAR(500) DEFAULT NULL,
    PRIMARY KEY (`id_recebimento`)
) ENGINE=InnoDB;

CREATE TABLE `ItensRecebimentoCompra` (
    `id_item_recebimento` INT NOT NULL AUTO_INCREMENT,
    `id_recebimento` INT NOT NULL,
    `id_item_pedido` INT NOT NULL,
    `id_pedido` INT NOT NULL,
    `id_produto` INT NOT NULL,
    `quantidade_recebida` DECIMAL(12,3) NOT NULL,
    PRIMARY KEY (`id_item_recebimento`)
) ENGINE=InnoDB;

CREATE TABLE `Estoque` (
    `id_estoque` INT NOT NULL AUTO_INCREMENT,
    `id_produto` INT NOT NULL,
    `quantidade_atual` DECIMAL(12,3) NOT NULL DEFAULT 0,
    `atualizado_em` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (`id_estoque`)
) ENGINE=InnoDB;

CREATE TABLE `MovimentacoesEstoque` (
    `id_movimentacao` INT NOT NULL AUTO_INCREMENT,
    `id_produto` INT NOT NULL,
    `id_usuario` INT NOT NULL,
    `id_item_venda` INT DEFAULT NULL,
    `id_item_recebimento` INT DEFAULT NULL,
    `tipo` VARCHAR(24) COLLATE utf8mb4_0900_as_cs NOT NULL,
    `quantidade` DECIMAL(12,3) NOT NULL,
    `saldo_anterior` DECIMAL(12,3) NOT NULL,
    `saldo_posterior` DECIMAL(12,3) NOT NULL,
    `data_movimentacao` DATETIME NOT NULL,
    `observacao` VARCHAR(500) DEFAULT NULL,
    PRIMARY KEY (`id_movimentacao`)
) ENGINE=InnoDB;

CREATE TABLE `Promocoes` (
    `id_promocao` INT NOT NULL AUTO_INCREMENT,
    `nome` VARCHAR(150) NOT NULL,
    `descricao` VARCHAR(500) DEFAULT NULL,
    `tipo_desconto` VARCHAR(15) COLLATE utf8mb4_0900_as_cs NOT NULL,
    `valor_desconto` DECIMAL(12,2) NOT NULL,
    `data_inicio` DATETIME NOT NULL,
    `data_fim` DATETIME NOT NULL,
    `ativo` BOOLEAN NOT NULL DEFAULT 1,
    PRIMARY KEY (`id_promocao`)
) ENGINE=InnoDB;

CREATE TABLE `PromocaoProduto` (
    `id_promocao` INT NOT NULL,
    `id_produto` INT NOT NULL,
    `ativo` BOOLEAN NOT NULL DEFAULT 1,
    PRIMARY KEY (`id_promocao`, `id_produto`)
) ENGINE=InnoDB;

