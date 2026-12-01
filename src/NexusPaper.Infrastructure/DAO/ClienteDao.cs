using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class ClienteDao(MySqlDataSession session) : DaoBase(session), IClienteDao
{
    public Task<Cliente?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Clientes` WHERE `id_cliente` = @id" + LockClause(bloquear), EntityReaders.ReadCliente, ct, ("@id", id));

    public Task<IReadOnlyList<Cliente>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Clientes` WHERE (@termo IS NULL OR LOCATE(@termo, `nome`) > 0 OR LOCATE(@termo, `cpf`) > 0) AND (@ativo IS NULL OR ativo = @ativo) ORDER BY `id_cliente`", EntityReaders.ReadCliente, ct, ("@termo", termo), ("@ativo", ativo));

    public Task<int> InserirAsync(Cliente item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `Clientes` (`nome`, `cpf`, `telefone`, `email`, `endereco`, `ativo`) VALUES (@nome, @cpf, @telefone, @email, @endereco, @ativo)", ct, ("@nome", item.Nome), ("@cpf", item.Cpf), ("@telefone", item.Telefone), ("@email", item.Email), ("@endereco", item.Endereco), ("@ativo", item.Ativo));

    public Task<int> AtualizarAsync(Cliente item, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `Clientes` SET `nome` = @nome, `cpf` = @cpf, `telefone` = @telefone, `email` = @email, `endereco` = @endereco, `ativo` = @ativo WHERE `id_cliente` = @id_cliente", ct, ("@nome", item.Nome), ("@cpf", item.Cpf), ("@telefone", item.Telefone), ("@email", item.Email), ("@endereco", item.Endereco), ("@ativo", item.Ativo), ("@id_cliente", item.IdCliente));

    public Task<int> ExcluirAsync(int id, CancellationToken ct = default) =>
        ExecuteAsync("DELETE FROM `Clientes` WHERE `id_cliente` = @id", ct, ("@id", id));
}
