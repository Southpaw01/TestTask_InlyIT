using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Windows;
using TestTask_InlyIT_WPF.Services;
using TestTask_InlyIT_WPF.ViewModel;

namespace TestTask_InlyIT_WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; }

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var db = new AppDbContext())
            {
                db.EnsureDatabaseCreated();
            }

            var services = new ServiceCollection();

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });
            services.AddSingleton(mapperConfig.CreateMapper());

            services.AddSingleton<ApiService>();

            services.AddSingleton<MovieManager>();
            services.AddSingleton<FilterManager>();

            services.AddScoped<IFilterRepository, FilterRepository>();
            services.AddScoped<IMovieRepository, MovieRepository>();

            services.AddSingleton<MainViewModel>();
            services.AddTransient<MovieListViewModel>();
            services.AddTransient<MovieFavoriteListViewModel>();
            services.AddTransient<MovieDetailViewModel>();
            services.AddTransient<MovieShortViewModel>();

            services.AddSingleton<NavigationService>();
            services.AddSingleton<INavigationService>(sp => sp.GetRequiredService<NavigationService>());

            Services = services.BuildServiceProvider();

            var filterManager = Services.GetRequiredService<FilterManager>();
            await filterManager.InitializeFiltersAsync();

            var mainWindow = new MainWindow
            {
                DataContext = Services.GetRequiredService<MainViewModel>()
            };

            mainWindow.Show();
        }
    }

}
