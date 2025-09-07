using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstractions
    {
    public interface IProductServices
        {
        Task<IEnumerable<ProductBranchDto>> GetAllProductsAsync(BranchProductSpecificationsParameters pram);
        Task<ProductBranchDto> GetProductByIdAsync(Guid BranchId, Guid productId);
        Task AddProductAsync(AddProductDto product);
        Task UpdateProductAsync(Guid id, ProductsDto product);
        Task DeleteProductAsync(Guid productId);
        Task<IEnumerable<ProductsDto>> GetProductsByBranchAsync(Guid BranchId);
        }
    }
