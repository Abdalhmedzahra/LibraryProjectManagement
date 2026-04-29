using Domain;
using Domain.Authorization;
using Domain.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProjectManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        ////[Authorize(Policy = Permissions.Users.View)]

        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var users = _userManager.Users.ToList();
            var result = new List<UserDto>();

            foreach (var user in users)
            {
                result.Add(new UserDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    Email = user.Email,
                    IsActive = user.IsActive,
                    Roles = (await _userManager.GetRolesAsync(user)).ToList()
                });
            }

            return Ok(result);
        }


       [HttpPost("create")]
public async Task<IActionResult> Create([FromBody] CreateUserRequest model)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    if (await _userManager.FindByNameAsync(model.UserName) != null)
        return BadRequest(new { errors = new[] { "Username already exists" } });

    var user = new ApplicationUser
    {
        UserName = model.UserName,
        FullName = model.FullName,
        Email = model.Email,
        IsActive = true
    };

    var result = await _userManager.CreateAsync(user, model.Password);
    if (!result.Succeeded)
        return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

    // ✅ إضافة Role افتراضي
    if (await _roleManager.RoleExistsAsync("User"))
    {
        await _userManager.AddToRoleAsync(user, "User");
    }

    return Ok();
}



        
        [HttpPatch("{id}/toggle-active")]
        [Authorize(Policy = Permissions.Users.ToggleActive)]
        public async Task<IActionResult> ToggleActive(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);

            return Ok(new
            {
                user.Id,
                user.IsActive
            });
        }

        
        [HttpPost("{id}/roles")]
        [Authorize(Policy = Permissions.UserRoles.Manage)]
        public async Task<IActionResult> AssignRoles(string id, List<string> roles)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            foreach (var role in roles)
            {
                if (await _roleManager.RoleExistsAsync(role))
                    await _userManager.AddToRoleAsync(user, role);
            }

            return Ok("Roles updated successfully");
        }
        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Users.Edit)]
        public async Task<IActionResult> Update(string id, UpdateUserRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            user.FullName = model.FullName;
            user.Email = model.Email;

            await _userManager.UpdateAsync(user);
            return Ok("User updated successfully");
        }

        [HttpGet("{id}/roles")]
        [Authorize(Policy = Permissions.Users.View)]
        public async Task<IActionResult> GetUserRoles(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            return Ok(roles);
        }

        [HttpPost("{id}/roles")]
        [Authorize(Policy = Permissions.Users.Edit)]
        public async Task<IActionResult> UpdateUserRoles(string id, List<string> roles)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(user);

            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRolesAsync(user, roles);

            return Ok("Roles updated");
        }

    }
}
