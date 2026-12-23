using Catalog.Core.Entities;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Catalog.Infrastructure.Data.Context
{
    public static class TypeContxetSeed
    {
        public static async Task SeedDataAsync(IMongoCollection<ProductType> typeCollection)
        {
            var existType = await typeCollection.Find(t => true).AnyAsync();
            if (existType)
                return;
            var Filepath = Path.Combine("Data", "SeedData", "types.json");
            if (!File.Exists(Filepath))
                throw new FileNotFoundException($"The file {Filepath} was not found.");
            var typeData = await File.ReadAllTextAsync(Filepath);
            var types = JsonSerializer.Deserialize<List<ProductType>>(typeData);
            if (types.Any() is true)
            {
                await typeCollection.InsertManyAsync(types);
            }

        }

    }
}
