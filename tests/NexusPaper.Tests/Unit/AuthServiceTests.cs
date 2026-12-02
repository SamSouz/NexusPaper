using Microsoft.VisualStudio.TestTools.UnitTesting;
using NexusPaper.Application.Exceptions;
using NexusPaper.Application.Security;
using NexusPaper.Application.Services;
using NexusPaper.Domain.Enums;
using NexusPaper.Tests.Fakes;

namespace NexusPaper.Tests.Unit;

[TestClass]
public sealed class AuthServiceTests
{
    private const string Email = "teste@nexus.example";
    private const string Senha = "senha-ficticia";
    private readonly FakeAuthDatabase _db = new();
    private readonly SessionContext _sessao = new();
    private AuthService Auth() => new(_db, new FakePasswordHasher(), _sessao, new AuditoriaService());

    [TestMethod]
    public async Task LoginValidoNormalizaEmailERegistraAuditoria()
    {
        var usuario = await Auth().AutenticarAsync("  TESTE@NEXUS.EXAMPLE  ", Senha);
        Assert.IsNotNull(usuario);
        Assert.AreEqual(PerfilAcesso.Administrador, usuario.Perfil);
        Assert.AreEqual(usuario, _sessao.UsuarioAtual);
        Assert.AreEqual(1, _db.Commits);
        Assert.AreEqual("LOGIN", _db.Eventos.Single().Acao);
        Assert.IsTrue(_db.BloqueioUsuarioSolicitado);
    }

    [TestMethod]
    public async Task SenhaIncorretaNaoCriaSessao()
    {
        Assert.IsNull(await Auth().AutenticarAsync(Email, "senha-errada"));
        Assert.IsNull(_sessao.UsuarioAtual);
        Assert.AreEqual(0, _db.Eventos.Count);
    }

    [TestMethod]
    public async Task UsuarioInexistenteNaoCriaSessao()
    {
        Assert.IsNull(await Auth().AutenticarAsync("outro@nexus.example", Senha));
        Assert.IsNull(_sessao.UsuarioAtual);
    }

    [TestMethod]
    public async Task UsuarioInativoNaoCriaSessao()
    {
        _db.Candidato!.Ativo = false;
        Assert.IsNull(await Auth().AutenticarAsync(Email, Senha));
        Assert.IsNull(_sessao.UsuarioAtual);
    }

    [TestMethod]
    public async Task SenhaAlteradaDuranteLoginImpedeAcesso()
    {
        _db.Atual!.SenhaHash = "novo-hash";
        Assert.IsNull(await Auth().AutenticarAsync(Email, Senha));
        Assert.AreEqual(0, _db.Commits);
    }

    [TestMethod]
    public async Task PerfilDesconhecidoImpedeAcesso()
    {
        _db.NomePerfil = "OUTRO";
        Assert.IsNull(await Auth().AutenticarAsync(Email, Senha));
        Assert.IsNull(_sessao.UsuarioAtual);
    }

    [TestMethod]
    public async Task FalhaNaAuditoriaNaoCriaSessao()
    {
        _db.FalharAuditoria = true;
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () => { await Auth().AutenticarAsync(Email, Senha); });
        Assert.IsNull(_sessao.UsuarioAtual);
        Assert.AreEqual(0, _db.Commits);
    }

    [TestMethod]
    public async Task FalhaNoCommitNaoCriaSessao()
    {
        _db.FalharCommit = true;
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () => { await Auth().AutenticarAsync(Email, Senha); });
        Assert.IsNull(_sessao.UsuarioAtual);
        Assert.AreEqual(0, _db.Eventos.Count);
    }

    [TestMethod]
    public async Task LogoutEncerraSessaoERegistraEvento()
    {
        var auth = Auth();
        await auth.AutenticarAsync(Email, Senha);
        Assert.IsTrue(await auth.EncerrarAsync());
        Assert.IsNull(_sessao.UsuarioAtual);
        Assert.AreEqual("LOGOUT", _db.Eventos.Last().Acao);
        Assert.AreEqual(2, _db.Commits);
    }

    [TestMethod]
    public async Task LogoutEncerraSessaoMesmoComFalhaNaAuditoria()
    {
        var auth = Auth();
        await auth.AutenticarAsync(Email, Senha);
        _db.FalharAuditoria = true;
        Assert.IsFalse(await auth.EncerrarAsync());
        Assert.IsNull(_sessao.UsuarioAtual);
    }

    [TestMethod]
    public async Task PerfilAlteradoDuranteSessaoImpedeOperacao()
    {
        await Auth().AutenticarAsync(Email, Senha);
        _db.NomePerfil = "OPERADOR_CAIXA";
        var permissoes = new PermissionService(_sessao, _db);
        await Assert.ThrowsExactlyAsync<AcessoNegadoException>(async () => { await permissoes.ExigirAsync(Permissao.GerenciarUsuarios); });
    }

    [TestMethod]
    public async Task UsuarioInativadoDuranteSessaoImpedeOperacao()
    {
        await Auth().AutenticarAsync(Email, Senha);
        _db.Atual!.Ativo = false;
        var permissoes = new PermissionService(_sessao, _db);
        await Assert.ThrowsExactlyAsync<AcessoNegadoException>(async () => { await permissoes.ExigirAsync(Permissao.VisualizarDashboard); });
    }
}
