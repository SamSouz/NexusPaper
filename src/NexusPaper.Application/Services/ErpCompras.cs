using NexusPaper.Application.DTOs;
using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
namespace NexusPaper.Application.Services;
public sealed partial class ErpService
{
    public Task<IReadOnlyList<PedidoCompra>> Pedidos()=>Ler(Permissao.GerenciarPedidos,(d,u)=>d.PedidosCompra.ListarAsync());
    public Task<IReadOnlyList<Fornecedor>> FornecedoresCompra()=>Ler(Permissao.GerenciarPedidos,(d,u)=>d.Fornecedores.ListarAsync(ativo:true));
    public Task<CompraProduto[]> ProdutosCompra(int fornecedor)=>Ler(Permissao.GerenciarPedidos,async(d,u)=>{
        var list=new List<CompraProduto>();foreach(var v in await d.FornecedorProdutos.ListarAsync(idFornecedor:fornecedor,ativo:true)){var p=await d.Produtos.BuscarPorIdAsync(v.IdProduto);if(p?.Ativo==true)list.Add(new(p.IdProduto,p.Nome,p.UnidadeMedida,v.CustoAtual??p.PrecoCusto));}return list.ToArray();});
    public Task<int> CriarPedido(int fornecedor,IReadOnlyList<CompraEntrada> itens,DateTime? previsao,string? obs)=>Gravar(Permissao.GerenciarPedidos,async(d,u)=>{
        Exigir(itens.Count>0&&itens.Select(x=>x.IdProduto).Distinct().Count()==itens.Count,"Adicione produtos sem duplicidade.");Exigir(Existe(await d.Fornecedores.BuscarPorIdAsync(fornecedor,true)).Ativo,"Fornecedor inativo.");var agora=DateTime.UtcNow;
        if(previsao.HasValue)Exigir(previsao.Value.Kind==DateTimeKind.Utc&&previsao.Value>=agora,"Previsão anterior ao pedido.");decimal total=0;
        foreach(var i in itens.OrderBy(x=>x.IdProduto)){var p=Existe(await d.Produtos.BuscarPorIdAsync(i.IdProduto,true));Exigir(p.Ativo,"Produto inativo.");Exigir((await d.FornecedorProdutos.BuscarAsync(fornecedor,i.IdProduto,true))?.Ativo==true,"Produto sem vínculo ativo com fornecedor.");ValidarQuantidade(i.Quantidade,p.UnidadeMedida);ValidarValor(i.Custo);total+=Arredondar(i.Quantidade*i.Custo);}
        ValidarValor(total);int id=await d.PedidosCompra.InserirAsync(new(){IdFornecedor=fornecedor,IdUsuario=u.IdUsuario,DataPedido=agora,DataPrevisao=previsao,Status=StatusPedidoCompra.Aberto,ValorTotal=total,Observacao=Opcional(obs,500,"Observação")});
        foreach(var i in itens)await d.PedidosCompra.InserirItemAsync(new(){IdPedido=id,IdProduto=i.IdProduto,Quantidade=i.Quantidade,CustoUnitario=i.Custo,Subtotal=Arredondar(i.Quantidade*i.Custo)});
        await Audit(d,u,"CRIAR_PEDIDO","PedidosCompra",id,"Pedido criado sem alterar o estoque.");return id;
    });
    public Task<PedidoDetalhe> DetalhePedido(int id)=>Ler(Permissao.GerenciarPedidos,async(d,u)=>{
        var pedido=Existe(await d.PedidosCompra.BuscarPorIdAsync(id));var linhas=new List<PedidoLinha>();foreach(var i in await d.PedidosCompra.ListarItensAsync(id)){var p=Existe(await d.Produtos.BuscarPorIdAsync(i.IdProduto));linhas.Add(new(i.IdItemPedido,i.IdProduto,p.Nome,p.UnidadeMedida,i.Quantidade,await d.RecebimentosCompra.SomarRecebidoAsync(i.IdItemPedido),i.CustoUnitario));}return new PedidoDetalhe(pedido,linhas,await d.RecebimentosCompra.ListarPorPedidoAsync(id));});
    public Task<int> CancelarPedido(int id,string motivo)=>Gravar(Permissao.GerenciarPedidos,async(d,u)=>{
        motivo=Texto(motivo,500,"Justificativa");var p=Existe(await d.PedidosCompra.BuscarPorIdAsync(id,true));Exigir(p.Status==StatusPedidoCompra.Aberto,"Somente pedidos sem recebimentos podem ser cancelados.");Exigir(await d.PedidosCompra.CancelarAsync(id,u.IdUsuario,DateTime.UtcNow,motivo)==1,"Pedido possui recebimentos ou foi alterado.");await Audit(d,u,"CANCELAR_PEDIDO","PedidosCompra",id,motivo);return id;});
    public Task<int> ReceberPedido(int id,IReadOnlyDictionary<int,decimal> quantidades,string? documento,string? obs)=>Gravar(Permissao.ReceberMercadorias,async(d,u)=>{
        var p=Existe(await d.PedidosCompra.BuscarPorIdAsync(id,true));Exigir(Pendente(p),"Pedido sem pendências.");var itens=await d.PedidosCompra.ListarItensAsync(id);Exigir(quantidades.Count>0&&quantidades.Keys.All(k=>itens.Any(i=>i.IdItemPedido==k)),"Itens inválidos para o pedido.");Exigir(quantidades.Values.All(q=>q>0),"Quantidades devem ser positivas.");
        var agora=DateTime.UtcNow;bool completo=true;var entradas=new List<(ItemPedidoCompra Item,decimal Q)>();
        foreach(var i in itens.OrderBy(x=>x.IdProduto)){var produto=Existe(await d.Produtos.BuscarPorIdAsync(i.IdProduto,true));decimal q=quantidades.GetValueOrDefault(i.IdItemPedido);decimal recebido=await d.RecebimentosCompra.SomarRecebidoAsync(i.IdItemPedido);ValidarQuantidade(q,produto.UnidadeMedida,true);Exigir(q<=i.Quantidade-recebido,"Quantidade superior à pendência: "+produto.Nome);if(q>0)entradas.Add((i,q));if(recebido+q<i.Quantidade)completo=false;}
        Exigir(entradas.Count>0,"Informe ao menos uma quantidade.");int rec=await d.RecebimentosCompra.InserirAsync(new(){IdPedido=id,IdUsuario=u.IdUsuario,DataRecebimento=agora,DocumentoReferencia=Opcional(documento,80,"Documento"),Observacao=Opcional(obs,500,"Observação")});
        foreach(var (i,q) in entradas){int item=await d.RecebimentosCompra.InserirItemAsync(new(){IdRecebimento=rec,IdItemPedido=i.IdItemPedido,IdPedido=id,IdProduto=i.IdProduto,QuantidadeRecebida=q});await Mover(d,u,i.IdProduto,q,TipoMovimentacaoEstoque.EntradaCompra,agora,itemRec:item);}
        Exigir(await d.PedidosCompra.AtualizarStatusRecebimentoAsync(id,p.Status,completo?StatusPedidoCompra.Recebido:StatusPedidoCompra.ParcialmenteRecebido)==1,"Status do pedido alterado.");await Audit(d,u,"RECEBER_COMPRA","RecebimentosCompra",rec,$"Recebimento do pedido {id}.");return rec;
    });
    public Task<IReadOnlyList<Promocao>> Promocoes()=>Ler(Permissao.GerenciarPromocoes,(d,u)=>d.Promocoes.ListarAsync());
    public Task<IReadOnlyList<PromocaoProduto>> VinculosPromocao(int id)=>Ler(Permissao.GerenciarPromocoes,(d,u)=>d.Promocoes.ListarVinculosAsync(id));
    public Task<int> SalvarPromocao(Promocao x,IReadOnlyCollection<int> produtos)=>Gravar(Permissao.GerenciarPromocoes,async(d,u)=>{
        x.Nome=Texto(x.Nome,150,"Nome");x.Descricao=Opcional(x.Descricao,500,"Descrição");ValidarValor(x.ValorDesconto,true);Exigir(Enum.IsDefined(x.TipoDesconto)&& (x.TipoDesconto!=TipoDesconto.Percentual||x.ValorDesconto<=100),"Desconto inválido.");Exigir(x.DataInicio.Kind==DateTimeKind.Utc&&x.DataFim.Kind==DateTimeKind.Utc&&x.DataFim>x.DataInicio,"Período inválido.");
        bool ativo=false;foreach(var idp in produtos.Distinct().OrderBy(i=>i)){var p=Existe(await d.Produtos.BuscarPorIdAsync(idp,true));ativo|=p.Ativo;}Exigir(!x.Ativo||ativo,"Selecione pelo menos um produto ativo.");int id=x.IdPromocao;
        if(id==0)id=await d.Promocoes.InserirAsync(x);else{var antigo=Existe(await d.Promocoes.BuscarPorIdAsync(id,true));if(await d.Promocoes.ContarUsosAsync(id)>0)Exigir(x.TipoDesconto==antigo.TipoDesconto&&x.ValorDesconto==antigo.ValorDesconto&&x.DataInicio==antigo.DataInicio&&x.DataFim==antigo.DataFim,"Promoção já utilizada: tipo, valor e período não podem mudar.");await d.Promocoes.AtualizarAsync(x);}
        foreach(var v in await d.Promocoes.ListarVinculosAsync(id))if(!produtos.Contains(v.IdProduto)&&v.Ativo){v.Ativo=false;await d.Promocoes.SalvarVinculoAsync(v);}foreach(var idp in produtos.Distinct())await d.Promocoes.SalvarVinculoAsync(new(){IdPromocao=id,IdProduto=idp,Ativo=true});
        await Audit(d,u,"SALVAR_PROMOCAO","Promocoes",id,"Campanha e vínculos atualizados.");return id;
    });
}
