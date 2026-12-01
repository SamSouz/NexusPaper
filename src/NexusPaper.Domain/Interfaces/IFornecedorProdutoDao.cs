using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IFornecedorProdutoDao
{
    Task<FornecedorProduto?> BuscarAsync(int idFornecedor, int idProduto, bool bloquear = false, CancellationToken ct = default);

    Task<IReadOnlyList<FornecedorProduto>> ListarAsync(int? idFornecedor = null, int? idProduto = null, bool? ativo = null, CancellationToken ct = default);

    Task<int> SalvarVinculoAsync(FornecedorProduto item, CancellationToken ct = default);

    Task<int> InativarVinculoAsync(int idFornecedor, int idProduto, CancellationToken ct = default);
}
