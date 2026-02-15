using DomainLayer.Interfaces;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;
using System.Text.Json;

namespace Persistence
{
    public class DataSeeding(StoreDbContext _dbContext) : IDataSeeding
    {
        public void DataSeed()
        {
            try
            {
                //check if there is any pending migrations before seeding
                if ( _dbContext.Database.GetPendingMigrations().Any() )
                    _dbContext.Database.Migrate();

                //check if there is any products in productBrand before seeding
                if ( !_dbContext.ProductBrands.Any() )
                {
                    //read files as string
                    var productBrand = File.ReadAllText(@"..\InfraStructure\Persistence\Data\DataSeed\brands.json");
                    //convert from string to c# objects
                    var productBrands = JsonSerializer.Deserialize<List<ProductBrand>>(productBrand);
                    if ( productBrands is not null && productBrands.Any() )
                    {
                        //add to table ProductBrands
                        _dbContext.ProductBrands.AddRange(productBrands);
                    }
                }

                if ( !_dbContext.ProductTypes.Any() )
                {
                    //read files as string
                    var productType = File.ReadAllText(@"..\InfraStructure\Persistence\Data\DataSeed\types.json");
                    //convert from string to c# objects
                    var productTypes = JsonSerializer.Deserialize<List<ProductType>>(productType);
                    if ( productTypes is not null && productTypes.Any() )
                    {
                        //add to table ProductTpes
                        _dbContext.ProductTypes.AddRange(productTypes);
                    }
                }

                if ( !_dbContext.Products.Any() )
                {
                    //read files as string
                    var product = File.ReadAllText(@"..\InfraStructure\Persistence\Data\DataSeed\products.json");
                    //convert from string to c# objects
                    var products = JsonSerializer.Deserialize<List<Product>>(product);
                    if ( products is not null && products.Any() )
                    {
                        //add to table Products
                        _dbContext.Products.AddRange(products);
                    }
                }
                _dbContext.SaveChanges();
            }
            catch ( Exception )
            {
                //TODO
            }

        }
    }
}
