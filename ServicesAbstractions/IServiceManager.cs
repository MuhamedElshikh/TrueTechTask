using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstractions
{
    public interface IServiceManager
    {
        IAuthServices AuthServices { get; }
        ICacheServices CacheServices { get; }
        IProductServices ProductServices { get; }
        ICartServices CartServices { get; }
        IOrderServices OrderServices { get; }
        IBranchServices BranchServices { get; }
    }
}
