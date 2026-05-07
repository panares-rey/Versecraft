namespace Versecraft.Services
{
    public interface IImageService
    {
        Task<string?> SaveImageAsync(IFormFile file, string subfolder);
        void DeleteImage(string? relativePath);
    }

    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

        public ImageService(IWebHostEnvironment env) => _env = env;

        public async Task<string?> SaveImageAsync(IFormFile file, string subfolder)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(ext)) return null;

            var folder = Path.Combine(_env.WebRootPath, "images", subfolder);
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid() + ext;
            var fullPath = Path.Combine(folder, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/images/{subfolder}/{fileName}";
        }

        public void DeleteImage(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;
            var full = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
            if (File.Exists(full)) File.Delete(full);
        }
    }
}
