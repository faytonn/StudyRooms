using Microsoft.Extensions.DependencyInjection;
using StudyRooms.Application.Abstractions;
using StudyRooms.Application.Services;
using AutoMapper;
using StudyRooms.Application.Mappings;
using Microsoft.AspNetCore.SignalR;

namespace StudyRooms.Application;

public static class ServiceRegistrations
{
	public static IServiceCollection AddApplicationServices(this IServiceCollection services)
	{
		// Register AutoMapper
		var mapperConfig = new MapperConfiguration(mc =>
		{
			mc.AddProfile(new MappingProfile());
		});
		services.AddSingleton(mapperConfig.CreateMapper());
		
		// IHttpContextAccessor for current user access
		services.AddHttpContextAccessor();
		
		// Register application services
		services.AddScoped<IRoomService, RoomService>();
		services.AddScoped<IUserService, UserService>();
		
		// Register SignalR service - will be configured with specific hub in API layer
		services.AddScoped(typeof(SignalRService<>));
		
		return services;
	}
}
