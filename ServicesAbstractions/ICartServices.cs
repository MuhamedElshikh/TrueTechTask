using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace ServicesAbstractions
{
    public interface ICartServices
    {
        Task<CartDto?> GetCartAsync(string userEmail);
        Task<CartDto?> UpdateCartAsync(CartDto CartDto);
        Task<bool> DeleteCartAsync(string id);
    }
}
