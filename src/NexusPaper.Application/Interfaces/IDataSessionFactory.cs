namespace NexusPaper.Application.Interfaces;

public interface IDataSessionFactory
{
    // Consultas: false. Escritas: true. Uma sessao por operacao, uso sequencial.
    Task<IDataSession> AbrirAsync(bool transacional = false, CancellationToken ct = default);
}
