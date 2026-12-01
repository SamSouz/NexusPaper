-- Nexus Paper | MySQL 8.4 LTS | Etapa 09.02
-- 04: consultas somente leitura, relatorios e verificacoes de integridade.
USE `nexus_paper`;
SET NAMES utf8mb4;
SET SESSION time_zone = '+00:00';

-- 1. Estrutura esperada: 19 tabelas, 19 PKs, 28 FKs, 34 CHECKs.
SELECT
    (SELECT COUNT(*) FROM information_schema.TABLES
     WHERE TABLE_SCHEMA = DATABASE() AND TABLE_TYPE = 'BASE TABLE') AS tabelas,
    (SELECT COUNT(*) FROM information_schema.TABLE_CONSTRAINTS
     WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_TYPE = 'PRIMARY KEY') AS chaves_primarias,
    (SELECT COUNT(*) FROM information_schema.TABLE_CONSTRAINTS
     WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_TYPE = 'FOREIGN KEY') AS chaves_estrangeiras,
    (SELECT COUNT(*) FROM information_schema.TABLE_CONSTRAINTS
     WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_TYPE = 'CHECK' AND ENFORCED = 'YES') AS checks_ativos;

-- 2. Quantidade real de registros em cada tabela, sem estimativas do InnoDB.
SELECT 'Perfis' AS tabela, COUNT(*) AS registros FROM `Perfis`
UNION ALL SELECT 'Usuarios', COUNT(*) FROM `Usuarios`
UNION ALL SELECT 'Auditoria', COUNT(*) FROM `Auditoria`
UNION ALL SELECT 'Clientes', COUNT(*) FROM `Clientes`
UNION ALL SELECT 'Categorias', COUNT(*) FROM `Categorias`
UNION ALL SELECT 'Produtos', COUNT(*) FROM `Produtos`
UNION ALL SELECT 'Fornecedores', COUNT(*) FROM `Fornecedores`
UNION ALL SELECT 'FornecedorProduto', COUNT(*) FROM `FornecedorProduto`
UNION ALL SELECT 'Vendas', COUNT(*) FROM `Vendas`
UNION ALL SELECT 'ItensVenda', COUNT(*) FROM `ItensVenda`
UNION ALL SELECT 'Pagamentos', COUNT(*) FROM `Pagamentos`
UNION ALL SELECT 'PedidosCompra', COUNT(*) FROM `PedidosCompra`
UNION ALL SELECT 'ItensPedidoCompra', COUNT(*) FROM `ItensPedidoCompra`
UNION ALL SELECT 'RecebimentosCompra', COUNT(*) FROM `RecebimentosCompra`
UNION ALL SELECT 'ItensRecebimentoCompra', COUNT(*) FROM `ItensRecebimentoCompra`
UNION ALL SELECT 'Estoque', COUNT(*) FROM `Estoque`
UNION ALL SELECT 'MovimentacoesEstoque', COUNT(*) FROM `MovimentacoesEstoque`
UNION ALL SELECT 'Promocoes', COUNT(*) FROM `Promocoes`
UNION ALL SELECT 'PromocaoProduto', COUNT(*) FROM `PromocaoProduto`;

