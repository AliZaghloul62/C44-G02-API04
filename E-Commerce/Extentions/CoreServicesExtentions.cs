using Services.Abstractions;
using Services;

namespace E_Commerce.Extentions
{
    public static class CoreServicesExtentions
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection Services) 
        {
            Services.AddScoped<IServicesManager, servicesManager>();
           Services.AddAutoMapper(typeof(Services.AssemblyReference).Assembly);

            return Services;
        }

    }
}
