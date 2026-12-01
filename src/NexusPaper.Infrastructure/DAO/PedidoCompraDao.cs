using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class PedidoCompraDao(MySqlDataSession session) : DaoBase(session), IPedidoCompraDao
{
    public Task<PedidoCompra?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `PedidosCompra` WHERE id_pedido = @id" + LockClause(bloquear), EntityReaders.ReadPedidoCompra, ct, ("@id", id));

    public Task<IReadOnlyList<PedidoCompra>> ListarAsync(DateTime? inicio = null, DateTime? fim = null, int? idFornecedor = null, StatusPedidoCompra? status = null, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `PedidosCompra` WHERE (@inicio IS NULL OR data_pedido >= @inicio) AND (@fim IS NULL OR data_pedido < @fim) AND (@idFornecedor IS NULL OR id_fornecedor = @idFornecedor) AND (@status IS NULL OR status = @status) ORDER BY data_pedido DESC, id_pedido DESC", EntityReaders.ReadPedidoCompra, ct, ("@inicio", inicio), ("@fim", fim), ("@idFornecedor", idFornecedor), ("@status", status));

    public Task<int> InserirAsync(PedidoCompra item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `PedidosCompra` (`id_fornecedor`, `id_usuario`, `data_pedido`, `data_previsao`, `status`, `valor_total`, `observacao`) VALUES (@id_fornecedor, @id_usuario, @data_pedido, @data_previsao, @status, @valor_total, @observacao)", ct, ("@id_fornecedor", item.IdFornecedor), ("@id_usuario", item.IdUsuario), ("@data_pedido", item.DataPedido), ("@data_previsao", item.DataPrevisao), ("@status", item.Status), ("@valor_total", item.ValorTotal), ("@observacao", item.Observacao));

    public Task<int> InserirItemAsync(ItemPedidoCompra item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `ItensPedidoCompra` (`id_pedido`, `id_produto`, `quantidade`, `custo_unitario`, `subtotal`) VALUES (@id_pedido, @id_produto, @quantidade, @custo_unitario, @subtotal)", ct, ("@id_pedido", item.IdPedido), ("@id_produto", item.IdProduto), ("@quantidade", item.Quantidade), ("@custo_unitario", item.CustoUnitario), ("@subtotal", item.Subtotal));

    public Task<IReadOnlyList<ItemPedidoCompra>> ListarItensAsync(int idPedido, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `ItensPedidoCompra` WHERE id_pedido = @idPedido ORDER BY id_item_pedido", EntityReaders.ReadItemPedidoCompra, ct, ("@idPedido", idPedido));

    public Task<int> AtualizarStatusRecebimentoAsync(int id, StatusPedidoCompra statusAnterior, StatusPedidoCompra novoStatus, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `PedidosCompra` SET status = @novoStatus WHERE id_pedido = @id AND status = @statusAnterior AND status IN ('ABERTO','PARCIALMENTE_RECEBIDO') AND @novoStatus IN ('PARCIALMENTE_RECEBIDO','RECEBIDO')", ct, ("@id", id), ("@statusAnterior", statusAnterior), ("@novoStatus", novoStatus));

    public Task<int> CancelarAsync(int id, int idUsuario, DateTime dataUtc, string motivo, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `PedidosCompra` SET status = 'CANCELADO', cancelado_por = @idUsuario, cancelado_em = @dataUtc, motivo_cancelamento = @motivo WHERE id_pedido = @id AND status = 'ABERTO' AND NOT EXISTS (SELECT 1 FROM `RecebimentosCompra` r WHERE r.id_pedido = @id)", ct, ("@id", id), ("@idUsuario", idUsuario), ("@dataUtc", dataUtc), ("@motivo", motivo));
}
