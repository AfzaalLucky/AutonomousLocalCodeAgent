using LocalCodeAgent.Agents;
using LocalCodeAgent.Agents.Tools;
using LocalCodeAgent.Models;
using LocalCodeAgent.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace LocalCodeAgent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgentController : ControllerBase
    {
        private readonly LocalAgent _agent;
        private readonly ListBackupsTool _listBackups;  // Inject for API
        private readonly RestoreFileTool _restore;
        private readonly DeleteBackupsTool _delete;  // NEW for delete
        private readonly ICodeAnalyzerService _analyzer;

        public AgentController(LocalAgent agent, ListBackupsTool listBackups, RestoreFileTool restore, DeleteBackupsTool delete, ICodeAnalyzerService analyzer)
        {
            _agent = agent;
            _listBackups = listBackups;
            _restore = restore;
            _delete = delete;
            _analyzer = analyzer;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze([FromBody] ReviewRequest req)
        {
            try
            {
                if (!Directory.Exists(req.DirectoryPath))
                    return BadRequest(new { error = "Directory not found.", path = req.DirectoryPath });

                var report = await _analyzer.AnalyzeProjectAsync(req.DirectoryPath);
                
                return Ok(new
                {
                    projectPath = report.ProjectPath,
                    analysisDate = report.AnalysisDate,
                    totalFiles = report.TotalFiles,
                    buildSucceeded = report.BuildSucceeded,
                    errorCount = report.Errors.Count,
                    issueCount = report.Issues.Count,
                    errors = report.Errors,
                    issues = report.Issues,
                    buildOutput = report.BuildOutput
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Analysis failed",
                    message = ex.Message,
                    type = ex.GetType().Name
                });
            }
        }

        [HttpPost("review")]
        public async Task<IActionResult> Review([FromBody] ReviewRequest req)
        {
            try
            {
                if (!Directory.Exists(req.DirectoryPath))
                    return BadRequest(new { error = "Directory not found.", path = req.DirectoryPath });

                var result = await _agent.ReviewCodeAsync(req.DirectoryPath);
                return Ok(new { review = result });
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Ollama"))
            {
                return StatusCode(503, new 
                { 
                    error = "Ollama service is not available",
                    message = ex.Message,
                    solution = "Please start Ollama by running 'ollama serve' in a terminal"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new 
                { 
                    error = "An error occurred during code review",
                    message = ex.Message,
                    type = ex.GetType().Name
                });
            }
        }

        [HttpPost("list-backups")]
        public async Task<IActionResult> ListBackups([FromBody] ListBackupsRequest req)
        {
            var args = new Dictionary<string, object> { ["path"] = req.Path };
            var output = await _listBackups.ExecuteAsync(args);
            // Parse output to structured (simplified - in prod, parse properly)
            var files = ParseBackupOutput(output);  // Implement parsing
            return Ok(new { files });
        }

        [HttpPost("restore-backup")]
        public async Task<IActionResult> RestoreBackup([FromBody] RestoreRequest req)
        {
            var args = new Dictionary<string, object> { ["path"] = req.Path };
            var output = await _restore.ExecuteAsync(args);
            return Ok(new { message = output });
        }

        [HttpPost("delete-backups")]
        public async Task<IActionResult> DeleteBackups([FromBody] DeleteRequest req)
        {
            var args = new Dictionary<string, object> { ["path"] = req.Path };
            var output = await _delete.ExecuteAsync(args);
            return Ok(new { message = output });
        }
        [HttpPost("view-file")]
        public async Task<IActionResult> ViewFile([FromBody] ViewFileRequest req)
        {
            if (!System.IO.File.Exists(req.Path))
                return NotFound("File not found.");

            var current = await System.IO.File.ReadAllTextAsync(req.Path);
            var backupDir = Path.Combine(Path.GetDirectoryName(req.Path)!, "code_backups");
            var fileName = Path.GetFileNameWithoutExtension(req.Path);
            var ext = Path.GetExtension(req.Path);

            string backup = "No backup found.";
            string diff = "No changes.";

            if (Directory.Exists(backupDir))
            {
                var backups = Directory.GetFiles(backupDir, $"{fileName}_backup_*{ext}")
                    .OrderByDescending(f => f)
                    .ToList();

                if (backups.Any())
                {
                    backup = await System.IO.File.ReadAllTextAsync(backups.First());
                    diff = GenerateSimpleDiff(current, backup);
                }
            }

            return Ok(new
            {
                current,
                backup,
                diff
            });
        }

        private string GenerateSimpleDiff(string current, string backup)
        {
            var lines1 = current.Split('\n');
            var lines2 = backup.Split('\n');
            var sb = new StringBuilder();

            for (int i = 0; i < Math.Max(lines1.Length, lines2.Length); i++)
            {
                var l1 = i < lines1.Length ? lines1[i] : "";
                var l2 = i < lines2.Length ? lines2[i] : "";

                if (l1 != l2)
                {
                    if (!string.IsNullOrWhiteSpace(l1)) sb.AppendLine($"- {l1}");
                    if (!string.IsNullOrWhiteSpace(l2)) sb.AppendLine($"+ {l2}");
                }
                else
                {
                    sb.AppendLine($"  {l1}");
                }
            }

            return sb.ToString();
        }

        public record ViewFileRequest(string Path);
        // Helper (simplified parsing)
        private List<BackupFile> ParseBackupOutput(string output)
        {
            // Parse lines like "File.cs → backup.cs" - implement regex/logic as needed
            return new List<BackupFile>();  // Placeholder - expand based on tool output
        }
    }

    public record ListBackupsRequest(string Path);
    public record RestoreRequest(string Path);
    public record DeleteRequest(string Path);
    public record BackupFile(string FilePath, string FileName, List<string> BackupList);
}