-- 3. Verificacoes cruzadas. Todas as linhas devem mostrar 0 inconsistencias.
-- Nao substituem os testes de concorrencia nem a validacao dos Services.
WITH itens_venda AS (
    SELECT id_venda, COUNT(*) AS n, SUM(subtotal) AS bruto,
           SUM(desconto) AS desconto, SUM(total_item) AS liquido
    FROM `ItensVenda` GROUP BY id_venda
), pagamentos AS (
    SELECT id_venda, SUM(valor) AS total,
           SUM(status = 'CONFIRMADO') AS confirmados,
           SUM(status = 'ESTORNADO') AS estornados
    FROM `Pagamentos` GROUP BY id_venda
), recebidos AS (
    SELECT id_item_pedido, SUM(quantidade_recebida) AS recebido
    FROM `ItensRecebimentoCompra` GROUP BY id_item_pedido
), pedidos AS (
    SELECT i.id_pedido, COUNT(*) AS n, SUM(i.subtotal) AS total,
           SUM(COALESCE(r.recebido,0) > 0) AS itens_recebidos,
           SUM(COALESCE(r.recebido,0) = i.quantidade) AS itens_completos
    FROM `ItensPedidoCompra` i LEFT JOIN recebidos r USING (id_item_pedido)
    GROUP BY i.id_pedido
), fluxo AS (
    SELECT m.*, LAG(saldo_posterior,1,0) OVER
        (PARTITION BY id_produto ORDER BY data_movimentacao, id_movimentacao) AS saldo_esperado
    FROM `MovimentacoesEstoque` m
), saldo_calculado AS (
    SELECT id_produto, SUM(CASE WHEN tipo IN ('SAIDA_VENDA','AJUSTE_SAIDA')
        THEN -quantidade ELSE quantidade END) AS saldo
    FROM `MovimentacoesEstoque` GROUP BY id_produto
)
SELECT 'Produto sem estoque' AS verificacao, COUNT(*) AS inconsistencias
FROM `Produtos` p LEFT JOIN `Estoque` e USING (id_produto) WHERE e.id_estoque IS NULL
UNION ALL
SELECT 'Saldo atual diverge do historico', COUNT(*)
FROM `Estoque` e LEFT JOIN saldo_calculado s USING (id_produto)
WHERE e.quantidade_atual <> COALESCE(s.saldo,0) OR e.quantidade_atual < 0
UNION ALL
SELECT 'Sequencia de saldos inconsistente', COUNT(*) FROM fluxo WHERE saldo_anterior <> saldo_esperado
UNION ALL
SELECT 'Venda sem itens ou totais divergentes', COUNT(*)
FROM `Vendas` v LEFT JOIN itens_venda i USING (id_venda)
WHERE i.n IS NULL OR v.subtotal <> i.bruto OR v.desconto <> i.desconto OR v.total <> i.liquido
UNION ALL
SELECT 'Pagamento divergente ou status incorreto', COUNT(*)
FROM `Vendas` v LEFT JOIN pagamentos p USING (id_venda)
WHERE v.total <> COALESCE(p.total,0)
   OR (v.status = 'FINALIZADA' AND COALESCE(p.estornados,0) > 0)
   OR (v.status = 'CANCELADA' AND COALESCE(p.confirmados,0) > 0)
UNION ALL
SELECT 'Venda com cancelador inconsistente', COUNT(*) FROM `Vendas`
WHERE (status = 'CANCELADA' AND cancelado_por IS NULL) OR (status = 'FINALIZADA' AND cancelado_por IS NOT NULL)
UNION ALL
SELECT 'Pedido com cancelador inconsistente', COUNT(*) FROM `PedidosCompra`
WHERE (status = 'CANCELADO' AND cancelado_por IS NULL) OR (status <> 'CANCELADO' AND cancelado_por IS NOT NULL)
UNION ALL
SELECT 'Pedido sem itens, total ou status divergente', COUNT(*)
FROM `PedidosCompra` pc LEFT JOIN pedidos p USING (id_pedido)
WHERE p.n IS NULL OR pc.valor_total <> p.total
   OR (pc.status IN ('ABERTO','CANCELADO') AND p.itens_recebidos > 0)
   OR (pc.status = 'RECEBIDO' AND p.itens_completos <> p.n)
   OR (pc.status = 'PARCIALMENTE_RECEBIDO' AND (p.itens_recebidos = 0 OR p.itens_completos = p.n))
UNION ALL
SELECT 'Recebimento acima do solicitado', COUNT(*)
FROM `ItensPedidoCompra` i JOIN recebidos r USING (id_item_pedido) WHERE r.recebido > i.quantidade
UNION ALL
SELECT 'Recebimento sem itens', COUNT(*) FROM `RecebimentosCompra` r
WHERE NOT EXISTS (SELECT 1 FROM `ItensRecebimentoCompra` i WHERE i.id_recebimento = r.id_recebimento)
UNION ALL
SELECT 'Movimentacao com origem incorreta', COUNT(*) FROM `MovimentacoesEstoque` m
WHERE (tipo = 'ENTRADA_COMPRA' AND (id_item_recebimento IS NULL OR id_item_venda IS NOT NULL))
   OR (tipo IN ('SAIDA_VENDA','ESTORNO_VENDA') AND (id_item_venda IS NULL OR id_item_recebimento IS NOT NULL))
   OR (tipo IN ('AJUSTE_ENTRADA','AJUSTE_SAIDA') AND (id_item_venda IS NOT NULL OR id_item_recebimento IS NOT NULL))
