using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
    {
    public class AddtoCartDto
        {
        public AddtoCartDto()
            {

            }
        public AddtoCartDto(string id)
            {
            Id = id;

            }

        public string Id { get; set; }

        public Guid BranchId { get; set; }
        public List<AddCartItemDto> CartItems { get; set; }
        }
    }
