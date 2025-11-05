using FMS_SERVER.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FMS_SERVER.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeMasterController : ControllerBase
    {
        public readonly AccMstIndContext Context_;
        public EmployeeMasterController(AccMstIndContext Context) 
        { 
            Context_ = Context;
        }
        [HttpGet("EmployeeData")]
        public async Task<List<EmployeeMaster>> GetEmployeeData()
        {
            return await Context_.EmployeeMasters.ToListAsync();
        }
    }
}
