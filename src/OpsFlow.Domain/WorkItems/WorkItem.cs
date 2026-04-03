namespace OpsFlow.Domain.WorkItems;

public sealed class WorkItem
{
	public Guid Id { get; private set; }
	public string Title { get; private set; }
	public string? Description { get; private set; }
	public WorkItemPriority Priority { get; private set; }
	public WorkItemStatus Status { get; private set; }
	public DateTime CreatedAtUtc { get; private set; }

	private WorkItem()
	{
		Title = string.Empty;
	}

	private WorkItem(
		Guid id,
		string title,
		string? description,
		WorkItemPriority priority,
		DateTime createdAtUtc)
	{
		Id = id;
		Title = title;
		Description = description;
		Priority = priority;
		Status = WorkItemStatus.Open;
		CreatedAtUtc = createdAtUtc;
	}

	public static WorkItem Create(
		string title,
		string? description,
		WorkItemPriority priority)
	{
		if (string.IsNullOrWhiteSpace(title))
			throw new ArgumentException("Title is required.", nameof(title));

		if (title.Length > 100)
			throw new ArgumentException("Title must be 100 characters or fewer.", nameof(title));

		if (description is { Length: > 1000 })
			throw new ArgumentException("Description must be 1000 characters or fewer.", nameof(description));

		return new WorkItem(
			Guid.NewGuid(),
			title.Trim(),
			string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
			priority,
			DateTime.UtcNow);
	}
}