//using Microsoft.OpenApi.Models;
using LibraryManagement.Api.DependencyInjection;
using LibraryManagement.Api.Repositories.Implementations;
using LibraryManagement.Api.Repositories.Interfaces;
using LibraryManagement.Api.Services;
using LibraryManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.OpenApi;
using System.Reflection;
using Unity.Microsoft.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBorrowRepository, BorrowRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILibraryService, LibraryService>();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Library Management API",
        Version = "v1",
        Description = "API for managing books, clients, and borrowings in a library"
    });
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

// Unity DI setup
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var container = UnityConfig.Register(connectionString);
builder.WebHost.UseUnityServiceProvider(container);
//builder.Host.UseServiceProviderFactory(new UnityServiceProviderFactory(container));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Library API v1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
