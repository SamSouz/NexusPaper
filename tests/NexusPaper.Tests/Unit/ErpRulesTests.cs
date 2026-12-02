using Microsoft.VisualStudio.TestTools.UnitTesting;
using NexusPaper.Application.Services;
using NexusPaper.Application.DTOs;
using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
namespace NexusPaper.Tests.Unit;
[TestClass]
public sealed class ErpRulesTests
{
    [TestMethod] public void ArredondamentoFinanceiro() => Assert.AreEqual(1.01m,ErpService.Arredondar(1.005m));
    [TestMethod] public void QuantidadeInteiraNaoAceitaFracao() => Assert.ThrowsExactly<InvalidOperationException>(()=>ErpService.ValidarQuantidade(1.5m,UnidadeMedida.UN));
    [TestMethod] public void QuantidadeFracionadaPermitida() => ErpService.ValidarQuantidade(1.125m,UnidadeMedida.KG);
    [TestMethod] public void QuantidadeNegativaRejeitada() => Assert.ThrowsExactly<InvalidOperationException>(()=>ErpService.ValidarQuantidade(-1,UnidadeMedida.UN));
    [TestMethod] public void CpfValidoEInvalido(){Assert.IsTrue(ErpService.CpfValido("52998224725"));Assert.IsFalse(ErpService.CpfValido("11111111111"));}
    [TestMethod] public void CnpjValidoEInvalido(){Assert.IsTrue(ErpService.CnpjValido("11222333000181"));Assert.IsFalse(ErpService.CnpjValido("11222333000182"));}
    [TestMethod] public void CnpjAlfanumerico(){Assert.IsTrue(ErpService.CnpjValido("12ABC34501DE35"));Assert.IsFalse(ErpService.CnpjValido("12ABC34501DE36"));}
    [TestMethod] public void MelhorDescontoNaoCumulativo(){var p=new Produto{IdProduto=1,Nome="Teste",PrecoVenda=30,UnidadeMedida=UnidadeMedida.UN};var a=new Promocao{IdPromocao=1,TipoDesconto=TipoDesconto.Percentual,ValorDesconto=10};var b=new Promocao{IdPromocao=2,TipoDesconto=TipoDesconto.Fixo,ValorDesconto=5};var l=ErpService.CalcularLinha(p,2,new[]{a,b});Assert.AreEqual(10m,l.Desconto);Assert.AreEqual(50m,l.Total);Assert.AreEqual(2,l.IdPromocao!.Value);}
    [TestMethod] public void DescontoLimitadoAoSubtotal(){var p=new Produto{IdProduto=1,PrecoVenda=2,UnidadeMedida=UnidadeMedida.UN};var l=ErpService.CalcularLinha(p,1,new[]{new Promocao{IdPromocao=1,TipoDesconto=TipoDesconto.Fixo,ValorDesconto=9}});Assert.AreEqual(0m,l.Total);}
    [TestMethod] public void DesempateMenorId(){var p=new Produto{IdProduto=1,PrecoVenda=10};var l=ErpService.CalcularLinha(p,1,new[]{new Promocao{IdPromocao=9,TipoDesconto=TipoDesconto.Fixo,ValorDesconto=1},new Promocao{IdPromocao=2,TipoDesconto=TipoDesconto.Percentual,ValorDesconto=10}});Assert.AreEqual(2,l.IdPromocao!.Value);}
    [TestMethod] public void PagamentoMistoComTroco()=>Assert.AreEqual(50m,ErpService.Troco(150,new(70,30,0,100)));
    [TestMethod] public void PagamentoInsuficiente()=>Assert.ThrowsExactly<InvalidOperationException>(()=>ErpService.Troco(100,new(30,0,0,50)));
    [TestMethod] public void PagamentoEletronicoExcedente()=>Assert.ThrowsExactly<InvalidOperationException>(()=>ErpService.Troco(100,new(101,0,0,0)));
    [TestMethod] public void VendaTotalZeroSemPagamento()=>Assert.AreEqual(0m,ErpService.Troco(0,new(0,0,0,0)));
    [TestMethod]
    public void FiltroCategoriaSelecionaSomenteIdCorreto()
    {
        var itens = new[] { new Produto { IdProduto = 1, IdCategoria = 1, Nome = "Caderno" },
            new Produto { IdProduto = 2, IdCategoria = 2, Nome = "Caderno" } };
        CollectionAssert.AreEqual(new[] { 2 }, ErpService.FiltrarProdutos(itens, 2).Select(p => p.IdProduto).ToArray());
        Assert.AreEqual(2, ErpService.FiltrarProdutos(itens, null).Length);
    }

    [TestMethod]
    public void FiltroCategoriaCombinaBuscaPorSku()
    {
        var itens = new[] { new Produto { IdProduto = 1, IdCategoria = 2, Sku = "CAD-001" },
            new Produto { IdProduto = 2, IdCategoria = 2, Sku = "CAN-001" },
            new Produto { IdProduto = 3, IdCategoria = 3, Sku = "CAD-002" } };
        CollectionAssert.AreEqual(new[] { 1 }, ErpService.FiltrarProdutos(itens, 2, " cad ").Select(p => p.IdProduto).ToArray());
        Assert.AreEqual(0, ErpService.FiltrarProdutos(itens, 4, "CAD").Length);
    }
}
