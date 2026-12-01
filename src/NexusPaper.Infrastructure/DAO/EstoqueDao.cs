using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class EstoqueDao(MySqlDataSession session) : DaoBase(session), IEstoqueDao
{
    public Task<Estoque?> BuscarPorProdutoAsync(int idProduto, bool bloquear = false, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Estoque` WHERE id_produto = @idProduto" + LockClause(bloquear), EntityReaders.ReadEstoque, ct, ("@idProduto", idProduto));

    public Task<IReadOnlyList<Estoque>> ListarAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Estoque` ORDER BY id_produto", EntityReaders.ReadEstoque, ct);

    public Task<int> CriarSaldoInicialAsync(int idProduto, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `Estoque` (id_produto, quantidade_atual) VALUES (@idProduto, 0)", ct, ("@idProduto", idProduto));

    public Task<int> AtualizarSaldoAsync(int idProduto, decimal saldoAnterior, decimal saldoPosterior, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `Estoque` SET quantidade_atual = @saldoPosterior WHERE id_produto = @idProduto AND quantidade_atual = @saldoAnterior AND @saldoPosterior >= 0", ct, ("@idProduto", idProduto), ("@saldoAnterior", saldoAnterior), ("@saldoPosterior", saldoPosterior));
}
