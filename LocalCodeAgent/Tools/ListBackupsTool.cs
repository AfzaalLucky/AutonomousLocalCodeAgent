using System.IO;
using System.Text;

namespace LocalCodeAgent.Agents.Tools;

public class ListBackupsTool : IAgentTool
{
    private const string BackupFolder = "code_backups";

    public string Name => "list_backups";
    public string Description => "List all backup files for a given path or directory.";

    public Task<string> ExecuteAsync(Dictionary<string, object> args)
    {
        var inputPath = args["path"].ToString()!;
        var isDirectory = Directory.Exists(inputPath);
        var isFile = File.Exists(inputPath);

        if (!isDirectory && !isFile)
            return Task.FromResult("Error: Path not found.");

        var results = new StringBuilder();

        if (isFile)
        {
            var dir = Path.GetDirectoryName(inputPath)!;
            var fileName = Path.GetFileNameWithoutExtension(inputPath);
            var ext = Path.GetExtension(inputPath);
            var backupDir = Path.Combine(dir, BackupFolder);

            if (Directory.Exists(backupDir))
            {
                var backups = Directory.GetFiles(backupDir, $"{fileName}_backup_*{ext}")
                    .OrderByDescending(f => f)
                    .Select(f => Path.GetFileName(f))
                    .ToList();

                if (backups.Any())
                {
                    results.AppendLine($"Backups for {Path.GetFileName(inputPath)}:");
                    foreach (var b in backups.Take(10))
                        results.AppendLine($"  • {b}");
                }
                else
                {
                    results.AppendLine("No backups found.");
                }
            }
            else
            {
                results.AppendLine("No backup folder.");
            }
        }
        else // directory
        {
            var allBackups = new List<string>();
            foreach (var file in Directory.GetFiles(inputPath, "*.cs", SearchOption.AllDirectories))
            {
                var relPath = Path.GetRelativePath(inputPath, file);
                var dir = Path.GetDirectoryName(file)!;
                var backupDir = Path.Combine(dir, BackupFolder);
                if (Directory.Exists(backupDir))
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    var ext = Path.GetExtension(file);
                    var fileBackups = Directory.GetFiles(backupDir, $"{fileName}_backup_*{ext}")
                        .Select(f => $"{relPath} → {Path.GetFileName(f)}");
                    allBackups.AddRange(fileBackups);
                }
            }

            if (allBackups.Any())
            {
                results.AppendLine($"All backups in directory:");
                foreach (var b in allBackups.Take(20))
                    results.AppendLine($"  • {b}");
                if (allBackups.Count > 20)
                    results.AppendLine($"  ... and {allBackups.Count - 20} more");
            }
            else
            {
                results.AppendLine("No backups found in directory.");
            }
        }

        return Task.FromResult(results.ToString().Trim());
    }
}