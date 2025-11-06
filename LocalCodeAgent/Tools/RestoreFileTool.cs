using System.IO;

namespace LocalCodeAgent.Agents.Tools;

public class RestoreFileTool : IAgentTool
{
    private const string BackupFolder = "code_backups";

    public string Name => "restore_file";
    public string Description => "Restore a file from its latest backup in code_backups/";

    public Task<string> ExecuteAsync(Dictionary<string, object> args)
    {
        var path = args["path"].ToString()!;

        if (!File.Exists(path))
            return Task.FromResult($"Error: File not found: {path}");

        var dir = Path.GetDirectoryName(path)!;
        var backupDir = Path.Combine(dir, BackupFolder);
        var fileName = Path.GetFileNameWithoutExtension(path);
        var ext = Path.GetExtension(path);

        if (!Directory.Exists(backupDir))
            return Task.FromResult("No backups found.");

        var backups = Directory.GetFiles(backupDir, $"{fileName}_backup_*{ext}")
            .OrderByDescending(f => f)
            .ToList();

        if (!backups.Any())
            return Task.FromResult("No backup found for this file.");

        try
        {
            var latestBackup = backups.First();
            var originalContent = File.ReadAllText(latestBackup);
            File.WriteAllText(path, originalContent);
            return Task.FromResult($"Restored from: {Path.GetFileName(latestBackup)}");
        }
        catch (Exception ex)
        {
            return Task.FromResult($"Restore failed: {ex.Message}");
        }
    }
}