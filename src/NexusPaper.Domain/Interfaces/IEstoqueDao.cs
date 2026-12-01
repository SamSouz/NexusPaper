using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IEstoqueDao
{
    Task<Estoque?> BuscarPorProdutoAsync(int idProduto, bool bloquear = false, CancellationToken ct = default);

    Task<IReadOnlyList<Estoque>> ListarAsync(CancellationToken ct = default);

    Task<int> CriarSaldoInicialAsync(int idProduto, CancellationToken ct = default);

    Task<int> AtualizarSaldoAsync(int idProduto, decimal saldoAnterior, decimal saldoPosterior, CancellationToken ct = default);
}
