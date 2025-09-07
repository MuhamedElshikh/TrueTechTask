using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Services.Specifications
{
    public class ProductWithBranchesSpecification : BaseSpecifications<Product, Guid>
    {
        public ProductWithBranchesSpecification(Guid productId)
       : base(p => p.Id == productId)
        {
            AddInclude(p => p.BranchProducts);
            AddThenInclude("BranchProducts.Branch");
        }
    }
}
