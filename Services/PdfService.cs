using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace PdfExtractor.API.Services
{
    public class PdfService : IPdfService
    {
        private readonly ILogger<PdfService> _logger;

        public PdfService(ILogger<PdfService> logger)
        {
            _logger = logger;
        }

        public string ExtractText(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"PDF file not found: {filePath}");

            try
            {
                using var document = PdfDocument.Open(filePath);
                var textBuilder = new System.Text.StringBuilder();

                foreach (var page in document.GetPages())
                {
                    var words = page.GetWords();
                    foreach (var word in words)
                    {
                        textBuilder.Append(word.Text).Append(' ');
                    }
                    textBuilder.AppendLine();
                }

                var text = textBuilder.ToString().Trim();
                _logger.LogInformation("Extracted {CharCount} characters from PDF: {FilePath}",
                    text.Length, Path.GetFileName(filePath));

                return text;
            }
            catch (Exception ex) when (ex is not FileNotFoundException)
            {
                _logger.LogError(ex, "Failed to extract text from PDF: {FilePath}", filePath);
                throw new InvalidOperationException($"Failed to extract text from PDF. Ensure the file is a valid, text-based PDF.", ex);
            }
        }
    }
}
