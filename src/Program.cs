using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;

/// <summary>
/// Azure PowerShell tools for the MCP server
/// </summary>
[McpServerToolType]
public static class AzurePowerShellTools
{
    /// <summary>
    /// Main entry point for the MCP Server application
    /// </summary>
    static async Task Main(string[] args)
    {
        await StartMCPServer(args);
    }

    static async Task StartMCPServer(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.Logging.AddConsole(consoleLogOptions =>
        {
            // Configure all logs to go to stderr
            consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
        });

        builder.Services
            .AddMcpServer()
            .WithStdioServerTransport()
            .WithToolsFromAssembly();

        await builder.Build().RunAsync();
    }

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
            var mappingFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "command-to-module-mapping.json");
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

    [McpServerTool, Description("Analyzes Azure PowerShell cmdlets for breaking changes when migrating between major versions. Provides cmdlet-level migration advice and identifies deprecated parameters, renamed properties, and removed functionality.")]
    public static async Task<string> GetAzurePowerShellMigrationAdvice(
        [Description("Azure PowerShell cmdlet to analyze (e.g., 'Connect-AzAccount', 'New-AzVM')")] 
        string cmdletName,
        [Description("Source Az version to migrate from (e.g., '11.0.0', '12.0.0')")] 
        string fromVersion,
        [Description("Target Az version to migrate to (e.g., '12.0.0', '13.0.0', '14.0.0')")] 
        string toVersion,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(cmdletName))
            {
                return "Error: Cmdlet name cannot be null or empty.";
            }

            if (string.IsNullOrWhiteSpace(fromVersion) || string.IsNullOrWhiteSpace(toVersion))
            {
                return "Error: Both source and target versions must be specified.";
            }

            // Normalize versions (remove 'Az ' prefix if present and ensure proper format)
            fromVersion = NormalizeVersion(fromVersion);
            toVersion = NormalizeVersion(toVersion);

            // Parse versions to determine which migration guides to check
            if (!Version.TryParse(fromVersion, out var fromVersionObj) || 
                !Version.TryParse(toVersion, out var toVersionObj))
            {
                return "Error: Invalid version format. Please use format like '12.0.0' or '13.0.0'.";
            }

            if (fromVersionObj >= toVersionObj)
            {
                return "Error: Source version must be lower than target version for migration analysis.";
            }

            // Determine which migration guides need to be checked
            var guidesToCheck = GetMigrationGuidesToCheck(fromVersionObj, toVersionObj);
            
            if (!guidesToCheck.Any())
            {
                return $"No migration guides found for the version range {fromVersion} to {toVersion}. " +
                       "This typically means there are no documented breaking changes for this cmdlet in the specified version range.";
            }

            var migrationAdvice = new StringBuilder();
            migrationAdvice.AppendLine($"=== Azure PowerShell Migration Analysis ===");
            migrationAdvice.AppendLine($"Cmdlet: {cmdletName}");
            migrationAdvice.AppendLine($"Migration: Az {fromVersion} → Az {toVersion}");
            migrationAdvice.AppendLine();

            bool foundChanges = false;
            
            // Analyze each relevant migration guide
            foreach (var guide in guidesToCheck.OrderBy(g => g.Version))
            {
                var changes = await AnalyzeMigrationGuide(guide, cmdletName, cancellationToken);
                if (!string.IsNullOrEmpty(changes))
                {
                    foundChanges = true;
                    migrationAdvice.AppendLine($"--- Breaking Changes in Az {guide.Version} ---");
                    migrationAdvice.AppendLine(changes);
                    migrationAdvice.AppendLine();
                }
            }

            if (!foundChanges)
            {
                migrationAdvice.AppendLine("✅ Good news! No documented breaking changes found for this cmdlet in the specified version range.");
                migrationAdvice.AppendLine();
                migrationAdvice.AppendLine("Note: This analysis is based on official migration guides. Please still test your scripts thoroughly,");
                migrationAdvice.AppendLine("as there may be behavioral changes not documented in the migration guides.");
            }
            else
            {
                migrationAdvice.AppendLine("=== Migration Recommendations ===");
                migrationAdvice.AppendLine("1. Review all breaking changes listed above");
                migrationAdvice.AppendLine("2. Update your scripts according to the 'After' examples");
                migrationAdvice.AppendLine("3. Test thoroughly in a non-production environment");
                migrationAdvice.AppendLine("4. Consider using try-catch blocks for error handling during migration");
                migrationAdvice.AppendLine("5. Check for additional module-specific changes in the full migration guide");
            }

            return migrationAdvice.ToString();
        }
        catch (Exception ex)
        {
            return $"Error analyzing migration: {ex.Message}";
        }
    }

    [McpServerTool, Description("Automatically migrates Azure PowerShell scripts to a new major Az version. Analyzes scripts to find cmdlets, categorizes by modules, identifies breaking changes, and provides complete migration guidance with before/after code examples.")]
    public static async Task<string> AutoMigrateAzurePowerShellScript(
        [Description("Path to the PowerShell script file to migrate")] 
        string scriptPath,
        [Description("Source Az version to migrate from (e.g., '11.0.0', '12.0.0', '13.0.0')")] 
        string fromVersion = "",
        [Description("Target Az version to migrate to (e.g., '12.0.0', '13.0.0', '14.0.0')")] 
        string toVersion = "",
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(scriptPath))
            {
                return "Error: Script path cannot be null or empty.";
            }

            if (!File.Exists(scriptPath))
            {
                return $"Error: Script file not found at path: {scriptPath}";
            }

            // Prompt user for version inputs if not provided
            if (string.IsNullOrWhiteSpace(fromVersion) || string.IsNullOrWhiteSpace(toVersion))
            {
                var promptResult = new StringBuilder();
                promptResult.AppendLine("=== Azure PowerShell Migration Tool ===");
                promptResult.AppendLine($"Script to migrate: {Path.GetFileName(scriptPath)}");
                promptResult.AppendLine();
                promptResult.AppendLine("Please provide the following version information:");
                promptResult.AppendLine();
                promptResult.AppendLine("📋 Available Azure PowerShell versions:");
                promptResult.AppendLine("  • 11.0.0 (Az 11)");
                promptResult.AppendLine("  • 12.0.0 (Az 12)");
                promptResult.AppendLine("  • 13.0.0 (Az 13)");
                promptResult.AppendLine("  • 14.0.0 (Az 14)");
                promptResult.AppendLine();
                
                if (string.IsNullOrWhiteSpace(fromVersion))
                {
                    promptResult.AppendLine("❓ Please specify the SOURCE version (fromVersion):");
                    promptResult.AppendLine("   Example: 12.0.0");
                    promptResult.AppendLine();
                }
                
                if (string.IsNullOrWhiteSpace(toVersion))
                {
                    promptResult.AppendLine("❓ Please specify the TARGET version (toVersion):");
                    promptResult.AppendLine("   Example: 14.0.0");
                    promptResult.AppendLine();
                }
                
                promptResult.AppendLine("💡 Usage: Call this tool again with both fromVersion and toVersion parameters specified.");
                promptResult.AppendLine("   Example: AutoMigrateAzurePowerShellScript(scriptPath, \"12.0.0\", \"14.0.0\")");
                
                return promptResult.ToString();
            }

            // Determine migration path
            var migrationPath = GetMigrationPath(fromVersion, toVersion);
            
            if (!migrationPath.Any())
            {
                return $"No migration needed: Source version {fromVersion} and target version {toVersion} are the same major version.";
            }

            var result = new StringBuilder();
            result.AppendLine("=== Azure PowerShell Script Migration Assistant ===");
            result.AppendLine($"Script: {Path.GetFileName(scriptPath)}");
            result.AppendLine($"Migration: Az {fromVersion} → Az {toVersion}");

            if (migrationPath.Count > 1)
            {
                result.AppendLine();
                result.AppendLine("🔄 Multi-step migration detected:");
                for (int i = 0; i < migrationPath.Count; i++)
                {
                    var step = migrationPath[i];
                    result.AppendLine($"   Step {i + 1}: Az {step.from} → Az {step.to}");
                }
            }
            
            result.AppendLine();

            var currentScriptContent = await File.ReadAllTextAsync(scriptPath, cancellationToken);
            var overallMigrationRecord = new Dictionary<string, List<CmdletMigration>>();

            // Process each migration step
            for (int stepIndex = 0; stepIndex < migrationPath.Count; stepIndex++)
            {
                var (stepFrom, stepTo) = migrationPath[stepIndex];
                
                if (migrationPath.Count > 1)
                {
                    result.AppendLine($"🔧 Migration Step {stepIndex + 1}: Az {stepFrom} → Az {stepTo}");
                    result.AppendLine(new string('=', 60));
                }

                // Step 1: Analyze script for Azure cmdlets
                result.AppendLine("🔍 Step 1: Analyzing script for Azure PowerShell cmdlets...");
                var detectedCmdlets = ExtractAzureCmdlets(currentScriptContent);
                
                if (!detectedCmdlets.Any())
                {
                    if (stepIndex == 0)
                    {
                        return "No Azure PowerShell cmdlets found in the script. Migration not needed.";
                    }
                    else
                    {
                        result.AppendLine("   No Azure PowerShell cmdlets remaining for this step.");
                        continue;
                    }
                }

                result.AppendLine($"   Found {detectedCmdlets.Count} unique Azure cmdlets");
                result.AppendLine();

                // Step 2: Categorize cmdlets by modules
                result.AppendLine("📦 Step 2: Categorizing cmdlets by Azure modules...");
                var moduleMapping = await LoadModuleMapping(cancellationToken);
                var moduleCategories = CategorizeCmdletsByModule(detectedCmdlets, moduleMapping);
                
                result.AppendLine($"   Detected {moduleCategories.Count} Azure modules:");
                foreach (var module in moduleCategories.OrderBy(m => m.Key))
                {
                    result.AppendLine($"   • {module.Key} ({module.Value.Count} cmdlets)");
                }
                result.AppendLine();

                // Step 3: Analyze breaking changes for each module
                result.AppendLine("🔧 Step 3: Analyzing breaking changes...");
                var stepMigrationRecord = new Dictionary<string, List<CmdletMigration>>();
                var stepChanges = 0;

                foreach (var moduleGroup in moduleCategories)
                {
                    var moduleName = moduleGroup.Key;
                    var cmdlets = moduleGroup.Value;
                    var moduleMigrations = new List<CmdletMigration>();

                    result.AppendLine($"   Analyzing module: {moduleName}");

                    foreach (var cmdlet in cmdlets)
                    {
                        var cmdletMigration = await AnalyzeCmdletMigration(
                            cmdlet, stepFrom, stepTo, currentScriptContent, cancellationToken);
                        
                        if (cmdletMigration != null)
                        {
                            moduleMigrations.Add(cmdletMigration);
                            if (cmdletMigration.HasBreakingChanges)
                            {
                                stepChanges++;
                            }
                        }
                    }

                    if (moduleMigrations.Any())
                    {
                        stepMigrationRecord[moduleName] = moduleMigrations;
                    }
                }

                result.AppendLine($"   Found breaking changes in {stepChanges} cmdlets");
                result.AppendLine();

                // Merge step migration record into overall record
                foreach (var kvp in stepMigrationRecord)
                {
                    if (overallMigrationRecord.ContainsKey(kvp.Key))
                    {
                        overallMigrationRecord[kvp.Key].AddRange(kvp.Value);
                    }
                    else
                    {
                        overallMigrationRecord[kvp.Key] = kvp.Value;
                    }
                }

                // Apply migrations to script content for next step
                if (stepMigrationRecord.Any(kvp => kvp.Value.Any(m => m.HasBreakingChanges)))
                {
                    currentScriptContent = GenerateMigratedScript(currentScriptContent, stepMigrationRecord);
                }

                if (migrationPath.Count > 1)
                {
                    result.AppendLine($"✅ Step {stepIndex + 1} completed. Moving to next migration step...");
                    result.AppendLine();
                }
            }

            // Final reporting
            var totalOverallChanges = overallMigrationRecord.Values.SelectMany(v => v).Count(m => m.HasBreakingChanges);
            
            result.AppendLine("📋 Final Migration Report");
            result.AppendLine("=" + new string('=', 50));

            if (totalOverallChanges == 0)
            {
                result.AppendLine("✅ GOOD NEWS: No breaking changes detected!");
                result.AppendLine("Your script should work with the target version without modifications.");
                result.AppendLine("However, we recommend testing in a non-production environment first.");
            }
            else
            {
                result.AppendLine($"⚠️  ATTENTION: {totalOverallChanges} cmdlets require updates");
                result.AppendLine();

                foreach (var moduleGroup in overallMigrationRecord.OrderBy(m => m.Key))
                {
                    var moduleName = moduleGroup.Key;
                    var migrations = moduleGroup.Value.Where(m => m.HasBreakingChanges).ToList();

                    if (migrations.Any())
                    {
                        result.AppendLine($"🔴 Module: {moduleName}");
                        result.AppendLine(new string('-', 30));

                        foreach (var migration in migrations)
                        {
                            result.AppendLine($"Cmdlet: {migration.CmdletName}");
                            result.AppendLine($"Breaking Changes: {migration.BreakingChanges.Count}");
                            result.AppendLine();

                            foreach (var change in migration.BreakingChanges)
                            {
                                result.AppendLine($"  ❌ BEFORE:");
                                result.AppendLine($"     {change.Before}");
                                result.AppendLine($"  ✅ AFTER:");
                                result.AppendLine($"     {change.After}");
                                result.AppendLine($"  📝 Reason: {change.Reason}");
                                result.AppendLine();
                            }
                        }
                        result.AppendLine();
                    }
                }

                // Final migrated script
                result.AppendLine("🚀 Final Migrated Script Code");
                result.AppendLine("=" + new string('=', 50));
                result.AppendLine("```powershell");
                result.AppendLine(currentScriptContent);
                result.AppendLine("```");
                result.AppendLine();

                var requiredModules = string.Join(", ", overallMigrationRecord.Keys.OrderBy(k => k));
                result.AppendLine($"📦 Required Modules: {requiredModules}");
            }

            return result.ToString();
        }
        catch (Exception ex)
        {
            return $"Error during automatic migration: {ex.Message}";
        }
    }

    [McpServerTool, Description("Analyzes PowerShell scripts to find Azure PowerShell cmdlets and categorizes them by Azure modules using the module prefix mapping. Useful for understanding script dependencies and migration planning.")]
    public static async Task<string> AnalyzePowerShellScriptForAzureCmdlets(
        [Description("Path to the PowerShell script file to analyze")] 
        string scriptPath,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(scriptPath))
            {
                return "Error: Script path cannot be null or empty.";
            }

            // Check if file exists
            if (!File.Exists(scriptPath))
            {
                return $"Error: File not found at path: {scriptPath}";
            }

            // Read the script content
            var scriptContent = await File.ReadAllTextAsync(scriptPath, cancellationToken);
            
            if (string.IsNullOrWhiteSpace(scriptContent))
            {
                return "Error: Script file is empty.";
            }

            // Find all Azure PowerShell cmdlets in the script
            var foundCmdlets = ExtractAzureCmdlets(scriptContent);
            
            if (!foundCmdlets.Any())
            {
                return "No Azure PowerShell cmdlets found in the script.";
            }

            // Load module mapping and categorize cmdlets
            var moduleMapping = await LoadModuleMapping(cancellationToken);
            var moduleCategories = CategorizeCmdletsByModule(foundCmdlets, moduleMapping);

            // Build the result
            var result = new StringBuilder();
            result.AppendLine($"=== Azure PowerShell Script Analysis ===");
            result.AppendLine($"Script: {Path.GetFileName(scriptPath)}");
            result.AppendLine($"Total Azure cmdlets found: {foundCmdlets.Count}");
            result.AppendLine();

            result.AppendLine("=== Detected Azure PowerShell Cmdlets ===");
            foreach (var cmdlet in foundCmdlets.OrderBy(c => c))
            {
                result.AppendLine($"  • {cmdlet}");
            }
            result.AppendLine();

            result.AppendLine("=== Module Dependencies ===");
            if (moduleCategories.Any())
            {
                var sortedModules = moduleCategories.OrderBy(kvp => kvp.Key);
                foreach (var module in sortedModules)
                {
                    result.AppendLine($"📦 {module.Key} ({module.Value.Count} cmdlets)");
                    foreach (var cmdlet in module.Value.OrderBy(c => c))
                    {
                        result.AppendLine($"    └── {cmdlet}");
                    }
                    result.AppendLine();
                }
            }
            else
            {
                result.AppendLine("⚠️  Could not categorize cmdlets into specific modules.");
                result.AppendLine("This may indicate the cmdlets are from newer modules not yet in the mapping.");
            }

            // Add summary
            result.AppendLine("=== Summary ===");
            result.AppendLine($"📋 Modules detected: {moduleCategories.Count}");
            result.AppendLine($"🔧 Cmdlets analyzed: {foundCmdlets.Count}");
            
            if (moduleCategories.Count > 0)
            {
                result.AppendLine();
                result.AppendLine("💡 Recommendations:");
                result.AppendLine("  • Ensure all detected modules are installed");
                result.AppendLine("  • Check module versions for compatibility");
                result.AppendLine("  • Consider using Import-Module to explicitly load required modules");
                
                var moduleList = string.Join(", ", moduleCategories.Keys.OrderBy(k => k));
                result.AppendLine($"  • Required modules: {moduleList}");
            }

            return result.ToString();
        }
        catch (Exception ex)
        {
            return $"Error analyzing script: {ex.Message}";
        }
    }

    /// <summary>
    /// Represents migration information for a single cmdlet
    /// </summary>
    private class CmdletMigration
    {
        public required string CmdletName { get; set; }
        public required string ModuleName { get; set; }
        public bool HasBreakingChanges { get; set; }
        public List<BreakingChange> BreakingChanges { get; set; } = new();
        public List<string> ScriptLines { get; set; } = new();
    }

    /// <summary>
    /// Represents a breaking change for migration
    /// </summary>
    private class BreakingChange
    {
        public required string Before { get; set; }
        public required string After { get; set; }
        public required string Reason { get; set; }
    }

    /// <summary>
    /// Loads the module prefix mapping from JSON file
    /// </summary>
    private static async Task<Dictionary<string, object>> LoadModuleMapping(CancellationToken cancellationToken)
    {
        // Try multiple possible paths for the mapping file
        var possiblePaths = new[]
        {
            Path.Combine("data", "module-prefix-mapping.json"),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "module-prefix-mapping.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "data", "module-prefix-mapping.json")
        };

        foreach (var mappingPath in possiblePaths)
        {
            if (File.Exists(mappingPath))
            {
                var mappingJson = await File.ReadAllTextAsync(mappingPath, cancellationToken);
                return JsonSerializer.Deserialize<Dictionary<string, object>>(mappingJson) ?? new Dictionary<string, object>();
            }
        }

        return new Dictionary<string, object>();
    }

    /// <summary>
    /// Analyzes migration requirements for a specific cmdlet
    /// </summary>
    private static async Task<CmdletMigration?> AnalyzeCmdletMigration(
        string cmdletName, string fromVersion, string toVersion, 
        string scriptContent, CancellationToken cancellationToken)
    {
        try
        {
            // Get migration advice for this cmdlet
            var migrationAdvice = await GetAzurePowerShellMigrationAdvice(
                cmdletName, fromVersion, toVersion, cancellationToken);

            // Extract script lines that use this cmdlet
            var scriptLines = ExtractCmdletUsageLines(scriptContent, cmdletName);

            var migration = new CmdletMigration
            {
                CmdletName = cmdletName,
                ModuleName = "Unknown", // Will be set by caller
                ScriptLines = scriptLines
            };

            // Check if there are breaking changes
            if (migrationAdvice.Contains("Breaking Change") || migrationAdvice.Contains("BREAKING"))
            {
                migration.HasBreakingChanges = true;
                migration.BreakingChanges = ParseBreakingChanges(migrationAdvice, scriptLines);
            }

            return migration;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Extracts lines from script that use a specific cmdlet
    /// </summary>
    private static List<string> ExtractCmdletUsageLines(string scriptContent, string cmdletName)
    {
        var lines = new List<string>();
        var scriptLines = scriptContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in scriptLines)
        {
            if (line.Contains(cmdletName, StringComparison.OrdinalIgnoreCase))
            {
                lines.Add(line.Trim());
            }
        }

        return lines;
    }

    /// <summary>
    /// Parses breaking changes from migration advice
    /// </summary>
    private static List<BreakingChange> ParseBreakingChanges(string migrationAdvice, List<string> scriptLines)
    {
        var changes = new List<BreakingChange>();

        // This is a simplified parser - in a real implementation, you'd want more sophisticated parsing
        // For now, we'll create generic breaking changes based on common patterns

        foreach (var line in scriptLines)
        {
            if (migrationAdvice.Contains("Token") && migrationAdvice.Contains("SecureString"))
            {
                // Handle Get-AzAccessToken breaking change
                if (line.Contains("Get-AzAccessToken") && line.Contains(".Token"))
                {
                    var beforeLine = line;
                    var afterLine = line.Replace(".Token", 
                        "[System.Runtime.InteropServices.Marshal]::PtrToStringAuto([System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($token.Token))");
                    
                    changes.Add(new BreakingChange
                    {
                        Before = beforeLine,
                        After = "# Convert SecureString to String\n" + afterLine,
                        Reason = "Token property changed from String to SecureString"
                    });
                }
            }
            else if (migrationAdvice.Contains("IdentityType") && line.Contains("IdentityType"))
            {
                // Handle App Configuration breaking change
                changes.Add(new BreakingChange
                {
                    Before = line,
                    After = line.Replace("-IdentityType", "# -IdentityType # REMOVED in new version"),
                    Reason = "IdentityType parameter was removed"
                });
            }
            else if (migrationAdvice.Contains("OperationSearchString") && line.Contains("OperationSearchString"))
            {
                // Handle Resource Provider Operation breaking change
                var afterLine = line.Replace("-OperationSearchString", "| Where-Object Name -like");
                changes.Add(new BreakingChange
                {
                    Before = line,
                    After = afterLine,
                    Reason = "OperationSearchString parameter was removed, use filtering instead"
                });
            }
        }

        return changes;
    }

    /// <summary>
    /// Generates the migrated script with all breaking changes applied
    /// </summary>
    private static string GenerateMigratedScript(
        string originalScript, Dictionary<string, List<CmdletMigration>> migrationRecord)
    {
        var migratedScript = originalScript;

        // Apply all breaking changes
        foreach (var moduleGroup in migrationRecord)
        {
            foreach (var migration in moduleGroup.Value)
            {
                foreach (var change in migration.BreakingChanges)
                {
                    migratedScript = migratedScript.Replace(change.Before, change.After);
                }
            }
        }

        // Add migration header comment
        var header = @"# Migrated Azure PowerShell Script
# Generated by MCP Azure PowerShell Migration Tool
# Please review all changes and test thoroughly before production use

";
        
        return header + migratedScript;
    }

    /// <summary>
    /// Extracts Azure PowerShell cmdlets from script content
    /// </summary>
    private static HashSet<string> ExtractAzureCmdlets(string scriptContent)
    {
        var cmdlets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        
        // Pattern to match Azure PowerShell cmdlets (verbs followed by -Az...)
        var azCmdletPattern = @"\b([A-Za-z]+-Az[A-Za-z0-9]*)\b";
        var matches = System.Text.RegularExpressions.Regex.Matches(scriptContent, azCmdletPattern);
        
        foreach (System.Text.RegularExpressions.Match match in matches)
        {
            if (match.Success && match.Groups.Count > 1)
            {
                var cmdlet = match.Groups[1].Value;
                // Filter out common false positives and ensure it's a real cmdlet pattern
                if (IsValidAzureCmdlet(cmdlet))
                {
                    cmdlets.Add(cmdlet);
                }
            }
        }
        
        return cmdlets;
    }

    /// <summary>
    /// Validates if a string is a valid Azure PowerShell cmdlet
    /// </summary>
    private static bool IsValidAzureCmdlet(string candidateCmdlet)
    {
        // Must start with common PowerShell verbs and have -Az pattern
        var commonVerbs = new[] 
        { 
            "Get-", "Set-", "New-", "Remove-", "Add-", "Update-", "Start-", "Stop-", 
            "Restart-", "Connect-", "Disconnect-", "Import-", "Export-", "Test-", 
            "Enable-", "Disable-", "Install-", "Uninstall-", "Invoke-", "Copy-", 
            "Move-", "Clear-", "Reset-", "Sync-", "Grant-", "Revoke-", "Register-", 
            "Unregister-", "Publish-", "Unpublish-", "Mount-", "Dismount-", "Join-", 
            "Split-", "Select-", "Expand-", "Compress-", "Backup-", "Restore-", 
            "Lock-", "Unlock-", "Approve-", "Deny-", "Suspend-", "Resume-", "Wait-"
        };
        
        return commonVerbs.Any(verb => candidateCmdlet.StartsWith(verb, StringComparison.OrdinalIgnoreCase)) &&
               candidateCmdlet.Contains("-Az", StringComparison.OrdinalIgnoreCase) &&
               candidateCmdlet.Length > 5; // Minimum reasonable length
    }

    /// <summary>
    /// Categorizes cmdlets by Azure module using the module prefix mapping
    /// </summary>
    private static Dictionary<string, List<string>> CategorizeCmdletsByModule(HashSet<string> cmdlets, Dictionary<string, object> moduleMapping)
    {
        var moduleCategories = new Dictionary<string, List<string>>();
        
        foreach (var cmdlet in cmdlets)
        {
            var foundModule = FindModuleForCmdlet(cmdlet, moduleMapping);
            
            if (!string.IsNullOrEmpty(foundModule))
            {
                if (!moduleCategories.ContainsKey(foundModule))
                {
                    moduleCategories[foundModule] = new List<string>();
                }
                moduleCategories[foundModule].Add(cmdlet);
            }
        }
        
        return moduleCategories;
    }

    /// <summary>
    /// Finds the Azure module for a given cmdlet using progressive prefix matching
    /// </summary>
    private static string? FindModuleForCmdlet(string cmdlet, Dictionary<string, object> moduleMapping)
    {
        // Extract the noun part after -Az (e.g., "Get-AzResourceGroup" -> "ResourceGroup")
        var azIndex = cmdlet.IndexOf("-Az", StringComparison.OrdinalIgnoreCase);
        if (azIndex == -1) return null;
        
        var nounPart = cmdlet.Substring(azIndex + 3); // Skip "-Az"
        
        // Try progressively shorter prefixes from the noun part
        // For "AccessToken", try "AccessToken", then "Access", then "Acces", etc.
        for (int prefixLength = nounPart.Length; prefixLength >= 3; prefixLength--)
        {
            var candidatePrefix = nounPart.Substring(0, prefixLength);
            
            // Search through module mapping for this candidate prefix
            foreach (var moduleEntry in moduleMapping)
            {
                var moduleName = moduleEntry.Key;
                var prefixes = moduleEntry.Value;
                
                // Handle both string and array values in the JSON
                if (prefixes is JsonElement jsonElement)
                {
                    if (jsonElement.ValueKind == JsonValueKind.String)
                    {
                        var prefix = jsonElement.GetString();
                        if (!string.IsNullOrEmpty(prefix) && 
                            string.Equals(candidatePrefix, prefix, StringComparison.OrdinalIgnoreCase))
                        {
                            return $"Az.{moduleName}";
                        }
                    }
                    else if (jsonElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var prefixElement in jsonElement.EnumerateArray())
                        {
                            var prefix = prefixElement.GetString();
                            if (!string.IsNullOrEmpty(prefix) && 
                                string.Equals(candidatePrefix, prefix, StringComparison.OrdinalIgnoreCase))
                            {
                                return $"Az.{moduleName}";
                            }
                        }
                    }
                }
            }
        }
        
        return null; // Module not found
    }

    /// <summary>
    /// Normalizes version strings to standard format
    /// </summary>
    private static string NormalizeVersion(string version)
    {
        if (string.IsNullOrEmpty(version))
            return version;

        // Remove "Az " prefix if present
        if (version.StartsWith("Az ", StringComparison.OrdinalIgnoreCase))
        {
            version = version.Substring(3);
        }

        // Ensure we have at least major.minor.patch format
        var parts = version.Split('.');
        if (parts.Length == 1)
        {
            version = $"{version}.0.0";
        }
        else if (parts.Length == 2)
        {
            version = $"{version}.0";
        }

        return version;
    }

    /// <summary>
    /// Determines which migration guides need to be checked based on version range
    /// </summary>
    private static List<MigrationGuide> GetMigrationGuidesToCheck(Version fromVersion, Version toVersion)
    {
        var guides = new List<MigrationGuide>();

        // Available migration guides (add more as needed)
        var availableGuides = new[]
        {
            new MigrationGuide { Version = new Version(11, 0, 0), FileName = "migrate-az-11.0.0.md" },
            new MigrationGuide { Version = new Version(12, 0, 0), FileName = "migrate-az-12.0.0.md" },
            new MigrationGuide { Version = new Version(13, 0, 0), FileName = "migrate-az-13.0.0.md" },
            new MigrationGuide { Version = new Version(14, 0, 0), FileName = "migrate-az-14.0.0.md" }
        };

        // Include guides for versions greater than fromVersion and less than or equal to toVersion
        foreach (var guide in availableGuides)
        {
            if (guide.Version > fromVersion && guide.Version <= toVersion)
            {
                guides.Add(guide);
            }
        }

        return guides;
    }

    /// <summary>
    /// Analyzes a specific migration guide for changes related to the given cmdlet
    /// </summary>
    private static async Task<string?> AnalyzeMigrationGuide(MigrationGuide guide, string cmdletName, CancellationToken cancellationToken)
    {
        try
        {
            // Try multiple possible paths for the migration guide
            var possiblePaths = new[]
            {
                Path.Combine("docs", "migration-guides", guide.FileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "docs", "migration-guides", guide.FileName),
                Path.Combine(Directory.GetCurrentDirectory(), "docs", "migration-guides", guide.FileName)
            };

            foreach (var migrationGuidePath in possiblePaths)
            {
                if (File.Exists(migrationGuidePath))
                {
                    var content = await File.ReadAllTextAsync(migrationGuidePath, cancellationToken);
                    return ExtractCmdletChanges(content, cmdletName);
                }
            }
            
            return null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Extracts changes related to a specific cmdlet from migration guide content
    /// </summary>
    private static string? ExtractCmdletChanges(string content, string cmdletName)
    {
        if (string.IsNullOrEmpty(content) || string.IsNullOrEmpty(cmdletName))
            return null;

        var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.None);
        var changes = new StringBuilder();
        bool inRelevantSection = false;
        bool foundCmdlet = false;

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var trimmedLine = line.Trim();

            // Check if this line contains our cmdlet as a header (### `CmdletName`)
            if (trimmedLine.StartsWith("###") && trimmedLine.Contains("`" + cmdletName + "`"))
            {
                foundCmdlet = true;
                inRelevantSection = true;
                changes.AppendLine(trimmedLine);
                continue;
            }

            // If we found our cmdlet, continue capturing until next cmdlet section or major section
            if (inRelevantSection)
            {
                // Stop if we hit another cmdlet section (starts with ### `)
                if (trimmedLine.StartsWith("###") && trimmedLine.Contains("`") && 
                    !trimmedLine.Contains(cmdletName, StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                // Stop if we hit a major section (starts with ## )
                if (trimmedLine.StartsWith("## "))
                {
                    break;
                }

                // Capture the content lines for this cmdlet
                changes.AppendLine(line);
            }
        }

        var result = changes.ToString().Trim();
        return foundCmdlet && !string.IsNullOrEmpty(result) ? result : null;
    }

    /// <summary>
    /// Helper class to represent migration guide information
    /// </summary>
    private class MigrationGuide
    {
        public required Version Version { get; set; }
        public required string FileName { get; set; }
    }

    /// <summary>
    /// Determines the migration path for multi-version migrations
    /// </summary>
    private static List<(string from, string to)> GetMigrationPath(string fromVersion, string toVersion)
    {
        var path = new List<(string from, string to)>();
        
        if (!Version.TryParse(fromVersion, out var fromVer) || 
            !Version.TryParse(toVersion, out var toVer))
        {
            // If parsing fails, assume direct migration
            path.Add((fromVersion, toVersion));
            return path;
        }

        // If from and to are the same major version, no migration needed
        if (fromVer.Major == toVer.Major)
        {
            return path; // Empty list means no migration needed
        }

        // If direct next major version, single step migration
        if (toVer.Major - fromVer.Major == 1)
        {
            path.Add((fromVersion, toVersion));
            return path;
        }

        // Multi-step migration needed
        var currentMajor = fromVer.Major;
        var targetMajor = toVer.Major;

        while (currentMajor < targetMajor)
        {
            var nextMajor = currentMajor + 1;
            var currentVersionStr = currentMajor == fromVer.Major ? fromVersion : $"{currentMajor}.0.0";
            var nextVersionStr = nextMajor == targetMajor ? toVersion : $"{nextMajor}.0.0";
            
            path.Add((currentVersionStr, nextVersionStr));
            currentMajor = nextMajor;
        }

        return path;
    }
}
