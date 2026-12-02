using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
namespace NexusPaper.Application.DTOs;
public sealed record UsuarioLista(int IdUsuario,int IdPerfil,string Nome,string Email,bool Ativo);
public sealed record ProdutoPdv(int IdProduto,string Sku,string Nome,UnidadeMedida UnidadeMedida,decimal PrecoVenda,decimal Saldo);
public sealed record LinhaCarrinho(int IdProduto,string Nome,UnidadeMedida Unidade,decimal Quantidade,decimal PrecoUnitario,decimal Subtotal,decimal Desconto,decimal Total,int? IdPromocao);
public sealed record CotacaoVenda(IReadOnlyList<LinhaCarrinho> Itens){public decimal Subtotal=>Itens.Sum(x=>x.Subtotal);public decimal Desconto=>Itens.Sum(x=>x.Desconto);public decimal Total=>Itens.Sum(x=>x.Total);}
public sealed record PagamentoEntrada(decimal Pix,decimal Credito,decimal Debito,decimal DinheiroRecebido);
public sealed record VendaDetalhe(Venda Venda,IReadOnlyList<ItemVenda> Itens,IReadOnlyList<Pagamento> Pagamentos);
public sealed record CompraEntrada(int IdProduto,decimal Quantidade,decimal Custo);
public sealed record CompraProduto(int IdProduto,string Nome,UnidadeMedida Unidade,decimal Custo);
public sealed record PedidoLinha(int IdItemPedido,int IdProduto,string Produto,UnidadeMedida Unidade,decimal Quantidade,decimal Recebido,decimal Custo){public decimal Pendente=>Quantidade-Recebido;}
public sealed record PedidoDetalhe(PedidoCompra Pedido,IReadOnlyList<PedidoLinha> Itens,IReadOnlyList<RecebimentoCompra> Recebimentos);
public sealed record Indicador(string Nome,string Valor);
public sealed record DiaVenda(string Dia,decimal Faturamento);
public sealed record DashboardDados(IReadOnlyList<Indicador> Indicadores,IReadOnlyList<DiaVenda> Dias,IReadOnlyList<ProdutoDestaqueDto> Destaques);
