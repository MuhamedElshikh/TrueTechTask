using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Product : BaseEntity<Guid>
    {
        public Product()
        {
           
        }
        public Product(string name, string description, string pictureUrl ,List<BranchProduct> branchProducts , List<OrderItem> orderItems)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            PictureUrl = pictureUrl;
            BranchProducts = branchProducts;
            OrderItems = orderItems;
        }
        public string Name { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }

        public List<BranchProduct> BranchProducts { get; set; }
        public List<OrderItem> OrderItems { get; set; }
    }
}
