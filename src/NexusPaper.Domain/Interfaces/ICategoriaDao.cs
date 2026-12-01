using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface ICategoriaDao
{
    Task<Categoria?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default);

    Task<IReadOnlyList<Categoria>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default);

    Task<int> InserirAsync(Categoria item, CancellationToken ct = default);

    Task<int> AtualizarAsync(Categoria item, CancellationToken ct = default);

    Task<int> ExcluirAsync(int id, CancellationToken ct = default);
}
