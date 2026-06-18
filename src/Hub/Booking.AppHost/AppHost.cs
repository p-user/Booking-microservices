
var builder = DistributedApplication.CreateBuilder(args);

// Register each microservice — Aspire assigns ports automatically
var roomsApi = builder.AddProject<Projects.Booking_RoomService_Api>("rooms-service");
var administrationApi = builder.AddProject<Projects.Booking_Administration_Api>("administration-service");

builder.AddProject<Projects.Booking_Yarp>("gateway")
    .WithExternalHttpEndpoints()
    .WithReference(roomsApi)
    .WithReference(administrationApi);



builder.Build().Run();