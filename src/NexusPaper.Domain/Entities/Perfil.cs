using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class Perfil
{
    public int IdPerfil { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
}
