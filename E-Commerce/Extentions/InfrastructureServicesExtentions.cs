using Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Persistance;
using Persistance.BasketRepositry;
using Persistance.Data;
using Persistance.Repositories;
using Services;
using Services.Abstractions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace E_Commerce.Extentions
{
    public static class InfrastructureServicesExtentions
    {
        public static IServiceCollection AddInfrastructureServicesExtentions(this IServiceCollection Services,IConfiguration Configuration) 
        {
            Services.AddScoped<IDbInitializer, DbInitializer>();
            Services.AddScoped<IUintOfWork, UintOfWork>();
            Services.AddScoped<IServicesManager, servicesManager>();
            Services.AddScoped<IBasketServices, BasketSerevices>();

            Services.AddDbContext<StoreContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
            });

            // Add in-memory cache
            Services.AddMemoryCache();
            
            // Register a custom implementation that uses IMemoryCache
            Services.AddScoped<IBasketRepositry, InMemoryBasketRepository>();
     

            return Services;






        }

    }
}
