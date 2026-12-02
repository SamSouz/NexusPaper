using NexusPaper.Application.DTOs;
using NexusPaper.Application.Interfaces;
using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
namespace NexusPaper.Application.Services;
public sealed partial class ErpService
{
    public Task<IReadOnlyList<Cliente>> Clientes(string? termo=null) => Ler(Permissao.GerenciarClientes,(d,u)=>d.Clientes.ListarAsync(termo));
    public Task<IReadOnlyList<Categoria>> Categorias() => Ler(Permissao.GerenciarCategorias,(d,u)=>d.Categorias.ListarAsync());
    public Task<IReadOnlyList<Produto>> Produtos() => Ler(Permissao.GerenciarProdutos,(d,u)=>d.Produtos.ListarAsync());
    // A categoria e comparada pelo identificador, nunca pelo texto do nome.
    public static Produto[] FiltrarProdutos(IEnumerable<Produto> produtos, int? idCategoria, string? termo = null)
    {
        var busca = (termo ?? string.Empty).Trim();
        return produtos.Where(p => (!idCategoria.HasValue || p.IdCategoria == idCategoria.Value)
            && (busca.Length == 0 || $"{p.IdProduto} {p.Nome} {p.Sku} {p.CodigoBarras} {(p.Ativo ? "Ativo" : "Inativo")}"
                .Contains(busca, StringComparison.CurrentCultureIgnoreCase))).ToArray();
    }

