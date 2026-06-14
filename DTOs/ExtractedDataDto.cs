using System;

namespace PdfExtractor.API.DTOs
{
    public class ExtractedDataDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string RawAiResponse { get; set; } = string.Empty;
    }
}
