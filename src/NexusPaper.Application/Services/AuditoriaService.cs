using System.Globalization;
using NexusPaper.Application.Interfaces;
using NexusPaper.Domain.Entities;

namespace NexusPaper.Application.Services;

public sealed class AuditoriaService
{
    // A transacao pertence ao Service que coordena a operacao.
    internal async Task RegistrarAsync(IDataSession dados, int idUsuario, string acao,
        string entidade, string? idRegistro, string descricao, CancellationToken ct = default)
    {
        if (!dados.TemTransacao) throw new InvalidOperationException("A auditoria exige uma sessão transacional.");
        await dados.Auditoria.InserirAsync(new RegistroAuditoria
        {
            IdUsuario = idUsuario, Acao = acao, Entidade = entidade,
            IdRegistro = idRegistro, Descricao = descricao, DataHora = DateTime.UtcNow
        }, ct).ConfigureAwait(false);
    }

    internal Task RegistrarSessaoAsync(IDataSession dados, int idUsuario, bool login, CancellationToken ct = default) =>
        RegistrarAsync(dados, idUsuario, login ? "LOGIN" : "LOGOUT", "Usuarios",
            idUsuario.ToString(CultureInfo.InvariantCulture),
            login ? "Autenticação realizada com sucesso." : "Sessão encerrada.", ct);
}
