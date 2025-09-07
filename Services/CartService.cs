using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Contracts;
using Domain.Exceptions;
using Domain.Models;
using ServicesAbstractions;
using Shared;

namespace Services
{
    public class CartService (ICartRepository cartRepository ,IMapper mapper ) : ICartServices
    {
        public async Task<bool> DeleteCartAsync(string id)
        {
            var flag = await cartRepository.ClearCartAsync(id);
            if (!flag) throw new CartDeleteBadRequest();

            return flag;
        }

        public async Task<CartDto?> GetCartAsync(string email)
        {
            var cart = await cartRepository.GetCartAsync(email);
            return  cart == null ? null : mapper.Map<CartDto>(cart);
        }

        public async Task<CartDto?> UpdateCartAsync(CartDto CartDto)
        {
            
            var getcart = await cartRepository.GetCartAsync(CartDto.Id);
            if(getcart == null)
            {
                var cart = mapper.Map<Cart>(CartDto);
                cart = await cartRepository.UpdateCartAsync(cart);
                if (cart is null) throw new CartCreateOrUpdateException();
                var result = mapper.Map<CartDto>(cart);
                return result;
            }
            else if (getcart.Items.Any())
                    {
                foreach (var item in getcart.Items)
                {
                    getcart.Items.ToList().Add(item);
                }
                await cartRepository.UpdateCartAsync(getcart);
                if (getcart is null) throw new CartCreateOrUpdateException();
                var result = mapper.Map<CartDto>(getcart);
                return result;
            }
            throw new CartCreateOrUpdateException();

            }
                
           
        }
    }

