using CSharpFunctionalExtensions;
using DocANAI.Contracts.DTOs.Formats;
using DocANAI.Persistence.Entities.Formats;
using DocANAI.Persistence.Repositories.Formats;
using MediatR;

namespace DocANAI.Api.Features.Formats.GetFormats;

internal sealed class GetFormatsQueryHandler(IFormatsRepository formatsRepository)
    : IRequestHandler<GetFormatsQuery, Result<IReadOnlyList<FormatDto>, string>>
{
    public async Task<Result<IReadOnlyList<FormatDto>, string>> Handle(GetFormatsQuery request, CancellationToken ct)
    {
        var formats = request.Role is null
            ? await formatsRepository.GetAllAsync(ct)
            : await formatsRepository.GetByRoleAsync(request.Role.Value, ct);
        
        var dtos = formats
            .Select(MapToDto)
            .ToList();
        
        return Result.Success<IReadOnlyList<FormatDto>, string>(dtos);
    }

    private static FormatDto MapToDto(Format format) =>
        new(
            format.Extension,
            format.MimeType,
            format.MaxSize,
            MapRoles(format.Roles));

    private static IReadOnlyList<string> MapRoles(FileRoles roles)
        => Enum.GetValues<FileRoles>()
            .Where(r => IsSingleFlag(r) && roles.HasFlag(r))
            .Select(r => r.ToString())
            .ToList();
    
    private static bool IsSingleFlag(FileRoles role)
    {
        var value = (int)role;
        return value != 0 && (value & (value - 1)) == 0;
    }
}