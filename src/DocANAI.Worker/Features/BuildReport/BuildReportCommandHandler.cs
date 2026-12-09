using DocANAI.Persistence.Entities;
using DocANAI.Persistence.Repositories.Answers;
using DocANAI.Persistence.Repositories.Questions;
using DocANAI.Persistence.Repositories.Reports;
using DocANAI.Persistence.ValueObjects;
using DocANAI.Worker.Infrastructure.Reports;
using DocANAI.Worker.Infrastructure.Storage;
using MediatR;

namespace DocANAI.Worker.Features.BuildReport;

public class BuildReportCommandHandler(
    IAnswersRepository answersRepository,
    IQuestionsRepository questionsRepository,
    IReportsRepository reportsRepository,
    ReportBuilderResolver reportBuilderResolver,
    IObjectStorageService storageService)
    : IRequestHandler<BuildReportCommand>
{
    public async Task Handle(BuildReportCommand request, CancellationToken ct)
    {
        var reportBuilder = reportBuilderResolver.Resolve(request.ReportExtension);
        var questions = await questionsRepository.GetByTaskIdAsync(request.TaskId, ct);
        var answers = await answersRepository.GetAnswersByTaskIdAsync(request.TaskId, ct);

        var reportRows = questions
            .OrderBy(q => q.QuestionNumber)
            .Select(q => {
                var ans = answers.FirstOrDefault(a => a.QuestionId == q.Id);
                return new ReportRow(q.QuestionNumber, q.Text, ans?.Text ?? string.Empty);
            })
            .ToList();

        var reportObjectName = $"reports/{(Guid)request.TaskId:N}/{Guid.NewGuid()}{reportBuilder.Extension}";
        await using (var reportStream = reportBuilder.Build(reportRows))
        {
            await storageService.UploadAsync(reportObjectName, reportStream, reportBuilder.ContentType, ct);
        }

        var existingReport = await reportsRepository.GetByTaskIdAsync(request.TaskId, ct);
        if (existingReport.HasValue)
        {
            existingReport.Value.ReplaceFile(reportBuilder.Extension, reportObjectName);
            await reportsRepository.UpdateAsync(existingReport.Value, ct);
            return;
        }
        
        var report = Report.Create(
            IdOf<Report>.New(),
            request.TaskId,
            reportBuilder.Extension,
            reportObjectName);

        await reportsRepository.AddAsync(report, ct);
    }
}