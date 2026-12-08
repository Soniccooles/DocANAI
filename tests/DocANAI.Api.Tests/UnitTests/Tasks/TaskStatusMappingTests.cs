using DocANAI.Api.Features.Tasks;
using TaskStatusEnum = DocANAI.Persistence.Entities.ProcessingTasks.TaskStatus;

namespace DocANAI.Api.Tests.UnitTests.Tasks;

public class TaskStatusMappingTests
{
    [TestCaseSource(nameof(AllStatuses))]
    public void every_task_status_maps_to_contract_status_with_same_name(TaskStatusEnum status)
    {
        var contract = status.ToContract();

        Assert.That(contract.ToString(), Is.EqualTo(status.ToString()));
    }

    private static IEnumerable<TaskStatusEnum> AllStatuses() => Enum.GetValues<TaskStatusEnum>();
}