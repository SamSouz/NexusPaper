using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class UsuarioDao(MySqlDataSession session) : DaoBase(session), IUsuarioDao
{
    public Task<Usuario?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Usuarios` WHERE `id_usuario` = @id" + LockClause(bloquear), EntityReaders.ReadUsuario, ct, ("@id", id));

    public Task<IReadOnlyList<Usuario>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Usuarios` WHERE (@termo IS NULL OR LOCATE(@termo, `nome`) > 0 OR LOCATE(@termo, `email`) > 0) AND (@ativo IS NULL OR ativo = @ativo) ORDER BY `id_usuario`", EntityReaders.ReadUsuario, ct, ("@termo", termo), ("@ativo", ativo));

    public Task<int> InserirAsync(Usuario item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `Usuarios` (`id_perfil`, `nome`, `email`, `senha_hash`, `ativo`) VALUES (@id_perfil, @nome, @email, @senha_hash, @ativo)", ct, ("@id_perfil", item.IdPerfil), ("@nome", item.Nome), ("@email", item.Email), ("@senha_hash", item.SenhaHash), ("@ativo", item.Ativo));

    public Task<int> AtualizarAsync(Usuario item, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `Usuarios` SET `id_perfil` = @id_perfil, `nome` = @nome, `email` = @email, `ativo` = @ativo WHERE `id_usuario` = @id_usuario", ct, ("@id_perfil", item.IdPerfil), ("@nome", item.Nome), ("@email", item.Email), ("@ativo", item.Ativo), ("@id_usuario", item.IdUsuario));

    public Task<Usuario?> BuscarPorEmailAsync(string email, bool bloquear = false, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Usuarios` WHERE email = @email" + LockClause(bloquear), EntityReaders.ReadUsuario, ct, ("@email", email));

    public Task<int> RedefinirSenhaAsync(int id, string hash, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `Usuarios` SET senha_hash = @hash WHERE id_usuario = @id", ct, ("@id", id), ("@hash", hash));

    // Serializa alteracoes administrativas no mesmo conjunto de usuarios.
    public Task<IReadOnlyList<Usuario>> BloquearUsuariosDoPerfilAsync(int idPerfil, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Usuarios` WHERE id_perfil = @perfil ORDER BY id_usuario" + LockClause(true), EntityReaders.ReadUsuario, ct, ("@perfil", idPerfil));

    public Task<long> ContarAtivosPorPerfilAsync(int idPerfil, CancellationToken ct = default) =>
        ScalarAsync<long>("SELECT COUNT(*) FROM `Usuarios` WHERE id_perfil = @perfil AND ativo = 1", ct, ("@perfil", idPerfil));
}
