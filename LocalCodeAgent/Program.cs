using LocalCodeAgent.Agents;
using LocalCodeAgent.Agents.Tools;
using LocalCodeAgent.Services;
using Qdrant.Client;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<IOllamaService, OllamaService>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Ollama:Url"] ?? "http://localhost:11434");
    c.Timeout = TimeSpan.FromMinutes(10); // Increase timeout for long-running LLM requests
});

builder.Services.AddSingleton<QdrantClient>(_ =>
    new QdrantClient(
        builder.Configuration["Qdrant:Host"] ?? "localhost",
        int.Parse(builder.Configuration["Qdrant:Port"] ?? "6333")));

builder.Services.AddScoped<IQdrantService, QdrantService>();
builder.Services.AddScoped<ICodeAnalyzerService, CodeAnalyzerService>();

builder.Services.AddScoped<IAgentTool, ScanLocalCodeTool>();
builder.Services.AddScoped<IAgentTool, RunCodeTool>();
builder.Services.AddScoped<IAgentTool, SaveCodeTool>();
builder.Services.AddScoped<IAgentTool, SearchMemoryTool>();
builder.Services.AddScoped<IAgentTool, AutoFixTool>();
builder.Services.AddScoped<IAgentTool, RestoreFileTool>();
builder.Services.AddScoped<IAgentTool, ListBackupsTool>();
builder.Services.AddScoped<IAgentTool, DeleteBackupsTool>();
builder.Services.AddScoped<IAgentTool, CompileProjectTool>();
builder.Services.AddScoped<ListBackupsTool>();
builder.Services.AddScoped<RestoreFileTool>();
builder.Services.AddScoped<DeleteBackupsTool>();
builder.Services.AddScoped<LocalAgent>();
// CORS for Blazor
builder.Services.AddCors(options =>
{
    options.AddPolicy("Blazor", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});


var app = builder.Build();
// In app.Build()
app.UseCors("Blazor");

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();