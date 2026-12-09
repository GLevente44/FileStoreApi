using FileStoreApi.Models;
using FileStoreApi.Services.Interfaces;

namespace FileStoreApi.Services
{
    public class FileStore : IFileStore
    {
        private readonly FilestoreContext _context;

        private readonly MemoryStream _memoryStream;

        public FileStore(FilestoreContext context, MemoryStream memoryStream)
        {
            _context = context;
            _memoryStream = memoryStream;
        }

        public Task<object> DownloadAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<object> UploadAsync(IFormFile formFile)
        {
            throw new NotImplementedException();
        }
    }
}
