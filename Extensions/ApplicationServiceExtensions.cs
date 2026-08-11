using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RoomsBooking.Data;
using RoomsBooking.Repositories;
using RoomsBooking.Repositories.Interfaces;
using RoomsBooking.Services;
using RoomsBooking.Services.Interfaces;

namespace RoomsBooking.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddDatabase(
        this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<RoomsDbContext>(opt =>
            opt.UseSqlite(config.GetConnectionString("DefaultConnection")));
        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();

        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();

        services.AddSingleton<PricingService>();

        return services;
    }

    public static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(opt =>
        {
            opt.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Rooms Booking API",
                Version = "v1",
                Description = "REST API для управління конференц-залами, бронюванням та розрахунку вартості оренди"
            });

            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                opt.IncludeXmlComments(xmlPath);
            }
        });

        return services;
    }
}
