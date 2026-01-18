using Unity;
using LibraryManagement.Api.Repositories.Implementations;
using LibraryManagement.Api.Services;
using LibraryManagement.Api.Repositories.Interfaces;
using LibraryManagement.Api.Services.Interfaces;

namespace LibraryManagement.Api.DependencyInjection
{
    public static class UnityConfig
    {
        public static IUnityContainer Register(string connectionString)
        {
            var container = new UnityContainer();

            // Register connection string as singleton
            container.RegisterInstance(connectionString);

            // Repositories
            container.RegisterType<IBookRepository, BookRepository>();
            container.RegisterType<IBorrowRepository, BorrowRepository>();
            container.RegisterType<IUserRepository, UserRepository>();

            // Services
            container.RegisterType<ILibraryService, LibraryService>();

            return container;
        }
    }
}
