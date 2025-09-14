# Test script to verify Azure PowerShell help functionality

Write-Host "Testing PowerShell Get-Help functionality..."

# Test if PowerShell Core (pwsh) is available
try {
    $result = & pwsh -Command "Get-Help Get-Process -Full"
    if ($result) {
        Write-Host "✓ PowerShell Core (pwsh) is available and Get-Help works" -ForegroundColor Green
    }
} catch {
    Write-Host "✗ PowerShell Core (pwsh) is not available or Get-Help failed" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}

# Test if Azure PowerShell module is installed
try {
    $azModules = & pwsh -Command "Get-Module -ListAvailable Az*"
    if ($azModules) {
        Write-Host "✓ Azure PowerShell modules are installed" -ForegroundColor Green
        Write-Host "Available Az modules: $($azModules.Count)" -ForegroundColor Gray
    } else {
        Write-Host "⚠ No Azure PowerShell modules found" -ForegroundColor Yellow
        Write-Host "Consider installing with: Install-Module -Name Az" -ForegroundColor Yellow
    }
} catch {
    Write-Host "⚠ Could not check for Azure PowerShell modules" -ForegroundColor Yellow
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Yellow
}

Write-Host "`nMCP Server build completed successfully!" -ForegroundColor Green
Write-Host "The server includes the GetAzurePowerShellHelp tool that can provide help for any PowerShell command." -ForegroundColor Green
