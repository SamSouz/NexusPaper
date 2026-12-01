using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IPedidoCompraDao
{
    Task<PedidoCompra?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default);

    Task<IReadOnlyList<PedidoCompra>> ListarAsync(DateTime? inicio = null, DateTime? fim = null, int? idFornecedor = null, StatusPedidoCompra? status = null, CancellationToken ct = default);

    Task<int> InserirAsync(PedidoCompra item, CancellationToken ct = default);

    Task<int> InserirItemAsync(ItemPedidoCompra item, CancellationToken ct = default);

    Task<IReadOnlyList<ItemPedidoCompra>> ListarItensAsync(int idPedido, CancellationToken ct = default);

    Task<int> AtualizarStatusRecebimentoAsync(int id, StatusPedidoCompra statusAnterior, StatusPedidoCompra novoStatus, CancellationToken ct = default);

    Task<int> CancelarAsync(int id, int idUsuario, DateTime dataUtc, string motivo, CancellationToken ct = default);
}
