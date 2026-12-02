# Arquitetura de software

> Registro do planejamento original v0.7. Para a implementação atual, consulte `Implementacao.md`, os manuais revisados e o PDF v1.1.

## Arquitetura e dependências

Arquitetura de quatro camadas inspirada em Clean Architecture, sem microserviços, API REST, CQRS, mensageria ou ORM. Uma solução com quatro projetos principais e um projeto de testes. O fluxo de execução é View → Service → contrato DAO → implementação MySQL. Dependências de compilação apontam para contratos internos; Desktop referencia Infrastructure apenas para composição (Program.cs/Bootstrap).

![Dependências de projeto](diagrams/Arquitetura.svg)

| Projeto | Referências | Target |
| --- | --- | --- |
| NexusPaper.Domain | Nenhuma interna | net10.0 |
| NexusPaper.Application | Domain | net10.0 |
| NexusPaper.Infrastructure | Application e Domain | net10.0 |
| NexusPaper.Desktop | Application, Domain e Infrastructure (composição) | net10.0-windows |
| NexusPaper.Tests | Application, Domain e Infrastructure | net10.0 |

## Tecnologias previstas

C# 14, .NET 10 LTS, Visual Studio 2026 Community, WinForms, MySQL 8.4 LTS, MySQL Workbench ou cliente CLI, Git e GitHub. Versões exatas e compatibilidade a confirmar na etapa 08. Pacotes previstos:

| Pacote | Projeto | Uso |
| --- | --- | --- |
| MySqlConnector | Infrastructure | ADO.NET, comandos parametrizados e transações. |
| BCrypt.Net-Next | Infrastructure | Hash e verificação de senha. |
| Microsoft.Extensions.DependencyInjection | Desktop | Composição centralizada. |
| Microsoft.Extensions.Configuration.Json | Desktop | Configuração local JSON. |
| Microsoft.Extensions.Configuration.EnvironmentVariables | Desktop | Configuração por ambiente. |
| MSTest | Tests | Testes unitários e de integração. |

## Estrutura da solução (planejada, não criada)

```text
NexusPaper/
  NexusPaper.sln
  src/
    NexusPaper.Desktop/
      Forms/ (Auth, Main, Dashboard, Cadastros, Vendas, Estoque,
              Compras, Promocoes, Relatorios, Configuracoes, Auditoria)
      Controls/  Theme/  Navigation/  Resources/  Bootstrap/
      Program.cs  appsettings.example.json
    NexusPaper.Domain/
      Entities/  Enums/  Interfaces/
    NexusPaper.Application/
      Services/  DTOs/  Validators/  Interfaces/  Calculations/
      Security/  Exceptions/
    NexusPaper.Infrastructure/
      Connection/  DAO/  Transactions/  Security/
  tests/NexusPaper.Tests/
    Unit/  Integration/  Fixtures/  Fakes/
  database/
    01_schema.sql  02_constraints.sql  03_seed.sql  04_queries.sql
  docs/
    diagrams/  screenshots/  MER.md  ModeloFisico.md  Arquitetura.md
    RegrasDeNegocio.md  PlanejamentoTelas.md  ManualInstalacao.md
    ManualUsuario.md  NexusPaper-Arquitetura.pdf
  README.md  .gitignore
```

Não duplicar DAO em pasta Repositories. Criar arquivos conforme implementação, não classes vazias sem utilidade. Documentos auxiliares deste pacote poderão ser mantidos em docs.

## Domain — entidades e enums

| Classe | Tabela |
| --- | --- |
| Perfil | Perfis |
| Usuario | Usuarios |
| RegistroAuditoria | Auditoria |
| Cliente | Clientes |
| Categoria | Categorias |
| Produto | Produtos |
| Fornecedor | Fornecedores |
| FornecedorProduto | FornecedorProduto |
| Venda | Vendas |
| ItemVenda | ItensVenda |
| Pagamento | Pagamentos |
| PedidoCompra | PedidosCompra |
| ItemPedidoCompra | ItensPedidoCompra |
| RecebimentoCompra | RecebimentosCompra |
| ItemRecebimentoCompra | ItensRecebimentoCompra |
| Estoque | Estoque |
| MovimentacaoEstoque | MovimentacoesEstoque |
| Promocao | Promocoes |
| PromocaoProduto | PromocaoProduto |

