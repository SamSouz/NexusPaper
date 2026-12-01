using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class PromocaoDao(MySqlDataSession session) : DaoBase(session), IPromocaoDao
{
    public Task<Promocao?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default) =>
        FindAsync("SELECT * FROM `Promocoes` WHERE `id_promocao` = @id" + LockClause(bloquear), EntityReaders.ReadPromocao, ct, ("@id", id));

    public Task<IReadOnlyList<Promocao>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Promocoes` WHERE (@termo IS NULL OR LOCATE(@termo, `nome`) > 0) AND (@ativo IS NULL OR ativo = @ativo) ORDER BY `id_promocao`", EntityReaders.ReadPromocao, ct, ("@termo", termo), ("@ativo", ativo));

    public Task<int> InserirAsync(Promocao item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `Promocoes` (`nome`, `descricao`, `tipo_desconto`, `valor_desconto`, `data_inicio`, `data_fim`, `ativo`) VALUES (@nome, @descricao, @tipo_desconto, @valor_desconto, @data_inicio, @data_fim, @ativo)", ct, ("@nome", item.Nome), ("@descricao", item.Descricao), ("@tipo_desconto", item.TipoDesconto), ("@valor_desconto", item.ValorDesconto), ("@data_inicio", item.DataInicio), ("@data_fim", item.DataFim), ("@ativo", item.Ativo));

    public Task<int> AtualizarAsync(Promocao item, CancellationToken ct = default) =>
        ExecuteAsync("UPDATE `Promocoes` SET `nome` = @nome, `descricao` = @descricao, `tipo_desconto` = @tipo_desconto, `valor_desconto` = @valor_desconto, `data_inicio` = @data_inicio, `data_fim` = @data_fim, `ativo` = @ativo WHERE `id_promocao` = @id_promocao", ct, ("@nome", item.Nome), ("@descricao", item.Descricao), ("@tipo_desconto", item.TipoDesconto), ("@valor_desconto", item.ValorDesconto), ("@data_inicio", item.DataInicio), ("@data_fim", item.DataFim), ("@ativo", item.Ativo), ("@id_promocao", item.IdPromocao));

    public Task<IReadOnlyList<Promocao>> ListarVigentesProdutoAsync(int idProduto, DateTime dataUtc, CancellationToken ct = default) =>
        QueryAsync("SELECT p.* FROM `Promocoes` p INNER JOIN `PromocaoProduto` pp ON pp.id_promocao = p.id_promocao INNER JOIN `Produtos` pr ON pr.id_produto = pp.id_produto WHERE pp.id_produto = @idProduto AND pp.ativo = 1 AND p.ativo = 1 AND pr.ativo = 1 AND p.data_inicio <= @dataUtc AND p.data_fim > @dataUtc ORDER BY p.id_promocao", EntityReaders.ReadPromocao, ct, ("@idProduto", idProduto), ("@dataUtc", dataUtc));

    public Task<IReadOnlyList<PromocaoProduto>> ListarVinculosAsync(int idPromocao, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `PromocaoProduto` WHERE id_promocao = @idPromocao ORDER BY id_produto", EntityReaders.ReadPromocaoProduto, ct, ("@idPromocao", idPromocao));

    public Task<int> SalvarVinculoAsync(PromocaoProduto item, CancellationToken ct = default) =>
        ExecuteAsync("INSERT INTO `PromocaoProduto` (id_promocao,id_produto,ativo) VALUES (@promocao,@produto,@ativo) ON DUPLICATE KEY UPDATE ativo = @ativo", ct, ("@promocao", item.IdPromocao), ("@produto", item.IdProduto), ("@ativo", item.Ativo));

    public Task<long> ContarUsosAsync(int idPromocao, CancellationToken ct = default) =>
        ScalarAsync<long>("SELECT COUNT(*) FROM `ItensVenda` WHERE id_promocao = @idPromocao", ct, ("@idPromocao", idPromocao));
}
