using filestore.Services.Interface;

namespace filestore.Services
{
    public class FileStore : IFileStore
    {
        private readonly Models.FilestoreContext _context;
        private readonly MemoryStream _memoryStream;
        public Task<object> DownloadAsync(Guid Id)
        {
            throw new NotImplementedException();
        }

        public Task<object> UploadAsync(IFormFile formFile)
        {
            throw new NotImplementedException();
        }
    }
}
