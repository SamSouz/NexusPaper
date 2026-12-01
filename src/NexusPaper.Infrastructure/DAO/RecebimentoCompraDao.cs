using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class RecebimentoCompraDao(MySqlDataSession session) : DaoBase(session), IRecebimentoCompraDao
{
    public Task<int> InserirAsync(RecebimentoCompra item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `RecebimentosCompra` (`id_pedido`, `id_usuario`, `data_recebimento`, `documento_referencia`, `observacao`) VALUES (@id_pedido, @id_usuario, @data_recebimento, @documento_referencia, @observacao)", ct, ("@id_pedido", item.IdPedido), ("@id_usuario", item.IdUsuario), ("@data_recebimento", item.DataRecebimento), ("@documento_referencia", item.DocumentoReferencia), ("@observacao", item.Observacao));

    public Task<int> InserirItemAsync(ItemRecebimentoCompra item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `ItensRecebimentoCompra` (`id_recebimento`, `id_item_pedido`, `id_pedido`, `id_produto`, `quantidade_recebida`) VALUES (@id_recebimento, @id_item_pedido, @id_pedido, @id_produto, @quantidade_recebida)", ct, ("@id_recebimento", item.IdRecebimento), ("@id_item_pedido", item.IdItemPedido), ("@id_pedido", item.IdPedido), ("@id_produto", item.IdProduto), ("@quantidade_recebida", item.QuantidadeRecebida));

    public Task<IReadOnlyList<RecebimentoCompra>> ListarPorPedidoAsync(int idPedido, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `RecebimentosCompra` WHERE id_pedido = @idPedido ORDER BY data_recebimento, id_recebimento", EntityReaders.ReadRecebimentoCompra, ct, ("@idPedido", idPedido));

    public Task<IReadOnlyList<ItemRecebimentoCompra>> ListarItensAsync(int idRecebimento, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `ItensRecebimentoCompra` WHERE id_recebimento = @idRecebimento ORDER BY id_item_recebimento", EntityReaders.ReadItemRecebimentoCompra, ct, ("@idRecebimento", idRecebimento));

    public Task<decimal> SomarRecebidoAsync(int idItemPedido, CancellationToken ct = default) =>
        ScalarAsync<decimal>("SELECT COALESCE(SUM(quantidade_recebida),0) FROM `ItensRecebimentoCompra` WHERE id_item_pedido = @idItemPedido", ct, ("@idItemPedido", idItemPedido));
}
