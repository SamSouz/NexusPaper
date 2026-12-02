using NexusPaper.Application.DTOs;
using NexusPaper.Application.Interfaces;
using NexusPaper.Application.Security;
using NexusPaper.Application.Validators;
using NexusPaper.Domain.Entities;
using System.Text;

namespace NexusPaper.Application.Services;

public sealed class AuthService(IDataSessionFactory fabrica, IPasswordHasher hasher,
    SessionContext sessao, AuditoriaService auditoria)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    // Hash BCrypt publico da massa de demonstracao, usado somente para reduzir
    // a diferenca de tempo de verificacao de um usuario inexistente. Nunca autentica.
    private const string HashDummy = "$2b$12$PB.qxW2oLWW8xl.KmSw.1upFiP2Fdl7gcRFpxdATCSYVbsY7sZgtG";

    public async Task<UsuarioSessaoDto?> AutenticarAsync(string? email, string? senha, CancellationToken ct = default)
    {
        string normalizado = EmailValidator.Normalizar(email);
        if (!EmailValidator.Valido(normalizado) || string.IsNullOrEmpty(senha) || Encoding.UTF8.GetByteCount(senha) > 72)
            return null;
        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (sessao.UsuarioAtual is not null) throw new InvalidOperationException("Já existe uma sessão autenticada.");
            Usuario? candidato;
            await using (var consulta = await fabrica.AbrirAsync(ct: ct).ConfigureAwait(false))
            {
                candidato = await consulta.Usuarios.BuscarPorEmailAsync(normalizado, ct: ct).ConfigureAwait(false);
            }
            // BCrypt fora da transacao para nao manter bloqueios durante o calculo.
            bool senhaValida = await Task.Run(() => hasher.Verificar(senha, candidato?.SenhaHash ?? HashDummy), ct).ConfigureAwait(false);
            if (candidato is null || !candidato.Ativo || !senhaValida ||
                !string.Equals(EmailValidator.Normalizar(candidato.Email), normalizado, StringComparison.Ordinal)) return null;
            UsuarioSessaoDto resultado;
            await using (var dados = await fabrica.AbrirAsync(transacional: true, ct: ct).ConfigureAwait(false))
            {
                // Revalida o hash, email, status e perfil atuais, com bloqueio.
                var usuario = await dados.Usuarios.BuscarPorIdAsync(candidato.IdUsuario, bloquear: true, ct: ct).ConfigureAwait(false);
                if (usuario is null || !usuario.Ativo || usuario.SenhaHash != candidato.SenhaHash ||
                    !string.Equals(EmailValidator.Normalizar(usuario.Email), normalizado, StringComparison.Ordinal)) return null;
                var perfil = await dados.Perfis.BuscarPorIdAsync(usuario.IdPerfil, ct).ConfigureAwait(false);
                var acesso = PerfilAcessoMapper.Converter(perfil?.Nome);
                if (acesso is null) return null;
                resultado = new UsuarioSessaoDto(usuario.IdUsuario, usuario.Nome, usuario.Email, acesso.Value);
                await auditoria.RegistrarSessaoAsync(dados, usuario.IdUsuario, true, ct).ConfigureAwait(false);
                await dados.CommitAsync(ct).ConfigureAwait(false);
            }
            sessao.Iniciar(resultado);
            return resultado;
        }
        finally { _gate.Release(); }
    }

    // Retorna false se o registro de logout nao puder ser confirmado. A sessao
    // local e encerrada mesmo nessa situacao, sem manter o usuario conectado.
    public async Task<bool> EncerrarAsync()
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            var usuario = sessao.UsuarioAtual;
            sessao.Encerrar();
            if (usuario is null) return true;
            try
            {
                await using var dados = await fabrica.AbrirAsync(transacional: true).ConfigureAwait(false);
                await auditoria.RegistrarSessaoAsync(dados, usuario.IdUsuario, false).ConfigureAwait(false);
                await dados.CommitAsync().ConfigureAwait(false);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("Falha ao confirmar auditoria de logout: {0}", ex.GetType().Name);
                return false;
            }
        }
        finally { _gate.Release(); }
    }
}
