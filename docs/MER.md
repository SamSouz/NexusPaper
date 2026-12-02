# Modelo Entidade-Relacionamento (MER)

O MER identifica 19 entidades distribuídas em segurança, cadastros, vendas/pagamentos, compras/estoque e promoções. As associações são explicitadas para permitir os quatro relacionamentos N:N principais. Os diagramas a seguir são recortes complementares do mesmo modelo, com entidades repetidas apenas para facilitar a leitura. O arquivo `diagrams/MER-completo.svg` contém a visão única; `MER.mmd` e arquivos DOT são editáveis.

**Legenda:** 1 = exatamente um; 0..1 = opcional e único; 0..N = zero ou muitos; 1..N = pelo menos um; 1..2 = saída obrigatória e estorno opcional. Em cada seta, a cardinalidade é apresentada na ordem pai : filhos, do destino referenciado para a entidade que contém a FK. Cardinalidades mínimas de filhos são garantidas pela aplicação transacional, não por FK isolada.

## Segurança e cadastros

![Segurança e cadastros](diagrams/mer-seguranca-cadastros.svg)

## Vendas e promoções

![Vendas e promoções](diagrams/mer-vendas-promocoes.svg)

## Compras e recebimentos

![Compras e recebimentos](diagrams/mer-compras.svg)

## Estoque e origens das movimentações

![Estoque e origens das movimentações](diagrams/mer-estoque.svg)

## Entidades e atributos

Os 143 atributos estão presentes diretamente nos diagramas (SVG, DOT e Mermaid). O dicionário físico detalha seus tipos e restrições. PKs identificam as entidades; as FKs representam os relacionamentos. ItensRecebimentoCompra inclui id_pedido e id_produto como atributos redundantes de proteção referencial, não novos conceitos de negócio. A situação do estoque, a vigência da promoção e as quantidades recebidas acumuladas são derivadas.

| Entidade | Identificador | Papel |
| --- | --- | --- |
| Perfis | id_perfil | Níveis fixos de acesso. |
| Usuarios | id_usuario | Usuários autorizados e histórico de responsabilidade. |
| Auditoria | id_auditoria | Eventos relevantes, somente inclusão e consulta. |
| Clientes | id_cliente | Dados dos consumidores; venda sem identificação é permitida. |
| Categorias | id_categoria | Classificação dos produtos. |
| Produtos | id_produto | Catálogo comercial; saldo está na tabela Estoque. |
| Fornecedores | id_fornecedor | Empresas fornecedoras. |
| FornecedorProduto | id_fornecedor, id_produto | Associação N:N de fornecedores e produtos. |
| Vendas | id_venda | Cabeçalho histórico de uma venda. |
| ItensVenda | id_item_venda | Associação N:N com preços e descontos históricos. |
| Pagamentos | id_pagamento | Parcelas administrativas de pagamento de uma venda. |
| PedidosCompra | id_pedido | Solicitação de mercadorias ao fornecedor. |
| ItensPedidoCompra | id_item_pedido | Associação N:N com quantidade e custo de compra históricos. |
| RecebimentosCompra | id_recebimento | Cabeçalho de cada recebimento físico. |
| ItensRecebimentoCompra | id_item_recebimento | Quantidades efetivamente recebidas, com FKs compostas. |
| Estoque | id_estoque | Saldo atual de cada produto. |
| MovimentacoesEstoque | id_movimentacao | Histórico imutável de mudanças de saldo. |
| Promocoes | id_promocao | Campanhas de desconto. |
| PromocaoProduto | id_promocao, id_produto | Associação N:N de campanhas e produtos. |

## Associações N:N

| Entidade A | Associativa | Entidade B | Observação |
| --- | --- | --- | --- |
| Vendas | ItensVenda | Produtos | Uma linha por produto por venda; guarda preço, quantidade e desconto. |
| PedidosCompra | ItensPedidoCompra | Produtos | Uma linha por produto por pedido; guarda custo e quantidade. |
| Fornecedores | FornecedorProduto | Produtos | PK composta; custo, código e vínculo ativo. |
| Promocoes | PromocaoProduto | Produtos | PK composta; vínculo ativo e preservação de campanhas aplicadas. |

## Normalização e justificativas

1FN: campos atômicos, sem listas embutidas. 2FN: nas associações puras, atributos dependem da chave completa. 3FN: categorias, perfis, fornecedores e demais conceitos separados. Há desnormalização deliberada: saldos atuais, valores totalizados, saldos anterior/posterior e colunas auxiliares para FKs compostas. Os preços históricos dos itens não são a mesma informação que o preço cadastral atual. As redundâncias são protegidas por regras de linha, transações e reconciliação.

A lista completa de relacionamentos físicos, incluindo canceladores e FKs compostas, está no capítulo Modelo físico. A regra de exatamente um saldo por produto e os limites de movimentações por origem são cardinalidades de negócio. A notação Mermaid não representa diretamente 1..2; a matriz e o SVG preservam esse limite.
