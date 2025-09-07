using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Orders :BaseEntity<Guid>
    {
        public Orders()
        {
           
        }
        public Orders(string userEmail,Guid branchId, decimal totalAmount, List<OrderItem> orderItems, List<OrderAddress> shippingAddress)
        {
            Id = Guid.NewGuid();
            BranchId = branchId;
            TotalAmount = totalAmount;
            OrderItems = orderItems;
            ShippingAddress = shippingAddress;
            UserEmail = userEmail;
        }
        public string UserEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public decimal TotalAmount { get; set; }
        public Guid  BranchId { get; set; }
        public Branches Branch { get; set; }
        public List<OrderItem> OrderItems { get; set; }
        public List<OrderAddress> ShippingAddress { get; set; }
    }
}
