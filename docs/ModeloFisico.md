# Modelo físico — revisão v1.1

Derivado dos scripts 01_schema.sql e 02_constraints.sql incluídos nesta solução. MySQL 8.4, InnoDB, utf8mb4, utf8mb4_0900_ai_ci, UTC. PK = primária; FK = estrangeira. As 28 FKs usam ON DELETE RESTRICT / ON UPDATE RESTRICT.

## Dicionário de dados

### Perfis

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_perfil` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `nome` | `VARCHAR(50) NOT NULL` | — |
| `descricao` | `VARCHAR(255) DEFAULT NULL` | — |

PK: id_perfil.

- `ADD CONSTRAINT `uq_perfis_01` UNIQUE (`nome`)`

### Usuarios

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_usuario` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_perfil` | `INT NOT NULL` | FK |
| `nome` | `VARCHAR(150) NOT NULL` | — |
| `email` | `VARCHAR(254) NOT NULL` | — |
| `senha_hash` | `VARCHAR(255) COLLATE utf8mb4_0900_as_cs NOT NULL` | — |
| `ativo` | `BOOLEAN NOT NULL DEFAULT 1` | — |
| `criado_em` | `DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP` | — |
| `atualizado_em` | `DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP` | — |

PK: id_usuario.

- `ADD CONSTRAINT `uq_usuarios_01` UNIQUE (`email`)`
- `ADD INDEX `idx_usuarios_01` (`id_perfil`)`
- `ADD INDEX `idx_usuarios_02` (`nome`)`
- `ADD CONSTRAINT `ck_usuarios_ativo` CHECK (ativo IN (0, 1))`

### Auditoria

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_auditoria` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_usuario` | `INT NOT NULL` | FK |
| `acao` | `VARCHAR(50) NOT NULL` | — |
| `entidade` | `VARCHAR(80) NOT NULL` | — |
| `id_registro` | `VARCHAR(100) DEFAULT NULL` | — |
| `descricao` | `TEXT NOT NULL` | — |
| `data_hora` | `DATETIME NOT NULL` | — |

PK: id_auditoria.

- `ADD INDEX `idx_auditoria_01` (`data_hora`)`
- `ADD INDEX `idx_auditoria_02` (`id_usuario`, `data_hora`)`
- `ADD INDEX `idx_auditoria_03` (`entidade`, `id_registro`)`

### Clientes

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_cliente` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `nome` | `VARCHAR(150) NOT NULL` | — |
| `cpf` | `CHAR(11) DEFAULT NULL` | — |
| `telefone` | `VARCHAR(20) DEFAULT NULL` | — |
| `email` | `VARCHAR(254) DEFAULT NULL` | — |
| `endereco` | `VARCHAR(300) DEFAULT NULL` | — |
| `ativo` | `BOOLEAN NOT NULL DEFAULT 1` | — |
| `criado_em` | `DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP` | — |
| `atualizado_em` | `DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP` | — |

PK: id_cliente.

- `ADD CONSTRAINT `uq_clientes_01` UNIQUE (`cpf`)`
- `ADD INDEX `idx_clientes_01` (`nome`)`
- `ADD CONSTRAINT `ck_clientes_ativo` CHECK (ativo IN (0, 1))`

