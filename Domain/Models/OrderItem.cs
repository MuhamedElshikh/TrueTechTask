using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class OrderItem :BaseEntity<Guid>
    {
        public OrderItem()
        {
        }
        public OrderItem( Guid productId, int quantity, decimal unitPrice ,string productName,string pictureUrl)
        {
            Id = Guid.NewGuid();
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
            ProductName = productName;
            PictureUrl = pictureUrl;

        }
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string ProductName { get; set; }
        public string PictureUrl { get; set; }

        public Orders Order { get; set; }
        public Product Product { get; set; }
    }
}
