using NexusPaper.Application.DTOs;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Application.Interfaces;

public interface IPermissionService
{
    // Apenas para exibir/ocultar opcoes na interface.
    bool Pode(Permissao permissao);
    // Operacoes reais devem revalidar o usuario no banco.
    Task<UsuarioSessaoDto> ExigirAsync(Permissao permissao, CancellationToken ct = default);
    // Escritas usam a mesma sessao transacional da operacao comercial.
    Task<UsuarioSessaoDto> ExigirAsync(IDataSession dados, Permissao permissao, CancellationToken ct = default);
}
