using FileStoreApi.Models;
using FileStoreApi.Models.DTOs;
using FileStoreApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FileStoreApi.Controllers
{
    [Route("files")]
    [ApiController]
    public class FileStoreController : ControllerBase
    {
        private readonly IFileStore _fileStore;
        private readonly FilestoreContext _context;

        public FileStoreController(IFileStore fileStore)
        {
            _fileStore = fileStore;
        }

        public FileStoreController(FilestoreContext context)
        {
            _context = context;
        }

        [RequestSizeLimit(1_100_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 1_100_000_000)]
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

        [HttpGet("download")]
        public async Task<IActionResult> Download(Guid id)
        {
            var down = await _fileStore.DownloadAsync(id) as Models.File;

            if (down is null)
            {
                return StatusCode(404, down);
            }

            return Ok(File(down.FileData, down.ContentType, down.FileName));
        }

        [HttpPut("updateFile")]
        public async Task<IActionResult> UpdateFile([FromQuery] Guid id, UpdateFileDto updateFileDto)
        {
            try
            {
                var file = await _context.Files.FirstOrDefaultAsync(f => f.Id == id);

                if (file is not null)
                {
                    file.FileName = updateFileDto.Name;

                    _context.Files.Update(file);
                    await _context.SaveChangesAsync();
                    return StatusCode(200, new { message = "Lekérdezve", result = file });

                }
                return StatusCode(400, new { message = "Nincs találat", result = file });
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpGet("getAllFiles")]
        public async Task<IActionResult> GetALlFiles()
        {
            try
            {
                var files = await _context.Files.ToListAsync();
                if (files is not null)
                {
                    return StatusCode(200, new { message = "Lekérdezve", result = files });

                }
                return StatusCode(400, new { message = "Hiba", result = files });
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("deleteFile")]
        public async Task<IActionResult> DeleteFiles([FromQuery] Guid id)
        {
            try
            {
                var file = await _context.Files.FindAsync(id);
                if (file is not null)
                {
                    _context.Files.Remove(file);
                    await _context.SaveChangesAsync();
                    return StatusCode(200, new { message = "Sikeres törlés", result = file });

                }

                return StatusCode(400, new { message = "Sikertelen törlés", result = file });
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }


        
    }
}
