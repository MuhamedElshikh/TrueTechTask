using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstractions
    {
    public interface IBranchServices
        {
        Task<IEnumerable<AllBranchesDto>> GetAllBranshs();
        Task<BranchDto> GetByID(Guid id);
        Task AddBransh(BranchDto branch);
        Task UpdateBransh(Guid id, BranchDto branch);
        Task DeleteBranch(Guid id);
        }
    }
