using Baithuchanh4.Application.Interfaces.Repositories;
using Baithuchanh4.Application.Interfaces.Services;
using Baithuchanh4.Application.Services;
using Baithuchanh4.Domain.Entities;
using Baithuchanh4.Infrastructure.Data;
using Baithuchanh4.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Swagger + OpenAPI
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

// EF Core InMemory DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("Baithuchanh4Db"));

// Repositories
builder.Services.AddScoped<IClassRepository, ClassRepository>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

// Services
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Baithuchanh4 API v1");
        c.RoutePrefix = "swagger";
    });
    app.MapOpenApi();
}

// Seed minimal data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Classes.Any())
    {
        db.Classes.Add(new Class { Name = "CNTT1", Description = "Lớp Công nghệ thông tin 1" });
        db.Classes.Add(new Class { Name = "CNTT2", Description = "Lớp Công nghệ thông tin 2" });
        db.SaveChanges();
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
