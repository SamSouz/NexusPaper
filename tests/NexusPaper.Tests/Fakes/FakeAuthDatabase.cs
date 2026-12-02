using NexusPaper.Application.Interfaces;
using NexusPaper.Domain.Entities;
using NexusPaper.Domain.Interfaces;

namespace NexusPaper.Tests.Fakes;

internal sealed class FakeAuthDatabase : IDataSessionFactory, IUsuarioDao, IPerfilDao
{
    internal Usuario? Candidato { get; set; } = CriarUsuario();
    internal Usuario? Atual { get; set; } = CriarUsuario();
    internal string NomePerfil { get; set; } = "ADMINISTRADOR";
    internal bool FalharAuditoria { get; set; }
    internal bool FalharCommit { get; set; }
    internal bool BloqueioUsuarioSolicitado { get; private set; }
    internal int Commits { get; private set; }
    internal List<RegistroAuditoria> Eventos { get; } = [];

    private static Usuario CriarUsuario() => new()
    {
        IdUsuario = 1, IdPerfil = 1, Nome = "Administrador Teste", Email = "teste@nexus.example",
        SenhaHash = "hash-ficticio", Ativo = true
    };

    public Task<IDataSession> AbrirAsync(bool transacional = false, CancellationToken ct = default) =>
        Task.FromResult<IDataSession>(new Sessao(this, transacional));
    public Task<Usuario?> BuscarPorEmailAsync(string email, bool bloquear = false, CancellationToken ct = default) =>
        Task.FromResult(Candidato?.Email == email ? Candidato : null);
    public Task<Usuario?> BuscarPorIdAsync(int id, bool bloquear = false, CancellationToken ct = default)
    {
        BloqueioUsuarioSolicitado |= bloquear;
        return Task.FromResult(Atual?.IdUsuario == id ? Atual : null);
    }
    Task<Perfil?> IPerfilDao.BuscarPorIdAsync(int id, CancellationToken ct) =>
        Task.FromResult<Perfil?>(new Perfil { IdPerfil = id, Nome = NomePerfil });
    Task<IReadOnlyList<Perfil>> IPerfilDao.ListarAsync(CancellationToken ct) => throw new NotSupportedException();
    public Task<IReadOnlyList<Usuario>> ListarAsync(string? termo = null, bool? ativo = null, CancellationToken ct = default) => throw new NotSupportedException();
    public Task<int> InserirAsync(Usuario item, CancellationToken ct = default) => throw new NotSupportedException();
    public Task<int> AtualizarAsync(Usuario item, CancellationToken ct = default) => throw new NotSupportedException();
    public Task<int> RedefinirSenhaAsync(int id, string hash, CancellationToken ct = default) => throw new NotSupportedException();
    public Task<IReadOnlyList<Usuario>> BloquearUsuariosDoPerfilAsync(int idPerfil, CancellationToken ct = default) => throw new NotSupportedException();
    public Task<long> ContarAtivosPorPerfilAsync(int idPerfil, CancellationToken ct = default) => throw new NotSupportedException();

    private sealed class Sessao(FakeAuthDatabase db, bool transacional) : IDataSession, IAuditoriaDao
    {
        private readonly List<RegistroAuditoria> _pendentes = [];
        private bool _encerrada;
        public bool TemTransacao => transacional && !_encerrada;
        public IUsuarioDao Usuarios => db;
        public IPerfilDao Perfis => db;
        public IAuditoriaDao Auditoria => this;
        public IClienteDao Clientes => throw new NotSupportedException();
        public ICategoriaDao Categorias => throw new NotSupportedException();
        public IProdutoDao Produtos => throw new NotSupportedException();
        public IFornecedorDao Fornecedores => throw new NotSupportedException();
        public IFornecedorProdutoDao FornecedorProdutos => throw new NotSupportedException();
        public IVendaDao Vendas => throw new NotSupportedException();
        public IPagamentoDao Pagamentos => throw new NotSupportedException();
        public IEstoqueDao Estoque => throw new NotSupportedException();
        public IMovimentacaoEstoqueDao MovimentacoesEstoque => throw new NotSupportedException();
        public IPedidoCompraDao PedidosCompra => throw new NotSupportedException();
        public IRecebimentoCompraDao RecebimentosCompra => throw new NotSupportedException();
        public IPromocaoDao Promocoes => throw new NotSupportedException();
        public IDashboardDao Dashboard => throw new NotSupportedException();
        public IRelatorioDao Relatorios => throw new NotSupportedException();
        public Task<int> InserirAsync(RegistroAuditoria item, CancellationToken ct = default)
        {
            if (!TemTransacao || db.FalharAuditoria) throw new InvalidOperationException("Falha simulada.");
            _pendentes.Add(item);
            return Task.FromResult(_pendentes.Count);
        }
        public Task<IReadOnlyList<RegistroAuditoria>> ListarAsync(DateTime? inicio = null, DateTime? fim = null, int? idUsuario = null, string? acao = null, string? entidade = null, CancellationToken ct = default) => throw new NotSupportedException();
        public Task CommitAsync(CancellationToken ct = default)
        {
            if (!TemTransacao || db.FalharCommit) throw new InvalidOperationException("Falha simulada de commit.");
            db.Eventos.AddRange(_pendentes);
            db.Commits++;
            _encerrada = true;
            return Task.CompletedTask;
        }
        public Task RollbackAsync(CancellationToken ct = default) { _pendentes.Clear(); _encerrada = true; return Task.CompletedTask; }
        public ValueTask DisposeAsync() { _pendentes.Clear(); _encerrada = true; return ValueTask.CompletedTask; }
    }
}

internal sealed class FakePasswordHasher : IPasswordHasher
{
    public string GerarHash(string senha) => throw new NotSupportedException();
    public bool Verificar(string senha, string hash) => senha == "senha-ficticia" && hash == "hash-ficticio";
}
