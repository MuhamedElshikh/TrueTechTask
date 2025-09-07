using AutoMapper;
using Domain.Contracts;
using Domain.Exceptions;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Specifications;
using ServicesAbstractions;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
    {
    public class ProductService(IUnitOfWork unitOfWork, IMapper mapper , IAttachementServises _attachementServises) : IProductServices
        {
        public async Task AddProductAsync(AddProductDto product)
            {
            if ( product == null ) throw new NotFoundExeption("Resource not found");

            var branches = await unitOfWork.Repository<Branches, Guid>().GetAllAsync();
            if (branches == null || !branches.Any())throw new NotFoundExeption("Resource not found");

            if ( product.BranchProducts == null || !product.BranchProducts.Any() )
                throw new NotFoundExeption("Product must be associated with at least one branch");

            foreach ( var branchProduct in product.BranchProducts )
                {
                if ( !branches.Any(b => b.Id == branchProduct.BranchId) )
                    throw new BranchNotFoundException(branchProduct.BranchId);
                }
            var newProduct = mapper.Map<Product>(product);
            if (newProduct.PictureUrl is not null)
            {
                newProduct.PictureUrl =  _attachementServises.Upload(product.PictureUrl, "images");
            }
            await unitOfWork.Repository<Product, Guid>().AddAsync(newProduct);
            await unitOfWork.SaveChangesAsync();

            }

        public async Task DeleteProductAsync(Guid productId)
            {
            var product = await unitOfWork.Repository<Product, Guid>().GetBYIdAsync(productId);
            if ( product == null ) throw new ProductNotFoundException(productId);

            unitOfWork.Repository<Product, Guid>().Delete(product);
            await unitOfWork.SaveChangesAsync();

            }

        public async Task<IEnumerable<ProductBranchDto>> GetAllProductsAsync(BranchProductSpecificationsParameters pram)
            {
            var spec = new BranchProductSpecifications(pram);

            var branchProducts = await unitOfWork.Repository<BranchProduct, Guid>().GetAllAsync(spec);

            return mapper.Map<IEnumerable<ProductBranchDto>>(branchProducts);
            }



        public async Task<ProductBranchDto> GetProductByIdAsync(Guid BranchId, Guid productId)
            {
            var spec = new ProductWithBranchesSpecification(productId);

            var product = (await unitOfWork.Repository<Product, Guid>().GetAllAsync(spec))
                          .FirstOrDefault();

            if ( product == null )
                throw new ProductNotFoundException(productId);

            var branchProduct = product.BranchProducts
                                       .FirstOrDefault(bp => bp.BranchId == BranchId);

            if ( branchProduct == null )
                throw new BranchProductNotFoundExeption(productId,branchProduct.Branch.Name);

            return new ProductBranchDto
                {
                ProductId = product.Id,
                ProductName = product.Name,
                Description = product.Description,
                PictureUrl = product.PictureUrl,
                BranchId = branchProduct.BranchId,
                BranchName = branchProduct.Branch?.Name,
                Price = branchProduct.Price,
                Stock = branchProduct.Stock
                };

            }

        public async Task<IEnumerable<ProductsDto>> GetProductsByBranchAsync(Guid BranchId)
            {
            var branch = await unitOfWork.Repository<Branches, Guid>().GetBYIdAsync(BranchId);

            if ( branch == null ) throw new BranchNotFoundException(BranchId);
            if ( branch.BranchProducts == null || !branch.BranchProducts.Any() )
                throw new NotFoundExeption("No products found for this branch");
            var products = mapper.Map<IEnumerable<ProductsDto>>(branch.BranchProducts.Select(bp => bp.Product));
            return products;

            }

        public async Task UpdateProductAsync(Guid id, ProductsDto product)
            {
            var existingProduct = await unitOfWork.Repository<Product, Guid>().GetBYIdAsync(id);
            if ( existingProduct == null ) throw new ProductNotFoundException(id);
            mapper.Map(product , existingProduct);
            await unitOfWork.SaveChangesAsync();

            }
        }
    }
