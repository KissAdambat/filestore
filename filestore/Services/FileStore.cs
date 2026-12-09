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

        public async Task<object> UploadAsync(IFormFile formFile)
        {
            try
            {
                if (formFile != null || formFile.Length != 0)
                {
                    await formFile.CopyToAsync(_memoryStream);

                    var file = new Models.File
                    {
                        Id = Guid.NewGuid(),
                        FileData = _memoryStream.ToArray(),
                        FileName = formFile.FileName,
                        ContentType = formFile.ContentType,
                        RegTime = DateTime.Now
                    };
                    await _context.Files.AddAsync(file);
                    await _context.SaveChangesAsync();

                    return new
                    {
                        file.Id,
                        file.FileName,
                        file.ContentType,
                        file.RegTime
                    };
                }
                return new
                {
                    Message = "File is empty"
                };
            }
            catch (Exception e)
            {
                return new
                {
                    Message = e.Message
                };
            }
        }
    }
}
