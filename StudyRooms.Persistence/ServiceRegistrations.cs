using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudyRooms.Application.Abstractions;
using StudyRooms.Persistence.Contexts;
using StudyRooms.Persistence.Repositories;
using StudyRooms.Persistence.DataInitializers;
using StudyRooms.Persistence.Repositories.Generic;
using StudyRooms.Application.Abstractions.Generic;

namespace StudyRooms.Persistence;

public static class ServiceRegistrations
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IRoomMemberRepository, RoomMemberRepository>();

        services.AddScoped<DbContextInitializer>();

        return services;
    }
}
