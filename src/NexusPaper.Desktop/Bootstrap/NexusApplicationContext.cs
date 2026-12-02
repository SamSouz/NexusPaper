using Microsoft.Extensions.DependencyInjection;
using NexusPaper.Application.Interfaces;
using NexusPaper.Application.Services;
using NexusPaper.Desktop.Forms.Auth;
using NexusPaper.Desktop.Forms.Main;
using System.Windows.Forms;

namespace NexusPaper.Desktop.Bootstrap;

internal sealed class NexusApplicationContext : ApplicationContext
{
    private readonly IServiceProvider _provider;

    internal NexusApplicationContext(IServiceProvider provider)
    {
        _provider = provider;
        MostrarLogin();
    }

    private void MostrarLogin()
    {
        var login = new FrmLogin(_provider.GetRequiredService<AuthService>());
        login.FormClosed += (_, _) =>
        {
            if (login.Autenticado && _provider.GetRequiredService<ISessionContext>().UsuarioAtual is not null)
                MostrarSessao();
            else ExitThread();
        };
        login.Show();
    }

    private void MostrarSessao()
    {
        var principal = new FrmPrincipal(_provider.GetRequiredService<AuthService>(),
            _provider.GetRequiredService<ISessionContext>(), _provider.GetRequiredService<IPermissionService>(),
            _provider.GetRequiredService<ErpService>(), _provider.GetRequiredService<IDatabaseDiagnostics>());
        principal.FormClosed += (_, _) =>
        {
            if (principal.RetornarAoLogin) MostrarLogin();
            else ExitThread();
        };
        principal.Show();
    }
}
