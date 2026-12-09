using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace filestore.Controllers
{
    [Route("file")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly Services.Interface.IFileStore _fileStore;

        public FileController(Services.Interface.IFileStore fileStore)
        {
            _fileStore = fileStore;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile formFile)
        {
            var result = await _fileStore.UploadAsync(formFile);
            if(result is not null )
            {
                return Ok(result);
            }
            return BadRequest(new { Message = "File upload failed" });

        }
    }
}
