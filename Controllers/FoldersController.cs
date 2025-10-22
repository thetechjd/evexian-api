using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using api.Models;
using api.Services;
using api.DTO;

namespace api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FoldersController : ControllerBase
    {
        private readonly IFolderService _folderService;

        public FoldersController(IFolderService folderService)
        {
            _folderService = folderService;
        }

        // POST: api/folders/create
        [HttpPost("create")]
        public async Task<IActionResult> CreateFolder([FromBody] CreateFolderDTO model)
        {
            var userId = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { Message = "User not authenticated." });

            var folder = await _folderService.CreateFolderAsync(userId, model.Name);
            return Ok(folder);
        }

        // GET: api/folders/list
        [HttpGet("list")]
        public async Task<IActionResult> GetUserFolders()
        {
            var userId = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { Message = "User not authenticated." });

            var folders = await _folderService.GetFoldersByUserAsync(userId);
            return Ok(folders);
        }

        // PUT: api/folders/update
        [HttpPut("update")]
        public async Task<IActionResult> UpdateFolder([FromBody] UpdateFolderDTO model)
        {
            var result = await _folderService.UpdateFolderAsync(new Folder
            {
                Id = model.Id,
                Name = model.Name,
                UserId = model.UserId // This should be validated for ownership
            });

            if (!result)
                return BadRequest(new { Message = "Folder update failed." });

            return Ok(new { Message = "Folder updated successfully." });
        }

    [HttpPost("move-record")]
public async Task<IActionResult> MoveRecordToFolder([FromBody] MoveRecordDTO model)
{
    var userId = User.FindFirstValue("UserId");
    if (string.IsNullOrEmpty(userId))
        return Unauthorized(new { Message = "User not authenticated." });

    var success = await _folderService.MoveRecordToFolderAsync(userId, model.RecordId, model.FolderId);

    if (!success)
        return BadRequest(new { Message = "Could not move record to folder." });

    return Ok(new { Message = "Record moved successfully." });
}
    }
}


public class CreateFolderDTO
{
    public string Name { get; set; }
}

public class UpdateFolderDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string UserId { get; set; }
}

public class MoveRecordDTO
{
    public int RecordId { get; set; }
    public int FolderId { get; set; }
}