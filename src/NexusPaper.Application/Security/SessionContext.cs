using NexusPaper.Application.DTOs;
using NexusPaper.Application.Interfaces;

namespace NexusPaper.Application.Security;

public sealed class SessionContext : ISessionContext
{
    private UsuarioSessaoDto? _usuario;
    public UsuarioSessaoDto? UsuarioAtual => Volatile.Read(ref _usuario);
    internal void Iniciar(UsuarioSessaoDto usuario) => Volatile.Write(ref _usuario, usuario);
    internal void Encerrar() => Volatile.Write(ref _usuario, null);
}
