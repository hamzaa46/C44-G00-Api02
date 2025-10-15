using System.Text.Json;

namespace Presistence.Data
{
    public class DataSeeding(StoreDbContext _dbContext) : IDataSeeding
    {

        public async Task SeedDataAsync()   
        {
            try
            {
                // Check for any pending migrations

                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();

                // Apply any pending migrations
                if (pendingMigrations.Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }
                if (!_dbContext.ProductBrands.Any())
                {
                    var ProductBrandsData = File.OpenRead("..//Infrastructure//Presistence//Data//DataSeed//brands.json");
                    var productBrands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(ProductBrandsData);

                    // Check if productBrands is not null  && Havig Values before adding to the context

                    if (productBrands is not null && productBrands.Any())
                        await _dbContext.ProductBrands.AddRangeAsync(productBrands); // AddRange is more efficient for adding multiple entities

                    // SaveChanges will be called outside this method to ensure all changes are saved together



                }

                if (!_dbContext.ProductTypes.Any())
                {
                    var ProductTypesData = File.OpenRead("..//Infrastructure//Presistence//Data//DataSeed//types.json");
                    // Deserialize the JSON data into a list of ProductType objects

                    var productTypes = await JsonSerializer.DeserializeAsync<List<ProductType>>(ProductTypesData);
                    if (productTypes is not null && productTypes.Any())
                        await _dbContext.ProductTypes.AddRangeAsync(productTypes);

                }

                if (!_dbContext.Products.Any())
                {
                    var ProductsData = File.OpenRead("..//Infrastructure//Presistence//Data//DataSeed//products.json");
                    var products = await JsonSerializer.DeserializeAsync<List<Product>>(ProductsData);
                    if (products is not null && products.Any())
                        await _dbContext.Products.AddRangeAsync(products);
                }
               await _dbContext.SaveChangesAsync(); // Save all changes at once 
            }
            catch (Exception ex)
            {

               // Exeption
            }

        }
    }
}
