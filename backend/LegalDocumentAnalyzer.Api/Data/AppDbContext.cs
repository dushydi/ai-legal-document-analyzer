using LegalDocumentAnalyzer.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LegalDocumentAnalyzer.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Document> Documents { get; set; }

    public DbSet<DocumentChunk> DocumentChunks { get; set; }

    public DbSet<ExtractedEntity> ExtractedEntities { get; set; }

    public DbSet<QuestionAnswer> QuestionAnswers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureDocument(modelBuilder);
        ConfigureDocumentChunk(modelBuilder);
        ConfigureExtractedEntity(modelBuilder);
        ConfigureQuestionAnswer(modelBuilder);
    }

    private static void ConfigureDocument(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>(entity =>
        {
            entity.ToTable("documents");

            entity.HasKey(document => document.Id);

            entity.Property(document => document.Id)
                .ValueGeneratedNever();

            entity.Property(document => document.OriginalFileName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(document => document.StoredFileName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(document => document.FilePath)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(document => document.ContentType)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(document => document.FileType)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(document => document.ExtractedText)
                .IsRequired()
                .HasColumnType("text");

            entity.Property(document => document.AiSummary)
                .IsRequired()
                .HasColumnType("text");

            entity.Property(document => document.Status)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasMany(document => document.Chunks)
                .WithOne(chunk => chunk.Document)
                .HasForeignKey(chunk => chunk.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(document => document.ExtractedEntity)
                .WithOne(extractedEntity => extractedEntity.Document)
                .HasForeignKey<ExtractedEntity>(
                    extractedEntity => extractedEntity.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(document => document.QuestionAnswers)
                .WithOne(questionAnswer => questionAnswer.Document)
                .HasForeignKey(questionAnswer => questionAnswer.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureDocumentChunk(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DocumentChunk>(entity =>
        {
            entity.ToTable("document_chunks");

            entity.HasKey(chunk => chunk.Id);

            entity.Property(chunk => chunk.Id)
                .ValueGeneratedNever();

            entity.Property(chunk => chunk.ChunkIndex)
                .IsRequired();

            entity.Property(chunk => chunk.Content)
                .IsRequired()
                .HasColumnType("text");

            entity.Property(chunk => chunk.CharacterCount)
                .IsRequired();

            entity.HasIndex(chunk => new
            {
                chunk.DocumentId,
                chunk.ChunkIndex
            });
        });
    }

    private static void ConfigureExtractedEntity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExtractedEntity>(entity =>
        {
            entity.ToTable("extracted_entities");

            entity.HasKey(extractedEntity => extractedEntity.Id);

            entity.Property(extractedEntity => extractedEntity.Id)
                .ValueGeneratedNever();

            entity.Property(extractedEntity => extractedEntity.DocumentType)
                .HasMaxLength(100);

            entity.Property(extractedEntity => extractedEntity.Parties)
                .HasColumnType("text");

            entity.Property(extractedEntity => extractedEntity.EffectiveDate)
                .HasColumnType("date");

            entity.Property(extractedEntity => extractedEntity.GoverningLaw)
                .HasMaxLength(100);

            entity.Property(extractedEntity => extractedEntity.TerminationClause)
                .HasColumnType("text");

            entity.Property(extractedEntity => extractedEntity.ConfidentialityClause)
                .HasColumnType("text");

            entity.Property(extractedEntity => extractedEntity.PaymentTerms)
                .HasColumnType("text");

            entity.Property(extractedEntity => extractedEntity.RawJson)
                .HasColumnType("jsonb");

            entity.HasIndex(extractedEntity => extractedEntity.DocumentId)
                .IsUnique();
        });
    }

    private static void ConfigureQuestionAnswer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QuestionAnswer>(entity =>
        {
            entity.ToTable("question_answers");

            entity.HasKey(questionAnswer => questionAnswer.Id);

            entity.Property(questionAnswer => questionAnswer.Id)
                .ValueGeneratedNever();

            entity.Property(questionAnswer => questionAnswer.Question)
                .IsRequired()
                .HasColumnType("text");

            entity.Property(questionAnswer => questionAnswer.Answer)
                .IsRequired()
                .HasColumnType("text");

            entity.Property(questionAnswer => questionAnswer.SourceSnippet)
                .HasColumnType("text");

            entity.Property(questionAnswer => questionAnswer.SourceChunksJson)
                .HasColumnType("jsonb");

            entity.HasIndex(questionAnswer => questionAnswer.DocumentId);

            entity.HasIndex(questionAnswer => questionAnswer.CreatedAt);
        });
    }
}