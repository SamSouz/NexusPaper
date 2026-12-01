using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IClienteDao
{
    Task<Cliente?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default);

    Task<IReadOnlyList<Cliente>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default);

    Task<int> InserirAsync(Cliente item, CancellationToken ct = default);

    Task<int> AtualizarAsync(Cliente item, CancellationToken ct = default);

    Task<int> ExcluirAsync(int id, CancellationToken ct = default);
}
