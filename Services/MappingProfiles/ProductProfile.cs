using AutoMapper;
using Domain.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
    {
    public class ProductProfile : Profile
        {
        public ProductProfile()
            {

            CreateMap<Product, ProductsDto>()
            .ForMember(dest => dest.BranchProducts, opt => opt.MapFrom(src => src.BranchProducts))
            .ReverseMap();

            CreateMap<BranchProduct, BranchProductDto>()
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Name))
                .ReverseMap();
            CreateMap<BranchProduct, ProductBranchDto>()
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Product.Description))
            .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom(src => src.Product.PictureUrl))
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Name))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
            .ForMember(dest => dest.Stock, opt => opt.MapFrom(src => src.Stock));

            CreateMap<Product, AddProductDto>()
                .ForMember(dest => dest.BranchProducts, opt => opt.MapFrom(src => src.BranchProducts))
                .ReverseMap();

            }
        }
    }
