# Azure PowerShell MCP Library

A .NET library that provides Azure PowerShell analysis and migration capabilities.

## 🚀 Quick Start

### Building the Library

To build the library as a DLL:

```powershell
# Build library only
.\scripts\build-library.ps1

# Build library and create NuGet package (recommended)
.\scripts\build-library.ps1 -Pack

# Clean and rebuild everything
.\scripts\build-library.ps1 -Pack -Clean
```

> ✅ **Status**: Build script is fully functional and creates both DLL and NuGet package successfully!

### Output Files

After building, you'll find:

- **DLL**: `dist\lib\AzurePowerShellMcp.Library.dll`
- **NuGet Package**: `dist\lib\AzurePowerShellMcp.Library.*.nupkg`
- **Server Executable**: `dist\server\McpServer.exe`

## 📦 Using the Library

### Method 1: Reference the DLL directly

```csharp
// Add reference to AzurePowerShellMcp.Library.dll
using AzurePowerShellMcp.Library;

// Execute PowerShell commands
var result = await AzurePowerShellAnalyzer.ExecutePowerShellCommandAsync("Get-Date");

// Analyze scripts for Azure cmdlets
var analysis = await AzurePowerShellAnalyzer.AnalyzeScriptForAzureCmdlets(@"C:\script.ps1");

// Get command help
var help = await AzurePowerShellAnalyzer.GetAzurePowerShellHelp("Get-AzVM");
```

### Method 2: Install via NuGet Package

1. Install the package:
```powershell
dotnet add package AzurePowerShellMcp.Library --source .\dist\lib
```

2. Use in your code:
```csharp
using AzurePowerShellMcp.Library;

var analyzer = new AzurePowerShellAnalyzer();
// ... use the methods
```

### Method 3: Copy to your project

Simply copy the `AzurePowerShellAnalyzer.cs` file to your project and reference the required NuGet packages:

```xml
<PackageReference Include="System.Text.Json" Version="8.0.0" />
<PackageReference Include="System.Diagnostics.Process" Version="4.3.0" />
```

## 🛠️ Available Methods

### AzurePowerShellAnalyzer

- `ExecutePowerShellCommandAsync(string script)` - Execute PowerShell commands
- `AnalyzeScriptForAzureCmdlets(string scriptPath)` - Find Azure cmdlets in scripts
- `GetAzurePowerShellHelp(string commandName)` - Get help for Azure commands
- `GetMigrationAdvice(string cmdletName, string fromVersion, string toVersion)` - Get migration guidance

### MigrationUtilities

- `GetMigrationPath(string fromVersion, string toVersion)` - Calculate migration steps
- `IsValidVersion(string version)` - Validate version format

## 📋 Examples

See `examples\LibraryUsage.cs` for complete usage examples.

## 🔧 Requirements

- .NET 8.0 or later
- PowerShell Core (pwsh) installed
- Azure PowerShell module (for full functionality)

## 📄 License

MIT License - see LICENSE file for details.
