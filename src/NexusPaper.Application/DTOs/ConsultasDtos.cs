namespace NexusPaper.Application.DTOs;

public sealed record VendasIndicadoresDto(long Quantidade, decimal Faturamento);
public sealed record EstoqueIndicadoresDto(long ComSaldo, long Baixo, long Zerado);
public sealed record ProdutoDestaqueDto(int IdProduto, string Nome, decimal Faturamento);
public sealed record ProdutoVendidoDto(int IdProduto, string Nome, string Unidade, decimal Quantidade, decimal Desconto, decimal Faturamento);
public sealed record EstoqueRelatorioDto(int IdProduto, string Sku, string Nome, string Unidade, decimal Saldo, decimal Minimo, string Situacao);
public sealed record PagamentoRelatorioDto(string Forma, string Status, decimal Valor);
public sealed record RecebimentoRelatorioDto(int IdRecebimento, int IdPedido, int IdProduto, string Produto, string Unidade, decimal Quantidade, DateTime DataRecebimento);
public sealed record DiagnosticoBancoDto(string Banco, string Versao, string FusoSessao, long Tabelas);
