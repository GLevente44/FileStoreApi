using FileStoreApi.Models;
using FileStoreApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FileStoreApi.Controllers
{
    [Route("files")]
    [ApiController]
    public class FileStoreController : ControllerBase
    {
        private readonly IFileStore _fileStore;

        public FileStoreController(IFileStore fileStore)
        {
            _fileStore = fileStore;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile fromFile)
        {
            var up = await _fileStore.UploadAsync(fromFile);

            if (up is null)
            {
                return StatusCode(404, up);
            }
            return StatusCode(201, up);
        }
    }
}
