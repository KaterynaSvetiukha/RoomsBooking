using RoomsBooking.Data;
using RoomsBooking.Extensions;
using RoomsBooking.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddSwagger();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(opt =>
{
    opt.SwaggerEndpoint("/swagger/v1/swagger.json", "Rooms Booking API v1");
});

app.UseHttpsRedirection();
app.MapControllers();

await DbInitializer.InitializeAsync(app.Services);

app.Run();

public partial class Program { }

