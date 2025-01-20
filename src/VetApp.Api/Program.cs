using Ambulance.Module;
using Ambulance.Module.Consumers;

using MassTransit;

using Serilog;

using UserAccess.Module;

using VetApp.Api.Configuration;
using VetApp.Api.Configuration.Extensions;

namespace VetApp.Api;

internal class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Host.UseSerilog((context, configuration) =>
            configuration.ReadFrom.Configuration(context.Configuration));
 
        builder.Services.AddControllers();
        builder.Services.AddSwaggerDocumentation(builder.Configuration);

        builder.Services.AddJwtAuthentication(builder.Configuration);
        builder.Services.AddMessageBus();
        
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();
        
        // Modules
        builder.Services.AddUserAccessModule(builder.Configuration);
        builder.Services.AddAmbulanceModule(builder.Configuration);
        // App
        var app = builder.Build();
        app.MapControllers();
    
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerDocumentation(builder.Configuration);
        }
        
        app.UseHttpsRedirection();

        app.UseUserAccessModule(app.Environment);
        app.UseAmbulanceModule(app.Environment);
        
        app.UseExceptionHandler();
        
        app.Run();
    }
}