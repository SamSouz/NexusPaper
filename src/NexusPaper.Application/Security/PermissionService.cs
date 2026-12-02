using NexusPaper.Application.DTOs;
using NexusPaper.Application.Exceptions;
using NexusPaper.Application.Interfaces;
using NexusPaper.Domain.Enums;

namespace NexusPaper.Application.Security;

public sealed class PermissionService(ISessionContext sessao, IDataSessionFactory fabrica) : IPermissionService
{
    public static bool Permitido(PerfilAcesso perfil, Permissao permissao)
    {
        if (!Enum.IsDefined(permissao)) return false;
        return perfil switch
        {
            PerfilAcesso.Administrador => true,
            PerfilAcesso.OperadorCaixa => permissao is Permissao.VisualizarDashboard
                or Permissao.RealizarVenda or Permissao.ConsultarVendas or Permissao.GerenciarClientes,
            PerfilAcesso.Estoquista => permissao is Permissao.VisualizarDashboard
                or Permissao.GerenciarProdutos or Permissao.GerenciarCategorias
                or Permissao.GerenciarFornecedores or Permissao.ConsultarEstoque
                or Permissao.AjustarEstoque or Permissao.GerenciarPedidos or Permissao.ReceberMercadorias,
            _ => false
        };
    }

    public bool Pode(Permissao permissao) => sessao.UsuarioAtual is { } usuario && Permitido(usuario.Perfil, permissao);

    public async Task<UsuarioSessaoDto> ExigirAsync(Permissao permissao, CancellationToken ct = default)
    {
        if (!Pode(permissao)) throw new AcessoNegadoException("Seu perfil não possui permissão para esta operação.");
        await using var dados = await fabrica.AbrirAsync(ct: ct).ConfigureAwait(false);
        return await ExigirAsync(dados, permissao, ct).ConfigureAwait(false);
    }

    public async Task<UsuarioSessaoDto> ExigirAsync(IDataSession dados, Permissao permissao, CancellationToken ct = default)
    {
        var atual = sessao.UsuarioAtual;
        if (atual is null || !Permitido(atual.Perfil, permissao))
            throw new AcessoNegadoException("Seu perfil não possui permissão para esta operação.");
        var usuario = await dados.Usuarios.BuscarPorIdAsync(atual.IdUsuario, bloquear: dados.TemTransacao, ct: ct).ConfigureAwait(false);
        if (usuario is null || !usuario.Ativo)
            throw new AcessoNegadoException("Sua conta não está disponível. Saia do sistema e procure o administrador.");
        var perfil = await dados.Perfis.BuscarPorIdAsync(usuario.IdPerfil, ct).ConfigureAwait(false);
        var perfilAtual = PerfilAcessoMapper.Converter(perfil?.Nome);
        if (perfilAtual != atual.Perfil || !Permitido(atual.Perfil, permissao) || !ReferenceEquals(sessao.UsuarioAtual, atual))
            throw new AcessoNegadoException("Sua sessão ou perfil foi alterado. Entre novamente no sistema.");
        return new UsuarioSessaoDto(usuario.IdUsuario, usuario.Nome, usuario.Email, atual.Perfil);
    }
}
