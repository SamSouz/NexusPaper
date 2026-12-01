using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class ProdutoDao(MySqlDataSession session) : DaoBase(session), IProdutoDao
{
    public Task<Produto?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Produtos` WHERE `id_produto` = @id" + LockClause(bloquear), EntityReaders.ReadProduto, ct, ("@id", id));

    public Task<IReadOnlyList<Produto>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Produtos` WHERE (@termo IS NULL OR LOCATE(@termo, `nome`) > 0 OR LOCATE(@termo, `sku`) > 0 OR LOCATE(@termo, `codigo_barras`) > 0) AND (@ativo IS NULL OR ativo = @ativo) ORDER BY `id_produto`", EntityReaders.ReadProduto, ct, ("@termo", termo), ("@ativo", ativo));

    public Task<int> InserirAsync(Produto item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `Produtos` (`id_categoria`, `nome`, `descricao`, `codigo_barras`, `sku`, `unidade_medida`, `preco_custo`, `preco_venda`, `estoque_minimo`, `ativo`) VALUES (@id_categoria, @nome, @descricao, @codigo_barras, @sku, @unidade_medida, @preco_custo, @preco_venda, @estoque_minimo, @ativo)", ct, ("@id_categoria", item.IdCategoria), ("@nome", item.Nome), ("@descricao", item.Descricao), ("@codigo_barras", item.CodigoBarras), ("@sku", item.Sku), ("@unidade_medida", item.UnidadeMedida), ("@preco_custo", item.PrecoCusto), ("@preco_venda", item.PrecoVenda), ("@estoque_minimo", item.EstoqueMinimo), ("@ativo", item.Ativo));

    public Task<int> AtualizarAsync(Produto item, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `Produtos` SET `id_categoria` = @id_categoria, `nome` = @nome, `descricao` = @descricao, `codigo_barras` = @codigo_barras, `sku` = @sku, `unidade_medida` = @unidade_medida, `preco_custo` = @preco_custo, `preco_venda` = @preco_venda, `estoque_minimo` = @estoque_minimo, `ativo` = @ativo WHERE `id_produto` = @id_produto", ct, ("@id_categoria", item.IdCategoria), ("@nome", item.Nome), ("@descricao", item.Descricao), ("@codigo_barras", item.CodigoBarras), ("@sku", item.Sku), ("@unidade_medida", item.UnidadeMedida), ("@preco_custo", item.PrecoCusto), ("@preco_venda", item.PrecoVenda), ("@estoque_minimo", item.EstoqueMinimo), ("@ativo", item.Ativo), ("@id_produto", item.IdProduto));

    public Task<Produto?> BuscarPorSkuAsync(string sku, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Produtos` WHERE sku = @sku", EntityReaders.ReadProduto, ct, ("@sku", sku));

    public Task<Produto?> BuscarPorCodigoBarrasAsync(string codigo, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Produtos` WHERE codigo_barras = @codigo", EntityReaders.ReadProduto, ct, ("@codigo", codigo));
}
