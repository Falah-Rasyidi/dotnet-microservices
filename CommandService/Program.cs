using CommandService.Data;
using CommandService.Profiles;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<ICommandRepo, CommandRepoImpl>();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<CommandProfile>());

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
