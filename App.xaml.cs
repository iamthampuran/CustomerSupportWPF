using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CustomerSupportWPF.Services;

namespace CustomerSupportWPF
{
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider;

        public App()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Register HttpClient
            services.AddHttpClient<ApiService>();

            // Register services
            services.AddSingleton<ApiService>();
            services.AddSingleton<AuthService>();
            services.AddSingleton<TicketService>();
            services.AddSingleton<NavigationService>();
        }

        public static T GetService<T>() where T : class
        {
            return ((App)Current)._serviceProvider?.GetRequiredService<T>() 
                ?? throw new InvalidOperationException($"Service {typeof(T)} not found");
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}
