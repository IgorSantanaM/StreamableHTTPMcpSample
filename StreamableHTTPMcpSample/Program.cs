using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using StreamableHTTPMcpSample.Configuration;
using StreamableHTTPMcpSample.Storage;
using StreamableHTTPMcpSample.Tools;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection(StorageOptions.SectionName));
builder.Services.AddSingleton<StorageClient>();
builder.Services.AddSingleton<TodoListTools>();
builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithTools<TodoListTools>();

var app = builder.Build();

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Urls.Add($"http://+{port}");

app.MapMcp("/mcp");

app.Run();