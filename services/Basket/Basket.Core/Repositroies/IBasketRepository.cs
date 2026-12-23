using Basket.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Basket.Core.Repositroies
{
    public interface IBasketRepository
    {
        Task <ShoppingCart> GetBasket(string userName);
        Task <ShoppingCart> UpdateBasket(ShoppingCart cart);
        Task DeleteBasket(string username);
    }
}
