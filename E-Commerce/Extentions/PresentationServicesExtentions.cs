using E_Commerce.Factaries;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace E_Commerce.Extentions
{
    public static  class PresentationServicesExtentions
    {

        public static IServiceCollection AddPresentationServices(this IServiceCollection Services) 
        {
            
            Services.AddControllers().AddApplicationPart(typeof(PersentationLayer.AssemblyReference).Assembly);


            Services.Configure<ApiBehaviorOptions>(option =>
            {
                option.InvalidModelStateResponseFactory = ApiResponseFactory.CustomValidationErrors;
            });




            return Services;



        }



    }
}