Enums: PerfilAcesso (Administrador, OperadorCaixa, Estoquista); StatusVenda (Finalizada, Cancelada); StatusPagamento (Confirmado, Estornado); StatusPedidoCompra (Aberto, ParcialmenteRecebido, Recebido, Cancelado); FormaPagamento (Dinheiro, Pix, CartaoCredito, CartaoDebito); TipoMovimentacaoEstoque (EntradaCompra, SaidaVenda, EstornoVenda, AjusteEntrada, AjusteSaida); TipoDesconto (Percentual, Fixo); UnidadeMedida (UN, CX, PCT, M, KG); SituacaoEstoque (Normal, Baixo, Zerado); Permissao. Persistir textos canônicos do modelo, não números internos.

## Application — Services

| Classe | Responsabilidades |
| --- | --- |
| AuthService | Autenticar, iniciar e encerrar sessão, registrar evento. |
| UsuarioService | CRUD lógico, consulta, perfil, redefinição, último admin. |
| ClienteService | CRUD, pesquisa, exclusão permitida e reativação. |
| CategoriaService | CRUD, vínculos, status e exclusão permitida. |
| ProdutoService | CRUD lógico, SKU/código de barras, cadastro com saldo e vínculos. |
| FornecedorService | CRUD, consulta e associações fornecedor-produto. |
| VendaService | Consultar produtos, calcular carrinho, finalizar, consultar e cancelar. |
| PagamentoService | Validar formas/valores, calcular troco e preparar registros. |
| EstoqueService | Saldo, alertas, ajustes, histórico e movimentos transacionais. |
| PedidoCompraService | Criar, consultar detalhes e cancelar antes de receber. |
| RecebimentoService | Pendências, confirmação integral/parcial e histórico. |
| PromocaoService | Cadastro, edição condicionada, vínculo, vigência e status. |
| AuditoriaService | Preparar/incluir evento e consultar histórico. |
| DashboardService | Indicadores por perfil, séries e ranking. |
| RelatorioService | Consultas gerenciais e filtros. |
| ConfiguracaoService | Configurações operacionais permitidas e diagnóstico. |

### DTOs previstos

| Módulo | Tipos |
| --- | --- |
| Login | LoginDto, UsuarioSessaoDto |
| Usuários | UsuarioDto, CadastroUsuarioDto, AtualizacaoUsuarioDto, RedefinicaoSenhaDto |
| Cadastros | ClienteDto, CategoriaDto, ProdutoDto, ProdutoPdvDto, FornecedorDto, FornecedorProdutoDto |
| Vendas | CarrinhoDto, ItemCarrinhoDto, FinalizarVendaDto, VendaResumoDto, VendaDetalheDto, CancelarVendaDto |
| Pagamentos | PagamentoDto, ResultadoPagamentoDto |
| Estoque | EstoqueDto, AjusteEstoqueDto, MovimentacaoDto |
| Compras | PedidoCompraDto, ItemPedidoCompraDto, PedidoCompraDetalheDto |
| Recebimentos | RecebimentoDto, ItemRecebimentoDto |
| Promoções | PromocaoDto, PromocaoProdutoDto |
| Dashboard | DashboardDto, IndicadorDto, SerieVendasDto |
| Relatórios | FiltroRelatorioDto e DTOs específicos |
| Auditoria | AuditoriaDto |

DTOs evitam expor hashes e custos a perfis não autorizados. Entidades e contratos Domain não podem depender de DTOs Application. Validators: EmailValidator, CpfValidator, CnpjValidator, SenhaValidator, QuantidadeValidator, ValorMonetarioValidator, ProdutoValidator, VendaValidator, PedidoCompraValidator, RecebimentoValidator, PromocaoValidator. Calculations: CalculadoraVenda, CalculadoraPromocao, CalculadoraPagamento, CalculadoraPedidoCompra; funções testáveis sem banco.

## Infrastructure — DAO e Connection