### Categorias

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_categoria` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `nome` | `VARCHAR(100) NOT NULL` | — |
| `descricao` | `VARCHAR(255) DEFAULT NULL` | — |
| `ativo` | `BOOLEAN NOT NULL DEFAULT 1` | — |

PK: id_categoria.

- `ADD CONSTRAINT `uq_categorias_01` UNIQUE (`nome`)`
- `ADD CONSTRAINT `ck_categorias_ativo` CHECK (ativo IN (0, 1))`

### Produtos

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_produto` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_categoria` | `INT NOT NULL` | FK |
| `nome` | `VARCHAR(150) NOT NULL` | — |
| `descricao` | `VARCHAR(500) DEFAULT NULL` | — |
| `codigo_barras` | `VARCHAR(40) DEFAULT NULL` | — |
| `sku` | `VARCHAR(50) NOT NULL` | — |
| `unidade_medida` | `VARCHAR(5) COLLATE utf8mb4_0900_as_cs NOT NULL DEFAULT 'UN'` | — |
| `preco_custo` | `DECIMAL(12,2) NOT NULL DEFAULT 0` | — |
| `preco_venda` | `DECIMAL(12,2) NOT NULL` | — |
| `estoque_minimo` | `DECIMAL(12,3) NOT NULL DEFAULT 0` | — |
| `ativo` | `BOOLEAN NOT NULL DEFAULT 1` | — |
| `criado_em` | `DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP` | — |
| `atualizado_em` | `DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP` | — |

PK: id_produto.

- `ADD CONSTRAINT `uq_produtos_01` UNIQUE (`sku`)`
- `ADD CONSTRAINT `uq_produtos_02` UNIQUE (`codigo_barras`)`
- `ADD INDEX `idx_produtos_01` (`nome`)`
- `ADD INDEX `idx_produtos_02` (`id_categoria`, `ativo`)`
- `ADD CONSTRAINT `ck_produtos_ativo` CHECK (ativo IN (0, 1))`
- `ADD CONSTRAINT `ck_produtos_custo` CHECK (preco_custo >= 0)`
- `ADD CONSTRAINT `ck_produtos_preco` CHECK (preco_venda > 0)`
- `ADD CONSTRAINT `ck_produtos_minimo` CHECK (estoque_minimo >= 0)`
- `ADD CONSTRAINT `ck_produtos_unidade` CHECK (unidade_medida IN ('UN','CX','PCT','M','KG'))`

### Fornecedores

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_fornecedor` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `razao_social` | `VARCHAR(200) NOT NULL` | — |
| `nome_fantasia` | `VARCHAR(150) DEFAULT NULL` | — |
| `cnpj` | `CHAR(14) NOT NULL` | — |
| `telefone` | `VARCHAR(20) DEFAULT NULL` | — |
| `email` | `VARCHAR(254) DEFAULT NULL` | — |
| `endereco` | `VARCHAR(300) DEFAULT NULL` | — |
| `ativo` | `BOOLEAN NOT NULL DEFAULT 1` | — |
| `criado_em` | `DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP` | — |
| `atualizado_em` | `DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP` | — |

PK: id_fornecedor.

- `ADD CONSTRAINT `uq_fornecedores_01` UNIQUE (`cnpj`)`
- `ADD INDEX `idx_fornecedores_01` (`razao_social`)`
- `ADD INDEX `idx_fornecedores_02` (`nome_fantasia`)`
- `ADD CONSTRAINT `ck_fornecedores_ativo` CHECK (ativo IN (0, 1))`

