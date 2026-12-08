using CSharpFunctionalExtensions;
using DocANAI.Api.Infrastructure.Storage;
using MediatR;

namespace DocANAI.Api.Features.DownloadReport;

internal sealed class DownloadReportQueryHandler(IMinioService minioService)
    : IRequestHandler<DownloadReportQuery, Result<DownloadedFile, string>>
{
    public async Task<Result<DownloadedFile, string>> Handle(DownloadReportQuery request, CancellationToken ct)
    {
        try
        {
            var file = await minioService.DownloadFileAsync(request.ObjectName);
            return Result.Success<DownloadedFile, string>(file);
        }
        catch (Exception ex)
        {
            return Result.Failure<DownloadedFile, string>($"Failed to download file: {ex.Message}");
        }
    }
}