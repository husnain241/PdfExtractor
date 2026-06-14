using PdfExtractor.API.Data;
using PdfExtractor.API.Models;
using Microsoft.EntityFrameworkCore;

namespace PdfExtractor.API.Repositories
{
    public class PdfRecordRepository : IPdfRecordRepository
    {
        private readonly AppDbContext _context;

        public PdfRecordRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PdfDocument> AddAsync(PdfDocument document)
        {
            _context.PdfDocuments.Add(document);
            await _context.SaveChangesAsync();
            return document;
        }

        public async Task<PdfDocument?> GetByIdAsync(Guid id)
        {
            return await _context.PdfDocuments
                .Include(d => d.ExtractedRecord)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task UpdateAsync(PdfDocument document)
        {
            _context.PdfDocuments.Update(document);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(Guid id)
        {
            var doc = await _context.PdfDocuments.IgnoreQueryFilters()
                .FirstOrDefaultAsync(d => d.Id == id);
            if (doc != null)
            {
                doc.IsDeleted = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}
