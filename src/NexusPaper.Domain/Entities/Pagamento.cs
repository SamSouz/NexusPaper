using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class Pagamento
{
    public int IdPagamento { get; set; }
    public int IdVenda { get; set; }
    public FormaPagamento FormaPagamento { get; set; }
    public decimal Valor { get; set; }
    public decimal? ValorRecebido { get; set; }
    public decimal? Troco { get; set; }
    public DateTime DataPagamento { get; set; }
    public StatusPagamento Status { get; set; }
    public DateTime? EstornadoEm { get; set; }
}
