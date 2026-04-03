using OpsFlow.Application.Common.Persistence;
using OpsFlow.Domain.WorkItems;

namespace OpsFlow.Infrastructure.Persistence;

public sealed class InMemoryWorkItemRepository : IWorkItemRepository
{
	private static readonly List<WorkItem> Items = [];

	public Task AddAsync(WorkItem workItem, CancellationToken cancellationToken = default)
	{
		Items.Add(workItem);
		return Task.CompletedTask;
	}

	public Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		return Task.FromResult((IReadOnlyList<WorkItem>)Items.ToList());
	}
}