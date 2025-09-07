using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Shared
    {
    public class AddProductDto
        {
        public AddProductDto()
            {
            }

        public AddProductDto(string name, string description, List<BranchProductDto> branchProducts)
            {
            Name = name;
            Description = description;
            BranchProducts = branchProducts;
            }

        public string Name { get; set; }
        public string Description { get; set; }
        public IFormFile? PictureUrl { get; set; }
        public List<BranchProductDto> BranchProducts { get; set; }





        }
    }
