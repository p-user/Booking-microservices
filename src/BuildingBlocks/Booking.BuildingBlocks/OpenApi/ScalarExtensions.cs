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
                options.Theme = ScalarTheme.DeepSpace;
                options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);

                foreach (var doc in documents)
                    options.AddDocument(doc.Name, doc.SpecUrl);
            });

            return app;
        }


    }


        
}
