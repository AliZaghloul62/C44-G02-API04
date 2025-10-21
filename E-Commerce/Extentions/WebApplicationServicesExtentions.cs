using Domain.Contracts;
using E_Commerce.MiddleWares;

namespace E_Commerce.Extentions
{
    public static class WebApplicationServicesExtensions
    {
        public static async Task<WebApplication> SeedDbAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();

            Console.WriteLine("Starting Database Initialization...");
            await dbInitializer.InitializerAsync();
            Console.WriteLine("Database Initialization Completed.");

            return app;
        }

        public static WebApplication UseCustomMiddleWareExceptions(this WebApplication app) 
        {
            app.UseMiddleware<GlobalExceptionHandlingMiddleWar>();
            return app;
        }
    
    }
}
