using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstractions
    {
    public interface ICartServices
        {
        Task<CartDto?> GetCustomerCartAsync(string userEmail);
        Task<CartDto?> UpdateCartAsync(AddtoCartDto Cart);
        Task<bool> DeleteCartAsync(string id);
        Task<CartDto> RemoveCartItemAsync(string cartId, Guid productid);
        }
    }
