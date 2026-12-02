# Visão geral e escopo

> Registro do planejamento original v0.7. Para a implementação atual, consulte `Implementacao.md`, os manuais revisados e o PDF v1.1.

**Versão 0.7 — 29/11/2026 — planejamento consolidado.** Etapas 01 a 06 aprovadas; etapa 07 entregue para revisão. Prazo acadêmico original: 03/12/2026 às 23h59 (horário de São Paulo).

## Apresentação

Nexus Paper é um ERP desktop para uma única papelaria. Integra cadastros, vendas, pagamentos, compras, recebimentos, estoque e informações gerenciais, preservando histórico e rastreabilidade. A proposta combina qualidade visual comercial com uma arquitetura em camadas compreensível para um estudante de Ciência da Computação.

## Objetivos

Centralizar operações em um único aplicativo Windows Forms, manter integridade referencial e financeira no MySQL, impedir estoque negativo, preservar operações históricas e demonstrar POO, DAO, transações e normalização. A interface será dark, com menu lateral fixo, cabeçalho de sessão e componentes consistentes.

## Requisitos acadêmicos e cobertura planejada

| Requisito | Cobertura no planejamento |
| --- | --- |
| MySQL exclusivo; MER e modelo físico | MySQL 8.4 LTS; 19 entidades, atributos, tipos, PK/FK, cardinalidades e dicionário neste pacote. |
| Mínimo de 10 tabelas; 11 nominadas | As 11 tabelas exigidas integram as 19 propostas. |
| Mínimo de 3 N:N | Quatro associações principais: ItensVenda, ItensPedidoCompra, FornecedorProduto e PromocaoProduto. |
| DDL, DML e dados fictícios | Quatro scripts planejados; ainda não escritos nem executados. |
| C#, Windows Forms e POO | Quatro projetos principais; Model, DAO, View e Connection separados; Services intermediários. |
| Login e 5 CRUDs | Usuários, clientes, categorias, produtos e fornecedores; exclusão lógica quando necessário. |
| Estoque, entradas/saídas e alertas | Saldo por produto, histórico, ajustes justificados e movimentações comerciais. |
| PDV, subtotal, total e baixa | Carrinho, promoção automática, múltiplos pagamentos e transação de finalização. |
| Dashboard, consultas e relatórios | Indicadores por perfil, oito relatórios planejados e consultas filtráveis. |
| SQL parametrizado, try-catch, validação, segurança | Contratos de acesso, tratamento por camada, BCrypt, constraints, transações e autorização. |
| GitHub público, documentação e demonstração | README, manuais, diagramas e plano de testes; publicação, compilação e demonstração pendentes. |

## Prioridades de entrega

- **P0 — obrigatório:** fundação MySQL, login, controle de acesso, menu, cinco CRUDs, estoque, movimentações, alertas, PDV, pagamentos, dashboard, consultas e relatórios básicos, documentação e testes essenciais.
- **P1 — escopo complementar aprovado:** compras, recebimentos parciais, promoções, cancelamentos, consulta de auditoria e configurações. Auditoria nas gravações críticas e regras de segurança não são opcionais.
- **P2 — diferenciais condicionais:** exportação de relatórios PDF/Excel, gráficos adicionais e refinamentos visuais. Não confundir o PDF acadêmico obrigatório com exportações do aplicativo.

Fora do escopo inicial: filiais/depósitos, nota fiscal, integração bancária, tesouraria/abertura e fechamento de caixa, contas a pagar/receber, venda a prazo, parcelamento, devolução parcial, cancelamento de recebimentos, encerramento antecipado de pedido parcial, permissões personalizadas, aplicativo mobile, e-commerce e lucro histórico. Não haverá funcionalidade anunciada como entregue sem validação.


> Atualização de 01/12/2026: compilação e 35 testes unitários aprovados conforme evidência; 23 itens funcionais aprovados conforme declaração da equipe. Consulte [Validação local](Validacao.md). Responsável: Samuel Pereira De Souza (RA 924112804). O registro histórico acima mantém o estado do planejamento original.
