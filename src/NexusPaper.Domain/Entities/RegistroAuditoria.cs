using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class RegistroAuditoria
{
    public int IdAuditoria { get; set; }
    public int IdUsuario { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string Entidade { get; set; } = string.Empty;
    public string? IdRegistro { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataHora { get; set; }
}
