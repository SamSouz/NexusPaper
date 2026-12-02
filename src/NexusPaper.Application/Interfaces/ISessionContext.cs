using NexusPaper.Application.DTOs;

namespace NexusPaper.Application.Interfaces;

public interface ISessionContext
{
    UsuarioSessaoDto? UsuarioAtual { get; }
}
