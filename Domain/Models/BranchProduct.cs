using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class BranchProduct :BaseEntity<Guid>
    {
        public BranchProduct() { }
        public BranchProduct(Guid branchId , Guid productId , decimal price , int stock  )
        {
            Id = Guid.NewGuid();
            BranchId = branchId;
            ProductId = productId;
            Price = price;
            Stock = stock;
        }
        public Guid BranchId { get; set; }
        public Branches Branch { get; set; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
