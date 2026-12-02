using System.Windows.Forms;
using NexusPaper.Application.DTOs;
using NexusPaper.Application.Services;
using NexusPaper.Desktop.Controls;
using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
namespace NexusPaper.Desktop.Forms.Main;
internal sealed partial class FrmPrincipal
{
    private async Task Clientes(){var rows=await _erp.Clientes();var (bar,g)=Page();Action(bar,"Novo cliente",()=>EditarCliente(new()),true,true);Action(bar,"Editar",()=>EditarCliente(Ui.Selected<Cliente>(g)),true);Action(bar,"Ativar / inativar",async()=>{var x=Ui.Selected<Cliente>(g);if(!Ui.Confirm(this,$"Alterar status de {x.Nome}?"))return;await _erp.SalvarCliente(new(){IdCliente=x.IdCliente,Nome=x.Nome,Cpf=x.Cpf,Telefone=x.Telefone,Email=x.Email,Endereco=x.Endereco,Ativo=!x.Ativo});await Clientes();},true);Action(bar,"Excluir",async()=>{var x=Ui.Selected<Cliente>(g);if(Ui.Confirm(this,"Excluir cliente sem histórico?")){await _erp.ExcluirCadastro("Clientes",x.IdCliente);await Clientes();}},true);Action(bar,"Atualizar",Clientes);Filter(bar,g,rows,x=>$"{x.IdCliente} {x.Nome} {x.Cpf} {x.Email} {x.Telefone} {(x.Ativo?"Ativo":"Inativo")}");}
    private async Task EditarCliente(Cliente x){using var f=new Editor(x.IdCliente==0?"Novo cliente":"Editar cliente").Str("nome","Nome *",x.Nome).Str("cpf","CPF",x.Cpf).Str("tel","Telefone",x.Telefone).Str("email","E-mail",x.Email).Str("end","Endereço",x.Endereco).Check("ativo","Ativo",x.Ativo);if(f.ShowDialog(this)!=DialogResult.OK)return;var n=new Cliente{IdCliente=x.IdCliente,Nome=f.Value("nome"),Cpf=f.Value("cpf"),Telefone=f.Value("tel"),Email=f.Value("email"),Endereco=f.Value("end"),Ativo=f.Bool("ativo")};if(n.Ativo!=x.Ativo&&!Ui.Confirm(this,"Confirmar alteração de status?"))return;await _erp.SalvarCliente(n);await Clientes();}
    private async Task Categorias(){var rows=await _erp.Categorias();var(bar,g)=Page();Action(bar,"Nova categoria",()=>EditarCategoria(new()),true,true);Action(bar,"Editar",()=>EditarCategoria(Ui.Selected<Categoria>(g)),true);Action(bar,"Ativar / inativar",async()=>{var x=Ui.Selected<Categoria>(g);if(!Ui.Confirm(this,"Alterar status da categoria?"))return;await _erp.SalvarCategoria(new(){IdCategoria=x.IdCategoria,Nome=x.Nome,Descricao=x.Descricao,Ativo=!x.Ativo});await Categorias();},true);Action(bar,"Excluir",async()=>{var x=Ui.Selected<Categoria>(g);if(Ui.Confirm(this,"Excluir categoria sem produtos?")){await _erp.ExcluirCadastro("Categorias",x.IdCategoria);await Categorias();}},true);Action(bar,"Atualizar",Categorias);Filter(bar,g,rows,x=>$"{x.IdCategoria} {x.Nome} {x.Descricao} {(x.Ativo?"Ativo":"Inativo")}");}
    private async Task EditarCategoria(Categoria x){using var f=new Editor("Categoria",520,320).Str("nome","Nome *",x.Nome).Str("desc","Descrição",x.Descricao).Check("ativo","Ativa",x.Ativo);if(f.ShowDialog(this)!=DialogResult.OK)return;if(f.Bool("ativo")!=x.Ativo&&!Ui.Confirm(this,"Confirmar alteração de status?"))return;await _erp.SalvarCategoria(new(){IdCategoria=x.IdCategoria,Nome=f.Value("nome"),Descricao=f.Value("desc"),Ativo=f.Bool("ativo")});await Categorias();}
    private async Task Produtos()
    {
        var rows = await _erp.Produtos();
        var categorias = (await _erp.Categorias()).OrderBy(c => c.Nome).ToArray();
        var nomes = categorias.ToDictionary(c => c.IdCategoria, c => c.Nome);
        var (bar, g) = Page();
        Action(bar, "Novo produto", () => EditarProduto(new()), true, true);
        Action(bar, "Editar", () => EditarProduto(Ui.Selected<Produto>(g)), true);
        Action(bar, "Atualizar", Produtos);

        var categoria = Ui.Combo(new[] { new Opcao(0, "Todas as categorias") }
            .Concat(categorias.Select(c => new Opcao(c.IdCategoria, c.Nome + (c.Ativo ? "" : " (inativa)"))))
            .Cast<object>(), 200);
        var busca = Ui.Text(width: 220);
        busca.PlaceholderText = "Nome, SKU ou código de barras";
        bar.Controls.Add(Ui.Label("Categoria"));
        bar.Controls.Add(categoria);
        bar.Controls.Add(busca);

        void AplicarFiltro()
        {
            int id = Ui.Id(categoria);
            Ui.Set(g, ErpService.FiltrarProdutos(rows, id == 0 ? null : id, busca.Text));
            if (g.Columns[nameof(Produto.IdCategoria)] is DataGridViewColumn coluna)
                coluna.HeaderText = "Categoria";
        }

        // A grade preserva o Model original para edição; apenas a apresentação muda.
        g.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex >= 0 && g.Columns[e.ColumnIndex].DataPropertyName == nameof(Produto.IdCategoria)
                && e.Value is int id && nomes.TryGetValue(id, out var nome))
            {
                e.Value = nome;
                e.FormattingApplied = true;
            }
        };
        categoria.SelectedIndexChanged += (_, _) => AplicarFiltro();
        busca.TextChanged += (_, _) => AplicarFiltro();
        Action(bar, "Limpar filtros", () =>
        {
            categoria.SelectedIndex = 0;
            busca.Clear();
            return Task.CompletedTask;
        });
        AplicarFiltro();
    }
    private async Task EditarProduto(Produto x){var cats=(await _erp.Categorias()).Where(c=>c.Ativo||c.IdCategoria==x.IdCategoria).Select(c=>new Opcao(c.IdCategoria,c.Nome+(c.Ativo?"":" (inativa)")));using var f=new Editor("Produto",640,620).Str("nome","Nome *",x.Nome).Choice("cat","Categoria *",cats.Cast<object>(),x.IdCategoria).Str("sku","SKU *",x.Sku).Str("cod","Código de barras",x.CodigoBarras).Choice("un","Unidade *",Enum.GetValues<UnidadeMedida>().Cast<object>(),x.UnidadeMedida).Str("desc","Descrição",x.Descricao).Num("custo","Preço de custo",x.PrecoCusto).Num("venda","Preço de venda *",x.PrecoVenda).Num("min","Estoque mínimo",x.EstoqueMinimo).Check("ativo","Ativo",x.Ativo);if(f.ShowDialog(this)!=DialogResult.OK)return;if(f.Bool("ativo")!=x.Ativo&&!Ui.Confirm(this,"Confirmar alteração de status?"))return;await _erp.SalvarProduto(new(){IdProduto=x.IdProduto,IdCategoria=f.Id("cat"),Nome=f.Value("nome"),Sku=f.Value("sku"),CodigoBarras=f.Value("cod"),UnidadeMedida=f.ChoiceValue<UnidadeMedida>("un"),Descricao=f.Value("desc"),PrecoCusto=f.Number("custo"),PrecoVenda=f.Number("venda"),EstoqueMinimo=f.Number("min"),Ativo=f.Bool("ativo")});await Produtos();}
    private async Task Fornecedores(){var rows=await _erp.Fornecedores();var(bar,g)=Page();Action(bar,"Novo fornecedor",()=>EditarFornecedor(new()),true,true);Action(bar,"Editar",()=>EditarFornecedor(Ui.Selected<Fornecedor>(g)),true);Action(bar,"Produtos vinculados",()=>Vinculos(Ui.Selected<Fornecedor>(g)));Action(bar,"Excluir",async()=>{var x=Ui.Selected<Fornecedor>(g);if(Ui.Confirm(this,"Excluir fornecedor sem vínculos?")){await _erp.ExcluirCadastro("Fornecedores",x.IdFornecedor);await Fornecedores();}},true);Action(bar,"Atualizar",Fornecedores);Filter(bar,g,rows,x=>$"{x.IdFornecedor} {x.RazaoSocial} {x.NomeFantasia} {x.Cnpj} {(x.Ativo?"Ativo":"Inativo")}");}
    private async Task EditarFornecedor(Fornecedor x){using var f=new Editor("Fornecedor").Str("razao","Razão social *",x.RazaoSocial).Str("fantasia","Nome fantasia",x.NomeFantasia).Str("cnpj","CNPJ *",x.Cnpj).Str("tel","Telefone",x.Telefone).Str("email","E-mail",x.Email).Str("end","Endereço",x.Endereco).Check("ativo","Ativo",x.Ativo);if(f.ShowDialog(this)!=DialogResult.OK)return;if(f.Bool("ativo")!=x.Ativo&&!Ui.Confirm(this,"Confirmar alteração de status?"))return;await _erp.SalvarFornecedor(new(){IdFornecedor=x.IdFornecedor,RazaoSocial=f.Value("razao"),NomeFantasia=f.Value("fantasia"),Cnpj=f.Value("cnpj"),Telefone=f.Value("tel"),Email=f.Value("email"),Endereco=f.Value("end"),Ativo=f.Bool("ativo")});await Fornecedores();}
    private async Task Vinculos(Fornecedor x){var rows=await _erp.VinculosFornecedor(x.IdFornecedor);var produtos=await _erp.Produtos();var(bar,g)=Page();Action(bar,"Voltar",Fornecedores);Action(bar,"Novo vínculo",()=>EditarVinculo(x,new(){IdFornecedor=x.IdFornecedor},produtos),true,true);Action(bar,"Editar vínculo",()=>EditarVinculo(x,Ui.Selected<FornecedorProduto>(g),produtos),true);Action(bar,"Atualizar",()=>Vinculos(x));Filter(bar,g,rows,r=>$"{r.IdProduto} {produtos.FirstOrDefault(p=>p.IdProduto==r.IdProduto)?.Nome} {r.CodigoFornecedor}");}
    private async Task EditarVinculo(Fornecedor f,FornecedorProduto v,IReadOnlyList<Produto> produtos){var opts=produtos.Where(x=>v.IdProduto==0?x.Ativo:x.IdProduto==v.IdProduto).Select(x=>new Opcao(x.IdProduto,$"{x.Sku} · {x.Nome}"));using var e=new Editor("Vínculo · "+f.RazaoSocial,570,380).Choice("p","Produto",opts.Cast<object>(),v.IdProduto).Str("cod","Código fornecedor",v.CodigoFornecedor).Str("custo","Custo (opcional)",v.CustoAtual?.ToString("0.00")).Check("ativo","Vínculo ativo",v.Ativo);if(e.ShowDialog(this)!=DialogResult.OK)return;await _erp.SalvarVinculo(new(){IdFornecedor=f.IdFornecedor,IdProduto=e.Id("p"),CodigoFornecedor=e.Value("cod"),CustoAtual=e.OptionalNumber("custo"),Ativo=e.Bool("ativo")});await Vinculos(f);}
    private async Task Usuarios(){var rows=await _erp.Usuarios();var(bar,g)=Page();Action(bar,"Novo usuário",()=>EditarUsuario(new(0,0,"","",true)),true,true);Action(bar,"Editar / redefinir senha",()=>EditarUsuario(Ui.Selected<UsuarioLista>(g)),true);Action(bar,"Atualizar",Usuarios);Filter(bar,g,rows,x=>$"{x.IdUsuario} {x.Nome} {x.Email} {x.IdPerfil} {(x.Ativo?"Ativo":"Inativo")}");}
    private async Task EditarUsuario(UsuarioLista x){var perfis=(await _erp.Perfis()).Select(p=>new Opcao(p.IdPerfil,p.Nome));using var f=new Editor("Usuário",600,500).Str("nome","Nome *",x.Nome).Str("email","E-mail *",x.Email).Choice("perfil","Perfil *",perfis.Cast<object>(),x.IdPerfil).Str("senha",x.IdUsuario==0?"Senha inicial *":"Nova senha (opcional)",senha:true).Str("confirm","Confirmar senha",senha:true).Check("ativo","Ativo",x.Ativo);if(f.ShowDialog(this)!=DialogResult.OK)return;var senha=f.Value("senha");if(senha!=f.Value("confirm"))throw new InvalidOperationException("As senhas não coincidem.");if((x.Ativo!=f.Bool("ativo")||x.IdPerfil!=f.Id("perfil"))&&x.IdUsuario!=0&&!Ui.Confirm(this,"Confirmar mudança de perfil ou status?"))return;await _erp.SalvarUsuario(new(x.IdUsuario,f.Id("perfil"),f.Value("nome"),f.Value("email"),f.Bool("ativo")),senha);await Usuarios();}
}
