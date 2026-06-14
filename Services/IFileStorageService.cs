namespace PdfExtractor.API.Services
{
    public interface IFileStorageService
    {
        Task<(string StoredFileName, string FilePath)> SaveFileAsync(IFormFile file);
        string GetFilePath(string storedFileName);
        bool DeleteFile(string storedFileName);
    }
}
