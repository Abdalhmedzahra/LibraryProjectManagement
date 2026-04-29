using Domain;
using Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = Permissions.Users.View)]
public class RolePermissionsController : ControllerBase
{
    private readonly RoleManager<ApplicationRole> _roleManager;

    public RolePermissionsController(RoleManager<ApplicationRole> roleManager)
    {
        _roleManager = roleManager;
    }

    [HttpGet("{roleId}")]
    public async Task<IActionResult> GetPermissions(string roleId)
    {
        var role = await _roleManager.FindByIdAsync(roleId);
        if (role == null) return NotFound();

        var claims = await _roleManager.GetClaimsAsync(role);

        var permissions = claims
            .Where(c => c.Type == "Permission")
            .Select(c => c.Value)
            .ToList();

        return Ok(permissions);
    }

    [HttpPost("{roleId}")]
    public async Task<IActionResult> UpdatePermissions(
        string roleId,
        [FromBody] List<string> permissions
    )
    {
        var role = await _roleManager.FindByIdAsync(roleId);
        if (role == null) return NotFound();

        var currentClaims = await _roleManager.GetClaimsAsync(role);

        foreach (var claim in currentClaims.Where(c => c.Type == "Permission"))
        {
            await _roleManager.RemoveClaimAsync(role, claim);
        }

        foreach (var permission in permissions)
        {
            await _roleManager.AddClaimAsync(
                role,
                new Claim("Permission", permission)
            );
        }

        return Ok(new { success = true });


    }
}