    public Task<IReadOnlyList<Fornecedor>> Fornecedores() => Ler(Permissao.GerenciarFornecedores,(d,u)=>d.Fornecedores.ListarAsync());
    public Task<IReadOnlyList<Perfil>> Perfis() => Ler(Permissao.GerenciarUsuarios,(d,u)=>d.Perfis.ListarAsync());
    public Task<UsuarioLista[]> Usuarios() => Ler(Permissao.GerenciarUsuarios,async(d,u)=>(await d.Usuarios.ListarAsync()).Select(x=>new UsuarioLista(x.IdUsuario,x.IdPerfil,x.Nome,x.Email,x.Ativo)).ToArray());
    public Task<int> SalvarCliente(Cliente x) => Gravar(Permissao.GerenciarClientes,async(d,u)=>{
        x.Nome=Texto(x.Nome,150,"Nome");x.Cpf=Opcional(x.Cpf,20,"CPF");
        if(x.Cpf!=null){x.Cpf=x.Cpf.Replace(".","").Replace("-","");Exigir(CpfValido(x.Cpf),"CPF inválido.");}
        x.Email=Email(x.Email);x.Telefone=Opcional(x.Telefone,20,"Telefone");x.Endereco=Opcional(x.Endereco,300,"Endereço");
        int id=x.IdCliente;if(id==0)id=await d.Clientes.InserirAsync(x);else{Existe(await d.Clientes.BuscarPorIdAsync(id,true));await d.Clientes.AtualizarAsync(x);}
        await Audit(d,u,"SALVAR","Clientes",id,"Cadastro atualizado.");return id;
    });
    public Task<int> SalvarCategoria(Categoria x) => Gravar(Permissao.GerenciarCategorias,async(d,u)=>{
        x.Nome=Texto(x.Nome,100,"Nome");x.Descricao=Opcional(x.Descricao,255,"Descrição");
        int id=x.IdCategoria;if(id==0)id=await d.Categorias.InserirAsync(x);else{
            Existe(await d.Categorias.BuscarPorIdAsync(id,true));
            if(!x.Ativo)Exigir(!(await d.Produtos.ListarAsync(ativo:true)).Any(p=>p.IdCategoria==id),"Categoria possui produtos ativos.");
            await d.Categorias.AtualizarAsync(x);
        }await Audit(d,u,"SALVAR","Categorias",id,"Cadastro atualizado.");return id;
    });
    public Task<int> SalvarFornecedor(Fornecedor x) => Gravar(Permissao.GerenciarFornecedores,async(d,u)=>{
        x.RazaoSocial=Texto(x.RazaoSocial,200,"Razão social");x.NomeFantasia=Opcional(x.NomeFantasia,150,"Nome fantasia");x.Cnpj=Texto(x.Cnpj,20,"CNPJ").Replace(".","").Replace("/","").Replace("-","").ToUpperInvariant();Exigir(CnpjValido(x.Cnpj),"CNPJ inválido.");
        x.Email=Email(x.Email);x.Telefone=Opcional(x.Telefone,20,"Telefone");x.Endereco=Opcional(x.Endereco,300,"Endereço");
        int id=x.IdFornecedor;if(id==0)id=await d.Fornecedores.InserirAsync(x);else{Existe(await d.Fornecedores.BuscarPorIdAsync(id,true));if(!x.Ativo)Exigir(!(await d.PedidosCompra.ListarAsync(idFornecedor:id)).Any(Pendente),"Fornecedor possui pedidos pendentes.");await d.Fornecedores.AtualizarAsync(x);}
        await Audit(d,u,"SALVAR","Fornecedores",id,"Cadastro atualizado.");return id;
    });
    private static bool Pendente(PedidoCompra x)=>x.Status is StatusPedidoCompra.Aberto or StatusPedidoCompra.ParcialmenteRecebido;
    public Task<int> SalvarProduto(Produto x) => Gravar(Permissao.GerenciarProdutos,async(d,u)=>{
        x.Nome=Texto(x.Nome,150,"Nome");x.Sku=Texto(x.Sku,50,"SKU").ToUpperInvariant();x.CodigoBarras=Opcional(x.CodigoBarras,40,"Código de barras");x.Descricao=Opcional(x.Descricao,500,"Descrição");
        ValidarValor(x.PrecoCusto);ValidarValor(x.PrecoVenda,true);ValidarQuantidade(x.EstoqueMinimo,x.UnidadeMedida,true);
        var cat=Existe(await d.Categorias.BuscarPorIdAsync(x.IdCategoria,true),"Categoria inválida.");Exigir(cat.Ativo||!x.Ativo,"Categoria inativa.");
        int id=x.IdProduto;if(id==0){id=await d.Produtos.InserirAsync(x);await d.Estoque.CriarSaldoInicialAsync(id);}else{
            var antigo=Existe(await d.Produtos.BuscarPorIdAsync(id,true));var e=Existe(await d.Estoque.BuscarPorProdutoAsync(id,true));
            if(antigo.UnidadeMedida!=x.UnidadeMedida){Exigir((await d.MovimentacoesEstoque.ListarAsync(idProduto:id)).Count==0,"Unidade não pode mudar após movimentações.");foreach(var p in await d.PedidosCompra.ListarAsync())Exigir(!(await d.PedidosCompra.ListarItensAsync(p.IdPedido)).Any(i=>i.IdProduto==id),"Unidade não pode mudar após pedidos.");}
            if(!x.Ativo){Exigir(e.QuantidadeAtual==0,"Produto possui estoque positivo.");foreach(var p in (await d.PedidosCompra.ListarAsync()).Where(Pendente))Exigir(!(await d.PedidosCompra.ListarItensAsync(p.IdPedido)).Any(i=>i.IdProduto==id),"Produto possui compras pendentes.");
            foreach(var promo in await d.Promocoes.ListarAsync(ativo:true)){var vinc=await d.Promocoes.ListarVinculosAsync(promo.IdPromocao);if(vinc.Any(v=>v.IdProduto==id&&v.Ativo)){bool outro=false;foreach(var v in vinc.Where(v=>v.Ativo&&v.IdProduto!=id)){if((await d.Produtos.BuscarPorIdAsync(v.IdProduto))?.Ativo==true){outro=true;break;}}Exigir(outro,"Inative ou regularize a promoção antes de inativar o produto.");}}}
            await d.Produtos.AtualizarAsync(x);
        }await Audit(d,u,"SALVAR","Produtos",id,"Cadastro de produto atualizado.");return id;
    });
    public async Task<int> SalvarUsuario(UsuarioLista x,string? senha){
        var hash=string.IsNullOrEmpty(senha)?null:await Task.Run(()=>hasher.GerarHash(senha));
        return await Gravar(Permissao.GerenciarUsuarios,async(d,u)=>{
            var nome=Texto(x.Nome,150,"Nome");var email=Email(x.Email)??throw new InvalidOperationException("E-mail obrigatório.");Existe(await d.Perfis.BuscarPorIdAsync(x.IdPerfil));
            var novo=new Usuario{IdUsuario=x.IdUsuario,IdPerfil=x.IdPerfil,Nome=nome,Email=email,Ativo=x.Ativo,SenhaHash=hash??""};int id=x.IdUsuario;
            if(id==0){Exigir(hash!=null,"Senha inicial obrigatória.");id=await d.Usuarios.InserirAsync(novo);}else{
                var antigo=Existe(await d.Usuarios.BuscarPorIdAsync(id,true));var admin=(await d.Perfis.ListarAsync()).Single(p=>p.Nome=="ADMINISTRADOR");
                if(antigo.Ativo&&antigo.IdPerfil==admin.IdPerfil&&(!x.Ativo||x.IdPerfil!=admin.IdPerfil))Exigir(await d.Usuarios.ContarAtivosPorPerfilAsync(admin.IdPerfil)>1,"Não é possível remover o último administrador ativo.");
                await d.Usuarios.AtualizarAsync(novo);if(hash!=null)await d.Usuarios.RedefinirSenhaAsync(id,hash);
            }await Audit(d,u,"SALVAR","Usuarios",id,hash==null?"Cadastro atualizado.":"Cadastro atualizado e senha definida.");return id;
        });
    }
    public Task<int> ExcluirCadastro(string entidade,int id) => entidade switch{
        "Clientes"=>Gravar(Permissao.GerenciarClientes,async(d,u)=>{Existe(await d.Clientes.BuscarPorIdAsync(id,true));Exigir(!(await d.Vendas.ListarAsync(idCliente:id)).Any(),"Cliente possui histórico; inative-o.");await d.Clientes.ExcluirAsync(id);await Audit(d,u,"EXCLUIR",entidade,id,"Cadastro sem histórico excluído.");return id;}),
        "Categorias"=>Gravar(Permissao.GerenciarCategorias,async(d,u)=>{Existe(await d.Categorias.BuscarPorIdAsync(id,true));Exigir(!(await d.Produtos.ListarAsync()).Any(x=>x.IdCategoria==id),"Categoria possui produtos; inative-a quando permitido.");await d.Categorias.ExcluirAsync(id);await Audit(d,u,"EXCLUIR",entidade,id,"Cadastro excluído.");return id;}),
        "Fornecedores"=>Gravar(Permissao.GerenciarFornecedores,async(d,u)=>{Existe(await d.Fornecedores.BuscarPorIdAsync(id,true));Exigir(!(await d.PedidosCompra.ListarAsync(idFornecedor:id)).Any()&&!(await d.FornecedorProdutos.ListarAsync(idFornecedor:id)).Any(),"Fornecedor possui vínculos; inative-o.");await d.Fornecedores.ExcluirAsync(id);await Audit(d,u,"EXCLUIR",entidade,id,"Cadastro excluído.");return id;}),
        _=>throw new InvalidOperationException("Utilize a inativação deste cadastro.")};
    public Task<IReadOnlyList<FornecedorProduto>> VinculosFornecedor(int id) => Ler(Permissao.GerenciarFornecedores,(d,u)=>d.FornecedorProdutos.ListarAsync(idFornecedor:id));
    public Task<int> SalvarVinculo(FornecedorProduto x) => Gravar(Permissao.GerenciarFornecedores,async(d,u)=>{
        var f=Existe(await d.Fornecedores.BuscarPorIdAsync(x.IdFornecedor,true));var p=Existe(await d.Produtos.BuscarPorIdAsync(x.IdProduto,true));Exigir(!x.Ativo||(f.Ativo&&p.Ativo),"Fornecedor ou produto inativo.");x.CodigoFornecedor=Opcional(x.CodigoFornecedor,80,"Código do fornecedor");if(x.CustoAtual.HasValue)ValidarValor(x.CustoAtual.Value);await d.FornecedorProdutos.SalvarVinculoAsync(x);await Audit(d,u,"VINCULO","FornecedorProduto",x.IdFornecedor,$"Produto {x.IdProduto}; ativo: {x.Ativo}.");return x.IdProduto;
    });
}
