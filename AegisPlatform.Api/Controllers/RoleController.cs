using Microsoft.AspNetCore.Mvc;
using AegisPlatform.Service;

namespace AegisPlatform.Api.Controllers
{
    [ApiController]
    [Route("api/role")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetList()
        {
            return Ok(await _roleService.GetRoles());
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] string roleName)
        {
            await _roleService.CreateRole(roleName);
            return Ok();
        }
    }
}

