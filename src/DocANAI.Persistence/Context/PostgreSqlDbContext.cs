using DocANAI.Persistence.Converters;
using DocANAI.Persistence.Entities;
using DocANAI.Persistence.Entities.Formats;
using DocANAI.Persistence.Entities.Priorities;
using DocANAI.Persistence.Entities.ProcessingTasks;
using DocANAI.Persistence.Entities.Users;
using DocANAI.Persistence.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace DocANAI.Persistence.Context;

public sealed class PostgreSqlDbContext(DbContextOptions<PostgreSqlDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AIModel> AIModels => Set<AIModel>();
    public DbSet<Format> Formats => Set<Format>();
    public DbSet<PriorityLevel> PriorityLevels => Set<PriorityLevel>();
    public DbSet<Priority> Priorities => Set<Priority>();
    public DbSet<ProcessingTask> ProcessingTasks => Set<ProcessingTask>();
    public DbSet<SourceDocument> SourceDocuments => Set<SourceDocument>();
    public DbSet<QuestionFile> QuestionFiles => Set<QuestionFile>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<DocumentChunk> DocumentChunks => Set<DocumentChunk>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly).HasPostgresExtension("vector");
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<IdOf<User>>().HaveConversion<IdOfValueConverter<User>>();
        configurationBuilder.Properties<IdOf<RefreshToken>>().HaveConversion<IdOfValueConverter<RefreshToken>>();
        configurationBuilder.Properties<IdOf<AIModel>>().HaveConversion<IdOfValueConverter<AIModel>>();
        configurationBuilder.Properties<IdOf<Priority>>().HaveConversion<IdOfValueConverter<Priority>>();
        configurationBuilder.Properties<IdOf<ProcessingTask>>().HaveConversion<IdOfValueConverter<ProcessingTask>>();
        configurationBuilder.Properties<IdOf<SourceDocument>>().HaveConversion<IdOfValueConverter<SourceDocument>>();
        configurationBuilder.Properties<IdOf<QuestionFile>>().HaveConversion<IdOfValueConverter<QuestionFile>>();
        configurationBuilder.Properties<IdOf<Question>>().HaveConversion<IdOfValueConverter<Question>>();
        configurationBuilder.Properties<IdOf<Answer>>().HaveConversion<IdOfValueConverter<Answer>>();
        configurationBuilder.Properties<IdOf<Report>>().HaveConversion<IdOfValueConverter<Report>>();
        configurationBuilder.Properties<IdOf<DocumentChunk>>().HaveConversion<IdOfValueConverter<DocumentChunk>>();
    }
}