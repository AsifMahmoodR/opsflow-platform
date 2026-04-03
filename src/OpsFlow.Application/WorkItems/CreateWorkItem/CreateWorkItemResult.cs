using OpsFlow.Domain.WorkItems;

namespace OpsFlow.Application.WorkItems.CreateWorkItem;

public sealed record CreateWorkItemResult(
	Guid Id,
	string Title,
	string? Description,
	WorkItemPriority Priority,
	WorkItemStatus Status,
	DateTime CreatedAtUtc);