using Data;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace WpfApplication {
        public partial class App : Application {
                public static IServiceProvider? ServiceProvider { get; private set; }
                public IConfiguration Configuration { get; private set; }

                public App() {
                        var builder = new ConfigurationBuilder()
                                .SetBasePath(AppContext.BaseDirectory)
                                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

                        Configuration = builder.Build();

                        var serviceCollection = new ServiceCollection();
                        ConfigureServices(serviceCollection);

                        ServiceProvider = serviceCollection.BuildServiceProvider();
                }

                private void ConfigureServices(IServiceCollection services) {
                        var connectionString = Configuration.GetConnectionString("DefaultConnection");

                        services.AddDbContext<DbSchronisko>(options => options.UseSqlServer(connectionString));

                        services.AddTransient<IPiesRepository, PiesRepository>();
                        services.AddTransient<PiesViewModel>();
                        services.AddTransient<MainWindow>();
                }

                protected override void OnStartup(StartupEventArgs e) {
                        base.OnStartup(e);

                        var mainWindow = ServiceProvider?.GetRequiredService<MainWindow>();
                        mainWindow?.Show();
                }
        }
}
