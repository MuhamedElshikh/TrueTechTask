using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class OrderRequestDto
    {
        public OrderRequestDto() { }
        public OrderRequestDto(List<OrderItemDto> item, string email, AddrssDTO addrsses)
        {
            Email = email;
            Addrsses = addrsses;
            Item = item;

        }
        public string cartId { get; set; }
        public string Email { get; set; }
        public AddrssDTO Addrsses { get; set; }
        public List<OrderItemDto> Item { get; set; }

    }
}
