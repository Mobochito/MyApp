using ApplicationLayer.Interfaces;
using ApplicationLayer.UseCases;
using Data.Repositories;
using Domain;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace MyApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var databaseDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MyApp");
            Directory.CreateDirectory(databaseDirectory);

            var databasePath = Path.Combine(databaseDirectory, "people.db");
            var services = new ServiceCollection();

            services.AddSingleton(_ => new PeopleRepository(
                new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString()));
            services.AddSingleton<IAdd<PeopleEntity>>(provider => provider.GetRequiredService<PeopleRepository>());
            services.AddSingleton<IUpdate<PeopleEntity>>(provider => provider.GetRequiredService<PeopleRepository>());
            services.AddSingleton<IDelete<PeopleEntity>>(provider => provider.GetRequiredService<PeopleRepository>());
            services.AddSingleton<IGet<PeopleEntity>>(provider => provider.GetRequiredService<PeopleRepository>());

            services.AddTransient<AddPeopleUseCase>();
            services.AddTransient<UpdatePeopleUseCase>();
            services.AddTransient<DeletePeopleUseCase>();
            services.AddTransient<GetPeopleUseCase>();
            services.AddTransient<Form1>();

            using var serviceProvider = services.BuildServiceProvider();
            Application.Run(serviceProvider.GetRequiredService<Form1>());
        }
    }
}