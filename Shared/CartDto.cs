using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
    {
    public class CartDto
        {
        public CartDto()
            {

            }
        public CartDto(string id)
            {
            Id = id;

            }

        public string Id { get; set; }
        public Guid BranchId { get; set; }
        public List<CartItemDto> CartItems { get; set; }
        }
    }
