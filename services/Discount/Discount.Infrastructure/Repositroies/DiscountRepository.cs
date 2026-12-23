using Dapper;
using Discount.Core.Entities;
using Discount.Core.Repositroies;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Discount.Infrastructure.Repositroies
{
    public class DiscountRepository : IDiscountRepository
    {
        private readonly IConfiguration _configuration;
        public DiscountRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<Coupon> GetDiscount(string productName)
        {
            await using var connection = new Npgsql.NpgsqlConnection(_configuration.GetValue<string>("DatabaseSettings:ConnectionString"));
            var cuopon = await connection.QueryFirstOrDefaultAsync<Coupon>("SELECT * FROM Coupon WHERE ProductName = @ProductName", new { ProductName = productName });
            if (cuopon == null)
            {
                return new Coupon { ProductName = "No Discount", Amount = 0, Description = "No Discount Available" };
            }
            return cuopon;
        }
        public async Task<bool> CreateDiscount(Coupon cuopon)
        {
            await using var connection = new Npgsql.NpgsqlConnection(_configuration.GetValue<string>("DatabaseSettings:ConnectionString"));
            var affected = await connection.ExecuteAsync("UPDATE Coupon SET Description = @Description, Amount = @Amount ,ProductName = @ProductName WHERE Id =@Id",
             new
             {
                 ProductName = cuopon.ProductName
                 ,
                 Description = cuopon.Description
                 ,
                 Amount = cuopon.Amount
                 ,
                 Id = cuopon.Id
             });
            if (affected == 0)
            {
                return false;
            }
            return true;
        }

        public async Task<bool> DeleteDiscount(string productName)
        {
            await using var connection = new Npgsql.NpgsqlConnection(_configuration.GetValue<string>("DatabaseSettings:ConnectionString"));
            var affected = await connection.ExecuteAsync("DELETE FROM Coupon WHERE ProductName = @ProductName ",
             new
             {
                 ProductName = productName
             });
            if (affected == 0)
            {
                return false;
            }
            return true;
        }


        public async Task<bool> UpdateDiscount(Coupon cuopon)
        {
            await using var connection = new Npgsql.NpgsqlConnection(_configuration.GetValue<string>("DatabaseSettings:ConnectionString"));
            var affected = await connection.ExecuteAsync("INSERT INTO Coupon (ProductName, Description, Amount) VALUES (@ProductName, @Description, @Amount)",
             new
             {
                 ProductName = cuopon.ProductName
                 ,
                 Description = cuopon.Description
                 ,
                 Amount = cuopon.Amount
             });
            if (affected == 0)
            {
                return false;
            }
            return true;
        }
    }
}
