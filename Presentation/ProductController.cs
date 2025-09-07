using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;
using ServicesAbstractions;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
    {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class ProductController(IServiceManager serviceManager) : ControllerBase
        {
        [HttpGet]
        public async Task<IActionResult> GetAllProducts([FromQuery] BranchProductSpecificationsParameters prams)
            {
            var products = await serviceManager.ProductServices.GetAllProductsAsync(prams);
            return Ok(products);
            }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductBranchDto>> GetProductById([FromQuery] Guid branchid, Guid id)
            {
            var result = await serviceManager.ProductServices.GetProductByIdAsync(branchid, id);

            if ( result == null ) throw new Exception("this product dos not exist");

            return Ok(result);
            }
        [HttpGet]
        [Route("GetProductsByBranch/{branchId}")]
        public async Task<IActionResult> GetProductsByBranch(Guid branchId)
            {
            var products = await serviceManager.ProductServices.GetProductsByBranchAsync(branchId);
            return Ok(products);
            }


        [HttpPost]
        public async Task<IActionResult> AddProduct(AddProductDto product)
            {
            await serviceManager.ProductServices.AddProductAsync(product);
            return Ok(new { message = "Product added successfully" });
            }

        [HttpPut]
        [Route("UpdateProduct/{id}")]
        public async Task<IActionResult> UpdateProduct([FromRoute] Guid id, ProductsDto product)
            {
            await serviceManager.ProductServices.UpdateProductAsync(id, product);
            return Ok(new { message = "Product updated successfully" });
            }

        [HttpDelete]
        [Route("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] Guid id)
            {
            await serviceManager.ProductServices.DeleteProductAsync(id);
            return Ok(new { message = "Product deleted successfully" });
            }

        }
    }
