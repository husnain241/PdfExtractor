using Microsoft.EntityFrameworkCore;
using PdfExtractor.API.Data;
using PdfExtractor.API.Middleware;
using PdfExtractor.API.Repositories;
using PdfExtractor.API.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ─── Serilog ───────────────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

// ─── Controllers & Swagger ─────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "PDF Data Extractor API",
        Version = "v1",
        Description = "API for uploading PDFs, extracting structured data via AI, and managing records."
    });
});

// ─── Database ──────────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ─── HTTP Client (for AI calls) ────────────────────────────────────────────
builder.Services.AddHttpClient();

// ─── Services ──────────────────────────────────────────────────────────────
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<IAiExtractionService, AiExtractionService>();

// ─── Repositories ──────────────────────────────────────────────────────────
builder.Services.AddScoped<IPdfRecordRepository, PdfRecordRepository>();
builder.Services.AddScoped<IExtractedDataRepository, ExtractedDataRepository>();

// ─── CORS ──────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://localhost:4201")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// ─── File Upload Size Limit ────────────────────────────────────────────────
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 15 * 1024 * 1024; // 15MB buffer
});

var app = builder.Build();

// ─── Middleware Pipeline ────────────────────────────────────────────────────
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PDF Data Extractor API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseStaticFiles(); // serve wwwroot/uploads for PDF preview
app.UseCors("AngularApp");
app.UseAuthorization();
app.MapControllers();

// ─── Auto-create DB on startup ─────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        db.Database.Migrate();
        Log.Information("Database migration applied successfully.");
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "Database migration failed — DB may not be available yet. Run 'dotnet ef database update' manually.");
    }
}

// Ensure uploads directory exists
var wwwroot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
if (!Directory.Exists(wwwroot)) Directory.CreateDirectory(wwwroot);

Log.Information("PDF Data Extractor API starting on {Env}", app.Environment.EnvironmentName);

app.Run();
