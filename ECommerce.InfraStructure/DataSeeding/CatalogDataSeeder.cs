using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.Domain.Entities.Products;
using ECommerce.InfraStructure.DATA;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ECommerce.InfraStructure.DataSeeding
{
    internal class CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
			try
			{
				var pendingMigration = await dbContext.Database.GetPendingMigrationsAsync(ct);
				if (pendingMigration.Any())
					await dbContext.Database.MigrateAsync(ct);

				//seeding
				var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

				await SeedIfEmpatyAsync<ProductBrand, int>(seedRoot, "brands.json", ct);
                await SeedIfEmpatyAsync<ProductType, int>(seedRoot, "types.json", ct);
                await SeedIfEmpatyAsync<Product, int>(seedRoot, "products.json", ct);

				var res = await dbContext.SaveChangesAsync(ct);
				if (res > 0)
					logger.LogInformation($"{res} Rows Added");
				else
					logger.LogInformation($"DataBase Already Seeded");
            }
			catch (Exception ex)
			{
				logger.LogError(ex, ex.Message);
				throw;
			}
        }

		private async Task SeedIfEmpatyAsync<T,TKey>(string rootPath, string fileName, CancellationToken ct = default ) 
			              where T : BaseEntity<TKey>
		{
			if (await dbContext.Set<T>().AnyAsync(ct))
			{
				logger.LogInformation("Table Already Has Data");
				return;
			}

			var filePath = Path.Combine(rootPath, fileName);
			if (!File.Exists(filePath))
			{
				logger.LogWarning($"File {fileName} Is Not Exist");
				return;
		    }


			using var fileStream = File.OpenRead(filePath);
			var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, new JsonSerializerOptions()
			{
				PropertyNameCaseInsensitive = true
			}, ct);

			if(items?.Any() ?? false)
			{
				dbContext.Set<T>().AddRange(items);
			}
		}
    }
}
