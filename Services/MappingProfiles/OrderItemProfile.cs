using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Models;
using Shared;

namespace Services.MappingProfiles
{
    public class OrderItemProfile : Profile
    {
        public OrderItemProfile() 
        {
            CreateMap<OrderItem, OrderItemDto>().ForMember(dest=>dest.Id ,opt=>opt.MapFrom(oid=>oid.Id))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(oid => oid.Quantity))
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(oid => oid.UnitPrice))
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(oid => oid.ProductId))
                .ReverseMap();
            CreateMap<OrderAddress, AddrssDTO>().ReverseMap();


        }
    }
}
