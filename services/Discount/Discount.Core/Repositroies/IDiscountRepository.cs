using Discount.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Discount.Core.Repositroies
{
    public interface IDiscountRepository
    {
        Task<Coupon> GetDiscount(string productName);
        Task<bool> CreateDiscount(Coupon cuopon);
        Task<bool> UpdateDiscount(Coupon cuopon);
        Task<bool> DeleteDiscount(string productName);
    }
}
