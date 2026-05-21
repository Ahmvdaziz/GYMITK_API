using FluentValidation;
using FluentValidation.AspNetCore;
using GYMAPI.Application.Mapping;
using GYMAPI.Application.Services;
using GYMAPI.Application.Validation.Members;
using GYMAPI.Infrastructure.Persistence;
using GYMAPI.Infrastructure.Repositories;
using GYMAPI.Middleware;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gym Management API",
        Version = "v1",
        Description = "Gym operations API for members, trainers, memberships, payments, attendance, and workout plans."
    });
});

builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GymDb")));

builder.Services.AddAutoMapper(options =>
{
    var autoMapperLicenseKey = builder.Configuration["AutoMapper:LicenseKey"];

    if (!string.IsNullOrWhiteSpace(autoMapperLicenseKey))
    {
        options.LicenseKey = autoMapperLicenseKey;
    }
}, typeof(GymMappingProfile));
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateMemberDtoValidator>();
builder.Services.AddRepositories();
builder.Services.AddApplicationServices();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
    dbContext.Database.Migrate();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
