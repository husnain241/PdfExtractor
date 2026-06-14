using System;

namespace PdfExtractor.API.DTOs
{
    public class UploadResponseDto
    {
        public Guid DocumentId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public string Message { get; set; } = string.Empty;
        public ExtractedDataDto ExtractedData { get; set; } = new();
        public bool Success { get; set; }
    }
}
