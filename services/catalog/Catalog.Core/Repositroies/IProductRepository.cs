using Catalog.Core.Entities;
using Catalog.Core.Specs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Core.Repositroies
{
    public interface IProductRepository
    {
        Task<Pagination<Product>> GetAllProductsAsync(CatalogSpecParams catalogSpecParams);
        Task<Product> GetProductByIdAsync(string id);
        Task<IEnumerable<Product>> GetProductsByBrandAsync(string name);
        Task<IEnumerable<Product>> GetProductsByNameAsync(string name);
        Task<Product> CreateProductAsync(Product product);
        Task<bool> UpdateProductAsync(Product product); 
        Task<bool> DeleteProductAsync(string id);
    }
}
