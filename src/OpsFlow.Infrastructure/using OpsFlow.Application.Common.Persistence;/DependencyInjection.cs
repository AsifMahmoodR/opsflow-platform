using Microsoft.Extensions.DependencyInjection;
using OpsFlow.Application.Common.Persistence;
using OpsFlow.Infrastructure.Persistence;

namespace OpsFlow.Infrastructure;

public static class DependencyInjection
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services)
	{
		services.AddSingleton<IWorkItemRepository, InMemoryWorkItemRepository>();
		return services;
	}
}