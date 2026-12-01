using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class Categoria
{
    public int IdCategoria { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Ativo { get; set; } = true;
}
