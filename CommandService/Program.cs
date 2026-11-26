using CommandService.AsyncDataServices;
using CommandService.Data;
using CommandService.EventProcessing;
using CommandService.Profiles;
using CommandService.SyncDataServices.Grpc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("db"));

builder.Services.AddScoped<ICommandRepo, CommandRepoImpl>();

builder.Services.AddControllers();

builder.Services.AddHostedService<MessageBusSubscriber>();

builder.Services.AddSingleton<IEventProcessor, EventProcessorImpl>();

builder.Services.AddScoped<IPlatformDataClient, PlatformDataClientImpl>();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<CommandProfile>());

var app = builder.Build();

// Configure the HTTP request pipeline.

PrepDb.PrepPopulation(app);

app.UseAuthorization();

app.MapControllers();

app.Run();
