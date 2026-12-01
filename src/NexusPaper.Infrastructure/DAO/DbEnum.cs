using NexusPaper.Domain.Enums;

namespace NexusPaper.Infrastructure.DAO;

internal static class DbEnum
{
    private static readonly Dictionary<Enum, string> Valores = new()
    {
        [FormaPagamento.Dinheiro] = "DINHEIRO",
        [FormaPagamento.Pix] = "PIX",
        [FormaPagamento.CartaoCredito] = "CARTAO_CREDITO",
        [FormaPagamento.CartaoDebito] = "CARTAO_DEBITO",
        [PerfilAcesso.Administrador] = "ADMINISTRADOR",
        [PerfilAcesso.OperadorCaixa] = "OPERADOR_CAIXA",
        [PerfilAcesso.Estoquista] = "ESTOQUISTA",
        [StatusPagamento.Confirmado] = "CONFIRMADO",
        [StatusPagamento.Estornado] = "ESTORNADO",
        [StatusPedidoCompra.Aberto] = "ABERTO",
        [StatusPedidoCompra.ParcialmenteRecebido] = "PARCIALMENTE_RECEBIDO",
        [StatusPedidoCompra.Recebido] = "RECEBIDO",
        [StatusPedidoCompra.Cancelado] = "CANCELADO",
        [StatusVenda.Finalizada] = "FINALIZADA",
        [StatusVenda.Cancelada] = "CANCELADA",
        [TipoDesconto.Percentual] = "PERCENTUAL",
        [TipoDesconto.Fixo] = "FIXO",
        [TipoMovimentacaoEstoque.EntradaCompra] = "ENTRADA_COMPRA",
        [TipoMovimentacaoEstoque.SaidaVenda] = "SAIDA_VENDA",
        [TipoMovimentacaoEstoque.EstornoVenda] = "ESTORNO_VENDA",
        [TipoMovimentacaoEstoque.AjusteEntrada] = "AJUSTE_ENTRADA",
        [TipoMovimentacaoEstoque.AjusteSaida] = "AJUSTE_SAIDA",
        [UnidadeMedida.UN] = "UN",
        [UnidadeMedida.CX] = "CX",
        [UnidadeMedida.PCT] = "PCT",
        [UnidadeMedida.M] = "M",
        [UnidadeMedida.KG] = "KG",
    };

    public static string Format(Enum value) => Valores.TryGetValue(value, out var text)
        ? text : throw new ArgumentOutOfRangeException(nameof(value));

    public static T Parse<T>(string text) where T : struct, Enum
    {
        foreach (var pair in Valores)
            if (pair.Key is T value && pair.Value == text) return value;
        throw new InvalidOperationException($"Valor inesperado de {typeof(T).Name} no banco.");
    }
}
