using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class VendaDao(MySqlDataSession session) : DaoBase(session), IVendaDao
{
    public Task<Venda?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Vendas` WHERE id_venda = @id" + LockClause(bloquear), EntityReaders.ReadVenda, ct, ("@id", id));

    public Task<IReadOnlyList<Venda>> ListarAsync(DateTime? inicio = null, DateTime? fim = null, int? idUsuario = null, int? idCliente = null, StatusVenda? status = null, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Vendas` WHERE (@inicio IS NULL OR data_venda >= @inicio) AND (@fim IS NULL OR data_venda < @fim) AND (@idUsuario IS NULL OR id_usuario = @idUsuario) AND (@idCliente IS NULL OR id_cliente = @idCliente) AND (@status IS NULL OR status = @status) ORDER BY data_venda DESC, id_venda DESC", EntityReaders.ReadVenda, ct, ("@inicio", inicio), ("@fim", fim), ("@idUsuario", idUsuario), ("@idCliente", idCliente), ("@status", status));

    public Task<int> InserirAsync(Venda item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `Vendas` (`id_cliente`, `id_usuario`, `data_venda`, `subtotal`, `desconto`, `total`, `status`) VALUES (@id_cliente, @id_usuario, @data_venda, @subtotal, @desconto, @total, @status)", ct, ("@id_cliente", item.IdCliente), ("@id_usuario", item.IdUsuario), ("@data_venda", item.DataVenda), ("@subtotal", item.Subtotal), ("@desconto", item.Desconto), ("@total", item.Total), ("@status", item.Status));

    public Task<int> InserirItemAsync(ItemVenda item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `ItensVenda` (`id_venda`, `id_produto`, `id_promocao`, `quantidade`, `preco_unitario`, `subtotal`, `desconto`, `total_item`) VALUES (@id_venda, @id_produto, @id_promocao, @quantidade, @preco_unitario, @subtotal, @desconto, @total_item)", ct, ("@id_venda", item.IdVenda), ("@id_produto", item.IdProduto), ("@id_promocao", item.IdPromocao), ("@quantidade", item.Quantidade), ("@preco_unitario", item.PrecoUnitario), ("@subtotal", item.Subtotal), ("@desconto", item.Desconto), ("@total_item", item.TotalItem));

    public Task<IReadOnlyList<ItemVenda>> ListarItensAsync(int idVenda, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `ItensVenda` WHERE id_venda = @idVenda ORDER BY id_item_venda", EntityReaders.ReadItemVenda, ct, ("@idVenda", idVenda));

    public Task<int> CancelarAsync(int id, int idUsuario, DateTime dataUtc, string motivo, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `Vendas` SET status = 'CANCELADA', cancelado_por = @idUsuario, cancelado_em = @dataUtc, motivo_cancelamento = @motivo WHERE id_venda = @id AND status = 'FINALIZADA'", ct, ("@id", id), ("@idUsuario", idUsuario), ("@dataUtc", dataUtc), ("@motivo", motivo));
}
