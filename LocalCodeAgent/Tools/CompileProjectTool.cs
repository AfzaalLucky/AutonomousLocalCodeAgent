using System.Diagnostics;

namespace LocalCodeAgent.Agents.Tools;

public class CompileProjectTool : IAgentTool
{
    public string Name => "compile_project";
    public string Description => "Compile a .NET project at given path. Returns build errors or success.";

    public async Task<string> ExecuteAsync(Dictionary<string, object> args)
    {
        var projectPath = args["path"].ToString()!;
        
        if (!Directory.Exists(projectPath))
            return $"Error: Directory not found: {projectPath}";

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
        var output = await p.StandardOutput.ReadToEndAsync();
        var error = await p.StandardError.ReadToEndAsync();
        await p.WaitForExitAsync();

        var result = output + error;
        
        if (p.ExitCode == 0)
            return $"✓ Build succeeded\n{result}";
        else
            return $"✗ Build failed (Exit code: {p.ExitCode})\n{result}";
    }
}
