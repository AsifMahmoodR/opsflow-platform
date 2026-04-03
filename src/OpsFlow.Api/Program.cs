using FluentValidation;
using FluentValidation.Results;
using OpsFlow.Application.WorkItems.CreateWorkItem;
using OpsFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

builder.Services.AddInfrastructure();
builder.Services.AddValidatorsFromAssemblyContaining<CreateWorkItemCommandValidator>();
builder.Services.AddScoped<CreateWorkItemHandler>();

var app = builder.Build();

app.UseExceptionHandler();

app.MapPost("/work-items", async (
	CreateWorkItemRequest request,
	IValidator<CreateWorkItemCommand> validator,
	CreateWorkItemHandler handler,
	CancellationToken cancellationToken) =>
{
	var command = new CreateWorkItemCommand(
		request.Title,
		request.Description,
		request.Priority);

	ValidationResult validationResult = await validator.ValidateAsync(command, cancellationToken);

	if (!validationResult.IsValid)
	{
		return Results.ValidationProblem(
			validationResult.ToDictionary());
	}

	var result = await handler.HandleAsync(command, cancellationToken);

	return Results.Created($"/work-items/{result.Id}", result);
});

app.Run();

public sealed record CreateWorkItemRequest(
	string Title,
	string? Description,
	OpsFlow.Domain.WorkItems.WorkItemPriority Priority);

public partial class Program;