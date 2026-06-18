using Booking.BuildingBlocks.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.

builder.Services.AddControllers();

// OpenAPI via BuildingBlocks
builder.Services.AddServiceOpenApi(
    title: "Administration Service",
    version: "v1",
    description: "Manage hotel administration",
    gatewayPrefix: "/api/administration" // Important: matches the YARP config for this service
);


var app = builder.Build();

app.MapDefaultEndpoints();

app.UseHttpsRedirection();



app.MapControllers();
app.MapServiceOpenApi();

app.Run();
