using NexusPaper.Domain.Interfaces;

namespace NexusPaper.Application.Interfaces;

public interface IDataSession : IAsyncDisposable
{
    bool TemTransacao { get; }
    IPerfilDao Perfis { get; }
    IUsuarioDao Usuarios { get; }
    IClienteDao Clientes { get; }
    ICategoriaDao Categorias { get; }
    IProdutoDao Produtos { get; }
    IFornecedorDao Fornecedores { get; }
    IFornecedorProdutoDao FornecedorProdutos { get; }
    IVendaDao Vendas { get; }
    IPagamentoDao Pagamentos { get; }
    IEstoqueDao Estoque { get; }
    IMovimentacaoEstoqueDao MovimentacoesEstoque { get; }
    IPedidoCompraDao PedidosCompra { get; }
    IRecebimentoCompraDao RecebimentosCompra { get; }
    IPromocaoDao Promocoes { get; }
    IAuditoriaDao Auditoria { get; }
    IDashboardDao Dashboard { get; }
    IRelatorioDao Relatorios { get; }

    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);
}
