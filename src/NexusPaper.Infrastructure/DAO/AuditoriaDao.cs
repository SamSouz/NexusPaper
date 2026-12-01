using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Enums;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Infrastructure.DAO;

internal sealed class AuditoriaDao(MySqlDataSession session) : DaoBase(session), IAuditoriaDao
{
    public Task<int> InserirAsync(RegistroAuditoria item, CancellationToken ct = default) =>
        InsertAsync("INSERT INTO `Auditoria` (`id_usuario`, `acao`, `entidade`, `id_registro`, `descricao`, `data_hora`) VALUES (@id_usuario, @acao, @entidade, @id_registro, @descricao, @data_hora)", ct, ("@id_usuario", item.IdUsuario), ("@acao", item.Acao), ("@entidade", item.Entidade), ("@id_registro", item.IdRegistro), ("@descricao", item.Descricao), ("@data_hora", item.DataHora));

    public Task<IReadOnlyList<RegistroAuditoria>> ListarAsync(DateTime? inicio = null, DateTime? fim = null, int? idUsuario = null, string? acao = null, string? entidade = null, CancellationToken ct = default) =>
        QueryAsync("SELECT * FROM `Auditoria` WHERE (@inicio IS NULL OR data_hora >= @inicio) AND (@fim IS NULL OR data_hora < @fim) AND (@idUsuario IS NULL OR id_usuario = @idUsuario) AND (@acao IS NULL OR acao = @acao) AND (@entidade IS NULL OR entidade = @entidade) ORDER BY data_hora DESC, id_auditoria DESC", EntityReaders.ReadRegistroAuditoria, ct, ("@inicio", inicio), ("@fim", fim), ("@idUsuario", idUsuario), ("@acao", acao), ("@entidade", entidade));
}
