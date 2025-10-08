using BlazorApp2.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FileController : ControllerBase
{
    private readonly MinioService _minioService;

    public FileController(MinioService minioService)
    {
        _minioService = minioService;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded");

        using var stream = file.OpenReadStream();
        var objectName = await _minioService.UploadFileAsync(stream, file.FileName, file.ContentType);

        return Ok(new { objectName, fileName = file.FileName });
    }

    [HttpGet("download/{objectName}")]
    public async Task<IActionResult> Download(string objectName)
    {
        var stream = await _minioService.GetFileStreamAsync(objectName);
        return File(stream, "application/octet-stream");
    }

    [HttpGet("url/{objectName}")]
    public async Task<IActionResult> GetUrl(string objectName)
    {
        var url = await _minioService.GetPresignedUrlAsync(objectName);
        return Ok(new { url });
    }

    [HttpGet("proxy/{objectName}")]
    public async Task<IActionResult> ProxyFile(string objectName)
    {
        try
        {
            var stream = await _minioService.GetFileStreamAsync(objectName);
            return File(stream, "application/pdf", enableRangeProcessing: true);
        }
        catch (Exception ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
