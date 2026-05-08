using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using ProducingAPI.Core.Services.FileHandler;

namespace ProducingAPI.Controllers.System
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController(IFileService fileService) : ControllerBase
    {
        private readonly IFileService _fileService = fileService;

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(IFormFile file, [FromQuery] string type, [FromQuery] string userId, [FromQuery] int? documentId = null)
        {
            try
            {
                if (file == null)
                    return BadRequest("File is missing.");

                var appFile = await _fileService.UploadFile(file, type, userId, documentId);
                return Ok(appFile);
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        [HttpPut("edit/{fileId}")]
        public async Task<IActionResult> EditFile(Guid fileId, IFormFile file, [FromQuery] string type, [FromQuery] string userId, [FromQuery] int? documentId = null)
        {
            try
            {
                var appFile = await _fileService.EditFile(fileId, file, type, userId, documentId);
                return Ok(appFile);
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        [HttpGet("metadata/{fileId}")]
        public IActionResult GetFileMetadata(Guid fileId)
        {
            try
            {
                var appFile = _fileService.GetFileMetadata(fileId);
                return Ok(appFile);
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        [HttpGet("download/{fileId}")]
        public async Task<IActionResult> DownloadFile(Guid fileId)
        {
            try
            {
                var stream = await _fileService.DownloadFile(fileId);
                var appFile = _fileService.GetFileMetadata(fileId);
                return File(stream, appFile.ContentType, appFile.FileName);
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        [HttpDelete("delete/{fileId}")]
        public async Task<IActionResult> DeleteFile(Guid fileId)
        {
            try
            {
                await _fileService.DeleteFile(fileId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("by-document/{documentId}")]
        public async Task<IActionResult> GetFilesByDocumentId(int documentId)
        {
            var files = await _fileService.GetFilesByDocumentIdAsync(documentId);
            return Ok(files);
        }

        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetFilesByUserId(string userId)
        {
            try
            {
                var files = await _fileService.GetFilesByUserIdAsync(userId);
                return Ok(files);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { ex.Message });
            }
        }

        [HttpGet("avatar/{userId}")]
        public async Task<IActionResult> GetUserAvatarFile(string userId)
        {
            try
            {
                var avatarFile = await _fileService.GetUserAvatarFileAsync(userId);

                if (avatarFile == null)
                    return Ok(null); // Return null or a default response indicating no avatar exists

                return Ok(avatarFile);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { ex.Message });
            }
        }

        // New endpoint: Convert a file to Base64
        [HttpGet("convert-to-base64/{fileId}")]
        public async Task<IActionResult> ConvertToBase64(Guid fileId)
        {
            try
            {
                var base64 = await _fileService.ConvertFileToBase64(fileId);
                return Ok(new { Base64 = base64 });
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        // New endpoint: Generate a normalized file URL
        [HttpGet("generate-url")]
        public IActionResult GenerateFileUrl([FromQuery] string filePath)
        {
            try
            {
                var url = _fileService.GenerateFileUrl(filePath);
                return Ok(new { Url = url });
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        //NOTE: Implement later on the functionality to preview a file (e.g. document) local development env using this endpoint
        //Issue is front end cannot load certain documents due to folder/file path differences between win and ubuntu from local-static
        //to server serve. When ready implement this method in file-service.ts angular project, and use that method in areas of need
        //example area would be documents to preview
        [HttpGet("local-preview")]
        public IActionResult LocalPreview([FromQuery] string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !global::System.IO.File.Exists(path))
                return NotFound();

            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(path, out var contentType))
                contentType = "application/octet-stream";

            var stream = global::System.IO.File.OpenRead(path);
            return File(stream, contentType);
        }
    }
}
//V1
//[HttpPost("uploadv1")]
//public async Task<IActionResult> UploadFileV1(IFormFile file)
//{
//    if (!this._allowedContentTypes.Contains(file.ContentType))
//        return BadRequest("File type not allowed");

//    try
//    {
//        var appFile = await _fileService.UploadFileV1(file);
//        return Ok(appFile);
//    }
//    catch (Exception ex)
//    {
//        return BadRequest(ex.Message);
//    }
//}

//[HttpPut("editv1/{fileId}")]
//public async Task<IActionResult> EditFileV1(Guid fileId, IFormFile file)
//{
//    try
//    {
//        var appFile = await _fileService.EditFileV1(fileId, file);
//        return Ok(appFile);
//    }
//    catch (Exception ex)
//    {
//        return BadRequest(ex.Message);
//    }
//}