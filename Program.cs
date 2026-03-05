using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using UtmMarket;
using UtmMarket.Infrastructure.DependencyInjection;
using UtmMarket.Application.DependencyInjection;

// UTM Market - Console UX Orchestrator (Clean Architecture)
// Powered by .NET 10 & C# 14

var builder = Host.CreateApplicationBuilder(args);

// 1. Environment & Console Configuration
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

if (builder.Environment.IsDevelopment())
{
    // Explicitly load user secrets in Development environment for security
    builder.Configuration.AddUserSecrets<Program>();
}

// 2. Service Registration (Infrastructure, Application & Orchestrator)
builder.Services.AddInfrastructure();
builder.Services.AddApplication();
builder.Services.AddSingleton<ConsoleMenuOrchestrator>();

using var host = builder.Build();

// 3. Execution (Running the Orchestrator)
var orchestrator = host.Services.GetRequiredService<ConsoleMenuOrchestrator>();
await orchestrator.RunAsync(default);
