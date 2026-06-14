using Microsoft.AspNetCore.Mvc;
using PdfExtractor.API.DTOs;
using PdfExtractor.API.Repositories;

namespace PdfExtractor.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecordsController : ControllerBase
    {
        private readonly IExtractedDataRepository _dataRepo;
        private readonly IPdfRecordRepository _pdfRepo;
        private readonly ILogger<RecordsController> _logger;

        public RecordsController(
            IExtractedDataRepository dataRepo,
            IPdfRecordRepository pdfRepo,
            ILogger<RecordsController> logger)
        {
            _dataRepo = dataRepo;
            _pdfRepo = pdfRepo;
            _logger = logger;
        }

        /// <summary>
        /// Get paginated list of saved records with optional search and date filter.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var (items, total) = await _dataRepo.GetPagedAsync(page, pageSize, search, fromDate, toDate);

            var dtos = items.Select(x => new RecordListItemDto
            {
                Id = x.Record.Id,
                DocumentId = x.Record.PdfDocumentId,
                FileName = x.Doc?.FileName ?? "Unknown",
                Name = x.Record.Name,
                Email = x.Record.Email,
                Phone = x.Record.Phone,
                Experience = x.Record.Experience,
                IsEdited = x.Record.IsEdited,
                SavedAt = x.Record.SavedAt,
                FileSizeBytes = x.Doc?.FileSizeBytes ?? 0
            }).ToList();

            var result = new PagedResultDto<RecordListItemDto>
            {
                Items = dtos,
                TotalCount = total,
                PageNumber = page,
                PageSize = pageSize
            };

            return Ok(result);
        }

        /// <summary>
        /// Get a single record by ID.
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var record = await _dataRepo.GetByIdAsync(id);
            if (record == null)
                return NotFound(new { Success = false, Message = $"Record with ID {id} not found." });

            var dto = new RecordListItemDto
            {
                Id = record.Id,
                DocumentId = record.PdfDocumentId,
                FileName = record.PdfDocument?.FileName ?? "Unknown",
                Name = record.Name,
                Email = record.Email,
                Phone = record.Phone,
                Experience = record.Experience,
                IsEdited = record.IsEdited,
                SavedAt = record.SavedAt,
                FileSizeBytes = record.PdfDocument?.FileSizeBytes ?? 0
            };

            return Ok(dto);
        }

        /// <summary>
        /// Soft-delete a record by ID.
        /// </summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var record = await _dataRepo.GetByIdAsync(id);
            if (record == null)
                return NotFound(new { Success = false, Message = $"Record with ID {id} not found." });

            await _dataRepo.SoftDeleteAsync(id);
            _logger.LogInformation("Record soft-deleted: {Id}", id);

            return Ok(new { Success = true, Message = "Record deleted successfully." });
        }
    }
}
