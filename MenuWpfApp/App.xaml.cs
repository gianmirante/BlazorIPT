using Domain.Commands;
using Domain.Queries;
using Framework.Commands;
using Framework.Queries;
using Framework.Repository;
using MenuWpf.ViewModel;
using MenuWpfApp.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Windows;

namespace MenuWpf
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Load configuration
            var configBuilder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            var configuration = configBuilder.Build();

            // Setup Dependency Injection
            var services = new ServiceCollection();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // Register Repository
            services.AddSingleton<IMenuRepository>(new MenuRepository(connectionString));

            // Register Commands
            services.AddSingleton<ICreateMenuCommand, CreateMenuCommand>();
            services.AddSingleton<IUpdateMenuCommand, UpdateMenuCommand>();
            services.AddSingleton<IDeleteMenuCommand, DeleteMenuCommand>();

            // Register Queries
            services.AddSingleton<IGetAllMenuQuery, GetAllMenuQuery>();

            // Register ViewModels
            services.AddSingleton<HomeViewModel>();
            services.AddSingleton<MenuViewModel>();

            ServiceProvider = services.BuildServiceProvider();

            // Show Home View
            HomeViews homeView = new HomeViews();
            homeView.DataContext = ServiceProvider.GetRequiredService<HomeViewModel>();
            homeView.Show();
        }
    }
}