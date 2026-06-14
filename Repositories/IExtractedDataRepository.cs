using PdfExtractor.API.DTOs;
using PdfExtractor.API.Models;

namespace PdfExtractor.API.Repositories
{
    public interface IExtractedDataRepository
    {
        Task<ExtractedRecord> AddAsync(ExtractedRecord record);
        Task<ExtractedRecord?> GetByIdAsync(Guid id);
        Task<ExtractedRecord?> GetByDocumentIdAsync(Guid documentId);
        Task<(List<(ExtractedRecord Record, PdfDocument Doc)> Items, int Total)> GetPagedAsync(
            int page, int pageSize, string? search, DateTime? fromDate, DateTime? toDate);
        Task SoftDeleteAsync(Guid id);
    }
}
