using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class ItemPedidoCompra
{
    public int IdItemPedido { get; set; }
    public int IdPedido { get; set; }
    public int IdProduto { get; set; }
    public decimal Quantidade { get; set; }
    public decimal CustoUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
