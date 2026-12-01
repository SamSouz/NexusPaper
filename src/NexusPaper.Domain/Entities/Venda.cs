using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class Venda
{
    public int IdVenda { get; set; }
    public int? IdCliente { get; set; }
    public int IdUsuario { get; set; }
    public DateTime DataVenda { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Desconto { get; set; }
    public decimal Total { get; set; }
    public StatusVenda Status { get; set; }
    public DateTime? CanceladoEm { get; set; }
    public int? CanceladoPor { get; set; }
    public string? MotivoCancelamento { get; set; }
}
