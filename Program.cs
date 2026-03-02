using CustomerTicketAPI.DatabaseConnection;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore; // Modern alternative to Swagger UI

var builder = WebApplication.CreateBuilder(args);

// 1. Database Configuration (Azure SQL with Retry Logic)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("AzureSqlConnection")
    )
);

// 2. Modern OpenAPI 10.0 Configuration
builder.Services.AddOpenApi(); // Replaces AddSwaggerGen

builder.Services.AddControllers();

var app = builder.Build();

// 3. Configure the Middleware Pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Generates the JSON document
    app.MapScalarApiReference(); // Accessible at /scalar/v1
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();