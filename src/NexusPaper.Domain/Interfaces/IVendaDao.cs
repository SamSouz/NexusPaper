using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IVendaDao
{
    Task<Venda?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default);

    Task<IReadOnlyList<Venda>> ListarAsync(DateTime? inicio = null, DateTime? fim = null, int? idUsuario = null, int? idCliente = null, StatusVenda? status = null, CancellationToken ct = default);

    Task<int> InserirAsync(Venda item, CancellationToken ct = default);

    Task<int> InserirItemAsync(ItemVenda item, CancellationToken ct = default);

    Task<IReadOnlyList<ItemVenda>> ListarItensAsync(int idVenda, CancellationToken ct = default);

    Task<int> CancelarAsync(int id, int idUsuario, DateTime dataUtc, string motivo, CancellationToken ct = default);
}
