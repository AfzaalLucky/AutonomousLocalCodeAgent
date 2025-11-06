using System.Diagnostics;
using System.Text;

namespace LocalCodeAgent.Services;

public interface ICodeAnalyzerService
{
    Task<CodeAnalysisReport> AnalyzeProjectAsync(string projectPath);
}

public class CodeAnalyzerService : ICodeAnalyzerService
{
    public async Task<CodeAnalysisReport> AnalyzeProjectAsync(string projectPath)
    {
        var report = new CodeAnalysisReport
        {
            ProjectPath = projectPath,
            AnalysisDate = DateTime.UtcNow
        };

        // Step 1: Scan for .cs files
        var csFiles = Directory.GetFiles(projectPath, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains("/obj/") && !f.Contains("/bin/"))
            .ToList();

        report.TotalFiles = csFiles.Count;

        // Step 2: Try to build the project
        var buildResult = await CompileProject(projectPath);
        report.BuildSucceeded = buildResult.Success;
        report.BuildOutput = buildResult.Output;
        report.Errors = buildResult.Errors;

        // Step 3: Analyze files for common issues
        foreach (var file in csFiles)
        {
            var content = await File.ReadAllTextAsync(file);
            var fileIssues = AnalyzeFile(file, content);
            report.Issues.AddRange(fileIssues);
        }

        return report;
    }

    private async Task<(bool Success, string Output, List<string> Errors)> CompileProject(string projectPath)
    {
        var errors = new List<string>();
        var output = new StringBuilder();

        var p = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = "build --no-restore",
                WorkingDirectory = projectPath,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            }
        };

        p.Start();
        var stdout = await p.StandardOutput.ReadToEndAsync();
        var stderr = await p.StandardError.ReadToEndAsync();
        await p.WaitForExitAsync();

        output.AppendLine(stdout);
        output.AppendLine(stderr);

        // Parse errors from build output
        var lines = stdout.Split('\n');
        foreach (var line in lines)
        {
            if (line.Contains("error CS") || line.Contains("error MSB"))
            {
                errors.Add(line.Trim());
            }
        }

        return (p.ExitCode == 0, output.ToString(), errors);
    }

    private List<CodeIssue> AnalyzeFile(string filePath, string content)
    {
        var issues = new List<CodeIssue>();
        var lines = content.Split('\n');

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var lineNumber = i + 1;

            // Check for common issues
            if (line.Contains("TODO") || line.Contains("FIXME") || line.Contains("HACK"))
            {
                issues.Add(new CodeIssue
                {
                    File = Path.GetFileName(filePath),
                    Line = lineNumber,
                    Severity = "Warning",
                    Message = "Contains TODO/FIXME/HACK comment",
                    Code = line.Trim()
                });
            }

            if (line.Contains("throw new NotImplementedException"))
            {
                issues.Add(new CodeIssue
                {
                    File = Path.GetFileName(filePath),
                    Line = lineNumber,
                    Severity = "Error",
                    Message = "Not implemented method",
                    Code = line.Trim()
                });
            }

            // Check for potential null reference issues
            if (line.Contains("!") && line.Contains(".") && !line.Contains("!="))
            {
                issues.Add(new CodeIssue
                {
                    File = Path.GetFileName(filePath),
                    Line = lineNumber,
                    Severity = "Info",
                    Message = "Null-forgiving operator used",
                    Code = line.Trim()
                });
            }
        }

        return issues;
    }
}

public class CodeAnalysisReport
{
    public string ProjectPath { get; set; } = "";
    public DateTime AnalysisDate { get; set; }
    public int TotalFiles { get; set; }
    public bool BuildSucceeded { get; set; }
    public string BuildOutput { get; set; } = "";
    public List<string> Errors { get; set; } = new();
    public List<CodeIssue> Issues { get; set; } = new();
}

public class CodeIssue
{
    public string File { get; set; } = "";
    public int Line { get; set; }
    public string Severity { get; set; } = "";
    public string Message { get; set; } = "";
    public string Code { get; set; } = "";
}
