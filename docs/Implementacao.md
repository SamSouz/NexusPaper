# Implementação consolidada — registro técnico

Este documento complementa o planejamento v0.7 sem alterar suas decisões históricas. O ZIP contém uma solução independente, com código-fonte completo dos módulos principais, não um executável compilado.

## Correspondência funcional

| Módulo | Interface | Application / persistência |
|---|---|---|
| Login | FrmLogin | AuthService, SessionContext, PermissionService, UsuarioDao, PerfilDao |
| Navegação | FrmPrincipal | PermissionService, AuthService |
| Clientes/categorias/produtos/fornecedores/usuários | FrmPrincipal.Cadastros + Editor | ErpCadastros, DAOs correspondentes |
| PDV e vendas | FrmPrincipal.Vendas + Editor | ErpVendas, VendaDao, PagamentoDao, ProdutoDao, EstoqueDao, PromocaoDao |
| Estoque | FrmPrincipal.Vendas | ErpVendas, EstoqueDao, MovimentacaoEstoqueDao |
| Compras e recebimentos | FrmPrincipal.Compras | ErpCompras, PedidoCompraDao, RecebimentoCompraDao, EstoqueDao |
| Promoções | FrmPrincipal.Compras | ErpCompras, PromocaoDao |
| Dashboard/relatórios/auditoria/configurações | FrmPrincipal e FrmPrincipal.Compras | ErpConsultas, DashboardDao, RelatorioDao, AuditoriaDao, DatabaseDiagnostics |

## Decisões de implementação

- O plano de 19 tabelas e as 28 FKs foi preservado sem migração. São reutilizados os scripts e as entidades das etapas anteriores.
- O serviço comercial é uma fachada `ErpService` dividida em arquivos parciais (`ErpCadastros`, `ErpVendas`, `ErpCompras`, `ErpConsultas`) para reduzir duplicação. A autenticação, a autorização e a auditoria continuam separadas.
- A interface mantém sidebar fixa, cabeçalho, tema escuro, grids e diálogos modais. Os módulos estão na janela principal parcial; não se reproduzem literalmente todas as 22 classes de telas e os wireframes. A revisão v1.1 adiciona seletor de categoria por ID ao catálogo e ao PDV, combinável com busca textual. Filtros especializados adicionais e exportações opcionais permanecem fora desta revisão. Alguns detalhes aparecem por IDs em vez de nomes relacionados. A edição de promoções usadas conserva segundos do período quando a data/hora visível não muda.
- As operações comerciais de escrita bloqueiam os administradores por ID antes da revalidação do autor e dos registros comerciais. A serialização é intencional e conservadora para a loja única; não é uma estratégia para grande escala. Os DAOs compartilham a mesma conexão/transação. O descarte da sessão desfaz uma transação não confirmada. Não há retry automático.
- Para evitar confirmação de preços obsoletos, a venda recalcula as condições no momento do commit e compara todas as linhas com a cotação exibida. Caso haja divergência, solicita nova revisão. O carrinho permanece local e não reserva saldo.
- A UI bloqueia novas gravações após resultado de commit indeterminado e orienta verificar o histórico. Essa proteção vale para a sessão em execução; não há idempotência persistente.
- A interface mantém os pagamentos como registros administrativos; não realiza cobranças ou estornos externos. O cancelamento exige confirmação da devolução integral pelo operador autorizado.
- Os oito relatórios estão disponíveis com filtros de período quando aplicáveis; filtros específicos avançados, exportações e formatação de impressão não foram concluídos. Estoque e clientes consultam o estado atual. As telas não emitem documentos fiscais.
- A configuração do banco é privada, fora do repositório. O uso do usuário MySQL dedicado é obrigatório; o acesso direto ao MySQL tem as limitações discutidas no planejamento.

## Validação

Foram realizadas verificações estáticas da estrutura, referências e correspondência com contratos e esquema SQL. Posteriormente, a equipe enviou evidência de restauração, compilação bem-sucedida dos cinco projetos e 35 testes unitários aprovados, sem falhas ou ignorados, no Windows. Foram também fornecidas 16 capturas reais, organizadas em `screenshots/`. Em 01/12/2026, a equipe também informou 23/23 itens do checklist funcional aprovados no MySQL, sem pendências. As evidências de compilação e os resultados funcionais declarados estão discriminados em `Validacao.md`; não equivalem a uma execução independente de todos os cenários de integração e concorrência. Os wireframes históricos do planejamento não são screenshots reais.

## Revisão acadêmica v1.1

- Consulta de produtos por categoria, nome, SKU e código de barras; mostra nome da categoria, mantém o Model para edição.
- PDV lista categorias ativas com a própria permissão de venda; nenhum custo é exposto ao operador.
- Dois testes unitários novos de filtragem.
- SQL unificado para instalação nova, sem migração de dados; MER completo com atributos; PDF e manuais revisados.
- Não houve alterações no esquema, permissões ou credenciais. Os métodos modificados foram organizados; outros métodos compactos foram preservados para reduzir risco de regressão.
- Concluído conforme evidências e confirmação da equipe: compilação no Windows, 35 testes unitários aprovados, 16 capturas reais incluídas e 23 itens de homologação funcional aprovados. Responsável confirmado: Samuel Pereira De Souza (RA 924112804). Pendente: publicação no GitHub e submissão acadêmica. Créditos da equipe informados e registrados no README e no PDF acadêmico.
