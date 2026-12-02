using NexusPaper.Domain.Enums;

namespace NexusPaper.Application.Security;

public static class PerfilAcessoMapper
{
    public static PerfilAcesso? Converter(string? nome) => nome switch
    {
        "ADMINISTRADOR" => PerfilAcesso.Administrador,
        "OPERADOR_CAIXA" => PerfilAcesso.OperadorCaixa,
        "ESTOQUISTA" => PerfilAcesso.Estoquista,
        _ => null
    };
}
