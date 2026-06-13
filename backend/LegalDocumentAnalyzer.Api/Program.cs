using LegalDocumentAnalyzer.Api.Data;
using LegalDocumentAnalyzer.Api.Services;
using Microsoft.EntityFrameworkCore;
using UglyToad.PdfPig;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ITextExtractionService, TextExtractionService>();
builder.Services.AddScoped<ITextChunkingService, TextChunkingService>();
builder.Services.AddHttpClient<IAiSummaryService, AiSummaryService>();
builder.Services.AddHttpClient<IAiQuestionAnswerService, AiQuestionAnswerService>();
builder.Services.AddHttpClient<IAiExtractionService, AiExtractionService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<DocumentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();



app.Run();



