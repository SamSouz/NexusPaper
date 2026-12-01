using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IPerfilDao
{
    Task<Perfil?> BuscarPorIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<Perfil>> ListarAsync(CancellationToken ct = default);
}
