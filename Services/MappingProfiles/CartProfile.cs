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
    public class CartProfile :Profile
    {
        public CartProfile()
        {

            CreateMap<Cart, CartDto>()
          .ForMember(dest => dest.CartItems, opt => opt.MapFrom(src => src.Items))
          .ReverseMap()
          .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.CartItems));
            CreateMap<CartItems, CartItemDto>().ReverseMap();

        }
    }
}
