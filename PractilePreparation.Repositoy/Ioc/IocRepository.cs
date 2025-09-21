using Microsoft.Extensions.DependencyInjection;
using PractilePreparation.Repositoy.Interfaces;
using PractilePreparation.Repositoy.Repositories;

namespace PractilePreparation.Repositoy.Ioc
{
    public static class IocRepository
    {
        public static void RegisterRepositories(this IServiceCollection services)
        {
            services.AddScoped<ICommonRepository, CommonRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
        }
    }
}