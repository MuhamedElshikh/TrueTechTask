using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Domain.Contracts;
using Domain.Models;
using StackExchange.Redis;

namespace Presistence.Repositories
{
    public class CartRepository (IConnectionMultiplexer connectionMultiplexer) : ICartRepository
    {
        private readonly IDatabase _database = connectionMultiplexer.GetDatabase();
        public async Task<bool> ClearCartAsync(string Id)
        {
            return await _database.KeyDeleteAsync(Id);

        }

        public async Task<Cart?> GetCartAsync(string userEmail)
        {
            var redisValue = await _database.StringGetAsync(userEmail);
            if (redisValue.IsNullOrEmpty) return null;

            var cart = JsonSerializer.Deserialize<Cart>(redisValue);
            if (cart is null) return null;
            return cart;
        }

        public async Task<Cart?> UpdateCartAsync(Cart cart, TimeSpan? timeSpan = null)
        {
            if (cart == null || cart.Id is null)
                return null;

            var serializedCart = JsonSerializer.Serialize(cart);

            bool isCreated = await _database.StringSetAsync(
                cart.Id.ToString(),
                serializedCart,
                timeSpan ?? TimeSpan.FromDays(30) 
            );

            if (!isCreated) return null;

            var updatedCart = await GetCartAsync(cart.Id);
            return updatedCart;
        }
    }
}
