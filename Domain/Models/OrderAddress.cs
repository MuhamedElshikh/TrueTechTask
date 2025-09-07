using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class OrderAddress :BaseEntity<Guid>
    {
        public OrderAddress() { }
        public OrderAddress(string fullName, string streetAddress, string city, string district, string country)
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            StreetAddress = streetAddress;
            City = city;
            District = district;
            Country = country;
        }
        public string FullName { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Country { get; set; }
    }
}
