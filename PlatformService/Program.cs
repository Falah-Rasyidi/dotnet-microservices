using Microsoft.EntityFrameworkCore;
using PlatformService.AsyncDataServices;
using PlatformService.Data;
using PlatformService.Profiles;
using PlatformService.SyncDataServices.Grpc;
using PlatformService.SyncDataServices.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
if (builder.Environment.IsProduction())
{
    Console.WriteLine("Using SQL Server database");
    builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("PlatformsConn")));
}
else
{
    Console.WriteLine("Using in-memory database");
    builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("db"));
}

builder.Services.AddScoped<IPlatformRepo, PlatformRepoImpl>();

builder.Services.AddHttpClient<ICommandDataClient, HttpCommandDataClient>();

var messageBusClient = await MessageBusClientImpl.ConnectToRabbitMQ(builder.Configuration);
builder.Services.AddSingleton<IMessageBusClient>(messageBusClient);

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<PlatformProfile>());

builder.Services.AddGrpc();

builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        SeedData.AddPlatforms(services, builder.Environment.IsProduction());
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred seeding the DB.");
    }
}

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.MapGrpcService<GrpcPlatformService>();

app.MapGet("/protos/platforms.proto", async context =>
{
    await context.Response.WriteAsync(File.ReadAllText("Protos/platforms.proto"));
});

app.Run();
