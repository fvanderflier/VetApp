using UserAccess.Module;

using VetApp.Api.Configuration.Extensions;

internal class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddControllers();
        builder.Services.AddSwaggerDocumentation(builder.Configuration);

        builder.Services.AddJwtAuthentication(builder.Configuration);
        
        // Modules
        builder.Services.AddUserAccessModule(builder.Configuration);
        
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

        app.Run();
    }
}
