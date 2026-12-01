using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class FornecedorDao(MySqlDataSession session) : DaoBase(session), IFornecedorDao
{
    public Task<Fornecedor?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Fornecedores` WHERE `id_fornecedor` = @id" + LockClause(bloquear), EntityReaders.ReadFornecedor, ct, ("@id", id));

    public Task<IReadOnlyList<Fornecedor>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Fornecedores` WHERE (@termo IS NULL OR LOCATE(@termo, `razao_social`) > 0 OR LOCATE(@termo, `nome_fantasia`) > 0 OR LOCATE(@termo, `cnpj`) > 0) AND (@ativo IS NULL OR ativo = @ativo) ORDER BY `id_fornecedor`", EntityReaders.ReadFornecedor, ct, ("@termo", termo), ("@ativo", ativo));

    public Task<int> InserirAsync(Fornecedor item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `Fornecedores` (`razao_social`, `nome_fantasia`, `cnpj`, `telefone`, `email`, `endereco`, `ativo`) VALUES (@razao_social, @nome_fantasia, @cnpj, @telefone, @email, @endereco, @ativo)", ct, ("@razao_social", item.RazaoSocial), ("@nome_fantasia", item.NomeFantasia), ("@cnpj", item.Cnpj), ("@telefone", item.Telefone), ("@email", item.Email), ("@endereco", item.Endereco), ("@ativo", item.Ativo));

    public Task<int> AtualizarAsync(Fornecedor item, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `Fornecedores` SET `razao_social` = @razao_social, `nome_fantasia` = @nome_fantasia, `cnpj` = @cnpj, `telefone` = @telefone, `email` = @email, `endereco` = @endereco, `ativo` = @ativo WHERE `id_fornecedor` = @id_fornecedor", ct, ("@razao_social", item.RazaoSocial), ("@nome_fantasia", item.NomeFantasia), ("@cnpj", item.Cnpj), ("@telefone", item.Telefone), ("@email", item.Email), ("@endereco", item.Endereco), ("@ativo", item.Ativo), ("@id_fornecedor", item.IdFornecedor));

    public Task<int> ExcluirAsync(int id, CancellationToken ct = default) =>
        ExecuteAsync("DELETE FROM `Fornecedores` WHERE `id_fornecedor` = @id", ct, ("@id", id));
}
