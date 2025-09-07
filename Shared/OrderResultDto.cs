using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class OrderResultDto
    {
        public string UserEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; }

        public decimal TotalAmount { get; set; }
        public Guid BranchId { get; set; }
        public List<OrderItemDto> OrderItems { get; set; }
    }
}
