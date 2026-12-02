using Microsoft.VisualStudio.TestTools.UnitTesting;
using NexusPaper.Application.Security;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Tests.Unit;

[TestClass]
public sealed class PermissionServiceTests
{
    [TestMethod]
    public void AdministradorTemTodasPermissoesDefinidas()
    {
        foreach (var p in Enum.GetValues<Permissao>()) Assert.IsTrue(PermissionService.Permitido(PerfilAcesso.Administrador, p));
    }

    [TestMethod]
    public void CaixaNaoPossuiPermissoesAdministrativas()
    {
        var esperadas = new[] { Permissao.VisualizarDashboard, Permissao.RealizarVenda, Permissao.ConsultarVendas, Permissao.GerenciarClientes };
        foreach (var p in Enum.GetValues<Permissao>()) Assert.AreEqual(esperadas.Contains(p), PermissionService.Permitido(PerfilAcesso.OperadorCaixa, p));
    }

    [TestMethod]
    public void EstoquistaNaoPossuiPermissoesComerciaisDeVenda()
    {
        var esperadas = new[] { Permissao.VisualizarDashboard, Permissao.GerenciarProdutos, Permissao.GerenciarCategorias, Permissao.GerenciarFornecedores,
            Permissao.ConsultarEstoque, Permissao.AjustarEstoque, Permissao.GerenciarPedidos, Permissao.ReceberMercadorias };
        foreach (var p in Enum.GetValues<Permissao>()) Assert.AreEqual(esperadas.Contains(p), PermissionService.Permitido(PerfilAcesso.Estoquista, p));
    }

    [TestMethod]
    public void PerfilOuPermissaoDesconhecidosSaoNegados()
    {
        Assert.IsFalse(PermissionService.Permitido((PerfilAcesso)999, Permissao.VisualizarDashboard));
        Assert.IsFalse(PermissionService.Permitido(PerfilAcesso.Administrador, (Permissao)999));
        Assert.IsNull(PerfilAcessoMapper.Converter("OUTRO"));
    }
}
