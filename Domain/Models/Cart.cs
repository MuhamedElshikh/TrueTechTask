using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Cart
    {
        public Cart()
        {
        }
        public Cart(string id ,Guid branchId, IEnumerable<CartItems> items)
        {
            Id = id;
            
            BranchId = branchId;
            Items = items;
        }
        public string Id { get; set; }
       
        public Guid BranchId { get; set; }
        public Branches Branch { get; set; }
        public IEnumerable<CartItems> Items { get; set; }



    }
}
