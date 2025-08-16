using Microsoft.Extensions.DependencyInjection;
using StudyRooms.Application.Abstractions;
using StudyRooms.Application.Abstractions.External;
using StudyRooms.Infrastracture.Services;

namespace StudyRooms.Infrastracture;

public static class ServiceRegistrations
{
	public static IServiceCollection AddInfrastructureServices(
		this IServiceCollection services)
	{
		services.AddScoped<ICommunicationService, AzureCommunicationService>();
		services.AddScoped<ICloudinaryService, CloudinaryService>();
		
		return services;
	}
}
