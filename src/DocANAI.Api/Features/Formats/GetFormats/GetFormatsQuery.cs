using CSharpFunctionalExtensions;
using DocANAI.Api.Common.Caching;
using DocANAI.Contracts.DTOs.Formats;
using DocANAI.Persistence.Entities.Formats;
using MediatR;

namespace DocANAI.Api.Features.Formats.GetFormats;

public sealed record GetFormatsQuery(FileRoles? Role)
    : IRequest<Result<IReadOnlyList<FormatDto>, string>>, ICacheableQuery
{
    public string CacheKey => $"{CacheKeys.Formats}_{Role}";
    public TimeSpan Expiration => TimeSpan.FromMinutes(30);
}
