using Microsoft.Extensions.DependencyInjection;
using NexusPaper.Application.Interfaces;
using NexusPaper.Application.Exceptions;
using NexusPaper.Desktop.Bootstrap;

namespace NexusPaper.Desktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            using var provider = NexusBootstrap.CriarProvider();
            // Diagnostico temporario antes do futuro login; nenhuma escrita no banco.
            var resultado = Task.Run(async () =>
            {
                var diagnostico = await provider.GetRequiredService<IDatabaseDiagnostics>().ConsultarAsync();
                await using var dados = await provider.GetRequiredService<IDataSessionFactory>().AbrirAsync();
                var perfis = await dados.Perfis.ListarAsync();
                var produtos = await dados.Produtos.ListarAsync();
                var vendas = await dados.Vendas.ListarAsync();
                int daos = await SmokeInfraestrutura.VerificarAsync(dados);
                return (diagnostico, perfis: perfis.Count, produtos: produtos.Count, vendas: vendas.Count, daos);
            }).GetAwaiter().GetResult();
            if (resultado.diagnostico.Tabelas != 19)
            {
                MessageBox.Show("O banco nao contem as 19 tabelas esperadas. Confira a Etapa 09.02.",
                    "Nexus Paper", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show($"Conexao MySQL estabelecida!\n\nBanco: {resultado.diagnostico.Banco}\n" +
                $"Servidor: {resultado.diagnostico.Versao}\nFuso: {resultado.diagnostico.FusoSessao}\n" +
                $"Tabelas: {resultado.diagnostico.Tabelas}\nPerfis: {resultado.perfis}\n" +
                $"Produtos: {resultado.produtos}\nVendas: {resultado.vendas}\nDAOs consultados: {resultado.daos}",
                "Nexus Paper | Diagnostico 09.03", MessageBoxButtons.OK, MessageBoxIcon.Information);
            global::System.Windows.Forms.Application.Run(new Form1());
        }
        catch (PersistenciaException ex)
        {
            MessageBox.Show(ex.Message + "\nConfira a configuracao local e o servico MySQL.",
                "Nexus Paper | Falha de conexao", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception)
        {
            MessageBox.Show("Nao foi possivel iniciar o Nexus Paper. Confira o servico MySQL, " +
                "as permissoes da conta nexus_app e o arquivo appsettings.Local.json em %LOCALAPPDATA%\\NexusPaper.",
                "Nexus Paper | Falha na inicializacao", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
