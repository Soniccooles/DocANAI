namespace DocANAI.Api.Infrastructure.Storage;

public sealed record DownloadedFile(Stream Content, string ContentType);