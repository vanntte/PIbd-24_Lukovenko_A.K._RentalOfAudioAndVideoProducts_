using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging;
using RentalOfAudioandVideoProducts.Data;
using RentalOfAudioandVideoProducts.Reports;
using RentalOfAudioandVideoProducts.Repositories;
using RentalOfAudioandVideoProducts.Repositories.Implementations;
using Serilog;
using Unity;
using Unity.Lifetime;
using Unity.Microsoft.Logging;

namespace RentalOfAudioandVideoProducts
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(CreateContainer().Resolve<FormMain>());
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();

            container.AddExtension(new LoggingExtension(CreateLoggerFactory()));
            container.RegisterType<DataContext>(new TransientLifetimeManager());

            container.RegisterType<IGenreRepository, GenreRepository>();
            container.RegisterType<IPerformerRepository, PerformerRepository>();
            container.RegisterType<IActorRepository, ActorRepository>();
            container.RegisterType<ISellerRepository, SellerRepository>();
            container.RegisterType<ICustomerRepository, CustomerRepository>();
            container.RegisterType<IProductRepository, ProductRepository>();
            container.RegisterType<IRentalRepository, RentalRepository>();
            container.RegisterType<IRentalItemRepository, RentalItemRepository>();

            container.RegisterType<WordDirectoryReport>();
            container.RegisterType<ExcelOperationsReport>();
            container.RegisterType<PdfChartReport>();

            return container;
        }

        private static LoggerFactory CreateLoggerFactory()
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddSerilog(new LoggerConfiguration()
                .ReadFrom.Configuration(new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build())
                .CreateLogger());
            return loggerFactory;
        }
    }
}