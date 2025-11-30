using ExampleWPF.Models.Entities;
using ExampleWPF.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace ExampleWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly string DatabaseName = "bibliotecadigital";
        private readonly string DatabaseStringConnection = "server=localhost;user=root;password=root;database=";
        public static IServiceProvider ServiceProvider { get; private set; }
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();
            services.AddDbContext<BibliotecadigitalContext>(options =>
            {
                options.UseMySql(DatabaseStringConnection + DatabaseName,
                    ServerVersion.AutoDetect(DatabaseStringConnection + DatabaseName));
            });
            services.AddScoped<LibrosRepository>();

            ServiceProvider = services.BuildServiceProvider();
        }
    }

}
