using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IFornecedorDao
{
    Task<Fornecedor?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default);

    Task<IReadOnlyList<Fornecedor>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default);

    Task<int> InserirAsync(Fornecedor item, CancellationToken ct = default);

    Task<int> AtualizarAsync(Fornecedor item, CancellationToken ct = default);

    Task<int> ExcluirAsync(int id, CancellationToken ct = default);
}
