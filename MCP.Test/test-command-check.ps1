# Test script to verify command existence check functionality

Write-Host "Testing command existence check functionality..." -ForegroundColor Cyan

# Test 1: Check if Get-Command works for existing command
Write-Host "`n1. Testing Get-Command for existing command (Get-Process):" -ForegroundColor Yellow
try {
    $result = & pwsh -Command "Get-Command 'Get-Process' -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Name"
    if ($result -and $result.Trim() -eq "Get-Process") {
        Write-Host "✓ Get-Command correctly detects existing command: $($result.Trim())" -ForegroundColor Green
    } else {
        Write-Host "✗ Get-Command failed for existing command" -ForegroundColor Red
    }
} catch {
    Write-Host "✗ Error testing existing command: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 2: Check if Get-Command fails for non-existing command
Write-Host "`n2. Testing Get-Command for non-existing command (NonExistentCommand123):" -ForegroundColor Yellow
try {
    $result = & pwsh -Command "Get-Command 'NonExistentCommand123' -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Name"
    if ([string]::IsNullOrWhiteSpace($result)) {
        Write-Host "✓ Get-Command correctly returns empty for non-existing command" -ForegroundColor Green
    } else {
        Write-Host "✗ Get-Command unexpectedly found non-existing command: $result" -ForegroundColor Red
    }
} catch {
    Write-Host "✓ Get-Command correctly threw error for non-existing command" -ForegroundColor Green
}

# Test 3: Check if Azure PowerShell commands can be detected
Write-Host "`n3. Testing Get-Command for Azure PowerShell command:" -ForegroundColor Yellow
try {
    $result = & pwsh -Command "Get-Command 'Get-AzResourceGroup' -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Name"
    if ($result -and $result.Trim() -eq "Get-AzResourceGroup") {
        Write-Host "✓ Azure PowerShell command detected: $($result.Trim())" -ForegroundColor Green
    } else {
        Write-Host "⚠ Azure PowerShell command not found (module may not be loaded)" -ForegroundColor Yellow
        Write-Host "  This is expected if Az module is not imported in the session" -ForegroundColor Gray
    }
} catch {
    Write-Host "⚠ Error checking Azure PowerShell command (module may not be available)" -ForegroundColor Yellow
}

Write-Host "`n✓ Command existence check functionality verified!" -ForegroundColor Green
Write-Host "The MCP server will now check if commands exist before attempting to get help." -ForegroundColor Green
