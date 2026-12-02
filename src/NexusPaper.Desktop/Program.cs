using Microsoft.Extensions.DependencyInjection;
using NexusPaper.Application.Interfaces;
using NexusPaper.Desktop.Bootstrap;
using System.Windows.Forms;

namespace NexusPaper.Desktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = new System.Globalization.CultureInfo("pt-BR");
        System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = new System.Globalization.CultureInfo("pt-BR");
        ApplicationConfiguration.Initialize();
        try
        {
            using var provider = NexusBootstrap.CriarProvider();
            var diagnostico = Task.Run(() => provider.GetRequiredService<IDatabaseDiagnostics>().ConsultarAsync())
                .GetAwaiter().GetResult();
            if (diagnostico.Tabelas != 19)
            {
                MessageBox.Show("O banco não contém as 19 tabelas esperadas. Confira a Etapa 09.02.",
                    "Nexus Paper", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var contexto = new NexusApplicationContext(provider);
            global::System.Windows.Forms.Application.Run(contexto);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Falha na inicialização: {0}", ex.GetType().Name);
            MessageBox.Show("Não foi possível iniciar o Nexus Paper. Confira o serviço MySQL e a configuração local.",
                "Nexus Paper", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