### FornecedorProduto

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_fornecedor` | `INT NOT NULL` | PK / FK |
| `id_produto` | `INT NOT NULL` | PK / FK |
| `codigo_fornecedor` | `VARCHAR(80) DEFAULT NULL` | — |
| `custo_atual` | `DECIMAL(12,2) DEFAULT NULL` | — |
| `ativo` | `BOOLEAN NOT NULL DEFAULT 1` | — |

PK: id_fornecedor, id_produto.

- `ADD INDEX `idx_fornecedorproduto_01` (`id_produto`, `ativo`)`
- `ADD CONSTRAINT `ck_fornecedorproduto_ativo` CHECK (ativo IN (0, 1))`
- `ADD CONSTRAINT `ck_fornecedorproduto_custo` CHECK (custo_atual IS NULL OR custo_atual >= 0)`

### Vendas

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_venda` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_cliente` | `INT DEFAULT NULL` | FK |
| `id_usuario` | `INT NOT NULL` | FK |
| `data_venda` | `DATETIME NOT NULL` | — |
| `subtotal` | `DECIMAL(12,2) NOT NULL` | — |
| `desconto` | `DECIMAL(12,2) NOT NULL DEFAULT 0` | — |
| `total` | `DECIMAL(12,2) NOT NULL` | — |
| `status` | `VARCHAR(20) COLLATE utf8mb4_0900_as_cs NOT NULL` | — |
| `cancelado_em` | `DATETIME DEFAULT NULL` | — |
| `cancelado_por` | `INT DEFAULT NULL` | FK |
| `motivo_cancelamento` | `VARCHAR(500) DEFAULT NULL` | — |

PK: id_venda.

- `ADD INDEX `idx_vendas_01` (`data_venda`)`
- `ADD INDEX `idx_vendas_02` (`status`, `data_venda`)`
- `ADD INDEX `idx_vendas_03` (`id_cliente`, `data_venda`)`
- `ADD INDEX `idx_vendas_04` (`id_usuario`, `data_venda`)`
- `ADD INDEX `idx_vendas_05` (`cancelado_por`)`
- `ADD CONSTRAINT `ck_vendas_valores` CHECK (subtotal > 0 AND desconto >= 0 AND desconto <= subtotal AND total = subtotal - desconto AND total >= 0)`
- `ADD CONSTRAINT `ck_vendas_status` CHECK (status IN ('FINALIZADA','CANCELADA'))`
- `ADD CONSTRAINT `ck_vendas_cancelamento` CHECK ((status = 'FINALIZADA' AND cancelado_em IS NULL AND motivo_cancelamento IS NULL) OR (status = 'CANCELADA' AND cancelado_em IS NOT NULL AND motivo_cancelamento IS NOT NULL AND CHAR_LENGTH(TRIM(motivo_cancelamento)) > 0 AND cancelado_em >= data_venda))`

### ItensVenda

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_item_venda` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_venda` | `INT NOT NULL` | FK |
| `id_produto` | `INT NOT NULL` | FK |
| `id_promocao` | `INT DEFAULT NULL` | FK |
| `quantidade` | `DECIMAL(12,3) NOT NULL` | — |
| `preco_unitario` | `DECIMAL(12,2) NOT NULL` | — |
| `subtotal` | `DECIMAL(12,2) NOT NULL` | — |
| `desconto` | `DECIMAL(12,2) NOT NULL DEFAULT 0` | — |
| `total_item` | `DECIMAL(12,2) NOT NULL` | — |

PK: id_item_venda.

- `ADD CONSTRAINT `uq_itensvenda_01` UNIQUE (`id_venda`, `id_produto`)`
- `ADD CONSTRAINT `uq_itensvenda_02` UNIQUE (`id_item_venda`, `id_produto`)`
- `ADD INDEX `idx_itensvenda_01` (`id_produto`)`
- `ADD INDEX `idx_itensvenda_02` (`id_promocao`, `id_produto`)`
- `ADD CONSTRAINT `ck_itensvenda_valores` CHECK (quantidade > 0 AND preco_unitario > 0 AND subtotal > 0 AND subtotal = ROUND(quantidade * preco_unitario, 2) AND desconto >= 0 AND desconto <= subtotal AND total_item = subtotal - desconto)`

### Pagamentos

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_pagamento` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_venda` | `INT NOT NULL` | FK |
| `forma_pagamento` | `VARCHAR(24) COLLATE utf8mb4_0900_as_cs NOT NULL` | — |
| `valor` | `DECIMAL(12,2) NOT NULL` | — |
| `valor_recebido` | `DECIMAL(12,2) DEFAULT NULL` | — |
| `troco` | `DECIMAL(12,2) DEFAULT NULL` | — |
| `data_pagamento` | `DATETIME NOT NULL` | — |
| `status` | `VARCHAR(20) COLLATE utf8mb4_0900_as_cs NOT NULL` | — |
| `estornado_em` | `DATETIME DEFAULT NULL` | — |

PK: id_pagamento.

- `ADD INDEX `idx_pagamentos_01` (`id_venda`)`
- `ADD INDEX `idx_pagamentos_02` (`forma_pagamento`, `data_pagamento`)`
- `ADD CONSTRAINT `ck_pagamentos_valor` CHECK (valor > 0)`
- `ADD CONSTRAINT `ck_pagamentos_forma` CHECK (forma_pagamento IN ('DINHEIRO','PIX','CARTAO_CREDITO','CARTAO_DEBITO'))`
- `ADD CONSTRAINT `ck_pagamentos_dinheiro` CHECK ((forma_pagamento = 'DINHEIRO' AND valor_recebido IS NOT NULL AND troco IS NOT NULL AND valor_recebido >= valor AND troco = valor_recebido - valor) OR (forma_pagamento <> 'DINHEIRO' AND valor_recebido IS NULL AND troco IS NULL))`
- `ADD CONSTRAINT `ck_pagamentos_status` CHECK ((status = 'CONFIRMADO' AND estornado_em IS NULL) OR (status = 'ESTORNADO' AND estornado_em IS NOT NULL AND estornado_em >= data_pagamento))`

### PedidosCompra

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_pedido` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_fornecedor` | `INT NOT NULL` | FK |
| `id_usuario` | `INT NOT NULL` | FK |
| `data_pedido` | `DATETIME NOT NULL` | — |
| `data_previsao` | `DATETIME DEFAULT NULL` | — |
| `status` | `VARCHAR(24) COLLATE utf8mb4_0900_as_cs NOT NULL DEFAULT 'ABERTO'` | — |
| `valor_total` | `DECIMAL(12,2) NOT NULL` | — |
| `observacao` | `VARCHAR(500) DEFAULT NULL` | — |
| `cancelado_em` | `DATETIME DEFAULT NULL` | — |
| `cancelado_por` | `INT DEFAULT NULL` | FK |
| `motivo_cancelamento` | `VARCHAR(500) DEFAULT NULL` | — |

PK: id_pedido.

- `ADD INDEX `idx_pedidoscompra_01` (`status`, `data_pedido`)`
- `ADD INDEX `idx_pedidoscompra_02` (`id_fornecedor`, `data_pedido`)`
- `ADD INDEX `idx_pedidoscompra_03` (`id_usuario`)`
- `ADD INDEX `idx_pedidoscompra_04` (`cancelado_por`)`
- `ADD CONSTRAINT `ck_pedidoscompra_total` CHECK (valor_total >= 0)`
- `ADD CONSTRAINT `ck_pedidoscompra_status` CHECK (status IN ('ABERTO','PARCIALMENTE_RECEBIDO','RECEBIDO','CANCELADO'))`
- `ADD CONSTRAINT `ck_pedidoscompra_previsao` CHECK (data_previsao IS NULL OR data_previsao >= data_pedido)`
- `ADD CONSTRAINT `ck_pedidoscompra_cancelamento` CHECK ((status <> 'CANCELADO' AND cancelado_em IS NULL AND motivo_cancelamento IS NULL) OR (status = 'CANCELADO' AND cancelado_em IS NOT NULL AND motivo_cancelamento IS NOT NULL AND CHAR_LENGTH(TRIM(motivo_cancelamento)) > 0 AND cancelado_em >= data_pedido))`

### ItensPedidoCompra

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_item_pedido` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_pedido` | `INT NOT NULL` | FK |
| `id_produto` | `INT NOT NULL` | FK |
| `quantidade` | `DECIMAL(12,3) NOT NULL` | — |
| `custo_unitario` | `DECIMAL(12,2) NOT NULL` | — |
| `subtotal` | `DECIMAL(12,2) NOT NULL` | — |

PK: id_item_pedido.

- `ADD CONSTRAINT `uq_itenspedidocompra_01` UNIQUE (`id_pedido`, `id_produto`)`
- `ADD CONSTRAINT `uq_itenspedidocompra_02` UNIQUE (`id_item_pedido`, `id_pedido`, `id_produto`)`
- `ADD INDEX `idx_itenspedidocompra_01` (`id_produto`)`
- `ADD CONSTRAINT `ck_itenspedidocompra_valores` CHECK (quantidade > 0 AND custo_unitario >= 0 AND subtotal = ROUND(quantidade * custo_unitario, 2))`

### RecebimentosCompra

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_recebimento` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_pedido` | `INT NOT NULL` | FK |
| `id_usuario` | `INT NOT NULL` | FK |
| `data_recebimento` | `DATETIME NOT NULL` | — |
| `documento_referencia` | `VARCHAR(80) DEFAULT NULL` | — |
| `observacao` | `VARCHAR(500) DEFAULT NULL` | — |

PK: id_recebimento.

- `ADD CONSTRAINT `uq_recebimentoscompra_01` UNIQUE (`id_recebimento`, `id_pedido`)`
- `ADD INDEX `idx_recebimentoscompra_01` (`id_pedido`, `data_recebimento`)`
- `ADD INDEX `idx_recebimentoscompra_02` (`id_usuario`)`
- `ADD INDEX `idx_recebimentoscompra_03` (`data_recebimento`)`

### ItensRecebimentoCompra

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_item_recebimento` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_recebimento` | `INT NOT NULL` | FK |
| `id_item_pedido` | `INT NOT NULL` | FK |
| `id_pedido` | `INT NOT NULL` | FK |
| `id_produto` | `INT NOT NULL` | FK |
| `quantidade_recebida` | `DECIMAL(12,3) NOT NULL` | — |

PK: id_item_recebimento.

- `ADD CONSTRAINT `uq_itensrecebimentocompra_01` UNIQUE (`id_recebimento`, `id_item_pedido`)`
- `ADD CONSTRAINT `uq_itensrecebimentocompra_02` UNIQUE (`id_item_recebimento`, `id_produto`)`
- `ADD INDEX `idx_itensrecebimentocompra_01` (`id_recebimento`, `id_pedido`)`
- `ADD INDEX `idx_itensrecebimentocompra_02` (`id_item_pedido`, `id_pedido`, `id_produto`)`
- `ADD CONSTRAINT `ck_itensrecebimentocompra_quantidade` CHECK (quantidade_recebida > 0)`

### Estoque

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_estoque` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_produto` | `INT NOT NULL` | FK |
| `quantidade_atual` | `DECIMAL(12,3) NOT NULL DEFAULT 0` | — |
| `atualizado_em` | `DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP` | — |

PK: id_estoque.

- `ADD CONSTRAINT `uq_estoque_01` UNIQUE (`id_produto`)`
- `ADD CONSTRAINT `ck_estoque_saldo` CHECK (quantidade_atual >= 0)`

### MovimentacoesEstoque

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_movimentacao` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `id_produto` | `INT NOT NULL` | FK |
| `id_usuario` | `INT NOT NULL` | FK |
| `id_item_venda` | `INT DEFAULT NULL` | FK |
| `id_item_recebimento` | `INT DEFAULT NULL` | FK |
| `tipo` | `VARCHAR(24) COLLATE utf8mb4_0900_as_cs NOT NULL` | — |
| `quantidade` | `DECIMAL(12,3) NOT NULL` | — |
| `saldo_anterior` | `DECIMAL(12,3) NOT NULL` | — |
| `saldo_posterior` | `DECIMAL(12,3) NOT NULL` | — |
| `data_movimentacao` | `DATETIME NOT NULL` | — |
| `observacao` | `VARCHAR(500) DEFAULT NULL` | — |

