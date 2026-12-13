using Ksd.BLL.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace WpfApp1;

public partial class App : Application
{
    public const string ConnectionString =
        "Host=localhost;Port=5432;Database=CSD;Username=postgres;Password=viktorfest03";

    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        var services = new ServiceCollection();
        services.AddKsd(ConnectionString);
        Services = services.BuildServiceProvider();

        base.OnStartup(e);
    }
}