using NexusPaper.Domain.Enums;

namespace NexusPaper.Application.DTOs;

public sealed record UsuarioSessaoDto(int IdUsuario, string Nome, string Email, PerfilAcesso Perfil);
