using NexusPaper.Application.DTOs;

namespace NexusPaper.Application.Interfaces;

public interface IDatabaseDiagnostics
{
    Task<DiagnosticoBancoDto> ConsultarAsync(CancellationToken ct = default);
}
