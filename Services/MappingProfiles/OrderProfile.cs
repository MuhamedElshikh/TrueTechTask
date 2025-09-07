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
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<OrderRequestDto, Orders>()
                .ForMember(dest => dest.ShippingAddress, opt => opt.MapFrom(oid => oid.Addrsses))
                .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(oid => oid.Item))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(oid => oid.Email))
                .ReverseMap();
            CreateMap<Orders, OrderResultDto>().ReverseMap();
        }
    }
}
