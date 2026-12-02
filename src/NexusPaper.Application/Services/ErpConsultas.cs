using NexusPaper.Application.DTOs;
using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
namespace NexusPaper.Application.Services;
public sealed partial class ErpService
{
    public Task<DashboardDados> Dashboard()=>Ler(Permissao.VisualizarDashboard,async(d,u)=>{
        var hoje=UtcLocal(DateTime.UtcNow).Date;var inicio=LocalUtc(hoje);var fim=LocalUtc(hoje.AddDays(1));var k=new List<Indicador>();var dias=new List<DiaVenda>();IReadOnlyList<ProdutoDestaqueDto> top=Array.Empty<ProdutoDestaqueDto>();
        if(u.Perfil!=PerfilAcesso.Estoquista){int? operador=u.Perfil==PerfilAcesso.OperadorCaixa?u.IdUsuario:null;var v=await d.Dashboard.ConsultarVendasAsync(inicio,fim,operador);k.Add(new("Faturamento de hoje",(v?.Faturamento??0).ToString("C2")));k.Add(new("Vendas de hoje",(v?.Quantidade??0).ToString()));for(int i=6;i>=0;i--){var dia=hoje.AddDays(-i);var val=await d.Dashboard.ConsultarVendasAsync(LocalUtc(dia),LocalUtc(dia.AddDays(1)),operador);dias.Add(new(dia.ToString("dd/MM"),val?.Faturamento??0));}}
        if(u.Perfil!=PerfilAcesso.OperadorCaixa){var e=await d.Dashboard.ConsultarEstoqueAsync();k.Add(new("Produtos com saldo",(e?.ComSaldo??0).ToString()));k.Add(new("Estoque baixo",(e?.Baixo??0).ToString()));k.Add(new("Sem estoque",(e?.Zerado??0).ToString()));k.Add(new("Pedidos pendentes",(await d.Dashboard.ContarPedidosPendentesAsync()).ToString()));}
        if(u.Perfil==PerfilAcesso.Administrador){k.Add(new("Clientes ativos",(await d.Dashboard.ContarClientesAtivosAsync()).ToString()));top=await d.Dashboard.ConsultarDestaquesAsync(LocalUtc(hoje.AddDays(-6)),fim);}if(u.Perfil==PerfilAcesso.Estoquista)k.Add(new("Recebimentos de hoje",(await d.Dashboard.ContarRecebimentosAsync(inicio,fim)).ToString()));return new DashboardDados(k,dias,top);});
    public Task<IReadOnlyList<RegistroAuditoria>> Auditoria(DateTime inicio,DateTime fim)=>Ler(Permissao.ConsultarAuditoria,(d,u)=>d.Auditoria.ListarAsync(inicio,fim));
    public Task<object> Relatorio(string tipo,DateTime inicio,DateTime fim)=>Ler<object>(Permissao.ConsultarRelatorios,async(d,u)=>{
        Exigir(inicio<fim,"Período inválido.");switch(tipo){case "Vendas":return await d.Relatorios.ConsultarVendasAsync(inicio,fim);case "Produtos vendidos":return await d.Relatorios.ConsultarProdutosVendidosAsync(inicio,fim);case "Estoque":return await d.Relatorios.ConsultarEstoqueAsync();case "Movimentações":return await d.Relatorios.ConsultarMovimentacoesAsync(inicio,fim);case "Compras":return await d.Relatorios.ConsultarComprasAsync(inicio,fim);case "Recebimentos":return await d.Relatorios.ConsultarRecebimentosAsync(inicio,fim);case "Pagamentos":return await d.Relatorios.ConsultarPagamentosAsync(inicio,fim);case "Clientes":return await d.Relatorios.ConsultarClientesAsync();default:throw new InvalidOperationException("Relatório inválido.");}});
}
