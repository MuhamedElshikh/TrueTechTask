using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Shared;

namespace Services.Specifications
{
    public class BranchProductSpecifications : BaseSpecifications<BranchProduct, Guid>
    {
        public BranchProductSpecifications(BranchProductSpecificationsParameters pram)
            : base(bp =>
                (!pram.BranchId.HasValue || bp.BranchId == pram.BranchId) &&
                (!pram.ProductId.HasValue || bp.ProductId == pram.ProductId))
        {
            AddInclude(bp => bp.Product);
            AddInclude(bp => bp.Branch);

            ApplyPagination(pram.PageSize, pram.PageIndex);
        }
    }
}
