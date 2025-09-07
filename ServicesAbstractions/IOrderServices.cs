using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace ServicesAbstractions
{
    public interface IOrderServices
    {
        Task<OrderResultDto> GetOrderByIdAsync(Guid id);
        Task<IEnumerable<OrderResultDto>> GetOrdersByUserEmailAsync(string userEmail);
        Task<OrderResultDto> CreateOrderAsync(OrderRequestDto orderRequest, string userEmail);
    }
}
