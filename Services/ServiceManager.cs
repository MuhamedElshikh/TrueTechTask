using AutoMapper;
using Domain.Contracts;
using Domain.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using ServicesAbstractions;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
    {
    public class ServiceManager(IUnitOfWork unitOfWork,
        IMapper mapper,
        ICartRepository cartRepository,
        UserManager<AppUser> userManager,
        IOptions<JwtOptions> options,
        IAttachementServises _attachementServises) : IServiceManager
        {
        public IAuthServices AuthServices { get; } = new AuthService(userManager, options);
        public IProductServices ProductServices { get; } = new ProductService(unitOfWork, mapper, _attachementServises);
        public ICartServices CartServices { get; } = new CartService(cartRepository, mapper, unitOfWork);
        public IOrderServices OrderServices { get; } = new OrderService(unitOfWork, mapper, cartRepository);
        public IBranchServices BranchServices { get; } = new BranchService(mapper, unitOfWork);

        }
    }
