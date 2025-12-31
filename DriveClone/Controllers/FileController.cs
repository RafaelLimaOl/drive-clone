using DriveClone.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DriveClone.Controllers;

[ApiController]
[Route("api/files")]
public class FilesController(IFileService service) : ControllerBase
{
    private readonly IFileService _service = service;

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromQuery] Guid userId)
    {
        var id = await _service.CreateAsync(file, userId);
        return Ok(new { Message = "Upload completed", FileId = id });
    }

    [Authorize]
    [HttpGet("type/{type}")]
    public async Task<IActionResult> GetByType(string type, Guid userId)
        => Ok(await _service.GetByTypeAsync(type, userId));

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, Guid userId)
        => Ok(await _service.GetByIdAsync(id, userId));

    [Authorize]
    [HttpGet("download/{id}")]
    public async Task<IActionResult> Download(Guid id, Guid userId)
    {
        var data = await _service.DownloadAsync(id, userId);
        return File(data, "application/octet-stream");
    }

    [Authorize]
    [HttpPut("rename/{id}")]
    public async Task<IActionResult> Rename(Guid id, Guid userId, string newName)
    {
        await _service.RenameAsync(id, userId, newName);
        return Ok($"File renamed successfully to: {newName}");
    }

    [Authorize]
    [HttpPost("share/{id}")]
    public async Task<IActionResult> Share(Guid id, Guid userId, string[] emails)
    {
        await _service.ShareAsync(id, userId, emails);
        return Ok("Filed shared successfully.");
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, Guid userId)
    {
        await _service.DeleteAsync(id, userId);
        return Ok($"File with id: {id} deleted successfully.");
    }
}