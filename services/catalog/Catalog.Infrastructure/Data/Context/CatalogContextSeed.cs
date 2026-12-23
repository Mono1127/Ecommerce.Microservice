using Catalog.Core.Entities;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Catalog.Infrastructure.Data.Context
{
    public static class CatalogContextSeed
    {
        public static async Task SeedDataAsync(IMongoCollection<Product> productCollection)
        {
            var existProduct = await productCollection.Find(p => true).AnyAsync();
            if (existProduct)
                return;
            var Filepath = Path.Combine("Data", "SeedData", "products.json");
            if (!File.Exists(Filepath))
                throw new FileNotFoundException($"The file {Filepath} was not found.");
            var productData = await File.ReadAllTextAsync(Filepath);
            var products = JsonSerializer.Deserialize<List<Product>>(productData);
            if (products.Any() is true)
            {
                await productCollection.InsertManyAsync(products);
            }

        }
    }
}
