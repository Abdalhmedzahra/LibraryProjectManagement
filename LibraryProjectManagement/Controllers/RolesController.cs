using Domain;
using Domain.Authorization;
using Domain.RolesDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProjectManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Permissions.Users.View)]
    public class RolesController : ControllerBase
    {
        private readonly RoleManager<ApplicationRole> _roleManager;

        public RolesController(RoleManager<ApplicationRole> roleManager)
        {
            _roleManager = roleManager;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var roles = _roleManager.Roles.ToList()
                .Select(r => new RoleDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description,
                    PermissionsCount = 0
                });

            return Ok(roles);
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Users.Create)]
        public async Task<IActionResult> Create(CreateRoleRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _roleManager.RoleExistsAsync(model.Name))
                return BadRequest("Role already exists");

            var role = new ApplicationRole
            {
                Name = model.Name,
                Description = model.Description
            };

            await _roleManager.CreateAsync(role);
            return Ok("Role created successfully");
        }

        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Users.Edit)]
        public async Task<IActionResult> Update(string id, UpdateRoleRequest model)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
                return NotFound();

            role.Name = model.Name;
            role.Description = model.Description;

            await _roleManager.UpdateAsync(role);
            return Ok("Role updated successfully");
        }
    }
}
