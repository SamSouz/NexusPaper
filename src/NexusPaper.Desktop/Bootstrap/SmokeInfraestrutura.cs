using NexusPaper.Application.Interfaces;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Desktop.Bootstrap;

internal static class SmokeInfraestrutura
{
    internal static async Task<int> VerificarAsync(IDataSession dados)
    {
        // Leitura apenas. A massa demonstrativa permite exercitar todos os mapeamentos.
        int daos = 0;
        await dados.Perfis.ListarAsync(); daos++;
        await dados.Usuarios.BuscarPorEmailAsync("admin@nexus.example"); daos++;
        await dados.Clientes.ListarAsync(); daos++;
        await dados.Categorias.ListarAsync(); daos++;
        var produtos = await dados.Produtos.ListarAsync(); daos++;
        await dados.Fornecedores.ListarAsync(); daos++;
        await dados.FornecedorProdutos.ListarAsync(); daos++;
        var vendas = await dados.Vendas.ListarAsync(); daos++;
        int idVenda = vendas.FirstOrDefault()?.IdVenda ?? 0;
        await dados.Vendas.ListarItensAsync(idVenda);
        await dados.Pagamentos.ListarPorVendaAsync(idVenda); daos++;
        await dados.Estoque.ListarAsync(); daos++;
        await dados.MovimentacoesEstoque.ListarAsync(); daos++;
        var pedidos = await dados.PedidosCompra.ListarAsync(); daos++;
        int idPedido = pedidos.FirstOrDefault()?.IdPedido ?? 0;
        await dados.PedidosCompra.ListarItensAsync(idPedido);
        // Escolhe um pedido recebido ou parcialmente recebido para testar os itens.
        int idRecebido = pedidos.FirstOrDefault(p => p.Status is StatusPedidoCompra.Recebido or StatusPedidoCompra.ParcialmenteRecebido)?.IdPedido ?? 0;
        var recebimentos = await dados.RecebimentosCompra.ListarPorPedidoAsync(idRecebido); daos++;
        await dados.RecebimentosCompra.ListarItensAsync(recebimentos.FirstOrDefault()?.IdRecebimento ?? 0);
        var promocoes = await dados.Promocoes.ListarAsync(); daos++;
        await dados.Promocoes.ListarVinculosAsync(promocoes.FirstOrDefault()?.IdPromocao ?? 0);
        await dados.Auditoria.ListarAsync(); daos++;
        await dados.Dashboard.ConsultarEstoqueAsync(); daos++;
        await dados.Relatorios.ConsultarEstoqueAsync(); daos++;
        return daos;
    }
}
