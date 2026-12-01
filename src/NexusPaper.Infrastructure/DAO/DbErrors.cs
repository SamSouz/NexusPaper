using MySqlConnector;
using NexusPaper.Application.Exceptions;

namespace NexusPaper.Infrastructure.DAO;

internal static class DbErrors
{
    internal static Exception Translate(MySqlException ex) => ex.Number switch
    {
        1044 or 1045 => new PersistenciaException("A conta MySQL nao foi autorizada. Confira usuario, senha e permissoes.", ex),
        1049 => new PersistenciaException("O banco nexus_paper nao foi encontrado.", ex),
        1062 => new ConflitoDadosException("Ja existe um registro com este identificador ou valor exclusivo.", ex),
        1451 => new ConflitoDadosException("Este registro possui vinculos e nao pode ser removido.", ex),
        1452 or 3819 => new ConflitoDadosException("Os dados violam uma regra de integridade do banco.", ex),
        1205 or 1213 => new PersistenciaException("Conflito temporario de acesso. A operacao deve ser desfeita e conferida.", ex),
        _ => new PersistenciaException("Nao foi possivel acessar o banco de dados.", ex)
    };
}
