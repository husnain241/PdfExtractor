using PdfExtractor.API.DTOs;

namespace PdfExtractor.API.Services
{
    public interface IAiExtractionService
    {
        Task<ExtractedDataDto> ExtractStructuredDataAsync(string pdfText);
    }
}
