using Catalog.Core.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Infrastructure.Data.Context
{
    public class CatalogContext : ICatalogContext
    {
        public IMongoCollection<Product> Products
        {
            get;
        }

        public IMongoCollection<ProductBrand> Brands
        {
            get;
        }

        public IMongoCollection<ProductType> Types
        {
            get; 
        }
        public CatalogContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration["DatabaseSettings:ConnectionString"]);
            var database = client.GetDatabase(configuration["DatabaseSettings:DatabaseName"]);

            Brands = database.GetCollection<ProductBrand>(configuration["DatabaseSettings:BrandCollection"]);
            Types = database.GetCollection<ProductType>(configuration["DatabaseSettings:TypeCollection"]);
            Products = database.GetCollection<Product>(configuration["DatabaseSettings:ProductCollection"]);


            _= BrandContextSeed.SeedDataAsync(Brands);
            _ = TypeContxetSeed.SeedDataAsync(Types);
            _ = CatalogContextSeed.SeedDataAsync(Products);


        }
    }
}
