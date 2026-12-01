using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Application.DTOs;

namespace NexusPaper.Application.Interfaces;

public interface IRelatorioDao
{
    Task<IReadOnlyList<Venda>> ConsultarVendasAsync(DateTime? inicio = null, DateTime? fim = null, int? idUsuario = null, int? idCliente = null, StatusVenda? status = null, CancellationToken ct = default);

    Task<IReadOnlyList<ProdutoVendidoDto>> ConsultarProdutosVendidosAsync(DateTime inicio, DateTime fim, int? idProduto = null, int? idCategoria = null, CancellationToken ct = default);

    Task<IReadOnlyList<EstoqueRelatorioDto>> ConsultarEstoqueAsync(int? idProduto = null, int? idCategoria = null, string? situacao = null, CancellationToken ct = default);

    Task<IReadOnlyList<MovimentacaoEstoque>> ConsultarMovimentacoesAsync(DateTime? inicio = null, DateTime? fim = null, int? idProduto = null, int? idUsuario = null, TipoMovimentacaoEstoque? tipo = null, CancellationToken ct = default);

    Task<IReadOnlyList<PedidoCompra>> ConsultarComprasAsync(DateTime? inicio = null, DateTime? fim = null, int? idFornecedor = null, StatusPedidoCompra? status = null, CancellationToken ct = default);

    Task<IReadOnlyList<RecebimentoRelatorioDto>> ConsultarRecebimentosAsync(DateTime inicio, DateTime fim, int? idPedido = null, int? idFornecedor = null, CancellationToken ct = default);

    Task<IReadOnlyList<PagamentoRelatorioDto>> ConsultarPagamentosAsync(DateTime inicio, DateTime fim, FormaPagamento? forma = null, StatusPagamento? status = null, CancellationToken ct = default);

    Task<IReadOnlyList<Cliente>> ConsultarClientesAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default);
}
