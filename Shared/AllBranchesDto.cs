using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
    {
    public class AllBranchesDto
        {

        public AllBranchesDto()
            {
            }

        public AllBranchesDto(Guid id, string name, string location)
            {
            Id = id;
            Name = name;
            Location = location;
            }


        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }

        }
    }
