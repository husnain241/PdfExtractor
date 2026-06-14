using Microsoft.EntityFrameworkCore;
using PdfExtractor.API.Data;
using PdfExtractor.API.DTOs;
using PdfExtractor.API.Models;

namespace PdfExtractor.API.Repositories
{
    public class ExtractedDataRepository : IExtractedDataRepository
    {
        private readonly AppDbContext _context;

        public ExtractedDataRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ExtractedRecord> AddAsync(ExtractedRecord record)
        {
            _context.ExtractedRecords.Add(record);
            await _context.SaveChangesAsync();
            return record;
        }

        public async Task<ExtractedRecord?> GetByIdAsync(Guid id)
        {
            return await _context.ExtractedRecords
                .Include(r => r.PdfDocument)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<ExtractedRecord?> GetByDocumentIdAsync(Guid documentId)
        {
            return await _context.ExtractedRecords
                .Include(r => r.PdfDocument)
                .FirstOrDefaultAsync(r => r.PdfDocumentId == documentId);
        }

        public async Task<(List<(ExtractedRecord Record, PdfDocument Doc)> Items, int Total)> GetPagedAsync(
            int page, int pageSize, string? search, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.ExtractedRecords
                .Include(r => r.PdfDocument)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                query = query.Where(r =>
                    r.Name.ToLower().Contains(s) ||
                    r.Email.ToLower().Contains(s) ||
                    r.Phone.Contains(s));
            }

            if (fromDate.HasValue)
                query = query.Where(r => r.SavedAt >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(r => r.SavedAt <= toDate.Value.AddDays(1));

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(r => r.SavedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new { Record = r, Doc = r.PdfDocument! })
                .ToListAsync();

            return (items.Select(x => (x.Record, x.Doc)).ToList(), total);
        }

        public async Task SoftDeleteAsync(Guid id)
        {
            var record = await _context.ExtractedRecords.IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.Id == id);
            if (record != null)
            {
                record.IsDeleted = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}
