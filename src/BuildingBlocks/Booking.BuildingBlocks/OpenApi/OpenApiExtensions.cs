using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace Booking.BuildingBlocks.OpenApi
{
    public static class OpenApiExtensions
    {
        public static IServiceCollection AddServiceOpenApi(this IServiceCollection services, string title, string version = "v1", string? description = null, string? gatewayPrefix = null)
        {
            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, ct) =>
                {
                    document.Info = new OpenApiInfo
                    {
                        Title = title,
                        Version = version,
                        Description = description ?? $"API documentation for {title}"
                    };

                    document.Servers =
                    [
                        new OpenApiServer { Url = gatewayPrefix ?? "/" }
                    ];

                    return Task.CompletedTask;
                });
            });

            return services;
        }



        public static IEndpointRouteBuilder MapServiceOpenApi(this IEndpointRouteBuilder app)
        {
            app.MapOpenApi(); // serves at /openapi/v1.json by default

            return app;
        }

    }
}
