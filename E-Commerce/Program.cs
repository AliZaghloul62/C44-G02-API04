using Domain.Contracts;
using E_Commerce.Extentions;
using E_Commerce.Factaries;
using E_Commerce.MiddleWares;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistance;
using Persistance.Data;
using Persistance.Repositories;
using Services;
using Services.Abstractions;

namespace E_Commerce
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Services
            
           
            builder.Services.AddControllers();
            builder.Services.AddInfrastructureServicesExtentions(builder.Configuration);
             builder.Services.AddCoreServices();
            builder.Services.AddPresentationServices();





            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            #endregion

            #region build
            var app = builder.Build();
            #endregion
            
            #region MiddleWars
            app.UseCustomMiddleWareExceptions();
            await app.SeedDbAsync();

            

        
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseStaticFiles();

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }

       
        #endregion

    }
}
