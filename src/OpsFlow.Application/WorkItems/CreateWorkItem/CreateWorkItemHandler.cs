using OpsFlow.Application.Common.Persistence;
using OpsFlow.Domain.WorkItems;

namespace OpsFlow.Application.WorkItems.CreateWorkItem;

public sealed class CreateWorkItemHandler
{
	private readonly IWorkItemRepository _repository;

	public CreateWorkItemHandler(IWorkItemRepository repository)
	{
		_repository = repository;
	}

	public async Task<CreateWorkItemResult> HandleAsync(
		CreateWorkItemCommand command,
		CancellationToken cancellationToken = default)
	{
		var workItem = WorkItem.Create(
			command.Title,
			command.Description,
			command.Priority);

		await _repository.AddAsync(workItem, cancellationToken);

		return new CreateWorkItemResult(
			workItem.Id,
			workItem.Title,
			workItem.Description,
			workItem.Priority,
			workItem.Status,
			workItem.CreatedAtUtc);
	}
}