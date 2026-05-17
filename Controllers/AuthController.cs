namespace CrudApiDemo.Controllers
{
    using CrudApiDemo.Models;
    using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(string email, string password)
    {
        var user = new ApplicationUser { UserName = email, Email = email };

        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok("User created");
    }

    // [HttpPost("login")]
    // public async Task<IActionResult> Login(string email, string password)
    // {
    //     var user = await _userManager.FindByEmailAsync(email);

    //     if (user == null || !await _userManager.CheckPasswordAsync(user, password))
    //         return Unauthorized();

    //     var tokenHandler = new JwtSecurityTokenHandler();
    //     var key = Encoding.UTF8.GetBytes("THIS_IS_SECRET_KEY");

    //     var token = new JwtSecurityToken(
    //         claims: new[] { new Claim(ClaimTypes.Name, user.Email ?? string.Empty) },
    //         expires: DateTime.UtcNow.AddHours(1),
    //         signingCredentials: new SigningCredentials(
    //             new SymmetricSecurityKey(key),
    //             SecurityAlgorithms.HmacSha256Signature)
    //     );

    //     return Ok(new { token = tokenHandler.WriteToken(token) });
    // }
    [HttpPost("login")]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null || !await _userManager.CheckPasswordAsync(user, password))
            return Unauthorized();

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes("THIS_IS_A_SUPER_LONG_SECRET_KEY_1234567890");

        var token = new JwtSecurityToken(
            claims: new[] { new Claim(ClaimTypes.Name, user.Email ?? string.Empty) },
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        );

        return Ok(new { token = tokenHandler.WriteToken(token) });
    }

}
}