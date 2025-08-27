# Azure PowerShell MCP Server - Usage Examples

## Example Usage with MCP Client

When connected to this MCP server, you can use the following tools:

### Echo Tool
```json
{
  "name": "echo",
  "arguments": {
    "message": "Hello from MCP!"
  }
}
```

### Azure PowerShell Help Tool
```json
{
  "name": "GetAzurePowerShellHelp",
  "arguments": {
    "commandName": "Get-AzResourceGroup"
  }
}
```

This will return comprehensive help information including:
- Command synopsis
- Syntax
- Parameters and their descriptions
- Related links

**Note**: Examples are automatically filtered out from the help output to reduce response size and focus on essential syntax and parameter information.

### PowerShell Command Execution Tool
```json
{
  "name": "ExecutePowerShellCommand",
  "arguments": {
    "PowerShellScript": "Get-Date"
  }
}
```

This tool allows you to execute arbitrary PowerShell commands and scripts. Examples:

#### Simple Commands
```json
{
  "name": "ExecutePowerShellCommand",
  "arguments": {
    "PowerShellScript": "Get-Process | Select-Object -First 5 Name, Id"
  }
}
```

#### Mathematical Expressions
```json
{
  "name": "ExecutePowerShellCommand",
  "arguments": {
    "PowerShellScript": "2 + 3 * 4"
  }
}
```

#### Variable Operations
```json
{
  "name": "ExecutePowerShellCommand",
  "arguments": {
    "PowerShellScript": "$name = 'World'; Write-Output 'Hello, $name!'"
  }
}
```

#### System Information
```json
{
  "name": "ExecutePowerShellCommand",
  "arguments": {
    "PowerShellScript": "$PSVersionTable.PSVersion"
  }
}
```

## Module Mapping

The server uses a comprehensive mapping file (`command-to-module-mapping.json`) that maps specific Azure PowerShell commands to their required modules:

- **Az.Accounts**: Account management commands (Connect-AzAccount, Get-AzContext, etc.)
- **Az.Resources**: Resource management commands (Get-AzResourceGroup, New-AzResource, etc.)
- **Az.Compute**: Virtual machine commands (Get-AzVM, New-AzVM, etc.)
- **Az.Storage**: Storage account commands (Get-AzStorageAccount, New-AzStorageContainer, etc.)
- **Az.Network**: Network resource commands (Get-AzVirtualNetwork, New-AzPublicIpAddress, etc.)
- **Az.KeyVault**: Key Vault commands (Get-AzKeyVault, Set-AzKeyVaultSecret, etc.)
- **Az.Websites**: Web App commands (Get-AzWebApp, New-AzAppServicePlan, etc.)
- **Az.Sql**: SQL database commands (Get-AzSqlServer, New-AzSqlDatabase, etc.)
- **Az.CosmosDB**: Cosmos DB commands (Get-AzCosmosDBAccount, etc.)
- **Az.Monitor**: Monitoring commands (Get-AzMonitorMetric, New-AzActionGroup, etc.)

### Fallback Logic

If a command is not found in the mapping file, the server uses intelligent prefix-based detection to determine the appropriate module.

### Example Commands to Try

- `Get-AzResourceGroup` - Get Azure resource groups
- `New-AzVM` - Create a new Azure virtual machine
- `Get-AzStorageAccount` - Get Azure storage accounts
- `New-AzResourceGroup` - Create a new resource group
- `Get-AzSubscription` - Get Azure subscriptions
- `Connect-AzAccount` - Connect to Azure account

## Integration with LLMs

This MCP server enables LLMs to:

1. **Execute PowerShell commands**: LLMs can run arbitrary PowerShell scripts for system information, calculations, data processing, etc.
2. **Get Azure PowerShell syntax**: LLMs can request help for any Azure PowerShell command
3. **Automatic specific module installation**: If Azure PowerShell commands aren't available, the server automatically installs only the required module (e.g., Az.Compute for VM commands, Az.Storage for storage commands)
4. **Efficient resource usage**: No unnecessary installation of the entire Az module suite
5. **Provide accurate guidance**: With real command syntax and examples, LLMs can give precise instructions
6. **Stay up-to-date**: The help information comes directly from the installed Azure PowerShell modules
7. **Zero-configuration experience**: No manual setup required for Azure PowerShell modules
8. **Intelligent module mapping**: Uses comprehensive command-to-module mapping for 140+ common Azure PowerShell commands
9. **Dynamic PowerShell execution**: Execute complex scripts, data processing, system administration tasks, and more

## Security Features

### Azure PowerShell Help Tool Security
- Input validation prevents command injection in the GetAzurePowerShellHelp tool
- **Command existence verification** before attempting to get help
- **Specific Azure PowerShell module installation** when Azure commands are requested
- **Minimal module installation** using command-to-module mapping (installs only what's needed)
- Only executes `Get-Help`, `Get-Command`, and `Install-Module` commands (controlled operations)
- Module installation uses safe parameters (`-Force -AllowClobber -Scope CurrentUser`)
- **Fallback protection**: If mapping fails, uses intelligent prefix-based module detection
- Clear error messages for non-existent or unavailable commands

### PowerShell Command Execution Tool Security
⚠️ **IMPORTANT SECURITY CONSIDERATIONS** ⚠️

The `ExecutePowerShellCommand` tool executes arbitrary PowerShell scripts and should be used with caution:

- **Trusted Environment Only**: This tool should only be used in trusted environments where the MCP client is under your control
- **No Built-in Restrictions**: Unlike the Azure PowerShell help tool, this tool can execute any PowerShell command
- **Potential Risks**: 
  - File system access (read/write/delete)
  - Network operations
  - System configuration changes
  - Process execution
  - Registry modifications
- **Mitigation Strategies**:
  - Run the MCP server in a sandboxed environment (container, VM, or restricted user account)
  - Use PowerShell execution policies to limit script execution
  - Monitor and log all command executions
  - Consider implementing command filtering or approval workflows
  - Use Windows Defender Application Control or similar tools to restrict dangerous operations

### Recommended Security Setup
```powershell
# Set restricted execution policy (consider for production)
Set-ExecutionPolicy -ExecutionPolicy Restricted -Scope CurrentUser

# Run MCP server with limited user account
# Create dedicated service account with minimal privileges
```

**Best Practice**: Use the `GetAzurePowerShellHelp` tool for Azure-related queries when possible, as it has built-in security restrictions.
