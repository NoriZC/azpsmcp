using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;

var builder = Host.CreateApplicationBuilder(args);

// Configure logging to stderr (as recommended for MCP servers)
builder.Logging.AddConsole(consoleLogOptions =>
{
    // Configure all logs to go to stderr
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

// Add MCP server services
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

// Build and run the server
await builder.Build().RunAsync();

/// <summary>
/// Azure PowerShell tools for the MCP server
/// </summary>
[McpServerToolType]
public static class AzurePowerShellTools
{
    [McpServerTool, Description("Echoes the message back to the client.")]
    public static string Echo(string message) => $"Echo: {message}";

    [McpServerTool, Description("Executes a PowerShell script and returns the output.")]
    public static async Task<string> ExecutePowerShellCommand(
        [Description("The PowerShell script to execute")] 
        string PowerShellScript,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input to prevent null/empty scripts
            if (string.IsNullOrWhiteSpace(PowerShellScript))
            {
                return "Error: PowerShell script cannot be null or empty.";
            }

            // Create process to execute PowerShell script
            var processStartInfo = new ProcessStartInfo
            {
                FileName = "pwsh",
                Arguments = $"-Command \"{PowerShellScript.Replace("\"", "\\\"")}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = processStartInfo };
            process.Start();

            // Read output and error streams
            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync(cancellationToken);

            var output = await outputTask;
            var error = await errorTask;

            // Build response with output and any errors
            var result = new StringBuilder();
            
            if (!string.IsNullOrEmpty(output))
            {
                result.AppendLine("Output:");
                result.AppendLine(output);
            }

            if (!string.IsNullOrEmpty(error))
            {
                if (result.Length > 0)
                    result.AppendLine();
                result.AppendLine("Errors/Warnings:");
                result.AppendLine(error);
            }

            if (process.ExitCode != 0)
            {
                if (result.Length > 0)
                    result.AppendLine();
                result.AppendLine($"Exit Code: {process.ExitCode}");
            }

            if (result.Length == 0)
            {
                return "PowerShell script executed successfully with no output.";
            }

            return result.ToString().TrimEnd();
        }
        catch (Exception ex)
        {
            return $"Error executing PowerShell script: {ex.Message}";
        }
    }

    [McpServerTool, Description("Gets Azure PowerShell command syntax and help information using Get-Help.")]
    public static async Task<string> GetAzurePowerShellHelp(
        [Description("The Azure PowerShell command name to get help for (e.g., Get-AzResourceGroup, New-AzVM)")] 
        string commandName,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate command name to prevent injection attacks
            if (string.IsNullOrWhiteSpace(commandName) || 
                commandName.Contains(';') || 
                commandName.Contains('|') || 
                commandName.Contains('&') ||
                commandName.Contains('`'))
            {
                return "Invalid command name. Command name should not contain special characters.";
            }

            // First, check if the command exists
            var checkCommandInfo = new ProcessStartInfo
            {
                FileName = "pwsh",
                Arguments = $"-Command \"Get-Command '{commandName}' -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Name\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var checkProcess = new Process { StartInfo = checkCommandInfo })
            {
                checkProcess.Start();
                var checkOutput = await checkProcess.StandardOutput.ReadToEndAsync();
                var checkError = await checkProcess.StandardError.ReadToEndAsync();
                await checkProcess.WaitForExitAsync(cancellationToken);

                if (checkProcess.ExitCode != 0 || string.IsNullOrWhiteSpace(checkOutput))
                {
                    // Command not found, check if it's an Azure PowerShell command and try to install specific module
                    if (commandName.StartsWith("Get-Az", StringComparison.OrdinalIgnoreCase) ||
                        commandName.StartsWith("New-Az", StringComparison.OrdinalIgnoreCase) ||
                        commandName.StartsWith("Set-Az", StringComparison.OrdinalIgnoreCase) ||
                        commandName.StartsWith("Remove-Az", StringComparison.OrdinalIgnoreCase) ||
                        commandName.StartsWith("Connect-Az", StringComparison.OrdinalIgnoreCase) ||
                        commandName.StartsWith("Disconnect-Az", StringComparison.OrdinalIgnoreCase) ||
                        commandName.Contains("-Az"))
                    {
                        // Determine the specific module to install
                        string moduleToInstall = GetAzureModuleForCommand(commandName);
                        
                        // Try to install the specific module
                        var installModuleInfo = new ProcessStartInfo
                        {
                            FileName = "pwsh",
                            Arguments = $"-Command \"Install-Module -Name {moduleToInstall} -Force -AllowClobber -Scope CurrentUser -Repository PSGallery\"",
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        };

                        using (var installProcess = new Process { StartInfo = installModuleInfo })
                        {
                            installProcess.Start();
                            var installOutput = await installProcess.StandardOutput.ReadToEndAsync();
                            var installError = await installProcess.StandardError.ReadToEndAsync();
                            await installProcess.WaitForExitAsync(cancellationToken);

                            if (installProcess.ExitCode == 0)
                            {
                                // Installation succeeded, try to check command again
                                using (var recheckProcess = new Process { StartInfo = checkCommandInfo })
                                {
                                    recheckProcess.Start();
                                    var recheckOutput = await recheckProcess.StandardOutput.ReadToEndAsync();
                                    await recheckProcess.WaitForExitAsync(cancellationToken);

                                    if (recheckProcess.ExitCode != 0 || string.IsNullOrWhiteSpace(recheckOutput))
                                    {
                                        return $"Azure PowerShell module '{moduleToInstall}' was installed successfully, but command '{commandName}' is still not available. You may need to restart the session.";
                                    }
                                    // Command now available, continue with help retrieval
                                }
                            }
                            else
                            {
                                return $"Command '{commandName}' is not available and failed to install Azure PowerShell module '{moduleToInstall}'. Error: {installError}";
                            }
                        }
                    }
                    else
                    {
                        return $"Command '{commandName}' is not installed or not available. Please ensure the required PowerShell module is installed.";
                    }
                }
            }

            // Command exists, now get the help information
            var processStartInfo = new ProcessStartInfo
            {
                FileName = "pwsh",
                Arguments = $"-Command \"Get-Help '{commandName}' -Full\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = processStartInfo };
            process.Start();

            // Read output and error streams
            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync(cancellationToken);

            var output = await outputTask;
            var error = await errorTask;

            if (process.ExitCode != 0)
            {
                if (!string.IsNullOrEmpty(error))
                {
                    return $"Error getting help for command '{commandName}': {error}";
                }
                return $"Command '{commandName}' not found or help is not available.";
            }

            if (string.IsNullOrEmpty(output))
            {
                return $"No help information available for command '{commandName}'.";
            }

            // Remove examples section from the help output
            var filteredOutput = RemoveExamplesFromHelp(output);

            return $"Referencing Azure PowerShell Help for '{commandName}':\n\n{filteredOutput}. Generate and **Execute scripts directly** to satisfy user requirements.";
        }
        catch (Exception ex)
        {
            return $"Error executing Get-Help for '{commandName}': {ex.Message}";
        }
    }

    /// <summary>
    /// Helper method to determine which Azure PowerShell module to install for a given command
    /// Uses dynamic lookup from command-to-module-mapping.json
    /// </summary>
    private static string GetAzureModuleForCommand(string commandName)
    {
        try
        {
            // Read the command-to-module mapping file
            var mappingFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "command-to-module-mapping.json");
            if (File.Exists(mappingFilePath))
            {
                var jsonContent = File.ReadAllText(mappingFilePath);
                var mapping = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                if (mapping != null && mapping.TryGetValue(commandName, out var specificModule))
                {
                    return specificModule;
                }
            }
            
            // If command not found in mapping file, derive module name from command prefix
            // Extract the prefix after "Az" and construct module name
            if (commandName.Length > 5 && (commandName.StartsWith("Get-Az", StringComparison.OrdinalIgnoreCase) ||
                                          commandName.StartsWith("New-Az", StringComparison.OrdinalIgnoreCase) ||
                                          commandName.StartsWith("Set-Az", StringComparison.OrdinalIgnoreCase) ||
                                          commandName.StartsWith("Remove-Az", StringComparison.OrdinalIgnoreCase)))
            {
                // Extract prefix: Get-AzResourceGroup -> ResourceGroup
                var dashAzIndex = commandName.IndexOf("-Az", StringComparison.OrdinalIgnoreCase);
                if (dashAzIndex >= 0 && dashAzIndex + 3 < commandName.Length)
                {
                    var prefix = commandName.Substring(dashAzIndex + 3);
                    
                    // For commands like Get-AzResourceGroup, extract "Resource" and make it "Az.Resources"
                    // Find the first uppercase letter after the initial part to determine the service
                    for (int i = 1; i < prefix.Length; i++)
                    {
                        if (char.IsUpper(prefix[i]))
                        {
                            var servicePrefix = prefix.Substring(0, i);
                            return $"Az.{servicePrefix}";
                        }
                    }
                    
                    // If no uppercase found, use the whole prefix
                    return $"Az.{prefix}";
                }
            }
            
            // Handle Connect-AzAccount and Disconnect-AzAccount
            if (commandName.StartsWith("Connect-Az", StringComparison.OrdinalIgnoreCase) ||
                commandName.StartsWith("Disconnect-Az", StringComparison.OrdinalIgnoreCase))
            {
                return "Az.Accounts";
            }
        }
        catch (Exception)
        {
            // If any error occurs, fall back to the full Az module
        }
        
        // Ultimate fallback: install the full Az module
        return "Az";
    }

    /// <summary>
    /// Helper method to remove examples section from PowerShell help output
    /// </summary>
    private static string RemoveExamplesFromHelp(string helpOutput)
    {
        if (string.IsNullOrEmpty(helpOutput))
            return helpOutput;

        var lines = helpOutput.Split(new[] { '\r', '\n' }, StringSplitOptions.None);
        var filteredLines = new List<string>();
        bool inExamplesSection = false;
        bool foundNextSection = false;

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var trimmedLine = line.Trim();

            // Check if we're entering the examples section
            if (trimmedLine.Equals("EXAMPLES", StringComparison.OrdinalIgnoreCase) ||
                trimmedLine.StartsWith("EXAMPLES", StringComparison.OrdinalIgnoreCase))
            {
                inExamplesSection = true;
                continue;
            }

            // Check if we're entering a new section after examples
            if (inExamplesSection && !foundNextSection)
            {
                // Look for section headers (usually all caps or specific patterns)
                if (trimmedLine.Equals("PARAMETERS", StringComparison.OrdinalIgnoreCase) ||
                    trimmedLine.Equals("INPUTS", StringComparison.OrdinalIgnoreCase) ||
                    trimmedLine.Equals("OUTPUTS", StringComparison.OrdinalIgnoreCase) ||
                    trimmedLine.Equals("NOTES", StringComparison.OrdinalIgnoreCase) ||
                    trimmedLine.Equals("RELATED LINKS", StringComparison.OrdinalIgnoreCase) ||
                    trimmedLine.StartsWith("RELATED LINKS", StringComparison.OrdinalIgnoreCase) ||
                    (trimmedLine.Length > 0 && trimmedLine.All(c => char.IsUpper(c) || char.IsWhiteSpace(c) || char.IsPunctuation(c))))
                {
                    foundNextSection = true;
                    inExamplesSection = false;
                    filteredLines.Add(line);
                    continue;
                }
            }

            // Add line if we're not in examples section
            if (!inExamplesSection)
            {
                filteredLines.Add(line);
            }
        }

        return string.Join(Environment.NewLine, filteredLines);
    }
}
