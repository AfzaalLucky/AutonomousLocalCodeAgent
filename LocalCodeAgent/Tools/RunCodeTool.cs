using System.Diagnostics;

namespace LocalCodeAgent.Agents.Tools;

public class RunCodeTool : IAgentTool
{
    public string Name => "run_code";
    public string Description => "Compile and run C# code snippet. Returns output or error.";

    public async Task<string> ExecuteAsync(Dictionary<string, object> args)
    {
        var code = args["code"].ToString()!;
        var dir = Path.Combine(Path.GetTempPath(), "agent_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(dir);

        var csproj = """
                     <Project Sdk="Microsoft.NET.Sdk">
                       <PropertyGroup>
                         <OutputType>Exe</OutputType>
                         <TargetFramework>net8.0</TargetFramework>
                         <ImplicitUsings>enable</ImplicitUsings>
                       </PropertyGroup>
                     </Project>
                     """;

        await File.WriteAllTextAsync(Path.Combine(dir, "Program.cs"), code);
        await File.WriteAllTextAsync(Path.Combine(dir, "run.csproj"), csproj);

        var p = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = "run --no-build",
                WorkingDirectory = dir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            }
        };

        p.Start();
        var output = await p.StandardOutput.ReadToEndAsync();
        var error = await p.StandardError.ReadToEndAsync();
        await p.WaitForExitAsync();

        Directory.Delete(dir, true);

        return p.ExitCode == 0 ? $"Output:\n{output}" : $"Error:\n{error}";
    }
}