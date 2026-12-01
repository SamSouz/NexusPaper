using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IPromocaoDao
{
    Task<Promocao?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default);

    Task<IReadOnlyList<Promocao>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default);

    Task<int> InserirAsync(Promocao item, CancellationToken ct = default);

    Task<int> AtualizarAsync(Promocao item, CancellationToken ct = default);

    Task<IReadOnlyList<Promocao>> ListarVigentesProdutoAsync(int idProduto, DateTime dataUtc, CancellationToken ct = default);

    Task<IReadOnlyList<PromocaoProduto>> ListarVinculosAsync(int idPromocao, CancellationToken ct = default);

    Task<int> SalvarVinculoAsync(PromocaoProduto item, CancellationToken ct = default);

    Task<long> ContarUsosAsync(int idPromocao, CancellationToken ct = default);
}
