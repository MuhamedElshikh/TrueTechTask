using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Contracts
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartAsync(string userEmail);
        Task<bool> ClearCartAsync(string Id);
        Task<Cart?> UpdateCartAsync(Cart cart , TimeSpan? timeSpan= null);
        Task<Cart> RemoveCartItem(string cartId, Guid productid);
    }
}
