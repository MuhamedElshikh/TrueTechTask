using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
    {
    public class AddCartItemDto
        {
        public Guid ProductId { get; set; }
        public Guid BranchId { get; set; }
        public int Quantity { get; set; }
        }
    }
