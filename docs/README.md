# MCP Server

A basic Model Context Protocol (MCP) server implementation using the C# SDK.

## Getting Started

1. Install dependencies:
   ```
   dotnet restore
   ```

2. Build the project:
   ```
   dotnet build
   ```

3. Run the server:
   ```
   dotnet run
   ```

## VS Code Integration

This MCP server is configured to work with VS Code through the following files:

- **`.vscode/settings.json`**: Contains MCP server configuration
- **`azpsmcp.code-workspace`**: Workspace file with recommended extensions and MCP settings
- **`.vscode/launch.json`**: Debug configuration for the MCP server
- **`.vscode/tasks.json`**: Build and run tasks

### Recommended Extensions

To get the best experience, install these VS Code extensions:

```vscode-extensions
ms-dotnettools.csharp,automatalabs.copilot-mcp
```

### Using with VS Code

1. Open the workspace file: `azpsmcp.code-workspace`
2. Install recommended extensions when prompted
3. The MCP server will be automatically detected by compatible MCP extensions
4. Use F5 to debug the server or Ctrl+Shift+P > "Tasks: Run Task" to run it

## Usage

This server currently includes a simple echo tool that returns the input message back to the client.

## Available Tools

- **echo**: Echoes the message back to the client
- **ExecutePowerShellCommand**: Executes a PowerShell script and returns the output
  - Takes a PowerShell script parameter (can be single commands or multi-line scripts)
  - Executes the script using PowerShell Core (pwsh)
  - Returns both standard output and error streams
  - Includes exit code information for failed commands
  - Provides comprehensive error handling and validation
  - Supports all PowerShell features: variables, pipes, cmdlets, expressions, etc.
- **GetAzurePowerShellHelp**: Gets Azure PowerShell command syntax and help information using Get-Help
  - Takes a command name parameter (e.g., "Get-AzResourceGroup", "New-AzVM")
  - **First checks if the command exists** using `Get-Command` to ensure it's installed
  - **Automatically installs the specific Az module** needed for the command (not the entire Az suite)
  - **Uses dynamic JSON lookup** from `command-to-module-mapping.json` for precise module selection
  - **Minimal fallback logic** for commands not in the mapping file (derives module from command prefix)
  - **No hardcoded mappings** - entirely driven by the JSON configuration file
  - Executes `Get-Help <CommandName> -Full` to retrieve comprehensive help information
  - **Filters out examples section** from help output to reduce response size and focus on syntax/parameters
  - Returns detailed syntax, parameters, and descriptions for the specified Azure PowerShell command
  - Provides clear error messages if commands are not installed or available
  - **Smart detection**: Recognizes Azure PowerShell commands by common prefixes (Get-Az*, New-Az*, etc.)
  - **Efficient installation**: Only installs the minimum required module (e.g., Az.Compute for VM commands)

- **Migrate Az**: 
  - Keep the latest migration guides in repo as metadata. Locally available.
  - Prepare a major-version-mapping between <module-version>:<az-version>.
  - Find all AzPS cmdlets from script, categorize into Modules according to module-prefix-mapping.json. List detected modules to user.
  - For each module, list <module-version>:<az-version> mappings when BC happened in such module. [Elicitation] Let users choose <from-version> and <to-version>. e.g. 9-11 10/11 
  - Separately migrate each cmdlet:
    - [SamplingRequest] on cmdlet level
    - Context Trim ( Get related content from migration guide)
    - Request: 
      1. <Cmdlet> appearance lines in script
      2. Related Context Trimed from all migration guides about <Cmdlet>
    - Response:
      1. Migrated Request1 
    - Append to <Record> {Request1:Response1, Request2:Response2, ...}
  - User review <Record>
  - Send <Record> as response, ask LLM to migrate according to <Record>

    {
      module:
      {
         cmds:[cmd1,cmd2...], 
         from_version:x, 
         to_version:y
      }
    }
   

## Development

To add new tools, create static methods decorated with the `[McpServerTool]` attribute in classes marked with `[McpServerToolType]`.

Example:
```csharp
[McpServerToolType]
public static class MyTools
{
    [McpServerTool, Description("Description of your tool")]
    public static string MyTool(string input) => $"Processed: {input}";
}
```
