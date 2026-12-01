using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class CategoriaDao(MySqlDataSession session) : DaoBase(session), ICategoriaDao
{
    public Task<Categoria?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Categorias` WHERE `id_categoria` = @id" + LockClause(bloquear), EntityReaders.ReadCategoria, ct, ("@id", id));

    public Task<IReadOnlyList<Categoria>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Categorias` WHERE (@termo IS NULL OR LOCATE(@termo, `nome`) > 0) AND (@ativo IS NULL OR ativo = @ativo) ORDER BY `id_categoria`", EntityReaders.ReadCategoria, ct, ("@termo", termo), ("@ativo", ativo));

    public Task<int> InserirAsync(Categoria item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `Categorias` (`nome`, `descricao`, `ativo`) VALUES (@nome, @descricao, @ativo)", ct, ("@nome", item.Nome), ("@descricao", item.Descricao), ("@ativo", item.Ativo));

    public Task<int> AtualizarAsync(Categoria item, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `Categorias` SET `nome` = @nome, `descricao` = @descricao, `ativo` = @ativo WHERE `id_categoria` = @id_categoria", ct, ("@nome", item.Nome), ("@descricao", item.Descricao), ("@ativo", item.Ativo), ("@id_categoria", item.IdCategoria));

    public Task<int> ExcluirAsync(int id, CancellationToken ct = default) =>
        ExecuteAsync("DELETE FROM `Categorias` WHERE `id_categoria` = @id", ct, ("@id", id));
}
