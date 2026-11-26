using CommandService.Data;
using CommandService.EventProcessing;
using CommandService.Profiles;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("db"));

builder.Services.AddScoped<ICommandRepo, CommandRepoImpl>();

builder.Services.AddSingleton<IEventProcessor, EventProcessorImpl>();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<CommandProfile>());

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
