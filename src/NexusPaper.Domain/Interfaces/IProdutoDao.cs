using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IProdutoDao
{
    Task<Produto?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default);

    Task<IReadOnlyList<Produto>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default);

    Task<int> InserirAsync(Produto item, CancellationToken ct = default);

    Task<int> AtualizarAsync(Produto item, CancellationToken ct = default);

    Task<Produto?> BuscarPorSkuAsync(string sku, CancellationToken ct = default);

    Task<Produto?> BuscarPorCodigoBarrasAsync(string codigo, CancellationToken ct = default);
}
