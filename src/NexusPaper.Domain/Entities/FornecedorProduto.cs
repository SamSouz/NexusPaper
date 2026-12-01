using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class FornecedorProduto
{
    public int IdFornecedor { get; set; }
    public int IdProduto { get; set; }
    public string? CodigoFornecedor { get; set; }
    public decimal? CustoAtual { get; set; }
    public bool Ativo { get; set; } = true;
}
