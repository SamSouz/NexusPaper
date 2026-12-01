using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class Estoque
{
    public int IdEstoque { get; set; }
    public int IdProduto { get; set; }
    public decimal QuantidadeAtual { get; set; }
    public DateTime AtualizadoEm { get; set; }
}
