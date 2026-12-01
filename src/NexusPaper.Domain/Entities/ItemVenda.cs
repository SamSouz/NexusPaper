using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class ItemVenda
{
    public int IdItemVenda { get; set; }
    public int IdVenda { get; set; }
    public int IdProduto { get; set; }
    public int? IdPromocao { get; set; }
    public decimal Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Desconto { get; set; }
    public decimal TotalItem { get; set; }
}
