using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Application.DTOs;
using NexusPaper.Application.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class DashboardDao(MySqlDataSession session) : DaoBase(session), IDashboardDao
{
    public Task<VendasIndicadoresDto?> ConsultarVendasAsync(DateTime inicio, DateTime fim, int? idUsuario = null, CancellationToken ct = default) =>
        FindAsync("SELECT COUNT(*) quantidade, COALESCE(SUM(total),0) faturamento FROM `Vendas` WHERE status = 'FINALIZADA' AND data_venda >= @inicio AND data_venda < @fim AND (@idUsuario IS NULL OR id_usuario = @idUsuario)", r => new VendasIndicadoresDto(DbValue.Read<long>(r, "quantidade"), DbValue.Read<decimal>(r, "faturamento")), ct, ("@inicio", inicio), ("@fim", fim), ("@idUsuario", idUsuario));

    public Task<EstoqueIndicadoresDto?> ConsultarEstoqueAsync(CancellationToken ct = default) =>
        FindAsync("SELECT COUNT(CASE WHEN e.quantidade_atual > 0 THEN 1 END) com_saldo, COUNT(CASE WHEN e.quantidade_atual > 0 AND e.quantidade_atual <= p.estoque_minimo THEN 1 END) baixo, COUNT(CASE WHEN e.quantidade_atual = 0 THEN 1 END) zerado FROM `Estoque` e JOIN `Produtos` p ON p.id_produto = e.id_produto WHERE p.ativo = 1", r => new EstoqueIndicadoresDto(DbValue.Read<long>(r, "com_saldo"), DbValue.Read<long>(r, "baixo"), DbValue.Read<long>(r, "zerado")), ct);

    public Task<long> ContarPedidosPendentesAsync(CancellationToken ct = default) =>
        ScalarAsync<long>("SELECT COUNT(*) FROM `PedidosCompra` WHERE status IN ('ABERTO','PARCIALMENTE_RECEBIDO')", ct);

    public Task<long> ContarClientesAtivosAsync(CancellationToken ct = default) =>
        ScalarAsync<long>("SELECT COUNT(*) FROM `Clientes` WHERE ativo = 1", ct);

    public Task<long> ContarRecebimentosAsync(DateTime inicio, DateTime fim, CancellationToken ct = default) =>
        ScalarAsync<long>("SELECT COUNT(*) FROM `RecebimentosCompra` WHERE data_recebimento >= @inicio AND data_recebimento < @fim", ct, ("@inicio", inicio), ("@fim", fim));

    public Task<IReadOnlyList<ProdutoDestaqueDto>> ConsultarDestaquesAsync(DateTime inicio, DateTime fim, CancellationToken ct = default) =>
        QueryAsync("SELECT p.id_produto, p.nome, SUM(i.total_item) faturamento FROM `ItensVenda` i JOIN `Vendas` v ON v.id_venda=i.id_venda JOIN `Produtos` p ON p.id_produto=i.id_produto WHERE v.status='FINALIZADA' AND v.data_venda >= @inicio AND v.data_venda < @fim GROUP BY p.id_produto,p.nome ORDER BY faturamento DESC,p.id_produto LIMIT 5", r => new ProdutoDestaqueDto(DbValue.Read<int>(r, "id_produto"), DbValue.Read<string>(r, "nome"), DbValue.Read<decimal>(r, "faturamento")), ct, ("@inicio", inicio), ("@fim", fim));
}
