using Microsoft.JSInterop;
using System.Threading.Tasks;

namespace Weather_App_Frontend.Services
{
    public class SupabaseJsInterop
    {
        private readonly IJSRuntime _jsRuntime;

        public SupabaseJsInterop(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task<(bool Success, string? Url, string? Message)> UploadToSupabaseAsync(
            string fileInputId, string bucketName, string path, string supabaseUrl, string supabaseKey)
        {
            var result = await _jsRuntime.InvokeAsync<UploadResult>("supabaseInterop.uploadToSupabase",
                fileInputId, bucketName, path, supabaseUrl, supabaseKey);

            return (result.Success, result.Url, result.Message);
        }

        public async Task<(bool Success, string? Message)> DeleteFromSupabaseAsync(
            string bucketName, string path, string supabaseUrl, string supabaseKey)
        {
            var result = await _jsRuntime.InvokeAsync<DeleteResult>("supabaseInterop.deleteFromSupabase",
                bucketName, path, supabaseUrl, supabaseKey);

            return (result.Success, result.Message);
        }

        private class UploadResult
        {
            public bool Success { get; set; }
            public string? Url { get; set; }
            public string? Message { get; set; }
        }

        private class DeleteResult
        {
            public bool Success { get; set; }
            public string? Message { get; set; }
        }
    }
}
