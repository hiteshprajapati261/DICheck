using Microsoft.Extensions.DependencyInjection;
using PractilePreparation.Services.Interfaces;
using PractilePreparation.Services.Services;

namespace PractilePreparation.Services.Ioc
{
    public static class IocService
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<ICommonService, CommonService>();
            services.AddScoped<IUserService, UserService>();
        }
    }
}