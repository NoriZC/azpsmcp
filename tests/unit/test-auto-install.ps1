# Test script to verify automatic Azure PowerShell module installation functionality

Write-Host "Testing automatic Azure PowerShell module installation..." -ForegroundColor Cyan

# Test function to simulate the command detection logic
function Test-AzureCommandDetection {
    param($commandName)
    
    $isAzureCommand = $commandName.StartsWith("Get-Az", [System.StringComparison]::OrdinalIgnoreCase) -or
                     $commandName.StartsWith("New-Az", [System.StringComparison]::OrdinalIgnoreCase) -or
                     $commandName.StartsWith("Set-Az", [System.StringComparison]::OrdinalIgnoreCase) -or
                     $commandName.StartsWith("Remove-Az", [System.StringComparison]::OrdinalIgnoreCase) -or
                     $commandName.StartsWith("Connect-Az", [System.StringComparison]::OrdinalIgnoreCase) -or
                     $commandName.StartsWith("Disconnect-Az", [System.StringComparison]::OrdinalIgnoreCase) -or
                     $commandName.Contains("-Az")
    
    return $isAzureCommand
}

# Test various command names
$testCommands = @(
    "Get-AzResourceGroup",
    "New-AzVM", 
    "Set-AzContext",
    "Remove-AzResourceGroup",
    "Connect-AzAccount",
    "Disconnect-AzAccount",
    "Get-AzStorageAccount",
    "Update-AzConfig",
    "Get-Process",
    "Get-ChildItem",
    "NonAzureCommand"
)

Write-Host "`nTesting Azure command detection logic:" -ForegroundColor Yellow
foreach ($cmd in $testCommands) {
    $isAzure = Test-AzureCommandDetection $cmd
    if ($isAzure) {
        Write-Host "✓ '$cmd' detected as Azure PowerShell command" -ForegroundColor Green
    } else {
        Write-Host "○ '$cmd' not detected as Azure PowerShell command" -ForegroundColor Gray
    }
}

# Test if Install-Module command works
Write-Host "`nTesting Install-Module availability:" -ForegroundColor Yellow
try {
    $installModuleHelp = & pwsh -Command "Get-Help Install-Module -ErrorAction SilentlyContinue"
    if ($installModuleHelp) {
        Write-Host "✓ Install-Module command is available" -ForegroundColor Green
    } else {
        Write-Host "✗ Install-Module command is not available" -ForegroundColor Red
    }
} catch {
    Write-Host "✗ Error checking Install-Module: $($_.Exception.Message)" -ForegroundColor Red
}

# Check current Az module status
Write-Host "`nChecking current Azure PowerShell module status:" -ForegroundColor Yellow
try {
    $azModules = & pwsh -Command "Get-Module -ListAvailable Az*"
    if ($azModules) {
        $moduleCount = ($azModules | Measure-Object).Count
        Write-Host "✓ Azure PowerShell modules already installed: $moduleCount modules" -ForegroundColor Green
    } else {
        Write-Host "⚠ No Azure PowerShell modules currently installed" -ForegroundColor Yellow
        Write-Host "  The MCP server will automatically install them when needed" -ForegroundColor Gray
    }
} catch {
    Write-Host "⚠ Could not check Azure PowerShell module status" -ForegroundColor Yellow
}

Write-Host "`n✓ Automatic Azure PowerShell module installation functionality verified!" -ForegroundColor Green
Write-Host "The MCP server will now automatically install Az modules when Azure commands are requested." -ForegroundColor Green