| Contrato | Implementação | Escopo |
| --- | --- | --- |
| IPerfilDao | PerfilDao | Perfis |
| IUsuarioDao | UsuarioDao | Usuarios |
| IClienteDao | ClienteDao | Clientes |
| ICategoriaDao | CategoriaDao | Categorias |
| IProdutoDao | ProdutoDao | Produtos |
| IFornecedorDao | FornecedorDao | Fornecedores |
| IFornecedorProdutoDao | FornecedorProdutoDao | FornecedorProduto |
| IVendaDao | VendaDao | Vendas e ItensVenda |
| IPagamentoDao | PagamentoDao | Pagamentos |
| IEstoqueDao | EstoqueDao | Estoque |
| IMovimentacaoEstoqueDao | MovimentacaoEstoqueDao | MovimentacoesEstoque |
| IPedidoCompraDao | PedidoCompraDao | PedidosCompra e itens |
| IRecebimentoCompraDao | RecebimentoCompraDao | RecebimentosCompra e itens |
| IPromocaoDao | PromocaoDao | Promocoes e PromocaoProduto |
| IAuditoriaDao | AuditoriaDao | Auditoria |
| IDashboardDao | DashboardDao | Indicadores |
| IRelatorioDao | RelatorioDao | Consultas gerenciais |

15 contratos de persistência no Domain; IDashboardDao e IRelatorioDao na Application por retornarem DTOs desta camada. Contratos técnicos na Application: IDataSessionFactory (criar sessão), IDataSession (DAOs da conexão/transação), IPasswordHasher, ISessionContext, IPermissionService, IAppSettings. Implementações previstas: DatabaseSettings, MySqlConnectionFactory, MySqlDataSessionFactory, MySqlDataSession, BcryptPasswordHasher, SessionContext e PermissionService (segurança da Application). DAOs executam SQL e mapeiam registros; não autorizam operações, não calculam desconto e não confirmam transação isoladamente.

## Sessões de dados, transações e concorrência

Uma sessão por operação, conexão descartada ao fim (pooling do driver); nenhuma conexão global aberta. Unit of Work simplificada via IDataSession: Service abre sessão/transação, todos os DAOs recebem mesma conexão/transação, Service coordena commit/rollback, libera recursos. Não usar transação aninhada. READ COMMITTED inicialmente, bloqueios explícitos de registros (SELECT FOR UPDATE), ordem consistente por IDs e protocolo comum entre vendas, promoções, estoque e mudanças cadastrais; revalidar dentro da transação. Bloquear pedido antes de calcular acumulados; proteger último admin com bloqueio compartilhado do perfil. Não esperar interação humana durante bloqueio. Em falha de comunicação sem confirmação do commit, não repetir automaticamente.

DI: configurações, fábrica e SessionContext singleton (sem conexão permanente); Services transient; Forms conforme navegação; DAOs por sessão. Desktop usa Program.cs, Bootstrap, NexusApplicationContext e NavigationService para ciclo de login/logout e janela principal; verificar conexão na inicialização. Limpar sessão e liberar módulos no logout.

## Segurança, exceções e padrão de código

BCrypt com salt aleatório e custo 12 inicialmente; mínimo 12 caracteres, máximo 72 bytes UTF-8. Senha não integra sessão nem auditoria. Conta MySQL dedicada e limitada por tabela/operação (SELECT, INSERT, UPDATE e DELETE autorizados; sem DDL/GRANT); conta administrativa de instalação separada. Credenciais reais locais/variáveis de ambiente, fora do GitHub. Conexão direta desktop–MySQL é aceitável para ambiente controlado, não fronteira de segurança equivalente a um backend. Privilégios por usuário do ERP são aplicados pelos Services, não por contas MySQL individuais.

Exceções planejadas: ValidacaoException, RegraNegocioException, AcessoNegadoException, ConflitoDadosException, PersistenciaException, ResultadoOperacaoIndeterminadoException. Infrastructure traduz falhas técnicas; Application coordena rollback e regras; Desktop mostra mensagem amigável. try-catch nos pontos responsáveis, logs técnicos via System.Diagnostics.Trace sem dados sensíveis. SQL parametrizado; colunas de ordenação somente de lista autorizada. C# decimal, tipos anuláveis, descarte de recursos e métodos assíncronos para I/O sem travar UI; desabilitar confirmação enquanto em progresso.

Classes, propriedades e métodos PascalCase, interfaces I, campos privados _camelCase, variáveis locais camelCase, métodos async com Async. Forms Frm, UserControls Uc. Colunas SQL snake_case. Não criar abstrações desnecessárias. Testar cálculo e validação isoladamente; testes de integração em nexus_paper_test, nunca no banco de demonstração.
