using RentalOfAudioandVideoProducts.Repositories;
using RentalOfAudioandVideoProducts.Repositories.Implementations;
using Unity;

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

            container.RegisterType<IGenreRepository, GenreRepository>();
            container.RegisterType<IPerformerRepository, PerformerRepository>();
            container.RegisterType<IActorRepository, ActorRepository>();
            container.RegisterType<ISellerRepository, SellerRepository>();
            container.RegisterType<ICustomerRepository, CustomerRepository>();
            container.RegisterType<IProductRepository, ProductRepository>();
            container.RegisterType<IRentalRepository, RentalRepository>();
            container.RegisterType<IRentalItemRepository, RentalItemRepository>();

            return container;
        }
    }
}