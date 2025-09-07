using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Shared;

namespace Services.Specifications
{
    public class ProductSpecifications : BaseSpecifications<Product, Guid>
    {
        public ProductSpecifications(ProductSpecificationsParameters parameters) :
            base(p =>
                (string.IsNullOrEmpty(parameters.Search) || p.Name.ToLower().Contains(parameters.Search.ToLower())) &&
                (!parameters.BranchId.HasValue || p.BranchProducts.Any(bp => bp.BranchId == parameters.BranchId))
            )
        {
            ApplyIncludes();
            ApplySorting(parameters.Sort, parameters.BranchId);
            ApplyPagination(parameters.PageSize, parameters.PageIndex);
        }

        private void ApplyIncludes()
        {
            AddInclude(p => p.BranchProducts);                
        }

        private void ApplySorting(string? sort, Guid? branchId)
        {
            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort.ToLower())
                {
                    case "priceasc":
                        if (branchId.HasValue)
                            AddOrderBy(p => p.BranchProducts
                                .Where(bp => bp.BranchId == branchId.Value)
                                .Select(bp => bp.Price)
                                .FirstOrDefault());
                        else
                            AddOrderBy(p => p.BranchProducts.Min(bp => bp.Price));
                        break;

                    case "pricedesc":
                        if (branchId.HasValue)
                            AddOrderByDescending(p => p.BranchProducts
                                .Where(bp => bp.BranchId == branchId.Value)
                                .Select(bp => bp.Price)
                                .FirstOrDefault());
                        else
                            AddOrderByDescending(p => p.BranchProducts.Max(bp => bp.Price));
                        break;

                    case "nameasc":
                        AddOrderBy(p => p.Name);
                        break;

                    case "namedesc":
                        AddOrderByDescending(p => p.Name);
                        break;

                    default:
                        AddOrderBy(p => p.Name);
                        break;
                }
            }
            else
            {
                AddOrderBy(p => p.Name); // default sorting
            }
        }
    }
}
