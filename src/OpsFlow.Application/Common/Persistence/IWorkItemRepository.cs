using OpsFlow.Domain.WorkItems;

namespace OpsFlow.Application.Common.Persistence;

public interface IWorkItemRepository
{
	Task AddAsync(WorkItem workItem, CancellationToken cancellationToken = default);
	Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken cancellationToken = default);
}