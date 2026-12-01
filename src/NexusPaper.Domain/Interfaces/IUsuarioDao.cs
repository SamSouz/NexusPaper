using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IUsuarioDao
{
    Task<Usuario?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default);

    Task<IReadOnlyList<Usuario>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default);

    Task<int> InserirAsync(Usuario item, CancellationToken ct = default);

    Task<int> AtualizarAsync(Usuario item, CancellationToken ct = default);

    Task<Usuario?> BuscarPorEmailAsync(string email, bool bloquear = false, CancellationToken ct = default);

    Task<int> RedefinirSenhaAsync(int id, string hash, CancellationToken ct = default);

    Task<IReadOnlyList<Usuario>> BloquearUsuariosDoPerfilAsync(int idPerfil, CancellationToken ct = default);

    Task<long> ContarAtivosPorPerfilAsync(int idPerfil, CancellationToken ct = default);
}
