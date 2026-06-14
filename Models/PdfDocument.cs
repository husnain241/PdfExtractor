using System;

namespace PdfExtractor.API.Models
{
    public enum ProcessingStatus
    {
        Pending = 0,
        Processing = 1,
        Done = 2,
        Failed = 3
    }

    public class PdfDocument
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FileName { get; set; } = string.Empty;
        public string StoredFileName { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; set; }
        public ProcessingStatus Status { get; set; } = ProcessingStatus.Pending;
        public string CreatedBy { get; set; } = "System";
        public bool IsDeleted { get; set; } = false;

        // Navigation
        public ExtractedRecord? ExtractedRecord { get; set; }
    }
}
