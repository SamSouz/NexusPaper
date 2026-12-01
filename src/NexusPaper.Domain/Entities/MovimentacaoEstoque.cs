using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class MovimentacaoEstoque
{
    public int IdMovimentacao { get; set; }
    public int IdProduto { get; set; }
    public int IdUsuario { get; set; }
    public int? IdItemVenda { get; set; }
    public int? IdItemRecebimento { get; set; }
    public TipoMovimentacaoEstoque Tipo { get; set; }
    public decimal Quantidade { get; set; }
    public decimal SaldoAnterior { get; set; }
    public decimal SaldoPosterior { get; set; }
    public DateTime DataMovimentacao { get; set; }
    public string? Observacao { get; set; }
}
