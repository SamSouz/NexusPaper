using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IPagamentoDao
{
    Task<int> InserirAsync(Pagamento item, CancellationToken ct = default);

    Task<IReadOnlyList<Pagamento>> ListarPorVendaAsync(int idVenda, CancellationToken ct = default);

    Task<int> EstornarPorVendaAsync(int idVenda, DateTime dataUtc, CancellationToken ct = default);
}
