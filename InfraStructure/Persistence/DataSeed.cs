using DomainLayer.Interfaces;
using DomainLayer.Models.IdentityModels;
using DomainLayer.Models.ProductModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;
using System.Text.Json;

namespace Persistence
{
    public class DataSeeding(StoreDbContext _dbContext,UserManager<AppUser> _userManager) : IDataSeeding
    {
        public async Task DataSeedAsync()
        {
            if ( !_dbContext.ProductBrands.Any() )
            {
                //read files as string
                var productBrand = File.OpenRead(@"..\InfraStructure\Persistence\Data\DataSeed\brands.json");
                //convert from string to c# objects
                var productBrands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(productBrand);
                if ( productBrands is not null && productBrands.Any() )
                {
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
                    await _dbContext.Products.AddRangeAsync(products);
                }
            }
            await _dbContext.SaveChangesAsync();
        }

        public async Task IdentityDataSeedAsync()
        {
            if ( !_userManager.Users.Any() )
            {
                var user = new AppUser()
                {
                    DisplayName = "Mohamed Taha",
                    Email = "medotaha804@gmail.com",
                    UserName = "MohamedTaha804",
                    PhoneNumber = "0123456789"
                };
                await _userManager.CreateAsync(user,"Pa$$w0rd");
            }
        }
    }
}
