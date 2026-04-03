using OpsFlow.Application.WorkItems.CreateWorkItem;
using OpsFlow.Domain.WorkItems;

namespace OpsFlow.Tests.Application;

public class CreateWorkItemCommandValidatorTests
{
	private readonly CreateWorkItemCommandValidator _validator = new();

	[Fact]
	public async Task Should_Fail_When_Title_Is_Empty()
	{
		var command = new CreateWorkItemCommand("", "desc", WorkItemPriority.Low);

		var result = await _validator.ValidateAsync(command);

		Assert.False(result.IsValid);
		Assert.Contains(result.Errors, e => e.PropertyName == "Title");
	}

	[Fact]
	public async Task Should_Pass_For_Valid_Command()
	{
		var command = new CreateWorkItemCommand("Valid title", "desc", WorkItemPriority.High);

		var result = await _validator.ValidateAsync(command);

		Assert.True(result.IsValid);
	}
}