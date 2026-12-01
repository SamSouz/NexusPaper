using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class Produto
{
    public int IdProduto { get; set; }
    public int IdCategoria { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? CodigoBarras { get; set; }
    public string Sku { get; set; } = string.Empty;
    public UnidadeMedida UnidadeMedida { get; set; }
    public decimal PrecoCusto { get; set; }
    public decimal PrecoVenda { get; set; }
    public decimal EstoqueMinimo { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; }
    public DateTime AtualizadoEm { get; set; }
}
