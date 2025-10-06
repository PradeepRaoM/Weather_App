using Microsoft.AspNetCore.Http;

namespace Weather_App_Backend.Models
{
    public class UploadAvatarRequest
    {
        public IFormFile File { get; set; }
    }
}
