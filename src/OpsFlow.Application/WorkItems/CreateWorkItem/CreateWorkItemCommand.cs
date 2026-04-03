using OpsFlow.Domain.WorkItems;

namespace OpsFlow.Application.WorkItems.CreateWorkItem;

public sealed record CreateWorkItemCommand(
	string Title,
	string? Description,
	WorkItemPriority Priority);