using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using NexusPaper.Application.Services;
using NexusPaper.Desktop.Theme;
namespace NexusPaper.Desktop.Controls;
internal sealed record Opcao(int Id,string Nome){public override string ToString()=>Nome;}
internal static class Ui
{
    internal static Button Button(string text,bool primary=false){var b=new Button{Text=text,AutoSize=true,Height=38,MinimumSize=new Size(88,36),Padding=new Padding(10,0,10,0),BackColor=primary?NexusColors.Primary:NexusColors.Surface,ForeColor=NexusColors.Text,FlatStyle=FlatStyle.Flat,UseVisualStyleBackColor=false,Margin=new Padding(0,0,8,6)};b.FlatAppearance.BorderColor=NexusColors.Border;return b;}
    internal static Label Label(string text,int size=10,bool bold=false)=>new(){Text=text,AutoSize=true,ForeColor=NexusColors.Text,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),Margin=new Padding(0,4,8,6)};
    internal static TextBox Text(string value="",int width=200)=>new(){Text=value,Width=width,BackColor=NexusColors.Surface,ForeColor=NexusColors.Text,BorderStyle=BorderStyle.FixedSingle,Margin=new Padding(0,5,8,5)};
    internal static ComboBox Combo(IEnumerable<object> items,int width=220){var c=new ComboBox{Width=width,DropDownStyle=ComboBoxStyle.DropDownList,BackColor=NexusColors.Surface,ForeColor=NexusColors.Text,FlatStyle=FlatStyle.Flat,Margin=new Padding(0,5,8,5)};c.Items.AddRange(items.ToArray());if(c.Items.Count>0)c.SelectedIndex=0;return c;}
    internal static DateTimePicker Date(DateTime value)=>new(){Value=value,Format=DateTimePickerFormat.Short,Width=112,Margin=new Padding(0,5,8,5)};
    internal static FlowLayoutPanel Bar()=>new(){Dock=DockStyle.Fill,AutoSize=true,WrapContents=true,BackColor=NexusColors.Background,Margin=new Padding(0,0,0,6)};
    internal static DataGridView Grid(){var g=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,RowHeadersVisible=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.DisplayedCells,BackgroundColor=NexusColors.Sidebar,BorderStyle=BorderStyle.None,GridColor=NexusColors.Border,EnableHeadersVisualStyles=false,AutoGenerateColumns=true,ColumnHeadersHeight=36,RowTemplate={Height=30}};g.DefaultCellStyle.BackColor=NexusColors.Sidebar;g.DefaultCellStyle.ForeColor=NexusColors.Text;g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(29,68,105);g.DefaultCellStyle.SelectionForeColor=Color.White;g.AlternatingRowsDefaultCellStyle.BackColor=NexusColors.Surface;g.ColumnHeadersDefaultCellStyle.BackColor=NexusColors.Surface;g.ColumnHeadersDefaultCellStyle.ForeColor=NexusColors.Muted;g.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",10,FontStyle.Bold);g.DataBindingComplete+=(_,_)=>Format(g);g.CellFormatting+=(_,e)=>{if(e.Value is DateTime d){e.Value=Local(d);e.FormattingApplied=true;}};return g;}
    internal static void Format(DataGridView g){foreach(DataGridViewColumn c in g.Columns){c.HeaderText=System.Text.RegularExpressions.Regex.Replace(c.HeaderText,"(?<=[a-z])(?=[A-Z])"," ");if(c.Name.Contains("Senha",StringComparison.OrdinalIgnoreCase))c.Visible=false;if(c.ValueType==typeof(decimal)||c.ValueType==typeof(decimal?)){c.DefaultCellStyle.Format=MoneyColumn(c.Name)&&c.Name!="ValorDesconto"?"C2":"0.###";c.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight;} if(c.ValueType==typeof(DateTime)||c.ValueType==typeof(DateTime?))c.DefaultCellStyle.Format="dd/MM/yyyy HH:mm";if(c.Width>360)c.Width=360;}}
    private static bool MoneyColumn(string n)=>new[]{"Preco","Custo","Valor","Total","Subtotal","Desconto","Faturamento","Troco"}.Any(x=>n.Contains(x,StringComparison.OrdinalIgnoreCase));
    internal static void Set<T>(DataGridView g,IEnumerable<T> rows){g.DataSource=rows.ToList();Format(g);}
    internal static T Selected<T>(DataGridView g) where T:class => g.CurrentRow?.DataBoundItem as T??throw new InvalidOperationException("Selecione um registro na tabela.");
    internal static decimal Decimal(string text){if(!decimal.TryParse(text,NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite,CultureInfo.GetCultureInfo("pt-BR"),out decimal v))throw new InvalidOperationException("Informe um número válido (use vírgula para decimais).");return v;}
    internal static int Id(ComboBox c)=>c.SelectedItem is Opcao x?x.Id:throw new InvalidOperationException("Selecione uma opção.");
    internal static bool Confirm(IWin32Window owner,string msg)=>MessageBox.Show(owner,msg,"Nexus Paper",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;
    internal static void Info(IWin32Window owner,string msg)=>MessageBox.Show(owner,msg,"Nexus Paper",MessageBoxButtons.OK,MessageBoxIcon.Information);
    internal static void Error(IWin32Window owner,Exception ex){var message=ex is InvalidOperationException or ArgumentException or NexusPaper.Application.Exceptions.AcessoNegadoException or NexusPaper.Application.Exceptions.ConflitoDadosException or NexusPaper.Application.Exceptions.PersistenciaException or NexusPaper.Application.Exceptions.ResultadoOperacaoIndeterminadoException?ex.Message:"Não foi possível concluir. Confira a conexão e os dados informados.";System.Diagnostics.Trace.TraceWarning("Falha: {0}",ex.GetType().Name);MessageBox.Show(owner,message,"Nexus Paper",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
    internal static string Local(DateTime v)=>ErpService.UtcLocal(v).ToString("dd/MM/yyyy HH:mm");
}
internal sealed class Editor:Form
{
    private readonly TableLayoutPanel _table;
    private readonly Dictionary<string,Control> _fields=new();
    private readonly Panel _scroll;
    internal Editor(string title,int width=610,int height=560){Text=title;StartPosition=FormStartPosition.CenterParent;ClientSize=new Size(width,height);MinimumSize=new Size(480,300);BackColor=NexusColors.Background;ForeColor=NexusColors.Text;Font=new Font("Segoe UI",10);AutoScaleMode=AutoScaleMode.Dpi;var root=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Padding=new Padding(18)};root.RowStyles.Add(new RowStyle(SizeType.AutoSize));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));Controls.Add(root);root.Controls.Add(Ui.Label(title,18,true),0,0);_scroll=new Panel{Dock=DockStyle.Fill,AutoScroll=true};root.Controls.Add(_scroll,0,1);_table=new TableLayoutPanel{Dock=DockStyle.Top,ColumnCount=2,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Padding=new Padding(0,6,8,6)};_table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,34));_table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,66));_scroll.Controls.Add(_table);var bar=Ui.Bar();var ok=Ui.Button("Confirmar",true);ok.DialogResult=DialogResult.OK;var cancel=Ui.Button("Voltar");cancel.DialogResult=DialogResult.Cancel;bar.Controls.Add(ok);bar.Controls.Add(cancel);root.Controls.Add(bar,0,2);AcceptButton=ok;CancelButton=cancel;}
    private void Add(string key,string label,Control c){int row=_table.RowCount++;_table.RowStyles.Add(new RowStyle(SizeType.AutoSize));_table.Controls.Add(Ui.Label(label),0,row);c.Dock=DockStyle.Fill;c.Margin=new Padding(0,3,0,8);_table.Controls.Add(c,1,row);_fields.Add(key,c);}
    internal Editor Str(string key,string label,string? value=null,bool senha=false){var t=Ui.Text(value??"");t.UseSystemPasswordChar=senha;Add(key,label,t);return this;}
    internal Editor Num(string key,string label,decimal value=0)=>Str(key,label,value.ToString("0.###"));
    internal Editor Check(string key,string label,bool value){Add(key,label,new CheckBox{Checked=value,Text="Sim",ForeColor=NexusColors.Text,AutoSize=true});return this;}
    internal Editor Choice(string key,string label,IEnumerable<object> choices,object? selected=null){var c=Ui.Combo(choices);if(selected!=null){foreach(var item in c.Items){if(Equals(item,selected)||(item is Opcao o&&selected is int id&&o.Id==id)){c.SelectedItem=item;break;}}}Add(key,label,c);return this;}
    internal Editor DateTimeField(string key,string label,DateTime local){var p=new DateTimePicker{Format=DateTimePickerFormat.Custom,CustomFormat="dd/MM/yyyy HH:mm",Value=local};Add(key,label,p);return this;}
    internal Editor Multi(string key,string label,IEnumerable<Opcao> choices,IEnumerable<int> selected){var c=new CheckedListBox{BackColor=NexusColors.Surface,ForeColor=NexusColors.Text,CheckOnClick=true,Height=175,IntegralHeight=false};var ids=selected.ToHashSet();foreach(var o in choices)c.Items.Add(o,ids.Contains(o.Id));Add(key,label,c);return this;}
    internal string Value(string key)=>((TextBox)_fields[key]).Text;
    internal string SelectedText(string key)=>((ComboBox)_fields[key]).SelectedItem?.ToString()??"";
    internal decimal Number(string key)=>Ui.Decimal(Value(key));
    internal decimal? OptionalNumber(string key)=>string.IsNullOrWhiteSpace(Value(key))?null:Number(key);
    internal bool Bool(string key)=>((CheckBox)_fields[key]).Checked;
    internal int Id(string key)=>Ui.Id((ComboBox)_fields[key]);
    internal T ChoiceValue<T>(string key) where T:struct,Enum => ((ComboBox)_fields[key]).SelectedItem is T v?v:throw new InvalidOperationException("Selecione uma opção.");
    internal DateTime Utc(string key)=>ErpService.LocalUtc(((DateTimePicker)_fields[key]).Value);
    internal int[] Ids(string key)=>((CheckedListBox)_fields[key]).CheckedItems.Cast<Opcao>().Select(x=>x.Id).ToArray();
}
