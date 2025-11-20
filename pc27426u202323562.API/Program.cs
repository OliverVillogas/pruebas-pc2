using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MySql.EntityFrameworkCore; 

using pc27426u202323562.API.Contexts.Shared.Domain.Repositories;
using pc27426u202323562.API.Contexts.Shared.Infrastructure.Persistence.Configuration; 
using pc27426u202323562.API.Contexts.Shared.Infrastructure.Repositories; 

using pc27426u202323562.API.Contexts.Agency.Infrastructure.Persistence.Repositories;
using pc27426u202323562.API.Contexts.Agency.Application.CommandServices;
using pc27426u202323562.API.Contexts.Agency.Domain.Repositories;
using pc27426u202323562.API.Contexts.Agency.Domain.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// --- Configuración de Base de Datos (MySQL) ---
var connectionString = builder.Configuration.GetConnectionString("FinanSecureCenter")
                       ?? throw new InvalidOperationException("Connection string 'FinanSecureCenter' not found.");

builder.Services.AddDbContext<FinanSecureContext>(options =>
{
    options.UseMySQL(connectionString);

    if (builder.Environment.IsDevelopment())
        options.LogTo(Console.WriteLine, LogLevel.Information) 
            .EnableSensitiveDataLogging() 
            .EnableDetailedErrors();
    else if (builder.Environment.IsProduction())
        options.LogTo(Console.WriteLine, LogLevel.Error) 
            .EnableDetailedErrors();
});


// --- Dependency Injection ---

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>)); 

builder.Services.AddScoped<IAgentRepository, AgentRepository>();
builder.Services.AddTransient<IAgentCommandService, AgentCommandService>(); 


// --- Configuración de Swagger/OpenAPI ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "FinanSecure Agent Management API",
        Description = "An ASP.NET Core Web API for managing Agent registrations within the Agency Bounded Context.",
        TermsOfService = new Uri("https://apps.apple.com/us/app/finansecure/id1071221803"), 
        Contact = new OpenApiContact
        {
            Name = "FinanSecure Support Team",
            Url = new Uri("https://play.google.com/store/apps/details?id=com.finansecure.app") 
        },
    });

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
    options.UseInlineDefinitionsForEnums();
});


var app = builder.Build();

// --- Pipeline ---

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "FinanSecure API v1");
    options.RoutePrefix = "swagger";
    options.DocumentTitle = "FinanSecure API Documentation";
});


// Ensure DB is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FinanSecureContext>(); 
    context.Database.EnsureCreated();
}


if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();