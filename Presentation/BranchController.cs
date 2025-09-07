using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;
using ServicesAbstractions;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
    {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BranchController(IServiceManager serviceManager) : ControllerBase
        {

        [HttpGet]
        [Cache(60)]
        public async Task<IActionResult> GetAllBranches()
            {
            var branches = await serviceManager.BranchServices.GetAllBranshs();
            return Ok(branches);
            }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBranchById(Guid id)
            {
            var branch = await serviceManager.BranchServices.GetByID(id);
            return Ok(branch);
            }

        [HttpPost]
        public async Task<IActionResult> AddBranch(BranchDto branch)
            {
            await serviceManager.BranchServices.AddBransh(branch);
            return Ok(new { message = "Branch added successfully" });
            }

        [HttpPut]
        [Route("UpdateBranch/{id}")]
        public async Task<IActionResult> UpdateBranch([FromRoute] Guid id, BranchDto branch)
            {
            await serviceManager.BranchServices.UpdateBransh(id, branch);
            return Ok(new { message = "Branch updated successfully" });
            }

        [HttpDelete("DeleteBranch/{id}")]
        public async Task<IActionResult> DeleteBranch([FromRoute] Guid id)
            {
            await serviceManager.BranchServices.DeleteBranch(id);
            return Ok(new { message = "Branch deleted successfully" });
            }


        }
    }
