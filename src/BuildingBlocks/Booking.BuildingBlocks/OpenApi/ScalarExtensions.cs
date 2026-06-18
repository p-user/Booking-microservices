using Microsoft.AspNetCore.Routing;
using Scalar.AspNetCore;

namespace Booking.BuildingBlocks.OpenApi
{

    public record ScalarServiceDocument(string Name, string SpecUrl);
    public static class ScalarExtensions
    {
        public static IEndpointRouteBuilder MapGatewayScalar(this IEndpointRouteBuilder app, IEnumerable<ScalarServiceDocument> documents)
        {
            app.MapScalarApiReference(options =>
            {
                options.Title = "Booking Solutions — API Reference";
                options.Theme = ScalarTheme.Solarized;
                options.Layout = ScalarLayout.Modern;

                options.WithDefaultHttpClient(ScalarTarget.Shell, ScalarClient.Curl)
                  .AddPreferredSecuritySchemes("Bearer");

                foreach (var doc in documents)
                {
                    options.AddDocument(
                        documentName: doc.Name,
                        routePattern: doc.SpecUrl);
                }

            });

            return app;
        }


    }



}
