# Registro de decisões, pendências e roadmap

> Registro do planejamento original v0.7. Para a implementação atual, consulte `Implementacao.md`, os manuais revisados e o PDF v1.1.

## Registro de aprovação

| Etapa | Estado | Resultado |
| --- | --- | --- |
| 01 Revisão geral | Aprovada | Escopo, prioridades, arquitetura inicial. |
| 02 MER | Aprovada | 19 entidades, quatro N:N, regras complementares. |
| 03 Modelo físico | Aprovada | Tipos, índices, constraints e FKs compostas. |
| 04 Regras de negócio | Aprovada | 17 grupos de regras, refinamentos e critérios. |
| 05 Arquitetura | Aprovada | 4 projetos, 19 Models, 16 Services, 17 DAOs, 1 projeto de testes. |
| 06 Telas | Aprovada | 22 classes principais, 12 componentes, tema e navegação. |
| 07 Documentação | Elaborada; revisão pendente | PDF, Markdown, diagramas e manuais preliminares. |
| 08 Ambiente | Pendente | Verificar IDE, SDK, MySQL, Git, versões e dependências. |
| 09 Implementação | Não iniciada | Construir, testar, publicar e demonstrar. |

## Consistência e pontos a verificar

- FKs: corrigida na etapa 04 a omissão do usuário do recebimento na lista da etapa 03. Total 28, das quais cinco compostas. Nenhuma tabela nova.
- Cardinalidade de movimentações: 1..2 por item vendido e exatamente uma por item recebido; movimentação manual sem origem comercial. Diagrama Mermaid mostra limite superior N para venda por limitação de notação, complementado por matriz e SVG.
- A interpretação do subtotal bruto positivo para itens fracionários de valor muito baixo e a regra de valor/precisão deverão ser verificadas nos testes; não é uma nova tabela. Validar CHECKs e FKs na versão MySQL instalada.
- Nome cadastral atual pode refletir alteração posterior em consultas históricas; preços e valores originais preservados. Sem lucro histórico.
- Reenvio integral após commit incerto não tem proteção idempotente completa; fluxo de conferência manual. Pagamentos externos não participam da transação do MySQL.
- Não há cancelamento de recebimento nem encerramento de pedido parcialmente recebido. Ajustes não reescrevem histórico.
- Acesso direto desktop–MySQL tem limite de segurança em computadores não confiáveis. Conexão, credenciais e privilégios serão validados no ambiente.
- Dados fictícios e wireframes são ilustrações; não há capturas reais, código, banco, execução de testes, publicação no GitHub nem versão final de instalação. Não inventar autor, instituição, URL ou licença.

## Ordem de implementação (somente após aprovação das etapas 07 e 08)

1. Fundação: solução, projetos, referências, SQL, seed, conexão e configuração.
2. Autenticação e estrutura visual: login, sessão, autorização, menu, tema.
3. CRUDs de usuários, clientes, categorias e fornecedores; produto e saldo.
4. Estoque, movimentações e alertas; testes de integridade.
5. Cálculo promocional, PDV, pagamentos, finalização e consultas; priorizar P0 mesmo que a tela completa de promoção fique para P1.
6. Compras, recebimentos, cancelamentos e administração de promoções.
7. Dashboard, relatórios e consultas gerenciais; auditoria presente desde as operações iniciais.
8. Validar ambiente limpo, testes críticos, evidências, manual, PDF final, README e GitHub público.

O prazo original é 03/12/2026 às 23h59. A realização do escopo complementar dependerá do ambiente, tempo e testes efetivos; não prometer entrega integral antes da validação. Exportação PDF/Excel do ERP é P2; PDF acadêmico é obrigatório.

## Referências técnicas para conferência na etapa 08

- Microsoft Learn: https://learn.microsoft.com/dotnet/desktop/winforms/ e https://learn.microsoft.com/dotnet/core/releases-and-support
- MySQL 8.4 Reference Manual: https://dev.mysql.com/doc/refman/8.4/en/ (InnoDB, constraints, FKs, locking reads, DECIMAL)
- MySqlConnector: https://mysqlconnector.net/
- BCrypt.Net-Next: https://www.nuget.org/packages/BCrypt.Net-Next
- OWASP Password Storage Cheat Sheet: https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html
- Receita Federal, CNPJ alfanumérico: https://www.gov.br/receitafederal/pt-br (consultar especificação vigente e dígitos verificadores)

Estas referências são pontos de consulta para implementação. O documento consolida decisões das etapas anteriores; a etapa 07 não executou validação de versões em ambiente real.


> Atualização de 01/12/2026: compilação e 35 testes unitários aprovados conforme evidência; 23 itens funcionais aprovados conforme declaração da equipe. Consulte [Validação local](Validacao.md). Responsável: Samuel Pereira De Souza (RA 924112804). O registro histórico acima mantém o estado do planejamento original.
