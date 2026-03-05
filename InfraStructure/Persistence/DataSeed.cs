using DomainLayer.Interfaces;
using DomainLayer.Models.ProductModels;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;
using System.Text.Json;

namespace Persistence
{
    public class DataSeeding(StoreDbContext _dbContext) : IDataSeeding
    {
        public async Task DataSeedAsync()
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
                //check if there is any pending migrations before seeding
                if ( pendingMigrations.Any() )
                    await _dbContext.Database.MigrateAsync();

                //check if there is any products in productBrand before seeding
                if ( !_dbContext.ProductBrands.Any() )
                {
                    //read files as string
                    var productBrand = File.OpenRead(@"..\InfraStructure\Persistence\Data\DataSeed\brands.json");
                    //convert from string to c# objects
                    var productBrands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(productBrand);
                    if ( productBrands is not null && productBrands.Any() )
                    {
                        //add to table ProductBrands
                        await _dbContext.ProductBrands.AddRangeAsync(productBrands);
                    }
                }

                if ( !_dbContext.ProductTypes.Any() )
                {
                    //read files as string
                    var productType = File.OpenRead(@"..\InfraStructure\Persistence\Data\DataSeed\types.json");
                    //convert from string to c# objects
                    var productTypes = await JsonSerializer.DeserializeAsync<List<ProductType>>(productType);
                    if ( productTypes is not null && productTypes.Any() )
                    {
                        //add to table ProductTpes
                        await _dbContext.ProductTypes.AddRangeAsync(productTypes);
                    }
                }

                if ( !_dbContext.Products.Any() )
                {
                    //read files as string
                    var product = File.OpenRead(@"..\InfraStructure\Persistence\Data\DataSeed\products.json");
                    //convert from string to c# objects
                    var products = await JsonSerializer.DeserializeAsync<List<Product>>(product);
                    if ( products is not null && products.Any() )
                    {
                        //add to table Products
                        await _dbContext.Products.AddRangeAsync(products);
                    }
                }
                await _dbContext.SaveChangesAsync();
            }
            catch ( Exception )
            {
                //TODO
            }

        }
    }
}
