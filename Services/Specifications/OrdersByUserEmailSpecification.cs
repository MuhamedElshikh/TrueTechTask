using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Services.Specifications
{
    public class OrdersByUserEmailSpecification :BaseSpecifications<Orders,Guid>
    {
        public OrdersByUserEmailSpecification(string userEmail)
       : base(o => o.UserEmail == userEmail)
        {
            AddInclude(o => o.OrderItems);
            AddInclude(o => o.ShippingAddress);
        }
    }
}
