using ConsoleApp13.Interfaces;
using ConsoleApp13.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder();


builder.Services.AddScoped<IKebabRestaurant, KebabRestaurant>();

builder.Services.AddScoped<ICuttingBoard, CuttingBoard>();
builder.Services.AddScoped<IDispenser, Dispenser>();
builder.Services.AddScoped<IKebabGrill, KebabGrill>();
builder.Services.AddScoped<IWrapProvider, WrapProvider>();

builder.Services.AddScoped<IRefigerator, Refigerator>();
builder.Services.AddScoped<ISauceDispenser, SauceDispenser>();
builder.Services.AddScoped<IGrillMachine, GrillMachine>();
builder.Services.AddScoped<IWrapShelf, WrapShelf>();

var host = builder.Build();

var kebabRestaurant = host.Services.GetRequiredService<IKebabRestaurant>();
var logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Program");

var kebab = kebabRestaurant.GetKebab("XXL");
logger.LogInformation("Created kebab: {Kebab}", kebab);
