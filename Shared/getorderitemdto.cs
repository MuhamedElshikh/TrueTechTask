using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class getorderitemdto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }

        public Guid BranchId { get; set; }
        public string BranchName { get; set; }
        public int Quantity { get; set; }
        public decimal totalprice { get; set; }
    }
}
