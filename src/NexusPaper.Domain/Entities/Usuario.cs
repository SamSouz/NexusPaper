using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class Usuario
{
    public int IdUsuario { get; set; }
    public int IdPerfil { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; }
    public DateTime AtualizadoEm { get; set; }
}
