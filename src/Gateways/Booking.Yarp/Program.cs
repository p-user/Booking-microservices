using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add named OpenAPI docs — these satisfy Scalar's DI requirements
// YARP intercepts the actual routes so these never serve locally
builder.Services.AddOpenApi("rooms");
builder.Services.AddOpenApi("administration");

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddServiceDiscoveryDestinationResolver();

var app = builder.Build();

app.MapDefaultEndpoints();
app.MapReverseProxy(); // ← YARP intercepts /openapi/rooms and /openapi/administration here

app.MapScalarApiReference(options =>
{
    options.Title = "Booking Solutions — API Reference";
    options.Theme = ScalarTheme.Moon;
    options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);

    // Use full absolute URL with {documentName} placeholder — this is the key
    options.AddDocument("v1", "Rooms Service", "https://localhost:7000/openapi/rooms");
    options.AddDocument("v1", "Administration Service", "https://localhost:7000/openapi/administration");
});

app.UseHttpsRedirection();
app.Run();