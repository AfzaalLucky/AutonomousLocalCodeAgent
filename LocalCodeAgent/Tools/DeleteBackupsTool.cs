using System.IO;

namespace LocalCodeAgent.Agents.Tools;

public class DeleteBackupsTool : IAgentTool
{
    private const string BackupFolder = "code_backups";

    public string Name => "delete_backups";
    public string Description => "Delete all backups for a given file path.";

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
            return Task.FromResult("No backups to delete.");

        var backups = Directory.GetFiles(backupDir, $"{fileName}_backup_*{ext}");
        foreach (var b in backups)
            File.Delete(b);

        return Task.FromResult($"Deleted {backups.Length} backups for {Path.GetFileName(path)}.");
    }
}