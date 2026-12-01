using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class FornecedorProdutoDao(MySqlDataSession session) : DaoBase(session), IFornecedorProdutoDao
{
    public Task<FornecedorProduto?> BuscarAsync(int idFornecedor, int idProduto, bool bloquear = false, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `FornecedorProduto` WHERE id_fornecedor = @idFornecedor AND id_produto = @idProduto" + LockClause(bloquear), EntityReaders.ReadFornecedorProduto, ct, ("@idFornecedor", idFornecedor), ("@idProduto", idProduto));

    public Task<IReadOnlyList<FornecedorProduto>> ListarAsync(int? idFornecedor = null, int? idProduto = null, bool? ativo = null, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `FornecedorProduto` WHERE (@idFornecedor IS NULL OR id_fornecedor = @idFornecedor) AND (@idProduto IS NULL OR id_produto = @idProduto) AND (@ativo IS NULL OR ativo = @ativo) ORDER BY id_fornecedor, id_produto", EntityReaders.ReadFornecedorProduto, ct, ("@idFornecedor", idFornecedor), ("@idProduto", idProduto), ("@ativo", ativo));

    public Task<int> SalvarVinculoAsync(FornecedorProduto item, CancellationToken ct = default) =>
        ExecuteAsync("INSERT INTO `FornecedorProduto` (id_fornecedor,id_produto,codigo_fornecedor,custo_atual,ativo) VALUES (@fornecedor,@produto,@codigo,@custo,@ativo) ON DUPLICATE KEY UPDATE codigo_fornecedor = @codigo, custo_atual = @custo, ativo = @ativo", ct, ("@fornecedor", item.IdFornecedor), ("@produto", item.IdProduto), ("@codigo", item.CodigoFornecedor), ("@custo", item.CustoAtual), ("@ativo", item.Ativo));

    public Task<int> InativarVinculoAsync(int idFornecedor, int idProduto, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `FornecedorProduto` SET ativo = 0 WHERE id_fornecedor = @idFornecedor AND id_produto = @idProduto", ct, ("@idFornecedor", idFornecedor), ("@idProduto", idProduto));
}
