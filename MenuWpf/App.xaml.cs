using Domain.Commands;
using Domain.Queries;
using Framework.Commands;
using Framework.Queries;
using Framework.Repository;
using MenuWpf.Framework.Data;
using MenuWpf.ViewModel;
using MenuWpf.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Windows;


namespace MenuWpf
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

    
                var rootPath = AppContext.BaseDirectory;

                var configBuilder = new ConfigurationBuilder()
                    .SetBasePath(rootPath)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

                var configuration = configBuilder.Build();

                var services = new ServiceCollection();

                var connectionString = configuration.GetConnectionString("DefaultConnection")
                                       ?? "Server=(localdb)\\MSSQLLocalDB;Database=MenuDB;Trusted_Connection=True;TrustServerCertificate=True;";

                services.AddSingleton<IMenuRepository>(new MenuRepository(connectionString));
                services.AddSingleton<AppDBContext>();

         
                services.AddSingleton<ICreateMenuCommand, CreateMenuCommand>();
                services.AddSingleton<IUpdateMenuCommand, UpdateMenuCommand>();
                services.AddSingleton<IDeleteMenuCommand, DeleteMenuCommand>();

                
                services.AddSingleton<IGetAllMenuQuery, GetAllMenuQuery>();

                services.AddSingleton<HomeViewModel>();
                services.AddSingleton<MenuViewModel>();

                ServiceProvider = services.BuildServiceProvider();

               
                var homeView = new HomeViews();
                homeView.DataContext = ServiceProvider.GetRequiredService<HomeViewModel>();
                homeView.Show();
            
            
        }
    }
}