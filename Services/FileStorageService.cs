namespace PdfExtractor.API.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<FileStorageService> _logger;
        private const string UploadFolder = "uploads";

        public FileStorageService(IWebHostEnvironment env, ILogger<FileStorageService> logger)
        {
            _env = env;
            _logger = logger;
        }

        public async Task<(string StoredFileName, string FilePath)> SaveFileAsync(IFormFile file)
        {
            var uploadDir = Path.Combine(_env.WebRootPath, UploadFolder);
            if (!Directory.Exists(uploadDir))
                Directory.CreateDirectory(uploadDir);

            var extension = Path.GetExtension(file.FileName);
            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadDir, storedFileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            _logger.LogInformation("File saved: {StoredFileName}", storedFileName);
            return (storedFileName, filePath);
        }

        public string GetFilePath(string storedFileName)
        {
            return Path.Combine(_env.WebRootPath, UploadFolder, storedFileName);
        }

        public bool DeleteFile(string storedFileName)
        {
            var filePath = GetFilePath(storedFileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return false;
        }
    }
}
