using GenericRepositoryExample.Data;
using GenericRepositoryExample.Interfaces;
using GenericRepositoryExample.Repositories;
using GenericRepositoryExample.Repositories.Caching;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1? Add MSSQL DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2? Register BaseRepository
builder.Services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));

// 3? Register concrete repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBlogRepository, BlogRepository>();
builder.Services.AddScoped<IResumeRepository, ResumeRepository>();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("RedisConnection");
    options.InstanceName = "advancedrepopattern";
});

// 5? Register CachedUserRepository as decorator
builder.Services.Decorate<IUserRepository, CachedUserRepository>();

// 6? Optional: JSON serialization settings for reuse
//builder.Services.AddSingleton(new JsonSerializerOptions
//{
//    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
//    WriteIndented = true
//});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
