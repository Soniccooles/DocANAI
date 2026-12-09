using CSharpFunctionalExtensions;
using DocANAI.Api.Infrastructure.Storage;
using MediatR;

namespace DocANAI.Api.Features.DownloadReport;

public sealed record DownloadReportQuery(string ObjectName) 
    : IRequest<Result<DownloadedFile, string>>;