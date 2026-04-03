using OpsFlow.Domain.WorkItems;

namespace OpsFlow.Tests.Domain;

public class WorkItemTests
{
	[Fact]
	public void Create_Should_Set_Default_Status_To_Open()
	{
		var item = WorkItem.Create("Investigate payment issue", "Check timeout logs", WorkItemPriority.High);

		Assert.Equal(WorkItemStatus.Open, item.Status);
	}

	[Fact]
	public void Create_Should_Trim_Title()
	{
		var item = WorkItem.Create("  Investigate issue  ", null, WorkItemPriority.Medium);

		Assert.Equal("Investigate issue", item.Title);
	}

	[Fact]
	public void Create_Should_Throw_When_Title_Is_Empty()
	{
		Assert.Throws<ArgumentException>(() =>
			WorkItem.Create(" ", null, WorkItemPriority.Low));
	}
}