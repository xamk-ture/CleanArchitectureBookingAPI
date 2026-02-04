using BookingSystem.Application.UseCases.Bookings;
using BookingSystem.Application.UseCases.Resources;
using BookingSystem.Domain.Repositories;
using BookingSystem.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Booking System API", 
        Version = "v1",
        Description = "Clean Architecture Booking System - Part 1"
    });
});

// Register Repositories (Singleton for InMemory - would be Scoped for EF Core)
builder.Services.AddSingleton<IResourceRepository, InMemoryResourceRepository>();
builder.Services.AddSingleton<IBookingRepository, InMemoryBookingRepository>();

// Register Use Cases
builder.Services.AddScoped<CreateBookingUseCase>();
builder.Services.AddScoped<GetBookingsUseCase>();
builder.Services.AddScoped<GetBookingByIdUseCase>();
builder.Services.AddScoped<CancelBookingUseCase>();
builder.Services.AddScoped<CreateResourceUseCase>();
builder.Services.AddScoped<GetResourcesUseCase>();
builder.Services.AddScoped<GetResourceByIdUseCase>();

// Configure JSON serialization to handle enums
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Booking System API v1");
    });
}

app.UseAuthorization();

app.MapControllers();

app.Run();
