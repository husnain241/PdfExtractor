using Microsoft.AspNetCore.Mvc;
using PdfExtractor.API.DTOs;
using PdfExtractor.API.Models;
using PdfExtractor.API.Repositories;
using PdfExtractor.API.Services;

namespace PdfExtractor.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PdfController : ControllerBase
    {
        private readonly IFileStorageService _fileStorage;
        private readonly IPdfService _pdfService;
        private readonly IAiExtractionService _aiService;
        private readonly IPdfRecordRepository _pdfRepo;
        private readonly IExtractedDataRepository _dataRepo;
        private readonly ILogger<PdfController> _logger;

        private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB
        private static readonly string[] AllowedContentTypes = { "application/pdf", "application/x-pdf" };

        public PdfController(
            IFileStorageService fileStorage,
            IPdfService pdfService,
            IAiExtractionService aiService,
            IPdfRecordRepository pdfRepo,
            IExtractedDataRepository dataRepo,
            ILogger<PdfController> logger)
        {
            _fileStorage = fileStorage;
            _pdfService = pdfService;
            _aiService = aiService;
            _pdfRepo = pdfRepo;
            _dataRepo = dataRepo;
            _logger = logger;
        }

        /// <summary>
        /// Upload a PDF file, extract text, and return AI-structured data.
        /// </summary>
        [HttpPost("upload")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            // Validate file presence
            if (file == null || file.Length == 0)
                return BadRequest(new { Success = false, Message = "No file was uploaded." });

            // Validate extension
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext != ".pdf")
                return BadRequest(new { Success = false, Message = "Only PDF files are allowed." });

            // Validate content type
            if (!AllowedContentTypes.Contains(file.ContentType.ToLower()) && !file.ContentType.StartsWith("application/pdf"))
                return BadRequest(new { Success = false, Message = "Invalid file type. Only PDF files are accepted." });

            // Validate file size
            if (file.Length > MaxFileSizeBytes)
                return BadRequest(new { Success = false, Message = $"File size exceeds the 10 MB limit. File size: {file.Length / (1024 * 1024):F1} MB." });

            _logger.LogInformation("Processing PDF upload: {FileName} ({Size} bytes)", file.FileName, file.Length);

            // Create initial DB record
            var pdfDocument = new PdfDocument
            {
                FileName = file.FileName,
                FileSizeBytes = file.Length,
                ContentType = file.ContentType,
                Status = ProcessingStatus.Processing
            };
            await _pdfRepo.AddAsync(pdfDocument);

            try
            {
                // Save file to disk
                var (storedFileName, filePath) = await _fileStorage.SaveFileAsync(file);
                pdfDocument.StoredFileName = storedFileName;

                // Extract text from PDF
                var extractedText = _pdfService.ExtractText(filePath);

                if (string.IsNullOrWhiteSpace(extractedText))
                    return BadRequest(new { Success = false, Message = "Could not extract text from the PDF. Please ensure it is a text-based PDF (not a scanned image)." });

                // AI extraction
                var extractedData = await _aiService.ExtractStructuredDataAsync(extractedText);

                // Update document status
                pdfDocument.Status = ProcessingStatus.Done;
                pdfDocument.ProcessedAt = DateTime.UtcNow;
                await _pdfRepo.UpdateAsync(pdfDocument);

                var response = new UploadResponseDto
                {
                    DocumentId = pdfDocument.Id,
                    FileName = file.FileName,
                    FileSizeBytes = file.Length,
                    Message = "PDF processed successfully.",
                    Success = true,
                    ExtractedData = extractedData
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                pdfDocument.Status = ProcessingStatus.Failed;
                await _pdfRepo.UpdateAsync(pdfDocument);
                _logger.LogError(ex, "Error processing PDF: {FileName}", file.FileName);
                throw;
            }
        }

        /// <summary>
        /// Save the (possibly edited) extracted data to the database.
        /// </summary>
        [HttpPost("save")]
        public async Task<IActionResult> SaveRecord([FromBody] SaveRecordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var document = await _pdfRepo.GetByIdAsync(dto.DocumentId);
            if (document == null)
                return NotFound(new { Success = false, Message = $"Document with ID {dto.DocumentId} not found." });

            // Check if already saved
            var existing = await _dataRepo.GetByDocumentIdAsync(dto.DocumentId);
            if (existing != null)
                return Conflict(new { Success = false, Message = "This document's data has already been saved." });

            var record = new ExtractedRecord
            {
                PdfDocumentId = dto.DocumentId,
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Experience = dto.Experience,
                RawAiResponse = dto.RawAiResponse,
                IsEdited = dto.IsEdited
            };

            await _dataRepo.AddAsync(record);
            _logger.LogInformation("Record saved for document: {DocumentId}", dto.DocumentId);

            return Ok(new { Success = true, Message = "Record saved successfully.", RecordId = record.Id });
        }

        /// <summary>
        /// Serve the uploaded PDF file for in-browser preview.
        /// </summary>
        [HttpGet("preview/{storedFileName}")]
        public IActionResult Preview(string storedFileName)
        {
            // Sanitize to prevent directory traversal
            var safeFileName = Path.GetFileName(storedFileName);
            var filePath = _fileStorage.GetFilePath(safeFileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound(new { Success = false, Message = "File not found." });

            return PhysicalFile(filePath, "application/pdf");
        }
    }
}
