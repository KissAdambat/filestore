namespace filestore.Services.Interface
{
    public interface IFileStore
    {
        Task<object>UploadAsync(IFormFile formFile);
        Task<object> DownloadAsync(Guid Id);
    }
}
