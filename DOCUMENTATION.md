# Documentation Template - Autonomous Local Code Agent

## Table of Contents
1. [Project Overview](#project-overview)
2. [Architecture](#architecture)
3. [Setup Guide](#setup-guide)
4. [API Reference](#api-reference)
5. [User Guide](#user-guide)
6. [Development Guide](#development-guide)
7. [Troubleshooting](#troubleshooting)
8. [FAQ](#faq)

---

## Project Overview

### Purpose
The Autonomous Local Code Agent is designed to help developers analyze, review, and fix code issues automatically while maintaining complete control and privacy through local execution.

### Key Benefits
- **Privacy First**: All processing happens locally
- **Fast Analysis**: 2-5 seconds for code analysis
- **Transparent**: See exactly what issues are found
- **Safe**: Automatic backups before any changes
- **Flexible**: Use fast analysis or AI-powered review

### Technology Stack
- **Backend**: .NET 9 (ASP.NET Core Web API)
- **Frontend**: Blazor Server
- **AI/LLM**: Ollama (Llama 3.2, Mistral)
- **Vector DB**: Qdrant (Docker)
- **Code Editor**: Monaco Editor
- **Language**: C#

---

## Architecture

### System Components

#### 1. LocalCodeAgent API
**Purpose**: Core backend service providing code analysis and management

**Key Services**:
- `OllamaService`: Interface to local LLM
- `QdrantService`: Vector storage for code memory
- `CodeAnalyzerService`: Direct code analysis using dotnet CLI

**Key Tools**:
- `ScanLocalCodeTool`: Scans .cs files in directory
- `AutoFixTool`: Creates backup and applies fixes
- `RestoreFileTool`: Restores from backup
- `CompileProjectTool`: Compiles and validates projects
- `ListBackupsTool`: Lists available backups
- `DeleteBackupsTool`: Manages backup cleanup

#### 2. BackupUI (Blazor Server)
**Purpose**: Web-based interface for backup management

**Key Features**:
- Monaco Editor integration
- Side-by-side diff view
- Backup list and management
- File viewer with syntax highlighting

#### 3. Agent System
**Purpose**: Autonomous code review and fix workflow

**Workflow**:
```
1. Scan code files
2. Identify issues
3. Create backups
4. Apply fixes
5. Verify with compilation
6. Restore if failed
7. Generate report
```

### Data Flow

```
User Request → API Controller → Code Analyzer/Agent
                    ↓
              Backup System ← File Changes
                    ↓
              Build Verification
                    ↓
              Response to User
```

---

## Setup Guide

### Prerequisites
- .NET 9 SDK
- Docker Desktop
- Ollama (optional, for AI features)
- 4GB RAM minimum
- 10GB disk space

### Installation Steps

#### 1. Install .NET 9 SDK
```bash
# macOS
brew install dotnet

# Windows
winget install Microsoft.DotNet.SDK.9

# Linux
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 9.0
```

#### 2. Install Docker
Download from: https://www.docker.com/products/docker-desktop

#### 3. Install Ollama (Optional)
```bash
# macOS/Linux
curl -fsSL https://ollama.ai/install.sh | sh

# Windows
# Download from https://ollama.ai/download
```

#### 4. Pull AI Models (Optional)
```bash
ollama pull llama3.2:latest
ollama pull mistral:latest
```

#### 5. Clone and Setup
```bash
git clone https://github.com/AfzaalLucky/AutonomousLocalCodeAgent.git
cd AutonomousLocalCodeAgent

# Start Qdrant
docker-compose up -d

# Restore packages
dotnet restore

# Build all projects
dotnet build
```

#### 6. Run Services
```bash
# Terminal 1: Start Ollama (if using AI features)
ollama serve

# Terminal 2: Start API
cd LocalCodeAgent
dotnet run

# Terminal 3: Start UI
cd BackupUI
dotnet run
```

### Verification
- API: https://localhost:5230/swagger
- UI: https://localhost:7077
- Qdrant: http://localhost:6333/dashboard

---

## API Reference

### Analysis Endpoints

#### POST /api/agent/analyze
**Description**: Fast code analysis using dotnet build

**Request**:
```json
{
  "directoryPath": "/path/to/project"
}
```

**Response**:
```json
{
  "projectPath": "/path/to/project",
  "analysisDate": "2025-11-06T17:30:00Z",
  "totalFiles": 12,
  "buildSucceeded": false,
  "errorCount": 3,
  "issueCount": 8,
  "errors": [
    "error CS1061: 'Type' does not contain definition"
  ],
  "issues": [
    {
      "file": "Program.cs",
      "line": 49,
      "severity": "Error",
      "message": "Missing NuGet package",
      "code": "builder.Services.AddSwaggerGen();"
    }
  ],
  "buildOutput": "..."
}
```

**Status Codes**:
- 200: Success
- 400: Invalid directory path
- 500: Analysis failed

---

#### POST /api/agent/review
**Description**: AI-powered code review with automated fixes

**Request**:
```json
{
  "directoryPath": "/path/to/project"
}
```

**Response**:
```json
{
  "review": "Detailed review report with issues found and fixes applied..."
}
```

**Status Codes**:
- 200: Success
- 503: Ollama service unavailable
- 500: Review failed

**Note**: Requires Ollama service running

---

### Backup Management Endpoints

#### POST /api/agent/list-backups
**Description**: List all backups for a file or directory

**Request**:
```json
{
  "path": "/path/to/file.cs"
}
```

**Response**:
```json
{
  "files": [
    {
      "filePath": "/path/to/file.cs",
      "fileName": "file.cs",
      "backupList": [
        "file_backup_20251106_173000.cs",
        "file_backup_20251106_143000.cs"
      ]
    }
  ]
}
```

---

#### POST /api/agent/restore-backup
**Description**: Restore file from latest backup

**Request**:
```json
{
  "path": "/path/to/file.cs"
}
```

**Response**:
```json
{
  "message": "Restored from: file_backup_20251106_173000.cs"
}
```

---

#### POST /api/agent/delete-backups
**Description**: Delete all backups for a file

**Request**:
```json
{
  "path": "/path/to/file.cs"
}
```

**Response**:
```json
{
  "message": "Deleted 5 backups for file.cs"
}
```

---

#### POST /api/agent/view-file
**Description**: View file with current version, backup, and diff

**Request**:
```json
{
  "path": "/path/to/file.cs"
}
```

**Response**:
```json
{
  "current": "current file content...",
  "backup": "backup file content...",
  "diff": "unified diff output..."
}
```

---

## User Guide

### Scenario 1: Quick Code Analysis

**Goal**: Check project for build errors quickly

**Steps**:
1. Open terminal
2. Run analysis:
```bash
curl -X POST http://localhost:5230/api/agent/analyze \
  -H "Content-Type: application/json" \
  -d '{"directoryPath": "/path/to/project"}'
```
3. Review errors and issues in response
4. Fix issues manually or use AI review

**Expected Result**: JSON report with all errors in 2-5 seconds

---

### Scenario 2: AI-Powered Review and Fix

**Goal**: Let AI analyze and fix code issues

**Steps**:
1. Ensure Ollama is running: `ollama serve`
2. Run review:
```bash
curl -X POST http://localhost:5230/api/agent/review \
  -H "Content-Type: application/json" \
  -d '{"directoryPath": "/path/to/project"}'
```
3. Wait 2-10 minutes for analysis
4. Check backups created in `code_backups/` folder
5. Review changes and restore if needed

**Expected Result**: AI review report with fixes applied

---

### Scenario 3: Using the Web UI

**Goal**: Visually manage code backups

**Steps**:
1. Open browser to `https://localhost:7077`
2. Click "Backups" in navigation
3. Enter project directory path
4. Click "Load Backups"
5. Select a file to view
6. Use Monaco Editor to:
   - View current vs backup side-by-side
   - See inline diffs
   - Search code (Ctrl+F)
7. Click "Restore" to rollback changes
8. Click "Delete Backups" to clean up

**Expected Result**: Visual diff view and one-click restore

---

### Scenario 4: Restore After Bad Changes

**Goal**: Rollback to previous working version

**Steps**:
1. Identify the file with issues
2. Use API or UI to restore:

**Via API**:
```bash
curl -X POST http://localhost:5230/api/agent/restore-backup \
  -H "Content-Type: application/json" \
  -d '{"path": "/path/to/file.cs"}'
```

**Via UI**:
- Navigate to Backups page
- Find the file
- Click "Restore Latest"

**Expected Result**: File restored to last backup version

---

## Development Guide

### Project Structure Explained

```
LocalCodeAgent/
├── Agents/
│   ├── IAgentTool.cs          # Tool interface
│   └── LocalAgent.cs          # Main agent orchestrator
├── Controllers/
│   └── AgentController.cs     # API endpoints
├── Models/
│   ├── CodeFile.cs           # Data models
│   ├── DocumentChunk.cs
│   └── ReviewRequest.cs
├── Services/
│   ├── CodeAnalyzerService.cs # Direct code analysis
│   ├── IOllamaService.cs      # LLM interface
│   ├── IQdrantService.cs      # Vector DB interface
│   ├── OllamaService.cs       # LLM implementation
│   └── QdrantService.cs       # Vector DB implementation
├── Tools/
│   ├── AutoFixTool.cs         # Backup and fix code
│   ├── CompileProjectTool.cs  # Build verification
│   ├── DeleteBackupsTool.cs   # Backup cleanup
│   ├── ListBackupsTool.cs     # List backups
│   ├── RestoreFileTool.cs     # Restore from backup
│   ├── RunCodeTool.cs         # Execute code snippets
│   ├── SaveCodeTool.cs        # Save to vector DB
│   ├── ScanLocalCodeTool.cs   # Scan directory
│   └── SearchMemoryTool.cs    # Search vector DB
├── appsettings.json           # Configuration
└── Program.cs                 # Startup
```

### Adding a New Tool

1. Create tool class implementing `IAgentTool`:
```csharp
public class MyNewTool : IAgentTool
{
    public string Name => "my_new_tool";
    public string Description => "What this tool does";

    public async Task<string> ExecuteAsync(Dictionary<string, object> args)
    {
        // Tool implementation
        return "Result";
    }
}
```

2. Register in `Program.cs`:
```csharp
builder.Services.AddScoped<IAgentTool, MyNewTool>();
```

3. Tool is now available to the agent

### Adding a New API Endpoint

1. Add method to `AgentController.cs`:
```csharp
[HttpPost("my-endpoint")]
public async Task<IActionResult> MyEndpoint([FromBody] MyRequest req)
{
    // Implementation
    return Ok(new { result = "data" });
}
```

2. Test with curl or Swagger

### Customizing the Agent

Edit `LocalAgent.cs` to change:
- Agent prompt/instructions
- Tool execution order
- Max steps (default: 15)
- Response format

---

## Troubleshooting

### Issue: Ollama 404 Error
**Symptom**: `Response status code does not indicate success: 404`

**Solution**:
1. Check if Ollama is running: `curl http://localhost:11434/api/tags`
2. Start Ollama: `ollama serve`
3. Verify model exists: `ollama list`
4. Pull model if missing: `ollama pull llama3.2:latest`

---

### Issue: Timeout During Review
**Symptom**: `TaskCanceledException: HttpClient.Timeout`

**Solution**:
Increase timeout in `Program.cs`:
```csharp
builder.Services.AddHttpClient<IOllamaService, OllamaService>(c =>
{
    c.Timeout = TimeSpan.FromMinutes(20); // Increase as needed
});
```

---

### Issue: Qdrant Connection Failed
**Symptom**: Cannot connect to Qdrant

**Solution**:
1. Check if Qdrant is running: `docker ps`
2. Start if not running: `docker-compose up -d`
3. Verify connection: `curl http://localhost:6333`

---

### Issue: Build Fails with Missing Dependencies
**Symptom**: `error CS1061: does not contain a definition`

**Solution**:
1. Restore packages: `dotnet restore`
2. Clean build: `dotnet clean && dotnet build`
3. Check .csproj for missing PackageReferences

---

### Issue: Port Already in Use
**Symptom**: `Unable to bind to https://localhost:5230`

**Solution**:
1. Find process using port: `lsof -i :5230`
2. Kill process: `kill -9 <PID>`
3. Or change port in `launchSettings.json`

---

## FAQ

### Q: Do I need Ollama for basic analysis?
**A**: No. The `/api/agent/analyze` endpoint works without Ollama using dotnet build.

### Q: How much disk space do backups use?
**A**: Each backup is a full copy of the file. Monitor `code_backups/` folder size.

### Q: Can I use GPT-4 instead of Ollama?
**A**: Yes, but you'd need to modify `OllamaService` to call OpenAI API. This would compromise privacy.

### Q: Is this safe to use on production code?
**A**: Yes, with caution. Always review changes before committing. Backups are created automatically.

### Q: Can I run this in CI/CD?
**A**: Yes. Use the `/api/agent/analyze` endpoint in your pipeline for fast checks.

### Q: How do I update to latest version?
**A**: 
```bash
git pull origin main
dotnet restore
dotnet build
```

### Q: Can I analyze non-C# projects?
**A**: Currently optimized for C#. You'd need to add tools for other languages.

### Q: What's the difference between analyze and review?
**A**: 
- **Analyze**: Fast (2-5s), uses dotnet build, no AI needed
- **Review**: Slow (2-10min), uses AI for intelligent analysis and fixes

---

## Additional Resources

### Useful Links
- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [Ollama Documentation](https://ollama.ai/docs)
- [Qdrant Documentation](https://qdrant.tech/documentation/)
- [Monaco Editor API](https://microsoft.github.io/monaco-editor/api/)
- [Blazor Documentation](https://docs.microsoft.com/aspnet/core/blazor/)

### Example Projects
- BuggyCode - Sample project included in repository
- See `test-analyze.http` for API examples

### Contributing
- Submit issues on GitHub
- Pull requests welcome
- Follow existing code style
- Add tests for new features

---

**Last Updated**: November 6, 2025
**Version**: 1.0.0
**Maintainer**: Muhammad Afzal (@AfzaalLucky)
