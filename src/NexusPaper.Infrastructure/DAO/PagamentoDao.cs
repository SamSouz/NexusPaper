using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class PagamentoDao(MySqlDataSession session) : DaoBase(session), IPagamentoDao
{
    public Task<int> InserirAsync(Pagamento item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `Pagamentos` (`id_venda`, `forma_pagamento`, `valor`, `valor_recebido`, `troco`, `data_pagamento`, `status`) VALUES (@id_venda, @forma_pagamento, @valor, @valor_recebido, @troco, @data_pagamento, @status)", ct, ("@id_venda", item.IdVenda), ("@forma_pagamento", item.FormaPagamento), ("@valor", item.Valor), ("@valor_recebido", item.ValorRecebido), ("@troco", item.Troco), ("@data_pagamento", item.DataPagamento), ("@status", item.Status));

    public Task<IReadOnlyList<Pagamento>> ListarPorVendaAsync(int idVenda, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Pagamentos` WHERE id_venda = @idVenda ORDER BY id_pagamento", EntityReaders.ReadPagamento, ct, ("@idVenda", idVenda));

    public Task<int> EstornarPorVendaAsync(int idVenda, DateTime dataUtc, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `Pagamentos` SET status = 'ESTORNADO', estornado_em = @dataUtc WHERE id_venda = @idVenda AND status = 'CONFIRMADO'", ct, ("@idVenda", idVenda), ("@dataUtc", dataUtc));
}
