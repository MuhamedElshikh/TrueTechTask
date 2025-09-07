using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
    {
    public class Branches : BaseEntity<Guid>
        {
        public Branches()
            { }
        public Branches(string name, string location)
            {
            Id = Guid.NewGuid();
            Name = name;
            Location = location;
            }
        public string Name { get; set; }
        public string Location { get; set; } = string.Empty;
        public List<Product> Products { get; set; }
        public List<Orders> Orders { get; set; }
        public List<BranchProduct> BranchProducts { get; set; }
        }
    }
