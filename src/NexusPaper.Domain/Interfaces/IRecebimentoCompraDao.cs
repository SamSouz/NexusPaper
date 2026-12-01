using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IRecebimentoCompraDao
{
    Task<int> InserirAsync(RecebimentoCompra item, CancellationToken ct = default);

    Task<int> InserirItemAsync(ItemRecebimentoCompra item, CancellationToken ct = default);

    Task<IReadOnlyList<RecebimentoCompra>> ListarPorPedidoAsync(int idPedido, CancellationToken ct = default);

    Task<IReadOnlyList<ItemRecebimentoCompra>> ListarItensAsync(int idRecebimento, CancellationToken ct = default);

    Task<decimal> SomarRecebidoAsync(int idItemPedido, CancellationToken ct = default);
}
