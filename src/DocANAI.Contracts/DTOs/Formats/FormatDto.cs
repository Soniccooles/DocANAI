namespace DocANAI.Contracts.DTOs.Formats;

public sealed record FormatDto(
    string Extension,
    string MimeType,
    int MaxSize,
    IReadOnlyList<string> Roles);