using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class orderDto
    {
        public decimal TotalAmount { get; set; }
        public Guid BranchId { get; set; }
        public List<OrderItemDto> OrderItems { get; set; }
        public List<AddrssDTO> ShippingAddress { get; set; }
        public DateTimeOffset OrderDate { get; set; } 
       
    }
}
