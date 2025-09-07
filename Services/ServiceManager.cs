using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Contracts;
using Domain.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using ServicesAbstractions;
using Shared;

namespace Services
{
    public class ServiceManager(IUnitOfWork unitOfWork,
        IMapper mapper,
        ICartRepository cartRepository,
        ICacheRepository cacheRepository,
        UserManager<AppUser> userManager,
        IOptions<JwtOptions> options,
        IAttachementServises _attachementServises) : IServiceManager
    {
        public IAuthServices AuthServices { get; } = new AuthService(userManager, options);
        public ICacheServices CacheServices { get; } = new CacheService(cacheRepository);
        public IProductServices ProductServices { get; } = new ProductService(unitOfWork, mapper , _attachementServises);
        public ICartServices CartServices { get; } = new CartService(cartRepository, mapper);
        public IOrderServices OrderServices { get; } = new OrderService(unitOfWork, mapper, cartRepository);
        public IBranchServices BranchServices { get; } = new BranchService(mapper, unitOfWork);

    }
}
