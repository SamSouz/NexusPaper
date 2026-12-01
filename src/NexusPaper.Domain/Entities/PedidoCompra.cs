using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class PedidoCompra
{
    public int IdPedido { get; set; }
    public int IdFornecedor { get; set; }
    public int IdUsuario { get; set; }
    public DateTime DataPedido { get; set; }
    public DateTime? DataPrevisao { get; set; }
    public StatusPedidoCompra Status { get; set; }
    public decimal ValorTotal { get; set; }
    public string? Observacao { get; set; }
    public DateTime? CanceladoEm { get; set; }
    public int? CanceladoPor { get; set; }
    public string? MotivoCancelamento { get; set; }
}
