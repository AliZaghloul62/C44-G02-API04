using Domain.Contracts;
using Domain.Entities;
using Persistance.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistance
{
    public class DbInitializer : IDbInitializer
    {
        private readonly StoreContext _storeContext;

        public DbInitializer(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }

        public async Task InitializerAsync()
        {
            try 
            {
                //Create Database IF It doesnt Exist && Apply Any Pending Migrations
                if (_storeContext.Database.GetPendingMigrations().Any())
                    await _storeContext.Database.MigrateAsync();




                if (!_storeContext.ProductTypes.Any())
                {
                    //Read Type From File As String 
                    var typeData = await File.ReadAllTextAsync("D:\\C#\\APi\\C43-G01-API02\\Infrastrucrure\\Persestance\\Data\\Seeding\\types.json");
                    //Transform to C# object
                    var types = JsonSerializer.Deserialize<List<ProductType>>(typeData);
                    //Add to Db & SaveChanges
                    if (types is not null && types.Any())
                    {
                        await _storeContext.ProductTypes.AddRangeAsync(types);
                        await _storeContext.SaveChangesAsync();
                    }
                }

                if (!_storeContext.ProductBrands.Any())
                {
                    var brandData = await File.ReadAllTextAsync("D:\\C#\\APi\\C43-G01-API02\\Infrastrucrure\\Persestance\\Data\\Seeding\\brands.json");
                    var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandData);

                    if (brands is not null && brands.Any())
                    {
                        await _storeContext.ProductBrands.AddRangeAsync(brands);  
                        await _storeContext.SaveChangesAsync();
                    }
                }

                if (!_storeContext.Products.Any())
                {
                    var productData = await File.ReadAllTextAsync("D:\\C#\\APi\\C43-G01-API02\\Infrastrucrure\\Persestance\\Data\\Seeding\\products.json");
                    var product = JsonSerializer.Deserialize<List<Product>>(productData);

                    if (product is not null && product.Any())
                    {
                        await _storeContext.Products.AddRangeAsync(product);
                        await _storeContext.SaveChangesAsync();
                    }
                }



            }
            catch (Exception ex)
            { }



        }
    }
}
