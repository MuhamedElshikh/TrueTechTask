using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class OutOfStokExpeption (Guid id) : BadRequestException($"The product with id {id} is out of stock")
    {
    }
}
