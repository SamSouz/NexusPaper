using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Application.DTOs;

namespace NexusPaper.Application.Interfaces;

public interface IDashboardDao
{
    Task<VendasIndicadoresDto?> ConsultarVendasAsync(DateTime inicio, DateTime fim, int? idUsuario = null, CancellationToken ct = default);

    Task<EstoqueIndicadoresDto?> ConsultarEstoqueAsync(CancellationToken ct = default);

    Task<long> ContarPedidosPendentesAsync(CancellationToken ct = default);

    Task<long> ContarClientesAtivosAsync(CancellationToken ct = default);

    Task<long> ContarRecebimentosAsync(DateTime inicio, DateTime fim, CancellationToken ct = default);

    Task<IReadOnlyList<ProdutoDestaqueDto>> ConsultarDestaquesAsync(DateTime inicio, DateTime fim, CancellationToken ct = default);
}
