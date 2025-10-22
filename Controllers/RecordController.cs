using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using api.Services;
using api.DTO;
using System.Security.Claims;
using System.Threading.Tasks;
using api.Models;

namespace api.Controllers
{
   
    [ApiController]
    [Route("api/[controller]")]
    public class RecordController : ControllerBase
    {
        private readonly IRecordService _recordService;

        public RecordController(IRecordService recordService)
        {
            _recordService = recordService;
        }

        /// <summary>
        /// Creates a new encrypted medical record.
        /// </summary>
        [Authorize]
       [HttpPost("create")]
public async Task<IActionResult> CreateRecord([FromBody] CreateRecordDTO model)
{
    if (model == null || string.IsNullOrEmpty(model.Data))
        return BadRequest(new { message = "Data is required." });

    var userId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
    if (string.IsNullOrEmpty(userId))
        return Unauthorized(new { message = "User not authenticated." });

    var record = await _recordService.CreateRecordAsync(userId, model.Category, model.Tags, model.Description, model.Data, model.Size);
    return Ok(record);
}

[Authorize]
[HttpGet("all")]
public async Task<IActionResult> GetAllRecords()
{
    try
    {
        var records = await _recordService.GetAllRecordsAsync();
        return Ok(records);
    }
    catch (Exception ex)
    {
        return BadRequest(new { Message = ex.Message });
    }
}

[Authorize]
[HttpGet("list")]
public async Task<IActionResult> GetRecords([FromQuery] string identifier) // Accepts email or walletAddress
{
    try
    {
        var requesterUserId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
        if (string.IsNullOrEmpty(requesterUserId))
        {
            return Unauthorized(new { Message = "User ID not found in token." });
        }

        if (string.IsNullOrEmpty(identifier))
        {
            return BadRequest(new { Message = "You must provide an email or wallet address." });
        }

        var records = await _recordService.GetRecordsByIdentifierAsync(identifier);
        return Ok(records); // Returns encrypted data
    }
    catch (Exception ex)
    {
        return BadRequest(new { Message = ex.Message });
    }
}

        [Authorize]
[HttpGet("list-decrypted")]
public async Task<IActionResult> GetDecryptedRecords()
{
    try
    {
        var userId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { Message = "User ID not found in token." });
        }

        var records = await _recordService.GetDecryptedRecordsByUserAsync(userId);
        return Ok(records); // Returns decrypted data
    }
    catch (Exception ex)
    {
        return BadRequest(new { Message = ex.Message });
    }
}

[HttpGet("search-by-tag")]
public async Task<IActionResult> SearchByTag([FromQuery] string tag)
{
    if (string.IsNullOrWhiteSpace(tag))
        return BadRequest(new { Message = "Tag is required." });

    try
    {
        var records = await _recordService.GetRecordsByTagAsync(tag);
        return Ok(records);
    }
    catch (Exception ex)
    {
        return BadRequest(new { Message = ex.Message });
    }
}
       [Authorize]
[HttpPost("transfer")]
public async Task<IActionResult> TransferRecord([FromBody] TransferRecordDTO transferRequest)
{
    try
    {
       var userId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { Message = "User ID not found in token." });
        }

        var success = await _recordService.TransferRecordAsync(userId, transferRequest.Recipient, transferRequest.RecordId);
        if (!success)
        {
            return BadRequest(new { Message = "Failed to transfer record." });
        }

        return Ok(new { Message = "Record transferred successfully" });
    }
    catch (Exception ex)
    {
        return BadRequest(new { Message = ex.Message });
    }
}

[Authorize]
[HttpPost("copy")]
public async Task<IActionResult> CopyRecord([FromBody] CopyRecordRequestDTO request)
{
    var userId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
    if (string.IsNullOrEmpty(userId))
        return Unauthorized(new { Message = "User ID not found in token." });

    try
    {
        var copied = await _recordService.CopyRecordAsync(userId, request.Recipient, request.RecordId);
        return Ok(new { Message = "Record copied successfully", RecordId = copied.Id });
    }
    catch (Exception ex)
    {
        return BadRequest(new { Message = ex.Message });
    }
}

        /// <summary>
        /// Deletes a specific record by ID.
        /// </summary>
        [Authorize]
        [HttpDelete("delete/{recordId}")]
        public async Task<IActionResult> DeleteRecord(int recordId)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { Message = "User ID not found in token." });
                }

                var success = await _recordService.DeleteRecordAsync(recordId);
                if (!success)
                {
                    return BadRequest(new { Message = "Failed to delete record." });
                }

                return Ok(new { Message = "Record deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }

    public class TransferRecordDTO
    {
        public string Recipient { get; set; } // Recipient's wallet address or email
        public int RecordId { get; set; } // ID of the record to transfer
    }
}

public class CopyRecordRequestDTO
{
    public string Recipient { get; set; }
    public int RecordId { get; set; }
}

public class CreateRecordDTO
{
    public string Category { get; set; }
    public List<string> Tags { get; set; }  
    public string Description { get; set; }
    public string Data { get; set; }

    public int Size {get; set; }
}