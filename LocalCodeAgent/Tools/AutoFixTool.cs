using System.IO;

namespace LocalCodeAgent.Agents.Tools;

public class AutoFixTool : IAgentTool
{
    private const string BackupFolder = "code_backups";

    public string Name => "auto_fix";
    public string Description => "Backup original file and apply fixed code to path.";

    public Task<string> ExecuteAsync(Dictionary<string, object> args)
    {
        var path = args["path"].ToString()!;
        var fixedCode = args["fixed_code"].ToString()!;

        if (!File.Exists(path))
            return Task.FromResult($"Error: File not found: {path}");

        try
        {
            // Create backup folder if not exists
            var backupDir = Path.Combine(Path.GetDirectoryName(path)!, BackupFolder);
            Directory.CreateDirectory(backupDir);

            // Backup with timestamp
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var fileName = Path.GetFileNameWithoutExtension(path);
            var ext = Path.GetExtension(path);
            var backupPath = Path.Combine(backupDir, $"{fileName}_backup_{timestamp}{ext}");

            File.Copy(path, backupPath);
            File.WriteAllText(path, fixedCode);

            return Task.FromResult($"Backed up to: {Path.GetFileName(backupPath)}\nFixed and saved: {Path.GetFileName(path)}");
        }
        catch (Exception ex)
        {
            return Task.FromResult($"Error: {ex.Message}");
        }
    }
}