using Azure.Storage.Blobs;
using CloudFileManagerAPI.Models;
using CloudFileManagerAPI.RequestModels;
using CloudFileManagerAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.DataProtection;

namespace CloudFileManagerAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/files")]
    public class FileController : ControllerBase
    {
        private readonly BlobService _blobService;
        private readonly AppDbContext _appDbContext;
        private readonly Helper _helper;
        private readonly IDataProtector _protector;
        public FileController(BlobService blobService, AppDbContext appDbContext, Helper helper, IDataProtectionProvider provider)
        {
            _blobService = blobService;
            _appDbContext = appDbContext;
            _helper = helper;
            _protector = provider.CreateProtector("ShareLinkProxy");
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file");

            try
            {
                var originalName = Path.GetFileNameWithoutExtension(file.FileName);
                var extension = Path.GetExtension(file.FileName);
                originalName = originalName.Replace(" ", "");
                var fileName = $"{originalName}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userName = User.FindFirst(ClaimTypes.Name)?.Value;
               
                var fileTypeEnum = _helper.GetFileType(file.ContentType);
                Filemaster fm = new Filemaster();
                var fileUrl = await _blobService.UploadFileAsync(file, fileName);
                fm.FileUrl = fileUrl.ToString();
                fm.FileName = fileName;
                fm.UserId = Convert.ToInt32(userId);
                fm.FileType = (int)fileTypeEnum;
                fm.IsActive = 1;
                fm.CreateDate = DateTime.UtcNow;

                _appDbContext.Filemasters.Add(fm);
                _appDbContext.SaveChangesAsync();

            }
            catch (Exception ex) { 
                return BadRequest(ex.Message);
            }
            return Ok("Uploaded");
        }

        [HttpGet("myfiles")]
        public IActionResult GetMyFiles()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var files = _appDbContext.Filemasters.Where(x => x.UserId == Convert.ToInt32(userId) & x.IsActive != 5)
                .Select(x => new
                {
                    x.FileId,
                    x.FileName
                })
                .ToList();

            return Ok(files);
        }

        [HttpDelete("{fileName}")]
        public async Task<IActionResult> Delete(string fileName)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var file = _appDbContext.Filemasters.FirstOrDefault(x => x.FileName == fileName && x.UserId == Convert.ToInt32(userId));
            
            if (file != null)
            {
                file.IsActive = 5;
                _appDbContext.Update(file);
                await _appDbContext.SaveChangesAsync();
            }

            //await _blobService.DeleteFileAsync(fileName);
            return Ok("Deleted");
        }

        [HttpGet("view/{id}")]
        public async Task<IActionResult> ViewFile(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var file = _appDbContext.Filemasters
                .FirstOrDefault(x => x.FileId == id && x.UserId == Convert.ToInt32(userId));

            if (file == null)
                return NotFound();

            var client = new BlobClient(new Uri(file.FileUrl));
            var stream = await client.OpenReadAsync();

            Response.Headers.Add("Content-Disposition", "inline");

            return File(stream, _helper.GetContentType(file.FileName));
        }

        [HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadFile(int id)
        {
            var file = _appDbContext.Filemasters.Find(id);

            var client = new BlobClient(new Uri(file.FileUrl));
            var stream = await client.OpenReadAsync();

            return File(stream, "application/octet-stream", file.FileName);
        }

        [HttpGet("share/{id}")]
        public IActionResult GenerateShareLink(int id, [FromQuery] int expirationMinutes = 60)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var file = _appDbContext.Filemasters
                .FirstOrDefault(x => x.FileId == id && x.UserId == Convert.ToInt32(userId));

            if (file == null)
                return NotFound("File not found or unauthorized");

            try
            {
                var expiryDate = DateTime.UtcNow.AddMinutes(expirationMinutes);
                string rawPayload = $"{file.FileName}|{expiryDate.Ticks}";
                
                string encrypted = _protector.Protect(rawPayload);
                string token = Uri.EscapeDataString(encrypted);
                var shareLink = $"{Request.Scheme}://{Request.Host}/api/files/shared/{token}";

                return Ok(new { link = shareLink });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet("shared/{token}")]
        public async Task<IActionResult> DownloadSharedFile(string token)
        {
            try
            {
                string encrypted = Uri.UnescapeDataString(token);
                string decrypted = _protector.Unprotect(encrypted);
                var parts = decrypted.Split('|');
                var fileName = parts[0];
                var expiryTicks = long.Parse(parts[1]);

                if (DateTime.UtcNow.Ticks > expiryTicks)
                {
                    return StatusCode(403, "This share link has expired.");
                }

                var file = _appDbContext.Filemasters.FirstOrDefault(x => x.FileName == fileName);
                if (file == null)
                    return NotFound("Shared file not found.");

                var client = new BlobClient(new Uri(file.FileUrl));
                var stream = await client.OpenReadAsync();

                Response.Headers.Add("Content-Disposition", "inline");
                return File(stream, _helper.GetContentType(file.FileName));
            }
            catch
            {
                return BadRequest("Invalid or tampered share link.");
            }
        }
    }
}
