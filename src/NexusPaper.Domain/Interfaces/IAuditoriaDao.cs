using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Interfaces;

public interface IAuditoriaDao
{
    Task<int> InserirAsync(RegistroAuditoria item, CancellationToken ct = default);

    Task<IReadOnlyList<RegistroAuditoria>> ListarAsync(DateTime? inicio = null, DateTime? fim = null, int? idUsuario = null, string? acao = null, string? entidade = null, CancellationToken ct = default);
}
