using NexusPaper.Application.DTOs;
using NexusPaper.Application.Interfaces;
using NexusPaper.Application.Validators;
using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Application.Services;

// Facade modular: a interface nunca recebe uma sessao de dados ou DAO.
public sealed partial class ErpService
{
    private readonly IDataSessionFactory fabrica;
    private readonly IPermissionService permissoes;
    private readonly IPasswordHasher hasher;
    private readonly AuditoriaService auditoria;
    public ErpService(IDataSessionFactory fabrica, IPermissionService permissoes, IPasswordHasher hasher, AuditoriaService auditoria)
    { this.fabrica=fabrica; this.permissoes=permissoes; this.hasher=hasher; this.auditoria=auditoria; }
    private async Task<T> Ler<T>(Permissao p, Func<IDataSession,UsuarioSessaoDto,Task<T>> acao)
    {
        await using var d = await fabrica.AbrirAsync();
        var u = await permissoes.ExigirAsync(d,p);
        return await acao(d,u);
    }
    private async Task<T> Gravar<T>(Permissao p, Func<IDataSession,UsuarioSessaoDto,Task<T>> acao)
    {
        if (!permissoes.Pode(p)) throw new NexusPaper.Application.Exceptions.AcessoNegadoException("Seu perfil não possui permissão para esta operação.");
        await using var d = await fabrica.AbrirAsync(true);
        // Todas as escritas comerciais passam pelo mesmo protocolo de bloqueio.
        // Bloqueia os administradores em ordem de ID antes de bloquear o autor.
        // Serializacao conservadora adequada a uma unica loja academica.
        var perfis = await d.Perfis.ListarAsync();
        var admin = perfis.Single(x => x.Nome == "ADMINISTRADOR");
        await d.Usuarios.BloquearUsuariosDoPerfilAsync(admin.IdPerfil);
        var u = await permissoes.ExigirAsync(d,p);
        T resultado = await acao(d,u);
        await d.CommitAsync();
        return resultado;
    }
    private Task Audit(IDataSession d, UsuarioSessaoDto u, string acao, string tabela, int id, string descricao) =>
        auditoria.RegistrarAsync(d,u.IdUsuario,acao,tabela,id.ToString(),descricao);
    private static void Exigir(bool v,string msg) { if(!v) throw new InvalidOperationException(msg); }
    private static T Existe<T>(T? v,string msg="Registro não encontrado.") where T:class => v ?? throw new InvalidOperationException(msg);
    private static string Texto(string? v,int max,string nome) { var s=(v??"").Trim(); Exigir(s.Length>0&&s.Length<=max,$"{nome}: informe de 1 a {max} caracteres."); return s; }
    private static string? Opcional(string? v,int max,string nome) => string.IsNullOrWhiteSpace(v)?null:Texto(v,max,nome);
    private static string? Email(string? v) { if(string.IsNullOrWhiteSpace(v))return null; var s=EmailValidator.Normalizar(v); Exigir(EmailValidator.Valido(s),"E-mail inválido."); return s; }
    public static decimal Arredondar(decimal v)=>Math.Round(v,2,MidpointRounding.AwayFromZero);
    public static void ValidarValor(decimal v,bool positivo=false) => Exigir(v>=0&&(!positivo||v>0)&&v<=9999999999.99m&&v==Arredondar(v),"Valor monetário inválido (até duas casas decimais).");
    public static void ValidarQuantidade(decimal v,UnidadeMedida unidade,bool zero=false) => Exigir(Enum.IsDefined(unidade)&&v>=0&&(zero||v>0)&&v<=999999999.999m&&v==Math.Round(v,3)&&(unidade is UnidadeMedida.M or UnidadeMedida.KG||v==decimal.Truncate(v)),"Quantidade inválida para a unidade do produto.");
    private static string Digitos(string v)=>new(v.Where(char.IsAsciiDigit).ToArray());
    public static bool CpfValido(string cpf)
    {
        if(cpf.Length!=11||!cpf.All(char.IsAsciiDigit)||cpf.Distinct().Count()==1)return false;
        for(int n=9;n<=10;n++){int s=0;for(int i=0;i<n;i++)s+=(cpf[i]-'0')*(n+1-i); int r=s%11; if(cpf[n]-'0'!=(r<2?0:11-r))return false;}return true;
    }
    public static bool CnpjValido(string cnpj)
    {
        if(cnpj.Length!=14||!cnpj.Take(12).All(c=>char.IsAsciiDigit(c)||c is >= 'A' and <= 'Z')||!cnpj.Skip(12).All(char.IsAsciiDigit)||cnpj.Distinct().Count()==1)return false;
        for(int n=12;n<=13;n++){int s=0,w=2;for(int i=n-1;i>=0;i--){s+=(cnpj[i]-'0')*w;w=w==9?2:w+1;}int r=s%11;if(cnpj[n]-'0'!=(r<2?0:11-r))return false;}return true;
    }
    public static DateTime LocalUtc(DateTime v) => TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(v,DateTimeKind.Unspecified), Fuso());
    public static DateTime UtcLocal(DateTime v) => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(v,DateTimeKind.Utc),Fuso());
    private static TimeZoneInfo Fuso(){try{return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");}catch(TimeZoneNotFoundException){return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");}}
    public static (DateTime Inicio,DateTime Fim) Periodo(DateTime a,DateTime b){Exigir(a.Date<=b.Date,"Período inválido.");return(LocalUtc(a.Date),LocalUtc(b.Date.AddDays(1)));}
}
