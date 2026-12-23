using Catalog.Core.Entities;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Catalog.Infrastructure.Data.Context
{
    public static class BrandContextSeed
    {
        public static async Task SeedDataAsync (IMongoCollection<ProductBrand> brandCollection) 
        {
            var existBrand = await brandCollection.Find(b => true).AnyAsync();
            if (existBrand) 
                return;
            var Filepath = Path.Combine("Data", "SeedData", "brands.json");
            if (!File.Exists(Filepath))
                throw new FileNotFoundException($"The file {Filepath} was not found.");
            var brandData = await File.ReadAllTextAsync(Filepath);
            var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandData);
            if (brands.Any() is true )
            {
                await brandCollection.InsertManyAsync(brands);
            }

        }
    }
}
