using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class PromocaoProduto
{
    public int IdPromocao { get; set; }
    public int IdProduto { get; set; }
    public bool Ativo { get; set; } = true;
}
