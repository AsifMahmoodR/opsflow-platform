using FluentValidation;

namespace OpsFlow.Application.WorkItems.CreateWorkItem;

public sealed class CreateWorkItemCommandValidator : AbstractValidator<CreateWorkItemCommand>
{
	public CreateWorkItemCommandValidator()
	{
		RuleFor(x => x.Title)
			.NotEmpty()
			.MaximumLength(100);

		RuleFor(x => x.Description)
			.MaximumLength(1000);

		RuleFor(x => x.Priority)
			.IsInEnum();
	}
}