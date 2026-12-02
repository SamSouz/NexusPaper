using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NexusPaper.Application.Interfaces;
using NexusPaper.Application.Security;
using NexusPaper.Application.Services;
using NexusPaper.Infrastructure.Connection;
using NexusPaper.Infrastructure.Security;
using NexusPaper.Infrastructure.Transactions;

namespace NexusPaper.Desktop.Bootstrap;

internal static class NexusBootstrap
{
    internal static ServiceProvider CriarProvider()
    {
        string pasta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NexusPaper");
        Directory.CreateDirectory(pasta);
        var config = new ConfigurationBuilder()
            .SetBasePath(pasta)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables("NEXUSPAPER_")
            .Build();
        if (!uint.TryParse(config["Database:Port"] ?? "3306", out uint porta))
            throw new InvalidOperationException("Porta MySQL invalida.");
        var settings = new DatabaseSettings
        {
            Server = config["Database:Server"] ?? "127.0.0.1",
            Port = porta,
            Database = config["Database:Database"] ?? "nexus_paper",
            User = config["Database:User"] ?? "nexus_app",
            Password = config["Database:Password"] ?? string.Empty
        };
        (config as IDisposable)?.Dispose();
        settings.Validate();
        var services = new ServiceCollection();
        services.AddSingleton(settings);
        services.AddSingleton<MySqlConnectionFactory>();
        services.AddSingleton<IDataSessionFactory, MySqlDataSessionFactory>();
        services.AddSingleton<IDatabaseDiagnostics, DatabaseDiagnostics>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<SessionContext>();
        services.AddSingleton<ISessionContext>(sp => sp.GetRequiredService<SessionContext>());
        services.AddSingleton<IPermissionService, PermissionService>();
        services.AddSingleton<AuditoriaService>();
        services.AddSingleton<ErpService>();
        services.AddSingleton<AuthService>(); // uma sessao de usuario por processo
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    }
}
