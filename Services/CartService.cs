using AutoMapper;
using Domain.Contracts;
using Domain.Exceptions;
using Domain.Models;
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
    public class CartService(ICartRepository cartRepository, IMapper mapper, IUnitOfWork unitOfWork) : ICartServices
    {
        public async Task<bool> DeleteCartAsync(string id)
        {
            var flag = await cartRepository.ClearCartAsync(id);
            if (!flag) throw new CartDeleteBadRequest();

            return flag;
        }

        public async Task<CartDto?> GetCustomerCartAsync(string email)
        {
            var cart = await cartRepository.GetCartAsync(email);
            return cart == null ? null : mapper.Map<CartDto>(cart);
        }

        public async Task<CartDto> RemoveCartItemAsync(string cartId, Guid productid)
        {

            var cart = await cartRepository.RemoveCartItem(cartId, productid);

            if (cart == null)
                return null;

            return mapper.Map<CartDto>(cart);
        }

        public async Task<CartDto?> UpdateCartAsync(AddtoCartDto Cart)
        {
            var UserCart = await cartRepository.GetCartAsync(Cart.Id);
            var existingBasket = mapper.Map<CartDto>(UserCart);

            if (existingBasket is null)
                existingBasket = new CartDto { Id = Cart.Id, BranchId = Cart.BranchId, CartItems = new List<CartItemDto>() };

            if (existingBasket.BranchId != Guid.Empty && existingBasket.BranchId != Cart.BranchId)
            {
                await cartRepository.ClearCartAsync(Cart.Id);

                existingBasket = new CartDto
                {
                    Id = Cart.Id,
                    BranchId = Cart.BranchId,
                    CartItems = new List<CartItemDto>()
                };
            }

            foreach (var item in Cart.CartItems)
            {
                var existingItem = existingBasket.CartItems.FirstOrDefault(i => i.ProductId == item.ProductId);

                var spec = new ProductWithBranchesSpecification(item.ProductId);
                var product = (await unitOfWork.Repository<Product, Guid>().GetAllAsync(spec))
                                                        .FirstOrDefault();

                if (product == null)
                    throw new ProductNotFoundException(item.ProductId);

                var branchProduct = product.BranchProducts
                                           .FirstOrDefault(bp => bp.BranchId == item.BranchId);

                if (branchProduct == null)
                    throw new BranchProductNotFoundExeption(item.ProductId, branchProduct.Branch.Name);

                if (item.Quantity > branchProduct.Stock)
                    throw new OutOfStokExpeption(item.ProductId);

                if (existingItem is not null)
                {
                    if (item.Quantity <= 0)
                    {
                        existingBasket.CartItems.Remove(existingItem);
                    }
                    else
                    {
                        existingItem.Quantity = item.Quantity;
                    }
                }
                else
                {
                    if (item.Quantity > 0)
                    {
                        var newItem = new CartItemDto
                        {
                            ProductId = item.ProductId,
                            BranchId = branchProduct.BranchId,
                            ProductName = product.Name,
                            PictureUrl = product.PictureUrl,
                            Price = branchProduct.Price ,
                            Quantity = item.Quantity,
                        };

                        existingBasket.CartItems.Add(newItem);
                    }
                }
            }

            // بعد ما يخلص اللوب كله
            var test = mapper.Map<Cart>(existingBasket);
            await cartRepository.UpdateCartAsync(test);

            return await GetCustomerCartAsync(Cart.Id);
        }


    }
}


