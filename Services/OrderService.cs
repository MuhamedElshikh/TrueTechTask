using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Contracts;
using Domain.Exceptions;
using Domain.Models;
using Domain.Models.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using Services.Specifications;
using ServicesAbstractions;
using Shared;

namespace Services
{
    public class OrderService (IUnitOfWork unitOfWork , IMapper mapper , ICartRepository cartRepository) : IOrderServices
    {

        public async Task<OrderResultDto> CreateOrderAsync(OrderRequestDto orderRequest, string userEmail)
        {
            var address = mapper.Map<AddrssDTO>(orderRequest.Addrsses);
            var cart = await cartRepository.GetCartAsync(userEmail);
            if (cart == null) throw new CartNotFoundException(userEmail);

            var orderItems = new List<OrderItem>();

            foreach (var item in cart.Items)
            {
                var product = await unitOfWork.Repository<Product, Guid>().GetBYIdAsync(item.ProductId);
                if (product == null) throw new ProductNotFoundException(item.ProductId);

                var branch = product.BranchProducts.FirstOrDefault(bp => bp.BranchId == cart.BranchId && bp.ProductId == item.ProductId);
                if (branch == null) throw new BranchProductNotFoundExeption(item.ProductId, branch.Branch.Name);
                if (branch.Stock < item.Quantity) throw new OutOfStokExpeption(item.ProductId);

                orderItems.Add(new OrderItem(item.ProductId, item.Quantity, branch.Price ,item.Name ,item.PictureUrl));
            }

            var totalAmount = orderItems.Sum(i => i.Quantity * i.UnitPrice);

            var shippingAddress = new List<OrderAddress>
            {
                mapper.Map<OrderAddress>(address)
            };

            var orderEntity = new Orders(userEmail, cart.BranchId, totalAmount, orderItems, shippingAddress);

            await unitOfWork.Repository<Orders, Guid>().AddAsync(orderEntity);
            foreach(var produt in orderItems) 
            {
                var spec = new ProductWithBranchesSpecification(produt.ProductId);

                var product = (await unitOfWork.Repository<Product, Guid>().GetAllAsync(spec))
                              .FirstOrDefault();

                var branchProduct = product.BranchProducts
                                           .FirstOrDefault(bp => bp.BranchId == cart.BranchId);
                branchProduct.Stock -= produt.Quantity;
                unitOfWork.Repository<BranchProduct,Guid>().Update(branchProduct);
            }
            cartRepository.ClearCartAsync(userEmail);
            await unitOfWork.SaveChangesAsync();
            return mapper.Map<OrderResultDto>(orderEntity);
        }

        public async Task<OrderResultDto> GetOrderByIdAsync(Guid id)
        {
         var order = await unitOfWork.Repository<Orders, Guid>().GetBYIdAsync(id);
            if (order == null) throw new OrderNotFoundException(id);
            var orderItems = new List<OrderItem>();

            foreach (var item in order.OrderItems)
            {
                var product = await unitOfWork.Repository<Product, Guid>().GetBYIdAsync(item.ProductId);
                if (product == null) throw new ProductNotFoundException(item.ProductId);

                var branch = product.BranchProducts.FirstOrDefault(bp => bp.BranchId == order.BranchId && bp.ProductId == item.ProductId);
                if (branch == null) throw new BranchProductNotFoundExeption(item.ProductId,branch.Branch.Name);
                if (branch.Stock < item.Quantity) throw new OutOfStokExpeption(item.ProductId);

                orderItems.Add(new OrderItem(item.ProductId, item.Quantity, branch.Price ,item.ProductName ,item.PictureUrl));
            }
            var result = mapper.Map<OrderResultDto>(order);
            return result;
        }

        public async Task<IEnumerable<OrderResultDto>> GetOrdersByUserEmailAsync(string userEmail)
        {
            var spec = new OrdersByUserEmailSpecification(userEmail);

            var orders = await unitOfWork.Repository<Orders, Guid>().GetAllAsync(spec);
            if (orders == null) throw new Exception("No orders found for this user");
            foreach (var order in orders)
            {
               
            }

            var result = mapper.Map<IEnumerable<OrderResultDto>>(orders);
            return result;
        }

    }
}
