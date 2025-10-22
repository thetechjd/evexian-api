using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


using api.DTO;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace api.Controllers;

[ApiController]
[Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<Models.User> _userManager;

    public AuthController(UserManager<Models.User> userManager)
    {
        _userManager = userManager;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDTO model)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState);

        var user = new Models.User 
        { UserName = model.Email, 
        Email = model.Email,
        WalletAddress = model.WalletAddress, 
        Balance = 0 
        };
        var result = await _userManager.CreateAsync(user, model.Password);

        if(!result.Succeeded)
        return BadRequest(result.Errors);

        return Ok(new { Message = "User registered successfully"});
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO model)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null || !(await _userManager.CheckPasswordAsync(user, model.Password)))
        return Unauthorized(new { Message = "Invalid email or password"});

        //Generate JWT Token
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET"));
        var tokenDescriptor = new SecurityTokenDescriptor()
        {
            Subject = new ClaimsIdentity(
            [
                new Claim("UserId", user.Id),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email)
            ]),
            Expires = DateTime.UtcNow.AddHours(1),
            Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER"),
            Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE"),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);

        var claims = User.Claims.Select(c => $"{c.Type}: {c.Value}").ToList();
Console.WriteLine(string.Join("\n", claims));

    return Ok(new { Token = tokenHandler.WriteToken(token) });
    }
}