UNION ALL
SELECT 'Item de venda sem saida correta ou estorno incorreto', COUNT(*)
FROM `ItensVenda` i JOIN `Vendas` v USING (id_venda)
LEFT JOIN `MovimentacoesEstoque` s ON s.id_item_venda = i.id_item_venda AND s.tipo = 'SAIDA_VENDA'
LEFT JOIN `MovimentacoesEstoque` e ON e.id_item_venda = i.id_item_venda AND e.tipo = 'ESTORNO_VENDA'
WHERE s.id_movimentacao IS NULL OR s.quantidade <> i.quantidade
   OR (v.status = 'CANCELADA' AND (e.id_movimentacao IS NULL OR e.quantidade <> i.quantidade))
   OR (v.status = 'FINALIZADA' AND e.id_movimentacao IS NOT NULL)
UNION ALL
SELECT 'Item recebido sem entrada correta', COUNT(*)
FROM `ItensRecebimentoCompra` i LEFT JOIN `MovimentacoesEstoque` m ON m.id_item_recebimento = i.id_item_recebimento
WHERE m.id_movimentacao IS NULL OR m.tipo <> 'ENTRADA_COMPRA' OR m.quantidade <> i.quantidade_recebida
UNION ALL
SELECT 'Desconto sem promocao vinculada', COUNT(*) FROM `ItensVenda` WHERE desconto > 0 AND id_promocao IS NULL
UNION ALL
SELECT 'Promocao habilitada sem produto ativo', COUNT(*) FROM `Promocoes` pr
WHERE pr.ativo = 1 AND NOT EXISTS (
    SELECT 1 FROM `PromocaoProduto` pp JOIN `Produtos` p USING (id_produto)
    WHERE pp.id_promocao = pr.id_promocao AND pp.ativo = 1 AND p.ativo = 1
)
UNION ALL
SELECT 'Movimentacao fracionaria de unidade indivisivel', COUNT(*)
FROM `MovimentacoesEstoque` m JOIN `Produtos` p USING (id_produto)
WHERE p.unidade_medida IN ('UN','CX','PCT') AND m.quantidade <> TRUNCATE(m.quantidade,0);

-- 4. Painel de estoque (inclui produtos inativos se existirem).
SELECT p.sku, p.nome AS produto, c.nome AS categoria, p.unidade_medida,
       e.quantidade_atual, p.estoque_minimo, p.ativo,
       CASE WHEN e.quantidade_atual = 0 THEN 'ZERADO'
            WHEN e.quantidade_atual <= p.estoque_minimo THEN 'BAIXO' ELSE 'NORMAL' END AS situacao
FROM `Produtos` p JOIN `Categorias` c USING (id_categoria) JOIN `Estoque` e USING (id_produto)
ORDER BY e.quantidade_atual, p.nome;

-- 5. Dashboard: janela local de hoje (UTC-03:00 para a demonstracao).
-- O aplicativo calculara os limites em UTC pelo fuso America/Sao_Paulo.
SET @hoje_inicio = CONVERT_TZ(DATE(CONVERT_TZ(UTC_TIMESTAMP(),'+00:00','-03:00')),'-03:00','+00:00');
SET @hoje_fim = DATE_ADD(@hoje_inicio, INTERVAL 1 DAY);
SELECT
    (SELECT COALESCE(SUM(total),0) FROM `Vendas` WHERE status='FINALIZADA' AND data_venda >= @hoje_inicio AND data_venda < @hoje_fim) AS faturamento_hoje,
    (SELECT COUNT(*) FROM `Vendas` WHERE status='FINALIZADA' AND data_venda >= @hoje_inicio AND data_venda < @hoje_fim) AS vendas_hoje,
    (SELECT COUNT(*) FROM `Produtos` p JOIN `Estoque` e USING(id_produto) WHERE p.ativo=1 AND e.quantidade_atual>0) AS produtos_com_saldo,
    (SELECT COUNT(*) FROM `Produtos` p JOIN `Estoque` e USING(id_produto) WHERE p.ativo=1 AND e.quantidade_atual<=p.estoque_minimo) AS alertas_estoque,
    (SELECT COUNT(*) FROM `PedidosCompra` WHERE status IN ('ABERTO','PARCIALMENTE_RECEBIDO')) AS pedidos_pendentes,
    (SELECT COUNT(*) FROM `Clientes` WHERE ativo=1) AS clientes_ativos;

-- 6. Relatorio de vendas. Periodo de demonstracao: ultimos 30 dias.
SET @inicio_utc = DATE_SUB(UTC_TIMESTAMP(), INTERVAL 30 DAY);
SET @fim_utc = UTC_TIMESTAMP();
SELECT v.id_venda, v.data_venda AS data_utc, COALESCE(c.nome,'Consumidor nao identificado') AS cliente,
       u.nome AS operador, v.subtotal, v.desconto, v.total, v.status
