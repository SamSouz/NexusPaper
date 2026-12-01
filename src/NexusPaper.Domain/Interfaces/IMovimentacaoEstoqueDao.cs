using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IMovimentacaoEstoqueDao
{
    Task<int> InserirAsync(MovimentacaoEstoque item, CancellationToken ct = default);

    Task<IReadOnlyList<MovimentacaoEstoque>> ListarAsync(DateTime? inicio = null, DateTime? fim = null, int? idProduto = null, TipoMovimentacaoEstoque? tipo = null, int? idUsuario = null, CancellationToken ct = default);
}
