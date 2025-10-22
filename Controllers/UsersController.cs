using api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

   [Authorize]
[HttpPost("add-balance")]
public IActionResult AddBalance([FromBody] decimal amount)
{
    try
    {
        // Extract the user ID from the JWT token
        var tokenUserId = User.FindFirst("UserId")?.Value;

        // If the user ID is not found in the token
        if (string.IsNullOrEmpty(tokenUserId))
        {
            return Unauthorized(new { Message = "User ID not found in token." });
        }

        // Call the service to update the balance
        _userService.AddBalance(tokenUserId, amount);

        return Ok(new { Message = "Balance updated successfully" });
    }
    catch (Exception ex)
    {
        return BadRequest(new { Message = ex.Message });
    }
}

    [Authorize]
[HttpPost("transfer")]
public IActionResult TransferBalance([FromBody] TransferRequest transferRequest)
{
    try
    {
        // Extract the user ID from the JWT token
        var tokenUserId = User.FindFirst("UserId")?.Value;

        // If the user ID is not found in the token
        if (string.IsNullOrEmpty(tokenUserId))
        {
            return Unauthorized(new { Message = "User ID not found in token." });
        }

        // Call the service to handle the transfer
        _userService.TransferBalance(tokenUserId, transferRequest.Recipient, transferRequest.Amount);

        return Ok(new { Message = "Balance transferred successfully" });
    }
    catch (Exception ex)
    {
        return BadRequest(new { Message = ex.Message });
    }
}

    [HttpGet("wallet")]
    public async Task<IActionResult> GetWalletDetailsByEmail([FromQuery] string email)
    {
        if (string.IsNullOrEmpty(email))
            return BadRequest("Email is required.");

        try
        {
            var walletDetailsDto = await _userService.GetWalletDetailsByEmailAsync(email);
            return Ok(walletDetailsDto);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = "An error occurred.", Details = ex.Message });
        }
    }
}

public class TransferRequest
{
    
    public string Recipient { get; set; } // Recipient's wallet address or email
    public decimal Amount { get; set; } // Amount to transfer
}
