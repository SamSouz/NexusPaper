using NexusPaper.Domain.Enums;

namespace NexusPaper.Domain.Entities;

public sealed class RecebimentoCompra
{
    public int IdRecebimento { get; set; }
    public int IdPedido { get; set; }
    public int IdUsuario { get; set; }
    public DateTime DataRecebimento { get; set; }
    public string? DocumentoReferencia { get; set; }
    public string? Observacao { get; set; }
}