PK: id_movimentacao.

- `ADD CONSTRAINT `uq_movimentacoesestoque_01` UNIQUE (`id_item_venda`, `tipo`)`
- `ADD CONSTRAINT `uq_movimentacoesestoque_02` UNIQUE (`id_item_recebimento`)`
- `ADD INDEX `idx_movimentacoesestoque_01` (`id_produto`, `data_movimentacao`, `id_movimentacao`)`
- `ADD INDEX `idx_movimentacoesestoque_02` (`data_movimentacao`)`
- `ADD INDEX `idx_movimentacoesestoque_03` (`id_usuario`)`
- `ADD INDEX `idx_movimentacoesestoque_04` (`id_item_venda`, `id_produto`)`
- `ADD INDEX `idx_movimentacoesestoque_05` (`id_item_recebimento`, `id_produto`)`
- `ADD CONSTRAINT `ck_movimentacoesestoque_tipo` CHECK (tipo IN ('ENTRADA_COMPRA','SAIDA_VENDA','ESTORNO_VENDA','AJUSTE_ENTRADA','AJUSTE_SAIDA'))`
- `ADD CONSTRAINT `ck_movimentacoesestoque_quantidades` CHECK (quantidade > 0 AND saldo_anterior >= 0 AND saldo_posterior >= 0)`
- `ADD CONSTRAINT `ck_movimentacoesestoque_saldos` CHECK ((tipo IN ('ENTRADA_COMPRA','ESTORNO_VENDA','AJUSTE_ENTRADA') AND saldo_posterior = saldo_anterior + quantidade) OR (tipo IN ('SAIDA_VENDA','AJUSTE_SAIDA') AND saldo_posterior = saldo_anterior - quantidade))`
- `ADD CONSTRAINT `ck_movimentacoesestoque_justificativa` CHECK (tipo NOT IN ('AJUSTE_ENTRADA','AJUSTE_SAIDA') OR (observacao IS NOT NULL AND CHAR_LENGTH(TRIM(observacao)) > 0))`