FROM `Vendas` v JOIN `Usuarios` u USING(id_usuario) LEFT JOIN `Clientes` c USING(id_cliente)
WHERE v.data_venda >= @inicio_utc AND v.data_venda < @fim_utc
ORDER BY v.data_venda DESC, v.id_venda DESC;

-- 7. Ranking por faturamento, sem somar unidades incompatíveis.
SELECT p.sku, p.nome, p.unidade_medida, SUM(i.quantidade) AS quantidade_vendida,
       SUM(i.desconto) AS descontos, SUM(i.total_item) AS faturamento
FROM `ItensVenda` i JOIN `Vendas` v USING(id_venda) JOIN `Produtos` p USING(id_produto)
WHERE v.status='FINALIZADA' AND v.data_venda >= @inicio_utc AND v.data_venda < @fim_utc
GROUP BY p.id_produto,p.sku,p.nome,p.unidade_medida
ORDER BY faturamento DESC,p.id_produto;

-- 8. Historico de movimentos.
SELECT m.id_movimentacao, m.data_movimentacao AS data_utc, p.sku, p.nome AS produto, p.unidade_medida,
       m.tipo,m.quantidade,m.saldo_anterior,m.saldo_posterior,u.nome AS responsavel,
       m.id_item_venda,m.id_item_recebimento,m.observacao
FROM `MovimentacoesEstoque` m JOIN `Produtos` p USING(id_produto) JOIN `Usuarios` u USING(id_usuario)
WHERE m.data_movimentacao >= @inicio_utc AND m.data_movimentacao < @fim_utc
ORDER BY m.data_movimentacao DESC,m.id_movimentacao DESC;

-- 9. Compras e valores por fornecedor.
SELECT pc.id_pedido, f.razao_social, pc.data_pedido AS data_utc, pc.data_previsao,
       pc.valor_total, pc.status, u.nome AS responsavel
FROM `PedidosCompra` pc JOIN `Fornecedores` f USING(id_fornecedor) JOIN `Usuarios` u USING(id_usuario)
WHERE pc.data_pedido >= @inicio_utc AND pc.data_pedido < @fim_utc
ORDER BY pc.id_pedido DESC;

-- 10. Recebimentos acumulados e pendentes por item (nao soma unidades diferentes).
SELECT pc.id_pedido, f.razao_social, p.nome AS produto,p.unidade_medida,i.quantidade AS solicitado,
       COALESCE(SUM(r.quantidade_recebida),0) AS recebido,
       i.quantidade-COALESCE(SUM(r.quantidade_recebida),0) AS pendente,pc.status
FROM `ItensPedidoCompra` i JOIN `PedidosCompra` pc USING(id_pedido)
JOIN `Fornecedores` f USING(id_fornecedor) JOIN `Produtos` p USING(id_produto)
LEFT JOIN `ItensRecebimentoCompra` r USING(id_item_pedido)
GROUP BY pc.id_pedido,f.razao_social,i.id_item_pedido,p.nome,p.unidade_medida,i.quantidade,pc.status
ORDER BY pc.id_pedido,i.id_item_pedido;

-- 11. Pagamentos: contabilizar valor aplicado (sem troco), separar estornos.
SELECT forma_pagamento, status, COUNT(*) AS registros, SUM(valor) AS valor
FROM `Pagamentos` WHERE data_pagamento >= @inicio_utc AND data_pagamento < @fim_utc
GROUP BY forma_pagamento,status ORDER BY forma_pagamento,status;

-- 12. Clientes.
SELECT id_cliente,nome,cpf,telefone,email,ativo FROM `Clientes` ORDER BY nome,id_cliente;

-- 13. Promocoes atualmente vigentes, por produto, para consulta academica.
SELECT p.sku,p.nome AS produto,pr.nome AS promocao,pr.tipo_desconto,pr.valor_desconto,
       pr.data_inicio,pr.data_fim
FROM `Promocoes` pr JOIN `PromocaoProduto` pp USING(id_promocao) JOIN `Produtos` p USING(id_produto)
WHERE pr.ativo=1 AND pp.ativo=1 AND p.ativo=1 AND UTC_TIMESTAMP() >= pr.data_inicio AND UTC_TIMESTAMP() < pr.data_fim
ORDER BY p.sku,pr.id_promocao;
