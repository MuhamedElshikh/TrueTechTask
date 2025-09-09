using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Shared
{
    public class ProductsDto
    {
        public ProductsDto()
        {
        }
        public  ProductsDto(Guid id, string description , string name , string pictureUrl ,List<BranchProductDto> branchProductDtos )
        {
            Id = id;
            Description = description;
            Name = name;
            PictureUrl = pictureUrl;
            BranchProducts = branchProductDtos;

        }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public IFormFile PictureUrl { get; set; }
        public List<BranchProductDto> BranchProducts { get; set; }
    }
}
