using Catalog.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Core.Repositroies
{
    public interface ITypeRepository
    {
        Task<IEnumerable<ProductType>> GetAllTypesAsync();
    }
}
