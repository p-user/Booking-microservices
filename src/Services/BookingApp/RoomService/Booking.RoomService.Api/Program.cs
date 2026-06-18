

using Booking.BuildingBlocks.Mapster;
using Booking.BuildingBlocks.OpenApi;
using Booking.MultiTenancy.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddControllers();


// OpenAPI via BuildingBlocks
builder.Services.AddServiceOpenApi(
    title: "Rooms Service",
    version: "v1",
    description: "Manage hotel rooms",
    gatewayPrefix: "/api/rooms" // Important: matches the YARP config for this service
);





var currentAssembly = System.Reflection.Assembly.GetExecutingAssembly();
builder.Services.AddMapster(currentAssembly);

var app = builder.Build();

app.MapDefaultEndpoints();
app.UseMultiTenancy();

app.UseMigration<RoomServiceDbContext>();
app.UseHttpsRedirection();


//app.UseAuthorization();

app.MapControllers();
app.MapServiceOpenApi();



app.Run();
