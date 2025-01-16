using VetApp.Api.Configuration.Extensions;

internal class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddSwaggerDocumentation();

        // Modules
        builder.Services.AddUserAccessModule(builder.Configuration);
        
        // App
        var app = builder.Build();
        app.MapControllers();
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerDocumentation();
        }

        app.UseHttpsRedirection();

        app.UseUserAccessModule();

        app.Run();
    }
}
