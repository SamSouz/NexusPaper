using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class PerfilDao(MySqlDataSession session) : DaoBase(session), IPerfilDao
{
    public Task<Perfil?> BuscarPorIdAsync(int id, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Perfis` WHERE id_perfil = @id", EntityReaders.ReadPerfil, ct, ("@id", id));

    public Task<IReadOnlyList<Perfil>> ListarAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Perfis` ORDER BY id_perfil", EntityReaders.ReadPerfil, ct);
}
