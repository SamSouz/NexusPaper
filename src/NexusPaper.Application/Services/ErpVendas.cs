using NexusPaper.Application.DTOs;
using NexusPaper.Application.Interfaces;
using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
namespace NexusPaper.Application.Services;
public sealed partial class ErpService
{
    public Task<ProdutoPdv[]> ProdutosPdv(string? termo = null, int? idCategoria = null) =>
        Ler(Permissao.RealizarVenda, async (d, u) =>
        {
            var produtos = await d.Produtos.ListarAsync(termo, true);
            var saldos = (await d.Estoque.ListarAsync()).ToDictionary(x => x.IdProduto, x => x.QuantidadeAtual);
            return produtos.Where(p => !idCategoria.HasValue || p.IdCategoria == idCategoria.Value)
                .Select(p => new ProdutoPdv(p.IdProduto, p.Sku, p.Nome, p.UnidadeMedida,
                    p.PrecoVenda, saldos.GetValueOrDefault(p.IdProduto))).ToArray();
        });

    public Task<IReadOnlyList<Categoria>> CategoriasPdv() =>
        Ler(Permissao.RealizarVenda, (d, u) => d.Categorias.ListarAsync(ativo: true));
    public Task<IReadOnlyList<Cliente>> ClientesPdv()=>Ler(Permissao.RealizarVenda,(d,u)=>d.Clientes.ListarAsync(ativo:true));
    public static LinhaCarrinho CalcularLinha(Produto p,decimal qtd,IEnumerable<Promocao> promocoes){
        ValidarQuantidade(qtd,p.UnidadeMedida);ValidarValor(p.PrecoVenda,true);decimal bruto=Arredondar(qtd*p.PrecoVenda);ValidarValor(bruto,true);
        decimal desconto=0;int? id=null;
        foreach(var promo in promocoes.OrderBy(x=>x.IdPromocao)){
            decimal valor=Math.Min(bruto,Arredondar(promo.TipoDesconto==TipoDesconto.Percentual?bruto*promo.ValorDesconto/100:qtd*promo.ValorDesconto));
            if(valor>desconto){desconto=valor;id=promo.IdPromocao;}
        }return new(p.IdProduto,p.Nome,p.UnidadeMedida,qtd,p.PrecoVenda,bruto,desconto,bruto-desconto,id);
    }
    private async Task<CotacaoVenda> Cotar(IDataSession d,IReadOnlyDictionary<int,decimal> carrinho,DateTime agora,bool bloquear){
        Exigir(carrinho.Count>0,"Carrinho vazio.");var linhas=new List<LinhaCarrinho>();
        foreach(var item in carrinho.OrderBy(x=>x.Key)){
            var p=Existe(await d.Produtos.BuscarPorIdAsync(item.Key,bloquear));Exigir(p.Ativo,"Produto inativo: "+p.Nome);ValidarQuantidade(item.Value,p.UnidadeMedida);
            var e=Existe(await d.Estoque.BuscarPorProdutoAsync(p.IdProduto,bloquear));Exigir(e.QuantidadeAtual>=item.Value,"Estoque insuficiente: "+p.Nome);
            linhas.Add(CalcularLinha(p,item.Value,await d.Promocoes.ListarVigentesProdutoAsync(p.IdProduto,agora)));
        }var c=new CotacaoVenda(linhas);ValidarValor(c.Subtotal,true);ValidarValor(c.Desconto);ValidarValor(c.Total);return c;
    }
    public Task<CotacaoVenda> CotarVenda(IReadOnlyDictionary<int,decimal> carrinho)=>Ler(Permissao.RealizarVenda,(d,u)=>Cotar(d,carrinho,DateTime.UtcNow,false));
    public static decimal Troco(decimal total,PagamentoEntrada e){
        ValidarValor(total);foreach(decimal v in new[]{e.Pix,e.Credito,e.Debito,e.DinheiroRecebido})ValidarValor(v);
        decimal eletronico=e.Pix+e.Credito+e.Debito;Exigir(eletronico<=total,"Pagamentos eletrônicos acima do total.");decimal dinheiro=total-eletronico;
        Exigir(e.DinheiroRecebido>=dinheiro,"Pagamento insuficiente.");Exigir(dinheiro>0||e.DinheiroRecebido==0,"Não há parcela em dinheiro.");return e.DinheiroRecebido-dinheiro;
    }
    private async Task Mover(IDataSession d,UsuarioSessaoDto u,int id,decimal qtd,TipoMovimentacaoEstoque tipo,DateTime data,int? itemVenda=null,int? itemRec=null,string? motivo=null){
        var p=Existe(await d.Produtos.BuscarPorIdAsync(id,true));ValidarQuantidade(qtd,p.UnidadeMedida);
        var saldo=Existe(await d.Estoque.BuscarPorProdutoAsync(id,true));bool entrada=tipo is TipoMovimentacaoEstoque.EntradaCompra or TipoMovimentacaoEstoque.EstornoVenda or TipoMovimentacaoEstoque.AjusteEntrada;
        decimal novo=saldo.QuantidadeAtual+(entrada?qtd:-qtd);Exigir(novo>=0,"Estoque insuficiente: "+p.Nome);ValidarQuantidade(novo,p.UnidadeMedida,true);
        Exigir(await d.Estoque.AtualizarSaldoAsync(id,saldo.QuantidadeAtual,novo)==1,"Saldo alterado por outra operação.");
        await d.MovimentacoesEstoque.InserirAsync(new(){IdProduto=id,IdUsuario=u.IdUsuario,IdItemVenda=itemVenda,IdItemRecebimento=itemRec,Tipo=tipo,Quantidade=qtd,SaldoAnterior=saldo.QuantidadeAtual,SaldoPosterior=novo,DataMovimentacao=data,Observacao=motivo});
    }
    public Task<int> FinalizarVenda(CotacaoVenda anterior,int? cliente,PagamentoEntrada entrada)=>Gravar(Permissao.RealizarVenda,async(d,u)=>{
        var agora=DateTime.UtcNow;var atual=await Cotar(d,anterior.Itens.ToDictionary(x=>x.IdProduto,x=>x.Quantidade),agora,true);
        Exigir(anterior.Itens.SequenceEqual(atual.Itens),"Preço, promoção ou produto mudou. Recalcule e confirme novamente.");
        if(cliente.HasValue)Exigir(Existe(await d.Clientes.BuscarPorIdAsync(cliente.Value,true)).Ativo,"Cliente inativo.");
        decimal troco=Troco(atual.Total,entrada);int id=await d.Vendas.InserirAsync(new(){IdCliente=cliente,IdUsuario=u.IdUsuario,DataVenda=agora,Subtotal=atual.Subtotal,Desconto=atual.Desconto,Total=atual.Total,Status=StatusVenda.Finalizada});
        foreach(var linha in atual.Itens){int item=await d.Vendas.InserirItemAsync(new(){IdVenda=id,IdProduto=linha.IdProduto,IdPromocao=linha.IdPromocao,Quantidade=linha.Quantidade,PrecoUnitario=linha.PrecoUnitario,Subtotal=linha.Subtotal,Desconto=linha.Desconto,TotalItem=linha.Total});await Mover(d,u,linha.IdProduto,linha.Quantidade,TipoMovimentacaoEstoque.SaidaVenda,agora,itemVenda:item);}
        foreach(var (forma,valor) in new[]{(FormaPagamento.Pix,entrada.Pix),(FormaPagamento.CartaoCredito,entrada.Credito),(FormaPagamento.CartaoDebito,entrada.Debito),(FormaPagamento.Dinheiro,entrada.DinheiroRecebido-troco)}){
            if(valor==0)continue;await d.Pagamentos.InserirAsync(new(){IdVenda=id,FormaPagamento=forma,Valor=valor,ValorRecebido=forma==FormaPagamento.Dinheiro?entrada.DinheiroRecebido:null,Troco=forma==FormaPagamento.Dinheiro?troco:null,DataPagamento=agora,Status=StatusPagamento.Confirmado});}
        await Audit(d,u,"FINALIZAR_VENDA","Vendas",id,"Venda finalizada; estoque e pagamentos registrados.");return id;
    });
    public Task<IReadOnlyList<Venda>> Vendas(DateTime? inicio=null,DateTime? fim=null)=>Ler(Permissao.ConsultarVendas,(d,u)=>d.Vendas.ListarAsync(inicio,fim,u.Perfil==PerfilAcesso.OperadorCaixa?u.IdUsuario:null));
    public Task<VendaDetalhe> DetalheVenda(int id)=>Ler(Permissao.ConsultarVendas,async(d,u)=>{var v=Existe(await d.Vendas.BuscarPorIdAsync(id));Exigir(u.Perfil==PerfilAcesso.Administrador||v.IdUsuario==u.IdUsuario,"Venda de outro operador.");return new VendaDetalhe(v,await d.Vendas.ListarItensAsync(id),await d.Pagamentos.ListarPorVendaAsync(id));});
    public Task<int> CancelarVenda(int id,string motivo)=>Gravar(Permissao.CancelarVenda,async(d,u)=>{
        motivo=Texto(motivo,500,"Justificativa");var v=Existe(await d.Vendas.BuscarPorIdAsync(id,true));Exigir(v.Status==StatusVenda.Finalizada,"Venda já cancelada.");var agora=DateTime.UtcNow;
        Exigir(await d.Vendas.CancelarAsync(id,u.IdUsuario,agora,motivo)==1,"Venda não pode ser cancelada.");await d.Pagamentos.EstornarPorVendaAsync(id,agora);
        foreach(var i in (await d.Vendas.ListarItensAsync(id)).OrderBy(x=>x.IdProduto))await Mover(d,u,i.IdProduto,i.Quantidade,TipoMovimentacaoEstoque.EstornoVenda,agora,itemVenda:i.IdItemVenda);
        await Audit(d,u,"CANCELAR_VENDA","Vendas",id,motivo);return id;
    });
    public Task<IReadOnlyList<EstoqueRelatorioDto>> Estoque()=>Ler(Permissao.ConsultarEstoque,(d,u)=>d.Relatorios.ConsultarEstoqueAsync());
    public Task<IReadOnlyList<MovimentacaoEstoque>> Movimentacoes(DateTime? inicio=null,DateTime? fim=null,int? produto=null)=>Ler(Permissao.ConsultarEstoque,(d,u)=>d.MovimentacoesEstoque.ListarAsync(inicio,fim,produto));
    public Task<int> Ajustar(int id,decimal quantidade,bool entrada,string motivo)=>Gravar(Permissao.AjustarEstoque,async(d,u)=>{
        motivo=Texto(motivo,500,"Justificativa");var p=Existe(await d.Produtos.BuscarPorIdAsync(id,true));Exigir(p.Ativo||!entrada,"Reative o produto antes de realizar entrada manual.");await Mover(d,u,id,quantidade,entrada?TipoMovimentacaoEstoque.AjusteEntrada:TipoMovimentacaoEstoque.AjusteSaida,DateTime.UtcNow,motivo:motivo);await Audit(d,u,"AJUSTAR_ESTOQUE","Produtos",id,motivo);return id;
    });
}
