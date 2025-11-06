# Local Code Review Agent

## Run
1. Start Ollama (`ollama serve`)
2. `docker-compose up -d`
3. `dotnet run`
4. POST to `/api/agent/review`

```json
{
  "directoryPath": "C:/projects/myapp/src"
}


## Run
1. `docker-compose up -d`  # Qdrant
2. `dotnet run --project src/LocalCodeAgent`  # API
3. `dotnet run --project ui/BackupUI`  # UI (or docker-compose)
4. Browse: https://localhost:5001/backups

## UI Features
- Load directory backups
- View file + backup list
- Restore latest
- Delete all backups

### Complete
# Autonomous Local Code Review Agent

**A fully local, autonomous C# code review agent** with **auto-fix, backup, restore, and Monaco-powered web UI**.

Built with:
- **.NET 8** (C#)
- **Ollama** (Llama 3 / Mistral)
- **Qdrant** (vector memory in Docker)
- **Monaco Editor** (VS Code in browser)
- **Blazor WebAssembly** (UI)

---

## Features

| Feature | Status |
|-------|--------|
| Scan local `.cs` files | Done |
| AI-powered code review | Done |
| Auto-fix bugs & style | Done |
| **Auto-backup before fix** | Done |
| **Restore from backup** | Done |
| **List & delete backups** | Done |
| **Monaco Editor UI** | Done |
| **Side-by-side Git-style diff** | Done |
| **Inline word diff** | Done |
| **Search (Ctrl+F)** | Done |
| **Line numbers, folding, minimap** | Done |
| **100% local – no cloud** | Done |

---

## Project Structure



# .NET GenAI RAG Starter

Full-stack **C#/.NET 8 + Ollama + Qdrant + Blazor** RAG app.

## Stack
- **Backend**: .NET 8 API
- **LLM**: Llama 3 / Mistral (via Ollama)
- **Vector DB**: Qdrant
- **UI**: Blazor WebAssembly
- **All local, no cloud**

## Run

```bash
docker-compose up --build