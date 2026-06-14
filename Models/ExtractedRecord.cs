using System;

namespace PdfExtractor.API.Models
{
    public class ExtractedRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PdfDocumentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string RawAiResponse { get; set; } = string.Empty;
        public bool IsEdited { get; set; } = false;
        public DateTime SavedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;

        // Navigation
        public PdfDocument? PdfDocument { get; set; }
    }
}
