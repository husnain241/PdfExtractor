using PdfExtractor.API.Models;

namespace PdfExtractor.API.Repositories
{
    public interface IPdfRecordRepository
    {
        Task<PdfDocument> AddAsync(PdfDocument document);
        Task<PdfDocument?> GetByIdAsync(Guid id);
        Task UpdateAsync(PdfDocument document);
        Task SoftDeleteAsync(Guid id);
    }
}
