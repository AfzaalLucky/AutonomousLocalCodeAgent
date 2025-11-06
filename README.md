# Autonomous Local Code Agent 🤖

**A fully local, autonomous C# code analysis and review agent** with automatic bug detection, code fixes, backup/restore capabilities, and a Monaco-powered web UI for managing code backups.

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Blazor](https://img.shields.io/badge/Blazor-Server-512BD4)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![Ollama](https://img.shields.io/badge/Ollama-Local%20LLM-000000)](https://ollama.ai/)
[![Qdrant](https://img.shields.io/badge/Qdrant-Vector%20DB-DC244C)](https://qdrant.tech/)

---

## 🌟 Features

### Core Capabilities
- ✅ **Automated Code Analysis** - Fast, accurate analysis using `dotnet build`
- ✅ **AI-Powered Review** - Intelligent code review using local LLMs (Llama 3.2, Mistral)
- ✅ **Automatic Backup System** - Creates timestamped backups before any changes
- ✅ **One-Click Restore** - Rollback to previous versions instantly
- ✅ **Build Verification** - Compiles projects to detect real errors
- ✅ **Code Issue Detection** - Finds TODO/FIXME comments, NotImplementedException, null issues

### Web UI Features (BackupUI)
- 🎨 **Monaco Editor** - Full VS Code editing experience in the browser
- 📊 **Side-by-side Diff View** - Git-style comparison of current vs backup
- 🔍 **Inline Diff** - Word-level change highlighting
- 🔎 **Search (Ctrl+F)** - Quick find in code
- 📋 **Backup Management** - List, view, restore, and delete backups
- 🎯 **Line Numbers & Code Folding** - Professional code viewing
- 🗺️ **Minimap** - Navigate large files easily

### Privacy & Control
- 🔒 **100% Local** - No data leaves your machine
- 🚫 **No Cloud APIs** - Complete privacy and control
- ⚡ **Fast Analysis** - 2-5 seconds for code analysis
- 🎯 **Transparent** - See exactly what issues are found

---

## 🏗️ Architecture

```
AutonomousLocalCodeAgent/
├── LocalCodeAgent/           # Main API (ASP.NET Core)
│   ├── Agents/              # AI agent logic
│   ├── Controllers/         # API endpoints
│   ├── Services/            # Ollama, Qdrant, Code Analyzer
│   └── Tools/               # Agent tools (scan, fix, backup, restore)
├── BackupUI/                # Web UI (Blazor Server)
│   ├── Components/          # Blazor components
│   ├── Pages/              # UI pages (Home, Backups)
│   └── wwwroot/            # Static assets & Monaco Editor
├── BuggyCode/              # Sample buggy project for testing
└── docker-compose.yml      # Qdrant vector database
```

---

## 🚀 Quick Start

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Ollama](https://ollama.ai/) (for AI-powered features)

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/AfzaalLucky/AutonomousLocalCodeAgent.git
cd AutonomousLocalCodeAgent
```

2. **Start Qdrant (Vector Database)**
```bash
docker-compose up -d
```

3. **Install Ollama models** (optional, for AI review)
```bash
ollama pull llama3.2:latest
# or
ollama pull mistral:latest
```

4. **Start Ollama service** (optional, for AI review)
```bash
ollama serve
```

5. **Run the API**
```bash
cd LocalCodeAgent
dotnet run
```
API will be available at: `https://localhost:5230`

6. **Run the Web UI** (in a new terminal)
```bash
cd BackupUI
dotnet run
```
UI will be available at: `https://localhost:7077`

---

## 📖 Usage

### Option 1: Quick Analysis (Recommended) ⚡

**Fast, accurate code analysis without AI**

```bash
curl -X POST http://localhost:5230/api/agent/analyze \
  -H "Content-Type: application/json" \
  -d '{
    "directoryPath": "/path/to/your/project"
  }'
```

**Response:**
```json
{
  "projectPath": "/path/to/your/project",
  "totalFiles": 12,
  "buildSucceeded": false,
  "errorCount": 3,
  "issueCount": 8,
  "errors": [
    "error CS1061: 'IServiceCollection' does not contain a definition for 'AddSwaggerGen'"
  ],
  "issues": [
    {
      "file": "Program.cs",
      "line": 49,
      "severity": "Error",
      "message": "Missing NuGet package",
      "code": "builder.Services.AddSwaggerGen();"
    }
  ]
}
```

### Option 2: AI-Powered Review 🤖

**Intelligent analysis with automated fixes (requires Ollama)**

```bash
curl -X POST http://localhost:5230/api/agent/review \
  -H "Content-Type: application/json" \
  -d '{
    "directoryPath": "/path/to/your/project"
  }'
```

### Option 3: Web UI 🌐

1. Open browser to `https://localhost:7077`
2. Navigate to **Backups** page
3. Enter project directory path
4. Click **Load Backups**
5. View, compare, restore, or delete backups

---

## 🔧 API Endpoints

### Analysis & Review

| Endpoint | Method | Description | Speed |
|----------|--------|-------------|-------|
| `/api/agent/analyze` | POST | Fast code analysis | 2-5s |
| `/api/agent/review` | POST | AI-powered review | 2-10min |

### Backup Management

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/agent/list-backups` | POST | List all backups |
| `/api/agent/restore-backup` | POST | Restore from backup |
| `/api/agent/delete-backups` | POST | Delete backups |
| `/api/agent/view-file` | POST | View file with diff |

---

## 🛠️ Configuration

### LocalCodeAgent/appsettings.json

```json
{
  "Ollama": {
    "Url": "http://localhost:11434"
  },
  "Qdrant": {
    "Host": "localhost",
    "Port": 6333,
    "Collection": "code_memory"
  }
}
```

### Customize Timeouts

Edit `LocalCodeAgent/Program.cs`:
```csharp
builder.Services.AddHttpClient<IOllamaService, OllamaService>(c =>
{
    c.BaseAddress = new Uri("http://localhost:11434");
    c.Timeout = TimeSpan.FromMinutes(10); // Adjust as needed
});
```

---

## 🧪 Testing with Sample Project

The repository includes a **BuggyCode** project for testing:

```bash
# Analyze the buggy project
curl -X POST http://localhost:5230/api/agent/analyze \
  -H "Content-Type: application/json" \
  -d '{
    "directoryPath": "/Users/muhammadafzal/Downloads/AutonomousLocalCodeAgent/BuggyCode"
  }'
```

---

## 🔍 How It Works

### Fast Analysis Flow
1. Scan directory for `.cs` files
2. Run `dotnet build` to get real compiler errors
3. Analyze code for common issues (TODO, NotImplementedException, etc.)
4. Return detailed report with file/line numbers

### AI Review Flow
1. Scan code files using `scan_local_code` tool
2. AI agent analyzes code and identifies issues
3. Creates backup using `auto_fix` tool
4. Applies fixes and runs `compile_project` tool
5. If build fails, uses `restore_file` tool
6. Returns comprehensive review report

### Backup System
- Backups stored in `code_backups/` subfolder
- Timestamped format: `FileName_backup_YYYYMMdd_HHmmss.cs`
- One-click restore to any previous version
- Bulk delete option for cleanup

---

## 📊 Performance

| Operation | Time | Notes |
|-----------|------|-------|
| Code Analysis | 2-5s | Uses dotnet build |
| AI Review | 2-10min | Depends on LLM speed |
| Backup Creation | <1s | Local file copy |
| Restore | <1s | Local file replace |

---

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

## 📝 License

This project is open source and available under the [MIT License](LICENSE).

---

## 🙏 Acknowledgments

- [Ollama](https://ollama.ai/) - Local LLM runtime
- [Qdrant](https://qdrant.tech/) - Vector database
- [Monaco Editor](https://microsoft.github.io/monaco-editor/) - Code editor
- [Blazor](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor) - Web UI framework

---

## 📧 Contact

**Muhammad Afzal** - [@AfzaalLucky](https://github.com/AfzaalLucky)

Project Link: [https://github.com/AfzaalLucky/AutonomousLocalCodeAgent](https://github.com/AfzaalLucky/AutonomousLocalCodeAgent)

---

**Made with ❤️ using .NET and AI**
