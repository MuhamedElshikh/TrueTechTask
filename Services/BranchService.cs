using AutoMapper;
using Domain.Contracts;
using Domain.Exceptions;
using Domain.Models;
using ServicesAbstractions;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
    {
    public class BranchService(IMapper mapper, IUnitOfWork unitOfWork ) : IBranchServices
        {
        public async Task AddBransh(BranchDto branch)
        {
           
           var newBranch = mapper.Map<Branches>(branch);
            await unitOfWork.Repository<Branches, Guid>().AddAsync(newBranch);
            await unitOfWork.SaveChangesAsync();
            var allproduct = await unitOfWork.Repository<Product, Guid>().GetAllAsync();
            var branchProducts = allproduct
         .Select(p => new BranchProduct(
             branchId: newBranch.Id,
             productId: p.Id,
             price: 0,
             stock: 0
         )).ToList();
            await unitOfWork.Repository<BranchProduct, Guid>().AddRangeAsync(branchProducts);
            await unitOfWork.SaveChangesAsync();
        }
            

        public async Task DeleteBranch(Guid id)
            {
            var branch = await unitOfWork.Repository<Branches, Guid>().GetBYIdAsync(id);

            if ( branch == null ) throw new BranchNotFoundException(id);

            unitOfWork.Repository<Branches, Guid>().Delete(branch);
            await unitOfWork.SaveChangesAsync();
            }

        public async Task<IEnumerable<AllBranchesDto>> GetAllBranshs()
            {
            var branches = await unitOfWork.Repository<Branches, Guid>().GetAllAsync();
            return mapper.Map<IEnumerable<AllBranchesDto>>(branches);
            }

        public async Task<BranchDto> GetByID(Guid id)
            {
            var branch = await unitOfWork.Repository<Branches, Guid>().GetBYIdAsync(id);
            if ( branch == null ) throw new BranchNotFoundException(id);
            return mapper.Map<BranchDto>(branch);
            }

        public async Task UpdateBransh(Guid id, BranchDto branch)
            {
            var GetBranch = await unitOfWork.Repository<Branches, Guid>().GetBYIdAsync(id);
            if ( GetBranch == null ) throw new BranchNotFoundException(id);
            if ( branch == null ) throw new NotFoundExeption("One or more inputs are missing");

            var mappedBranch = mapper.Map(branch, GetBranch);
            unitOfWork.Repository<Branches, Guid>().Update(mappedBranch);
            await unitOfWork.SaveChangesAsync();
            }


        }
    }
