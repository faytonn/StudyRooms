using Microsoft.Extensions.DependencyInjection;
using StudyRooms.Application.Abstractions;
using StudyRooms.Application.Services;
using AutoMapper;
using StudyRooms.Application.Mappings;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Http;

namespace StudyRooms.Application;

public static class ServiceRegistrations
{
	public static IServiceCollection AddApplicationServices(this IServiceCollection services)
	{
		var mapperConfig = new MapperConfiguration(mc =>
		{
			mc.AddProfile(new MappingProfile());
		});
		services.AddSingleton(mapperConfig.CreateMapper());
		
		services.AddScoped<IRoomService, RoomService>();
		services.AddScoped<IUserService, UserService>();
		
		services.AddScoped(typeof(SignalRService<>));
		
		return services;
	}
}
