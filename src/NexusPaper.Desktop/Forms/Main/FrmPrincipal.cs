using System.Drawing;
using System.Windows.Forms;
using NexusPaper.Application.DTOs;
using NexusPaper.Application.Interfaces;
using NexusPaper.Application.Services;
using NexusPaper.Application.Exceptions;
using NexusPaper.Desktop.Controls;
using NexusPaper.Desktop.Theme;
using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
namespace NexusPaper.Desktop.Forms.Main;
internal sealed partial class FrmPrincipal:Form
{
    private readonly AuthService _auth;
    private readonly ISessionContext _session;
    private readonly IPermissionService _perms;
    private readonly ErpService _erp;
    private readonly IDatabaseDiagnostics _diag;
    private readonly TableLayoutPanel _body=new();
    private readonly FlowLayoutPanel _nav=new();
    private readonly Label _title=Ui.Label("Dashboard",18,true);
    private readonly Label _status=Ui.Label("Pronto",9);
    private readonly List<Button> _menu=new();
    private bool _busy,_allowClose,_unknownWrite;
    private string _module="";
    private readonly Dictionary<int,decimal> _cart=new();
    private CotacaoVenda? _quote;
    private int _clientePdv;
    internal bool RetornarAoLogin{get;private set;}
    internal FrmPrincipal(AuthService auth,ISessionContext session,IPermissionService perms,ErpService erp,IDatabaseDiagnostics diag){
        _auth=auth;_session=session;_perms=perms;_erp=erp;_diag=diag;var u=session.UsuarioAtual??throw new InvalidOperationException("Sessão indisponível.");
        Text="Nexus Paper | Gestão de papelaria";StartPosition=FormStartPosition.CenterScreen;WindowState=FormWindowState.Maximized;MinimumSize=new Size(1000,650);AutoScaleMode=AutoScaleMode.Dpi;Font=new Font("Segoe UI",10);BackColor=NexusColors.Background;ForeColor=NexusColors.Text;KeyPreview=true;
        var root=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=Padding.Empty};root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,220));root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));Controls.Add(root);
        var side=new TableLayoutPanel{Dock=DockStyle.Fill,BackColor=NexusColors.Sidebar,ColumnCount=1,RowCount=3,Padding=new Padding(12)};side.RowStyles.Add(new RowStyle(SizeType.Absolute,77));side.RowStyles.Add(new RowStyle(SizeType.Percent,100));side.RowStyles.Add(new RowStyle(SizeType.AutoSize));root.Controls.Add(side,0,0);
        var brand=Ui.Label("NEXUS PAPER",19,true);brand.ForeColor=NexusColors.Accent;side.Controls.Add(brand,0,0);_nav.Dock=DockStyle.Fill;_nav.FlowDirection=FlowDirection.TopDown;_nav.WrapContents=false;_nav.AutoScroll=true;side.Controls.Add(_nav,0,1);
        var exit=Ui.Button("Sair da conta");exit.Dock=DockStyle.Fill;exit.ForeColor=NexusColors.Error;exit.Click+=(_,_)=>{if(!_busy){RetornarAoLogin=true;Close();}};side.Controls.Add(exit,0,2);
        var content=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Padding=new Padding(18)};content.RowStyles.Add(new RowStyle(SizeType.Absolute,60));content.RowStyles.Add(new RowStyle(SizeType.Percent,100));content.RowStyles.Add(new RowStyle(SizeType.AutoSize));root.Controls.Add(content,1,0);
        var header=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,BackColor=NexusColors.Sidebar,Padding=new Padding(12,6,12,6)};header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,55));header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,45));header.Controls.Add(_title,0,0);var who=Ui.Label($"{u.Nome}  |  {u.Perfil}");who.Anchor=AnchorStyles.Right;header.Controls.Add(who,1,0);content.Controls.Add(header,0,0);
        _body.Dock=DockStyle.Fill;_body.ColumnCount=1;_body.Padding=new Padding(0,12,0,0);content.Controls.Add(_body,0,1);_status.ForeColor=NexusColors.Muted;content.Controls.Add(_status,0,2);
        AddMenu("Dashboard",Permissao.VisualizarDashboard,Dashboard);
        AddMenu("Ponto de venda",Permissao.RealizarVenda,Pdv);AddMenu("Vendas",Permissao.ConsultarVendas,Vendas);
        AddMenu("Clientes",Permissao.GerenciarClientes,Clientes);AddMenu("Produtos",Permissao.GerenciarProdutos,Produtos);AddMenu("Categorias",Permissao.GerenciarCategorias,Categorias);AddMenu("Fornecedores",Permissao.GerenciarFornecedores,Fornecedores);
        AddMenu("Estoque",Permissao.ConsultarEstoque,Estoque);AddMenu("Movimentações",Permissao.ConsultarEstoque,Movimentacoes);AddMenu("Compras / recebimentos",Permissao.GerenciarPedidos,Compras);AddMenu("Promoções",Permissao.GerenciarPromocoes,Promocoes);AddMenu("Relatórios",Permissao.ConsultarRelatorios,Relatorios);AddMenu("Usuários",Permissao.GerenciarUsuarios,Usuarios);AddMenu("Auditoria",Permissao.ConsultarAuditoria,Auditoria);AddMenu("Configurações",Permissao.GerenciarConfiguracoes,Configuracoes);
        Shown+=async(_,_)=>await Run(async()=>{_module="Dashboard";await Dashboard();});FormClosing+=Fechar;
    }
    private void AddMenu(string name,Permissao p,Func<Task> action){if(!_perms.Pode(p))return;var b=Ui.Button(name);b.Width=184;b.AutoSize=false;b.Height=36;b.TextAlign=ContentAlignment.MiddleLeft;_menu.Add(b);_nav.Controls.Add(b);b.Click+=async(_,_)=>await Run(async()=>{await _perms.ExigirAsync(p);_module=name;_title.Text=name;foreach(var m in _menu)m.BackColor=m==b?NexusColors.Primary:NexusColors.Surface;await action();});}
    private async Task Run(Func<Task> action,bool write=false){if(_busy)return;if(write&&_unknownWrite){Ui.Info(this,"Operação anterior com resultado indeterminado. Confira o histórico no banco e reinicie a aplicação antes de novas gravações.");return;}_busy=true;_nav.Enabled=false;_body.Enabled=false;UseWaitCursor=true;_status.Text="Processando…";try{await action();_status.Text="Pronto · "+DateTime.Now.ToString("HH:mm");}catch(ResultadoOperacaoIndeterminadoException ex){_unknownWrite=true;_status.Text="Resultado indeterminado — gravações bloqueadas";Ui.Error(this,ex);}catch(Exception ex){_status.Text="Operação não concluída";Ui.Error(this,ex);}finally{_busy=false;_nav.Enabled=true;_body.Enabled=true;UseWaitCursor=false;}}
    private async void Fechar(object? sender,FormClosingEventArgs e){if(_allowClose)return;e.Cancel=true;if(_busy)return;if(_cart.Count>0&&!Ui.Confirm(this,"Descartar carrinho não finalizado e sair?")){RetornarAoLogin=false;return;}_busy=true;_nav.Enabled=false;_body.Enabled=false;bool ok=await _auth.EncerrarAsync();if(!ok)Ui.Info(this,"Sessão encerrada; auditoria de logout não confirmada.");_allowClose=true;BeginInvoke(new System.Action(Close));}
    private void Reset(){foreach(Control c in _body.Controls.Cast<Control>().ToArray())c.Dispose();_body.Controls.Clear();_body.RowStyles.Clear();_body.RowCount=0;}
    private void Add(Control c,SizeType size=SizeType.AutoSize,float h=0){int i=_body.RowCount++;_body.RowStyles.Add(new RowStyle(size,h));_body.Controls.Add(c,0,i);}
    private Button Action(FlowLayoutPanel bar,string name,Func<Task> f,bool write=false,bool primary=false){var b=Ui.Button(name,primary);bar.Controls.Add(b);b.Click+=async(_,_)=>await Run(f,write);return b;}
    private (FlowLayoutPanel Bar,DataGridView Grid) Page(){Reset();var bar=Ui.Bar();var grid=Ui.Grid();Add(bar);Add(grid,SizeType.Percent,100);return(bar,grid);}
    private void Filter<T>(FlowLayoutPanel bar,DataGridView grid,IEnumerable<T> rows,Func<T,string> search){var all=rows.ToArray();var input=Ui.Text();input.PlaceholderText="Pesquisar na lista…";bar.Controls.Add(input);input.TextChanged+=(_,_)=>Ui.Set(grid,all.Where(x=>search(x).Contains(input.Text.Trim(),StringComparison.CurrentCultureIgnoreCase)));Ui.Set(grid,all);}
    private async Task Dashboard(){Reset();var data=await _erp.Dashboard();var bar=Ui.Bar();Action(bar,"Atualizar",Dashboard);Add(bar);var cards=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,WrapContents=true,Margin=new Padding(0,0,0,12)};foreach(var i in data.Indicadores){var p=new Panel{Size=new Size(210,92),BackColor=NexusColors.Surface,Margin=new Padding(0,0,10,10),Padding=new Padding(12)};var a=Ui.Label(i.Nome,10);a.Location=new Point(12,9);a.ForeColor=NexusColors.Muted;var v=Ui.Label(i.Valor,21,true);v.ForeColor=NexusColors.Accent;v.Location=new Point(12,34);p.Controls.Add(a);p.Controls.Add(v);cards.Controls.Add(p);}Add(cards);if(data.Dias.Count>0){var chart=new SalesChart(data.Dias){Dock=DockStyle.Fill,MinimumSize=new Size(300,180),Margin=new Padding(0,0,0,10)};Add(chart,SizeType.Percent,data.Destaques.Count>0?60:100);}if(data.Destaques.Count>0){Add(Ui.Label("Produtos em destaque · últimos 7 dias",13,true));var g=Ui.Grid();Ui.Set(g,data.Destaques);Add(g,SizeType.Percent,40);}if(data.Dias.Count==0)Add(Ui.Label("Acesse Estoque e Compras pelo menu lateral."));}
    private async Task Configuracoes(){Reset();await _perms.ExigirAsync(Permissao.GerenciarConfiguracoes);var bar=Ui.Bar();Add(bar);var result=Ui.Label("Nexus Paper · .NET 10 · Windows Forms · MySQL\nPortuguês brasileiro · BRL · America/Sao_Paulo",12);Add(result);Action(bar,"Testar conexão",async()=>{await _perms.ExigirAsync(Permissao.GerenciarConfiguracoes);var d=await _diag.ConsultarAsync();result.Text=$"Banco: {d.Banco}\nMySQL: {d.Versao}\nFuso: {d.FusoSessao}\nTabelas: {d.Tabelas}\nConfiguração privada: %LOCALAPPDATA%\\NexusPaper";});}
}
internal sealed class SalesChart(IReadOnlyList<DiaVenda> days):Panel
{
    protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);e.Graphics.Clear(NexusColors.Surface);using var font=new Font("Segoe UI",10);using var bold=new Font("Segoe UI",12,FontStyle.Bold);using var muted=new SolidBrush(NexusColors.Muted);using var fg=new SolidBrush(NexusColors.Text);using var accent=new SolidBrush(NexusColors.Primary);e.Graphics.DrawString("Faturamento · últimos 7 dias",bold,fg,12,12);float left=70,top=44,bottom=Height-33,w=Math.Max(1,Width-left-20),h=Math.Max(1,bottom-top);decimal max=Math.Max(1,days.Max(x=>x.Faturamento));using var pen=new Pen(NexusColors.Border);for(int i=0;i<=4;i++){float y=bottom-h*i/4;e.Graphics.DrawLine(pen,left,y,Width-10,y);e.Graphics.DrawString((max*i/4).ToString("0"),font,muted,5,y-7);}float cell=w/days.Count;for(int i=0;i<days.Count;i++){float bh=(float)(days[i].Faturamento/max)*h;float x=left+i*cell+cell*.2f;e.Graphics.FillRectangle(accent,x,bottom-bh,cell*.6f,bh);e.Graphics.DrawString(days[i].Dia,font,muted,x,bottom+6);}}
    protected override void OnResize(EventArgs e){base.OnResize(e);Invalidate();}
}
