using DomainLayer.Interfaces;
using DomainLayer.Models.IdentityModels;
using DomainLayer.Models.OrderModels;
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
                var productBrand = File.OpenRead(@"..\InfraStructure\Persistence\Data\DataSeed\brands.json");
                var productBrands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(productBrand);
                if ( productBrands is not null && productBrands.Any() )
                {
                    await _dbContext.ProductBrands.AddRangeAsync(productBrands);
                }
            }

            if ( !_dbContext.ProductTypes.Any() )
            {
                var productType = File.OpenRead(@"..\InfraStructure\Persistence\Data\DataSeed\types.json");
                var productTypes = await JsonSerializer.DeserializeAsync<List<ProductType>>(productType);
                if ( productTypes is not null && productTypes.Any() )
                {
                    await _dbContext.ProductTypes.AddRangeAsync(productTypes);
                }
            }

            if ( !_dbContext.Products.Any() )
            {
                var product = File.OpenRead(@"..\InfraStructure\Persistence\Data\DataSeed\products.json");
                var products = await JsonSerializer.DeserializeAsync<List<Product>>(product);
                if ( products is not null && products.Any() )
                {
                    await _dbContext.Products.AddRangeAsync(products);
                }
            }
            if ( !_dbContext.DeliveryMethods.Any() )
            {
                var deliveryMethod = File.OpenRead(@"..\InfraStructure\Persistence\Data\DataSeed\delivery.json");
                var deliveryMethods = await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(deliveryMethod);
                if ( deliveryMethods is not null && deliveryMethods.Any() )
                {
                    await _dbContext.DeliveryMethods.AddRangeAsync(deliveryMethods);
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
