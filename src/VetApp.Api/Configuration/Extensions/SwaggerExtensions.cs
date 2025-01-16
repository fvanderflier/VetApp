using System.Reflection;

using Microsoft.OpenApi.Models;

namespace VetApp.Api.Configuration.Extensions;

internal static class SwaggerExtensions
{
    internal static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services, IConfiguration configuration)
    {
        var apiName = $"{configuration.GetSection("AppOptions:Name").Value} API";
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1",
                new OpenApiInfo
                {
                    Title = apiName,
                    Version = "v1",
                    Description = $"{apiName} for modular monolith .NET application."
                });
            options.CustomSchemaIds(t => t.ToString());

            // var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            // var commentsFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            // var commentsFile = Path.Combine(baseDirectory, commentsFileName);
            // options.IncludeXmlComments(commentsFile);

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description =
                    "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header
                    },
                    new List<string>()
                }
            });
        });

        return services;
    }

    internal static IApplicationBuilder UseSwaggerDocumentation(this IApplicationBuilder app, IConfiguration configuration)
    {
        app.UseSwagger();

        var apiName = $"{configuration.GetSection("AppOptions:Name").Value} API";
        app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", apiName); });

        return app;
    }
}