using MySqlConnector;
using NexusPaper.Application.Exceptions;
using NexusPaper.Application.Interfaces;
using NexusPaper.Domain.Interfaces;
using NexusPaper.Infrastructure.DAO;

namespace NexusPaper.Infrastructure.Transactions;

internal sealed class MySqlDataSession : IDataSession
{
    private readonly MySqlConnection _connection;
    private readonly MySqlTransaction? _transaction;
    private bool _disposed;
    private bool _completed;
    private bool _commitIndeterminado;

    public bool TemTransacao => _transaction is not null && !_completed && !_disposed;
    public IPerfilDao Perfis { get; }
    public IUsuarioDao Usuarios { get; }
    public IClienteDao Clientes { get; }
    public ICategoriaDao Categorias { get; }
    public IProdutoDao Produtos { get; }
    public IFornecedorDao Fornecedores { get; }
    public IFornecedorProdutoDao FornecedorProdutos { get; }
    public IVendaDao Vendas { get; }
    public IPagamentoDao Pagamentos { get; }
    public IEstoqueDao Estoque { get; }
    public IMovimentacaoEstoqueDao MovimentacoesEstoque { get; }
    public IPedidoCompraDao PedidosCompra { get; }
    public IRecebimentoCompraDao RecebimentosCompra { get; }
    public IPromocaoDao Promocoes { get; }
    public IAuditoriaDao Auditoria { get; }
    public IDashboardDao Dashboard { get; }
    public IRelatorioDao Relatorios { get; }

    internal MySqlDataSession(MySqlConnection connection, MySqlTransaction? transaction)
    {
        _connection = connection;
        _transaction = transaction;
        Perfis = new PerfilDao(this);
        Usuarios = new UsuarioDao(this);
        Clientes = new ClienteDao(this);
        Categorias = new CategoriaDao(this);
        Produtos = new ProdutoDao(this);
        Fornecedores = new FornecedorDao(this);
        FornecedorProdutos = new FornecedorProdutoDao(this);
        Vendas = new VendaDao(this);
        Pagamentos = new PagamentoDao(this);
        Estoque = new EstoqueDao(this);
        MovimentacoesEstoque = new MovimentacaoEstoqueDao(this);
        PedidosCompra = new PedidoCompraDao(this);
        RecebimentosCompra = new RecebimentoCompraDao(this);
        Promocoes = new PromocaoDao(this);
        Auditoria = new AuditoriaDao(this);
        Dashboard = new DashboardDao(this);
        Relatorios = new RelatorioDao(this);
    }

    private void EnsureActive()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_completed) throw new InvalidOperationException("A sessao ja foi finalizada.");
    }

    internal MySqlCommand CreateCommand(string sql, bool escrita, params (string Nome, object? Valor)[] parametros)
    {
        EnsureActive();
        if (escrita && !TemTransacao)
            throw new InvalidOperationException("Toda escrita exige sessao transacional.");
        var cmd = _connection.CreateCommand();
        cmd.Transaction = _transaction;
        cmd.CommandText = sql;
        try
        {
            foreach (var (nome, valor) in parametros)
            {
                if (valor is DateTime dt && dt.Kind != DateTimeKind.Utc)
                    throw new ArgumentException("Datas de operacoes devem estar em UTC.", nome);
                cmd.Parameters.AddWithValue(nome, valor is Enum e ? DbEnum.Format(e) : valor ?? DBNull.Value);
            }
            return cmd;
        }
        catch { cmd.Dispose(); throw; }
    }

    public async Task CommitAsync(CancellationToken ct = default)
    {
        EnsureActive();
        if (_transaction is null) throw new InvalidOperationException("Sessao sem transacao.");
        ct.ThrowIfCancellationRequested();
        try
        {
            // Depois do envio do COMMIT, qualquer falha e tratada conservadoramente.
            await _transaction.CommitAsync(CancellationToken.None).ConfigureAwait(false);
            _completed = true;
        }
        catch (Exception ex)
        {
            _completed = true;
            _commitIndeterminado = true;
            throw new ResultadoOperacaoIndeterminadoException(
                "Nao foi possivel confirmar o resultado. Consulte o historico antes de repetir.", ex);
        }
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        EnsureActive();
        if (_transaction is null) throw new InvalidOperationException("Sessao sem transacao.");
        // O cancelamento da interface nao deve impedir a tentativa de rollback.
        await _transaction.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
        _completed = true;
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;
        try
        {
            // O driver desfaz uma transacao nao confirmada ao descarta-la.
            if (_transaction is not null) await _transaction.DisposeAsync().ConfigureAwait(false);
        }
        catch when (_commitIndeterminado)
        {
            // Preserve the original uncertain commit outcome; never retry automatically.
            System.Diagnostics.Trace.TraceWarning("Falha ao liberar transacao apos commit indeterminado.");
        }
        finally
        {
            try { await _connection.DisposeAsync().ConfigureAwait(false); }
            catch when (_commitIndeterminado)
            {
                System.Diagnostics.Trace.TraceWarning("Falha ao liberar conexao apos commit indeterminado.");
            }
        }
    }
}