### Promocoes

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_promocao` | `INT NOT NULL AUTO_INCREMENT` | PK |
| `nome` | `VARCHAR(150) NOT NULL` | — |
| `descricao` | `VARCHAR(500) DEFAULT NULL` | — |
| `tipo_desconto` | `VARCHAR(15) COLLATE utf8mb4_0900_as_cs NOT NULL` | — |
| `valor_desconto` | `DECIMAL(12,2) NOT NULL` | — |
| `data_inicio` | `DATETIME NOT NULL` | — |
| `data_fim` | `DATETIME NOT NULL` | — |
| `ativo` | `BOOLEAN NOT NULL DEFAULT 1` | — |

PK: id_promocao.

- `ADD INDEX `idx_promocoes_01` (`ativo`, `data_inicio`, `data_fim`)`
- `ADD CONSTRAINT `ck_promocoes_ativo` CHECK (ativo IN (0, 1))`
- `ADD CONSTRAINT `ck_promocoes_desconto` CHECK (tipo_desconto IN ('PERCENTUAL','FIXO') AND valor_desconto > 0 AND (tipo_desconto <> 'PERCENTUAL' OR valor_desconto <= 100))`
- `ADD CONSTRAINT `ck_promocoes_periodo` CHECK (data_fim > data_inicio)`

### PromocaoProduto

| Atributo | Definição MySQL | Chave |
|---|---|---|
| `id_promocao` | `INT NOT NULL` | PK / FK |
| `id_produto` | `INT NOT NULL` | PK / FK |
| `ativo` | `BOOLEAN NOT NULL DEFAULT 1` | — |

PK: id_promocao, id_produto.

- `ADD INDEX `idx_promocaoproduto_01` (`id_produto`, `ativo`)`
- `ADD CONSTRAINT `ck_promocaoproduto_ativo` CHECK (ativo IN (0, 1))`

## Chaves estrangeiras (28)

| Origem | Colunas | Destino | Colunas referenciadas |
|---|---|---|---|
| Usuarios | id_perfil | Perfis | id_perfil |
| Auditoria | id_usuario | Usuarios | id_usuario |
| Produtos | id_categoria | Categorias | id_categoria |
| FornecedorProduto | id_fornecedor | Fornecedores | id_fornecedor |
| FornecedorProduto | id_produto | Produtos | id_produto |
| Vendas | id_cliente | Clientes | id_cliente |
| Vendas | id_usuario | Usuarios | id_usuario |
| Vendas | cancelado_por | Usuarios | id_usuario |
| ItensVenda | id_venda | Vendas | id_venda |
| ItensVenda | id_produto | Produtos | id_produto |
| ItensVenda | id_promocao, id_produto | PromocaoProduto | id_promocao, id_produto |
| Pagamentos | id_venda | Vendas | id_venda |
| PedidosCompra | id_fornecedor | Fornecedores | id_fornecedor |
| PedidosCompra | id_usuario | Usuarios | id_usuario |
| PedidosCompra | cancelado_por | Usuarios | id_usuario |
| ItensPedidoCompra | id_pedido | PedidosCompra | id_pedido |
| ItensPedidoCompra | id_produto | Produtos | id_produto |
| RecebimentosCompra | id_pedido | PedidosCompra | id_pedido |
| RecebimentosCompra | id_usuario | Usuarios | id_usuario |
| Estoque | id_produto | Produtos | id_produto |
| MovimentacoesEstoque | id_produto | Produtos | id_produto |
| MovimentacoesEstoque | id_usuario | Usuarios | id_usuario |
| MovimentacoesEstoque | id_item_venda, id_produto | ItensVenda | id_item_venda, id_produto |
| MovimentacoesEstoque | id_item_recebimento, id_produto | ItensRecebimentoCompra | id_item_recebimento, id_produto |
| PromocaoProduto | id_promocao | Promocoes | id_promocao |
| PromocaoProduto | id_produto | Produtos | id_produto |
| ItensRecebimentoCompra | id_recebimento, id_pedido | RecebimentosCompra | id_recebimento, id_pedido |
| ItensRecebimentoCompra | id_item_pedido, id_pedido, id_produto | ItensPedidoCompra | id_item_pedido, id_pedido, id_produto |

## Integridade além das constraints

Somas dos itens e pagamentos, exatamente um estoque por produto, quantidades recebidas acumuladas, permissões, estado de registros e correspondência entre movimentos e saldo são revalidados por Services, com transações. FKs compostas impedem cruzar produtos ou pedidos incompatíveis. Não há exclusão física do histórico.
