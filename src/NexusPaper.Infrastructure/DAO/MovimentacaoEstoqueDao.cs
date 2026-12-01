using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class MovimentacaoEstoqueDao(MySqlDataSession session) : DaoBase(session), IMovimentacaoEstoqueDao
{
    public Task<int> InserirAsync(MovimentacaoEstoque item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `MovimentacoesEstoque` (`id_produto`, `id_usuario`, `id_item_venda`, `id_item_recebimento`, `tipo`, `quantidade`, `saldo_anterior`, `saldo_posterior`, `data_movimentacao`, `observacao`) VALUES (@id_produto, @id_usuario, @id_item_venda, @id_item_recebimento, @tipo, @quantidade, @saldo_anterior, @saldo_posterior, @data_movimentacao, @observacao)", ct, ("@id_produto", item.IdProduto), ("@id_usuario", item.IdUsuario), ("@id_item_venda", item.IdItemVenda), ("@id_item_recebimento", item.IdItemRecebimento), ("@tipo", item.Tipo), ("@quantidade", item.Quantidade), ("@saldo_anterior", item.SaldoAnterior), ("@saldo_posterior", item.SaldoPosterior), ("@data_movimentacao", item.DataMovimentacao), ("@observacao", item.Observacao));

    public Task<IReadOnlyList<MovimentacaoEstoque>> ListarAsync(DateTime? inicio = null, DateTime? fim = null, int? idProduto = null, TipoMovimentacaoEstoque? tipo = null, int? idUsuario = null, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `MovimentacoesEstoque` WHERE (@inicio IS NULL OR data_movimentacao >= @inicio) AND (@fim IS NULL OR data_movimentacao < @fim) AND (@idProduto IS NULL OR id_produto = @idProduto) AND (@tipo IS NULL OR tipo = @tipo) AND (@idUsuario IS NULL OR id_usuario = @idUsuario) ORDER BY data_movimentacao DESC, id_movimentacao DESC", EntityReaders.ReadMovimentacaoEstoque, ct, ("@inicio", inicio), ("@fim", fim), ("@idProduto", idProduto), ("@tipo", tipo), ("@idUsuario", idUsuario));
}
