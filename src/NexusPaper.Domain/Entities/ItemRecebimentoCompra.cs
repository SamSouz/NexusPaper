using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class ItemRecebimentoCompra
{
    public int IdItemRecebimento { get; set; }
    public int IdRecebimento { get; set; }
    public int IdItemPedido { get; set; }
    public int IdPedido { get; set; }
    public int IdProduto { get; set; }
    public decimal QuantidadeRecebida { get; set; }
}
