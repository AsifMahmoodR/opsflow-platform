using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OpsFlow.Domain.WorkItems;

namespace OpsFlow.Tests.Api;

public class CreateWorkItemEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
	private readonly HttpClient _client;

	public CreateWorkItemEndpointTests(WebApplicationFactory<Program> factory)
	{
		_client = factory.CreateClient();
	}

	[Fact]
	public async Task Post_WorkItems_Should_Return_Created_For_Valid_Request()
	{
		var request = new
		{
			Title = "Investigate dead-letter queue build-up",
			Description = "Review message retry behavior",
			Priority = WorkItemPriority.High
		};

		var response = await _client.PostAsJsonAsync("/work-items", request);

		Assert.Equal(HttpStatusCode.Created, response.StatusCode);
	}

	[Fact]
	public async Task Post_WorkItems_Should_Return_BadRequest_For_Invalid_Request()
	{
		var request = new
		{
			Title = "",
			Description = "Invalid because title is empty",
			Priority = WorkItemPriority.Low
		};

		var response = await _client.PostAsJsonAsync("/work-items", request);

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
	}
}