using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class BranchProductNotFoundExeption(Guid Productid , string BranchName) : NotFoundException($"Product with id: {Productid} not found in {BranchName} Branch ")
    {
    }
}
